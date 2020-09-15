
Imports System.Management

Module dasa_mod_ports



    'http://stackoverflow.com/questions/2085179/how-can-i-find-out-a-com-port-number-of-a-bluetooth-device-in-c
    Public Function GetBluetoothPort() As String()
        Dim regexPortName As New System.Text.RegularExpressions.Regex("(COM\d+)")

        Dim portList As New List(Of String)()

        Dim searchSerial As New ManagementObjectSearcher("SELECT * FROM Win32_PnPEntity")

        For Each obj As ManagementObject In searchSerial.[Get]()
            Dim name As String = TryCast(obj("Name"), String)
            Dim classGuid As String = TryCast(obj("ClassGuid"), String)
            Dim deviceID As String = TryCast(obj("DeviceID"), String)

            If classGuid IsNot Nothing AndAlso deviceID IsNot Nothing Then
                If [String].Equals(classGuid, "{4d36e978-e325-11ce-bfc1-08002be10318}", StringComparison.InvariantCulture) Then
                    Dim tokens As String() = deviceID.Split("&"c)

                    If tokens.Length >= 4 Then
                        Dim addressToken As String() = tokens(4).Split("_"c)
                        Dim bluetoothAddress As String = addressToken(0)

                        Dim m As System.Text.RegularExpressions.Match = regexPortName.Match(name)
                        Dim comPortNumber As String = ""
                        If m.Success Then
                            comPortNumber = m.Groups(1).ToString()
                        End If

                        If Convert.ToUInt64(bluetoothAddress, 16) > 0 Then
                            Dim bluetoothName As String = GetBluetoothRegistryName(bluetoothAddress).Trim
                            '  Dim portList_add_str = [String].Format("{0} {1} ({2})", bluetoothName, bluetoothAddress, comPortNumber).Replace(vbNull, " ")
                            If Not (IsNothing(bluetoothName)) AndAlso bluetoothName.Length > 0 Then
                                portList.Add([String].Format("{0} {1} {2}", comPortNumber, bluetoothName, bluetoothAddress).Replace(vbNullChar, " ").Replace("  ", " ").Replace("  ", " ").Trim)
                                'portList.Add([String].Format("{0} {1}", comPortNumber, bluetoothName).Replace(vbNullChar, " ").Replace("  ", " ").Replace("  ", " ").Trim)
                            End If
                        End If
                    End If
                End If
            End If
        Next

        Return portList.ToArray()
    End Function

    Private Function GetBluetoothRegistryName(address As String) As String
        Dim deviceName As String = ""

        Dim registryPath As String = "SYSTEM\CurrentControlSet\Services\BTHPORT\Parameters\Devices"
        Dim devicePath As String = [String].Format("{0}\{1}", registryPath, address)

        Using key As Microsoft.Win32.RegistryKey = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(devicePath)
            If key IsNot Nothing Then
                Dim o As [Object] = key.GetValue("Name")

                Dim raw As Byte() = TryCast(o, Byte())

                If raw IsNot Nothing Then
                    deviceName = System.Text.Encoding.ASCII.GetString(raw)
                End If
            End If
        End Using

        Return deviceName
    End Function




    Public Class clsWMI
        Private objOS As ManagementObjectSearcher
        Private objCS As ManagementObjectSearcher
        Private objSER As ManagementObjectSearcher

        Private objMgmt As ManagementObject
        Private m_strComputerName As String
        Private m_strManufacturer As String
        Private m_StrModel As String
        Private m_strOSName As String
        Private m_strOSVersion As String
        Private m_strSystemType As String
        Private m_strTPM As String
        Private m_strWindowsDir As String

        Public oper() As String
        Public comp() As String
        Public ser() As String

        Public Sub New()

            objSER = New ManagementObjectSearcher("SELECT * FROM Win32_SerialPort")
            objOS = New ManagementObjectSearcher("SELECT * FROM Win32_OperatingSystem")
            objCS = New ManagementObjectSearcher("SELECT * FROM Win32_ComputerSystem")

            Dim i = -1

            For Each objMgmt In objSER.Get
                i += 1 : ReDim Preserve ser(i) : ser(i) = objMgmt("DeviceID").ToString()
                i += 1 : ReDim Preserve ser(i) : ser(i) = objMgmt("PNPDeviceID").ToString()
                i += 1 : ReDim Preserve ser(i) : ser(i) = objMgmt("Description").ToString()
                i += 1 : ReDim Preserve ser(i) : ser(i) = objMgmt("Name").ToString()
            Next



            For Each objMgmt In objOS.Get
                i += 1 : ReDim Preserve oper(i) : oper(i) = objMgmt("name").ToString()
                i += 1 : ReDim Preserve oper(i) : oper(i) = objMgmt("version").ToString()
                i += 1 : ReDim Preserve oper(i) : oper(i) = objMgmt("csname").ToString()
                i += 1 : ReDim Preserve oper(i) : oper(i) = objMgmt("windowsdirectory").ToString()
                m_strOSName = objMgmt("name").ToString()
                m_strOSVersion = objMgmt("version").ToString()
                m_strComputerName = objMgmt("csname").ToString()
                m_strWindowsDir = objMgmt("windowsdirectory").ToString()
            Next

            For Each objMgmt In objCS.Get
                m_strManufacturer = objMgmt("manufacturer").ToString()
                m_StrModel = objMgmt("model").ToString()
                m_strSystemType = objMgmt("systemtype").ToString
                m_strTPM = objMgmt("totalphysicalmemory").ToString()
            Next
        End Sub

        Public ReadOnly Property ComputerName() As Object
            Get
                ComputerName = m_strComputerName
            End Get

        End Property
        Public ReadOnly Property Manufacturer() As Object
            Get
                Manufacturer = m_strManufacturer
            End Get

        End Property
        Public ReadOnly Property Model() As Object
            Get
                Model = m_StrModel
            End Get

        End Property
        Public ReadOnly Property OsName() As Object
            Get
                OsName = m_strOSName
            End Get

        End Property

        Public ReadOnly Property OSVersion() As Object
            Get
                OSVersion = m_strOSVersion
            End Get

        End Property
        Public ReadOnly Property SystemType() As Object
            Get
                SystemType = m_strSystemType
            End Get

        End Property
        Public ReadOnly Property TotalPhysicalMemory() As Object
            Get
                TotalPhysicalMemory = m_strTPM
            End Get

        End Property

        Public ReadOnly Property WindowsDirectory() As Object
            Get
                WindowsDirectory = m_strWindowsDir
            End Get

        End Property

    End Class


End Module
