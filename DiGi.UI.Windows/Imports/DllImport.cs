using System;
using System.Runtime.InteropServices;
using Microsoft.Win32.SafeHandles;

namespace DiGi.UI.Windows
{
    public static partial class Imports
    {
        /// <summary>
        /// Retrieves a handle to the foreground window.
        /// </summary>
        /// <returns>A handle to the foreground window.</returns>
        [DllImport("user32.dll")]
        internal static extern IntPtr GetForegroundWindow();

        /// <summary>
        /// Retrieves the identifier of the thread that created the specified window and the identifier of the process.
        /// </summary>
        /// <param name="hWnd">A handle to the window.</param>
        /// <param name="lpdwProcessId">A pointer to a variable that receives the process identifier of the process that created the window.</param>
        /// <returns>The identifier of the thread that created the specified window.</returns>
        [DllImport("user32.dll")]
        internal static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        /// <summary>
        /// Destroys an icon and frees any memory the icon occupied; required for a handle returned by <c>Bitmap.GetHicon</c>, which <c>Icon.FromHandle</c> does not take ownership of.
        /// </summary>
        /// <param name="hIcon">A handle to the icon to be destroyed.</param>
        /// <returns><see langword="true"/> when the icon was destroyed.</returns>
        [DllImport("user32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool DestroyIcon(IntPtr hIcon);

        /// <summary>
        /// The pipe mode flag that makes a named pipe refuse a connection from another machine (Win32 <c>PIPE_REJECT_REMOTE_CLIENTS</c>).
        /// <para>.NET's <c>PipeOptions</c> has no member for it and rejects an unknown bit: those options are passed as the Win32 <em>open mode</em>, while this flag belongs to the <em>pipe mode</em>, which no .NET API exposes. It is passed straight to <see cref="CreateNamedPipeW"/>.</para>
        /// </summary>
        internal const int PipeRejectRemoteClients = 0x8;

        /// <summary>
        /// The open mode flag that makes a named pipe fail when it already exists (Win32 <c>FILE_FLAG_FIRST_PIPE_INSTANCE</c>).
        /// </summary>
        internal const int FirstPipeInstance = 0x80000;

        /// <summary>
        /// The open mode of a duplex named pipe (Win32 <c>PIPE_ACCESS_DUPLEX</c>).
        /// </summary>
        internal const int PipeAccessDuplex = 0x3;

        /// <summary>
        /// The answer a connection that a client already established gets instead of a failure (Win32 <c>ERROR_PIPE_CONNECTED</c>).
        /// </summary>
        internal const int ErrorPipeConnected = 535;

        /// <summary>
        /// The object type of a mutex, semaphore or event, for <see cref="GetSecurityInfo"/> (Win32 <c>SE_KERNEL_OBJECT</c>).
        /// </summary>
        internal const int SeKernelObject = 0x6;

        /// <summary>
        /// The object type of a file or named pipe, for <see cref="GetNamedSecurityInfo"/> (Win32 <c>SE_FILE</c>).
        /// </summary>
        internal const int SeFile = 0x1;

        /// <summary>
        /// Asks for the owner of a security descriptor only (Win32 <c>OWNER_SECURITY_INFORMATION</c>).
        /// </summary>
        internal const uint OwnerSecurityInformation = 0x1;

        /// <summary>
        /// The security attributes Win32 object-creation functions take; the descriptor is read during the call and copied into the object.
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        internal struct SecurityAttributes
        {
            /// <summary>
            /// The size of this structure in bytes.
            /// </summary>
            public int Length;

            /// <summary>
            /// A pointer to the self-relative security descriptor, or <see cref="IntPtr.Zero"/> for the default.
            /// </summary>
            public IntPtr SecurityDescriptor;

            /// <summary>
            /// Whether a handle to this object can be inherited by child processes.
            /// </summary>
            [MarshalAs(UnmanagedType.Bool)]
            public bool InheritHandle;
        }

        /// <summary>
        /// Creates or opens a named pipe; the single-instance guard of <see cref="Classes.TrayApplicationContext{TWindow}"/> uses it because only it can set <see cref="PipeRejectRemoteClients"/> in the pipe mode (Win32 <c>CreateNamedPipeW</c>).
        /// </summary>
        /// <param name="name">The full pipe name, <c>\\.\pipe\…</c>.</param>
        /// <param name="openMode">The access mode and the creation flags, e.g. <see cref="PipeAccessDuplex"/> with <see cref="FirstPipeInstance"/>.</param>
        /// <param name="pipeMode">The read, wait and remote-client mode, e.g. <see cref="PipeRejectRemoteClients"/>.</param>
        /// <param name="maxInstances">The maximum number of instances; 1 together with <see cref="FirstPipeInstance"/> makes an existing pipe a failure.</param>
        /// <param name="outBufferSize">The output buffer size in bytes; 0 uses the system default.</param>
        /// <param name="inBufferSize">The input buffer size in bytes; 0 uses the system default.</param>
        /// <param name="defaultTimeout">The timeout a client waits for an instance; 0 uses 50 ms.</param>
        /// <param name="securityAttributes">The security descriptor the pipe is created with.</param>
        /// <returns>A handle to the pipe; <see cref="SafeHandle.IsInvalid"/> is <see langword="true"/> when the creation failed, with <see cref="Marshal.GetLastWin32Error"/> holding the reason.</returns>
        [DllImport("kernel32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        internal static extern SafePipeHandle CreateNamedPipeW(string name, int openMode, int pipeMode, int maxInstances, int outBufferSize, int inBufferSize, int defaultTimeout, ref SecurityAttributes securityAttributes);

        /// <summary>
        /// Waits until a client connects to the pipe (Win32 <c>ConnectNamedPipe</c>).
        /// </summary>
        /// <param name="pipe">The pipe handle.</param>
        /// <param name="overlapped">An overlapped structure for an asynchronous call; <see cref="IntPtr.Zero"/> blocks.</param>
        /// <returns><see langword="false"/> with <see cref="Marshal.GetLastWin32Error"/> <see cref="ErrorPipeConnected"/> when a client connected before this call; otherwise <see langword="false"/> means the call failed or the pipe was closed.</returns>
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool ConnectNamedPipe(SafePipeHandle pipe, IntPtr overlapped);

        /// <summary>
        /// Reads bytes from the pipe (Win32 <c>ReadFile</c>).
        /// </summary>
        /// <param name="pipe">The pipe handle.</param>
        /// <param name="buffer">The buffer to read into.</param>
        /// <param name="bufferLength">The maximum number of bytes to read.</param>
        /// <param name="bytesRead">The number of bytes actually read.</param>
        /// <param name="overlapped">An overlapped structure for an asynchronous call; <see cref="IntPtr.Zero"/> blocks.</param>
        /// <returns><see langword="true"/> when bytes were read.</returns>
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool ReadFile(SafePipeHandle pipe, byte[] buffer, int bufferLength, out int bytesRead, IntPtr overlapped);

        /// <summary>
        /// Writes bytes to the pipe (Win32 <c>WriteFile</c>).
        /// </summary>
        /// <param name="pipe">The pipe handle.</param>
        /// <param name="buffer">The buffer to write.</param>
        /// <param name="bufferLength">The number of bytes to write.</param>
        /// <param name="bytesWritten">The number of bytes actually written.</param>
        /// <param name="overlapped">An overlapped structure for an asynchronous call; <see cref="IntPtr.Zero"/> blocks.</param>
        /// <returns><see langword="true"/> when the bytes were written.</returns>
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool WriteFile(SafePipeHandle pipe, byte[] buffer, int bufferLength, out int bytesWritten, IntPtr overlapped);

        /// <summary>
        /// Disconnects a client from the pipe, so the next client can connect (Win32 <c>DisconnectNamedPipe</c>).
        /// </summary>
        /// <param name="pipe">The pipe handle.</param>
        /// <returns><see langword="true"/> when the pipe was disconnected.</returns>
        [DllImport("kernel32.dll", SetLastError = true)]
        [return: MarshalAs(UnmanagedType.Bool)]
        internal static extern bool DisconnectNamedPipe(SafePipeHandle pipe);

        /// <summary>
        /// Reads the owner of the object a handle is open on (Win32 <c>GetSecurityInfo</c>); used to tell the current user's single-instance mutex from another account's.
        /// </summary>
        /// <param name="handle">An open handle to the object.</param>
        /// <param name="objectType">The object type, <see cref="SeKernelObject"/> for a mutex.</param>
        /// <param name="securityInfo">What to read, <see cref="OwnerSecurityInformation"/> for the owner.</param>
        /// <param name="owner">The owner's security identifier, inside <paramref name="securityDescriptor"/>.</param>
        /// <param name="group">The group's security identifier.</param>
        /// <param name="discretionaryAcl">The discretionary access control list.</param>
        /// <param name="systemAcl">The system access control list.</param>
        /// <param name="securityDescriptor">The allocated descriptor the other results point into; release it with <see cref="LocalFree"/>.</param>
        /// <returns>0 on success; a Win32 error code otherwise.</returns>
        [DllImport("advapi32.dll", SetLastError = true)]
        internal static extern uint GetSecurityInfo(SafeWaitHandle handle, int objectType, uint securityInfo, out IntPtr owner, out IntPtr group, out IntPtr discretionaryAcl, out IntPtr systemAcl, out IntPtr securityDescriptor);

        /// <summary>
        /// Reads the owner of an object by name (Win32 <c>GetNamedSecurityInfo</c>); used on the activation pipe, whose handle is not open on this side.
        /// </summary>
        /// <param name="name">The object name, <c>\\.\pipe\…</c> for a pipe.</param>
        /// <param name="objectType">The object type, <see cref="SeFile"/> for a pipe.</param>
        /// <param name="securityInfo">What to read, <see cref="OwnerSecurityInformation"/> for the owner.</param>
        /// <param name="owner">The owner's security identifier, inside <paramref name="securityDescriptor"/>.</param>
        /// <param name="group">The group's security identifier.</param>
        /// <param name="discretionaryAcl">The discretionary access control list.</param>
        /// <param name="systemAcl">The system access control list.</param>
        /// <param name="securityDescriptor">The allocated descriptor the other results point into; release it with <see cref="LocalFree"/>.</param>
        /// <returns>0 on success; a Win32 error code otherwise.</returns>
        [DllImport("advapi32.dll", CharSet = CharSet.Unicode, SetLastError = true)]
        internal static extern uint GetNamedSecurityInfo(string name, int objectType, uint securityInfo, out IntPtr owner, out IntPtr group, out IntPtr discretionaryAcl, out IntPtr systemAcl, out IntPtr securityDescriptor);

        /// <summary>
        /// Releases a buffer the security functions allocated (Win32 <c>LocalFree</c>).
        /// </summary>
        /// <param name="memory">The buffer to release.</param>
        /// <returns><see cref="IntPtr.Zero"/> on success.</returns>
        [DllImport("kernel32.dll")]
        internal static extern IntPtr LocalFree(IntPtr memory);
    }
}