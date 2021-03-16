Public Class Form__splash

    Private Sub Form__select_project_click(sender As Object, e As EventArgs) Handles MyBase.DoubleClick,
                                                                                            program_name_label.DoubleClick,
                                                                                            Loading_label.DoubleClick,
                                                                                            project_label.DoubleClick
        startup_with_process()
        Me.Close()
    End Sub


    Public Form__select_project_Load_skip_FLAG As Boolean = False

    Public Sub Form__select_project_Load_skip()
        Form__select_project_Load_skip_FLAG = True
    End Sub


    Private Sub Form__select_project_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Me.BringToFront()
        Me.program_name_label.BorderStyle = BorderStyle.None
        Me.program_name_label.Text = My.Application.Info.AssemblyName

        If Form__select_project_Load_skip_FLAG Then
            Form__select_project_Load_skip_FLAG = False
            Exit Sub
        End If

        Dim shift_key As Boolean = My.Computer.Keyboard.ShiftKeyDown
        Form_main_Init_Wait = True
        whoAmI()
        Me.Show()
        Me.Refresh()
        Application.DoEvents()
        chk_for_last_project()
        If ((project_str <> "") And (shift_key = False)) Then
            Me.project_panel.Visible = False
            If project_str_last = project_str Then
                Me.Loading_label.Text = "Exiting and Reloading ..."
                Form__main.Visible = False
                Application.DoEvents()
            End If
            Me.Loading_label.Visible = True
            Me.project_label.Text = project_str
            Me.project_label.Visible = True
            Me.Text = "Shoals Select Project    (Double Click for Menu)"
            Me.Refresh()
            Application.DoEvents()
            remembered_control_path_get(Projects_indx)
            Form_main_Init_Wait = False
            show_selected(project_str)
            ' a_form_main_loader()
            ' Form__main.Show()
            ' Me.Close()
        Else
            My.Settings.last_Project = ""
            My.Settings.Save()
            project_panel.Visible = True
        End If

    End Sub


    Private Sub Form__select_project_show(sender As Object, e As EventArgs) Handles MyBase.Shown
        Me.BringToFront()
    End Sub


    Public Sub Form__select_project_FormClosing(sender As Object, e As FormClosingEventArgs) Handles MyBase.FormClosing

        If e.CloseReason = CloseReason.UserClosing Then
            If Form_main_Init_Wait = True Then
                System.Environment.Exit(0)
                Me.Dispose()
            End If
        End If
    End Sub


    Sub whoAmI()

        Dim thisAppCodeBase As String = ""

        Dim thisAppLinkDate As Date = RetrieveLinkerTimestamp(Application.ExecutablePath, thisAppCodeBase)

        ' trim down compiled path to directory containing visual studio solution file
        thisAppCodeBase = Mid(thisAppCodeBase, 1, InStr(thisAppCodeBase, "\obj\") - 1)
        thisAppCodeBase = Mid(thisAppCodeBase, 1, thisAppCodeBase.LastIndexOf("\"))


        ' display on tab_System

        WhoAmI_str = My.Application.Info.AssemblyName _
                                                        & "     compiled " _
                                                        & thisAppLinkDate.ToString("yyyy_MM_dd_HHmm") _
                                                        & "     " _
                                                        & thisAppCodeBase

        Me.Sys_ProgVersionDTandCompileDir.Text = WhoAmI_str

    End Sub
    ' reads current exe file for date time compiled and original compiled path
    Function RetrieveLinkerTimestamp(ByVal filePath As String, ByRef pdbPath As String) As DateTime

        pdbPath = ""

        'http://www.codinghorror.com/blog/2005/04/determining-build-date-the-hard-way.html

        Const PeHeaderOffset As Integer = 60
        Const LinkerTimestampOffset As Integer = 8
        Dim b(2047) As Byte
        Dim bpdb(16383) As Byte
        Dim s As IO.Stream = Nothing

        Try
            s = New IO.FileStream(filePath, IO.FileMode.Open, IO.FileAccess.Read)
            s.Read(b, 0, 2048)
            Dim l As Long = s.Length
            s.Position = l - bpdb.Length - 300
            s.Read(bpdb, 0, bpdb.Length)
        Finally
            If Not s Is Nothing Then s.Close()
        End Try

        Dim lastPart As String = System.Text.Encoding.ASCII.GetString(bpdb)
        Dim pdbHit As Integer = lastPart.IndexOf(".pdb" & Chr(0) & Chr(0) & Chr(0))
        Dim ascChk As Integer = 0

        For j As Integer = (pdbHit + 7) To (pdbHit - 300) Step -1
            ascChk = Asc(Mid(lastPart, j, 1))
            If ascChk = 1 Then Exit For
            If ascChk <> 0 Then
                pdbPath = Chr(ascChk) & pdbPath
            End If
        Next

        Dim i As Integer = BitConverter.ToInt32(b, PeHeaderOffset)
        Dim SecondsSince1970 As Integer = BitConverter.ToInt32(b, i + LinkerTimestampOffset)
        Dim dt As New DateTime(1970, 1, 1, 0, 0, 0)
        dt = dt.AddSeconds(SecondsSince1970)
        dt = dt.AddHours(TimeZone.CurrentTimeZone.GetUtcOffset(dt).Hours)

        Return dt
    End Function


    Private Sub JCM_MAIN_btn_Click(sender As Object, e As EventArgs) Handles JCM_MAIN_btn.Click
        show_selected("JCM_MAIN")
    End Sub

    Private Sub JCM_LCR_btn_Click(sender As Object, e As EventArgs) Handles JCM_LCR_btn.Click
        show_selected("JCM_LCR")
    End Sub

    Private Sub AGG_SN_btn_Click(sender As Object, e As EventArgs) Handles AGG_SN_btn.Click
        show_selected("AGG_SN")
    End Sub

    Private Sub AGG_HP_btn_Click(sender As Object, e As EventArgs) Handles AGG_HP_btn.Click
        show_selected("AGG_HP")
    End Sub

    Private Sub FWS_LCR_btn_Click(sender As Object, e As EventArgs) Handles FWS_LCR_btn.Click
        show_selected("FWS_LCR")
    End Sub

    Private Sub AGFD_EF_btn_Click(sender As Object, e As EventArgs) Handles AGFD_EF_btn.Click
        show_selected("AGFD_EF")
    End Sub

    Private Sub AGFD_HP_btn_Click(sender As Object, e As EventArgs) Handles AGFD_HP_btn.Click
        show_selected("AGFD_HP")
    End Sub

    Private Sub TRGD_btn_Click(sender As Object, e As EventArgs) Handles TRGD_btn.Click
        show_selected("TRGD")
    End Sub

    Private Sub BTELSS_btn_Click(sender As Object, e As EventArgs) Handles BTELSS_btn.Click
        show_selected("BTELSS")
    End Sub


    Friend Sub show_selected(ByVal proj_str As String)

        project_panel.Visible = False
        Me.Loading_label.Visible = True
        Application.DoEvents()

        project_str = proj_str.ToUpper.Trim
        Projects_indx = Array.IndexOf(Projects_str, project_str)

        Me.project_label.Text = project_str
        Me.project_label.Visible = True
        Me.Text = "Shoals Select Project    (Double Click for Menu)"
        Me.Refresh()
        Application.DoEvents()

        My.Settings.last_Project = project_str
        My.Settings.Save()

        Form_main_Init_Wait = False

        a_form_main_loader()
        'Form__main.Show()
        Me.Close()

    End Sub


    Public Sub show_exiting_sign()
        project_panel.Visible = False
        Me.Loading_label.Visible = False
        Me.project_label.Text = "Exiting..."
        Me.project_label.Visible = True
        Application.DoEvents()
    End Sub


    Private Sub Clear_Remembered_Settings_btn_Click(sender As Object, e As EventArgs) Handles Clear_Remembered_Settings_btn.Click

        Clear_Remembered_Settings_btn.Enabled = False

        Clear_Remembered_Settings()

        Clear_Remembered_Settings_btn.Text = "Remembered Settings Cleared"

        Clear_Remembered_Settings_btn.ForeColor = Color.WhiteSmoke

        Clear_Remembered_Settings_btn.BackColor = Color.SteelBlue

        Clear_Remembered_Settings_btn.Enabled = True

    End Sub

End Class