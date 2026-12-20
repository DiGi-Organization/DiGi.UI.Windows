using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.AccessControl;
using System.Security.Principal;
using System.Windows;
using System.Windows.Forms;
using System.Windows.Threading;
using Microsoft.Win32.SafeHandles;

namespace DiGi.UI.Windows.Classes
{
    /// <summary>
    /// Provides a base application context for applications that reside in the system tray and manage a specific window type.
    /// <para>Window behaviour (show on startup, hide on Minimise, hide on focus loss, hover refresh) is chosen per application through <see cref="TrayApplicationContextOptions"/>. The tray icon can be replaced (<see cref="SetIcon"/>), animated (<see cref="SetAnimationIcons"/>, <see cref="SetAnimated"/>) and marked with a blinking indicator dot (<see cref="SetIndicator"/>, <see cref="SetIndicatorVisible"/>), and the hover tooltip can be replaced by live text (<see cref="GetHoverText"/>); all four are opt-in and leave the default tray icon and tooltip untouched when unused.</para>
    /// </summary>
    /// <typeparam name="TWindow">The type of the Window managed by this context, which must inherit from <see cref="Window"/>.</typeparam>
    public abstract class TrayApplicationContext<TWindow> : ApplicationContext where TWindow : Window
    {
        /// <summary>
        /// The longest text Windows accepts as a tray tooltip; <see cref="NotifyIcon"/> throws above it.
        /// </summary>
        private const int TooltipTextMaxLength = 127;

        /// <summary>
        /// The message a second start gets when the running tray answered with another Windows session id (D44).
        /// </summary>
        private const string SingleInstanceMessage_OtherSession = "DiGi Node is already running in another Windows session";

        /// <summary>
        /// The message a start gets when an existing single-instance object belongs to another Windows account or refused access (D44, DiGi.Node 07 T22).
        /// </summary>
        private const string SingleInstanceMessage_OtherAccount = "Another Windows account blocks DiGi Node";

        /// <summary>
        /// The one message the activation pipe accepts; it answers with the running tray's session id (D44).
        /// </summary>
        private const string SingleInstanceActivateMessage = "activate";

        /// <summary>
        /// The system tray icon used for application notifications and interaction.
        /// <para>Set its tooltip through <see cref="TooltipText"/>, not <c>NotifyIcon.Text</c>: the hover popup clears and restores the tooltip and would overwrite a direct assignment.</para>
        /// </summary>
        protected readonly NotifyIcon? NotifyIcon;
        private readonly TrayApplicationContextOptions trayApplicationContextOptions;
        private readonly TWindow? window;
        private readonly Dispatcher dispatcher;
        private bool isExiting;
        private WindowState windowState_Restore = WindowState.Normal;
        private string tooltipText;

        /// <summary>
        /// The mutex of the single-instance guard, held for the lifetime of the first instance; <see langword="null"/> when the guard is off or the start was refused.
        /// </summary>
        private Mutex? mutex_SingleInstance;

        /// <summary>
        /// The handle of the activation pipe the first instance listens on; closed when the process ends.
        /// </summary>
        private SafePipeHandle? pipeHandle_SingleInstance;

        /// <summary>
        /// The message the single-instance guard produced, shown by <see cref="ShowSingleInstanceMessage"/> once the constructor has set its flags.
        /// </summary>
        private string? singleInstanceMessage;

        /// <summary>
        /// How many times a second start asked this instance to activate its window.
        /// </summary>
        private int singleInstanceActivateCount;

        private readonly DispatcherTimer dispatcherTimer_Animation;
        private Icon? icon_Static;
        private List<Icon>? icons_Animation;
        private int animationIndex;

        private readonly DispatcherTimer dispatcherTimer_Indicator;
        private System.Drawing.Color? color_Indicator;
        private bool indicatorVisible;
        private bool indicatorBlinks = true;
        private bool indicatorShown = true;
        private Icon? icon_Static_Indicator;
        private List<Icon>? icons_Animation_Indicator;

        private System.Windows.Controls.Primitives.Popup? popup_Hover;
        private System.Windows.Controls.TextBlock? textBlock_Hover;
        private readonly DispatcherTimer dispatcherTimer_Hover;
        private System.Drawing.Point point_Hover;

        /// <summary>
        /// Initializes a new instance of the <see cref="TrayApplicationContext{TWindow}"/> class.
        /// <para>Must be created on the UI thread: the icon animation and hover timers are bound to its dispatcher.</para>
        /// <para>With <see cref="TrayApplicationContextOptions.SingleInstanceName"/> the single-instance guard runs first, before the icon and the window exist: it takes the mutex, activates a tray that is already running for this Windows user or refuses the start (D44). See <see cref="IsSecondaryInstance"/> and <see cref="IsBlockedByAnotherAccount"/>.</para>
        /// <para>With <see cref="TrayApplicationContextOptions.ShowWindowOnStartup"/> the window is shown once the dispatcher pumps after construction, never inside the constructor, so a derived constructor always runs before the window appears.</para>
        /// </summary>
        /// <param name="text">The tooltip shown when hovering over the tray icon; trimmed to 127 characters, the Windows limit.</param>
        /// <param name="trayApplicationContextOptions">The behaviour switches; <see langword="null"/> uses the defaults of <see cref="TrayApplicationContextOptions"/>.</param>
        public TrayApplicationContext(string text, TrayApplicationContextOptions? trayApplicationContextOptions = null)
        {
            this.trayApplicationContextOptions = trayApplicationContextOptions ?? new TrayApplicationContextOptions();
            tooltipText = TrimTooltipText(text);
            dispatcher = Dispatcher.CurrentDispatcher;

            // 1. Setup the timers first: nothing starts them until the tray exists, and assigning them here lets the
            //    guard below return - before the icon and the window exist - with every field assigned.
            //    Setup icon animation (created on the UI thread, so its ticks run there too)
            dispatcherTimer_Animation = new DispatcherTimer(DispatcherPriority.Normal) { Interval = TimeSpan.FromMilliseconds(250) };
            dispatcherTimer_Animation.Tick += OnAnimationTick;

            dispatcherTimer_Indicator = new DispatcherTimer(DispatcherPriority.Normal) { Interval = TimeSpan.FromSeconds(1) };
            dispatcherTimer_Indicator.Tick += OnIndicatorTick;

            //    Setup hover popup refresh (the popup itself is built on the first hover, see EnsureHoverPopup)
            dispatcherTimer_Hover = new DispatcherTimer(DispatcherPriority.Normal) { Interval = this.trayApplicationContextOptions.HoverRefreshInterval };
            dispatcherTimer_Hover.Tick += OnHoverTick;

            // 2. Single-instance guard (D44): it takes the mutex and opens the activation pipe before anything of
            //    this tray exists, so a second start - and a start another Windows account blocks - creates no icon
            //    and no window. The message it produced is shown once its flags are set.
            if (!SingleInstanceGuard())
            {
                if (singleInstanceMessage is not null)
                {
                    ShowSingleInstanceMessage(singleInstanceMessage);
                }

                return;
            }

            // 3. Setup Context Menu
            ContextMenuStrip contextMenuStrip = new ();
            contextMenuStrip.Items.Add("Open", null, (object? s, EventArgs e) => ShowWindow());
            contextMenuStrip.Items.Add("-");
            contextMenuStrip.Items.Add("Exit", null, (object? s, EventArgs e) => ExitApplication());
            contextMenuStrip.Opening += (object? s, System.ComponentModel.CancelEventArgs e) => CloseHover();

            // 4. Setup NotifyIcon
            NotifyIcon = new NotifyIcon()
            {
                Icon = Icon.ExtractAssociatedIcon(System.Windows.Forms.Application.ExecutablePath),
                ContextMenuStrip = contextMenuStrip,
                Visible = true,
                Text = tooltipText
            };

            NotifyIcon.DoubleClick += (object? s, EventArgs e) => ShowWindow();
            NotifyIcon.MouseMove += OnNotifyIconMouseMove;

            icon_Static = NotifyIcon.Icon;

            // 5. Setup window
            window = GetWindow();
            if (window is not null)
            {
                windowState_Restore = window.WindowState == WindowState.Minimized ? WindowState.Normal : window.WindowState;

                window.Closing += OnWindowClosing;
                window.StateChanged += OnWindowStateChanged;
                window.Deactivated += OnWindowDeactivated;

                // Deferred, never shown from the constructor: the derived constructor must finish first, and a Show that
                // throws (DiGi-Organization/DiGi.GIS.PostgreSQL.UI#43) must not abort the construction of the context.
                if (this.trayApplicationContextOptions.ShowWindowOnStartup)
                {
                    window.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(ShowWindow));
                }
            }
        }

        /// <summary>
        /// When overridden in a derived class, returns the window instance associated with this application context.
        /// <para>Called from the base constructor, before the derived constructor body runs: it must not depend on state that body assigns.</para>
        /// </summary>
        /// <returns>The <typeparamref name="TWindow"/> instance.</returns>
        protected abstract TWindow GetWindow();

        /// <summary>
        /// Gets the window managed by this context, or <see langword="null"/> when <see cref="GetWindow"/> returned none.
        /// </summary>
        protected TWindow? Window => window;

        /// <summary>
        /// Gets the behaviour switches this context was created with.
        /// </summary>
        protected TrayApplicationContextOptions TrayApplicationContextOptions => trayApplicationContextOptions;

        /// <summary>
        /// Gets a value indicating whether this context is a second or later start while another tray of this Windows user is already running: it created no icon and no window, and startup code shuts the process down when it is <see langword="true"/> (D44).
        /// <para>Also <see langword="true"/> when the running tray answered with another Windows session's id; <see cref="ShowSingleInstanceMessage"/> then showed that message instead of an activation.</para>
        /// </summary>
        public bool IsSecondaryInstance { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the start was refused because an existing single-instance object belongs to another Windows account or refused access: it created no icon and no window, logged at Error and said <see cref="SingleInstanceMessage_OtherAccount"/>; startup code shuts the process down when it is <see langword="true"/> (D44, DiGi.Node 07 T22).
        /// </summary>
        public bool IsBlockedByAnotherAccount { get; private set; }

        /// <summary>
        /// Shows the message the single-instance guard produced for a start that must not continue - a second start in another Windows session, or a start another Windows account blocked.
        /// <para>Called from the base constructor, before the derived constructor body runs: an override must not read state that body assigns, only record the message. The default shows a message box.</para>
        /// </summary>
        /// <param name="message">The message to show.</param>
        protected virtual void ShowSingleInstanceMessage(string message)
        {
            System.Windows.Forms.MessageBox.Show(message);
        }

        /// <summary>
        /// Gets the mutex of the single-instance guard, or <see langword="null"/> when the guard is off or the start was refused. For the facts.
        /// </summary>
        internal Mutex? SingleInstanceMutex => mutex_SingleInstance;

        /// <summary>
        /// Gets the pipe name the first instance listens on, <c>&lt;name&gt;-&lt;user SID&gt;</c>, or <see langword="null"/> when the guard is off. For the facts.
        /// </summary>
        internal string? SingleInstancePipeName { get; private set; }

        /// <summary>
        /// Gets the pipe mode the activation pipe was created with, or 0 when it was not created. For the facts.
        /// </summary>
        internal int SingleInstancePipeMode { get; private set; }

        /// <summary>
        /// Gets a value indicating whether the activation pipe is open and its listener running. For the facts.
        /// </summary>
        internal bool SingleInstancePipeListening { get; private set; }

        /// <summary>
        /// Gets how many times a second start asked this instance to bring its window forward. For the facts.
        /// </summary>
        internal int SingleInstanceActivateCount => singleInstanceActivateCount;

        /// <summary>
        /// Gets a value indicating whether the tray icon is currently cycling through the animation icons.
        /// </summary>
        protected bool IsAnimated => dispatcherTimer_Animation.IsEnabled;

        /// <summary>
        /// Gets or sets the native tooltip shown when hovering over the tray icon while <see cref="GetHoverText"/> returns <see langword="null"/>.
        /// <para>Trimmed to 127 characters, the Windows limit. Must be set on the UI thread.</para>
        /// </summary>
        protected string TooltipText
        {
            get
            {
                return tooltipText;
            }

            set
            {
                tooltipText = TrimTooltipText(value);
                if (NotifyIcon is not null && !isExiting && popup_Hover?.IsOpen != true)
                {
                    NotifyIcon.Text = tooltipText;
                }
            }
        }

        /// <summary>
        /// Sets the icon shown in the tray while no animation runs.
        /// <para>Replaces the default, which is the icon associated with the executable (a single 32 px image Windows scales down for the tray); an icon loaded at <see cref="SystemInformation.SmallIconSize"/> renders sharper. The context does not take ownership: the caller keeps the icon alive and disposes it.</para>
        /// </summary>
        /// <param name="icon">The static icon; <see langword="null"/> is ignored.</param>
        protected void SetIcon(Icon? icon)
        {
            if (icon is null)
            {
                return;
            }

            Invoke(() =>
            {
                icon_Static = icon;
                UpdateIndicatorIcons();
            });
        }

        /// <summary>
        /// Sets the frames the tray icon cycles through while animated, and the time each frame is shown.
        /// <para>The context does not take ownership of the icons.</para>
        /// </summary>
        /// <param name="icons">The animation frames in display order; <see langword="null"/> or empty disables the animation.</param>
        /// <param name="interval">The time each frame is shown.</param>
        protected void SetAnimationIcons(IEnumerable<Icon>? icons, TimeSpan interval)
        {
            List<Icon>? icons_Temp = icons?.Where(x => x is not null).ToList();

            Invoke(() =>
            {
                icons_Animation = icons_Temp is null || icons_Temp.Count == 0 ? null : icons_Temp;
                animationIndex = 0;
                dispatcherTimer_Animation.Interval = interval;

                if (icons_Animation is null)
                {
                    dispatcherTimer_Animation.Stop();
                }

                UpdateIndicatorIcons();
            });
        }

        /// <summary>
        /// Starts or stops the tray icon animation; stopping restores the static icon.
        /// <para>Safe to call from any thread and idempotent, so it can be driven straight from state-change notifications. Starting does nothing until <see cref="SetAnimationIcons"/> has supplied frames.</para>
        /// </summary>
        /// <param name="animated"><see langword="true"/> to cycle the animation icons; <see langword="false"/> to show the static icon.</param>
        protected void SetAnimated(bool animated)
        {
            Invoke(() =>
            {
                if (!animated)
                {
                    StopAnimation();
                    return;
                }

                if (isExiting || icons_Animation is null || dispatcherTimer_Animation.IsEnabled)
                {
                    return;
                }

                animationIndex = 0;
                dispatcherTimer_Animation.Start();
                UpdateNotifyIcon();
            });
        }

        /// <summary>
        /// Sets the colour and blink rate of the indicator dot drawn in the top-right corner of the tray icon.
        /// <para>The dot is drawn over whichever icon is showing, static or animation frame, so it combines with <see cref="SetAnimated"/>. It is shown only while <see cref="SetIndicatorVisible"/> is <see langword="true"/>. Safe to call from any thread.</para>
        /// </summary>
        /// <param name="color">The dot colour; <see langword="null"/> removes the indicator.</param>
        /// <param name="blinkInterval">How long the dot stays on, then off; <see cref="TimeSpan.Zero"/> or less shows it steadily.</param>
        protected void SetIndicator(System.Drawing.Color? color, TimeSpan blinkInterval)
        {
            Invoke(() =>
            {
                color_Indicator = color;
                indicatorBlinks = blinkInterval > TimeSpan.Zero;
                if (indicatorBlinks)
                {
                    dispatcherTimer_Indicator.Interval = blinkInterval;
                }

                UpdateIndicatorIcons();

                // Restart so a new interval or colour takes effect at once.
                dispatcherTimer_Indicator.Stop();
                ApplyIndicator(indicatorVisible);
            });
        }

        /// <summary>
        /// Shows or hides the indicator dot configured by <see cref="SetIndicator"/>.
        /// <para>Safe to call from any thread and idempotent, so it can be driven straight from state-change notifications. Does nothing visible until <see cref="SetIndicator"/> has supplied a colour.</para>
        /// </summary>
        /// <param name="visible"><see langword="true"/> to show (and blink) the dot; <see langword="false"/> to remove it.</param>
        protected void SetIndicatorVisible(bool visible)
        {
            Invoke(() => ApplyIndicator(visible));
        }

        private void ApplyIndicator(bool visible)
        {
            indicatorVisible = visible;

            if (!visible || isExiting || color_Indicator is null || !indicatorBlinks)
            {
                dispatcherTimer_Indicator.Stop();
                indicatorShown = true;
            }
            else if (!dispatcherTimer_Indicator.IsEnabled)
            {
                // Each run starts with the dot on, so it appears the moment a task starts.
                indicatorShown = true;
                dispatcherTimer_Indicator.Start();
            }

            UpdateNotifyIcon();
        }

        private void OnIndicatorTick(object? sender, EventArgs e)
        {
            indicatorShown = !indicatorShown;
            UpdateNotifyIcon();
        }

        /// <summary>
        /// Shows the icon matching the current state: the animation frame or the static icon, with or without the indicator dot.
        /// </summary>
        private void UpdateNotifyIcon()
        {
            if (NotifyIcon is null || isExiting)
            {
                return;
            }

            bool indicator = indicatorVisible && indicatorShown && color_Indicator is not null;

            Icon? icon;
            if (dispatcherTimer_Animation.IsEnabled && icons_Animation is not null && icons_Animation.Count != 0)
            {
                int index = animationIndex % icons_Animation.Count;
                icon = indicator && icons_Animation_Indicator is not null && index < icons_Animation_Indicator.Count ? icons_Animation_Indicator[index] : icons_Animation[index];
            }
            else
            {
                icon = indicator && icon_Static_Indicator is not null ? icon_Static_Indicator : icon_Static;
            }

            if (icon is not null && !ReferenceEquals(NotifyIcon.Icon, icon))
            {
                NotifyIcon.Icon = icon;
            }
        }

        /// <summary>
        /// Rebuilds the indicator variants of the static and animation icons, then disposes the previous ones once they are no longer shown.
        /// <para>These variants are created and owned by this context, unlike the icons passed in.</para>
        /// </summary>
        private void UpdateIndicatorIcons()
        {
            Icon? icon_Static_Indicator_Old = icon_Static_Indicator;
            List<Icon>? icons_Animation_Indicator_Old = icons_Animation_Indicator;

            icon_Static_Indicator = null;
            icons_Animation_Indicator = null;

            if (color_Indicator is System.Drawing.Color color)
            {
                icon_Static_Indicator = IndicatorIcon(icon_Static, color);
                icons_Animation_Indicator = icons_Animation?.ConvertAll(x => IndicatorIcon(x, color) ?? x);
            }

            UpdateNotifyIcon();

            DisposeIndicatorIcons(icon_Static_Indicator_Old, icons_Animation_Indicator_Old);
        }

        private void DisposeIndicatorIcons(Icon? icon, List<Icon>? icons)
        {
            icon?.Dispose();
            if (icons is null)
            {
                return;
            }

            foreach (Icon icon_Temp in icons)
            {
                // An animation frame the indicator could not be drawn on is the caller's icon itself, not a copy.
                if (icons_Animation is null || !icons_Animation.Contains(icon_Temp))
                {
                    icon_Temp.Dispose();
                }
            }
        }

        private static Icon? IndicatorIcon(Icon? icon, System.Drawing.Color color)
        {
            if (icon is null)
            {
                return null;
            }

            using Bitmap bitmap = icon.ToBitmap();
            int size = Math.Min(bitmap.Width, bitmap.Height);
            int diameter = Math.Max(5, (int)Math.Round(size * 0.44));
            int border = Math.Max(1, size / 16);

            using (Graphics graphics = Graphics.FromImage(bitmap))
            {
                graphics.SmoothingMode = SmoothingMode.AntiAlias;
                using SolidBrush solidBrush_Border = new(System.Drawing.Color.White);
                using SolidBrush solidBrush = new(color);
                graphics.FillEllipse(solidBrush_Border, bitmap.Width - diameter, 0, diameter, diameter);
                graphics.FillEllipse(solidBrush, bitmap.Width - diameter + border, border, diameter - (2 * border), diameter - (2 * border));
            }

            IntPtr handle = bitmap.GetHicon();
            try
            {
                using Icon icon_Handle = Icon.FromHandle(handle);
                return (Icon)icon_Handle.Clone();
            }
            finally
            {
                Imports.DestroyIcon(handle);
            }
        }

        /// <summary>
        /// When overridden in a derived class, returns the text shown in a popup while the pointer rests on the tray icon.
        /// <para>Called on the UI thread when the pointer enters the icon and every <see cref="TrayApplicationContextOptions.HoverRefreshInterval"/> while the popup is open, so the text follows live state. Return <see langword="null"/> to show the native tooltip (<see cref="TooltipText"/>) instead; the native tooltip is limited to 127 characters, the popup is not. An exception thrown here closes the popup and is otherwise ignored, so a failing override cannot raise an error every refresh. The default returns <see langword="null"/>.</para>
        /// </summary>
        /// <returns>The popup text, or <see langword="null"/> for the native tooltip.</returns>
        protected virtual string? GetHoverText()
        {
            return null;
        }

        private static string TrimTooltipText(string? text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return string.Empty;
            }

            return text.Length <= TooltipTextMaxLength ? text : text.Substring(0, TooltipTextMaxLength);
        }

        private string? HoverText()
        {
            try
            {
                return GetHoverText();
            }
            catch (Exception exception)
            {
                Debug.WriteLine(exception);
                return null;
            }
        }

        private void OnNotifyIconMouseMove(object? sender, MouseEventArgs e)
        {
            if (NotifyIcon is null || isExiting || NotifyIcon.ContextMenuStrip?.Visible == true)
            {
                return;
            }

            point_Hover = Control.MousePosition;

            string? text_Hover = HoverText();
            if (text_Hover is null)
            {
                CloseHover();
                return;
            }

            // An empty Text suppresses the native tooltip, which would otherwise show on top of the popup.
            NotifyIcon.Text = string.Empty;

            System.Windows.Controls.Primitives.Popup popup = EnsureHoverPopup();
            if (textBlock_Hover is not null)
            {
                textBlock_Hover.Text = text_Hover;
            }

            if (!popup.IsOpen)
            {
                popup.IsOpen = true;
                dispatcherTimer_Hover.Start();
            }
        }

        /// <summary>
        /// Builds the hover popup on first use and returns it; later calls return the same instance.
        /// <para>Built lazily so constructing the context creates no WPF popup at all - nothing exists until the pointer first hovers the icon.</para>
        /// </summary>
        /// <returns>The hover popup.</returns>
        private System.Windows.Controls.Primitives.Popup EnsureHoverPopup()
        {
            if (popup_Hover is not null)
            {
                return popup_Hover;
            }

            textBlock_Hover = new System.Windows.Controls.TextBlock()
            {
                FontSize = 12,
                Foreground = System.Windows.SystemColors.InfoTextBrush,
            };

            // MousePoint lets WPF read the cursor and convert it for the monitor's DPI; it flips the popup above the
            // cursor when there is no room below, which is the case for a taskbar at the bottom of the screen.
            popup_Hover = new System.Windows.Controls.Primitives.Popup()
            {
                Child = new System.Windows.Controls.Border()
                {
                    Background = System.Windows.SystemColors.InfoBrush,
                    BorderBrush = System.Windows.SystemColors.ActiveBorderBrush,
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(8, 6, 8, 6),
                    Child = textBlock_Hover
                },
                Placement = System.Windows.Controls.Primitives.PlacementMode.MousePoint,
                StaysOpen = true,
                Focusable = false,
            };

            return popup_Hover;
        }

        private void OnHoverTick(object? sender, EventArgs e)
        {
            // NotifyIcon raises no mouse-leave; the pointer has left once it drifts further than an icon from the last MouseMove.
            System.Drawing.Point point = Control.MousePosition;
            int distance = Math.Max(Math.Abs(point.X - point_Hover.X), Math.Abs(point.Y - point_Hover.Y));
            if (distance > SystemInformation.SmallIconSize.Width)
            {
                CloseHover();
                return;
            }

            string? text_Hover = HoverText();
            if (text_Hover is null)
            {
                CloseHover();
                return;
            }

            if (textBlock_Hover is not null)
            {
                textBlock_Hover.Text = text_Hover;
            }
        }

        private void CloseHover()
        {
            dispatcherTimer_Hover.Stop();
            if (popup_Hover is not null)
            {
                popup_Hover.IsOpen = false;
            }

            if (NotifyIcon is not null && !isExiting)
            {
                NotifyIcon.Text = tooltipText;
            }
        }

        private void OnAnimationTick(object? sender, EventArgs e)
        {
            if (icons_Animation is null || icons_Animation.Count == 0)
            {
                return;
            }

            animationIndex = (animationIndex + 1) % icons_Animation.Count;
            UpdateNotifyIcon();
        }

        private void StopAnimation()
        {
            dispatcherTimer_Animation.Stop();
            UpdateNotifyIcon();
        }

        private void Invoke(Action action)
        {
            if (dispatcher.CheckAccess())
            {
                action();
            }
            else
            {
                dispatcher.BeginInvoke(action);
            }
        }

        /// <summary>
        /// Takes the single-instance mutex and opens the activation pipe for <see cref="TrayApplicationContextOptions.SingleInstanceName"/>, before anything of this tray exists (D44).
        /// <para>An abandoned mutex counts as acquired, so a start after a crash becomes the first instance. A second start of the same Windows user activates the tray that is already running instead of opening another one; an object that belongs to another Windows account or refuses access refuses the start, which is logged at Error.</para>
        /// </summary>
        /// <returns><see langword="true"/> when this context is the first instance and may build the tray; <see langword="false"/> otherwise, with <see cref="IsSecondaryInstance"/> or <see cref="IsBlockedByAnotherAccount"/> set.</returns>
        private bool SingleInstanceGuard()
        {
            string? singleInstanceName = trayApplicationContextOptions.SingleInstanceName;
            if (string.IsNullOrWhiteSpace(singleInstanceName))
            {
                // The guard is off (the default): no mutex is taken and no pipe is opened, so the behaviour is unchanged.
                return true;
            }

            string sid = WindowsIdentity.GetCurrent().User?.Value ?? string.Empty;
            string mutexName = @"Global\" + singleInstanceName + "-" + sid;
            SingleInstancePipeName = singleInstanceName + "-" + sid;

            Mutex mutex;
            bool createdNew;
            try
            {
                mutex = new Mutex(true, mutexName, out createdNew);
            }
            catch (UnauthorizedAccessException exception)
            {
                // Access refused: another Windows account owns the mutex (DiGi.Node 07 T22).
                return RefuseStart(mutexName, exception.Message);
            }
            catch (IOException exception)
            {
                return RefuseStart(mutexName, exception.Message);
            }

            mutex_SingleInstance = mutex;

            if (!createdNew)
            {
                if (!IsOwnedByCurrentUser(mutex))
                {
                    return RefuseStart(mutexName, "it belongs to another Windows account");
                }

                bool acquired;
                try
                {
                    acquired = mutex.WaitOne(TimeSpan.Zero);
                }
                catch (AbandonedMutexException)
                {
                    // The holder died without releasing it: the abandoned mutex counts as acquired (D44).
                    acquired = true;
                }
                catch (UnauthorizedAccessException exception)
                {
                    return RefuseStart(mutexName, exception.Message);
                }

                if (!acquired)
                {
                    // Another tray of this Windows user is running: ask it to bring its window forward.
                    ActivateRunningInstance();
                    return false;
                }
            }

            return StartActivationPipe();
        }

        /// <summary>
        /// Refuses the start: no icon and no window are created, the mutex is released, the reason is logged at Error and <see cref="SingleInstanceMessage_OtherAccount"/> is shown (D44, DiGi.Node 07 T22).
        /// </summary>
        /// <param name="objectName">The mutex or pipe the refusal is about.</param>
        /// <param name="reason">Why it was refused.</param>
        /// <returns>Always <see langword="false"/>, so the caller returns it.</returns>
        private bool RefuseStart(string objectName, string reason)
        {
            IsBlockedByAnotherAccount = true;
            singleInstanceMessage = SingleInstanceMessage_OtherAccount;

            mutex_SingleInstance?.Dispose();
            mutex_SingleInstance = null;

            Serilog.Modify.Log(Serilog.Enums.LogEventLevel.Error, "{Type}: the tray did not start, {Object} was refused: {Reason}", nameof(TrayApplicationContext<TWindow>), objectName, reason);

            return false;
        }

        /// <summary>
        /// Reads the owner of the open mutex and tells whether it is the current Windows user; a mutex of another account is refused even when it could be opened (DiGi.Node 07 T22).
        /// </summary>
        /// <param name="mutex">The open mutex.</param>
        /// <returns><see langword="true"/> when this user owns it or the owner could not be read as another account's.</returns>
        private static bool IsOwnedByCurrentUser(Mutex mutex)
        {
            SecurityIdentifier? securityIdentifier = WindowsIdentity.GetCurrent().User;
            if (securityIdentifier is null)
            {
                return false;
            }

            IntPtr securityDescriptor = IntPtr.Zero;
            try
            {
                uint result = Imports.GetSecurityInfo(mutex.SafeWaitHandle, Imports.SeKernelObject, Imports.OwnerSecurityInformation, out IntPtr owner, out _, out _, out _, out securityDescriptor);
                if (result != 0 || owner == IntPtr.Zero)
                {
                    // The owner could not be read: refuse rather than activate something that is not ours.
                    return false;
                }

                return new SecurityIdentifier(owner) == securityIdentifier;
            }
            finally
            {
                if (securityDescriptor != IntPtr.Zero)
                {
                    _ = Imports.LocalFree(securityDescriptor);
                }
            }
        }

        /// <summary>
        /// Opens the activation pipe of this first instance: one instance that another instance cannot take, a security descriptor that admits the current user only, and <see cref="Imports.PipeRejectRemoteClients"/>, so neither another Windows account nor another machine can connect (D44, DiGi.Node 07 T22).
        /// </summary>
        /// <returns><see langword="true"/> when the pipe is open and listening; otherwise the start is refused through <see cref="RefuseStart"/>.</returns>
        private bool StartActivationPipe()
        {
            string fullPipeName = "\\\\.\\pipe\\" + (SingleInstancePipeName ?? string.Empty);

            SecurityIdentifier? securityIdentifier = WindowsIdentity.GetCurrent().User;
            if (SingleInstancePipeName is null || securityIdentifier is null)
            {
                return RefuseStart(fullPipeName, "the current Windows user could not be identified");
            }

            PipeSecurity pipeSecurity = new();
            pipeSecurity.AddAccessRule(new PipeAccessRule(securityIdentifier, PipeAccessRights.FullControl, AccessControlType.Allow));

            byte[] securityDescriptor_Bytes = pipeSecurity.GetSecurityDescriptorBinaryForm();
            IntPtr securityDescriptor = Marshal.AllocHGlobal(securityDescriptor_Bytes.Length);
            Marshal.Copy(securityDescriptor_Bytes, 0, securityDescriptor, securityDescriptor_Bytes.Length);

            try
            {
                Imports.SecurityAttributes securityAttributes = new() { Length = Marshal.SizeOf<Imports.SecurityAttributes>(), SecurityDescriptor = securityDescriptor, InheritHandle = false };

                SingleInstancePipeMode = Imports.PipeRejectRemoteClients;

                SafePipeHandle pipeHandle = Imports.CreateNamedPipeW(fullPipeName, Imports.PipeAccessDuplex | Imports.FirstPipeInstance, Imports.PipeRejectRemoteClients, 1, 0, 0, 0, ref securityAttributes);
                if (pipeHandle.IsInvalid)
                {
                    int error = Marshal.GetLastWin32Error();
                    pipeHandle.Dispose();

                    // FirstPipeInstance makes an existing pipe a failure: somebody else holds the name (T22).
                    return RefuseStart(fullPipeName, $"CreateNamedPipe failed with Win32 error {error}; {DescribeObjectOwner(fullPipeName)}");
                }

                pipeHandle_SingleInstance = pipeHandle;
                SingleInstancePipeListening = true;

                Thread thread_Listener = new(RunActivationPipe) { IsBackground = true };
                thread_Listener.Start();

                return true;
            }
            finally
            {
                // CreateNamedPipe copied the descriptor into the pipe, so the buffer is only needed for the call.
                Marshal.FreeHGlobal(securityDescriptor);
            }
        }

        /// <summary>
        /// Reads who owns a named object, for the line that refuses a start: another account's name is the reason, an unreadable owner is stated as such (DiGi.Node 07 T22).
        /// </summary>
        /// <param name="objectName">The full pipe name.</param>
        /// <returns>The owner as text.</returns>
        private static string DescribeObjectOwner(string objectName)
        {
            IntPtr securityDescriptor = IntPtr.Zero;
            try
            {
                uint result = Imports.GetNamedSecurityInfo(objectName, Imports.SeFile, Imports.OwnerSecurityInformation, out IntPtr owner, out _, out _, out _, out securityDescriptor);
                if (result != 0 || owner == IntPtr.Zero)
                {
                    return "its owner could not be read";
                }

                SecurityIdentifier securityIdentifier = new(owner);
                SecurityIdentifier? securityIdentifier_Current = WindowsIdentity.GetCurrent().User;
                return securityIdentifier_Current is null || securityIdentifier != securityIdentifier_Current ? "its owner is " + securityIdentifier.Value : "its owner is this Windows user";
            }
            finally
            {
                if (securityDescriptor != IntPtr.Zero)
                {
                    _ = Imports.LocalFree(securityDescriptor);
                }
            }
        }

        /// <summary>
        /// Listens on the activation pipe: every second start gets one answer - this tray's session id - and is turned into <see cref="ShowWindow"/> on the dispatcher (D44).
        /// <para>Runs on a background thread for the lifetime of the process; a closed handle ends it.</para>
        /// </summary>
        private void RunActivationPipe()
        {
            SafePipeHandle? pipeHandle = pipeHandle_SingleInstance;
            if (pipeHandle is null)
            {
                return;
            }

            byte[] buffer = new byte[64];
            while (true)
            {
                try
                {
                    if (!Imports.ConnectNamedPipe(pipeHandle, IntPtr.Zero) && Marshal.GetLastWin32Error() != Imports.ErrorPipeConnected)
                    {
                        // The pipe was closed as the process ends.
                        return;
                    }

                    if (Imports.ReadFile(pipeHandle, buffer, buffer.Length, out int read, IntPtr.Zero) && read > 0 && System.Text.Encoding.UTF8.GetString(buffer, 0, read) == SingleInstanceActivateMessage)
                    {
                        Interlocked.Increment(ref singleInstanceActivateCount);

                        byte[] reply = System.Text.Encoding.UTF8.GetBytes(SessionId);
                        _ = Imports.WriteFile(pipeHandle, reply, reply.Length, out _, IntPtr.Zero);

                        Invoke(() => ShowWindow());
                    }

                    Imports.DisconnectNamedPipe(pipeHandle);
                }
                catch
                {
                    // The handle is gone: the process is shutting down.
                    return;
                }
            }
        }

        /// <summary>
        /// Asks the tray that is already running to bring its window forward, and decides what this second start reports: the same Windows session activates silently, another one shows <see cref="SingleInstanceMessage_OtherSession"/> instead (D44).
        /// <para><see cref="IsSecondaryInstance"/> is set either way, so startup code shuts this process down and never a second tray appears. The first instance may still be between the mutex and its pipe, so the connection is retried briefly; without an answer this start stays secondary and silent rather than opening a second tray.</para>
        /// </summary>
        private void ActivateRunningInstance()
        {
            IsSecondaryInstance = true;

            string? pipeName = SingleInstancePipeName;
            if (string.IsNullOrEmpty(pipeName))
            {
                return;
            }

            for (int attempt = 0; attempt < 10; attempt++)
            {
                try
                {
                    using NamedPipeClientStream namedPipeClientStream = new(".", pipeName, PipeDirection.InOut);
                    namedPipeClientStream.Connect(200);

                    byte[] message = System.Text.Encoding.UTF8.GetBytes(SingleInstanceActivateMessage);
                    namedPipeClientStream.Write(message, 0, message.Length);
                    namedPipeClientStream.Flush();

                    byte[] reply = new byte[32];
                    Task<int> task_Read = namedPipeClientStream.ReadAsync(reply, 0, reply.Length);
                    if (!task_Read.Wait(500))
                    {
                        // Nothing answers: observe the pending read, then leave this start secondary and silent.
                        _ = task_Read.ContinueWith(task => _ = task.Exception, TaskContinuationOptions.OnlyOnFaulted | TaskContinuationOptions.ExecuteSynchronously);
                        return;
                    }

                    if (System.Text.Encoding.UTF8.GetString(reply, 0, task_Read.Result) != SessionId)
                    {
                        // The running tray is in another Windows session: say so instead of activating a window.
                        singleInstanceMessage = SingleInstanceMessage_OtherSession;
                    }

                    return;
                }
                catch (Exception exception) when (exception is TimeoutException or IOException or UnauthorizedAccessException)
                {
                    // The first instance may just be starting up: try again a few times before giving up.
                    Thread.Sleep(100);
                }
            }
        }

        /// <summary>
        /// The Windows session this tray runs in; the activation pipe answers with it, so a second start can tell a tray of its own session from one of another.
        /// </summary>
        private static string SessionId => Process.GetCurrentProcess().SessionId.ToString(CultureInfo.InvariantCulture);

        private void ShowWindow()
        {
            if (window == null || isExiting)
            {
                return;
            }

            // Restore before showing so a window hidden while minimised does not come back minimised.
            if (window.WindowState == WindowState.Minimized)
            {
                window.WindowState = windowState_Restore;
            }

            if (!window.IsVisible)
            {
                window.Show();
            }

            window.Activate();
        }

        private void OnWindowStateChanged(object? sender, EventArgs e)
        {
            if (window == null)
            {
                return;
            }

            if (window.WindowState != WindowState.Minimized)
            {
                windowState_Restore = window.WindowState;
                return;
            }

            if (trayApplicationContextOptions.HideOnMinimize)
            {
                window.Hide();
            }
        }

        private void OnWindowDeactivated(object? sender, EventArgs e)
        {
            if (!trayApplicationContextOptions.HideOnDeactivate || window == null || !window.IsVisible)
            {
                return;
            }

            // Using Dispatcher to wait for the OS to update the Foreground Window
            window.Dispatcher.BeginInvoke(new Action(() =>
            {
                if (window == null || !window.IsVisible)
                {
                    return;
                }

                IntPtr foregroundHandle = Imports.GetForegroundWindow();
                if (foregroundHandle == IntPtr.Zero)
                {
                    return;
                }

                _ = Imports.GetWindowThreadProcessId(foregroundHandle, out uint foregroundProcessId);
                uint currentProcessId = (uint)Environment.ProcessId;

                // Only hide if the new active window belongs to a different process
                // (e.g. user clicked on Desktop, Taskbar or another App)
                if (foregroundProcessId != currentProcessId)
                {
                    window.Hide();
                }
            }), DispatcherPriority.Background);
        }

        private void OnWindowClosing(object? sender, System.ComponentModel.CancelEventArgs e)
        {
            if (!isExiting)
            {
                e.Cancel = true;
                window?.Hide();
            }
        }

        private void ExitApplication()
        {
            isExiting = true;
            dispatcherTimer_Animation.Stop();
            dispatcherTimer_Indicator.Stop();
            dispatcherTimer_Hover.Stop();
            if (popup_Hover is not null)
            {
                popup_Hover.IsOpen = false;
            }

            if (NotifyIcon != null)
            {
                NotifyIcon.Visible = false;
                NotifyIcon.Dispose();
            }

            DisposeIndicatorIcons(icon_Static_Indicator, icons_Animation_Indicator);
            icon_Static_Indicator = null;
            icons_Animation_Indicator = null;

            if (window != null)
            {
                window.Closing -= OnWindowClosing;
                window.Close();
            }

            System.Windows.Application.Current.Shutdown();
        }
    }
}
