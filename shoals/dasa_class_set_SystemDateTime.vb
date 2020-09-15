
'' https://msdn.microsoft.com/en-us/library/windows/desktop/ms724936(v=vs.85).aspx
''
''
''
'' The calling process must have the SE_SYSTEMTIME_NAME privilege. This privilege Is disabled by Default. 
'' The SetLocalTime Function enables the SE_SYSTEMTIME_NAME privilege before changing the local time And 
'' disables the privilege before returning. For more information, see Running With Special Privileges.
'' The system uses UTC internally. Therefore, When you Call SetLocalTime, 
'' the system uses the current time zone information To perform the conversion, 
'' including the daylight saving time setting. Note that the system uses the daylight saving time setting 
'' Of the current time, Not the New time you are setting. Therefore, To ensure the correct result, 
'' Call SetLocalTime a second time, now that the first Call has updated the daylight saving time setting.
''
'' Minimum supported client: Windows 2000 Professional [desktop apps only]
'' Minimum supported server: Windows 2000 Server [desktop apps only]
''
''
''


''
'' https://philippsen.wordpress.com/tag/requestedexecutionlevel-manifest/
''
''
'' Also Manifest file needs to be modified to:
'' <requestedExecutionLevel  level="highestAvailable" uiAccess="false" />
''
'' but then user is always prompted if ok to modify system
''
''


''
'' https://www.howtogeek.com/124087/how-to-create-a-shortcut-that-lets-a-standard-user-run-an-application-as-administrator/
''
'' another thought: setup a runas shortcut:
''
'' C:\Windows\System32\runas.exe /user:prius2006\Administrator /savecred   "C:\geb_work\NO2\JCM_Main_2017_04_26_0848\jcm_main\bin\Debug\jcm_main_v1.exe"
''
''


'Imports System.Runtime.InteropServices

'Public Class dasa_class_set_SystemDateTime
'    ' http://www.pinvoke.net/default.aspx/kernel32.setlocaltime

'    <StructLayout(LayoutKind.Sequential)>
'    Private Structure SYSTEMTIME
'        <MarshalAs(UnmanagedType.U2)> Public Year As Short
'        <MarshalAs(UnmanagedType.U2)> Public Month As Short
'        <MarshalAs(UnmanagedType.U2)> Public DayOfWeek As Short
'        <MarshalAs(UnmanagedType.U2)> Public Day As Short
'        <MarshalAs(UnmanagedType.U2)> Public Hour As Short
'        <MarshalAs(UnmanagedType.U2)> Public Minute As Short
'        <MarshalAs(UnmanagedType.U2)> Public Second As Short
'        <MarshalAs(UnmanagedType.U2)> Public Milliseconds As Short
'    End Structure

'    <DllImport("kernel32.dll")>
'    Private Shared Sub GetLocalTime(ByRef time As SYSTEMTIME)
'    End Sub

'    <DllImport("kernel32.dll")>
'    Private Shared Function SetLocalTime(ByRef time As SYSTEMTIME) As Boolean
'    End Function

'    'Public Sub SetsLocalTimeHourToEight()
'    '    Dim currentTime As SYSTEMTIME
'    '    GetLocalTime(currentTime)

'    '    currentTime.Hour = 8

'    '    SetLocalTime(currentTime)
'    'End Sub

'    Public Function set_SystemDateTime(ByVal set_DateTime As Date) As Boolean
'        Dim result As Boolean = False

'        Dim currentTime As SYSTEMTIME
'        currentTime.Year = CShort(set_DateTime.Year)
'        currentTime.Month = CShort(set_DateTime.Month)
'        currentTime.DayOfWeek = CShort(set_DateTime.DayOfWeek)
'        currentTime.Day = CShort(set_DateTime.Day)
'        currentTime.Hour = CShort(set_DateTime.Hour)
'        currentTime.Minute = CShort(set_DateTime.Minute)
'        currentTime.Second = CShort(set_DateTime.Second)
'        currentTime.Milliseconds = CShort(set_DateTime.Millisecond)

'        result = SetLocalTime(currentTime)

'        Return result
'    End Function
'End Class
