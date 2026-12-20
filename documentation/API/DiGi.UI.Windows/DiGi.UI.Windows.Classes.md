#### [DiGi\.UI\.Windows](DiGi.UI.Windows.Overview.md 'DiGi\.UI\.Windows\.Overview')

## DiGi\.UI\.Windows\.Classes Namespace
### Classes

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_'></a>

## TrayApplicationContext\<TWindow\> Class

Provides a base application context for applications that reside in the system tray and manage a specific window type\.

Window behaviour (show on startup, hide on Minimise, hide on focus loss, hover refresh) is chosen per application through [TrayApplicationContextOptions](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.TrayApplicationContextOptions 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.TrayApplicationContextOptions'). The tray icon can be replaced ([SetIcon\(Icon\)](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SetIcon(System.Drawing.Icon) 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.SetIcon\(System\.Drawing\.Icon\)')), animated ([SetAnimationIcons\(IEnumerable&lt;Icon&gt;, TimeSpan\)](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SetAnimationIcons(System.Collections.Generic.IEnumerable_System.Drawing.Icon_,System.TimeSpan) 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.SetAnimationIcons\(System\.Collections\.Generic\.IEnumerable\<System\.Drawing\.Icon\>, System\.TimeSpan\)'), [SetAnimated\(bool\)](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SetAnimated(bool) 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.SetAnimated\(bool\)')) and marked with a blinking indicator dot ([SetIndicator\(Nullable&lt;Color&gt;, TimeSpan\)](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SetIndicator(System.Nullable_System.Drawing.Color_,System.TimeSpan) 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.SetIndicator\(System\.Nullable\<System\.Drawing\.Color\>, System\.TimeSpan\)'), [SetIndicatorVisible\(bool\)](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SetIndicatorVisible(bool) 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.SetIndicatorVisible\(bool\)')), and the hover tooltip can be replaced by live text ([GetHoverText\(\)](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.GetHoverText() 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.GetHoverText\(\)')); all four are opt-in and leave the default tray icon and tooltip untouched when unused.

```csharp
public abstract class TrayApplicationContext<TWindow> : System.Windows.Forms.ApplicationContext
    where TWindow : System.Windows.Window
```
#### Type parameters

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.TWindow'></a>

`TWindow`

The type of the Window managed by this context, which must inherit from [Window](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.Window 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.Window')\.

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → [System\.Windows\.Forms\.ApplicationContext](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.applicationcontext 'System\.Windows\.Forms\.ApplicationContext') → TrayApplicationContext\<TWindow\>
### Constructors

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.TrayApplicationContext(string,DiGi.UI.Windows.Classes.TrayApplicationContextOptions)'></a>

## TrayApplicationContext\(string, TrayApplicationContextOptions\) Constructor

Initializes a new instance of the [TrayApplicationContext&lt;TWindow&gt;](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_ 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>') class\.

Must be created on the UI thread: the icon animation and hover timers are bound to its dispatcher.

With [SingleInstanceName](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContextOptions.SingleInstanceName 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContextOptions\.SingleInstanceName') the single-instance guard runs first, before the icon and the window exist: it takes the mutex, activates a tray that is already running for this Windows user or refuses the start (D44). See [IsSecondaryInstance](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.IsSecondaryInstance 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.IsSecondaryInstance') and [IsBlockedByAnotherAccount](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.IsBlockedByAnotherAccount 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.IsBlockedByAnotherAccount').

With [ShowWindowOnStartup](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContextOptions.ShowWindowOnStartup 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContextOptions\.ShowWindowOnStartup') the window is shown once the dispatcher pumps after construction, never inside the constructor, so a derived constructor always runs before the window appears.

```csharp
public TrayApplicationContext(string text, DiGi.UI.Windows.Classes.TrayApplicationContextOptions? trayApplicationContextOptions=null);
```
#### Parameters

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.TrayApplicationContext(string,DiGi.UI.Windows.Classes.TrayApplicationContextOptions).text'></a>

`text` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The tooltip shown when hovering over the tray icon; trimmed to 127 characters, the Windows limit\.

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.TrayApplicationContext(string,DiGi.UI.Windows.Classes.TrayApplicationContextOptions).trayApplicationContextOptions'></a>

`trayApplicationContextOptions` [TrayApplicationContextOptions](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContextOptions 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContextOptions')

The behaviour switches; [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') uses the defaults of [TrayApplicationContextOptions](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.TrayApplicationContextOptions 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.TrayApplicationContextOptions')\.
### Fields

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.mutex_SingleInstance'></a>

## TrayApplicationContext\<TWindow\>\.mutex\_SingleInstance Field

The mutex of the single\-instance guard, held for the lifetime of the first instance; [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') when the guard is off or the start was refused\.

```csharp
private Mutex? mutex_SingleInstance;
```

#### Field Value
[System\.Threading\.Mutex](https://learn.microsoft.com/en-us/dotnet/api/system.threading.mutex 'System\.Threading\.Mutex')

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.NotifyIcon'></a>

## TrayApplicationContext\<TWindow\>\.NotifyIcon Field

The system tray icon used for application notifications and interaction\.

Set its tooltip through [TooltipText](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.TooltipText 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.TooltipText'), not `NotifyIcon.Text`: the hover popup clears and restores the tooltip and would overwrite a direct assignment.

```csharp
protected readonly NotifyIcon? NotifyIcon;
```

#### Field Value
[System\.Windows\.Forms\.NotifyIcon](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.notifyicon 'System\.Windows\.Forms\.NotifyIcon')

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.pipeHandle_SingleInstance'></a>

## TrayApplicationContext\<TWindow\>\.pipeHandle\_SingleInstance Field

The handle of the activation pipe the first instance listens on; closed when the process ends\.

```csharp
private SafePipeHandle? pipeHandle_SingleInstance;
```

#### Field Value
[Microsoft\.Win32\.SafeHandles\.SafePipeHandle](https://learn.microsoft.com/en-us/dotnet/api/microsoft.win32.safehandles.safepipehandle 'Microsoft\.Win32\.SafeHandles\.SafePipeHandle')

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.singleInstanceActivateCount'></a>

## TrayApplicationContext\<TWindow\>\.singleInstanceActivateCount Field

How many times a second start asked this instance to activate its window\.

```csharp
private int singleInstanceActivateCount;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SingleInstanceActivateMessage'></a>

## TrayApplicationContext\<TWindow\>\.SingleInstanceActivateMessage Field

The one message the activation pipe accepts; it answers with the running tray's session id \(D44\)\.

```csharp
private const string SingleInstanceActivateMessage = "activate";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.singleInstanceMessage'></a>

## TrayApplicationContext\<TWindow\>\.singleInstanceMessage Field

The message the single\-instance guard produced, shown by [ShowSingleInstanceMessage\(string\)](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.ShowSingleInstanceMessage(string) 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.ShowSingleInstanceMessage\(string\)') once the constructor has set its flags\.

```csharp
private string? singleInstanceMessage;
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SingleInstanceMessage_OtherAccount'></a>

## TrayApplicationContext\<TWindow\>\.SingleInstanceMessage\_OtherAccount Field

The message a start gets when an existing single\-instance object belongs to another Windows account or refused access \(D44, DiGi\.Node 07 T22\)\.

```csharp
private const string SingleInstanceMessage_OtherAccount = "Another Windows account blocks DiGi Node";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SingleInstanceMessage_OtherSession'></a>

## TrayApplicationContext\<TWindow\>\.SingleInstanceMessage\_OtherSession Field

The message a second start gets when the running tray answered with another Windows session id \(D44\)\.

```csharp
private const string SingleInstanceMessage_OtherSession = "DiGi Node is already running in another Windows session";
```

#### Field Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.TooltipTextMaxLength'></a>

## TrayApplicationContext\<TWindow\>\.TooltipTextMaxLength Field

The longest text Windows accepts as a tray tooltip; [NotifyIcon](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.NotifyIcon 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.NotifyIcon') throws above it\.

```csharp
private const int TooltipTextMaxLength = 127;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')
### Properties

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.IsAnimated'></a>

## TrayApplicationContext\<TWindow\>\.IsAnimated Property

Gets a value indicating whether the tray icon is currently cycling through the animation icons\.

```csharp
protected bool IsAnimated { protected get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.IsBlockedByAnotherAccount'></a>

## TrayApplicationContext\<TWindow\>\.IsBlockedByAnotherAccount Property

Gets a value indicating whether the start was refused because an existing single\-instance object belongs to another Windows account or refused access: it created no icon and no window, logged at Error and said [SingleInstanceMessage\_OtherAccount](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SingleInstanceMessage_OtherAccount 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.SingleInstanceMessage\_OtherAccount'); startup code shuts the process down when it is [true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') \(D44, DiGi\.Node 07 T22\)\.

```csharp
public bool IsBlockedByAnotherAccount { get; private set; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.IsSecondaryInstance'></a>

## TrayApplicationContext\<TWindow\>\.IsSecondaryInstance Property

Gets a value indicating whether this context is a second or later start while another tray of this Windows user is already running: it created no icon and no window, and startup code shuts the process down when it is [true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') \(D44\)\.

Also [true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') when the running tray answered with another Windows session's id; [ShowSingleInstanceMessage\(string\)](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.ShowSingleInstanceMessage(string) 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.ShowSingleInstanceMessage\(string\)') then showed that message instead of an activation.

```csharp
public bool IsSecondaryInstance { get; private set; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SessionId'></a>

## TrayApplicationContext\<TWindow\>\.SessionId Property

The Windows session this tray runs in; the activation pipe answers with it, so a second start can tell a tray of its own session from one of another\.

```csharp
private static string SessionId { private get; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SingleInstanceActivateCount'></a>

## TrayApplicationContext\<TWindow\>\.SingleInstanceActivateCount Property

Gets how many times a second start asked this instance to bring its window forward\. For the facts\.

```csharp
internal int SingleInstanceActivateCount { internal get; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SingleInstanceMutex'></a>

## TrayApplicationContext\<TWindow\>\.SingleInstanceMutex Property

Gets the mutex of the single\-instance guard, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') when the guard is off or the start was refused\. For the facts\.

```csharp
internal System.Threading.Mutex? SingleInstanceMutex { internal get; }
```

#### Property Value
[System\.Threading\.Mutex](https://learn.microsoft.com/en-us/dotnet/api/system.threading.mutex 'System\.Threading\.Mutex')

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SingleInstancePipeListening'></a>

## TrayApplicationContext\<TWindow\>\.SingleInstancePipeListening Property

Gets a value indicating whether the activation pipe is open and its listener running\. For the facts\.

```csharp
internal bool SingleInstancePipeListening { internal get; private set; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SingleInstancePipeMode'></a>

## TrayApplicationContext\<TWindow\>\.SingleInstancePipeMode Property

Gets the pipe mode the activation pipe was created with, or 0 when it was not created\. For the facts\.

```csharp
internal int SingleInstancePipeMode { internal get; private set; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SingleInstancePipeName'></a>

## TrayApplicationContext\<TWindow\>\.SingleInstancePipeName Property

Gets the pipe name the first instance listens on, `<name>-<user SID>`, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') when the guard is off\. For the facts\.

```csharp
internal string? SingleInstancePipeName { internal get; private set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.TooltipText'></a>

## TrayApplicationContext\<TWindow\>\.TooltipText Property

Gets or sets the native tooltip shown when hovering over the tray icon while [GetHoverText\(\)](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.GetHoverText() 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.GetHoverText\(\)') returns [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null')\.

Trimmed to 127 characters, the Windows limit. Must be set on the UI thread.

```csharp
protected string TooltipText { protected get; protected set; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.TrayApplicationContextOptions'></a>

## TrayApplicationContext\<TWindow\>\.TrayApplicationContextOptions Property

Gets the behaviour switches this context was created with\.

```csharp
protected DiGi.UI.Windows.Classes.TrayApplicationContextOptions TrayApplicationContextOptions { protected get; }
```

#### Property Value
[TrayApplicationContextOptions](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContextOptions 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContextOptions')

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.Window'></a>

## TrayApplicationContext\<TWindow\>\.Window Property

Gets the window managed by this context, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') when [GetWindow\(\)](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.GetWindow() 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.GetWindow\(\)') returned none\.

```csharp
protected TWindow? Window { protected get; }
```

#### Property Value
[TWindow](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.TWindow 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.TWindow')
### Methods

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.ActivateRunningInstance()'></a>

## TrayApplicationContext\<TWindow\>\.ActivateRunningInstance\(\) Method

Asks the tray that is already running to bring its window forward, and decides what this second start reports: the same Windows session activates silently, another one shows [SingleInstanceMessage\_OtherSession](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SingleInstanceMessage_OtherSession 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.SingleInstanceMessage\_OtherSession') instead \(D44\)\.

[IsSecondaryInstance](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.IsSecondaryInstance 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.IsSecondaryInstance') is set either way, so startup code shuts this process down and never a second tray appears. The first instance may still be between the mutex and its pipe, so the connection is retried briefly; without an answer this start stays secondary and silent rather than opening a second tray.

```csharp
private void ActivateRunningInstance();
```

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.DescribeObjectOwner(string)'></a>

## TrayApplicationContext\<TWindow\>\.DescribeObjectOwner\(string\) Method

Reads who owns a named object, for the line that refuses a start: another account's name is the reason, an unreadable owner is stated as such \(DiGi\.Node 07 T22\)\.

```csharp
private static string DescribeObjectOwner(string objectName);
```
#### Parameters

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.DescribeObjectOwner(string).objectName'></a>

`objectName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The full pipe name\.

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The owner as text\.

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.EnsureHoverPopup()'></a>

## TrayApplicationContext\<TWindow\>\.EnsureHoverPopup\(\) Method

Builds the hover popup on first use and returns it; later calls return the same instance\.

Built lazily so constructing the context creates no WPF popup at all - nothing exists until the pointer first hovers the icon.

```csharp
private System.Windows.Controls.Primitives.Popup EnsureHoverPopup();
```

#### Returns
[System\.Windows\.Controls\.Primitives\.Popup](https://learn.microsoft.com/en-us/dotnet/api/system.windows.controls.primitives.popup 'System\.Windows\.Controls\.Primitives\.Popup')  
The hover popup\.

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.GetHoverText()'></a>

## TrayApplicationContext\<TWindow\>\.GetHoverText\(\) Method

When overridden in a derived class, returns the text shown in a popup while the pointer rests on the tray icon\.

Called on the UI thread when the pointer enters the icon and every [HoverRefreshInterval](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContextOptions.HoverRefreshInterval 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContextOptions\.HoverRefreshInterval') while the popup is open, so the text follows live state. Return [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') to show the native tooltip ([TooltipText](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.TooltipText 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.TooltipText')) instead; the native tooltip is limited to 127 characters, the popup is not. An exception thrown here closes the popup and is otherwise ignored, so a failing override cannot raise an error every refresh. The default returns [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null').

```csharp
protected virtual string? GetHoverText();
```

#### Returns
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')  
The popup text, or [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') for the native tooltip\.

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.GetWindow()'></a>

## TrayApplicationContext\<TWindow\>\.GetWindow\(\) Method

When overridden in a derived class, returns the window instance associated with this application context\.

Called from the base constructor, before the derived constructor body runs: it must not depend on state that body assigns.

```csharp
protected abstract TWindow GetWindow();
```

#### Returns
[TWindow](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.TWindow 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.TWindow')  
The [TWindow](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.TWindow 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.TWindow') instance\.

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.IsOwnedByCurrentUser(System.Threading.Mutex)'></a>

## TrayApplicationContext\<TWindow\>\.IsOwnedByCurrentUser\(Mutex\) Method

Reads the owner of the open mutex and tells whether it is the current Windows user; a mutex of another account is refused even when it could be opened \(DiGi\.Node 07 T22\)\.

```csharp
private static bool IsOwnedByCurrentUser(System.Threading.Mutex mutex);
```
#### Parameters

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.IsOwnedByCurrentUser(System.Threading.Mutex).mutex'></a>

`mutex` [System\.Threading\.Mutex](https://learn.microsoft.com/en-us/dotnet/api/system.threading.mutex 'System\.Threading\.Mutex')

The open mutex\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
[true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') when this user owns it or the owner could not be read as another account's\.

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.RefuseStart(string,string)'></a>

## TrayApplicationContext\<TWindow\>\.RefuseStart\(string, string\) Method

Refuses the start: no icon and no window are created, the mutex is released, the reason is logged at Error and [SingleInstanceMessage\_OtherAccount](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SingleInstanceMessage_OtherAccount 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.SingleInstanceMessage\_OtherAccount') is shown \(D44, DiGi\.Node 07 T22\)\.

```csharp
private bool RefuseStart(string objectName, string reason);
```
#### Parameters

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.RefuseStart(string,string).objectName'></a>

`objectName` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The mutex or pipe the refusal is about\.

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.RefuseStart(string,string).reason'></a>

`reason` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

Why it was refused\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
Always [false](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool'), so the caller returns it\.

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.RunActivationPipe()'></a>

## TrayApplicationContext\<TWindow\>\.RunActivationPipe\(\) Method

Listens on the activation pipe: every second start gets one answer \- this tray's session id \- and is turned into [DiGi\.UI\.Windows\.Classes\.TrayApplicationContext&lt;&gt;\.ShowWindow](https://learn.microsoft.com/en-us/dotnet/api/digi.ui.windows.classes.trayapplicationcontext-1.showwindow 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\`1\.ShowWindow') on the dispatcher \(D44\)\.

Runs on a background thread for the lifetime of the process; a closed handle ends it.

```csharp
private void RunActivationPipe();
```

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SetAnimated(bool)'></a>

## TrayApplicationContext\<TWindow\>\.SetAnimated\(bool\) Method

Starts or stops the tray icon animation; stopping restores the static icon\.

Safe to call from any thread and idempotent, so it can be driven straight from state-change notifications. Starting does nothing until [SetAnimationIcons\(IEnumerable&lt;Icon&gt;, TimeSpan\)](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SetAnimationIcons(System.Collections.Generic.IEnumerable_System.Drawing.Icon_,System.TimeSpan) 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.SetAnimationIcons\(System\.Collections\.Generic\.IEnumerable\<System\.Drawing\.Icon\>, System\.TimeSpan\)') has supplied frames.

```csharp
protected void SetAnimated(bool animated);
```
#### Parameters

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SetAnimated(bool).animated'></a>

`animated` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

[true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') to cycle the animation icons; [false](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') to show the static icon\.

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SetAnimationIcons(System.Collections.Generic.IEnumerable_System.Drawing.Icon_,System.TimeSpan)'></a>

## TrayApplicationContext\<TWindow\>\.SetAnimationIcons\(IEnumerable\<Icon\>, TimeSpan\) Method

Sets the frames the tray icon cycles through while animated, and the time each frame is shown\.

The context does not take ownership of the icons.

```csharp
protected void SetAnimationIcons(System.Collections.Generic.IEnumerable<System.Drawing.Icon>? icons, System.TimeSpan interval);
```
#### Parameters

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SetAnimationIcons(System.Collections.Generic.IEnumerable_System.Drawing.Icon_,System.TimeSpan).icons'></a>

`icons` [System\.Collections\.Generic\.IEnumerable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')[System\.Drawing\.Icon](https://learn.microsoft.com/en-us/dotnet/api/system.drawing.icon 'System\.Drawing\.Icon')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ienumerable-1 'System\.Collections\.Generic\.IEnumerable\`1')

The animation frames in display order; [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') or empty disables the animation\.

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SetAnimationIcons(System.Collections.Generic.IEnumerable_System.Drawing.Icon_,System.TimeSpan).interval'></a>

`interval` [System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

The time each frame is shown\.

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SetIcon(System.Drawing.Icon)'></a>

## TrayApplicationContext\<TWindow\>\.SetIcon\(Icon\) Method

Sets the icon shown in the tray while no animation runs\.

Replaces the default, which is the icon associated with the executable (a single 32 px image Windows scales down for the tray); an icon loaded at [System\.Windows\.Forms\.SystemInformation\.SmallIconSize](https://learn.microsoft.com/en-us/dotnet/api/system.windows.forms.systeminformation.smalliconsize 'System\.Windows\.Forms\.SystemInformation\.SmallIconSize') renders sharper. The context does not take ownership: the caller keeps the icon alive and disposes it.

```csharp
protected void SetIcon(System.Drawing.Icon? icon);
```
#### Parameters

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SetIcon(System.Drawing.Icon).icon'></a>

`icon` [System\.Drawing\.Icon](https://learn.microsoft.com/en-us/dotnet/api/system.drawing.icon 'System\.Drawing\.Icon')

The static icon; [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') is ignored\.

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SetIndicator(System.Nullable_System.Drawing.Color_,System.TimeSpan)'></a>

## TrayApplicationContext\<TWindow\>\.SetIndicator\(Nullable\<Color\>, TimeSpan\) Method

Sets the colour and blink rate of the indicator dot drawn in the top\-right corner of the tray icon\.

The dot is drawn over whichever icon is showing, static or animation frame, so it combines with [SetAnimated\(bool\)](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SetAnimated(bool) 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.SetAnimated\(bool\)'). It is shown only while [SetIndicatorVisible\(bool\)](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SetIndicatorVisible(bool) 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.SetIndicatorVisible\(bool\)') is [true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool'). Safe to call from any thread.

```csharp
protected void SetIndicator(System.Nullable<System.Drawing.Color> color, System.TimeSpan blinkInterval);
```
#### Parameters

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SetIndicator(System.Nullable_System.Drawing.Color_,System.TimeSpan).color'></a>

`color` [System\.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')[System\.Drawing\.Color](https://learn.microsoft.com/en-us/dotnet/api/system.drawing.color 'System\.Drawing\.Color')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System\.Nullable\`1')

The dot colour; [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') removes the indicator\.

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SetIndicator(System.Nullable_System.Drawing.Color_,System.TimeSpan).blinkInterval'></a>

`blinkInterval` [System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

How long the dot stays on, then off; [System\.TimeSpan\.Zero](https://learn.microsoft.com/en-us/dotnet/api/system.timespan.zero 'System\.TimeSpan\.Zero') or less shows it steadily\.

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SetIndicatorVisible(bool)'></a>

## TrayApplicationContext\<TWindow\>\.SetIndicatorVisible\(bool\) Method

Shows or hides the indicator dot configured by [SetIndicator\(Nullable&lt;Color&gt;, TimeSpan\)](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SetIndicator(System.Nullable_System.Drawing.Color_,System.TimeSpan) 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.SetIndicator\(System\.Nullable\<System\.Drawing\.Color\>, System\.TimeSpan\)')\.

Safe to call from any thread and idempotent, so it can be driven straight from state-change notifications. Does nothing visible until [SetIndicator\(Nullable&lt;Color&gt;, TimeSpan\)](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SetIndicator(System.Nullable_System.Drawing.Color_,System.TimeSpan) 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.SetIndicator\(System\.Nullable\<System\.Drawing\.Color\>, System\.TimeSpan\)') has supplied a colour.

```csharp
protected void SetIndicatorVisible(bool visible);
```
#### Parameters

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SetIndicatorVisible(bool).visible'></a>

`visible` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

[true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') to show \(and blink\) the dot; [false](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') to remove it\.

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.ShowSingleInstanceMessage(string)'></a>

## TrayApplicationContext\<TWindow\>\.ShowSingleInstanceMessage\(string\) Method

Shows the message the single\-instance guard produced for a start that must not continue \- a second start in another Windows session, or a start another Windows account blocked\.

Called from the base constructor, before the derived constructor body runs: an override must not read state that body assigns, only record the message. The default shows a message box.

```csharp
protected virtual void ShowSingleInstanceMessage(string message);
```
#### Parameters

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.ShowSingleInstanceMessage(string).message'></a>

`message` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The message to show\.

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.SingleInstanceGuard()'></a>

## TrayApplicationContext\<TWindow\>\.SingleInstanceGuard\(\) Method

Takes the single\-instance mutex and opens the activation pipe for [SingleInstanceName](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContextOptions.SingleInstanceName 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContextOptions\.SingleInstanceName'), before anything of this tray exists \(D44\)\.

An abandoned mutex counts as acquired, so a start after a crash becomes the first instance. A second start of the same Windows user activates the tray that is already running instead of opening another one; an object that belongs to another Windows account or refuses access refuses the start, which is logged at Error.

```csharp
private bool SingleInstanceGuard();
```

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
[true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') when this context is the first instance and may build the tray; [false](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') otherwise, with [IsSecondaryInstance](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.IsSecondaryInstance 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.IsSecondaryInstance') or [IsBlockedByAnotherAccount](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.IsBlockedByAnotherAccount 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.IsBlockedByAnotherAccount') set\.

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.StartActivationPipe()'></a>

## TrayApplicationContext\<TWindow\>\.StartActivationPipe\(\) Method

Opens the activation pipe of this first instance: one instance that another instance cannot take, a security descriptor that admits the current user only, and [PipeRejectRemoteClients](DiGi.UI.Windows.md#DiGi.UI.Windows.Imports.PipeRejectRemoteClients 'DiGi\.UI\.Windows\.Imports\.PipeRejectRemoteClients'), so neither another Windows account nor another machine can connect \(D44, DiGi\.Node 07 T22\)\.

```csharp
private bool StartActivationPipe();
```

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
[true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') when the pipe is open and listening; otherwise the start is refused through [RefuseStart\(string, string\)](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.RefuseStart(string,string) 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.RefuseStart\(string, string\)')\.

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.UpdateIndicatorIcons()'></a>

## TrayApplicationContext\<TWindow\>\.UpdateIndicatorIcons\(\) Method

Rebuilds the indicator variants of the static and animation icons, then disposes the previous ones once they are no longer shown\.

These variants are created and owned by this context, unlike the icons passed in.

```csharp
private void UpdateIndicatorIcons();
```

<a name='DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.UpdateNotifyIcon()'></a>

## TrayApplicationContext\<TWindow\>\.UpdateNotifyIcon\(\) Method

Shows the icon matching the current state: the animation frame or the static icon, with or without the indicator dot\.

```csharp
private void UpdateNotifyIcon();
```

<a name='DiGi.UI.Windows.Classes.TrayApplicationContextOptions'></a>

## TrayApplicationContextOptions Class

Behaviour switches for [TrayApplicationContext&lt;TWindow&gt;](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_ 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>'), chosen once per application when the context is created\.

Each behaviour of the tray context that an application may want differently is a property here, so a project opts in or out without the shared class changing under it. The defaults are the behaviour a new tray application gets.

```csharp
public class TrayApplicationContextOptions
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → TrayApplicationContextOptions
### Properties

<a name='DiGi.UI.Windows.Classes.TrayApplicationContextOptions.HideOnDeactivate'></a>

## TrayApplicationContextOptions\.HideOnDeactivate Property

Gets a value indicating whether the window is hidden to the tray when it loses focus to another process \(desktop, taskbar or another application\)\. Default [false](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool')\.

```csharp
public bool HideOnDeactivate { get; init; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.UI.Windows.Classes.TrayApplicationContextOptions.HideOnMinimize'></a>

## TrayApplicationContextOptions\.HideOnMinimize Property

Gets a value indicating whether the Minimise button hides the window to the tray\. Default [true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool'); [false](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') leaves the window minimised in the taskbar\.

```csharp
public bool HideOnMinimize { get; init; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.UI.Windows.Classes.TrayApplicationContextOptions.HoverRefreshInterval'></a>

## TrayApplicationContextOptions\.HoverRefreshInterval Property

Gets how often the hover popup text is refreshed while the popup is open\. Default 250 ms\.

```csharp
public System.TimeSpan HoverRefreshInterval { get; init; }
```

#### Property Value
[System\.TimeSpan](https://learn.microsoft.com/en-us/dotnet/api/system.timespan 'System\.TimeSpan')

<a name='DiGi.UI.Windows.Classes.TrayApplicationContextOptions.ShowWindowOnStartup'></a>

## TrayApplicationContextOptions\.ShowWindowOnStartup Property

Gets a value indicating whether the window is shown and activated once the context is created \- on the first dispatcher pump after its constructor \(derived constructors included\) has finished\. Default [true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool'); [false](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') starts the application in the tray only\.

```csharp
public bool ShowWindowOnStartup { get; init; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.UI.Windows.Classes.TrayApplicationContextOptions.SingleInstanceName'></a>

## TrayApplicationContextOptions\.SingleInstanceName Property

Gets the name of the single\-instance guard; [null](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/keywords/null 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/keywords/null') \(the default\) disables it \(D44\)\.

When set, the constructor takes the mutex `Global\<name>-<user SID>` before the tray icon exists, so one Windows user runs one tray across all Windows sessions: the first instance listens on the pipe `\\.\pipe\<name>-<user SID>` and brings its window forward when a second start asks it to, while the second start creates no icon and no window and reports [IsSecondaryInstance](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_.IsSecondaryInstance 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>\.IsSecondaryInstance').

```csharp
public string? SingleInstanceName { get; init; }
```

#### Property Value
[System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')