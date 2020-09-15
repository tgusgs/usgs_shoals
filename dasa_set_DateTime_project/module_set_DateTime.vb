
Imports System.Security
Imports System.Security.Principal
Imports System.Threading

Module module_set_DateTime

    Public call_DateTime As Date = Now

    Public my_version As String = "{" & My.Application.Info.AssemblyName & "_v" & My.Application.Info.Version.Major & "." & My.Application.Info.Version.Minor & "}"

    Public Const default_DateTime_str As String = "#1/1/1900#"

    Public Const default_DateTime As Date = #1/1/1900#

    Public pipe_args() As String = Nothing


    Sub Main(ByVal args As String())

        Dim result As Integer = 0

        ' minimize(My.Application.Info.AssemblyName)

        If IsNothing(args) OrElse args.Length <= 0 Then args = Environment.GetCommandLineArgs()

        Dim args_concatenate As String = ""
        Try
            args_concatenate = Join(args)
        Catch ex As Exception
            args_concatenate = ""
        End Try

        If IsNothing(args_concatenate) Then args_concatenate = ""

        Dim my_exe_fullpath As String = System.Reflection.Assembly.GetExecutingAssembly().GetName.CodeBase.ToString.Replace(".EXE", ".exe").Replace("file:///", "").Replace("/", "\")
        args_concatenate = args_concatenate.Replace(my_exe_fullpath, "").Trim

        Dim my_exe_fullpath_vshost As String = my_exe_fullpath.Replace(".exe", ".vshost.exe")
        args_concatenate = args_concatenate.Replace(my_exe_fullpath_vshost, "").Trim

        Dim Credential_try As Boolean = False : Const Credential_try_str As String = "Credential_try"
        If args_concatenate.IndexOf(Credential_try_str) >= 0 Then
            Credential_try = True
            args_concatenate = args_concatenate.Replace(Credential_try_str, "").Trim
        End If

        Do While args_concatenate.IndexOf("  ") >= 0
            args_concatenate = args_concatenate.Replace("  ", " ")
        Loop
        args_concatenate = args_concatenate.Trim

        Dim Credentialed As Boolean = My_User_IsInRole(ApplicationServices.BuiltInRole.Administrator)
        If (Credentialed = False) Then

            If Credential_try = False Then
                Dim p As Process = New Process
                p.StartInfo.FileName = my_exe_fullpath

                p.StartInfo.Arguments = args_concatenate & "|" & call_DateTime.ToString("MM/dd/yyyy HH:mm tt") & " " & Credential_try_str

                p.StartInfo.UseShellExecute = True
                p.StartInfo.WindowStyle = ProcessWindowStyle.Normal
                p.StartInfo.WorkingDirectory = Environment.CurrentDirectory
                p.StartInfo.Verb = "runas"
                Try
                    p.Start()
                    p.WaitForExit()
                    result = p.ExitCode

                Catch ex As Exception
                    If Not (ex.ToString.ToLower.IndexOf("operation was canceled by the user") >= 0) Then
                        MsgBox(my_version & " Unable to set DateTime: " & ex.ToString, MsgBoxStyle.Critical)
                        result = -1
                    End If
                End Try
            Else
                MsgBox(my_version & " Unable to set DateTime: Insufficient Privilege", MsgBoxStyle.Critical)
                result = -1
            End If
        Else

            If args_concatenate.Length > 0 Then
                pipe_args = Split(args_concatenate, "|")
            End If

            If (args_concatenate.Length <= 0) _
                OrElse (IsNothing(pipe_args)) _
                OrElse (Not (IsNothing(pipe_args)) AndAlso pipe_args(0).Length <= 0) Then

                Dim datetime_setter_form_based As New Form__main
                Windows.Forms.Application.Run(datetime_setter_form_based)
            End If

            result = set_datetime_dos_cmd_AlreadyCredentialed()
        End If

        System.Environment.Exit(result)

    End Sub



    ''
    '' https://bytes.com/topic/visual-basic-net/answers/816360-how-minimize-command-mode-window-console-program
    ''
    'Private Declare Function ShowWindow Lib "user32.dll" (ByVal hWnd As IntPtr, ByVal nCmdShow As SHOW_WINDOW) As Boolean
    'Private Enum SHOW_WINDOW As Integer
    '    SW_HIDE = 0
    '    SW_SHOWNORMAL = 1
    '    SW_NORMAL = 1
    '    SW_SHOWMINIMIZED = 2
    '    SW_SHOWMAXIMIZED = 3
    '    SW_MAXIMIZE = 3
    '    SW_SHOWNOACTIVATE = 4
    '    SW_SHOW = 5
    '    SW_MINIMIZE = 6
    '    SW_SHOWMINNOACTIVE = 7
    '    SW_SHOWNA = 8
    '    SW_RESTORE = 9
    '    SW_SHOWDEFAULT = 10
    '    SW_FORCEMINIMIZE = 11
    '    SW_MAX = 11
    'End Enum
    'Private Sub minimize(ByVal my_AssemblyName As String)
    '    For Each p As Process In Process.GetProcessesByName(my_AssemblyName)
    '        Try
    '            ShowWindow(p.MainWindowHandle, SHOW_WINDOW.SW_MINIMIZE)
    '        Catch ex As Exception
    '        End Try
    '    Next p
    'End Sub


    Public Function My_User_IsInRole(ByVal WindowsBuiltInRole_enum As Integer) As Boolean
        Dim result As Boolean = False

        AppDomain.CurrentDomain.SetPrincipalPolicy(Principal.PrincipalPolicy.WindowsPrincipal)

        Dim WP As WindowsPrincipal
        WP = Thread.CurrentPrincipal

        If (WP.IsInRole(WindowsBuiltInRole_enum)) Then result = True

        Return result
    End Function
    Public Function My_User_IsInRole_name() As String
        Dim result As String = ""

        AppDomain.CurrentDomain.SetPrincipalPolicy(Principal.PrincipalPolicy.WindowsPrincipal)

        Dim WP As WindowsPrincipal
        WP = Thread.CurrentPrincipal

        Dim WindowsBuiltInRole_val() As Integer = [Enum].GetValues(GetType(WindowsBuiltInRole))

        Dim WindowsBuiltInRole_str() As String = [Enum].GetNames(GetType(WindowsBuiltInRole)) _
                                                       .Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()

        Dim i As Integer = 0
        For i = 0 To WindowsBuiltInRole_val.GetUpperBound(0)
            If (WP.IsInRole(WindowsBuiltInRole_val(i))) Then
                result = WindowsBuiltInRole_str(i)
                Exit For
            End If
        Next

        Return result
        ' http://www.thescarms.com/dotnet/IsInRole.aspx
    End Function



    Public Function set_datetime_dos_cmd_AlreadyCredentialed() As Integer
        Dim result As Integer = 0

        If IsNothing(pipe_args) Then
            Return -3
        End If

        If pipe_args.GetUpperBound(0) <= 0 Then
            result = set_datetime_dos_cmd_AlreadyCredentialed(pipe_args(0))
        Else
            result = set_datetime_dos_cmd_AlreadyCredentialed(pipe_args(0), pipe_args(1))
        End If

        Return result
    End Function

    Public Function set_datetime_dos_cmd_AlreadyCredentialed(ByVal datetime_to_set_str As String, Optional ByVal datetime_called_str As String = default_DateTime_str) As Integer
        Dim result As Integer = 0

        Dim datetime_to_set As Date = default_DateTime
        Try
            datetime_to_set = Date.Parse(datetime_to_set_str)
        Catch ex As Exception
            result = -1 : Return result
        End Try
        If datetime_to_set = default_DateTime Then
            result = -1 : Return result
        End If

        Dim datetime_called As Date = default_DateTime
        Try
            datetime_called = Date.Parse(datetime_called_str)
        Catch ex As Exception
            result = -1 : Return result
        End Try

        result = set_datetime_dos_cmd_AlreadyCredentialed(datetime_to_set, datetime_called)

        Return result
    End Function

    Public Function set_datetime_dos_cmd_AlreadyCredentialed(ByVal datetime_to_set As Date, Optional ByVal datetime_called As Date = default_DateTime) As Integer
        Dim result As Integer = 0

        Try
            Dim datetime_set As Date = datetime_to_set + (New TimeSpan(0, 0, 7)) ' add OS setdatetime lag time
            If datetime_called <> default_DateTime Then
                datetime_set = datetime_set + (Now - datetime_called)
                ' MsgBox(Now.ToString("M/d/yyyy HH:mm tt") & " " & datetime_called.ToString("M/d/yyyy HH:mm tt") & " diff: " & (Now - datetime_called).ToString & " final: " & datetime_set.ToString("M/d/yyyy HH:mm tt"))
            End If

            Dim p As Process = New Process
            p.StartInfo.FileName = System.Environment.SystemDirectory & "\cmd.exe"
            p.StartInfo.Arguments = " /C " & Chr(34) & "date " & datetime_set.ToString("MM/dd/yyyy") & " &  time " & datetime_set.ToString("hh:mm tt") & Chr(34)
            p.StartInfo.CreateNoWindow = True
            Try
                p.Start()
            Catch ex As Exception
                If Not (ex.ToString.ToLower.IndexOf("operation was canceled by the user") >= 0) Then
                    MsgBox(my_version & " Unable to set DateTime: " & datetime_set.ToString("MM/dd/yyyy hh:mm tt") & vbNewLine & ex.ToString, MsgBoxStyle.Critical)
                    result = -1
                End If
            End Try

        Catch ex As Exception
            If Not (ex.ToString.ToLower.IndexOf("operation was canceled by the user") >= 0) Then
                result = -2
            End If

        End Try

        Return result
    End Function



    'Public Function set_datetime_dos_cmd(ByVal datetime_to_set As Date) As Integer

    '    Dim result As Integer = 0
    '    Try

    '        ' set_datetime_sys_api to call Windows API is great but turns out that 
    '        '   a simple shell to the command line and calling 'date' and 'time' 
    '        '   gets around all those swell DOI/USGS protections.
    '        '
    '        ' Still, though, this routine requires Admin privilege
    '        '

    '        Dim p As Process = New Process
    '        p.StartInfo.FileName = System.Environment.SystemDirectory & "\cmd.exe"
    '        p.StartInfo.Arguments = " /C " & Chr(34) & "date " & datetime_to_set.ToString("MM-dd-yyyy") & " &  time " & datetime_to_set.ToString("hh:mm tt") & Chr(34)
    '        p.StartInfo.CreateNoWindow = True
    '        p.StartInfo.Verb = "runas"
    '        Try
    '            p.Start()
    '        Catch ex As Exception
    '            MsgBox(my_version & " Unable to set DateTime: " & datetime_to_set.ToString("MM-dd-yyyy hh:mm tt") & vbNewLine &
    '                   ex.ToString, MsgBoxStyle.Critical)
    '            result = -1
    '        End Try

    '    Catch ex As Exception
    '        result = -2
    '    End Try
    '    Return result

    'End Function


End Module



'Public Function set_datetime_sys_api(ByVal datetime_to_set As Date) As Integer

'    Dim result As Integer = 0

'    Try
'        '
'        ' Turns out this works swell on any system that hasn't been built by USGS IT
'        '
'        '   USGS windows build currently allows changing time but not date using this routine
'        '
'        '   a simple shell to the command line and calling 'date' and 'time' 
'        '   gets around all those swell DOI/USGS protections.
'        '   still requires Admin privilege


'        Dim SetSystemDateTime As New class_dasa_set_SystemDateTime

'        If Not SetSystemDateTime.set_SystemDateTime(datetime_to_set) Then
'            MsgBox(my_version & " Unable to Set System Date / Time: " & datetime_to_set.ToString("MM-dd-yyyy hh:mm tt"),
'                   MsgBoxStyle.Critical)
'            result = -2
'        End If

'    Catch ex As Exception
'        MsgBox(my_version & " Unable to Set System Date / Time: " & datetime_to_set.ToString("MM-dd-yyyy hh:mm tt") _
'                                                                  & vbNewLine & ex.Message, MsgBoxStyle.Critical)
'        result = -2
'    End Try

'    Return result

'End Function

'
' A) if the calling program was not 'run as Administrator', this program can stored in resources,
'    written to disk, and run from disk using System.Diagnostics.Process
'
' B) if the calling program was 'run as Administrator', this program can be stored in resources,
'    loaded into memory, and run from memory.
'
'
' A) Not 'run as Administrator'
'
'
'
'
'
' B) 'run as Administrator'
'
'       Imports System.IO
'       Imports System.Reflection
'
'       Dim args As String() = {" 4/29/2017 16:30 PM "}
'                                                           ' read application exe file into memory
'       Dim fs As New MemoryStream(My.Resources.dasa_setDateTime)
'       Dim br As New BinaryReader(fs)
'       Dim bin As Byte() = br.ReadBytes(Convert.ToInt32(fs.Length))
'       fs.Close()
'       br.Close()
'                                                           
'       Dim a As Assembly = Assembly.Load(bin)              ' load the byte array into Assembly
'
'       Dim method As MethodInfo = a.EntryPoint             ' search for the Entry Point
'
'       If method Is Nothing Then
'           msgbox("Error: Unable to run: dasa_setDateTime)
'           Exit Sub
'       End If
'
'     ' Two ways to go from here: 1) Invoke  2) Delegate   --- both work fine
'
'   1) Invoke
'                                                           
'       Dim o As Object = a.CreateInstance(method.Name,)    ' create an instance of the Startup form Main method
'
'       method.Invoke(o, New Object() {args})               ' invoke the application starting point
'
'   2) Delegate
'
'       Public Delegate Sub D0(ByVal args As String())      ' placed outside of subroutine or function
'
'       Dim d As D0

'       Dim test As [Delegate] = method.CreateDelegate(GetType(D1))

'       If test Is Nothing Then
'           msgbox("Error: Unable to run: dasa_setDateTime)
'           Exit Sub
'       End If
'
'       d = CType(test, D0)
'
'       d(args)
'
'
'


