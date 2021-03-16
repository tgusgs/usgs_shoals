Public Module dasa_mod_Form__main_loader

    Public Form_main_Init_Wait As Boolean = False

    Public WhoAmI_str As String = ""

    Public project_str As String = ""

    Public project_str_last As String = ""

    Public programExecutablePath As String = ""

    Public a_Form__startup As Form = Nothing

    Public DataDir_c_global As String = ""

    ' --------------------------------------------------------------------------------------------
    ' scope: public/friend
    ' --------------------------------------------------------------------------------------------

    Public Sub Clear_Remembered_Settings()
        My.Settings.last_Project = ""
        My.Settings.last_ControlPath = ""
        My.Settings.ControlPaths = Nothing
        My.Settings.last_TagReader_ComPort = ""
        My.Settings.last_Priority = Form__main.set_priority_enum.Normal
        My.Settings.Save()
    End Sub

    Public Sub remembered_control_path_make()
        Dim tmp(Projects_str.GetUpperBound(0)) As String
        For i_tmp As Integer = 0 To (Projects_str.GetUpperBound(0))
            tmp(i_tmp) = ""
        Next
        Try
            If Not IsNothing(My.Settings.ControlPaths) Then
                My.Settings.ControlPaths.Clear()
            End If
        Catch ex As Exception
            My.Settings.ControlPaths = New Specialized.StringCollection
        End Try
        If IsNothing(My.Settings.ControlPaths) Then
            My.Settings.ControlPaths = New Specialized.StringCollection
        End If
        If Not IsNothing(My.Settings.ControlPaths) Then
            My.Settings.ControlPaths.AddRange(tmp)
        End If
    End Sub

    Public Function remembered_control_path_get(ByVal project_index_arg As Integer) As String
        Dim result As String = ""

        If ((Not (IsNothing(My.Settings.ControlPaths))) AndAlso (My.Settings.ControlPaths.Count = Projects_str.Length)) Then
            result = My.Settings.ControlPaths.Item(project_index_arg)
        Else
            remembered_control_path_make()
        End If

        My.Settings.last_ControlPath = result

        Return result
    End Function


    Public Function remembered_control_path_put(ByVal project_index_arg As Integer, ByVal last_ControlPath_str As String) As Boolean
        Dim result As Boolean = False

        If ((Not (IsNothing(My.Settings.ControlPaths))) AndAlso (My.Settings.ControlPaths.Count = Projects_str.Length)) Then
            result = True
        Else
            remembered_control_path_make()
            result = True
        End If

        If (Not (IsNothing(My.Settings.ControlPaths))) Then
            My.Settings.ControlPaths.Item(project_index_arg) = last_ControlPath_str
        End If

        My.Settings.last_ControlPath = last_ControlPath_str

        Return result
    End Function


    Public Sub chk_for_last_project()
        Dim command_line_Args() As String = Environment.GetCommandLineArgs()
        programExecutablePath = command_line_Args(0).Trim


        If My.Computer.Keyboard.ShiftKeyDown Then
            Try
                project_str = ""
                My.Settings.last_Project = ""
                My.Settings.Save()
                'MsgBox("Detected SHIFT Key pressed. Project Menu startup option engaged.",
                '       Buttons:=MsgBoxStyle.OkOnly)
            Catch ex As Exception
            End Try
        Else
            If (Not (IsNothing(My.Settings.last_Project))) AndAlso (My.Settings.last_Project.Trim.Length > 0) Then
                project_str = My.Settings.last_Project.Trim
            End If
            If command_line_Args.GetUpperBound(0) > 0 Then
                project_str = command_line_Args(1).Trim
            End If
        End If

        project_str = project_str.ToUpper.Trim

        Projects_indx = Array.IndexOf(Projects_str, project_str)
    End Sub



    Public Projects_indx As Integer = -1

    Public Enum Projects_version_enum
        e_JCM_MAIN_v6
        e_JCM_LCR_v6
        e_AGG_SN_v6
        e_AGG_HP_v6
        e_AGFD_EF_v6
        e_AGFD_HP_v6
        e_TRGD_V6
        e_FWS_LCR_v6
        e_BTELSS_V6
        e_SPARE_09_V6
    End Enum
    Public Enum Projects_enum
        e_JCM_MAIN
        e_JCM_LCR
        e_AGG_SN
        e_AGG_HP
        e_AGFD_EF
        e_AGFD_HP
        e_TRGD
        e_FWS_LCR
        e_BTELSS
        e_SPARE_09
    End Enum
    Public Projects_str() As String = [Enum].GetNames(GetType(Projects_enum)) _
                                            .Select((Function(p) Replace(p, "e_", "", 1, 1).Trim())) _
                                            .Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()


    Public Projects_version_str() As String = [Enum].GetNames(GetType(Projects_version_enum)) _
                                                    .Select((Function(p) Replace(p, "e_", "", 1, 1).Trim())) _
                                                    .Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()

    Public Enum groupbox_names_enum
        e_Sample_groupbox
        e_Specimen_groupbox
        e_VIE_groupbox

        e_Fields_groupbox
    End Enum
    Public groupbox_names_str() As String = [Enum].GetNames(GetType(groupbox_names_enum)) _
                                                  .Select((Function(p) Replace(p, "e_", "", 1, 1).Trim())) _
                                                  .Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()


    Const tag_cmd_separator As String = "|"
    Public Enum tag_cmd_enum
        e_ixnay
        e_location_override
        e_size_override
        e_replace
        e_not_fctrl_remove_tag
        e_add_anyway
    End Enum
    Public tag_cmd_str() As String = [Enum].GetNames(GetType(tag_cmd_enum)) _
                                           .Select((Function(p) Replace(p, "e_", "", 1, 1).Trim())) _
                                           .Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()

    Public Enum rdef_enum
        field_relationship_Length_Weight
        field_relationship_ColumnOrder
        field_History_Tolerance
        field_Random_Measure_Check
    End Enum
    Public rdef_str() As String = [Enum].GetNames(GetType(rdef_enum))

    Public Enum fdef_first_enum
        field_ID
        field_Sample_ID
        field_Recmod
    End Enum
    Public fdef_first_str() As String = [Enum].GetNames(GetType(fdef_first_enum)) _
                                        .Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()
    Public Enum fdef_enum


        field_FishTag
        field_FishTag_Reader_Time
        field_FishTag_System_Time
        field_FishTag_Lat
        field_FishTag_Lon
        'field_FishTag_Reader_Num



        'field_Vie_Select_Mark_Strata
        'field_Vie_Mark
        'field_Vie_Strata

        field_VIE_RECAP01
        field_VIE_RECAP02
        field_VIE_RECAP03
        field_VIE_RECAP04
        field_VIE_RECAP05
        field_VIE_RECAP06
        field_VIE_RECAP07
        field_VIE_RECAP08
        field_VIE_RECAP09
        field_VIE_RECAP10
        field_VIE_RECAP11
        field_VIE_RECAP12
        field_VIE_RECAP13
        field_VIE_RECAP14
        field_VIE_RECAP15
        field_VIE_RECAP16
        field_VIE_RECAP17
        field_VIE_RECAP18
        field_VIE_RECAP19
        field_VIE_RECAP20
        field_VIE_RECAP21

        field_Vie_Recap_Color
        field_Vie_Recap_Body_Location

        field_s_Sample_notes
        field_Specimen_notes



        'field_s_Site
        'field_s_Pass
        'field_s_Start_DateTime
        'field_s_End_DateTime
        'field_s_EF_Amps
        'field_s_EF_Volts
        'field_s_EF_Minutes
        'field_s_EF_Seconds
        'field_s_Gear
        'field_s_Boat_Operator
        'field_s_Technician
        'field_s_RiverMile
        'field_s_GIS_X
        'field_s_GIS_Y


        'field_RecapYN
        'field_Mark_Type

        'field_Species

        'field_Fish_Total_Length
        'field_Fork_Length
        'field_Weight
        'field_Sex
        'field_Sex_Cond
        'field_Disposition
        'field_Bottle_ID

        'field_PitLot


        field_Order

        field_Verified

    End Enum


    Public fdef_str() As String = [Enum].GetNames(GetType(fdef_enum)) _
                                        .Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()

    Public fdef_ord_str_init() As String = Nothing
    Public fdef_ord_str() As String = Nothing
    Public fdef_ord() As Integer = Nothing


    Public field_tab_Sample_DefaultFocus_indx As Integer = -1
    Public field_tab_Specimen_DefaultFocus_indx As Integer = -1
    Public field_tab_VIE_DefaultFocus_indx As Integer = -1


    Public a_Form__main As Form = Nothing


    Public Project_version_str As String = "" 'Projects_version_str(Projects_indx)
    Public Project_name_str As String = "" 'Projects_str(Projects_indx)

    Public Sub init_Project_str()
        Project_version_str = Projects_version_str(Projects_indx)
        Project_name_str = Projects_str(Projects_indx)
    End Sub

    Public Sub a_form_main_loader(Optional Project_index As Integer = -1,
                                  Optional ByRef caller_form As Form = Nothing)

        'If Project_index >= 0 Then
        '    Projects_indx = Project_index
        'Else
        '    Projects_indx = Array.IndexOf(Projects_str, My.Settings.last_Project.Trim.ToUpper)
        'End If

        Dim i As Integer = 0

        init_Project_str()

        a_Form__main = Form__main


        Dim fdef_str_temp = [Enum].GetNames(GetType(fdef_enum))

        fdef_str = Nothing

        ReDim fdef_str(fdef_first_str.GetUpperBound(0) + fdef_str_temp.Count)

        For i = 0 To fdef_first_str.GetUpperBound(0)
            fdef_str(i) = fdef_first_str(i)
        Next

        Dim inc As Integer = fdef_first_str.GetUpperBound(0)
        For i = 0 To fdef_str_temp.GetUpperBound(0)
            inc += 1
            fdef_str(inc) = fdef_str_temp(i)
        Next

        a_Form__main_added_ctrl_names = Nothing

        Dim form_adder As New Form

        ' CtrlTabIndex

        Select Case Projects_indx
            Case Projects_enum.e_JCM_MAIN
                form_adder = New Form_add_JCM_MAIN
                add_form(form_adder)

                form_adder = New Form_add_VIE
                add_form(form_adder)


            Case Projects_enum.e_TRGD
                form_adder = New Form_add_TRGD
                add_form(form_adder)

                form_adder = New Form_add_VIE
                add_form(form_adder)


            Case Projects_enum.e_JCM_LCR
                form_adder = New Form_add_JCM_LCR
                add_form(form_adder)


            Case Projects_enum.e_AGG_SN
                form_adder = New Form_add_AGG_SN
                add_form(form_adder)


            Case Projects_enum.e_AGG_HP
                form_adder = New Form_add_AGG_HP
                add_form(form_adder)


            Case Projects_enum.e_FWS_LCR
                form_adder = New Form_add_FWS_LCR
                add_form(form_adder)

                form_adder = New Form_add_VIE
                add_form(form_adder)


            Case Projects_enum.e_AGFD_EF
                form_adder = New Form_add_AGFD_EF
                add_form(form_adder)


            Case Projects_enum.e_AGFD_HP
                form_adder = New Form_add_AGFD_HP
                add_form(form_adder)


            Case Projects_enum.e_BTELSS
                form_adder = New Form_add_BTELSS
                add_form(form_adder)


            Case Else
                MsgBox("UhOh: Project undefined: ->" & My.Settings.last_Project.Trim.ToUpper & "<-",
                       MsgBoxStyle.Critical)
                System.Environment.Exit(-7)
        End Select

        Project_Field_Order(Projects_indx)


        a_Form__main.Show()

        'If caller_form IsNot Nothing Then
        '    caller_form.Dispose()
        'End If

    End Sub


    ' --------------------------------------------------------------------------------------------
    ' scope: private
    ' --------------------------------------------------------------------------------------------

    Private a_Form__main_added_ctrl_names() As String = Nothing

    Private Sub add_form(ByRef form_adder As Form)

        Dim a_Form__main_group_ctrls(groupbox_names_str.GetUpperBound(0)) As Control
        Dim a_Form__main_group_ctrl_names() As String = Nothing
        Dim a_Form__main_group_ctrl_tags() As String = Nothing


        Dim getAllCtls As New c_getControls

        Dim form_adder_ctl_List As New List(Of Control)
        form_adder_ctl_List = getAllCtls.GetAllControls(Of Control)(form_adder)
        Dim form_adder_group_Lists(groupbox_names_str.GetUpperBound(0)) As List(Of Control)
        Dim form_adder_group_ctrls(groupbox_names_str.GetUpperBound(0)) As Control
        Dim form_adder_group_ctrl_names() As String = Nothing

        Dim a_Form__main_ctl_List As New List(Of Control)
        a_Form__main_ctl_List = getAllCtls.GetAllControls(Of Control)(a_Form__main) '          find all controls contained in Form__main
        Dim a_Form__main_group_Lists(groupbox_names_str.GetUpperBound(0)) As List(Of Control)


        Dim i As Integer = 0 : Dim j As Integer = 0 : Dim k As Integer = 0

        For i = 0 To groupbox_names_str.GetUpperBound(0)

            For j = 0 To form_adder_ctl_List.Count - 1
                If form_adder_ctl_List(j).Name = groupbox_names_str(i) Then
                    form_adder_group_ctrls(i) = form_adder_ctl_List(j)
                    Exit For
                End If
            Next

            If Not (IsNothing(form_adder_group_ctrls(i))) Then
                For j = 0 To form_adder_ctl_List.Count - 1
                    If form_adder_ctl_List(j).Name = groupbox_names_str(i) Then
                        form_adder_group_ctrls(i) = form_adder_ctl_List(j)
                        Exit For
                    End If
                Next

                form_adder_group_Lists(i) = New List(Of Control)
                form_adder_group_Lists(i) = getAllCtls.GetAllControls(Of Control)(form_adder_group_ctrls(i))
                ReDim form_adder_group_ctrl_names(form_adder_group_Lists(i).Count - 1)
                For j = 0 To form_adder_group_ctrl_names.GetUpperBound(0)
                    form_adder_group_ctrl_names(j) = form_adder_group_Lists(i)(j).Name
                Next
            End If



            For j = 0 To a_Form__main_ctl_List.Count - 1
                If a_Form__main_ctl_List(j).Name = groupbox_names_str(i) Then
                    a_Form__main_group_ctrls(i) = a_Form__main_ctl_List(j)
                    Exit For
                End If
            Next
            a_Form__main_group_Lists(i) = New List(Of Control)
            a_Form__main_group_Lists(i) = getAllCtls.GetAllControls(Of Control)(a_Form__main_group_ctrls(i))
            ReDim a_Form__main_group_ctrl_names(a_Form__main_group_Lists(i).Count - 1)
            ReDim a_Form__main_group_ctrl_tags(a_Form__main_group_Lists(i).Count - 1)
            For j = 0 To a_Form__main_group_ctrl_names.GetUpperBound(0)
                a_Form__main_group_ctrl_names(j) = a_Form__main_group_Lists(i)(j).Name
            Next
            For j = 0 To a_Form__main_group_ctrl_tags.GetUpperBound(0)
                Try
                    If Not (IsNothing(a_Form__main_group_Lists(i)(j).Tag)) Then
                        a_Form__main_group_ctrl_tags(j) = a_Form__main_group_Lists(i)(j).Tag.ToString
                    Else
                        a_Form__main_group_ctrl_tags(j) = ""
                    End If

                Catch ex As Exception
                End Try
            Next

            Dim hit_add_ctrl As Boolean = False
            Dim hit_tag_str As Boolean = False
            Dim hit_ctrl_tag As Boolean = False
            Dim hit_ixnay As Boolean = False
            Dim hit_replace As Boolean = False
            Dim hit_location_override As Boolean = False
            Dim hit_size_override As Boolean = False
            Dim hit_not_fctrl_remove_tag As Boolean = False
            Dim hit_add_anyway As Boolean = False

            For j = 0 To form_adder_group_ctrl_names.GetUpperBound(0)
                hit_add_ctrl = False
                hit_tag_str = False
                hit_ctrl_tag = False
                hit_ixnay = False
                hit_replace = False
                hit_location_override = False
                hit_size_override = False
                hit_not_fctrl_remove_tag = False
                hit_add_anyway = False


                If Not (IsNothing(form_adder_group_Lists(i))) Then

                    If Not (IsNothing(form_adder_group_Lists(i)(j).Tag)) Then

                        If (form_adder_group_Lists(i)(j).Tag.ToString.Length > 0) Then
                            hit_tag_str = True

                            If Array.IndexOf(a_Form__main_group_ctrl_names, form_adder_group_ctrl_names(j)) < 0 Then ' Code_Change 2018_07_16
                                hit_add_ctrl = True
                            End If

                            If (form_adder_group_Lists(i)(j).Tag.ToString.IndexOf(tag_cmd_str(tag_cmd_enum.e_ixnay)) >= 0) Then
                                hit_ixnay = True
                                hit_add_ctrl = False
                                form_adder_group_Lists(i)(j).Tag = form_adder_group_Lists(i)(j).Tag.ToString.Replace(tag_cmd_str(tag_cmd_enum.e_ixnay), "").Trim
                            End If

                            If (form_adder_group_Lists(i)(j).Tag.ToString.IndexOf(tag_cmd_str(tag_cmd_enum.e_location_override)) >= 0) Then
                                hit_location_override = True
                                form_adder_group_Lists(i)(j).Tag = form_adder_group_Lists(i)(j).Tag.ToString.Replace(tag_cmd_str(tag_cmd_enum.e_location_override), "").Trim
                            End If

                            If (form_adder_group_Lists(i)(j).Tag.ToString.IndexOf(tag_cmd_str(tag_cmd_enum.e_size_override)) >= 0) Then
                                hit_size_override = True
                                form_adder_group_Lists(i)(j).Tag = form_adder_group_Lists(i)(j).Tag.ToString.Replace(tag_cmd_str(tag_cmd_enum.e_size_override), "").Trim
                            End If

                            If (form_adder_group_Lists(i)(j).Tag.ToString.IndexOf(tag_cmd_str(tag_cmd_enum.e_replace)) >= 0) Then
                                hit_replace = True
                                form_adder_group_Lists(i)(j).Tag = form_adder_group_Lists(i)(j).Tag.ToString.Replace(tag_cmd_str(tag_cmd_enum.e_replace), "").Trim
                            End If

                            If (form_adder_group_Lists(i)(j).Tag.ToString.IndexOf(tag_cmd_str(tag_cmd_enum.e_not_fctrl_remove_tag)) >= 0) Then
                                hit_not_fctrl_remove_tag = True
                                form_adder_group_Lists(i)(j).Tag = form_adder_group_Lists(i)(j).Tag.ToString.Replace(tag_cmd_str(tag_cmd_enum.e_not_fctrl_remove_tag), "").Trim
                            End If

                            If (form_adder_group_Lists(i)(j).Tag.ToString.IndexOf(tag_cmd_str(tag_cmd_enum.e_add_anyway)) >= 0) Then
                                hit_add_anyway = True
                                form_adder_group_Lists(i)(j).Tag = form_adder_group_Lists(i)(j).Tag.ToString.Replace(tag_cmd_str(tag_cmd_enum.e_add_anyway), "").Trim
                            End If

                            form_adder_group_Lists(i)(j).Tag = form_adder_group_Lists(i)(j).Tag.ToString.Replace(tag_cmd_separator, "").Trim

                            If (form_adder_group_Lists(i)(j).Tag.ToString.Length > 0) Then
                                hit_ctrl_tag = True
                            End If

                        End If

                    End If
                End If

                If Not (IsNothing(form_adder_group_ctrl_names(j))) Then

                    If hit_tag_str Then 'Array.IndexOf(a_Form__main_group_ctrl_names, form_adder_group_ctrl_names(j)) < 0 Then ' Code_Change 2018_07_16

                        If hit_replace Or hit_add_ctrl Or hit_add_anyway Then
                            If hit_replace Then
                                remove_ctrl_in_group(a_Form__main_group_ctrls(i), form_adder_group_Lists(i)(j))

                            ElseIf Array.IndexOf(fdef_str, form_adder_group_Lists(i)(j).Tag.ToString) < 0 Then
                                If hit_not_fctrl_remove_tag Then
                                    form_adder_group_Lists(i)(j).Tag = ""
                                Else
                                    ReDim Preserve fdef_str(fdef_str.Count)
                                    fdef_str(fdef_str.GetUpperBound(0)) = form_adder_group_Lists(i)(j).Tag.ToString
                                End If
                            End If

                            add_ctrl_to_group(a_Form__main_group_ctrls(i), form_adder_group_Lists(i)(j))
                        End If

                    End If

                    If hit_location_override Then

                        Dim location_override_ctrl_indx As Integer = Array.IndexOf(a_Form__main_group_ctrl_names, form_adder_group_ctrl_names(j))

                        a_Form__main_group_Lists(i)(location_override_ctrl_indx).Location = form_adder_group_Lists(i)(j).Location

                    End If

                    If hit_size_override Then

                        Dim size_override_ctrl_indx As Integer = Array.IndexOf(a_Form__main_group_ctrl_names, form_adder_group_ctrl_names(j))

                        a_Form__main_group_Lists(i)(size_override_ctrl_indx).Size = form_adder_group_Lists(i)(j).Size

                    End If

                    If Not (IsNothing(form_adder_group_Lists(i))) Then

                        If form_adder_group_Lists(i)(j).TabIndex = 0 Then

                            If groupbox_names_str(i) = groupbox_names_str(groupbox_names_enum.e_Sample_groupbox) Then
                                Try
                                    field_tab_Sample_DefaultFocus_indx = Array.IndexOf(fdef_str, form_adder_group_Lists(i)(j).Tag.ToString.Trim)
                                Catch ex As Exception
                                End Try

                            ElseIf groupbox_names_str(i) = groupbox_names_str(groupbox_names_enum.e_Specimen_groupbox) Then
                                Try
                                    If Not (IsNothing(form_adder_group_Lists(i)(j).Tag)) Then
                                        field_tab_Specimen_DefaultFocus_indx = Array.IndexOf(fdef_str, form_adder_group_Lists(i)(j).Tag.ToString.Trim)
                                    End If
                                Catch ex As Exception
                                End Try

                            ElseIf groupbox_names_str(i) = groupbox_names_str(groupbox_names_enum.e_VIE_groupbox) Then
                                Try
                                    If Not (IsNothing(form_adder_group_Lists(i)(j).Tag)) Then
                                        field_tab_VIE_DefaultFocus_indx = Array.IndexOf(fdef_str, form_adder_group_Lists(i)(j).Tag.ToString.Trim)
                                    End If
                                Catch ex As Exception
                                End Try
                            End If

                        End If

                    End If

                End If
            Next

        Next

        form_adder.Dispose()

    End Sub

    Private Sub remove_ctrl_in_group(ByRef group_control As Control, ByRef ctrl_remove As Control)

        '' *** need to remove both field and label

        'Dim remove_ctrl_indx As Integer = Array.IndexOf(a_Form__main_group_ctrl_tags, ctrl_remove.Tag)
        'group_control.Controls.Remove(a_Form__main_group_ctrls(remove_ctrl_indx))
    End Sub


    Private Sub add_ctrl_to_group(ByRef group_control As Control, ByRef ctrl_add As Control)
        If Not (IsNothing(a_Form__main_added_ctrl_names)) Then
            If Array.IndexOf(a_Form__main_added_ctrl_names, ctrl_add.Name) >= 0 Then Exit Sub
        End If

        If ctrl_add.Parent.Name <> group_control.Name Then
            add_ctrl_to_group(group_control, ctrl_add.Parent)
            ctrl_add.Parent.Controls.Add(ctrl_add)
        Else
            group_control.Controls.Add(ctrl_add)
        End If

        If IsNothing(a_Form__main_added_ctrl_names) Then
            ReDim a_Form__main_added_ctrl_names(0)
        Else
            ReDim Preserve a_Form__main_added_ctrl_names(a_Form__main_added_ctrl_names.Length)
        End If

        a_Form__main_added_ctrl_names(a_Form__main_added_ctrl_names.GetUpperBound(0)) = ctrl_add.Name
    End Sub




    Private Sub Project_Field_Order(Optional Project_index As Integer = -1)

        fdef_ord_str_init = [Enum].GetNames(GetType(fdef_enum)) _
                                  .Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()

        Select Case Projects_indx
            Case Projects_enum.e_JCM_MAIN
                fdef_ord_str_init = [Enum].GetNames(GetType(fdef_enum_e_JCM_MAIN)) _
                                          .Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()

            Case Projects_enum.e_TRGD
                fdef_ord_str_init = [Enum].GetNames(GetType(fdef_enum_e_TRGD)) _
                                          .Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()

            Case Projects_enum.e_JCM_LCR
                fdef_ord_str_init = [Enum].GetNames(GetType(fdef_enum_e_JCM_LCR)) _
                                          .Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()

            Case Projects_enum.e_AGG_SN
                fdef_ord_str_init = [Enum].GetNames(GetType(fdef_enum_e_AGG_HP)) _
                                          .Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()

            Case Projects_enum.e_AGG_HP
                fdef_ord_str_init = [Enum].GetNames(GetType(fdef_enum_e_AGG_HP)) _
                                          .Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()

            Case Projects_enum.e_FWS_LCR

            Case Projects_enum.e_AGFD_EF
                fdef_ord_str_init = [Enum].GetNames(GetType(fdef_enum_e_AGFD_EF)) _
                                          .Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()

            Case Projects_enum.e_AGFD_HP
                fdef_ord_str_init = [Enum].GetNames(GetType(fdef_enum_e_AGFD_HP)) _
                                          .Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()


            Case Projects_enum.e_BTELSS
                fdef_ord_str_init = [Enum].GetNames(GetType(fdef_enum_e_BTELSS)) _
                                          .Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()


            Case Else
                MsgBox("UhOh: Project undefined: ->" & My.Settings.last_Project.Trim.ToUpper & "<-",
                       MsgBoxStyle.Critical)
                System.Environment.Exit(-7)
        End Select

        Field_Order(fdef_ord_str_init)

    End Sub



    Public Sub Field_Order(Optional fdef_ord_str As String() = Nothing,
                           Optional fctrl_col_names_ucase As String() = Nothing)

        Dim i As Integer = 0

        Dim modify_fdef_ord_str As Boolean = False

        If IsNothing(fdef_ord_str) Then
            modify_fdef_ord_str = True
        ElseIf isnothing(fdef_ord_str(0)) Then
            modify_fdef_ord_str = True
        ElseIf isnothing(fdef_ord_str(0)) Then
            modify_fdef_ord_str = True
        ElseIf (fdef_ord_str.GetUpperBound(0) < 1) Then
            modify_fdef_ord_str = True
        ElseIf fdef_ord_str(1).Length <= 0 Then
            modify_fdef_ord_str = True
        End If

        If modify_fdef_ord_str Then
            ReDim fdef_ord_str(fdef_ord_str_init.GetUpperBound(0))
            For i = 0 To fdef_ord_str_init.GetUpperBound(0)
                fdef_ord_str(i) = fdef_ord_str_init(i)
            Next
        End If


        ReDim fdef_ord(fdef_str.GetUpperBound(0))

        If IsNothing(fdef_ord_str) Then
            For i = 0 To fdef_ord.GetUpperBound(0)
                fdef_ord(i) = i
            Next

        ElseIf fdef_ord_str.Count = 1 And fdef_ord_str(0).Trim.Length = 0 Then
            For i = 0 To fdef_ord.GetUpperBound(0)
                fdef_ord(i) = i
            Next

        Else

            Dim fdef_str_ucase() As String = Nothing
            If Not (IsNothing(fdef_str)) Then
                ReDim fdef_str_ucase(fdef_str.GetUpperBound(0))
                For i = 0 To fdef_str.GetUpperBound(0)
                    fdef_str_ucase(i) = fdef_str(i).ToUpper
                Next
            End If

            Dim fdef_ord_str_ucase() As String = Nothing
            If Not (IsNothing(fdef_ord_str)) Then
                ReDim fdef_ord_str_ucase(fdef_ord_str.GetUpperBound(0))
                For i = 0 To fdef_ord_str.GetUpperBound(0)
                    fdef_ord_str_ucase(i) = fdef_ord_str(i).ToUpper
                Next
            End If

            Dim ord(fdef_ord.GetUpperBound(0)) As Integer

            For i = 0 To fdef_ord.GetUpperBound(0)
                fdef_ord(i) = i

                Try
                    ord(i) = Array.IndexOf(fdef_ord_str_ucase, fdef_str_ucase(i))
                Catch ex As Exception
                    ord(i) = -1
                End Try
                If ord(i) >= 0 Then
                    ord(i) += fdef_first_str.Count
                End If

                If ord(i) < 0 Then
                    Try
                        If Not IsNothing(fctrl_col_names_ucase) Then
                            If Not IsNothing(fctrl_col_names_ucase(i)) Then
                                ord(i) = Array.IndexOf(fdef_ord_str_ucase, fctrl_col_names_ucase(i))
                            End If
                        End If
                    Catch ex As Exception
                        ord(i) = -1
                    End Try
                    If ord(i) >= 0 Then
                        ord(i) += fdef_first_str.Count
                    End If
                End If

                If ord(i) < 0 Then
                    If i <= fdef_first_str.GetUpperBound(0) Then
                        ord(i) = i
                    Else
                        ord(i) = i + 1000
                    End If
                End If
            Next

            Array.Sort(ord, fdef_ord)

        End If


    End Sub




    Public Enum fdef_enum_e_JCM_MAIN

        field_Species
        field_Total_Length
        field_Fork_Length
        field_Weight
        field_Disposition
        field_FishTag
        field_RecapYN
        field_Mark_Type

        field_Site
        field_Pass
        field_Start_DateTime

        field_Boat_Operator
        field_Technician
        field_Objective
        field_Rep_Length
        field_EF_TOTSEC

        field_TripClipRecap
        field_Clip2_Recap
        field_Clip3_Recap

        field_Vie_Strata
        field_Vie_Mark
        field_VIE_RECAP01
        field_VIE_RECAP02
        field_VIE_RECAP03
        field_VIE_RECAP04
        field_VIE_RECAP05

        field_s_Sample_notes
        field_Specimen_notes
        field_Bottle_ID


        field_Gear
        field_Reach
        field_Subreach
        field_Side
        field_Lon
        field_Lat
        field_RM
        field_KM
        field_GIS_X
        field_GIS_Y
        field_Length
        field_Site_2

        field_Sex
        field_Sex_Cond
        field_EF_Volts
        field_EF_Amps
        field_EF_Minutes
        field_EF_Seconds
        field_End_DateTime


        field_PitLot
        field_FishTag_Reader_Num
        field_Vie_Select_Mark_Strata

        field_VIE_RECAP06
        field_VIE_RECAP07
        field_VIE_RECAP08
        field_VIE_RECAP09
        field_VIE_RECAP10
        field_VIE_RECAP11
        field_VIE_RECAP12
        field_VIE_RECAP13
        field_VIE_RECAP14
        field_VIE_RECAP15
        field_VIE_RECAP16
        field_VIE_RECAP17
        field_VIE_RECAP18
        field_VIE_RECAP19
        field_VIE_RECAP20
        field_VIE_RECAP21
        field_Vie_Recap_Color
        field_Vie_Recap_Body_Location


        field_Tag_SAVE_SYS_DT
        field_FishTag_Reader_Time
        field_FishTag_System_Time
        field_FishTag_Lat
        field_FishTag_Lon

        field_Order

        SPECIES_DESC
        MARK_TYPE_DESC
        RECAP_YN_DESC
        DISPOSITION_DESC
        TRIP_CLIP_RECAP_DESC
        CLIP2_RECAP_DESC
        CLIP3_RECAP_DESC
        SEX_DESC
        SEX_COND_DESC
        GEAR_DESC
        PASS_DESC
        BOAT_OPERATOR_DESC
        TECHNICIAN_DESC
        OBJECTIVE_DESC
        REP_LENGTH_DESC
        SITE_DESC
        VIE_RECAP_BODY_LOCATION_DESC
        VIE_RECAP_COLOR_DESC
        VIE_SELECT_MARK_STRATA_DESC
        ORDER_DESC

    End Enum


    Public Enum fdef_enum_e_TRGD

        field_FishTag
        field_Species
        field_RecapYN
        field_Mark_Type
        field_Total_Length
        field_Fork_Length
        field_Weight
        field_Sex
        field_Sex_Cond
        field_Disposition
        field_Rep_Length
        field_Bottle_ID
        field_Tag_SAVE_SYS_DT

        field_s_Start_DateTime
        field_s_Technician
        field_s_Objective
        field_s_Site
        field_s_Pass
        field_s_Boat_Operator
        field_s_EF_Secs
        field_s_EF_Minutes
        field_s_EF_Seconds

        field_FishTag_Reader_Time
        field_FishTag_System_Time
        field_FishTag_Lat
        field_FishTag_Lon
        field_VIE_RECAP01
        field_VIE_RECAP02
        field_VIE_RECAP03
        field_VIE_RECAP04
        field_VIE_RECAP05
        field_VIE_RECAP06
        field_VIE_RECAP07
        field_VIE_RECAP08
        field_VIE_RECAP09
        field_VIE_RECAP10
        field_VIE_RECAP11
        field_VIE_RECAP12
        field_VIE_RECAP13
        field_VIE_RECAP14
        field_VIE_RECAP15
        field_VIE_RECAP16
        field_VIE_RECAP17
        field_VIE_RECAP18
        field_VIE_RECAP19
        field_VIE_RECAP20
        field_VIE_RECAP21
        field_Vie_Recap_Color
        field_Vie_Recap_Body_Location
        field_s_Sample_notes
        field_Specimen_notes
        field_s_Reach
        field_s_Lon
        field_s_Lat
        field_s_SubReach
        field_s_Site_2
        field_s_KM
        field_s_Length
        field_s_Side
        field_s_RM
        field_s_GIS_X
        field_s_GIS_Y
        field_s_EF_Volts
        field_s_EF_Amps
        field_s_End_DateTime
        field_s_Gear
        field_PitLot
        field_FishTag_Reader_Num
        field_Vie_Select_Mark_Strata
        field_Vie_Strata
        field_Vie_Mark

        'field_SPECIES_DESC
        'field_RECAP_YN_DESC
        'field_MARK_TYPE_DESC
        'field_SEX_DESC
        'field_SEX_COND_DESC
        'field_DISPOSITION_DESC
        'field_REP_LENGTH_DESC
        'field_s_TECHNICIAN_DESC
        'field_s_OBJECTIVE_DESC
        'field_s_SITE_DESC
        'field_s_PASS_DESC
        'field_s_BOAT_OPERATOR_DESC
        'field_VIE_RECAP_COLOR_DESC
        'field_VIE_RECAP_BODY_LOCATION_DESC
        'field_s_GEAR_DESC
        'field_VIE_SELECT_MARK_STRATA_DESC

    End Enum


    Public Enum fdef_enum_e_JCM_LCR

        'field_ID
        'field_Sample_ID
        'field_Recmod

        field_FishTag
        field_Species
        field_Total_Length
        field_Fork_Length
        field_Disposition
        field_Site_ID_Set_Num
        field_Site_ID_Gear
        field_s_Haul
        field_Vie_Strata
        field_Vie_Mark
        field_VIE_RECAP01
        field_VIE_RECAP02
        field_VIE_RECAP03
        field_VIE_RECAP04
        field_VIE_RECAP05
        field_VIE_RECAP06
        field_VIE_RECAP07
        field_VIE_RECAP08
        field_VIE_RECAP09
        field_VIE_RECAP10
        field_VIE_RECAP11
        field_VIE_RECAP12
        field_VIE_RECAP13
        field_VIE_RECAP14
        field_VIE_RECAP15
        field_VIE_RECAP16
        field_VIE_RECAP17
        field_VIE_RECAP18
        field_VIE_RECAP19
        field_VIE_RECAP20
        field_VIE_RECAP21

        field_Vie_Recap_Color
        field_Vie_Recap_Body_Location

        field_s_Sample_notes
        field_Specimen_notes

        field_FishTag_Reader_Time
        field_FishTag_System_Time
        field_FishTag_Lat
        field_FishTag_Lon

    End Enum


    Public Enum fdef_enum_e_AGG_HP

        'field_ID
        'field_Sample_ID
        'field_Recmod

        field_FishTag
        field_Species
        field_Total_Length
        field_Fork_Length
        field_Weight
        field_Recap_Yes_No
        field_Disposition
        field_Sex
        field_Sex_Char
        field_Sex_Cond

        field_s_Site_Notes

        field_s_Gear

        field_s_Set_Num
        field_s_Haul
        field_s_Side
        field_s_RiverMile

        field_s_Start_DateTime
        field_s_End_DateTime

        field_s_Width
        field_s_Length

        field_Specimen_notes
        field_s_Sample_notes

    End Enum


    Public Enum fdef_enum_e_AGFD_EF

        field_FishTag
        field_Species
        field_Total_Length
        field_Fork_Length
        field_Sex
        field_Sex_Cond
        field_Sex_Char
        field_Recap_Yes_No
        field_FINCLIP1
        field_Weight
        field_Disposition
        field_Bottle_Num
        field_Specimen_notes


        field_s_Site_ID
        field_s_Start_DateTime
        field_s_EF_Minutes
        field_s_EF_Seconds
        field_s_EF_Amps
        field_s_EF_Volts
        field_s_Habitat
        field_s_Hydraulic
        field_s_Substrate
        field_s_Cover
        field_s_RM_Start
        field_s_RM_END
        field_s_Side
        field_s_Trip_ID
        field_s_SAMPLE_TYPE
        field_s_Clipboard
        field_s_Crew
        field_s_Gear
        field_s_Sample_notes


        field_s_Haul
        field_s_Turbidity
        field_s_Temperature
        field_s_Turbidity_NTU
        field_s_End_DateTime
        field_FishTag_Reader_Num
        field_FishTag_Reader_Time
        field_FishTag_System_Time
        field_FishTag_Lat
        field_FishTag_Lon
        field_VIE_RECAP01
        field_VIE_RECAP02
        field_VIE_RECAP03
        field_VIE_RECAP04
        field_VIE_RECAP05
        field_VIE_RECAP06
        field_VIE_RECAP07
        field_VIE_RECAP08
        field_VIE_RECAP09
        field_VIE_RECAP10
        field_VIE_RECAP11
        field_VIE_RECAP12
        field_VIE_RECAP13
        field_VIE_RECAP14
        field_VIE_RECAP15
        field_VIE_RECAP16
        field_VIE_RECAP17
        field_VIE_RECAP18
        field_VIE_RECAP19
        field_VIE_RECAP20
        field_VIE_RECAP21
        field_Vie_Recap_Color
        field_Vie_Recap_Body_Location
        field_Order

    End Enum


    Public Enum fdef_enum_e_AGFD_HP


        field_FishTag
        field_Species
        field_Total_Length
        field_Fork_Length
        field_Sex
        field_Sex_Cond
        field_Sex_Char
        field_Recap_Yes_No
        field_FINCLIP1
        field_Weight
        field_Disposition
        field_Bottle_Num
        field_Specimen_notes


        field_s_Site_ID
        field_s_GPS_ID
        field_s_RiverMile
        field_s_Set_Num
        field_s_Start_DateTime
        field_s_End_DateTime
        field_s_Habitat
        field_s_Hydraulic
        field_s_Substrate
        field_s_Cover
        field_s_Trip_ID
        field_s_SAMPLE_TYPE
        field_s_Clipboard
        field_s_Crew
        field_s_Gear
        field_s_Sample_notes


        field_s_Haul
        field_s_Turbidity
        field_s_Temperature
        field_s_Turbidity_NTU
        field_s_Side
        field_FishTag_Reader_Num
        field_FishTag_Reader_Time
        field_FishTag_System_Time
        field_FishTag_Lat
        field_FishTag_Lon
        field_VIE_RECAP01
        field_VIE_RECAP02
        field_VIE_RECAP03
        field_VIE_RECAP04
        field_VIE_RECAP05
        field_VIE_RECAP06
        field_VIE_RECAP07
        field_VIE_RECAP08
        field_VIE_RECAP09
        field_VIE_RECAP10
        field_VIE_RECAP11
        field_VIE_RECAP12
        field_VIE_RECAP13
        field_VIE_RECAP14
        field_VIE_RECAP15
        field_VIE_RECAP16
        field_VIE_RECAP17
        field_VIE_RECAP18
        field_VIE_RECAP19
        field_VIE_RECAP20
        field_VIE_RECAP21
        field_Vie_Recap_Color
        field_Vie_Recap_Body_Location

        field_Order

    End Enum


    Public Enum fdef_enum_e_BTELSS

        '  field_ID
        '  field_Sample_ID
        '  field_Recmod


        field_Site

        field_Species
        field_Fork_Length
        field_Disposition
        field_Bottle_ID

        field_Specimen_notes

        field_START_DATETIME
        field_END_DATETIME
        field_EF_Minutes
        field_EF_Seconds
        field_EF_TOTAL_SECONDS

        field_EF_RUN_NUM
        field_EF_VOLTS
        field_EF_AMPS

        field_Boat_Operator
        field_Technician
        field_CREW

        field_TRIP_ID

        field_s_Sample_notes

        field_HABITAT_CODE
        field_START_RM
        field_SIDE_CODE
        field_GEAR_CODE
        field_EF_DISTANCE_METERS
        field_Angle
        field_RIVER_CODE


        field_HO1
        field_HO2
        field_HO3
        field_HO4

        field_HE1
        field_HE2
        field_HE3
        field_HE4

        field_EMERGE_IDENT
        field_H_EMERGE
        field_H_EDGE
        field_Otolith_notes


        field_FishTag
        field_Tag_SAVE_SYS_DT
        field_FishTag_Reader_Time
        field_FishTag_System_Time
        field_FishTag_Lat
        field_FishTag_Lon
        field_FishTag_Reader_Num
        field_PitLot

        field_Verified

        field_RecapYN
        field_Total_Length
        field_Weight
        field_Mark_Type

        field_Finclip1
        field_Finclip2
        field_Finclip3
        field_Finclip4


        field_VIE_RECAP01
        field_VIE_RECAP02
        field_VIE_RECAP03
        field_VIE_RECAP04
        field_VIE_RECAP05
        field_VIE_RECAP06
        field_VIE_RECAP07
        field_VIE_RECAP08
        field_VIE_RECAP09
        field_VIE_RECAP10
        field_VIE_RECAP11
        field_VIE_RECAP12
        field_VIE_RECAP13
        field_VIE_RECAP14
        field_VIE_RECAP15
        field_VIE_RECAP16
        field_VIE_RECAP17
        field_VIE_RECAP18
        field_VIE_RECAP19
        field_VIE_RECAP20
        field_VIE_RECAP21
        field_Vie_Recap_Color
        field_Vie_Recap_Body_Location


        field_Order


    End Enum
















End Module
