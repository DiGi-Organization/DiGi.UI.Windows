#### [DiGi\.UI\.Windows](DiGi.UI.Windows.Overview.md 'DiGi\.UI\.Windows\.Overview')

## DiGi\.UI\.Windows Namespace
### Classes

<a name='DiGi.UI.Windows.Imports'></a>

## Imports Class

```csharp
public static class Imports
```

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → Imports
### Fields

<a name='DiGi.UI.Windows.Imports.ErrorPipeConnected'></a>

## Imports\.ErrorPipeConnected Field

The answer a connection that a client already established gets instead of a failure \(Win32 `ERROR_PIPE_CONNECTED`\)\.

```csharp
internal const int ErrorPipeConnected = 535;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.UI.Windows.Imports.FirstPipeInstance'></a>

## Imports\.FirstPipeInstance Field

The open mode flag that makes a named pipe fail when it already exists \(Win32 `FILE_FLAG_FIRST_PIPE_INSTANCE`\)\.

```csharp
internal const int FirstPipeInstance = 524288;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.UI.Windows.Imports.OwnerSecurityInformation'></a>

## Imports\.OwnerSecurityInformation Field

Asks for the owner of a security descriptor only \(Win32 `OWNER_SECURITY_INFORMATION`\)\.

```csharp
internal const uint OwnerSecurityInformation = 1;
```

#### Field Value
[System\.UInt32](https://learn.microsoft.com/en-us/dotnet/api/system.uint32 'System\.UInt32')

<a name='DiGi.UI.Windows.Imports.PipeAccessDuplex'></a>

## Imports\.PipeAccessDuplex Field

The open mode of a duplex named pipe \(Win32 `PIPE_ACCESS_DUPLEX`\)\.

```csharp
internal const int PipeAccessDuplex = 3;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.UI.Windows.Imports.PipeRejectRemoteClients'></a>

## Imports\.PipeRejectRemoteClients Field

The pipe mode flag that makes a named pipe refuse a connection from another machine \(Win32 `PIPE_REJECT_REMOTE_CLIENTS`\)\.

.NET's `PipeOptions` has no member for it and rejects an unknown bit: those options are passed as the Win32 <em>open mode</em>, while this flag belongs to the <em>pipe mode</em>, which no .NET API exposes. It is passed straight to [CreateNamedPipeW\(string, int, int, int, int, int, int, SecurityAttributes\)](DiGi.UI.Windows.md#DiGi.UI.Windows.Imports.CreateNamedPipeW(string,int,int,int,int,int,int,DiGi.UI.Windows.Imports.SecurityAttributes) 'DiGi\.UI\.Windows\.Imports\.CreateNamedPipeW\(string, int, int, int, int, int, int, DiGi\.UI\.Windows\.Imports\.SecurityAttributes\)').

```csharp
internal const int PipeRejectRemoteClients = 8;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.UI.Windows.Imports.SeFile'></a>

## Imports\.SeFile Field

The object type of a file or named pipe, for [DiGi\.UI\.Windows\.Imports\.GetNamedSecurityInfo\(System\.String,System\.Int32,System\.UInt32,System\.IntPtr@,System\.IntPtr@,System\.IntPtr@,System\.IntPtr@,System\.IntPtr@\)](https://learn.microsoft.com/en-us/dotnet/api/digi.ui.windows.imports.getnamedsecurityinfo#digi-ui-windows-imports-getnamedsecurityinfo(system-string-system-int32-system-uint32-system-intptr@-system-intptr@-system-intptr@-system-intptr@-system-intptr@) 'DiGi\.UI\.Windows\.Imports\.GetNamedSecurityInfo\(System\.String,System\.Int32,System\.UInt32,System\.IntPtr@,System\.IntPtr@,System\.IntPtr@,System\.IntPtr@,System\.IntPtr@\)') \(Win32 `SE_FILE`\)\.

```csharp
internal const int SeFile = 1;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.UI.Windows.Imports.SeKernelObject'></a>

## Imports\.SeKernelObject Field

The object type of a mutex, semaphore or event, for [DiGi\.UI\.Windows\.Imports\.GetSecurityInfo\(Microsoft\.Win32\.SafeHandles\.SafeWaitHandle,System\.Int32,System\.UInt32,System\.IntPtr@,System\.IntPtr@,System\.IntPtr@,System\.IntPtr@,System\.IntPtr@\)](https://learn.microsoft.com/en-us/dotnet/api/digi.ui.windows.imports.getsecurityinfo#digi-ui-windows-imports-getsecurityinfo(microsoft-win32-safehandles-safewaithandle-system-int32-system-uint32-system-intptr@-system-intptr@-system-intptr@-system-intptr@-system-intptr@) 'DiGi\.UI\.Windows\.Imports\.GetSecurityInfo\(Microsoft\.Win32\.SafeHandles\.SafeWaitHandle,System\.Int32,System\.UInt32,System\.IntPtr@,System\.IntPtr@,System\.IntPtr@,System\.IntPtr@,System\.IntPtr@\)') \(Win32 `SE_KERNEL_OBJECT`\)\.

```csharp
internal const int SeKernelObject = 6;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')
### Methods

<a name='DiGi.UI.Windows.Imports.CreateNamedPipeW(string,int,int,int,int,int,int,DiGi.UI.Windows.Imports.SecurityAttributes)'></a>

## Imports\.CreateNamedPipeW\(string, int, int, int, int, int, int, SecurityAttributes\) Method

Creates or opens a named pipe; the single\-instance guard of [TrayApplicationContext&lt;TWindow&gt;](DiGi.UI.Windows.Classes.md#DiGi.UI.Windows.Classes.TrayApplicationContext_TWindow_ 'DiGi\.UI\.Windows\.Classes\.TrayApplicationContext\<TWindow\>') uses it because only it can set [PipeRejectRemoteClients](DiGi.UI.Windows.md#DiGi.UI.Windows.Imports.PipeRejectRemoteClients 'DiGi\.UI\.Windows\.Imports\.PipeRejectRemoteClients') in the pipe mode \(Win32 `CreateNamedPipeW`\)\.

```csharp
internal static Microsoft.Win32.SafeHandles.SafePipeHandle CreateNamedPipeW(string name, int openMode, int pipeMode, int maxInstances, int outBufferSize, int inBufferSize, int defaultTimeout, ref DiGi.UI.Windows.Imports.SecurityAttributes securityAttributes);
```
#### Parameters

<a name='DiGi.UI.Windows.Imports.CreateNamedPipeW(string,int,int,int,int,int,int,DiGi.UI.Windows.Imports.SecurityAttributes).name'></a>

`name` [System\.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System\.String')

The full pipe name, `\\.\pipe\…`\.

<a name='DiGi.UI.Windows.Imports.CreateNamedPipeW(string,int,int,int,int,int,int,DiGi.UI.Windows.Imports.SecurityAttributes).openMode'></a>

`openMode` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The access mode and the creation flags, e\.g\. [PipeAccessDuplex](DiGi.UI.Windows.md#DiGi.UI.Windows.Imports.PipeAccessDuplex 'DiGi\.UI\.Windows\.Imports\.PipeAccessDuplex') with [FirstPipeInstance](DiGi.UI.Windows.md#DiGi.UI.Windows.Imports.FirstPipeInstance 'DiGi\.UI\.Windows\.Imports\.FirstPipeInstance')\.

<a name='DiGi.UI.Windows.Imports.CreateNamedPipeW(string,int,int,int,int,int,int,DiGi.UI.Windows.Imports.SecurityAttributes).pipeMode'></a>

`pipeMode` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The read, wait and remote\-client mode, e\.g\. [PipeRejectRemoteClients](DiGi.UI.Windows.md#DiGi.UI.Windows.Imports.PipeRejectRemoteClients 'DiGi\.UI\.Windows\.Imports\.PipeRejectRemoteClients')\.

<a name='DiGi.UI.Windows.Imports.CreateNamedPipeW(string,int,int,int,int,int,int,DiGi.UI.Windows.Imports.SecurityAttributes).maxInstances'></a>

`maxInstances` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The maximum number of instances; 1 together with [FirstPipeInstance](DiGi.UI.Windows.md#DiGi.UI.Windows.Imports.FirstPipeInstance 'DiGi\.UI\.Windows\.Imports\.FirstPipeInstance') makes an existing pipe a failure\.

<a name='DiGi.UI.Windows.Imports.CreateNamedPipeW(string,int,int,int,int,int,int,DiGi.UI.Windows.Imports.SecurityAttributes).outBufferSize'></a>

`outBufferSize` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The output buffer size in bytes; 0 uses the system default\.

<a name='DiGi.UI.Windows.Imports.CreateNamedPipeW(string,int,int,int,int,int,int,DiGi.UI.Windows.Imports.SecurityAttributes).inBufferSize'></a>

`inBufferSize` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The input buffer size in bytes; 0 uses the system default\.

<a name='DiGi.UI.Windows.Imports.CreateNamedPipeW(string,int,int,int,int,int,int,DiGi.UI.Windows.Imports.SecurityAttributes).defaultTimeout'></a>

`defaultTimeout` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The timeout a client waits for an instance; 0 uses 50 ms\.

<a name='DiGi.UI.Windows.Imports.CreateNamedPipeW(string,int,int,int,int,int,int,DiGi.UI.Windows.Imports.SecurityAttributes).securityAttributes'></a>

`securityAttributes` [SecurityAttributes](DiGi.UI.Windows.md#DiGi.UI.Windows.Imports.SecurityAttributes 'DiGi\.UI\.Windows\.Imports\.SecurityAttributes')

The security descriptor the pipe is created with\.

#### Returns
[Microsoft\.Win32\.SafeHandles\.SafePipeHandle](https://learn.microsoft.com/en-us/dotnet/api/microsoft.win32.safehandles.safepipehandle 'Microsoft\.Win32\.SafeHandles\.SafePipeHandle')  
A handle to the pipe; [System\.Runtime\.InteropServices\.SafeHandle\.IsInvalid](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.interopservices.safehandle.isinvalid 'System\.Runtime\.InteropServices\.SafeHandle\.IsInvalid') is [true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') when the creation failed, with [System\.Runtime\.InteropServices\.Marshal\.GetLastWin32Error](https://learn.microsoft.com/en-us/dotnet/api/system.runtime.interopservices.marshal.getlastwin32error 'System\.Runtime\.InteropServices\.Marshal\.GetLastWin32Error') holding the reason\.

<a name='DiGi.UI.Windows.Imports.DisconnectNamedPipe(Microsoft.Win32.SafeHandles.SafePipeHandle)'></a>

## Imports\.DisconnectNamedPipe\(SafePipeHandle\) Method

Disconnects a client from the pipe, so the next client can connect \(Win32 `DisconnectNamedPipe`\)\.

```csharp
internal static bool DisconnectNamedPipe(Microsoft.Win32.SafeHandles.SafePipeHandle pipe);
```
#### Parameters

<a name='DiGi.UI.Windows.Imports.DisconnectNamedPipe(Microsoft.Win32.SafeHandles.SafePipeHandle).pipe'></a>

`pipe` [Microsoft\.Win32\.SafeHandles\.SafePipeHandle](https://learn.microsoft.com/en-us/dotnet/api/microsoft.win32.safehandles.safepipehandle 'Microsoft\.Win32\.SafeHandles\.SafePipeHandle')

The pipe handle\.

#### Returns
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')  
[true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') when the pipe was disconnected\.

<a name='DiGi.UI.Windows.Imports.GetForegroundWindow()'></a>

## Imports\.GetForegroundWindow\(\) Method

Retrieves a handle to the foreground window\.

```csharp
internal static nint GetForegroundWindow();
```

#### Returns
[nint](https://learn.microsoft.com/en-us/dotnet/api/system.intptr 'System\.IntPtr')  
A handle to the foreground window\.
### Structs

<a name='DiGi.UI.Windows.Imports.SecurityAttributes'></a>

## Imports\.SecurityAttributes Struct

The security attributes Win32 object\-creation functions take; the descriptor is read during the call and copied into the object\.

```csharp
internal struct Imports.SecurityAttributes
```
### Fields

<a name='DiGi.UI.Windows.Imports.SecurityAttributes.InheritHandle'></a>

## Imports\.SecurityAttributes\.InheritHandle Field

Whether a handle to this object can be inherited by child processes\.

```csharp
public bool InheritHandle;
```

#### Field Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='DiGi.UI.Windows.Imports.SecurityAttributes.Length'></a>

## Imports\.SecurityAttributes\.Length Field

The size of this structure in bytes\.

```csharp
public int Length;
```

#### Field Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='DiGi.UI.Windows.Imports.SecurityAttributes.SecurityDescriptor'></a>

## Imports\.SecurityAttributes\.SecurityDescriptor Field

A pointer to the self\-relative security descriptor, or [System\.IntPtr\.Zero](https://learn.microsoft.com/en-us/dotnet/api/system.intptr.zero 'System\.IntPtr\.Zero') for the default\.

```csharp
public nint SecurityDescriptor;
```

#### Field Value
[nint](https://learn.microsoft.com/en-us/dotnet/api/system.intptr 'System\.IntPtr')