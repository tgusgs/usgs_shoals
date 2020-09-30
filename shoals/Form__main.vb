

#Region "Expand/Collapse"

'CTRL+M CTRL+M (that's two key presses!) - collapse/open the current parent region

'CTRL+M CTRL+L - Collapse/Open all regions in document recursively (meaning you might get only one line in the document - one big namespace region which Is collapsed Or you'll see the entire page code uncollapsed

'CTRL+M CTRL+O - Collapse all regions Not recursively

#End Region


#Region "Notes"




'
'https://msdn.microsoft.com/en-us/library/system.windows.forms.datagridview.columns(v=vs.110).aspx
'
'https://www.codeproject.com/questions/663529/how-to-change-backcolor-for-entire-column-in-a-dat
'
'http://www.vbforums.com/showthread.php?445324-RESOLVED-DataGridView-HeaderCell-Color-changing
'
'https://www.bing.com/search?q=vb.net%20datagridview%20column%20header%20backcolor&qs=n&form=QBRE&sp=-1&pq=vb.net%20datagridview%20column%20header%20backcolor&sc=1-43&sk=&cvid=156A81C765B445BD8EAC36F918D373CB
'




'TTag
'3dd.9898777777

'3dd.1234567890


'main_DateTimeDisplay_label

'Plum

'Control

'Violet

'
'LightBlue
'occasion_enum.e_Tag_History_Found
'found_Tag_History
'tagHistory_dataGridView
'tagHistory_ON


'ctl_LabelDesc
'fctrl_stars_labels
'fctrl_stars_labels(fieldnum).Visible = Stars_Show


'If ok Then
'fctrl(fieldnum).chk_field_OK = True
'If Array.IndexOf(fdef_BasicStructure_indx, fieldnum) < 0 Then
'fctrl(fieldnum).ctl_LabelDesc.ForeColor = TextColor_Label_OK
'fctrl(fieldnum).ctl_LabelDesc.BorderStyle = BorderStyle_Label_OK
'fctrl_stars_labels(fieldnum).Visible = False
'End If
'Else
'fctrl(fieldnum).chk_field_OK = False
'If Array.IndexOf(fdef_BasicStructure_indx, fieldnum) < 0 Then
'fctrl(fieldnum).ctl_LabelDesc.ForeColor = TextColor_Label_Problem
'fctrl(fieldnum).ctl_LabelDesc.BorderStyle = BorderStyle_Label_Problem
'fctrl_stars_labels(fieldnum).Visible = Stars_Show
'End If
'End If
'
'
'
'
'
'
'
'
' 
' {done}  Dim inFile As IO.StreamReader = My.Computer.FileSystem.OpenTextFileReader(pittag_tabdelimited_input_filepath)
'
'
' add PIT_CLIP if necessary to Marktype
'   if detect tag default to PIT_CLIP
'
'
' Check edit last for change to Specimen, use logic for NFC
'
' Add upload to USGS ftp of trip_.bin  trip_AGFD.bin, trip_FWS.bin, trip_GCES.bin chk every 15 min 6:00am to 10:00pm
'   produce provisional_date chk main logic to look for latest provisional.
'
' Add download of latest provisional
'
'  Server remove older than two days past previous provisional
'
'



'
'
'
'
' Modify dasa combobox to   1) allow more time to type in to search codes
'                           2) allow tab to select what's highlighted on pull down
'
'
'
'
'
'
'
'
'
'
'
'
'
' - x --- New Sample --- clear ticker tape / on/off = clear
'
'
' - x --- if delete record, decrement specimen_cnt
'
' - x --- tickertape fillin TAG & dateTime
'
'
'
' - x --- No tab stop on Notes
'
'
'
'               ? err found defaulting to new control file template ?
'
' - x --- don't allow overwrite of data file from control file save dialog
'
'
' - x --- re_init mod form load public variables
'
' - x --- reset tab stops
'
' - x --- deal with fishtag_reader_num
' - x ---  find during init and set equal to CONTROL place holder variable
'
' Rename control file and build new one if find unknown stuff
'
'
' -x --- When rename data file, insert date time at end instead of beginning, then user might]
'        notice extra data files
'
'
'
' - x ---  Edit last does not restore VIE ??? can't dupe problem
'
'
'
' x - Set default field in VIE
'	
'	
'	
'
'
'
'
' - x ---  Fishin - (gcmrc) / Shoal (main release with user definable controls){get tab order in there somehow}
'
' - x --- show project name at top in form label
'
' - x --- If project_name then
' - x ---   tailored logic ...
' - x --- EndIf
'
'
'
' - x --- New startup screen, sets project saved in MySettings
' - x ---  New button on System Screen to relaunch new startup screen and switch to another project.
'
' - x --- Each project gets its own form with dup of main form tabs
' - x ---  Controls and Tabs are named with precursor JCM_MAIN_x_FishTag --- | ixnay in tag _x - means don't copy to main form tabs
'
'
'
'
' ---------------------------------------------------------
'
'
'
'
' add keyword to tags [Remember Last Selection] for combo boxes so will position on last 
'  when pulled down
'
'
'

'
' https://msdn.microsoft.com/en-us/library/system.windows.forms.control.isinputkey%28v=vs.100%29.aspx
'

' dup_tags


' fork length check vs Total length
' also weight length algorithm


'
' ====================================================================================================================
'

'
' add GUI method to create new blank template and also to clear last remembered control file path
'       also may want be able to forget last remembered com port
'

'
' --- check error numbers
'


'
' ??? add weight length relationship ???
'
'



'
' add [default_yesterday] [default_today] [default_tomorrow]
' 
' 


'
' add [StartField: Sample]  [StartField: Specimen] - change default focus field
'


'
' dim first seven lines to keep after read control file, 
'   then plop into grid when edit and replace first three lines with DateTime & WhoAmI string
'

'
' to chk if any input, build default gui array filled after reading control file.  then compare to current get array output fctrl_default()
'


'
' for 'near real time' edit of field, use template control file output to ctrl_fields(63), 
'  then reread ctrl_fields(63) will reset as if new control file.
'




'
' make touch pad drag-able
'



'
' add Excel macro file to resources for when generate default control file
'  [required] [sticky] added to all fields  make all text boxes Integer with min max default
'
' use shell command with filename on command line to execute excel to open generated tsv file
'


'
' Duplicates:  add system->options->length of time to be prompted for duplicates
'
' Use bright yellow background for waiting for prompt;  green for accepted by accept button
' or by length of time since last or accept dups_ radio button  red for rejected
' 


'
' add field change panel in main for sample and specimen
'
'

'
' convert main buttons to labels - maybe don't need to ??? 4/27/2015
'


'
' add speech - add [voice Map Page]
'




#End Region


Public Class Form__main


#Region "Debug Turn Off Timers / Auto Reader Detect" '                 Debug - turn off sysTime Display&Battery Status | Auto Reader Detect


    'https://www.dotnetheaven.com/article/timers-in-vb.net


    ' Note: turn off timers interactively
    '       Alt-Click 
    '                   Battery Power Bar
    '                   Adjust System Date
    '
    Const StatusTimers_TrueON_FalseDEBUG As Boolean = True '           Debug - turn off sysTime Display and Battery Status (set to False)


    ' Note: start DiscoverReader interactively
    '       PORTS - tab 
    '
    Const PitTag_reader_TrueON_FalseDEBUG As Boolean = True '          Debug - turn off autostart pittag reader task (set to False)


#End Region '                            Debug - turn off sysTime Display&Battery Status | Auto Reader Detect


#Region "Define Fields" '                                               Define Fields

    Public Header_Fields_chk() As String = {"ID", "SAMPLE_ID", "RECMOD"}
    Public Const Header_Fields_chk_end As String = "END_REC"

    Public Const Data_Fields_chk_end As String = "ENDREC"

    Public control_file_top_comment_lines() As String = Nothing

    Public control_file_Edited_datetime As Date = Nothing


    'Public field_tab_Sample_DefaultFocus As Integer = 0 ' fdef_enum.field_s_Site
    'Public field_tab_Specimen_DefaultFocus As Integer = 0 'fdef_enum.field_Species


    'Enum fdef_enum

    '    field_ID
    '    field_Recmod
    '    field_Sample_ID



    '    'field_s_Site
    '    'field_s_Pass
    '    'field_s_Start_DateTime
    '    'field_s_End_DateTime
    '    'field_s_EF_Amps
    '    'field_s_EF_Volts
    '    'field_s_EF_Minutes
    '    'field_s_EF_Seconds
    '    'field_s_Gear
    '    'field_s_Boat_Operator
    '    'field_s_Technician
    '    field_s_RiverMile
    '    field_s_GIS_X
    '    field_s_GIS_Y



    '    field_FishTag
    '    field_FishTag_Reader_Time
    '    field_FishTag_System_Time
    '    field_FishTag_Lat
    '    field_FishTag_Lon


    '    'field_RecapYN
    '    'field_Mark_Type

    '    'field_Species

    '    'field_Fish_Total_Length
    '    'field_Fork_Length
    '    'field_Weight
    '    'field_Sex
    '    'field_Sex_Cond
    '    'field_Disposition
    '    'field_Bottle_ID

    '    field_FishTag_Reader_Num
    '    field_PitLot



    '    'field_Vie_Select_Mark_Strata

    '    'field_Vie_Mark
    '    'field_Vie_Strata


    '    field_VIE_RECAP01
    '    field_VIE_RECAP02
    '    field_VIE_RECAP03
    '    field_VIE_RECAP04
    '    field_VIE_RECAP05
    '    field_VIE_RECAP06
    '    field_VIE_RECAP07
    '    field_VIE_RECAP08
    '    field_VIE_RECAP09
    '    field_VIE_RECAP10
    '    field_VIE_RECAP11
    '    field_VIE_RECAP12
    '    field_VIE_RECAP13
    '    field_VIE_RECAP14
    '    field_VIE_RECAP15
    '    field_VIE_RECAP16
    '    field_VIE_RECAP17
    '    field_VIE_RECAP18
    '    field_VIE_RECAP19
    '    field_VIE_RECAP20
    '    field_VIE_RECAP21

    '    field_Vie_Recap_Color
    '    field_Vie_Recap_Body_Location

    '    field_s_Sample_notes
    '    field_Specimen_notes

    'End Enum
    'Friend fdef_str() As String = [Enum].GetNames(GetType(fdef_enum))


    Enum fdef_BasicStructure_Header_enum
        e_ID
        e_SAMPLE_ID
        e_RECMOD
    End Enum
    Friend fdef_BasicStructure_Header_str() As String = [Enum].GetNames(GetType(fdef_BasicStructure_Header_enum)) _
                                                              .Select((Function(p) Replace(p, "e_", "", 1, 1).Trim())) _
                                                              .Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()

    Friend fdef_BasicStructure_indx() As Integer = {fdef_first_enum.field_ID,
                                                    fdef_first_enum.field_Sample_ID,
                                                    fdef_first_enum.field_Recmod
                                                   }


    Friend fdef_FIRST_OBSERVATIONAL_DATA As Integer = fdef_BasicStructure_indx.GetUpperBound(0) + 1


    Friend fdef_Hidden_indx() As Integer = {fdef_enum.field_FishTag_Reader_Time,
                                            fdef_enum.field_FishTag_System_Time,
                                            fdef_enum.field_FishTag_Lat,
                                            fdef_enum.field_FishTag_Lon,
                                            fdef_enum.field_Verified}



    Friend fdef_NoteFields_indx() As Integer = {fdef_enum.field_s_Sample_notes,
                                                fdef_enum.field_Specimen_notes}


    Enum display_bounds_Control_Names_enum
        e_display_bounds_Sample_richtextbox
        e_display_bounds_Specimen_richtextbox
    End Enum
    Friend display_bounds_Control_Names_str() As String = [Enum].GetNames(GetType(display_bounds_Control_Names_enum)) _
                                                        .Select((Function(p) Replace(p, "e_", "", 1, 1).Trim())) _
                                                        .Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()

    Public global_displayBounds_Sample_richtextbox As RichTextBox = Nothing '                   e_display_bounds_Sample_richtextbox
    Public global_displayBounds_Specimen_richtextbox As RichTextBox = Nothing '                 e_display_bounds_Specimen_richtextbox
    Public global_displayBounds_richtextboxes(1) As RichTextBox '                               0=Sample, 1=Specimen



    Friend field_FishTag_Reader_Num_fctrl_textbox As TextBox = Nothing

    Friend FishTag_fctrl_indx As Integer = 0

    Public Structure fctrl_struc

        Public Ctrl_orig As Control

        Public Ctrl As Control
        Public CtrlName As String
        Public CtrlType As Integer
        Public CtrlType_str As String

        Public CtrlTag As String
        Public CtrlTabIndex As Integer
        Public CtrlAdded As Boolean

        Public CtrlTabName_indx As Integer
        Public CtrlGroupBoxName_indx As Integer

        Public Sticky As Boolean
        Public Required As Boolean

        Public Required_tmp As Boolean

        Public Relation_failed As Boolean

        'Public Required_OverRidden As Boolean  ' for existing file that has no lookup combo value
        'Public Required_OverRideVal As Boolean

        Public EmptyOK As Boolean
        Public ok_to_Clear As Boolean

        Public FieldName As String
        Public FieldColumnName As String

        Public FieldDataType As Integer
        Public FieldDataType_str As String

        Public Min_str As String
        Public Min_SpecifiedInCtrlFile As Boolean

        Public Max_str As String
        Public Max_SpecifiedInCtrlFile As Boolean

        Public MinCharLen As Integer
        Public MinCharLen_SpecifiedInCtrlFile As Boolean

        Public MaxCharLen As Integer
        Public MaxCharLen_SpecifiedInCtrlFile As Boolean

        Public MinValue As Double
        Public MaxValue As Double

        Public MinDate As Date
        Public MaxDate As Date

        Public MinDate_quotidian As Integer
        Public MaxDate_quotidian As Integer

        Public MinDate_quotidian_date As Date
        Public MaxDate_quotidian_date As Date

        Public FieldIsNumeric As Boolean
        Public FieldIsDate As Boolean

        Public ChkMinimum As Boolean
        Public ChkMaximum As Boolean
        Public ChkCharLenMin As Boolean
        Public ChkCharLenMax As Boolean

        Public chk_field_OK As Boolean
        Public chk_field_Skip_StrucHiddenNote As Boolean
        Public chk_field_Override As Boolean

        Public Combo_Item_Inserted As Boolean
        Public Combo_Item_Inserted_Code As String
        Public Combo_Item_Inserted_Descrip As String

        Public Combo_Items() As String
        Public Combo_codes() As String
        Public Combo_descrips() As String

        Public Combo_OutputFieldDescrip_indx As Integer
        Public Combo_Descrip_FieldColumnName As String

        Public Default_Combo_str As String
        Public Default_Combo_index As Integer

        Public Default_SpecifiedInCtrlFile As Boolean
        Public Default_Str As String
        Public Default_Number As Double
        Public Default_Date As Date

        Public Default_Date_quotidian As Integer
        Public Default_Date_quotidian_date As Date


        Public Date_ResetTimeOnly As Boolean

        Public ctl_TextBox As TextBox
        Public ctl_Textbox_dasa_Decimal As c_dasa_NumericTextBox_Decimal
        Public ctl_Textbox_dasa_Integer As c_dasa_NumericTextBox_Integer

        Public ctl_RichTextBox As RichTextBox

        Public ctl_ComboBox As ComboBox
        Public ctl_ComboBox_dasa As c_dasa_ComboBox

        Public ctl_DateTimePicker As DateTimePicker
        Public ctl_DateTimePicker_dasa As c_dasa_DateTimePicker

        Public ctl_LabelDesc As Label


        Public field_DisplayBounds_TopLine As String
        Public field_DisplayBounds_BottomLine As String

        Public IsTabStopMin As Boolean
        Public IsTabStopMax As Boolean

        Public Ctrl_handle As IntPtr

        Public order As Integer
        Public order_desc As Integer

        Public order_review As Integer
        Public order_file As Integer

        Public NFC_first_text As String
        Public NFC_first_text_chk As Boolean
        Public NFC_first_Combo_is_type As Boolean
        Public NFC_first_Combo_dasa_is_type As Boolean
        Public NFC_first_Combo_index As Integer

    End Structure

    ' Friend fctrl(fdef_str.GetUpperBound(0)) As fctrl_struc
    Friend fctrl() As fctrl_struc

    Friend fctrl_tags() As String = Nothing
    Friend fctrl_CtrlNames() As String = Nothing
    Friend fctrl_LabelDescNames() As String = Nothing
    Friend fctrl_stars_labels() As Label = Nothing
    Friend fctrl_stars_labels_name() As String = Nothing
    Friend fctrl_focus_panels() As Panel = Nothing
    Friend fctrl_focus_panels_name() As String = Nothing
    Friend fctrl_focus_panels_parentColor() As Color = Nothing

    'Friend fctrl_order(fctrl.GetUpperBound(0)) As Integer
    Friend fctrl_order() As Integer


    Public Structure rctrl_struc

        'Public Ctrl_orig As Control

        'Public Ctrl As Control
        'Public CtrlName As String
        'Public CtrlType As Integer
        'Public CtrlType_str As String

        'Public CtrlTag As String
        'Public CtrlTabIndex As Integer
        'Public CtrlAdded As Boolean

        'Public CtrlTabName_indx As Integer
        'Public CtrlGroupBoxName_indx As Integer

        'Public Sticky As Boolean
        'Public Required As Boolean

        'Public Required_tmp As Boolean

        'Public Required_OverRidden As Boolean  ' for existing file that has no lookup combo value
        'Public Required_OverRideVal As Boolean

        Public EmptyOK As Boolean
        Public ok_to_Clear As Boolean

        Public FieldName As String
        Public FieldColumnName As String

        Public FieldDataType As Integer
        Public FieldDataType_str As String

        Public Min_str As String
        Public Min_SpecifiedInCtrlFile As Boolean

        Public Max_str As String
        Public Max_SpecifiedInCtrlFile As Boolean

        Public MinCharLen As Integer
        Public MinCharLen_SpecifiedInCtrlFile As Boolean

        Public MaxCharLen As Integer
        Public MaxCharLen_SpecifiedInCtrlFile As Boolean

        Public MinValue As Double
        Public MaxValue As Double

        Public MinDate As Date
        Public MaxDate As Date

        Public FieldIsNumeric As Boolean
        Public FieldIsDate As Boolean

        Public ChkMinimum As Boolean
        Public ChkMaximum As Boolean
        Public ChkCharLenMin As Boolean
        Public ChkCharLenMax As Boolean

        Public chk_field_OK As Boolean
        Public chk_field_Skip_StrucHiddenNote As Boolean
        Public chk_field_Override As Boolean

        Public Combo_Item_Inserted As Boolean
        Public Combo_Item_Inserted_Code As String
        Public Combo_Item_Inserted_Descrip As String

        Public Combo_Items() As String
        Public Combo_codes() As String
        Public Combo_descrips() As String

        Public Combo_OutputFieldDescrip_indx As Integer
        Public Combo_Descrip_FieldColumnName As String

        Public Default_Combo_str As String
        Public Default_Combo_index As Integer

        Public Default_SpecifiedInCtrlFile As Boolean
        Public Default_Str As String
        Public Default_Number As Double
        Public Default_Date As Date

        Public Date_ResetTimeOnly As Boolean

        'Public ctl_TextBox As TextBox
        'Public ctl_Textbox_dasa_Decimal As c_dasa_NumericTextBox_Decimal
        'Public ctl_Textbox_dasa_Integer As c_dasa_NumericTextBox_Integer

        'Public ctl_RichTextBox As RichTextBox

        'Public ctl_ComboBox As ComboBox
        'Public ctl_ComboBox_dasa As c_dasa_ComboBox

        'Public ctl_DateTimePicker As DateTimePicker
        'Public ctl_DateTimePicker_dasa As c_dasa_DateTimePicker

        'Public ctl_LabelDesc As Label


        Public field_DisplayBounds_TopLine As String
        Public field_DisplayBounds_BottomLine As String

        'Public IsTabStopMin As Boolean
        'Public IsTabStopMax As Boolean

        Public active As Boolean

    End Structure
    Friend rctrl(rdef_str.GetUpperBound(0)) As rctrl_struc



    Public Overloads Function fctrl_CtrlName_indx(Optional ByVal Ctrl_name As String = Nothing) As Integer
        Dim result = -1
        If Not (IsNothing(Ctrl_name)) Then
            result = Array.IndexOf(fctrl_CtrlNames, Ctrl_name)
            If result < 0 Then result = Array.IndexOf(fctrl_LabelDescNames, Ctrl_name)
            If result < 0 Then result = Array.IndexOf(fctrl_stars_labels_name, Ctrl_name)
            If result < 0 Then result = Array.IndexOf(fctrl_focus_panels_name, Ctrl_name)
        End If
        Return result
    End Function
    Public Overloads Function fctrl_CtrlName_indx(Optional Ctrl As Control = Nothing) As Integer
        Dim result As Integer = -1
        If Not (IsNothing(Ctrl)) Then result = fctrl_CtrlName_indx(Ctrl.Name)
        Return result
    End Function
    Public Overloads Function fctrl_CtrlName_indx(Optional Sender As Object = Nothing) As Integer
        Dim result As Integer = -1
        If Not (IsNothing(Sender)) Then result = fctrl_CtrlName_indx(DirectCast(Sender, Control).Name)
        Return result
    End Function


    Public Sub Init_fctrl_zero()

        ReDim fctrl_order(fdef_str.GetUpperBound(0))

        ReDim fctrl(fdef_str.GetUpperBound(0))

        ReDim fctrl_CtrlNames(fdef_str.GetUpperBound(0))


        For i As Integer = 0 To fctrl.GetUpperBound(0)

            fctrl(i).order = -1         'fctrl.GetUpperBound(0) - i
            fctrl(i).order_desc = -1    'fctrl.GetUpperBound(0) - i
            fctrl_order(i) = -1         'i 'fctrl.GetUpperBound(0) - i

            fctrl(i).Ctrl_orig = Nothing

            fctrl(i).Ctrl = Nothing
            fctrl(i).CtrlName = ""
            fctrl(i).CtrlType = -999
            fctrl(i).CtrlType_str = ""

            fctrl(i).CtrlTag = ""

            fctrl(i).CtrlTabName_indx = -999
            fctrl(i).CtrlGroupBoxName_indx = -999

            fctrl(i).Sticky = False
            fctrl(i).Required = False

            'fctrl(i).Required_OverRidden = False
            'fctrl(i).Required_OverRideVal = False

            fctrl(i).EmptyOK = True

            fctrl(i).FieldName = fdef_str(i)
            fctrl(i).FieldColumnName = BuildFileHeader_Derive_FieldColumnName(i)

            fctrl(i).FieldDataType = ControlFile_KeyAll_enum.e_character
            fctrl(i).FieldDataType_str = ControlFile_KeyAll_str(ControlFile_KeyAll_enum.e_character)

            fctrl(i).Min_str = ""
            fctrl(i).Min_SpecifiedInCtrlFile = False

            fctrl(i).Max_str = ""
            fctrl(i).Max_SpecifiedInCtrlFile = False

            fctrl(i).MinCharLen = 0
            fctrl(i).MinCharLen_SpecifiedInCtrlFile = False

            fctrl(i).MaxCharLen = 255
            fctrl(i).MaxCharLen_SpecifiedInCtrlFile = False

            fctrl(i).MinValue = 0
            fctrl(i).MaxValue = 100

            fctrl(i).MinDate = sys_default_date
            fctrl(i).MaxDate = sys_default_date

            fctrl(i).MinDate_quotidian = 0
            fctrl(i).MaxDate_quotidian = 0

            fctrl(i).MinDate_quotidian_date = sys_default_date
            fctrl(i).MaxDate_quotidian_date = sys_default_date

            fctrl(i).FieldIsNumeric = False
            fctrl(i).FieldIsDate = False

            fctrl(i).ChkMinimum = False
            fctrl(i).ChkMaximum = False
            fctrl(i).ChkCharLenMin = False
            fctrl(i).ChkCharLenMax = False

            fctrl(i).chk_field_OK = False
            fctrl(i).chk_field_Skip_StrucHiddenNote = False
            fctrl(i).chk_field_Override = False

            fctrl(i).Combo_Item_Inserted = False
            fctrl(i).Combo_Item_Inserted_Code = ""
            fctrl(i).Combo_Item_Inserted_Descrip = ""

            fctrl(i).Combo_Items = Nothing
            fctrl(i).Combo_codes = Nothing
            fctrl(i).Combo_descrips = Nothing

            fctrl(i).Combo_OutputFieldDescrip_indx = -1
            fctrl(i).Combo_Descrip_FieldColumnName = ""

            fctrl(i).Default_Combo_str = ""
            fctrl(i).Default_Combo_index = -999

            fctrl(i).Default_SpecifiedInCtrlFile = False
            fctrl(i).Default_Str = ""
            fctrl(i).Default_Number = -999
            fctrl(i).Default_Date = sys_default_date_01

            fctrl(i).Default_Date_quotidian = 0
            fctrl(i).Default_Date_quotidian_date = sys_default_date_01

            fctrl(i).Date_ResetTimeOnly = False


            fctrl(i).ctl_TextBox = Nothing
            fctrl(i).ctl_Textbox_dasa_Integer = Nothing
            fctrl(i).ctl_Textbox_dasa_Decimal = Nothing

            fctrl(i).ctl_RichTextBox = Nothing

            fctrl(i).ctl_ComboBox = Nothing
            fctrl(i).ctl_ComboBox_dasa = Nothing

            fctrl(i).ctl_DateTimePicker = Nothing
            fctrl(i).ctl_DateTimePicker_dasa = Nothing


            fctrl(i).ctl_LabelDesc = Nothing

            fctrl(i).field_DisplayBounds_TopLine = ""
            fctrl(i).field_DisplayBounds_BottomLine = ""

            fctrl(i).ok_to_Clear = False

            fctrl(i).IsTabStopMin = False
            fctrl(i).IsTabStopMax = False

            fctrl_CtrlNames(i) = ""
        Next

        'For i As Integer = 0 To fdef_BasicStructure_indx.GetUpperBound(0)
        '    fctrl(fdef_BasicStructure_indx(i)).chk_field_Skip_StrucHiddenNote = True
        'Next

        'For i As Integer = 0 To fdef_Hidden_indx.GetUpperBound(0)
        '    fctrl(fdef_Hidden_indx(i)).chk_field_Skip_StrucHiddenNote = True
        'Next

        'For i As Integer = 0 To fdef_NoteFields_indx.GetUpperBound(0)
        '    fctrl(fdef_NoteFields_indx(i)).chk_field_Skip_StrucHiddenNote = True
        'Next

    End Sub


    Enum ControlFile_KeyAll_enum

        e_column

        e_sticky
        e_required

        e_list_begin
        e_list_end

        e_type
        e_date
        e_decimal
        e_integer
        e_character

        e_default
        e_min
        e_max
        e_min_len
        e_max_len

        e_date_reset_time_only
    End Enum
    Friend ControlFile_KeyAll_str() As String = [Enum].GetNames(GetType(ControlFile_KeyAll_enum)) _
                                                      .Select((Function(p) Replace(p, "e_", "", 1, 1).Trim())) _
                                                      .Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()




    Friend ControlFile_DataTypes_indx() As Integer = {ControlFile_KeyAll_enum.e_date,
                                                      ControlFile_KeyAll_enum.e_decimal,
                                                      ControlFile_KeyAll_enum.e_integer,
                                                      ControlFile_KeyAll_enum.e_character}

    Friend ControlFile_KeyWords_Combo_List_indx() As Integer = {ControlFile_KeyAll_enum.e_list_begin,
                                                                ControlFile_KeyAll_enum.e_list_end,
                                                                ControlFile_KeyAll_enum.e_default}

    Friend ControlFile_KeyWords_Require_Qual_indx() As Integer = {ControlFile_KeyAll_enum.e_column,
                                                                  ControlFile_KeyAll_enum.e_type,
                                                                  ControlFile_KeyAll_enum.e_default,
                                                                  ControlFile_KeyAll_enum.e_min,
                                                                  ControlFile_KeyAll_enum.e_max,
                                                                  ControlFile_KeyAll_enum.e_min_len,
                                                                  ControlFile_KeyAll_enum.e_max_len}


    Friend ControlFile_KeyWords_Singletons() As Integer = {ControlFile_KeyAll_enum.e_date_reset_time_only}



    Enum ControlFile_TrueFalse_enum

        e_true
        e_false

    End Enum
    Friend ControlFile_TrueFalse_str() As String = [Enum].GetNames(GetType(ControlFile_TrueFalse_enum)) _
                                                         .Select((Function(p) Replace(p, "e_", "", 1, 1).Trim())) _
                                                         .Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()

    Enum ControlFile_DateRelative_quotidian_enum
        e_
        e_yesterday
        e_today
        e_tomorrow
    End Enum
    Friend ControlFile_DateRelative_quotidian_str() As String = [Enum].GetNames(GetType(ControlFile_DateRelative_quotidian_enum)) _
                                                      .Select((Function(p) Replace(p, "e_", "", 1, 1).Trim())) _
                                                      .Where(Function(p) True).ToArray()

    Function quotidian_date(ByVal quotidian_num As Integer, Optional max As Boolean = False, Optional default_add_one_sec As Boolean = False) As Date
        Dim result As Date = sys_default_date
        If quotidian_num > 0 Then
            If max Then
                result = DateTime.Today + New TimeSpan((quotidian_num - 2), 11, 59, 59)
            ElseIf default_add_one_sec Then
                'result = DateTime.Today + New TimeSpan((quotidian_num - 2), 0, 0, 1)
                result = DateTime.Today + New TimeSpan((quotidian_num - 2), 0, 1, 0) ' 7-14-2018 add one minute
            Else
                result = DateTime.Today + New TimeSpan((quotidian_num - 2), 0, 0, 0)
            End If
        End If

        Return result
    End Function



    Enum sys_var_types_enum
        e_String
        e_Integer
        e_Double
        e_Decimal
        e_Date
    End Enum
    Friend sys_var_types_str() As String = [Enum].GetNames(GetType(sys_var_types_enum)) _
                                                 .Select((Function(p) Replace(p, "e_", "", 1, 1).Trim())) _
                                                 .Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()


    Enum sys_ctrl_types_enum

        e_TextBox
        e_c_dasa_NumericTextBox_Integer
        e_c_dasa_NumericTextBox_Decimal

        e_RichTextBox

        e_ComboBox
        e_c_dasa_ComboBox

        e_DateTimePicker
        e_c_dasa_DateTimePicker

        e_Label

        e_Button

        e_RadioButton

        e_Panel

    End Enum
    Friend sys_ctrl_types_str() As String = [Enum].GetNames(GetType(sys_ctrl_types_enum)) _
                                                  .Select((Function(p) Replace(p, "e_", "", 1, 1).Trim())) _
                                                  .Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()




    Friend zctrl_names() As String = Nothing                                ' name in design window
    Friend zctrl() As Control = Nothing                                     ' buttons, radioButtons, combobox
    Friend zctrl_button() As Button = Nothing                               ' buttons
    Friend zctrl_combobox() As ComboBox = Nothing                           ' comboboxes
    Friend zctrl_radiobutton() As RadioButton = Nothing                     ' radioButtons
    Friend zctrl_label() As Label = Nothing                                 ' label
    Friend zctrl_panel() As Panel = Nothing                                 ' panel
    Friend zctrl_used() As Boolean


#End Region '                                                         Define Fields


#Region "Define Tabs" '                                                 Define Tabs


    ' main tab control indexes - reset during main form load event by searching on tab text
    Enum tab_index_enum
        e_System
        e_Sample
        e_Specimen
        e_VIE
        e_Review
    End Enum
    Friend tab_index_str() As String = [Enum].GetNames(GetType(tab_index_enum)) _
                                              .Select((Function(p) Replace(p, "e_", "", 1, 1).Trim())) _
                                              .Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()

    Friend tab_index_indx() As Integer = CType([Enum].GetValues(GetType(tab_index_enum)), Integer())

    Friend tab_ctrl_names_str([Enum].GetValues(GetType(tab_index_enum)).GetUpperBound(0)) As String


    Enum tab_indicator_enum
        e_tab_system_indicator_label
        e_tab_sample_indicator_label
        e_tab_specimen_indicator_label
        e_tab_vie_indicator_label
        e_tab_review_indicator_label
    End Enum
    Friend tab_indicator_str() As String = [Enum].GetNames(GetType(tab_indicator_enum)) _
                                                 .Select((Function(p) Replace(p, "e_", "", 1, 1).Trim())) _
                                                 .Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()

    Friend tab_indicator_ctrls() As Label = Nothing
    Friend tab_indicator_indx() As Integer = CType([Enum].GetValues(GetType(tab_indicator_enum)), Integer())


    ' containing group boxes determine field clearing for New Sample and New Specimen
    Enum GroupBoxNames_enum
        e_Sample_groupbox
        e_Specimen_groupbox
        e_VIE_groupbox
        e_Replicate_groupbox
        e_Fields_groupbox
        e_nothing
    End Enum
    Friend GroupBoxNames_str() As String = [Enum].GetNames(GetType(GroupBoxNames_enum)) _
                                                 .Select((Function(p) Replace(p, "e_", "", 1, 1).Trim())) _
                                                 .Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()

    ' last focused index
    Dim tab_fctrl_last_focused_indx() As Integer = Nothing '            when switching to tabs, set focus to field last working on
    Dim tab_fctrl_last_focused_indx_restore() As Integer = Nothing '    after edit, return to same input control before edit was initiated



#End Region '                                                           Define Tabs


#Region "Globals" '                                                     Globals


#Region "ScreenPause,  Drive Paths, and WhoAmI, ID_stringFunctions"


    Public pause_display_base As Double = 1000 ' milliseconds
    Public pause_display_multipler As Double = 1
    Public Function pause_display() As Integer
        Return CInt(pause_display_base * pause_display_multipler)
    End Function

    ' system default date = 1/1/1900 12:00am
    Public Const sys_default_date As Date = #1/1/2018#
    Public Const sys_default_date_01 As Date = #1/1/2018 00:01#

    Public program_start_DateTime As Date = Now



    ' Program Name, Path and Color variables


    Public ProgramNameShort_c As String = System.Reflection.Assembly.GetExecutingAssembly.GetName.Name
    Public ProgramNameShort_NoVersion_c As String = ProgramNameShort_c.Substring(0, ProgramNameShort_c.IndexOf("_v"))

    Public ProjectShort_c As String = Project_version_str
    Public ProjectShort_NoVersion_c As String = Project_name_str

    'Public Const ProjectShort_c As String = "jcm_main"
    'Public Const DataDir_c As String = "dasa\AGG_SN\" & ProjectShort_c

    'Public DataDir_c As String = "dasa\programs\" & ProjectShort_NoVersion_c & "\" & ProjectShort_c
    'Public DataDir_c As String = "dasa\project\" & ProjectShort_NoVersion_c & "\" & ProjectShort_c
    Public DataDir_c As String = "dasa\data\" & ProjectShort_NoVersion_c & "\" & ProjectShort_c

    Public Const DataDrive_c As String = "C:"

    Public Const DataFileName_segment_c As String = "_Data"
    Public Const ControlFile_Name_segment_c As String = "_Control"
    Public Const ColorsFileName_segment_c As String = "_Colors"

    Public DataFileName_c As String = ProjectShort_c & DataFileName_segment_c & ".txt"
    Public ControlFile_Name_c As String = ProjectShort_c & ControlFile_Name_segment_c & ".txt"
    Public ColorsFileName_c As String = ProjectShort_c & ColorsFileName_segment_c & ".txt"

    Public DataFileNameTestWrite_c As String = ProjectShort_c & "_dasaTestWriteFile.txt"
    Public DataFileTestWriteLine_c As String = "DASA " & ProjectShort_c & " test output to drive/file." & vbCr &
                                               "This file is normally deleted by " & ProjectShort_c & vbCr &
                                               "This file may be manually deleted if " & ProjectShort_c & " is not running."

    Public DataDirPath_c As String = DataDrive_c & "\" & DataDir_c

    Public DataFileNameFullPath_c As String = DataDirPath_c & "\" & DataFileName_c

    Public ControlFile_Path_Default_c As String = DataDirPath_c & "\" & ControlFile_Name_c

    Public ControlFile_Path_Actual As String = ""

    Public ColorsFileNameFullPath_c As String = DataDirPath_c & "\" & ColorsFileName_c

    ' Public WhoAmI_str As String = "" ' program name/date read from exe file



    Public Sub reset_paths()
        ProjectShort_c = Project_version_str
        ProjectShort_NoVersion_c = Project_name_str

        DataDir_c = "dasa\data\" & ProjectShort_NoVersion_c & "\" & ProjectShort_c

        DataFileName_c = ProjectShort_c & DataFileName_segment_c & ".txt"
        ControlFile_Name_c = ProjectShort_c & ControlFile_Name_segment_c & ".txt"
        ColorsFileName_c = ProjectShort_c & ColorsFileName_segment_c & ".txt"

        DataFileNameTestWrite_c = ProjectShort_c & "_dasaTestWriteFile.txt"
        DataFileTestWriteLine_c = "DASA " & ProjectShort_c & " test output to drive/file." & vbCr &
                                                   "This file is normally deleted by " & ProjectShort_c & vbCr &
                                                   "This file may be manually deleted if " & ProjectShort_c & " is not running."

        DataDirPath_c = DataDrive_c & "\" & DataDir_c

        DataFileNameFullPath_c = DataDirPath_c & "\" & DataFileName_c

        ControlFile_Path_Default_c = DataDirPath_c & "\" & ControlFile_Name_c

        ControlFile_Path_Actual = ""

        ColorsFileNameFullPath_c = DataDirPath_c & "\" & ColorsFileName_c
    End Sub



    Public Function Create_Record_ID(Optional ByVal CreateDateTime As Date = sys_default_date,
                                     Optional ByVal Batch_Sequence_Number As Integer = -1) As String '                          32 characters
        If CreateDateTime = sys_default_date Then CreateDateTime = Now
        CreateDateTime_external = CreateDateTime
        'If Batch_Sequence_Number < 0 Then
        '    Return "ID_" & CreateDateTime.ToString("yyyyMMdd_HHmm_ssffff") & "_" & Mid(System.Guid.NewGuid().ToString(), 1, 8)
        'Else
        '    Return "ID_" & CreateDateTime.ToString("yyyyMMdd_HHmm_ssffff") & "_bat_" & Batch_Sequence_Number.ToString("00#")
        'End If
        If Batch_Sequence_Number < 0 Then
            Return "ID_" & CreateDateTime.ToString("yyyyMMdd_HHmm_ss_fff") & "_" & Mid(System.Guid.NewGuid().ToString(), 1, 8)
        Else
            Return "ID_" & CreateDateTime.ToString("yyyyMMdd_HHmm_ss_fff") & "_bat_" & Batch_Sequence_Number.ToString("000#")
        End If
        'If Batch_Sequence_Number < 0 Then
        '    Return "ID_" & CreateDateTime.ToString("yyyyMMdd_HHmm_ss_ffff") & Mid(System.Guid.NewGuid().ToString(), 1, 8)
        'Else
        '    Return "ID_" & CreateDateTime.ToString("yyyyMMdd_HHmm_ss_ffff") & "_bat_" & Batch_Sequence_Number.ToString("00#")
        'End If
    End Function


    Public CreateDateTime_external As Date = sys_default_date
    Public Const recmod_EDIT_str As String = "_e"
    Public Const recmod_DELETE_str As String = "_x"
    Public Function Create_RecMod_str(Optional ByVal trueDELETE_falseEDIT As Boolean = False,
                                      Optional ByVal CreateDateTime As Date = sys_default_date) As String '                     20 characters
        If CreateDateTime = sys_default_date Then CreateDateTime = Now
        CreateDateTime_external = CreateDateTime
        If trueDELETE_falseEDIT = False Then
            Return CreateDateTime.ToString("MMdd_HHmm_ss") & recmod_EDIT_str
        Else
            Return CreateDateTime.ToString("MMdd_HHmm_ss") & recmod_DELETE_str
        End If
    End Function


    Public Function Create_Sample_ID(Optional ByVal CreateDateTime As Date = sys_default_date) As String '              20 characters
        If CreateDateTime = sys_default_date Then CreateDateTime = Now
        Return CreateDateTime.ToString("MMdd_HHmm_ss")
    End Function


#End Region


#Region "Traditional"

    ' User selectable preferences:
    Public Stars_Show As Boolean = True '   Input fields blank or invalid
    Public Box_Show As Boolean = True '     Input has focus
    Public Tag_Ignored_milliseconds_delay_sound As Integer = 500
    Public LeftRightArrows_SameAs_Tabs_on As Boolean = False


    ' external classes
    Dim Sys_System_Clock_dateTimePicker As c_dasa_DateTimePicker
    Dim WithEvents dasa_FishTagReader As c_dasa_FishTagReader = New c_dasa_FishTagReader
    Public dasa_NumericTextBox_pool As New c_dasa_NumericTextBox_pool
    Public dasa_DateTimePicker_pool As New c_dasa_DateTimePicker_pool
    Public dasa_ComboBox_pool As New c_dasa_ComboBox_pool


    ' Control File
    Dim ControlFile_Active As Boolean = False
    Dim ControlFile_Lines() As String = Nothing
    Dim ErrFoundInControlFile As Boolean = False

    Public Const ControlFile_Comment_str As String = "~"
    Public Const ControlFile_list_begin_str As String = "[list_begin]"
    Public Const ControlFile_list_end_str As String = "[list_end]"
    Public Const ControlFile_list_default_str As String = "[default]"


    ' review grid / data file column order
    Const field_First_ok_to_Clear = 0

    Const datatableCell_nix As Integer = 0
    Const datatableCell_rownum As Integer = 1
    Const datatableCell_SkipToDataCell As Integer = 2
    Public datatableCell_ID As Integer = datatableCell_SkipToDataCell + fdef_first_enum.field_ID
    Public datatableCell_SAMPLE_ID As Integer = datatableCell_SkipToDataCell + fdef_first_enum.field_Sample_ID
    Public datatableCell_RECMOD As Integer = datatableCell_SkipToDataCell + fdef_first_enum.field_Recmod


    Const gridviewCell_Delete As Integer = 0
    Const gridviewCell_Edit As Integer = 1
    Const gridviewCell_nix As Integer = 2
    Const gridviewCell_rownum As Integer = 3
    Const gridviewCell_SkipToDataCell As Integer = 4
    Public gridviewCell_ID As Integer = gridviewCell_SkipToDataCell + fdef_first_enum.field_ID
    Public gridviewCell_SAMPLE_ID As Integer = gridviewCell_SkipToDataCell + fdef_first_enum.field_Sample_ID
    Public gridviewCell_RECMOD As Integer = gridviewCell_SkipToDataCell + fdef_first_enum.field_Recmod


    ' review grid action flags
    Dim delete_active As Boolean = False
    Dim edit_active As Boolean = False
    Dim editing_deleted_record As Boolean = False
    Dim editing_from_review_tab As Boolean = False


    ' field names and value arrays
    Dim DataFileHeader As String = ""                           ' concatenated tab separated field names 
    'Dim csv_FieldNames() As String = Nothing                   ' output file field Header Names
    Dim field_values_going_to_OutputFile() As String = Nothing  ' string values retrieved from GUI user input fields

    Dim field_values_from_GUI_tmp_buffer() As String = Nothing  ' temp buffer for input fields, used if user edits another field during edit of current field
    '                                                           ' so when inputting current record data, user thinks about previous data record error
    '                                                           ' current record is shuttled to this buffer while previous values are displayed and edited

    Dim field_values_from_ReviewGrid() As String = Nothing      ' values pulled from Review_DataGridView rows
    Dim field_values_LastSaved() As String = Nothing            ' values last saved to file and Review_DataGridView - used for "Edit Last" button


    ' save to file
    Friend output_field_cnt_indx As Integer = -1                ' number of output fields
    Friend output_field_descrips_indx() As Integer = Nothing    ' output field index of field code description
    Dim AutoSave As Boolean = False                             ' True=save immediately on scanned tag hit 
    Dim AutoSave_ON_radiobutton_ctrl As RadioButton             '      do not refresh sample or specimen
    Dim AutoSave_OFF_radiobutton_ctrl As RadioButton
    Dim AutoSave_panel_ctrl As Panel
    Dim AutoSave_label_ctrl As Label


    ' file save status for each drive
    Dim program_DisplayedDriveLabels() As Label = Nothing


    ' scan for duplicate Fish Tags
    Dim scanAllowDups As Boolean = False


    ' Flags: New Sample/Specimen
    Dim clear_Field_ON As Boolean = False
    Dim clear_Field_All_ON As Boolean = False


    ' system Fields Editing
    Dim SYS_Fields_EditingActive As Boolean = False
    Dim SYS_Fields_EditingActiveField As Integer = -1
    Dim SYS_Fields_Altered As Boolean = False


    ' counts:
    Dim Specimen_cnt As Integer = 0
    Dim Tally_cnt As Integer = 0



    ' tickerTape and tagHistory 

    Dim tagHistory_ON As Boolean = False


    Dim tickerTape_ON As Boolean = False

    Dim tickerTape_max_rows As Integer = 5
    Enum tickerTape_field_lookups_enum
        e_field_FishTag
        e_field_ID
        e_field_Species
        e_field_Total_Length
        e_field_Fork_Length
        e_field_Weight
        e_field_Sex
        e_field_x_mod_x
    End Enum
    Friend tickerTape_field_lookups_str() As String = [Enum].GetNames(GetType(tickerTape_field_lookups_enum)) _
                                                            .Select((Function(p) Replace(p, "e_", "", 1, 1).Trim())) _
                                                            .Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()

    Dim tickerTape_field_indexes(tickerTape_field_lookups_str.GetUpperBound(0)) As Integer

    Dim tickerTape_row_add_vals(tickerTape_field_lookups_str.GetUpperBound(0)) As String



    Dim speciescnt_ubound As Integer = 19
    Dim speciescnt_codes_ptr(speciescnt_ubound) As Integer
    Dim speciescnt_codes_cnt_indx As Integer = -1
    Dim speciescnt_counts() As Integer = Nothing


    Dim Species_fctrl_indx As Integer = -1
    Dim speciesCnt_ON As Boolean = False



    Dim Species_Count_code_labels() As Label = Nothing

    Dim Species_Count_cnt_labels() As Label = Nothing

    Private Sub speciesCnt_init()

        Species_Count_code_labels = {
                                                Species_Count_code_01_label,
                                                Species_Count_code_02_label,
                                                Species_Count_code_03_label,
                                                Species_Count_code_04_label,
                                                Species_Count_code_05_label,
                                                Species_Count_code_06_label,
                                                Species_Count_code_07_label,
                                                Species_Count_code_08_label,
                                                Species_Count_code_09_label,
                                                Species_Count_code_10_label,
                                                Species_Count_code_11_label,
                                                Species_Count_code_12_label,
                                                Species_Count_code_13_label,
                                                Species_Count_code_14_label,
                                                Species_Count_code_15_label,
                                                Species_Count_code_16_label,
                                                Species_Count_code_17_label,
                                                Species_Count_code_18_label,
                                                Species_Count_code_19_label,
                                                Species_Count_code_20_label
                                               }


        Species_Count_cnt_labels = {
                                                Species_Count_cnt_01_label,
                                                Species_Count_cnt_02_label,
                                                Species_Count_cnt_03_label,
                                                Species_Count_cnt_04_label,
                                                Species_Count_cnt_05_label,
                                                Species_Count_cnt_06_label,
                                                Species_Count_cnt_07_label,
                                                Species_Count_cnt_08_label,
                                                Species_Count_cnt_09_label,
                                                Species_Count_cnt_10_label,
                                                Species_Count_cnt_11_label,
                                                Species_Count_cnt_12_label,
                                                Species_Count_cnt_13_label,
                                                Species_Count_cnt_14_label,
                                                Species_Count_cnt_15_label,
                                                Species_Count_cnt_16_label,
                                                Species_Count_cnt_17_label,
                                                Species_Count_cnt_18_label,
                                                Species_Count_cnt_19_label,
                                                Species_Count_cnt_20_label
                                               }

        For i As Integer = 0 To speciescnt_ubound
            Species_Count_cnt_labels(i).BackColor = Color.LemonChiffon  'Color.Khaki
            Species_Count_code_labels(i).BackColor = Color.LemonChiffon 'Color.Khaki
        Next

    End Sub


    Private Sub speciesCnt_fctrl()
        Species_fctrl_indx = Array.IndexOf(fdef_str, "field_Species")
        ReDim speciescnt_counts(fctrl(Species_fctrl_indx).Combo_codes.GetUpperBound(0))
        speciesCntZero()
    End Sub

    Private Sub speciesCntZero()
        Dim i As Integer = -1

        For i = 0 To speciescnt_ubound
            speciescnt_codes_ptr(i) = -1

            Species_Count_cnt_labels(i).Text = ""
            Species_Count_cnt_labels(i).Visible = False

            Species_Count_code_labels(i).Text = ""
            Species_Count_code_labels(i).Visible = False
        Next

        speciescnt_codes_cnt_indx = -1
        For i = 0 To speciescnt_counts.GetUpperBound(0)
            speciescnt_counts(i) = 0
        Next
    End Sub

    Private Sub speciesCntAdd()
        Try
            Dim ndx As Integer = (fctrl(Species_fctrl_indx).ctl_ComboBox_dasa.SelectedIndex)
            If (ndx < 0) Then
                Exit Sub
            Else
                speciescnt_counts(ndx) += 1

                Dim ptr_hit As Integer = Array.IndexOf(speciescnt_codes_ptr, ndx)
                Dim indx As Integer = ptr_hit
                If ptr_hit < 0 Then
                    If speciescnt_codes_cnt_indx + 1 <= speciescnt_ubound Then
                        speciescnt_codes_cnt_indx += 1
                        speciescnt_codes_ptr(speciescnt_codes_cnt_indx) = ndx
                        indx = speciescnt_codes_cnt_indx
                    Else
                        Exit Sub
                    End If
                End If

                If speciesCnt_ON Then
                    If ptr_hit < 0 Then
                        Species_Count_code_labels(indx).Visible = True
                        Species_Count_code_labels(indx).Text = fctrl(Species_fctrl_indx).Combo_codes(ndx)
                        Species_Count_cnt_labels(indx).Visible = True
                    End If
                    Species_Count_cnt_labels(indx).Text = speciescnt_counts(ndx).ToString
                End If
            End If
        Catch ex As Exception
        End Try
    End Sub

    Private Sub speciesCntRefresh()
        For i = 0 To speciescnt_codes_cnt_indx
            Species_Count_code_labels(i).Visible = True
            Species_Count_code_labels(i).Text = fctrl(Species_fctrl_indx).Combo_codes(speciescnt_codes_ptr(i))
            Species_Count_cnt_labels(i).Visible = True
            Species_Count_cnt_labels(i).Text = speciescnt_counts(speciescnt_codes_ptr(i)).ToString
        Next
    End Sub



    ' NFC - No Fish Caught - blank out all specimen and VIE fields during Save Button Actions

    Dim NFC_fctrl_num() As Integer



#End Region


#Region "Colors"

    ' Input fields: colors for textBox
    Public TextColor_Input_default As Color = Color.Black
    Public BackColor_Input_default As Color = Color.Khaki
    Public BackColor_Input_Active As Color = Color.FromArgb(255, 255, 110)

    Public TextColor_Label_OK As Color = Color.DarkGreen
    Public BorderStyle_Label_OK As BorderStyle = BorderStyle.None

    Public TextColor_Label_Problem As Color = Color.DarkRed
    Public BorderStyle_Label_Problem As BorderStyle = BorderStyle.Fixed3D

    Public TextColor_Label_Problem_History As Color = Color.Blue


    ' Edit Last
    Public BackColor_EditLast As Color = Color.SandyBrown


    ' Input Display Bounds
    Public BackColor_InputDisplayBounds_Invisible As Color = System.Drawing.SystemColors.Control 'System.Drawing.SystemColors.Control
    Public BorderStyle_InputDisplayBounds_Invisible As BorderStyle = BorderStyle.None

    Public BackColor_InputDisplayBounds_OK As Color = Color.Honeydew
    Public BorderStyle_InputDisplayBounds_OK As BorderStyle = BorderStyle.None

    Public BackColor_InputDisplayBounds_Problem As Color = Color.MistyRose
    Public BorderStyle_InputDisplayBounds_Problem As BorderStyle = BorderStyle.Fixed3D


    ' System Tab 
    Public TextColor_SystemTab_Button_OK As Color = SystemColors.ControlText
    Public TextColor_SystemTab_Label_OK As Color = SystemColors.ControlText
    Public BackColor_SystemTab_OK As Color = Color.PaleGreen

    Public TextColor_SystemTab_Button_Problem As Color = Color.Red
    Public TextColor_SystemTab_Label_Problem As Color = Color.Red
    Public BackColor_SystemTab_Problem As Color = Color.LightCoral

    Public TextColor_SystemTab_Button_NotDefault As Color = SystemColors.ControlText
    Public TextColor_SystemTab_Label_NotDefault As Color = SystemColors.ControlText
    Public BackColor_SystemTab_NotDefault As Color = Color.Gold


    ' Main Data Drives 
    Public BackColor_DataDrives_Neutral As Color = SystemColors.ControlText

    Public TextColor_DataDrives_Neutral As Color = SystemColors.ControlText
    Public BorderStyle_DataDrives_Neutral As BorderStyle = BorderStyle.FixedSingle

    Public TextColor_DataDrives_OK As Color = Color.Green
    Public BorderStyle_DataDrives_OK As BorderStyle = BorderStyle.None

    Public TextColor_DataDrives_Problem As Color = Color.Red
    Public BorderStyle_DataDrives_Problem As BorderStyle = BorderStyle.Fixed3D

    Public TextColor_DataDrives_Unassigned As Color = Color.Lavender
    Public BorderStyle_DataDrives_Unassigned As BorderStyle = BorderStyle.None


    ' Main Battery Status
    Public ProgressBarColor_BatteryStatus_OK As Color = Color.Green
    Public ProgressBarColor_BatteryStatus_Warn As Color = Color.Yellow
    Public ProgressBarColor_BatteryStatus_Low As Color = Color.Red


    ' Main Tag Dups
    Public BackColor_Main_TagDupsAllow As Color = Color.PaleGreen
    Public BackColor_Main_TagDupsReject As Color = Color.LightCoral
    Public BackColor_Main_TagDupsPrompt As Color = Color.Yellow

    Public TextColor_Main_TagDupsAllow As Color = Color.DarkGreen
    Public TextColor_Main_TagDupsReject As Color = Color.DarkRed
    Public TextColor_Main_TagDupsPrompt As Color = Color.Peru

#End Region


#End Region '                                                               Globals


#Region "Load / Init" '                                                 Load / Init


    Private Sub Priority_Normal_radiobutton_CheckedChanged(sender As Object, e As EventArgs) Handles Priority_High_radiobutton.Click,
                                                                                                     Priority_AboveNormal_radiobutton.Click,
                                                                                                     Priority_Normal_radiobutton.Click

        If sender Is Priority_High_radiobutton Then
            set_priority(set_priority_enum.High)
        ElseIf sender Is Priority_AboveNormal_radiobutton Then
            set_priority(set_priority_enum.AboveNormal)
        Else ' Priority_Normal_radiobutton
            set_priority(set_priority_enum.Normal)
        End If

    End Sub


    Public Enum set_priority_enum
        Normal = 0
        AboveNormal = 1
        High = 2
    End Enum

    Sub set_priority(Optional priority As set_priority_enum = set_priority_enum.Normal)

        Priority_High_radiobutton.BackColor = Color.DarkSeaGreen : Priority_High_radiobutton.Checked = False
        Priority_AboveNormal_radiobutton.BackColor = Color.DarkSeaGreen : Priority_AboveNormal_radiobutton.Checked = False
        Priority_Normal_radiobutton.BackColor = Color.DarkSeaGreen : Priority_Normal_radiobutton.Checked = False

        Dim CurrentProcess As Process = Process.GetCurrentProcess                               ' Process Priority
        Dim CurrentThread As System.Threading.Thread = System.Threading.Thread.CurrentThread    ' Thread Priority

        If priority = set_priority_enum.High Then
            CurrentProcess.PriorityClass = ProcessPriorityClass.High
            CurrentThread.Priority = System.Threading.ThreadPriority.Highest
            Priority_High_radiobutton.BackColor = Color.LightGreen
            Priority_High_radiobutton.Checked = True
        ElseIf priority = set_priority_enum.AboveNormal Then
            CurrentProcess.PriorityClass = ProcessPriorityClass.AboveNormal
            CurrentThread.Priority = System.Threading.ThreadPriority.AboveNormal
            Priority_AboveNormal_radiobutton.BackColor = Color.LightGreen
            Priority_AboveNormal_radiobutton.Checked = True
        Else 'priority = set_priority_enum.Normal Then
            CurrentProcess.PriorityClass = ProcessPriorityClass.Normal
            CurrentThread.Priority = System.Threading.ThreadPriority.Normal
            Priority_Normal_radiobutton.BackColor = Color.LightGreen
            Priority_Normal_radiobutton.Checked = True
        End If

        My.Settings.last_Priority = Int(priority)
        My.Settings.Save()
    End Sub




#Region "MyBaseLoad/Activated/Shown/SizeChanged - Events" '                         MyBaseLoad/Activated/Shown/SizeChanged

    Private Sub Form__main_Click(sender As System.Object, e As System.EventArgs) Handles MyBase.Click
        Me.BringToFront()
    End Sub

    Private Sub Form__main_Size(sender As System.Object, e As System.EventArgs) Handles MyBase.SizeChanged
        Review_dataGridView.ScrollBars = ScrollBars.None
        System.Threading.Thread.Sleep(7)
        Review_dataGridView.ScrollBars = ScrollBars.Both
    End Sub

    ' Main Form Order of events:
    '                               1) Load         usually only once per execution
    '                               2) Activated    can be multiple
    '                               3) Shown        can be multiple
    '                               4) SizeChanged  Likely to be multiple - depending on user


    ' first load event - do some initialization
    Dim form__main_IsLoading As Boolean = True
    Private Sub Form__main_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        ' MsgBox("MyBase.Load")

        If My.Settings.last_Priority = Int(set_priority_enum.High) Then
            set_priority(set_priority_enum.High)
        ElseIf My.Settings.last_Priority = Int(set_priority_enum.AboveNormal) Then
            set_priority(set_priority_enum.AboveNormal)
        Else ' My.Settings.last_Priority = Int(set_priority_enum.Normal) Then
            set_priority(set_priority_enum.Normal)
        End If

        If My.Computer.Keyboard.ScrollLock Then
            Form__main_init_in_progress_Exception = True
            SetScrollock(False)
            Form__main_init_in_progress_Exception = False
        End If

        Init_Load()
        form__main_IsLoading = False ' some "on event" routines can get weird during form load - so use "If form__main_IsLoading Then Exit Sub"
    End Sub


    ' second load event - do most initialization here
    Dim form__main_First_Activated As Boolean = True
    Private Sub Form__main_Activated(sender As System.Object, e As System.EventArgs) Handles MyBase.Activated
        If form__main_First_Activated Then ' execute once per program execution
            Init_Activate()
            form__main_First_Activated = False
        End If
    End Sub


    ' third load event - do initialization here where user can watch progress - like the slow stuff - reading data files
    Dim form__main_First_Shown As Boolean = True
    Private Sub Form__main_Shown(sender As System.Object, e As System.EventArgs) Handles MyBase.Shown
        If form__main_First_Shown Then ' execute once per program execution
            Try
                If Not IsNothing(a_Form__startup) Then
                    a_Form__startup.Opacity = 0
                End If
            Catch ex As Exception
            End Try

            Init_Shown()
            form__main_First_Shown = False
        End If
    End Sub


    ' windows environment chops off bottom portion of tab control when maximized - so resize to original size
    '' main tab control 
    '' used to store original design height - set during main form load event
    '' - if form maximized by user, main tab size changed by windows operating system
    'Dim main_tabcontrol_normal_Height As Integer = -1
    'Private Sub Form__main_SizeChanged(ByVal sender As System.Object, ByVal e As System.EventArgs) Handles MyBase.SizeChanged

    '    If Form__main_init_in_progress() Then Exit Sub

    '    'If Me.WindowState = FormWindowState.Maximized Then
    '    '    Me.main__tabcontrol.Height = main_tabcontrol_normal_Height + 4
    '    'Else
    '    '    Me.main__tabcontrol.Height = main_tabcontrol_normal_Height
    '    'End If
    'End Sub


    Private Form__main_init_in_progress_Exception As Boolean = False

    Private Function Form__main_init_in_progress() As Boolean
        Dim result As Boolean = False

        If form__main_IsLoading Then result = True

        If form__main_First_Activated Then result = True

        If form__main_First_Shown Then result = True

        If Form__main_init_in_progress_Exception Then result = False

        Return result
    End Function


    '' *** zgebz ***
    'Protected Overrides Sub Finalize()
    '    'If mSerialPort.IsOpen Then
    '    '    mSerialPort.Close()
    '    'End If
    '    'mSerialPort.Dispose()
    '    'mSerialPort = Nothing
    '    MyBase.Finalize()
    'End Sub



    Private Sub Form__main_FormClosed(sender As System.Object, e As System.EventArgs) Handles MyBase.FormClosed, MyBase.Disposed

        If touch_keyboard_on Then                                                                       ' keyboard pretty close to exit button
            Dim ans As MsgBoxResult = MsgBox(Title:="Verify Exit Program ?",
                                            Prompt:="Verify Exit Program ?" & vbNewLine & vbNewLine,
                                           Buttons:=MsgBoxStyle.Critical Or MsgBoxStyle.YesNo)
            If ans = MsgBoxResult.Yes Then
                System.Environment.Exit(0)
                End
            End If
        Else
            Try
                System.Environment.Exit(0)
            Catch ex As Exception
                End
            End Try
            End
        End If

    End Sub


#End Region '                                   MyBase.Load/Activated/Shown/SizeChanged     - Events


#Region "Init_Load/Activate/Shown               - Subs" '                           Init_Load/Activate/Shown


#Region "Init_Load"
    ' first load event - do some initialization
    Sub Init_Load()

        Init_Curtain()


        Init_Beyond_Declarative()

    End Sub
#End Region '                                                                         Init_Load         - on main form first Load Event


#Region "Init_Activate"
    ' second load event
    Private Sub Init_Activate()

        ' Curtain_Lower()

    End Sub

#End Region '                                                                     Init_Activate     - on main form first Activate Event


#Region "Init_Shown"


    ' third load event - do initialization here where user can watch progress - like the slow stuff - reading data files
    Sub Init_Shown()

        pause_display_multipler = 1

        Curtain_Raise()

    End Sub


#End Region '                                                                        Init_Shown        - on main form first Shown Event


#Region "Init_Curtain" '                                                            Init_Curtain

    Dim Form__main_Curtain_panel As Panel = New c_dasa_Panel
    Private Sub Init_Curtain()
        'Form__main_Curtain_label.BackColor = SystemColors.Control
        Form__main_Curtain_label.BackColor = Color.FromArgb(32, 127, 0, 255)
        ' Form__main_Curtain_label.BackColor = Color.FromArgb(64, 127, 0, 255)
        ' Form__main_Curtain_label.ForeColor = Color.FromArgb(62, 127, 0, 255)

        Form__main_Curtain_label.Location = New System.Drawing.Point(1, 1)
        Form__main_Curtain_label.Size = New System.Drawing.Size(1006, 198)
        Form__main_Curtain_label.Text = ProjectShort_c
        Form__main_Curtain_label.BringToFront()
        Form__main_Curtain_label.Visible = False


        'Form__main_Curtain_label.Parent.Controls.Add(Form__main_Curtain_panel)
        'Form__main_Curtain_panel.Visible = False
        'Form__main_Curtain_panel.Location = New System.Drawing.Point(1, 1)
        'Form__main_Curtain_panel.Size = New System.Drawing.Size(1006, 198)
        'Form__main_Curtain_panel.BringToFront()

    End Sub


    Private Sub Curtain_Lower()

        c_ctrl_invoke.decoderRing_Set(Form__main_Curtain_label, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Visible, True)
        application_doevents()


        'c_ctrl_invoke.decoderRing_Set(Form__main_Curtain_panel, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Visible, True)
        '
        'Application_DoEvents()
        'Form__main_Curtain_panel.BackColor = Color.FromArgb(CInt(Transparent_A_label.Text), _
        '                                                   CInt(Transparent_R_label.Text), _
        '                                                   CInt(Transparent_G_label.Text), _
        '                                                   CInt(Transparent_B_label.Text))
        'Form__main_Curtain_panel.BringToFront()
        'Application_DoEvents()

    End Sub

    Dim Curtain_Lower_partial_active As Boolean = False
    Private Sub Curtain_Lower_partial()
        Curtain_Lower()
        'Form__main_Curtain_label.Size = New System.Drawing.Size(1006, 198)
        Form__main_Curtain_label.Size = New System.Drawing.Size(1006, 170)
        application_doevents()
        Curtain_Lower_partial_active = True
    End Sub

    Private Sub Curtain_Raise()
        If Curtain_Lower_partial_active Then Exit Sub

        c_ctrl_invoke.decoderRing_Set(Form__main_Curtain_label, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Visible, False)

        '  c_ctrl_invoke.decoderRing_Set(Form__main_Curtain_panel, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Visible, False)

        application_doevents()

    End Sub


#End Region  '                                                                     Init_Curtain


#Region "Init_Beyond_Declarative" '                                                 Init_Beyond_Declarative

    Dim fdef_ord2() As Integer
    Dim fdef_ord2_upperbound0 As Integer = -1 ' fdef_ord2.GetUpperBound(0)

    Private Sub Init_Beyond_Declarative()
        Curtain_Lower()

        Dim i As Integer = 0 : Dim j As Integer = 0

        pittag_text_to_binary_radiobutton.Focus()

        ReDim fdef_ord2(fdef_ord.GetUpperBound(0))
        For i = 0 To fdef_ord2.GetUpperBound(0)
            fdef_ord2(i) = fdef_ord(i)
        Next
        fdef_ord2_upperbound0 = fdef_ord2.GetUpperBound(0)

        ReDim fctrl(fdef_str.GetUpperBound(0))
        ReDim fctrl_order(fctrl.GetUpperBound(0))

        Vie_Recap_Color_combobox_indx = Array.IndexOf(fdef_str, "field_Vie_Recap_Color")
        Vie_Recap_Location_combobox_indx = Array.IndexOf(fdef_str, "field_Vie_Recap_Body_Location")

        datatableCell_ID = datatableCell_SkipToDataCell + fdef_ord2(fdef_first_enum.field_ID)
        datatableCell_SAMPLE_ID = datatableCell_SkipToDataCell + fdef_ord2(fdef_first_enum.field_Sample_ID)
        datatableCell_RECMOD = datatableCell_SkipToDataCell + fdef_ord2(fdef_first_enum.field_Recmod)

        gridviewCell_ID = gridviewCell_SkipToDataCell + fdef_ord2(fdef_first_enum.field_ID)
        gridviewCell_SAMPLE_ID = gridviewCell_SkipToDataCell + fdef_ord2(fdef_first_enum.field_Sample_ID)
        gridviewCell_RECMOD = gridviewCell_SkipToDataCell + fdef_ord2(fdef_first_enum.field_Recmod)


        speciesCnt_init()

        zctrl_find()

        CommonTailored_zctrl()

        Dim tmp_integer As Integer = zctrl_find_indx("AutoSave_ON_radiobutton")
        If tmp_integer >= 0 Then
            AutoSave_ON_radiobutton_ctrl = zctrl_radiobutton(tmp_integer)
            AddHandler AutoSave_ON_radiobutton_ctrl.CheckedChanged, AddressOf AutoSave_handler

            tmp_integer = zctrl_find_indx("AutoSave_OFF_radiobutton")
            AutoSave_OFF_radiobutton_ctrl = zctrl_radiobutton(tmp_integer)

            tmp_integer = zctrl_find_indx("AutoSave_panel")
            AutoSave_panel_ctrl = zctrl_panel(tmp_integer)
            AddHandler AutoSave_panel_ctrl.Click, AddressOf AutoSave_Click

            tmp_integer = zctrl_find_indx("AutoSave_label")
            AutoSave_label_ctrl = zctrl_label(tmp_integer)
            AddHandler AutoSave_label_ctrl.Click, AddressOf AutoSave_Click
        End If


        If StatusTimers_TrueON_FalseDEBUG = False Then
            Sys_System_Clock_Display_timer.Enabled = False
            Main_Timer_Battery_Status_timer.Enabled = False
        End If

        batteryStatus()

        If Main_Timer_Battery_Status_timer.Enabled = False Then
            If StatusTimers_TrueON_FalseDEBUG = True Then
                Main_Timer_Battery_Status_timer.Enabled = True
            End If
        End If

        Cancel_Check_Field_Override_button_setup_Init()

        System_Clock_TimeSet_controls_setup_Init()

        Touch_Pad_groupbox.Visible = False
        Touch_Pad_groupbox.BackColor = SystemColors.Control
        Touch_Pad_groupbox.Location = New System.Drawing.Point(515, -6)
        Touch_Pad_groupbox.Size = New System.Drawing.Size(492, 130)
        Touch_Pad_groupbox.BringToFront()


        SYS_Fields_panel.Visible = False
        SYS_Fields_panel.BackColor = SystemColors.Control
        SYS_Fields_panel.Location = New System.Drawing.Point(2, 1)
        SYS_Fields_panel.Size = New System.Drawing.Size(1005, 140)
        SYS_Fields_panel.BringToFront()
        ' SYS_Fields_FieldEditor_label.Size = New System.Drawing.Size(303, 33)
        SYS_Fields_FieldEditor_label.Size = New System.Drawing.Size(197, 33)

        'SYS_Fields_ControlFile_datagridview.Rows.Add(7)
        'For i As Integer = 0 To SYS_Fields_ControlFile_datagridview.Rows.Count - 1
        '    SYS_Fields_ControlFile_datagridview.Rows(i).HeaderCell.Value = (i + 1).ToString
        'Next

        tab_indicator_ctrls = {Me.tab_system_indicator_label, Me.tab_sample_indicator_label, Me.tab_specimen_indicator_label, Me.tab_vie_indicator_label, Me.tab_review_indicator_label}

        For i = 0 To tab_ctrl_names_str.GetUpperBound(0)
            tab_ctrl_names_str(i) = "tab_" & tab_index_str(i).ToLower
        Next

        keyboardLike_setup_Init()

        playSound_setup_Init()

        'Sys_Options_sound_FishTag_Rejected_milliseconds_combobox_INIT()

        Init_fctrl_zero() '                                                 reset main reference array elements to zero

        Init_Find_Input_Controls()

        Form__main_init_in_progress_Exception = True
        Do
            clear() ' inits Sample, Specimen, VIE

        Loop Until True
        Form__main_init_in_progress_Exception = False

        Sys_Options_GUI_Interface_Normal_or_DataSteward_radiobuttons()

        'c_dasa_DataGridView.dasa_DataGridView_SetDoubleBuffered(tagHistory_dataGridView, True) '                prevents flickering on dataGridView during scrolling
        'tagHistory_dataGridView.Rows.Clear()


        'c_dasa_DataGridView.dasa_DataGridView_SetDoubleBuffered(tickerTape_dataGridView, True) '                prevents flickering on dataGridView during scrolling
        'tickerTape_dataGridView.Rows.Clear()                                    ' clear any existing rows

        For i = 0 To tickerTape_field_indexes.GetUpperBound(0)
            tickerTape_field_indexes(i) = Array.IndexOf(fdef_str, tickerTape_field_lookups_str(i))
        Next

        ' http://www.vbforums.com/showthread.php?760071-RESOLVED-Slow-drawing-DataGridView
        tickerTape_dataGridView.BorderStyle = BorderStyle.None
        tickerTape_dataGridView.CellBorderStyle = DataGridViewCellBorderStyle.SingleVertical
        tickerTape_dataGridView.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single
        tickerTape_dataGridView.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
        tickerTape_dataGridView.EditMode = DataGridViewEditMode.EditProgrammatically
        tickerTape_dataGridView.EnableHeadersVisualStyles = False
        tickerTape_dataGridView.AllowDrop = False
        tickerTape_dataGridView.ClipboardCopyMode = DataGridViewClipboardCopyMode.EnableAlwaysIncludeHeaderText
        tickerTape_dataGridView.ReadOnly = True
        tickerTape_dataGridView.RowHeadersWidthSizeMode = DataGridViewRowHeadersWidthSizeMode.DisableResizing
        tickerTape_dataGridView.ShowCellToolTips = False
        tickerTape_dataGridView.AutoSize = False
        tickerTape_dataGridView.ScrollBars = ScrollBars.None
        tickerTape_dataGridView.Columns(0).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleLeft   ' tag
        tickerTape_dataGridView.Columns(1).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter ' datetime
        tickerTape_dataGridView.Columns(2).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter ' species
        tickerTape_dataGridView.Columns(3).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight  ' tot_len
        tickerTape_dataGridView.Columns(4).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight  ' fork_len
        tickerTape_dataGridView.Columns(5).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight  ' weight
        tickerTape_dataGridView.Columns(6).DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter ' mod
        tickerTape_show_checkbox.CheckState = CheckState.Checked


        tally_rec_panel.Location = New Point(543, 121)
        tally_rec_panel.Size = New Size(466, 44)
        Site_label.Text = ""


        DataDir_c_global = DataDir_c


        If field_tab_VIE_DefaultFocus_indx < 0 Then
            Try
                field_tab_VIE_DefaultFocus_indx = Array.IndexOf(fdef_str, "field_Vie_Recap_Color")
            Catch ex As Exception
                MsgBox("VIE tab default focus undefined 'field_Vie_Recap_Color'  --- program exits")
                startup_with_process()
                System.Environment.Exit(-5)
            End Try
        End If

        VIE_Mark_Strata_init()


        Dim field_FishTag_Reader_indx = Array.IndexOf(fdef_str, "field_FishTag_Reader_Num")
        If field_FishTag_Reader_indx >= 0 Then
            field_FishTag_Reader_Num_fctrl_textbox = fctrl(field_FishTag_Reader_indx).ctl_TextBox
        Else
            MsgBox("Error: unable to find 'field_FishTag_Reader_Num' on Specimen tab", MsgBoxStyle.Critical)
        End If
        application_doevents()


        whoAmI_display()                                                                ' display compiled date and path on tab_System
        Me.Text = ProgramNameShort_c.Replace("_", "   ") & "   " & ProjectShort_NoVersion_c ' finish building main form Banner


        If PitTag_reader_TrueON_FalseDEBUG Then
            'Sys_Rediscover_Tag_Reader_button_actions()                                 ' discover Tag Reader 
            Sys_Rediscover_Tag_Reader_button_actions_task()                             ' discover Tag Reader in background task while rest of inits continue
            application_doevents()
        End If


        Discover_Drives()
        application_doevents()


        Load_PitTag_Lookup()
        application_doevents()


        Sys_Backup_Data_Files_button.Visible = True
        Sys_Verify_Data_Files_button.Visible = True
        Sys_Synchronize_Data_Files_button.Visible = True
        Sys_Export_Data_button.Visible = True
        application_doevents()


        System_Clock_TimeSet_controls_display()
        application_doevents()


        Dim NFC_blanking_fields_cnt As Integer = -1

        For i = 0 To fctrl.GetUpperBound(0)
            If (fctrl(i).CtrlType = sys_ctrl_types_enum.e_ComboBox Or
                fctrl(i).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox Or
                fctrl(i).CtrlType = sys_ctrl_types_enum.e_TextBox Or
                fctrl(i).CtrlType = sys_ctrl_types_enum.e_c_dasa_NumericTextBox_Decimal Or
                fctrl(i).CtrlType = sys_ctrl_types_enum.e_c_dasa_NumericTextBox_Integer) Then

                If ((fctrl(i).CtrlGroupBoxName_indx = GroupBoxNames_enum.e_Specimen_groupbox) Or
                      (fctrl(i).CtrlGroupBoxName_indx = GroupBoxNames_enum.e_VIE_groupbox)) Then

                    NFC_blanking_fields_cnt += 1
                    ReDim Preserve NFC_fctrl_num(NFC_blanking_fields_cnt)
                    NFC_fctrl_num(NFC_blanking_fields_cnt) = i

                    fctrl(i).NFC_first_text_chk = True

                End If
            End If

            For j = 0 To pit_compare_field_names_str.GetUpperBound(0)
                If fctrl(i).FieldName = pit_compare_field_names_str(j) Then
                    pit_compare_fctrl_indices(j) = i
                    Exit For
                End If
            Next
        Next


        CommonTailored_Init_Beyond_Declarative()
        application_doevents()


        Curtain_Raise()

        pause_display_multipler = 1

        project_str_last = project_str


        ' main form positioning - hocus_pocus - make things fit and maybe work

        Me.WindowState = FormWindowState.Maximized
        Me.main__tabcontrol.SelectedIndex = tab_index_enum.e_Review
        main__tabcontrol.TabPages(tab_index_enum.e_Review).Focus()
        'Review_first_time_visible = False
        Review_ReSize_Columns_button_actions()
        'Application_DoEvents()

        ''For scrn = 0 To 3
        ''    main__tabcontrol.SelectedIndex = tab_index_enum.e_System
        ''    main__tabcontrol.TabPages(tab_index_enum.e_System).Focus()
        ''    main__tabcontrol_SelectedIndexChanged()
        ''    System.Threading.Thread.Sleep(7)
        ''    Application_DoEvents()
        ''Next

        ' Me.WindowState = FormWindowState.Maximized
        main__tabcontrol.TabPages(tab_index_enum.e_System).Focus()
        main__tabcontrol.SelectedIndex = tab_index_enum.e_System
        main__tabcontrol_TabPages_LastFocused = main__tabcontrol.SelectedIndex
        System.Threading.Thread.Sleep(7)
        Me.WindowState = FormWindowState.Normal

        ' set main form at top of screen - helps to see bottom of form
        Dim form_location As System.Drawing.Point = Me.Location
        Dim form_x As Integer = form_location.X
        Dim form_y As Integer = form_location.Y : form_y = 0
        Me.Location = New System.Drawing.Point(form_x, form_y)


        display_bounds_Specimen_richtextbox.TabStop = False
        Me.WindowState = FormWindowState.Maximized

        NFC_get_current_values()

    End Sub

#End Region  '                                                          Init_Beyond_Declarative


#Region "Get Program Name Path & Link Date"

    ' returns (and displays) compile name date location of this exe - Handy when user asks for update or bug fix
    Sub whoAmI_display()

        Me.Sys_ProgVersionDTandCompileDir.Text = WhoAmI_str

        Me.Leave_Room_For_Windows_Task_Bar_Label.Text = WhoAmI_str
    End Sub


#End Region '                                                 Get Program Name Path & Link Date


#End Region '                                     Init_Load/Activate/Shown                    - Subs


#End Region '                                                           Load / Init


#Region "Find_Input_Controls" '                                         Find_Input_Controls


    Dim Init_Find_Input_Controls_first_call As Boolean = True

    Private Sub Init_Find_Input_Controls()

        fctrl_remove_handlers()

        dasa_NumericTextBox_pool.remove_all()

        dasa_DateTimePicker_pool.remove_all()

        dasa_ComboBox_pool.remove_all()


        Dim getAllCtls As New c_getControls

        Dim ctl_List As New List(Of Control)

        ctl_List = getAllCtls.GetAllControls(Of Control)(Me) '          find all controls contained in Form__main

        Dim i As Integer = 0

        Init_fctrl_zero() '                                             reset main reference array elements to zero

        ReDim fctrl_tags(fdef_str.GetUpperBound(0))

        ReDim fctrl_LabelDescNames(fdef_str.GetUpperBound(0))

        '                                                               find input controls with "field_" in tag property

        Dim errStr As String = ""

        For i = 0 To ctl_List.Count - 1

            If Array.IndexOf(display_bounds_Control_Names_str, ctl_List.Item(i).Name) >= 0 Then

                Select Case Array.IndexOf(display_bounds_Control_Names_str, ctl_List.Item(i).Name)

                    Case display_bounds_Control_Names_enum.e_display_bounds_Sample_richtextbox
                        global_displayBounds_Sample_richtextbox = DirectCast(ctl_List.Item(i), RichTextBox)
                        global_displayBounds_richtextboxes(0) = global_displayBounds_Sample_richtextbox

                    Case display_bounds_Control_Names_enum.e_display_bounds_Specimen_richtextbox
                        global_displayBounds_Specimen_richtextbox = DirectCast(ctl_List.Item(i), RichTextBox)
                        global_displayBounds_richtextboxes(1) = global_displayBounds_Specimen_richtextbox

                End Select

            ElseIf Not (IsNothing(ctl_List.Item(i).Tag)) Then

                Dim tagStr As String = ctl_List.Item(i).Tag.ToString.Trim

                If tagStr.ToLower.IndexOf("field_") > -1 Then

                    Dim indx As Integer = Array.IndexOf(fdef_str, tagStr)

                    If indx > -1 Then

                        fctrl(indx).CtrlTag = tagStr

                        fctrl_tags(indx) = tagStr

                        Select Case ctl_List.Item(i).GetType.Name

                            Case sys_ctrl_types_str(sys_ctrl_types_enum.e_Label)                                      '"LABEL"
                                fctrl(indx).ctl_LabelDesc = DirectCast(ctl_List.Item(i), Label)
                                fctrl_LabelDescNames(indx) = fctrl(indx).ctl_LabelDesc.Name

                            Case sys_ctrl_types_str(sys_ctrl_types_enum.e_TextBox)                                    '"TEXTBOX"
                                fctrl(indx).Ctrl_orig = ctl_List.Item(i)
                                fctrl(indx).Ctrl = ctl_List.Item(i)
                                fctrl(indx).ctl_TextBox = DirectCast(fctrl(indx).Ctrl, TextBox)

                            Case sys_ctrl_types_str(sys_ctrl_types_enum.e_RichTextBox)                                '"RICHTEXTBOX"
                                If ((ctl_List.Item(i).Tag.ToString = "field_s_Sample_notes") Or
                                    (ctl_List.Item(i).Tag.ToString = "field_Specimen_notes")) Then
                                    ctl_List.Item(i).TabStop = False
                                End If
                                fctrl(indx).Ctrl_orig = ctl_List.Item(i)
                                fctrl(indx).Ctrl = ctl_List.Item(i)
                                fctrl(indx).ctl_RichTextBox = DirectCast(fctrl(indx).Ctrl, RichTextBox)

                            Case sys_ctrl_types_str(sys_ctrl_types_enum.e_ComboBox)                                   '"COMBOBOX"

                                fctrl(indx).Ctrl_orig = ctl_List.Item(i)

                                'fctrl(indx).Ctrl = ctl_List.Item(i)

                                fctrl(indx).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox
                                fctrl(indx).CtrlType_str = sys_ctrl_types_str(fctrl(indx).CtrlType)

                                fctrl(indx).Ctrl = dasa_ComboBox_pool.Add(CType(ctl_List.Item(i), ComboBox))
                                fctrl(indx).ctl_ComboBox_dasa = DirectCast(fctrl(indx).Ctrl, c_dasa_ComboBox)
                                Try
                                    fctrl(indx).ctl_ComboBox_dasa.Items.Clear()
                                Catch ex As Exception
                                End Try

                                fctrl(indx).ctl_ComboBox = DirectCast(fctrl(indx).Ctrl, ComboBox)
                                Try
                                    fctrl(indx).ctl_ComboBox.Items.Clear()
                                Catch ex As Exception
                                End Try

                            Case sys_ctrl_types_str(sys_ctrl_types_enum.e_DateTimePicker)                             '"DATETIMEPICKER"
                                fctrl(indx).Ctrl_orig = ctl_List.Item(i)
                                fctrl(indx).Ctrl = dasa_DateTimePicker_pool.Add(CType(ctl_List.Item(i), DateTimePicker), BackColor_Input_default)
                                fctrl(indx).ctl_DateTimePicker = DirectCast(fctrl(indx).Ctrl, DateTimePicker)
                                fctrl(indx).ctl_DateTimePicker_dasa = DirectCast(fctrl(indx).Ctrl, c_dasa_DateTimePicker)
                                fctrl(indx).FieldDataType = ControlFile_KeyAll_enum.e_date
                                fctrl(indx).FieldDataType_str = ControlFile_KeyAll_str(ControlFile_KeyAll_enum.e_date)
                                fctrl(indx).FieldIsDate = True
                                fctrl(indx).ctl_DateTimePicker.Value = sys_default_date_01
                            Case Else
                                errStr += vbNewLine
                                errStr += "Error: Unknown Type: ->" & ctl_List.Item(i).GetType.Name & "<- from control: " & ctl_List.Item(i).Name
                        End Select


                        If Not (IsNothing(fctrl(indx).Ctrl)) Then
                            fctrl(indx).CtrlName = fctrl(indx).Ctrl.Name

                            fctrl(indx).CtrlType_str = fctrl(indx).Ctrl.GetType.Name

                            fctrl(indx).CtrlType = Array.IndexOf(sys_ctrl_types_str, fctrl(indx).CtrlType_str)

                            fctrl(indx).Ctrl_handle = fctrl(indx).Ctrl.Handle
                        End If

                    Else
                        errStr += vbNewLine
                        errStr += "Ctrl: " & ctl_List(i).Name & "Tag field_ undefined: " & tagStr
                    End If
                End If
            End If
        Next

        ctl_List = Nothing

        '                                                                           check that all defined fields are accounted for
        For i = 0 To fctrl.GetUpperBound(0)
            If IsNothing(fctrl(i).Ctrl) Then
                errStr += vbNewLine
                errStr += "Form missing field for: " & fdef_str(i)
            End If
        Next

        '                                                                           found error - bail
        If errStr.Length > 0 Then
            MsgBox(errStr)
            startup_with_process()
            System.Environment.Exit(-3)
        End If


        '                                                                           find containing groupBox
        For i = 0 To fctrl.GetUpperBound(0)

            Dim parent_ctrl As Control = fctrl(i).Ctrl.Parent
            Do
                fctrl(i).CtrlGroupBoxName_indx = Array.IndexOf(GroupBoxNames_str, parent_ctrl.Name)

                If fctrl(i).CtrlGroupBoxName_indx >= 0 Then
                    Exit Do
                Else
                    'Dim z = 3
                    'Dim z2 = parent_ctrl.Name
                End If

                parent_ctrl = parent_ctrl.Parent

                If parent_ctrl Is Me Then
                    ControlFile_func_Array_Parse_Err_Prompt(errNum:=-200, errMsg:="Err: unable to find containing groupbox for: " & fctrl(i).Ctrl.Name)
                    Exit Do
                End If

            Loop While True


            parent_ctrl = fctrl(i).Ctrl.Parent
            Do

                fctrl(i).CtrlTabName_indx = Array.IndexOf(tab_ctrl_names_str, parent_ctrl.Name)

                If fctrl(i).CtrlTabName_indx >= 0 Then Exit Do

                parent_ctrl = parent_ctrl.Parent

                If parent_ctrl Is Me Then
                    ControlFile_func_Array_Parse_Err_Prompt(errNum:=-200, errMsg:="Err: unable to find containing tab for: " & fctrl(i).Ctrl.Name)
                    Exit Do
                End If

            Loop While True

        Next



        '                                                                           find containing  groupBox min/max tabIndexes

        Dim GroupBox_Min_TabStops(GroupBoxNames_str.GetUpperBound(0)) As Integer
        Dim GroupBox_Max_TabStops(GroupBoxNames_str.GetUpperBound(0)) As Integer


        For i = 0 To GroupBoxNames_str.GetUpperBound(0)
            GroupBox_Min_TabStops(i) = 999
            GroupBox_Max_TabStops(i) = -999
        Next

        For i = 0 To fctrl.GetUpperBound(0)
            If fctrl(i).Ctrl.TabStop Then
                If fctrl(i).Ctrl.TabIndex < GroupBox_Min_TabStops(fctrl(i).CtrlGroupBoxName_indx) Then
                    GroupBox_Min_TabStops(fctrl(i).CtrlGroupBoxName_indx) = fctrl(i).Ctrl.TabIndex
                End If

                If fctrl(i).Ctrl.TabIndex > GroupBox_Max_TabStops(fctrl(i).CtrlGroupBoxName_indx) Then
                    GroupBox_Max_TabStops(fctrl(i).CtrlGroupBoxName_indx) = fctrl(i).Ctrl.TabIndex
                End If
            End If
        Next


        '                                                                           find containing  groupBox min/max tabIndexes
        For i = 0 To fctrl.GetUpperBound(0)
            If fctrl(i).Ctrl.TabStop Then
                If fctrl(i).Ctrl.TabIndex = GroupBox_Min_TabStops(fctrl(i).CtrlGroupBoxName_indx) Then
                    fctrl(i).IsTabStopMin = True
                End If

                If fctrl(i).Ctrl.TabIndex = GroupBox_Max_TabStops(fctrl(i).CtrlGroupBoxName_indx) Then
                    fctrl(i).IsTabStopMax = True
                End If
            End If
        Next


        ' init others

        If Init_Find_Input_Controls_first_call Then

            Init_Find_Input_Controls_first_call = False

            '                                                                                   tab last focused fields - used for focusing after editing & tab selection changes
            ReDim tab_fctrl_last_focused_indx(main__tabcontrol.TabCount - 1)
            ReDim tab_fctrl_last_focused_indx_restore(main__tabcontrol.TabCount - 1)
            For i = 0 To (main__tabcontrol.TabCount - 1)
                tab_fctrl_last_focused_indx(i) = -1
                tab_fctrl_last_focused_indx_restore(i) = -1
            Next


            '                                                                                   build 'Input fields blank or invalid' indicators
            ReDim fctrl_stars_labels(fctrl.GetUpperBound(0))
            ReDim fctrl_stars_labels_name(fctrl.GetUpperBound(0))

            For i = 0 To fctrl.GetUpperBound(0)

                fctrl_stars_labels(i) = New Label()

                fctrl_stars_labels(i).Font = Sys_Stars_label.Font
                fctrl_stars_labels(i).ForeColor = Sys_Stars_label.ForeColor
                fctrl_stars_labels(i).Text = Sys_Stars_label.Text
                fctrl_stars_labels(i).TextAlign = Sys_Stars_label.TextAlign
                fctrl_stars_labels(i).Height = Sys_Stars_label.Height

                fctrl_stars_labels(i).Visible = False

                fctrl_stars_labels(i).Name = "stars_" & i.ToString("00#") & "_label"

                fctrl_stars_labels_name(i) = fctrl_stars_labels(i).Name

                Dim aPoint As New Point(1, 1)

                Try
                    fctrl_stars_labels(i).Width = fctrl(i).Ctrl.Width
                    aPoint = New Point(fctrl(i).Ctrl.Location.X, fctrl(i).Ctrl.Location.Y - 14)
                    fctrl_stars_labels(i).Location = aPoint
                    fctrl(i).Ctrl.Parent.Controls.Add(fctrl_stars_labels(i))
                Catch ex As Exception
                End Try
            Next


            '                                                                                   build 'Input has focus' indicators
            ReDim fctrl_focus_panels(fctrl.GetUpperBound(0))
            ReDim fctrl_focus_panels_name(fctrl_focus_panels.GetUpperBound(0))
            ReDim fctrl_focus_panels_parentColor(fctrl_focus_panels.GetUpperBound(0))

            For i = 0 To fctrl.GetUpperBound(0)


                fctrl_focus_panels(i) = New Panel()
                ' fctrl_focus_panels(i).Visible = False
                'fctrl_focus_panels(i).BorderStyle = BorderStyle.FixedSingle

                fctrl_focus_panels(i).Visible = True
                fctrl_focus_panels(i).BorderStyle = BorderStyle.None


                Dim aPoint As New Point(1, 1)

                Try
                    fctrl_focus_panels(i).Height = (fctrl(i).ctl_LabelDesc.Location.Y - fctrl(i).Ctrl.Location.Y) _
                                                 + (fctrl(i).ctl_LabelDesc.Height) + 8

                    If fctrl(i).Ctrl.Width > fctrl(i).ctl_LabelDesc.Width Then
                        fctrl_focus_panels(i).Width = fctrl(i).Ctrl.Width + 5
                    Else
                        fctrl_focus_panels(i).Width = fctrl(i).ctl_LabelDesc.Width + 5
                    End If

                    aPoint = New Point(fctrl(i).Ctrl.Location.X - 3, fctrl(i).Ctrl.Location.Y - 3)
                    fctrl_focus_panels(i).Location = aPoint

                    fctrl(i).Ctrl.Parent.Controls.Add(fctrl_focus_panels(i))

                    fctrl(i).Ctrl.BringToFront()
                    fctrl(i).ctl_LabelDesc.BringToFront()

                    application_doevents()
                Catch ex As Exception
                End Try

                fctrl_focus_panels(i).Name = "focus_" & i.ToString("00#") & "_panel"
                fctrl_focus_panels_name(i) = fctrl_focus_panels(i).Name
                Try


                    fctrl_focus_panels_parentColor(i) = fctrl_focus_panels(i).Parent.BackColor
                Catch ex As Exception
                    Dim z = 3
                End Try
            Next


            fctrl_add_handlers_Check_Field_Override()

        End If



        For i = 0 To fctrl.GetUpperBound(0)
            If fctrl(i).CtrlName = "o_FishTag_textbox" Then
                FishTag_fctrl_indx = i
                fctrl(i).ChkCharLenMin = True
                fctrl(i).MinCharLen = 14
                fctrl(i).MinCharLen_SpecifiedInCtrlFile = True
                fctrl(i).ChkCharLenMax = True
                fctrl(i).MaxCharLen = 14
                fctrl(i).MaxCharLen_SpecifiedInCtrlFile = True
                Exit For
            End If

            For j As Integer = 0 To fdef_BasicStructure_indx.GetUpperBound(0)
                If fctrl(i).FieldName = fdef_first_str(fdef_BasicStructure_indx(j)) Then
                    fctrl(i).chk_field_Skip_StrucHiddenNote = True
                    Exit For
                End If
            Next

            For j As Integer = 0 To fdef_Hidden_indx.GetUpperBound(0)
                If fctrl(i).FieldName = fdef_str(fdef_Hidden_indx(j)) Then
                    fctrl(i).chk_field_Skip_StrucHiddenNote = True
                    Exit For
                End If
            Next

            For j As Integer = 0 To fdef_NoteFields_indx.GetUpperBound(0)
                If fctrl(i).FieldName = fdef_str(fdef_NoteFields_indx(j)) Then
                    fctrl(i).chk_field_Skip_StrucHiddenNote = True
                    Exit For
                End If
            Next
        Next


    End Sub

#End Region '                                                   Find_Input_Controls --- also checks program field agreement


#Region "Find_Other_Controls" '                                         Find_Other_Controls

    Private Sub zctrl_find()
        Dim getAllCtls As New c_getControls

        Dim ctl_List As New List(Of Control)

        ctl_List = getAllCtls.GetAllControls(Of Control)(Me) '          find all controls contained in Form__main

        Dim ctl_List_gettype_name As String = ""

        For i As Integer = 0 To ctl_List.Count - 1

            ctl_List_gettype_name = ctl_List.Item(i).GetType.Name

            If ((ctl_List_gettype_name = sys_ctrl_types_str(sys_ctrl_types_enum.e_Button)) Or
                (ctl_List_gettype_name = sys_ctrl_types_str(sys_ctrl_types_enum.e_RadioButton)) Or
                (ctl_List_gettype_name = sys_ctrl_types_str(sys_ctrl_types_enum.e_Label)) Or
                (ctl_List_gettype_name = sys_ctrl_types_str(sys_ctrl_types_enum.e_Panel))) Then

                If IsNothing(zctrl) Then
                    ReDim zctrl(0)
                    ReDim zctrl_names(0)
                    ReDim zctrl_used(0)
                Else
                    ReDim Preserve zctrl(zctrl.Length)
                    ReDim Preserve zctrl_names(zctrl_names.Length)
                    ReDim Preserve zctrl_used(zctrl_used.Length)
                End If

                zctrl(zctrl.GetUpperBound(0)) = ctl_List.Item(i)
                zctrl_names(zctrl_names.GetUpperBound(0)) = ctl_List.Item(i).Name
            End If
        Next

    End Sub

    Private Function zctrl_find_indx(ByVal ctrl_name As String) As Integer
        Dim result As Integer = -1

        If IsNothing(zctrl) Then zctrl_find()

        Dim found As Integer = Array.IndexOf(zctrl_names, ctrl_name)

        If found >= 0 Then

            zctrl_used(found) = True

            Dim ctl_List_gettype_name As String = zctrl(found).GetType.Name

            If (ctl_List_gettype_name = sys_ctrl_types_str(sys_ctrl_types_enum.e_Button)) Then
                If IsNothing(zctrl_button) Then
                    ReDim zctrl_button(0)
                Else
                    ReDim Preserve zctrl_button(zctrl_button.Length)
                End If
                zctrl_button(zctrl_button.GetUpperBound(0)) = DirectCast(zctrl(found), Button)
                result = zctrl_button.GetUpperBound(0)

            ElseIf (ctl_List_gettype_name = sys_ctrl_types_str(sys_ctrl_types_enum.e_c_dasa_ComboBox)) Then
                If IsNothing(zctrl_combobox) Then
                    ReDim zctrl_combobox(0)
                Else
                    ReDim Preserve zctrl_combobox(zctrl_combobox.Length)
                End If
                zctrl_combobox(zctrl_combobox.GetUpperBound(0)) = DirectCast(zctrl(found), ComboBox)
                result = zctrl_combobox.GetUpperBound(0)

            ElseIf (ctl_List_gettype_name = sys_ctrl_types_str(sys_ctrl_types_enum.e_RadioButton)) Then
                If IsNothing(zctrl_radiobutton) Then
                    ReDim zctrl_radiobutton(0)
                Else
                    ReDim Preserve zctrl_radiobutton(zctrl_radiobutton.Length)
                End If
                zctrl_radiobutton(zctrl_radiobutton.GetUpperBound(0)) = DirectCast(zctrl(found), RadioButton)
                result = zctrl_radiobutton.GetUpperBound(0)

            ElseIf (ctl_List_gettype_name = sys_ctrl_types_str(sys_ctrl_types_enum.e_Label)) Then
                If IsNothing(zctrl_label) Then
                    ReDim zctrl_label(0)
                Else
                    ReDim Preserve zctrl_label(zctrl_label.Length)
                End If
                zctrl_label(zctrl_label.GetUpperBound(0)) = DirectCast(zctrl(found), Label)
                result = zctrl_label.GetUpperBound(0)

            ElseIf (ctl_List_gettype_name = sys_ctrl_types_str(sys_ctrl_types_enum.e_Panel)) Then
                If IsNothing(zctrl_panel) Then
                    ReDim zctrl_panel(0)
                Else
                    ReDim Preserve zctrl_panel(zctrl_panel.Length)
                End If
                zctrl_panel(zctrl_panel.GetUpperBound(0)) = DirectCast(zctrl(found), Panel)
                result = zctrl_panel.GetUpperBound(0)

            End If

        End If
        Return result
    End Function


    Private Sub zctrl_find_used() ' release a bit of memory

        For i = 0 To zctrl_used.GetUpperBound(0)

            If Not (zctrl_used(i)) Then
                zctrl(i) = Nothing
                zctrl_names(i) = Nothing
            End If

        Next

    End Sub


#End Region '                                                   Find_Other_Controls


#Region "Discover Drives and Files" '                                   Discover Drives and Files


#Region "Discover Drives" '                                                         Discover Drives


    ' 1) find writable drives
    ' 2) fill data grid view with drive letters
    ' 3) find and process control file to build output header
    ' 4) check output file header on each drive make empty ones where necessary



    Dim dataDrive_Writeable_cnt_indx As Integer = -1                            ' number of writable drives
    Dim dataDrive_Writeable() As Boolean = Nothing

    Dim dataDrive_VolNames() As String = Nothing
    Dim dataDrive_Roots() As String = Nothing

    Dim dataDrive_Prime_Dirs() As String = Nothing
    Dim dataDrive_Prime_DataFile_Paths() As String = Nothing

    Dim dataDrive_All_DataFile_Paths() As String = Nothing
    Dim dataDrive_All_ControlFile_Paths() As String = Nothing


    Public Sub Discover_Drives(Optional ByVal control_file_full_path_to_init As String = Nothing,
                               Optional skip_init_control_file As Boolean = False)

        If Form__main_init_in_progress() = False Then Curtain_Lower()


        dataDrive_Writeable_cnt_indx = -1
        dataDrive_Writeable = Nothing

        dataDrive_VolNames = Nothing
        dataDrive_Roots = Nothing

        dataDrive_Prime_Dirs = Nothing
        dataDrive_Prime_DataFile_Paths = Nothing

        dataDrive_All_DataFile_Paths = Nothing
        dataDrive_All_ControlFile_Paths = Nothing


        Dim Display_Notice_indx As Integer = -1
        Sys_Display_Action_Notice(on_TRUE_off_FALSE:=True, Display_Notice_indx:=Display_Notice_indx, Display_Notice:="Verifying Data Drives - Reading Data Files")

        Sys_Discover_drives_button.ForeColor = TextColor_SystemTab_Button_Problem
        Sys_dataDrives_desc_label.BackColor = BackColor_SystemTab_Problem
        Sys_dataDrives_desc_label.Visible = True
        Sys_Discover_Drives_dataGridView.BackgroundColor = BackColor_SystemTab_Problem
        Sys_Discover_Drives_dataGridView.ColumnHeadersDefaultCellStyle.BackColor = BackColor_SystemTab_Problem
        Sys_Discover_Drives_dataGridView.DefaultCellStyle.BackColor = BackColor_SystemTab_Problem
        Sys_Discover_Drives_dataGridView.RowHeadersDefaultCellStyle.BackColor = BackColor_SystemTab_Problem
        Sys_Discover_Drives_dataGridView.Visible = True
        application_doevents()

        datasave_status_label.Text = ""
        datasave_status_label.BorderStyle = BorderStyle_DataDrives_Neutral
        datasave_status_label.ForeColor = TextColor_DataDrives_Neutral
        application_doevents()

        Discover_Drives_WritableDrives(Sys_Discover_Drives_dataGridView) ' discover drives Device Names Only

        If Not (skip_init_control_file) Then
            Init_Control_File(control_file_full_path_to_init)
        End If

        Discover_File_Paths()


        If ControlFile_Active = False Then
            Curtain_Lower_partial()
            Sys_Display_Action_Notice(on_TRUE_off_FALSE:=False, Display_Notice_indx:=Display_Notice_indx)
            application_doevents()
            Exit Sub
        End If

        Discover_File_Prime_Data_Paths(Sys_Discover_Drives_dataGridView)

        datasave_status_label.Text = "Data Drives Verified"
        datasave_status_label.BorderStyle = BorderStyle_DataDrives_Neutral
        datasave_status_label.ForeColor = TextColor_DataDrives_Neutral
        Sys_Discover_drives_button.Visible = True


        ' *** zzzgebzzz ***
        ' Should this be here ???
        'If Not (IsNothing(fld_a)) Then
        '    If fld_a.GetUpperBound(0) >= 0 Then
        '        Review_DataGridView_Fill()
        '        clear_Sample()
        '    End If
        'End If


        Sys_Discover_drives_button.ForeColor = TextColor_SystemTab_Button_OK

        Sys_dataDrives_desc_label.BackColor = BackColor_SystemTab_OK

        Sys_Discover_Drives_dataGridView.BackgroundColor = BackColor_SystemTab_OK
        Sys_Discover_Drives_dataGridView.ColumnHeadersDefaultCellStyle.BackColor = BackColor_SystemTab_OK
        Sys_Discover_Drives_dataGridView.DefaultCellStyle.BackColor = BackColor_SystemTab_OK
        Sys_Discover_Drives_dataGridView.RowHeadersDefaultCellStyle.BackColor = BackColor_SystemTab_OK

        Sys_Display_Action_Notice(on_TRUE_off_FALSE:=False, Display_Notice_indx:=Display_Notice_indx)

        If Form__main_init_in_progress() = False Then Curtain_Raise()

    End Sub


    Public Sub Discover_Drives_WritableDrives(ByRef Sys_Discover_Drives_dataGridView As DataGridView)

        Dim first As Boolean = True
        dataDrive_Writeable_cnt_indx = 0

        Dim delayCount As Integer = Sys_Discover_Drives_dataGridView.RowCount
        Sys_Discover_Drives_dataGridView.Rows.Clear()
        application_doevents()
        If delayCount > 0 Then
            System.Threading.Thread.Sleep(10)
        End If

        Dim computer_availableDrives As System.Collections.ObjectModel.ReadOnlyCollection(Of System.IO.DriveInfo) = My.Computer.FileSystem.Drives

        Dim computer_availableDrives_cnt_indx As Integer = computer_availableDrives.Count - 1

        ' file save status for each drive
        program_DisplayedDriveLabels = {datasave_0_Label, datasave_1_Label, datasave_2_Label, datasave_3_Label,
                        datasave_4_Label, datasave_5_Label, datasave_6_Label}
        datasave_status_label.Text = ""

        Dim program_DisplayedDriveLabels_cnt_indx As Integer = program_DisplayedDriveLabels.GetUpperBound(0)

        Dim i As Integer

        For i = 0 To computer_availableDrives_cnt_indx
            If ((computer_availableDrives(i).DriveType = System.IO.DriveType.Fixed) Or (computer_availableDrives(i).DriveType = System.IO.DriveType.Removable) _
                 Or (computer_availableDrives(i).DriveType = System.IO.DriveType.Network)) Then
                If computer_availableDrives(i).IsReady Then
                    Dim driveOK As Boolean = False
                    Dim testDir As String = computer_availableDrives.Item(i).RootDirectory.FullName & DataDir_c
                    Dim testFile As String = testDir & "\" & DataFileNameTestWrite_c
                    If My.Computer.FileSystem.FileExists(testFile) Then
                        Try
                            My.Computer.FileSystem.DeleteFile(testFile)
                        Catch ex As Exception
                        End Try
                    End If

                    If Not (My.Computer.FileSystem.DirectoryExists(testDir)) Then
                        Try
                            My.Computer.FileSystem.CreateDirectory(testDir)
                        Catch ex As Exception
                        End Try
                    End If

                    Try
                        ' OutputToFile_Marker
                        My.Computer.FileSystem.WriteAllText(testFile, "Checking if " & ProjectShort_c & " can write to drive " & computer_availableDrives.Item(i).RootDirectory.FullName, True)
                        My.Computer.FileSystem.DeleteFile(testFile)
                        driveOK = True
                    Catch ex As Exception
                        driveOK = False
                    End Try

                    If driveOK Then
                        If dataDrive_Writeable_cnt_indx < program_DisplayedDriveLabels_cnt_indx Then
                            If first Then
                                first = False
                                dataDrive_Writeable_cnt_indx = 0
                                ReDim dataDrive_Prime_DataFile_Paths(0)
                                ReDim dataDrive_VolNames(0)
                                ReDim Preserve dataDrive_Writeable(0)
                                ReDim dataDrive_Roots(0)
                                ReDim dataDrive_Prime_Dirs(0)
                            Else
                                dataDrive_Writeable_cnt_indx += 1
                                ReDim Preserve dataDrive_Prime_DataFile_Paths(dataDrive_Writeable_cnt_indx)
                                ReDim Preserve dataDrive_VolNames(dataDrive_Writeable_cnt_indx)
                                ReDim Preserve dataDrive_Writeable(dataDrive_Writeable_cnt_indx)
                                ReDim Preserve dataDrive_Roots(dataDrive_Writeable_cnt_indx)
                                ReDim Preserve dataDrive_Prime_Dirs(dataDrive_Writeable_cnt_indx)
                            End If

                            dataDrive_Writeable(dataDrive_Writeable_cnt_indx) = True

                            dataDrive_Prime_DataFile_Paths(dataDrive_Writeable_cnt_indx) = testDir & "\" & DataFileName_c
                            dataDrive_VolNames(dataDrive_Writeable_cnt_indx) = computer_availableDrives.Item(i).VolumeLabel

                            dataDrive_Roots(dataDrive_Writeable_cnt_indx) = computer_availableDrives.Item(i).RootDirectory.FullName
                            dataDrive_Prime_Dirs(dataDrive_Writeable_cnt_indx) = testDir

                            Sys_Discover_Drives_dataGridView.Rows.Add({"", dataDrive_Roots(dataDrive_Writeable_cnt_indx)})
                            Sys_Discover_Drives_dataGridView.Rows(Sys_Discover_Drives_dataGridView.RowCount - 1).Cells(0).Style.BackColor = SystemColors.Control
                            Sys_Discover_Drives_dataGridView.Rows(Sys_Discover_Drives_dataGridView.RowCount - 1).Cells(1).Style.BackColor = SystemColors.Control

                            program_DisplayedDriveLabels(dataDrive_Writeable_cnt_indx).Text = Mid(testDir, 1, 2)
                            program_DisplayedDriveLabels(dataDrive_Writeable_cnt_indx).ForeColor = TextColor_DataDrives_Neutral
                            program_DisplayedDriveLabels(dataDrive_Writeable_cnt_indx).BorderStyle = BorderStyle_DataDrives_Neutral
                            program_DisplayedDriveLabels(dataDrive_Writeable_cnt_indx).Visible = True
                            application_doevents()
                        End If
                    End If
                End If
            End If
        Next
        Sys_Discover_Drives_dataGridView.Height = 30 + (24 * Sys_Discover_Drives_dataGridView.RowCount)
    End Sub



#End Region '                                                                       Discover Drives


#Region "Discover Files" '                                                          Discover Files


    '
    ' look through jcm_lcr for all files with .txt
    ' open scan first line for 'FISHTAG' or 'FISH_TAG'
    '   these files can be used for duplicate tags
    '
    '
    '



    Public Sub Discover_File_Paths()

        Exit Sub

        dataDrive_All_DataFile_Paths = Nothing
        dataDrive_All_ControlFile_Paths = Nothing

        Dim i As Integer = 0 : Dim j As Integer = 0

        Dim dataDrive_All_DataFile_Paths_cnt_indx As Integer = -1
        Dim dataDrive_All_ControlFile_Paths_cnt_indx As Integer = -1
        '                                                               walk_tree on each drive looking for data and control files
        '                                                                - filenames that contain 'data' or program short name and 'control'
        Dim dataDriveFileLists(dataDrive_Writeable_cnt_indx) As List(Of String)
        For i = 0 To dataDrive_Writeable_cnt_indx
            dataDriveFileLists(i) = c_FileFind.GetFiles_WalkSubTree(dataDrive_Prime_Dirs(i), "*.txt")
            For j = 0 To dataDriveFileLists(i).Count - 1
                If dataDriveFileLists(i).Item(j).ToString.ToLower.IndexOf(DataFileName_segment_c.ToLower) > -1 Then                         ' return any 'data' file
                    dataDrive_All_DataFile_Paths_cnt_indx += 1
                    ReDim Preserve dataDrive_All_DataFile_Paths(dataDrive_All_DataFile_Paths_cnt_indx)
                    dataDrive_All_DataFile_Paths(dataDrive_All_DataFile_Paths_cnt_indx) = dataDriveFileLists(i).Item(j).ToString.Trim

                ElseIf dataDriveFileLists(i).Item(j).ToString.ToLower.IndexOf("\" & ProjectShort_c.ToLower & "_") > -1 _
                    Or dataDriveFileLists(i).Item(j).ToString.ToLower.IndexOf(ProjectShort_c.ToLower & "_") = 0 Then                          ' return control files with current program name
                    If dataDriveFileLists(i).Item(j).ToString.ToLower.IndexOf(ControlFile_Name_segment_c.ToLower) > -1 Then
                        dataDrive_All_ControlFile_Paths_cnt_indx += 1
                        ReDim Preserve dataDrive_All_ControlFile_Paths(dataDrive_All_ControlFile_Paths_cnt_indx)
                        dataDrive_All_ControlFile_Paths(dataDrive_All_ControlFile_Paths_cnt_indx) = dataDriveFileLists(i).Item(j).ToString.Trim
                    End If
                End If
            Next
        Next

    End Sub


    Public Sub Discover_File_Prime_Data_Paths(ByRef Sys_Discover_Drives_dataGridView As DataGridView)

        Dim chkDataHeaderStr = DataFileHeader ' Join(DataFileHeader.Split, "")

        Dim i As Integer : Dim j As Integer = 0

        Dim inFile As IO.StreamReader = Nothing
        Dim file_exists As Boolean = False

        For i = 0 To dataDrive_Prime_DataFile_Paths.GetUpperBound(0)
            inFile = Nothing
            file_exists = False

            For j = 0 To 6
                ' check if file exists method 1
                If (My.Computer.FileSystem.FileExists(dataDrive_Prime_DataFile_Paths(dataDrive_Writeable_cnt_indx))) Then
                    file_exists = True
                    Exit For
                End If

                ' check if file exists method 2
                Try
                    inFile = My.Computer.FileSystem.OpenTextFileReader(dataDrive_Prime_DataFile_Paths(dataDrive_Writeable_cnt_indx))
                    inFile.Close()
                    file_exists = True
                    Exit For
                Catch ex As Exception
                    Try
                        inFile.Close()
                    Catch ex2 As Exception
                    End Try
                End Try

                ' check if file exists method 3
                Try
                    inFile = New System.IO.StreamReader(dataDrive_Prime_DataFile_Paths(i))
                    inFile.Close()
                    file_exists = True
                    Exit For
                Catch ex As Exception
                    Try
                        inFile.Close()
                    Catch ex2 As Exception
                    End Try
                End Try

                application_doevents()
                System.Threading.Thread.Sleep(10)
            Next

            If Not (file_exists) Then
                Try
                    ' ************************************************************************
                    '   APPEND:=TRUE
                    ' ************************************************************************
                    If ControlFile_Active Then
                        My.Computer.FileSystem.WriteAllText(dataDrive_Prime_DataFile_Paths(i), DataFileHeader & vbNewLine, append:=True)
                    End If
                Catch ex As Exception
                End Try
            Else
                Dim candidate_datafile_header As String = ""

                Try
                    Dim txtReader As New System.IO.StreamReader(dataDrive_Prime_DataFile_Paths(i))
                    candidate_datafile_header = txtReader.ReadLine
                    txtReader.Close()
                Catch ex As Exception
                End Try

                ' candidate_datafile_header = Join(candidate_datafile_header.Split, "")

                If candidate_datafile_header <> chkDataHeaderStr Then  ' headers are different so rename OldFile and begin new file

                    Dim DataFileName_c_name_without_extension As String = System.IO.Path.GetFileNameWithoutExtension(DataFileName_c)
                    Dim DataFileName_c_extension As String = System.IO.Path.GetExtension(DataFileName_c)



                    Dim DateTimePart As String = Now.ToString("yyyyMMdd_HHmm_ss")

                    Dim renameStr As String = DataFileName_c_name_without_extension &
                                              "_HeaderDiffProb_" & DateTimePart &
                                              DataFileName_c_extension

                    Try
                        My.Computer.FileSystem.RenameFile(dataDrive_Prime_DataFile_Paths(i), renameStr)
                    Catch ex As Exception
                    End Try

                    Try

                        ' ************************************************************************
                        '   APPEND:=TRUE
                        ' ************************************************************************

                        My.Computer.FileSystem.WriteAllText(dataDrive_Prime_DataFile_Paths(i), DataFileHeader & vbNewLine, append:=True)
                    Catch ex As Exception
                    End Try

                End If
            End If

        Next


        Dim tempReadstream As System.IO.StreamReader = Nothing
        Dim numRecords As Integer = 0
        For i = 0 To dataDrive_Prime_DataFile_Paths.GetUpperBound(0)
            If False Then
                numRecords = Review_DataGridView_Fill(dataDrive_Prime_DataFile_Paths(i)) ' zzz geb zzz --- re-think this one --- probably delete
            Else
                numRecords = -1
                Try
                    tempReadstream = My.Computer.FileSystem.OpenTextFileReader(dataDrive_Prime_DataFile_Paths(i))
                    Do While Not (tempReadstream.EndOfStream)
                        numRecords += 1
                        tempReadstream.ReadLine()
                    Loop
                    tempReadstream.Close()
                Catch ex As Exception
                    Try
                        tempReadstream.Close()
                    Catch ex2 As Exception
                    End Try
                End Try

                If numRecords < 0 Then numRecords = 0
            End If

            Sys_Discover_Drives_dataGridView.Rows(i).Cells(0).Value = numRecords
            Sys_Discover_Drives_dataGridView.Rows(i).Cells(0).Style.BackColor = BackColor_SystemTab_OK

            Sys_Discover_Drives_dataGridView.Rows(i).Cells(1).Value = dataDrive_Prime_DataFile_Paths(i)
            Sys_Discover_Drives_dataGridView.Rows(i).Cells(1).Style.BackColor = BackColor_SystemTab_OK
            application_doevents()
        Next


    End Sub


#End Region  '                                                                   Discover Files




#End Region '                                             Discover Drives and Files


#Region "Init_Control_File" '                                           Init_From_Control_File


#Region "Init_Control_File" '                                                       Init_Control_File

    ' read Branchial Arch BarCodes from user supplied 'control' file
    Private Sub Init_Control_File(Optional ByVal control_file_full_path_to_init As String = Nothing)

        If Form__main_init_in_progress() = False Then Curtain_Lower()

        Dim Display_Notice_indx As Integer = -1
        Sys_Display_Action_Notice(on_TRUE_off_FALSE:=True, Display_Notice_indx:=Display_Notice_indx, Display_Notice:="Reading Control File")

        Sys_Select_Control_File_button.ForeColor = TextColor_SystemTab_Button_Problem
        '   Sys_Select_Control_File_button.Visible = True

        Sys_Control_File_Path_richtextbox.Text = ""
        Sys_Control_File_Path_richtextbox.BackColor = BackColor_SystemTab_Problem
        Sys_Control_File_Path_richtextbox.Visible = True

        Sys_Control_File_Path_desc_label.Visible = True
        Sys_Control_File_Path_desc_label.BackColor = BackColor_SystemTab_Problem


        Sys_Files_Select_Control_File_button.ForeColor = TextColor_SystemTab_Button_Problem
        Sys_Files_Select_Control_File_button.Visible = True

        Sys_Files_Control_File_Path_richtextbox.Text = ""
        Sys_Files_Control_File_Path_richtextbox.BackColor = BackColor_SystemTab_Problem
        Sys_Files_Control_File_Path_richtextbox.Visible = True

        Sys_Files_Control_File_Path_desc_label.Visible = True
        Sys_Files_Control_File_Path_desc_label.BackColor = BackColor_SystemTab_Problem


        application_doevents()


        Dim ok As Boolean = False

        If IsNothing(control_file_full_path_to_init) Then

            ok = Init_Control_File_Find_File()


            'If ok = True Then
            '    Sys_Select_Control_File_button.ForeColor = TextColor_SystemTab_Label_OK
            'Else
            '    Sys_Select_Control_File_button.ForeColor = TextColor_SystemTab_Label_Problem

            '    Sys_Control_File_Path_desc_label.ForeColor = TextColor_SystemTab_Label_Problem

            '    'MsgBox("Missing Control File" & vbNewLine & vbNewLine _
            '    '     & "Paths Searched: " & vbNewLine & vbNewLine _
            '    '     & error_msg_paths & vbNewLine & vbNewLine _
            '    '     & " --- Program Exits Stage Right ---" & vbNewLine _
            '    '     & "                                                               (Snagglepuss 1959)" & vbNewLine & vbNewLine, _
            '    '     MsgBoxStyle.Critical)
            '    'System.Environment.Exit(-1)
            '    'End
            'End If

        Else
            If My.Computer.FileSystem.FileExists(control_file_full_path_to_init) Then
                ok = True
                ControlFile_Path_Actual = control_file_full_path_to_init
                remembered_control_path_put(Projects_indx, control_file_full_path_to_init)
            End If
        End If



        If ok Then

            Sys_Control_File_Path_richtextbox.Text = ControlFile_Path_Actual
            Sys_Files_Control_File_Path_richtextbox.Text = ControlFile_Path_Actual

            application_doevents()

            ControlFile_func_Read_To_Array()

            Control_File_Array_Parse(True)

            ' BuildFileHeader()

            ' Review_Init()

            ' Review_DataGridView_Fill()


            remembered_control_path_put(Projects_indx, ControlFile_Path_Actual)

            If ControlFile_Path_Actual = ControlFile_Path_Default_c Then
                Sys_Select_Control_File_button.ForeColor = TextColor_SystemTab_Button_OK
                Sys_Control_File_Path_richtextbox.BackColor = BackColor_SystemTab_OK
                Sys_Control_File_Path_desc_label.BackColor = BackColor_SystemTab_OK

                Sys_Control_File_Path_Alternate_desc_label.Visible = False


                Sys_Files_Select_Control_File_button.ForeColor = TextColor_SystemTab_Button_OK
                Sys_Files_Control_File_Path_richtextbox.BackColor = BackColor_SystemTab_OK
                Sys_Files_Control_File_Path_desc_label.BackColor = BackColor_SystemTab_OK

                Sys_Files_Control_File_Path_Alternate_desc_label.Visible = False

            Else
                'Sys_Select_Control_File_button.ForeColor = TextColor_SystemTab_Button_NotDefault
                'Sys_Control_File_Path_richtextbox.BackColor = BackColor_SystemTab_NotDefault
                'Sys_Control_File_Path_desc_label.BackColor = BackColor_SystemTab_NotDefault

                'Sys_Control_File_Path_Alternate_desc_label.Visible = True
                'Sys_Control_File_Path_Alternate_desc_label.BackColor = BackColor_SystemTab_NotDefault


                'Sys_Files_Select_Control_File_button.ForeColor = TextColor_SystemTab_Button_NotDefault
                'Sys_Files_Control_File_Path_richtextbox.BackColor = BackColor_SystemTab_NotDefault
                'Sys_Files_Control_File_Path_desc_label.BackColor = BackColor_SystemTab_NotDefault

                'Sys_Files_Control_File_Path_Alternate_desc_label.Visible = True
                'Sys_Files_Control_File_Path_Alternate_desc_label.BackColor = BackColor_SystemTab_NotDefault



                Sys_Select_Control_File_button.ForeColor = TextColor_SystemTab_Button_OK
                Sys_Control_File_Path_richtextbox.BackColor = BackColor_SystemTab_OK
                Sys_Control_File_Path_desc_label.BackColor = BackColor_SystemTab_OK

                Sys_Control_File_Path_Alternate_desc_label.Visible = False
                ' Sys_Control_File_Path_Alternate_desc_label.BackColor = BackColor_SystemTab_OK


                Sys_Files_Select_Control_File_button.ForeColor = TextColor_SystemTab_Button_OK
                Sys_Files_Control_File_Path_richtextbox.BackColor = BackColor_SystemTab_OK
                Sys_Files_Control_File_Path_desc_label.BackColor = BackColor_SystemTab_OK

                Sys_Files_Control_File_Path_Alternate_desc_label.Visible = True
                Sys_Files_Control_File_Path_Alternate_desc_label.BackColor = BackColor_SystemTab_OK
            End If

            If ControlFile_Path_Actual <> ControlFile_Path_Default_c Then
                My.Settings.last_ControlPath = ControlFile_Path_Actual
                remembered_control_path_put(Projects_indx, ControlFile_Path_Actual)
            Else
                My.Settings.last_ControlPath = ""
                remembered_control_path_put(Projects_indx, "")
            End If
            My.Settings.Save()

            '  Sys_Select_Control_File_button.Visible = True

            Sys_Control_File_Path_richtextbox.Visible = True

            Sys_Control_File_Path_desc_label.Visible = True

            application_doevents()

        End If

        Sys_Display_Action_Notice(on_TRUE_off_FALSE:=False, Display_Notice_indx:=Display_Notice_indx)

        If Form__main_init_in_progress() = False Then Curtain_Raise()
    End Sub


    Private Function Init_Control_File_Find_File() As Boolean
        Dim result As Boolean = False


        If My.Computer.FileSystem.FileExists(ControlFile_Path_Actual) Then '                                        current control file path
            result = True
            If ControlFile_Path_Actual <> ControlFile_Path_Default_c Then
                My.Settings.last_ControlPath = ControlFile_Path_Actual
                remembered_control_path_put(Projects_indx, ControlFile_Path_Actual)
            Else
                My.Settings.last_ControlPath = ""
                remembered_control_path_put(Projects_indx, "")
            End If
            My.Settings.Save()
        Else
            '                                                                                                       check if previous non-default path saved
            Dim last_ControlPath_EXISTS As Boolean = True
            remembered_control_path_get(Projects_indx)
            If IsNothing(My.Settings.last_ControlPath) Then
                remembered_control_path_put(Projects_indx, "")
                My.Settings.Save()
                last_ControlPath_EXISTS = False

            ElseIf My.Settings.last_ControlPath.Trim.Length <= 0 Then
                last_ControlPath_EXISTS = False
                'If My.Settings.last_ControlPath.Length > 0 Then
                '    remembered_control_path_put(Projects_indx, "")
                '    My.Settings.last_ControlPath = "" : My.Settings.Save()
                'End If
                remembered_control_path_put(Projects_indx, "")
                My.Settings.last_ControlPath = "" : My.Settings.Save()

            ElseIf My.Computer.FileSystem.FileExists(My.Settings.last_ControlPath.Trim) = False Then
                last_ControlPath_EXISTS = False
                remembered_control_path_put(Projects_indx, "")
                My.Settings.last_ControlPath = "" : My.Settings.Save()
            End If

            If last_ControlPath_EXISTS Then '                                                                       non-default path previously saved
                result = True
                ControlFile_Path_Actual = My.Settings.last_ControlPath.Trim
                remembered_control_path_put(Projects_indx, ControlFile_Path_Actual)
                My.Settings.last_ControlPath = ControlFile_Path_Actual : My.Settings.Save()

            ElseIf My.Computer.FileSystem.FileExists(ControlFile_Path_Default_c) Then '                          check if default exists
                result = True
                ControlFile_Path_Actual = ControlFile_Path_Default_c
                remembered_control_path_put(Projects_indx, ControlFile_Path_Actual)
                My.Settings.last_ControlPath = "" : My.Settings.Save()

            Else

                Discover_File_Paths()

                If Not (IsNothing(dataDrive_All_ControlFile_Paths)) Then '                                                    use any subtree control files found
                    result = True
                    ControlFile_Path_Actual = dataDrive_All_ControlFile_Paths(0)
                    remembered_control_path_put(Projects_indx, ControlFile_Path_Actual)
                    My.Settings.last_ControlPath = ControlFile_Path_Actual : My.Settings.Save()

                Else
                    remembered_control_path_put(Projects_indx, "")
                    My.Settings.last_ControlPath = "" : My.Settings.Save()


                    'Dim ans1 As DialogResult = MessageBox.Show(text:="Unable to find Control File: " & vbNewLine & vbNewLine _
                    '                                              & ControlFile_Path_Default_c & vbNewLine & vbNewLine _
                    '                                              & "Open Alternate Location Control File ?",
                    '                                          caption:="Unable to find Control File",
                    '                                          buttons:=MessageBoxButtons.YesNo,
                    '                                          defaultButton:=MessageBoxDefaultButton.Button2,
                    '                                          icon:=MessageBoxIcon.Question)

                    If False Then 'ans1 = MsgBoxResult.Yes Then
                        Sys_Select_Control_File_Actions()

                    Else

                        'Dim ans2 As DialogResult = MessageBox.Show(text:="Unable to find Control File: " & vbNewLine & vbNewLine _
                        '                                                & ControlFile_Path_Default_c & vbNewLine & vbNewLine _
                        '                                                & "Generate new Control File Template ?",
                        '                                           caption:="Unable to find Control File",
                        '                                           buttons:=MessageBoxButtons.YesNo,
                        '                                           defaultButton:=MessageBoxDefaultButton.Button2,
                        '                                           icon:=MessageBoxIcon.Warning)

                        'If True Then 'ans2 = MsgBoxResult.Yes Then
                        '    result = Build_Control_File()
                        '    If result Then
                        '        ControlFile_Path_Actual = ControlFile_Path_Default_c
                        '    End If
                        'End If

                    End If

                    'If (IsNothing(dataDrive_All_ControlFile_Paths)) Then
                    '    MsgBox("Missing Control File" & vbNewLine & vbNewLine _
                    '           & " --- Program Exits Stage Left ---" & vbNewLine _
                    '           & "                                                               (Snagglepuss 1959)" & vbNewLine & vbNewLine,
                    '           MsgBoxStyle.Critical)
                    '    startup_with_process()
                    '    System.Environment.Exit(-1)
                    'End If

                    If (IsNothing(dataDrive_All_ControlFile_Paths)) Then
                        Sys_Files_Create_Control_File_button.Visible = True
                    Else
                        Sys_Files_Create_Control_File_button.Visible = False
                        Discover_File_Paths()
                    End If


                End If

            End If

        End If

        Return result
    End Function

#End Region '                                                                 Init_Control_File   - main sub


#Region "Control_File_Array_Parse" '                                                      Control_File_Array_Parse


    Private Function ControlFile_func_Array_Parse_Err_Prompt(ByVal errNum As Integer, ByVal errMsg As String,
                                                             Optional ByVal line As String = Nothing,
                                                             Optional ByVal lineNum As Integer = -1) As Boolean

        Dim result As Boolean = False

        ErrFoundInControlFile = True

        Dim errorMsg As String = ControlFile_Path_Actual & vbNewLine & vbNewLine & errMsg & vbNewLine & vbNewLine

        If ((lineNum >= 0) Or (Not (IsNothing(line)))) Then

            If lineNum >= 0 Then
                errorMsg += "Line: " & lineNum.ToString & " "
            End If

            If Not (IsNothing(line)) Then
                errorMsg += "->" & line & "<-"
            End If

            errorMsg += vbNewLine & vbNewLine & vbNewLine
        Else
            errorMsg += vbNewLine
        End If

        errorMsg += "Exit Program ?"

        Dim msgbxResult As MsgBoxResult = CType(MessageBox.Show(errorMsg, "Error: Control File",
                                                                MessageBoxButtons.YesNoCancel,
                                                                MessageBoxIcon.Error,
                                                                MessageBoxDefaultButton.Button1), MsgBoxResult)
        If msgbxResult = MsgBoxResult.Yes Then
            startup_with_process()
            System.Environment.Exit(errNum)
        End If

        If msgbxResult = MsgBoxResult.Cancel Then
            startup_with_process()
            result = True
        End If

        If msgbxResult = MsgBoxResult.No Then
            startup_with_process()
            result = True
        End If

        Return result
    End Function


    Private Function ControlFile_func_Read_To_Array() As Boolean

        ErrFoundInControlFile = False

        Dim i As Integer = 0

        '                                                                           read Control File into an array
        Dim ctrlFile_Line_cnt_indx = -1
        Try
            Dim readControlFile As System.IO.StreamReader = My.Computer.FileSystem.OpenTextFileReader(ControlFile_Path_Actual)
            Do While Not (readControlFile.EndOfStream)
                ctrlFile_Line_cnt_indx += 1
                readControlFile.ReadLine()
            Loop
            readControlFile.Close()

            ReDim ControlFile_Lines(ctrlFile_Line_cnt_indx)
            For i = 0 To ControlFile_Lines.GetUpperBound(0)
                ControlFile_Lines(i) = ""
            Next

            readControlFile = My.Computer.FileSystem.OpenTextFileReader(ControlFile_Path_Actual)
            i = -1
            Do While Not (readControlFile.EndOfStream)
                i += 1
                ControlFile_Lines(i) = readControlFile.ReadLine
            Loop
            readControlFile.Close()
        Catch ex As Exception
        End Try

        If ctrlFile_Line_cnt_indx < 0 Then ControlFile_func_Array_Parse_Err_Prompt(errNum:=-101, errMsg:="Error: unable to read control file: ")

        Return ErrFoundInControlFile
    End Function


    Dim ControlFile_func_Array_Parse_first_call As Boolean = True

    Dim field_order_current() As String = Nothing

    Private Sub Control_File_Array_Parse(Optional tack_on_file_last_updated_on As Boolean = False)

        SYS_Fields_Altered = False    ' flag indicates if settings subsequently edited by internal editor

        Init_Find_Input_Controls()

        ErrFoundInControlFile = False

        Dim i As Integer = 0 : Dim j As Integer = 0 : Dim k As Integer = 0 : Dim l As Integer = 0

        Dim field_Order_on As Boolean = False

        '                                                                          parse Control File array
        ReDim control_file_top_comment_lines(2)

        Try
            Dim control_file_datetime As System.IO.FileInfo = My.Computer.FileSystem.GetFileInfo(ControlFile_Path_Actual)
            control_file_Edited_datetime = control_file_datetime.LastWriteTime
        Catch ex As Exception
            control_file_Edited_datetime = Now
        End Try

        Try
            For i = 0 To 7
                If i <= 2 Then
                    control_file_top_comment_lines(i) = ControlFile_Lines(i).Trim
                End If
                If ControlFile_Lines(i).IndexOf("Edited: ") >= 0 Then
                    Dim tmp As String = ControlFile_Lines(i).Replace("Edited: ", "").Replace("~", "").Trim
                    Try
                        control_file_Edited_datetime = Date.Parse(tmp)
                    Catch ex As Exception
                    End Try
                End If
                Sys_Control_File_Path_richtextbox.Text &= vbCr & " " & ControlFile_Lines(i).Replace("~", "").Trim
                Sys_Files_Control_File_Path_richtextbox.Text &= vbCr & " " & ControlFile_Lines(i).Replace("~", "").Trim
            Next
        Catch ex As Exception

        End Try

        If tack_on_file_last_updated_on Then
            Sys_Control_File_Path_richtextbox.Text &= vbNewLine & " Last updated on: " _
                                                   & control_file_Edited_datetime.ToString("MMM/dd/yyyy hh:mm tt")

            Sys_Files_Control_File_Path_richtextbox.Text &= vbNewLine & " Last updated on: " _
                                                         & control_file_Edited_datetime.ToString("MMM/dd/yyyy hh:mm tt")
        End If


        Dim fdef_str_toLower(fdef_str.GetUpperBound(0)) As String
        For i = 0 To fdef_str.GetUpperBound(0)
            fdef_str_toLower(i) = fdef_str(i).ToLower
        Next

        Dim fctrl_indx As Integer = -1
        Dim fctrl_indx_new As Integer = -1


        Dim rdef_str_toLower(rdef_str.GetUpperBound(0)) As String
        For i = 0 To rdef_str.GetUpperBound(0)
            rdef_str_toLower(i) = rdef_str(i).ToLower
        Next
        Dim rctrl_indx As Integer = -1
        Dim rctrl_indx_new As Integer = -1
        rctrl(rdef_enum.field_relationship_Length_Weight).Combo_Items = Nothing
        rctrl(rdef_enum.field_relationship_ColumnOrder).Combo_Items = Nothing


        Dim in_List As Boolean = False
        Dim in_List_next_line As Boolean = False
        Dim in_List_default As Boolean = False

        For i = 0 To ControlFile_Lines.GetUpperBound(0)

            If IsNothing(ControlFile_Lines(i)) Then Continue For
            If ControlFile_Lines(i).Trim.Length <= 0 Then Continue For

            Dim line As String = ControlFile_Lines(i)

            line = line.Replace(Chr(34), "") '                                          excel 2010 adds quotes to preserve comma delimited at same time as tab delimited


            '                                                                           2015_04_01 decided to treat comments not just at the beginning of line

            If line.IndexOf(ControlFile_Comment_str) >= 0 Then '                        check if line is comment line of contains comment
                If line.TrimStart.IndexOf(ControlFile_Comment_str) = 0 Then
                    Continue For '                                                      comment line - skip to next line
                Else
                    line = line.Substring(0, line.IndexOf(ControlFile_Comment_str)) '   comment at end of line, so just remove comment and continue processing
                End If
            End If

            If line.Trim.Length <= 0 Then
                If (in_List = False) Then Continue For '                                empty line - go on to next line for processing
            End If

            '                                                                           remove any bracket interior adjacent spaces
            Do While line.IndexOf("[ ") >= 0
                line = line.Replace("[ ", "[")
            Loop

            Do While line.IndexOf(" ]") >= 0
                line = line.Replace(" ]", "]")
            Loop

            line = line.Trim

            fctrl_indx_new = -1
            rctrl_indx_new = -1

            If ((line.ToLower.IndexOf("field_") >= 0) And (field_Order_on = False)) Then

                Dim line_tokens() = line.ToLower.Split().Where(Function(s As String) s <> String.Empty).ToArray()

                Dim field_hit As Integer = -1
                For j = 0 To line_tokens.GetUpperBound(0)
                    If line_tokens(j).IndexOf("field_") >= 0 Then field_hit = j : Exit For
                Next
                If field_hit > -1 Then
                    If line_tokens(field_hit).Trim.ToUpper = "FIELD_ORDER" Then
                        field_Order_on = True
                    End If
                End If

                fctrl_indx_new = Array.IndexOf(fdef_str_toLower, line_tokens(field_hit))

                rctrl_indx_new = Array.IndexOf(rdef_str_toLower, line_tokens(field_hit))


                If ((fctrl_indx_new = -1) And (rctrl_indx_new = -1)) Then

                    If ControlFile_func_Array_Parse_Err_Prompt(errNum:=-120,
                                                               errMsg:="Unrecognized field ->" & line_tokens(field_hit) & "<- ",
                                                               lineNum:=(i + 1), line:=ControlFile_Lines(i)) Then GoTo routineExit
                Else

                    If fctrl_indx_new <> -1 Then
                        rctrl_indx = -1
                        fctrl_indx = fctrl_indx_new
                        fctrl(fctrl_indx).FieldName = fdef_str(fctrl_indx)
                    Else
                        fctrl_indx = -1
                        rctrl_indx = rctrl_indx_new
                        rctrl(rctrl_indx).FieldName = rdef_str(rctrl_indx)
                        rctrl(rctrl_indx).active = True
                    End If

                    in_List_next_line = False

                    Dim line_tokens2() = line.Split().Where(Function(s As String) s <> String.Empty).ToArray()

                    line = line.Replace(line_tokens2(field_hit), "").Trim

                End If

            End If


            If in_List_next_line Then                ' previous line had [list_begin]
                in_List_next_line = False
                in_List = True
            End If

            '                                                                           2015_04_02 decided to let [list_begin] & [list_end] live in pull down list

            Dim in_List_pending As Boolean = (line.IndexOf(ControlFile_list_begin_str) >= 0) : If in_List_pending Then line = line.Replace(ControlFile_list_begin_str, "")
            Dim in_List_OFF_pending As Boolean = (line.IndexOf(ControlFile_list_end_str) >= 0) : If in_List_OFF_pending Then line = line.Replace(ControlFile_list_end_str, "")

            If in_List_default = False Then
                in_List_default = (line.IndexOf(ControlFile_list_default_str) >= 0) : If in_List_default Then line = line.Replace(ControlFile_list_default_str, "")
            End If

            If (in_List_pending Or in_List_OFF_pending) Then '                                          check if line contains [list_begin] or [list_end]

                Dim line_tmp As String = line.Replace(ControlFile_list_default_str, "")

                If ((line_tmp.IndexOf("[") >= 0) Or (fctrl_indx_new <> -1) Or (rctrl_indx_new <> -1)) Then '   not in_list line

                    If in_List_pending Then
                        in_List_next_line = True
                    End If

                    If in_List_OFF_pending Then
                        If ControlFile_func_Array_Parse_Err_Prompt(errNum:=-103, errMsg:=(ControlFile_list_end_str & "Out of place."), lineNum:=(i + 1), line:=ControlFile_Lines(i)) Then GoTo routineExit
                    End If

                Else

                    If in_List_pending Then
                        in_List = True
                    End If

                End If

            End If


            If in_List Then

                If ((fctrl_indx < 0) And (rctrl_indx < 0)) Then '                                              no "field_" encountered yet;  error condition
                    If ControlFile_func_Array_Parse_Err_Prompt(errNum:=-107, errMsg:=(ControlFile_list_begin_str & "Out of place."), lineNum:=(i + 1), line:=ControlFile_Lines(i)) Then GoTo routineExit
                    Continue For
                End If

                Do

                    If in_List_OFF_pending Then
                        in_List = False
                        field_Order_on = False
                    End If

                    Dim in_List_default_chk As Boolean = in_List_default : in_List_default = False

                    If line.Trim.Length <= 0 Then
                        line = ""
                    Else
                        line = line.TrimEnd
                    End If

                    If in_List_default_chk = False Then
                        If ((in_List_pending) Or (in_List_OFF_pending)) Then
                            If line.Length <= 0 Then Exit Do
                        End If
                    End If


                    If (rctrl_indx >= 0) Then
                        If IsNothing(rctrl(rctrl_indx).Combo_Items) Then
                            ReDim rctrl(rctrl_indx).Combo_Items(0)
                        Else
                            ReDim Preserve rctrl(rctrl_indx).Combo_Items(rctrl(rctrl_indx).Combo_Items.Length)
                        End If
                        line = line.Replace(vbTab, " ").Trim
                        If line.Length > 0 Then
                            Do While (line.IndexOf("  ") >= 0)
                                line = line.Replace("  ", " ").Trim
                            Loop
                        End If

                        rctrl(rctrl_indx).Combo_Items(rctrl(rctrl_indx).Combo_Items.GetUpperBound(0)) = line

                    ElseIf (fctrl_indx >= 0) Then

                        Try
                            fctrl(fctrl_indx).ctl_ComboBox.Items.Add(line)

                            If in_List_default_chk Then

                                fctrl(fctrl_indx).Default_SpecifiedInCtrlFile = True

                                fctrl(fctrl_indx).Default_Str = line

                                fctrl(fctrl_indx).Default_Combo_str = line

                                fctrl(fctrl_indx).Default_Combo_index = fctrl(fctrl_indx).ctl_ComboBox.Items.Count - 1
                            End If
                        Catch ex As Exception
                        End Try

                    End If

                Loop Until True

                Continue For '                                                          done consuming in_List line - go on to next line for processing
            End If


            line = line.Trim : If line.Length <= 0 Then Continue For '                  empty line - go on to next line for processing


            '                                                                           check for balanced [brackets]
            Dim left_bracket_cnt As Integer = line.Count(Function(s) s = "[")
            Dim right_bracket_cnt As Integer = line.Count(Function(s) s = "]")

            If left_bracket_cnt <> right_bracket_cnt Then

                If ControlFile_func_Array_Parse_Err_Prompt(errNum:=-110,
                                                       errMsg:=" Unbalanced [brackets]  left brackets [ -> " & left_bracket_cnt.ToString _
                                                       & " , " & right_bracket_cnt.ToString & " <- ] right brackets",
                                                       lineNum:=(i + 1), line:=ControlFile_Lines(i)) Then GoTo routineExit
            End If

            '                                                                           replace any double whitespace with single space
            Dim line_single_spaced = String.Join(" ", line.Split().Where(Function(s As String) s <> String.Empty).ToArray()).Trim

            '                                                                           allow: [min 6/17/2014 23:14:34] [max 6/17/2017 15:36:27] [default 6/23/2016 18:32:14]
            Dim possible_time_hit As Boolean = False

            Do While line_single_spaced.IndexOf(" :") >= 0
                line_single_spaced = line_single_spaced.Replace(" :", ":")
            Loop

            Dim line_single_spaced_toLower As String = line_single_spaced.ToLower

            For j = 0 To ControlFile_KeyAll_str.GetUpperBound(0)
                Dim hit As Integer = line_single_spaced_toLower.IndexOf("[" & ControlFile_KeyAll_str(j).ToLower & ":")
                If hit >= 0 Then
                    Mid(line_single_spaced, hit + ControlFile_KeyAll_str(j).Length + 2, 1) = Chr(0)
                End If
            Next

            If line_single_spaced.IndexOf(Chr(0)) >= 0 Then
                line_single_spaced = line_single_spaced.Replace(Chr(0), "")
            End If

            If line_single_spaced.IndexOf(":") >= 0 Then
                possible_time_hit = True
                line_single_spaced = line_single_spaced.Replace(":", "\:")
            End If

            '                                                                           setup line for token space split by replacing token internal spaces with chr(0)
            Dim line_bracketed_chr0 As String = line_single_spaced

            Dim left_bracket_hit As Boolean = False

            For j = 0 To line_bracketed_chr0.Length - 1

                Select Case line_bracketed_chr0.Substring(j, 1)

                    Case "[" : left_bracket_hit = True

                    Case "]" : left_bracket_hit = False

                    Case " " : If left_bracket_hit Then Mid(line_bracketed_chr0, (j + 1), 1) = Chr(0)

                    Case Else ' do nothing
                End Select

            Next

            Dim line_space_tokens() As String = line_bracketed_chr0.Split() '           token with embedded chr(0)


            Dim line_Tok_Qual(line_space_tokens.GetUpperBound(0))() As String
            Dim line_Tok_Qual_Had_Brackets(line_space_tokens.GetUpperBound(0)) As Boolean

            For j = 0 To line_space_tokens.GetUpperBound(0)
                line_space_tokens(j) = line_space_tokens(j).Replace(Chr(0), " ")  '                            remove any chr(0) from tokens
                If line_space_tokens(j).IndexOf(":") >= 0 Then
                    Do While (line_space_tokens(j).IndexOf("\:") >= 0) '                preserve 'escaped colons' '\:'
                        line_space_tokens(j) = line_space_tokens(j).Replace("\:", Chr(0))
                    Loop
                    line_space_tokens(j) = line_space_tokens(j).Replace(":", "")
                    line_space_tokens(j) = line_space_tokens(j).Replace(Chr(0), ":")
                End If

                '                                                                       remove any double whitespace
                line_space_tokens(j) = String.Join(" ", line_space_tokens(j).Split().Where(Function(s As String) s <> String.Empty).ToArray()).Trim

                '                                                                       remove any brackets
                If ((line_space_tokens(j).IndexOf("[") < 0) And (line_space_tokens(j).IndexOf("]") < 0)) Then
                    line_Tok_Qual_Had_Brackets(j) = False
                Else
                    line_Tok_Qual_Had_Brackets(j) = True
                    line_space_tokens(j) = line_space_tokens(j).Replace("[", "").Trim()
                    line_space_tokens(j) = line_space_tokens(j).Replace("]", "").Trim()
                End If

                line_Tok_Qual(j) = line_space_tokens(j).Split().Where(Function(s As String) s <> String.Empty).ToArray()

            Next


            If fctrl_indx < 0 Then Continue For '                                       no "field_" encountered yet;  possible blank or comment lines at top of file


            Do                                                                        ' not in 'in_List'

                For j = 0 To line_Tok_Qual.GetUpperBound(0) '                           err chk for unrecognized keywords or syntax errs

                    If line_Tok_Qual_Had_Brackets(j) = False Then '                     field is not enclosed in [brackets]
                        If ControlFile_func_Array_Parse_Err_Prompt(errNum:=-130,
                                                               errMsg:="Unrecognized line segment ->" & String.Join(" ", line_Tok_Qual(j)) & "<- ",
                                                               lineNum:=(i + 1), line:=ControlFile_Lines(i)) Then GoTo routineExit
                        Continue For
                    End If

                    If (line_Tok_Qual(j).GetUpperBound(0)) > 1 Then '                   enclosed in [brackets] with to many key words
                        If ((possible_time_hit = False) And (ControlFile_Lines(i).ToUpper.IndexOf("DEFAULT") < 0)) Then
                            If ControlFile_func_Array_Parse_Err_Prompt(errNum:=-140,
                                                                   errMsg:="Too many keywords: [" & String.Join(" ", line_Tok_Qual(j)) & "]",
                                                                   lineNum:=(i + 1), line:=ControlFile_Lines(i)) Then GoTo routineExit
                            Continue For
                        End If
                    End If

                    Dim KeyAll_indx_0 As Integer = Array.IndexOf(ControlFile_KeyAll_str, line_Tok_Qual(j)(0).ToLower)

                    Dim KeyAll_indx_1 As Integer = -1
                    If line_Tok_Qual(j).GetUpperBound(0) >= 1 Then
                        KeyAll_indx_1 = Array.IndexOf(ControlFile_KeyAll_str, line_Tok_Qual(j)(1).ToLower)
                    End If


                    If KeyAll_indx_0 < 0 Then '                                         enclosed in [brackets] with unknown keyword
                        If ((line_Tok_Qual(j)(0).ToLower = "double") Or
                            (line_Tok_Qual(j)(0).ToLower = "real") Or
                            (line_Tok_Qual(j)(0).ToLower = "single")) Then
                            KeyAll_indx_0 = ControlFile_KeyAll_enum.e_decimal
                        ElseIf (line_Tok_Qual(j)(0).ToLower = "string") Then
                            KeyAll_indx_0 = ControlFile_KeyAll_enum.e_character
                        Else
                            If ControlFile_func_Array_Parse_Err_Prompt(errNum:=-150,
                                                               errMsg:="Unrecognized keyword: [" & String.Join(" ", line_Tok_Qual(j)) & "]",
                                                               lineNum:=(i + 1), line:=ControlFile_Lines(i)) Then GoTo routineExit
                            Continue For
                        End If
                    End If


                    ' check for keywords that don't require qualifiers

                    Dim ControlFile_Type_hit_0 As Boolean = (KeyAll_indx_0 = ControlFile_KeyAll_enum.e_type)
                    Dim ControlFile_DataTypes_hit_0 As Boolean = (Array.IndexOf(ControlFile_DataTypes_indx, KeyAll_indx_0) >= 0)
                    Dim ControlFile_DataTypes_hit_1 As Boolean = (Array.IndexOf(ControlFile_DataTypes_indx, KeyAll_indx_1) >= 0)

                    If ControlFile_Type_hit_0 Then  '                                   chk if keyword 'type:' was specified
                        If (ControlFile_Type_hit_0 And ControlFile_DataTypes_hit_1) Then
                            fctrl(fctrl_indx).FieldDataType = KeyAll_indx_1
                            fctrl(fctrl_indx).FieldDataType_str = ControlFile_KeyAll_str(fctrl(fctrl_indx).FieldDataType)
                            Continue For
                        Else
                            If ControlFile_func_Array_Parse_Err_Prompt(errNum:=-160,
                                                                   errMsg:="Unrecognized DataType: [" & String.Join(" ", line_Tok_Qual(j)) & "]",
                                                                   lineNum:=(i + 1), line:=ControlFile_Lines(i)) Then GoTo routineExit
                            Continue For
                        End If
                    End If

                    If ControlFile_DataTypes_hit_0 Then  '                              chk if keyword data type: was specified by itself
                        fctrl(fctrl_indx).FieldDataType = KeyAll_indx_0
                        fctrl(fctrl_indx).FieldDataType_str = ControlFile_KeyAll_str(fctrl(fctrl_indx).FieldDataType)
                        Continue For
                    End If

                    ' check for keywords that do require qualifiers

                    If (line_Tok_Qual(j).GetUpperBound(0)) < 1 Then '                   enclosed in [brackets] with no qualifier

                        ' check singletons and those that have optional True/False qualifiers

                        If KeyAll_indx_0 = ControlFile_KeyAll_enum.e_list_begin Then in_List = True : Continue For
                        If KeyAll_indx_0 = ControlFile_KeyAll_enum.e_list_end Then
                            in_List = False
                            field_Order_on = False
                            Continue For
                        End If

                        If KeyAll_indx_0 = ControlFile_KeyAll_enum.e_sticky Then fctrl(fctrl_indx).Sticky = True : Continue For

                        If KeyAll_indx_0 = ControlFile_KeyAll_enum.e_required Then fctrl(fctrl_indx).Required = True : Continue For

                        If KeyAll_indx_0 = ControlFile_KeyAll_enum.e_date_reset_time_only Then fctrl(fctrl_indx).Date_ResetTimeOnly = True : Continue For


                        If ControlFile_func_Array_Parse_Err_Prompt(errNum:=-170,
                                                               errMsg:="Keyword requires qualifier: [" & String.Join(" ", line_Tok_Qual(j)) & "]",
                                                               lineNum:=(i + 1), line:=ControlFile_Lines(i)) Then GoTo routineExit
                        Continue For
                    End If


                    Dim numeric As Boolean = IsNumeric(line_Tok_Qual(j)(1))

                    Dim trueFalse As Integer = Array.IndexOf(ControlFile_TrueFalse_str, line_Tok_Qual(j)(1).ToLower)


                    Select Case KeyAll_indx_0


                        Case ControlFile_KeyAll_enum.e_column
                            fctrl(fctrl_indx).FieldColumnName = line_Tok_Qual(j)(1)

                        Case ControlFile_KeyAll_enum.e_sticky
                            If trueFalse >= 0 Then
                                fctrl(fctrl_indx).Sticky = (line_Tok_Qual(j)(1).ToLower = ControlFile_TrueFalse_str(ControlFile_TrueFalse_enum.e_true))
                            Else
                                If ControlFile_func_Array_Parse_Err_Prompt(errNum:=-181,
                                                                       errMsg:="Keyword requires True/False qualifier: [" & String.Join(" ", line_Tok_Qual(j)) & "]",
                                                                       lineNum:=(i + 1), line:=ControlFile_Lines(i)) Then GoTo routineExit
                                Continue For
                            End If

                        Case ControlFile_KeyAll_enum.e_required
                            If trueFalse >= 0 Then
                                fctrl(fctrl_indx).Required = (line_Tok_Qual(j)(1).ToLower = ControlFile_TrueFalse_str(ControlFile_TrueFalse_enum.e_true))
                            Else
                                If ControlFile_func_Array_Parse_Err_Prompt(errNum:=-182,
                                                                       errMsg:="Keyword requires True/False qualifier: [" & String.Join(" ", line_Tok_Qual(j)) & "]",
                                                                       lineNum:=(i + 1), line:=ControlFile_Lines(i)) Then GoTo routineExit
                                Continue For
                            End If

                        Case ControlFile_KeyAll_enum.e_min
                            fctrl(fctrl_indx).Min_SpecifiedInCtrlFile = True
                            fctrl(fctrl_indx).Min_str = ""
                            For k = 1 To line_Tok_Qual(j).GetUpperBound(0)
                                fctrl(fctrl_indx).Min_str += line_Tok_Qual(j)(k) & " "
                            Next
                            fctrl(fctrl_indx).Min_str = fctrl(fctrl_indx).Min_str.Trim
                            fctrl(fctrl_indx).MinDate_quotidian = Array.IndexOf(ControlFile_DateRelative_quotidian_str, fctrl(fctrl_indx).Min_str.ToLower)
                            If fctrl(fctrl_indx).MinDate_quotidian > 0 Then
                                fctrl(fctrl_indx).MinDate_quotidian_date = quotidian_date(fctrl(fctrl_indx).MinDate_quotidian)
                            End If

                        Case ControlFile_KeyAll_enum.e_max
                            fctrl(fctrl_indx).Max_SpecifiedInCtrlFile = True
                            fctrl(fctrl_indx).Max_str = ""
                            For k = 1 To line_Tok_Qual(j).GetUpperBound(0)
                                fctrl(fctrl_indx).Max_str += line_Tok_Qual(j)(k) & " "
                            Next
                            fctrl(fctrl_indx).Max_str = fctrl(fctrl_indx).Max_str.Trim
                            fctrl(fctrl_indx).MaxDate_quotidian = Array.IndexOf(ControlFile_DateRelative_quotidian_str, fctrl(fctrl_indx).Max_str.ToLower)
                            If fctrl(fctrl_indx).MaxDate_quotidian > 0 Then
                                fctrl(fctrl_indx).MaxDate_quotidian_date = quotidian_date(fctrl(fctrl_indx).MaxDate_quotidian, max:=True)
                            End If

                        Case ControlFile_KeyAll_enum.e_min_len
                            If numeric Then
                                fctrl(fctrl_indx).ChkCharLenMin = True
                                fctrl(fctrl_indx).MinCharLen = CInt(line_Tok_Qual(j)(1))
                                fctrl(fctrl_indx).MinCharLen_SpecifiedInCtrlFile = True
                            Else
                                If ControlFile_func_Array_Parse_Err_Prompt(errNum:=-185,
                                                              errMsg:="Keyword requires numeric qualifier: [" & String.Join(" ", line_Tok_Qual(j)) & "]",
                                                              lineNum:=(i + 1), line:=ControlFile_Lines(i)) Then GoTo routineExit
                                Continue For
                            End If

                        Case ControlFile_KeyAll_enum.e_max_len
                            If numeric Then
                                fctrl(fctrl_indx).ChkCharLenMax = True
                                fctrl(fctrl_indx).MaxCharLen = CInt(line_Tok_Qual(j)(1))
                                fctrl(fctrl_indx).MaxCharLen_SpecifiedInCtrlFile = True
                            Else
                                If ControlFile_func_Array_Parse_Err_Prompt(errNum:=-186,
                                                                       errMsg:="Keyword requires numeric qualifier: [" & String.Join(" ", line_Tok_Qual(j)) & "]",
                                                                       lineNum:=(i + 1), line:=ControlFile_Lines(i)) Then GoTo routineExit
                                Continue For
                            End If

                        Case ControlFile_KeyAll_enum.e_default
                            fctrl(fctrl_indx).Default_SpecifiedInCtrlFile = True
                            fctrl(fctrl_indx).Default_Str = ""
                            For k = 1 To line_Tok_Qual(j).GetUpperBound(0)
                                fctrl(fctrl_indx).Default_Str += line_Tok_Qual(j)(k) & " "
                            Next
                            fctrl(fctrl_indx).Default_Str = fctrl(fctrl_indx).Default_Str.Trim
                            fctrl(fctrl_indx).Default_Date_quotidian = Array.IndexOf(ControlFile_DateRelative_quotidian_str, fctrl(fctrl_indx).Default_Str.ToLower)
                            If fctrl(fctrl_indx).Default_Date_quotidian > 0 Then
                                fctrl(fctrl_indx).Default_Date_quotidian_date = quotidian_date(fctrl(fctrl_indx).Default_Date_quotidian, default_add_one_sec:=True)
                                fctrl(fctrl_indx).Default_Date = fctrl(fctrl_indx).Default_Date_quotidian_date
                            End If

                        Case Else
                            'Case ControlFile_KeyWords_enum.e_type
                            'Case ControlFile_KeyWords_enum.e_list_begin
                            'Case ControlFile_KeyWords_enum.e_list_end


                            If ControlFile_func_Array_Parse_Err_Prompt(errNum:=-100,
                                                                   errMsg:="Err: Program should not get here: 'ControlFile_KeyWords_indx case else'",
                                                                   lineNum:=(i + 1), line:=ControlFile_Lines(i)) Then GoTo routineExit

                    End Select



                Next ' line_Tok_Qual


            Loop Until True ' in_List


        Next ' ctrlFile_Line_cnt_indx --- process all control file lines


        ControlFile_Lines = Nothing '   done processing so free up ram


        'For i = 0 To fctrl.GetUpperBound(0)
        '    fctrl_CtrlNames(i) = fctrl(i).CtrlName
        'Next


        '
        '                                                                       fill-in fctrl 'rest of the story' now that all lines have been processed
        '

        For i = 0 To fctrl.GetUpperBound(0)

            fctrl(i).Ctrl.BackColor = BackColor_Input_default '                                             set all input fields to default background color


            If fctrl(i).Required Then
                fctrl(i).EmptyOK = False '                                                                  empty field not allowed
            Else
                fctrl(i).EmptyOK = True '                                                                   empty field allowed
            End If


            '                                                                                               set the fields to be cleared with New Sample / Specimen
            If Array.IndexOf(fdef_BasicStructure_indx, i) >= 0 Then
                fctrl(i).ok_to_Clear = False
            Else
                If fctrl(i).Sticky = False Then
                    fctrl(i).ok_to_Clear = True
                Else
                    fctrl(i).ok_to_Clear = False
                End If
            End If


            If fctrl(i).FieldName = "" Then
                fctrl(i).FieldName = fctrl(i).CtrlTag.Replace("field_", "") '                               not found in control file - set default
            End If


            If fctrl(i).FieldDataType < 0 Then fctrl(i).FieldDataType = ControlFile_KeyAll_enum.e_character '  not set in control file - default data type is string
            fctrl(i).FieldDataType_str = ControlFile_KeyAll_str(fctrl(i).FieldDataType)


            '
            '                                                                                               check date field & check numeric field
            '
            If ((fctrl(i).FieldDataType = ControlFile_KeyAll_enum.e_date) Or (fctrl(i).CtrlType = sys_ctrl_types_enum.e_DateTimePicker) Or (fctrl(i).CtrlType = sys_ctrl_types_enum.e_c_dasa_DateTimePicker)) Then
                fctrl(i).FieldIsDate = True
                fctrl(i).FieldDataType = ControlFile_KeyAll_enum.e_date
                fctrl(i).FieldDataType_str = ControlFile_KeyAll_str(fctrl(i).FieldDataType)

            ElseIf ((fctrl(i).FieldDataType = ControlFile_KeyAll_enum.e_decimal) Or (fctrl(i).FieldDataType = ControlFile_KeyAll_enum.e_integer)) Then
                fctrl(i).FieldIsNumeric = True
            End If


            '
            '                                                                                               check/set min/max 
            '
            If fctrl(i).Min_str.Length > 0 Then
                fctrl(i).ChkMinimum = True

                If fctrl(i).FieldIsNumeric Then
                    Try
                        fctrl(i).MinValue = CDbl(fctrl(i).Min_str)
                    Catch ex As Exception
                        If ControlFile_func_Array_Parse_Err_Prompt(errNum:=-211, errMsg:="Err: Field: " & fctrl(i).FieldName & " Unable to set Min: ->" & fctrl(i).Min_str & "<-") Then GoTo routineExit
                    End Try
                End If

                If fctrl(i).FieldIsDate Then
                    Try
                        If fctrl(i).MinDate_quotidian > 0 Then
                            fctrl(i).MinDate_quotidian_date = quotidian_date(fctrl(i).MinDate_quotidian)
                            fctrl(i).MinDate = fctrl(i).MinDate_quotidian_date
                        Else
                            fctrl(i).MinDate = Date.Parse(fctrl(i).Min_str)
                        End If
                    Catch ex As Exception
                        If ControlFile_func_Array_Parse_Err_Prompt(errNum:=-212, errMsg:="Err: Field: " & fctrl(i).FieldName & " Unable to set Min: ->" & fctrl(i).Min_str & "<-") Then GoTo routineExit
                    End Try
                End If
            End If


            If fctrl(i).Max_str.Length > 0 Then
                fctrl(i).ChkMaximum = True

                If fctrl(i).FieldIsNumeric Then
                    Try
                        fctrl(i).MaxValue = CDbl(fctrl(i).Max_str)
                    Catch ex As Exception
                        If ControlFile_func_Array_Parse_Err_Prompt(errNum:=-214, errMsg:="Err: Field: " & fctrl(i).FieldName & " Unable to set Max: ->" & fctrl(i).Max_str & "<-") Then GoTo routineExit
                    End Try
                End If

                If fctrl(i).FieldIsDate Then
                    Try
                        If fctrl(i).MaxDate_quotidian > 0 Then
                            fctrl(i).MaxDate_quotidian_date = quotidian_date(fctrl(i).MaxDate_quotidian, max:=True)
                            fctrl(i).MaxDate = fctrl(i).MaxDate_quotidian_date
                        Else
                            fctrl(i).MaxDate = Date.Parse(fctrl(i).Max_str)
                        End If

                    Catch ex As Exception
                        If ControlFile_func_Array_Parse_Err_Prompt(errNum:=-215, errMsg:="Err: Field: " & fctrl(i).FieldName & " Unable to set Max: ->" & fctrl(i).Max_str & "<-") Then GoTo routineExit
                    End Try
                End If
            End If


            '
            '                                                                                               comboBox (pull down list)
            '
            If ((fctrl(i).CtrlType = sys_ctrl_types_enum.e_ComboBox) Or (fctrl(i).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox)) Then


                Dim combo_Items_cnt_indx As Integer = -1
                If (fctrl(i).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox) Then
                    combo_Items_cnt_indx = fctrl(i).ctl_ComboBox_dasa.Items.Count - 1
                Else
                    combo_Items_cnt_indx = fctrl(i).ctl_ComboBox.Items.Count - 1
                End If

                Dim combo_items_tmp_A() As String = Nothing

                If combo_Items_cnt_indx >= 0 Then
                    ReDim combo_items_tmp_A(combo_Items_cnt_indx)

                    If (fctrl(i).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox) Then
                        For j = 0 To combo_Items_cnt_indx
                            combo_items_tmp_A(j) = fctrl(i).ctl_ComboBox_dasa.Items(j).ToString
                        Next
                    Else
                        For j = 0 To combo_Items_cnt_indx
                            combo_items_tmp_A(j) = fctrl(i).ctl_ComboBox.Items(j).ToString
                        Next
                    End If

                Else
                    ReDim combo_items_tmp_A(0)
                    combo_items_tmp_A(0) = ""
                End If


                '                                                                                       remove any blank lines --- take list to a known state
                Dim non_blank_cnt_indx As Integer = -1
                Dim reduced_default_indx As Integer = fctrl(i).Default_Combo_index

                For j = 0 To combo_Items_cnt_indx
                    If combo_items_tmp_A(j).Trim.Length > 0 Then
                        non_blank_cnt_indx += 1
                    Else
                        If fctrl(i).Default_Combo_index >= 0 Then
                            If fctrl(i).Default_Combo_str.Trim.Length > 0 Then
                                If j < fctrl(i).Default_Combo_index Then
                                    reduced_default_indx -= 1
                                End If
                            End If
                        End If
                    End If
                Next

                Dim non_blank_cnt_indx_minZero As Integer = non_blank_cnt_indx : If non_blank_cnt_indx_minZero < 0 Then non_blank_cnt_indx_minZero = 0

                Dim combo_items_tmp_B(non_blank_cnt_indx_minZero) As String
                Dim combo_items_tmp_B_cnt_indx As Integer = -1

                If non_blank_cnt_indx >= 0 Then
                    For j = 0 To combo_Items_cnt_indx
                        If combo_items_tmp_A(j).Trim.Length > 0 Then
                            combo_items_tmp_B_cnt_indx += 1
                            combo_items_tmp_B(combo_items_tmp_B_cnt_indx) = combo_items_tmp_A(j).TrimEnd
                        End If
                    Next
                Else
                    combo_items_tmp_B_cnt_indx = 0
                    combo_items_tmp_B(0) = ""
                End If

                ReDim combo_items_tmp_A(combo_items_tmp_B.GetUpperBound(0))

                combo_items_tmp_B.CopyTo(combo_items_tmp_A, 0)


                '                                                                                       if field not required add blank line at top of combo
                If True Then 'fctrl(i).Required = False Then

                    If combo_items_tmp_B(0).Trim.Length > 0 Then

                        ReDim combo_items_tmp_A(combo_items_tmp_B.GetUpperBound(0) + 1)
                        combo_items_tmp_A(0) = ""

                        For j = 0 To combo_items_tmp_B.GetUpperBound(0)
                            combo_items_tmp_A(j + 1) = combo_items_tmp_B(j)
                        Next

                    End If

                End If


                If fctrl(i).Default_SpecifiedInCtrlFile Then
                    fctrl(i).Default_Str = fctrl(i).Default_Combo_str
                    If False Then 'fctrl(i).Required Then
                        fctrl(i).Default_Combo_index = reduced_default_indx
                    Else
                        fctrl(i).Default_Combo_index = reduced_default_indx + 1
                    End If
                    If fctrl(i).Default_Combo_str.Trim.Length = 0 Then fctrl(i).Default_Combo_index = 0 ' blank line always at top
                End If



                If (fctrl(i).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox) Then
                    fctrl(i).ctl_ComboBox_dasa.Items.Clear()

                    For j = 0 To combo_items_tmp_A.GetUpperBound(0)
                        fctrl(i).ctl_ComboBox_dasa.Items.Add(combo_items_tmp_A(j))
                    Next

                    combo_Items_cnt_indx = (fctrl(i).ctl_ComboBox_dasa.Items.Count - 1)
                Else
                    fctrl(i).ctl_ComboBox.Items.Clear()

                    For j = 0 To combo_items_tmp_A.GetUpperBound(0)
                        fctrl(i).ctl_ComboBox.Items.Add(combo_items_tmp_A(j))
                    Next

                    combo_Items_cnt_indx = (fctrl(i).ctl_ComboBox.Items.Count - 1)
                End If


                If combo_Items_cnt_indx < 0 Then
                    If ControlFile_func_Array_Parse_Err_Prompt(errNum:=-217, errMsg:="Err: Field: " & fctrl(i).FieldName & " No pull down list in Control File.") Then GoTo routineExit
                Else

                    ReDim fctrl(i).Combo_Items(combo_Items_cnt_indx)
                    ReDim fctrl(i).Combo_codes(combo_Items_cnt_indx)
                    ReDim fctrl(i).Combo_descrips(combo_Items_cnt_indx)


                    If (fctrl(i).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox) Then
                        For k = 0 To combo_Items_cnt_indx

                            If fctrl(i).Required Then
                                If IsNothing(fctrl(i).ctl_ComboBox_dasa.Items(k)) Then
                                    fctrl(i).EmptyOK = True
                                ElseIf fctrl(i).ctl_ComboBox_dasa.Items(k).ToString.Trim.Length <= 0 Then
                                    fctrl(i).EmptyOK = True
                                End If
                            End If

                            fctrl(i).Combo_Items(k) = fctrl(i).ctl_ComboBox_dasa.Items(k).ToString

                            ' Dim combo_split() As String = fctrl(i).ctl_ComboBox_dasa.Items(k).ToString.Split.Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()
                            Dim combo_split() As String = fctrl(i).ctl_ComboBox_dasa.Items(k).ToString.Split(New String() {}, StringSplitOptions.RemoveEmptyEntries)

                            If IsNothing(combo_split) Then
                                fctrl(i).Combo_codes(k) = ""
                                fctrl(i).Combo_descrips(k) = ""
                            Else

                                If combo_split.GetUpperBound(0) >= 0 Then
                                    fctrl(i).Combo_codes(k) = combo_split(0)
                                Else
                                    fctrl(i).Combo_codes(k) = ""
                                End If

                                If combo_split.GetUpperBound(0) >= 1 Then
                                    Dim tmp As String = combo_split(1)
                                    For l = 2 To combo_split.GetUpperBound(0) : tmp += " " & combo_split(l) : Next
                                    Dim left_Parenthesis As Integer = tmp.IndexOf("(") : If left_Parenthesis = 0 Then tmp = Mid(tmp, 2)
                                    Dim right_Parenthesis As Integer = tmp.IndexOf(")") : If right_Parenthesis = tmp.Length - 1 Then tmp = Mid(tmp, 1, tmp.Length - 1)
                                    fctrl(i).Combo_descrips(k) = tmp.Trim
                                Else
                                    fctrl(i).Combo_descrips(k) = ""
                                End If
                            End If
                        Next
                    Else
                        For k = 0 To combo_Items_cnt_indx

                            If fctrl(i).Required Then
                                If IsNothing(fctrl(i).ctl_ComboBox.Items(k)) Then
                                    fctrl(i).EmptyOK = True
                                ElseIf fctrl(i).ctl_ComboBox.Items(k).ToString.Trim.Length <= 0 Then
                                    fctrl(i).EmptyOK = True
                                End If
                            End If

                            fctrl(i).Combo_Items(k) = fctrl(i).ctl_ComboBox.Items(k).ToString

                            ' Dim combo_split() As String = fctrl(i).ctl_ComboBox.Items(k).ToString.Split.Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()
                            Dim combo_split() As String = fctrl(i).ctl_ComboBox.Items(k).ToString.Split(New String() {}, StringSplitOptions.RemoveEmptyEntries)

                            If IsNothing(combo_split) Then
                                fctrl(i).Combo_codes(k) = ""
                                fctrl(i).Combo_descrips(k) = ""
                            Else

                                If combo_split.GetUpperBound(0) >= 0 Then
                                    fctrl(i).Combo_codes(k) = combo_split(0)
                                Else
                                    fctrl(i).Combo_codes(k) = ""
                                End If

                                If combo_split.GetUpperBound(0) >= 1 Then
                                    Dim tmp As String = combo_split(1)
                                    For l = 2 To combo_split.GetUpperBound(0) : tmp += " " & combo_split(l) : Next
                                    Dim left_Parenthesis As Integer = tmp.IndexOf("(") : If left_Parenthesis = 0 Then tmp = Mid(tmp, 2)
                                    Dim right_Parenthesis As Integer = tmp.IndexOf(")") : If right_Parenthesis = tmp.Length - 1 Then tmp = Mid(tmp, 1, tmp.Length - 1)
                                    fctrl(i).Combo_descrips(k) = tmp.Trim
                                Else
                                    fctrl(i).Combo_descrips(k) = ""
                                End If
                            End If
                        Next

                    End If

                End If

            End If

            If fctrl(i).Default_Str.Length > 0 Then
                fctrl(i).Default_SpecifiedInCtrlFile = True
                If fctrl(i).FieldIsDate Then
                    fctrl(i).Default_Date_quotidian = Array.IndexOf(ControlFile_DateRelative_quotidian_str, fctrl(i).Default_Str.ToLower)
                    If fctrl(i).Default_Date_quotidian > 0 Then
                        fctrl(i).Default_Date = quotidian_date(fctrl(i).Default_Date_quotidian)
                        fctrl(i).Default_Date_quotidian_date = quotidian_date(fctrl(i).Default_Date_quotidian, default_add_one_sec:=True)
                        fctrl(i).Default_Date = fctrl(i).Default_Date_quotidian_date
                    Else
                        Try
                            fctrl(i).Default_Date = Date.Parse(fctrl(i).Default_Str)
                        Catch ex As Exception
                            If ControlFile_func_Array_Parse_Err_Prompt(errNum:=-215, errMsg:="Err: Field: " & fctrl(i).FieldName & " Unable to set Default Date: ->" & fctrl(i).Default_Str & "<-") Then GoTo routineExit
                        End Try
                    End If

                ElseIf fctrl(i).FieldIsNumeric Then
                    Try
                        fctrl(i).Default_Number = CDbl(fctrl(i).Default_Str)
                    Catch ex As Exception
                        If ControlFile_func_Array_Parse_Err_Prompt(errNum:=-216, errMsg:="Err: Field: " & fctrl(i).FieldName & " Unable to set Default Numeric value: ->" & fctrl(i).Default_Str & "<-") Then GoTo routineExit
                    End Try

                End If

            End If



            '
            '                                                                                               do numeric textBox control replacements
            '                                                                                                   (filter all but numeric entry from keyboard)
            If fctrl(i).FieldIsNumeric Then

                If fctrl(i).CtrlType = sys_ctrl_types_enum.e_TextBox Then

                    Dim narrowToInteger As Boolean = False
                    If fctrl(i).FieldDataType = ControlFile_KeyAll_enum.e_integer Then narrowToInteger = True

                    fctrl(i).Ctrl = dasa_NumericTextBox_pool.Add(fctrl(i).ctl_TextBox, narrowToInteger:=narrowToInteger)

                    fctrl(i).ctl_TextBox = DirectCast(fctrl(i).Ctrl, TextBox)

                    'If narrowToInteger Then
                    '    fctrl(i).ctl_Textbox_dasa_Integer = DirectCast(fctrl(i).Ctrl, c_dasa_NumericTextBox_Integer)
                    'Else
                    '    fctrl(i).ctl_Textbox_dasa_Decimal = DirectCast(fctrl(i).Ctrl, c_dasa_NumericTextBox_Decimal)
                    'End If

                    fctrl(i).CtrlName = fctrl(i).Ctrl.Name
                End If
            End If



            '                       Build Top & Bottom lines for field display bounds (middle line filled in dynamically during user input)
            '
            '                                                                                               build Top line of 'Display Bounds' {Sample / Specimen}
            fctrl(i).field_DisplayBounds_TopLine = fctrl(i).FieldName

            If (fctrl(i).Sticky Or fctrl(i).Required) Then

                Dim tmpReqSticky_str As String = ""

                If fctrl(i).Sticky Then tmpReqSticky_str += "   [sticky]"

                If fctrl(i).Required Then tmpReqSticky_str += "   [required]"

                Dim tmpDisplayFont As System.Drawing.Font = global_displayBounds_Sample_richtextbox.Font

                Dim tmpDisplayLabelWidth As Integer = global_displayBounds_Sample_richtextbox.Width - 15

                Dim tmpStr As String = ""

                For j = 0 To 1000 '                                                                         right justify sticky/required by inserting space characters
                    tmpStr = fctrl(i).FieldName & Space(j) & tmpReqSticky_str & Space(3)

                    If TextRenderer.MeasureText(tmpStr, tmpDisplayFont).Width >= tmpDisplayLabelWidth Then
                        fctrl(i).field_DisplayBounds_TopLine = fctrl(i).FieldName & Space(j) & tmpReqSticky_str
                        Exit For
                    End If
                Next

            End If


            '                                                                                               build Bottom line of 'Display Bounds' {Sample / Specimen}
            fctrl(i).field_DisplayBounds_BottomLine = ""

            If fctrl(i).FieldIsNumeric Then
                fctrl(i).field_DisplayBounds_BottomLine += " [" & fctrl(i).FieldDataType_str & "]"
            End If

            If fctrl(i).Min_str.Length > 0 Then
                If fctrl(i).field_DisplayBounds_BottomLine.Length > 0 Then fctrl(i).field_DisplayBounds_BottomLine += "   "
                fctrl(i).field_DisplayBounds_BottomLine += "[min: " & fctrl(i).Min_str & "]"
            End If

            If fctrl(i).Max_str.Length > 0 Then
                If fctrl(i).field_DisplayBounds_BottomLine.Length > 0 Then fctrl(i).field_DisplayBounds_BottomLine += "   "
                fctrl(i).field_DisplayBounds_BottomLine += "[max: " & fctrl(i).Max_str & "]"
            End If

            If fctrl(i).ChkCharLenMin Then
                If fctrl(i).field_DisplayBounds_BottomLine.Length > 0 Then fctrl(i).field_DisplayBounds_BottomLine += "   "
                fctrl(i).field_DisplayBounds_BottomLine += "[minCharLength: " & fctrl(i).MinCharLen.ToString & "]"
            End If

            If fctrl(i).ChkCharLenMax Then
                If fctrl(i).field_DisplayBounds_BottomLine.Length > 0 Then fctrl(i).field_DisplayBounds_BottomLine += "   "
                fctrl(i).field_DisplayBounds_BottomLine += "[maxCharLength: " & fctrl(i).MaxCharLen.ToString & "]"
            End If

            If fctrl(i).Default_Combo_str.Length > 0 Then
                If fctrl(i).field_DisplayBounds_BottomLine.Length > 0 Then fctrl(i).field_DisplayBounds_BottomLine += "   "
                fctrl(i).field_DisplayBounds_BottomLine += " [default: " & fctrl(i).Default_Combo_str & "]"

            ElseIf fctrl(i).Default_Str.Length > 0 Then
                If fctrl(i).field_DisplayBounds_BottomLine.Length > 0 Then fctrl(i).field_DisplayBounds_BottomLine += "   "
                fctrl(i).field_DisplayBounds_BottomLine += " [default: " & fctrl(i).Default_Str & "]"
            End If


            '                                                                                               build control name lookup for array.indexof searches
            fctrl_CtrlNames(i) = fctrl(i).CtrlName

        Next


        fctrl_add_handlers() '                                                                              keyboard preview, etc


        '
        '                                                                                                   if any mistakes - display Error msg
        '
        If ErrFoundInControlFile Then
            MsgBox("Control File Errors prevent Data Input" & vbNewLine & vbNewLine & "Correct Errors and Select Control File again from System Tab")
        End If



        '                                                                       init others


        If ControlFile_func_Array_Parse_first_call Then

        End If


        ' Dim field_order_index As Integer = -1

        For i = 0 To fctrl.GetUpperBound(0)
            If fctrl(i).FieldName.ToUpper = "FIELD_ORDER" Then
                field_order_index = i
                Exit For
            End If
        Next

        If field_order_index >= 0 Then

            Dim restart As Boolean = False

            If Not (IsNothing(field_order_current)) Then
                If Not (IsNothing(field_order_current(0))) Then

                    If field_order_current.GetUpperBound(0) <> fctrl(field_order_index).Combo_codes.GetUpperBound(0) Then
                        restart = True
                    Else
                        For j = 0 To fctrl(field_order_index).Combo_codes.GetUpperBound(0)
                            If field_order_current(j) <> fctrl(field_order_index).Combo_codes(j) Then
                                restart = True
                            End If
                        Next
                    End If
                    If restart Then
                        startup_with_process(project_str)
                    End If
                End If
            End If

            Try
                ReDim field_order_current(fctrl(field_order_index).Combo_codes.GetUpperBound(0))
            Catch ex As Exception
            End Try

            Try
                For i = 0 To fctrl.GetUpperBound(0)
                    If fctrl(i).FieldName.ToUpper = "FIELD_ORDER" Then
                        ReDim fdef_ord_str(fctrl(i).Combo_codes.GetUpperBound(0))
                        For j = 0 To fctrl(i).Combo_codes.GetUpperBound(0)
                            fdef_ord_str(j) = fctrl(i).Combo_codes(j)
                        Next
                        Dim fctrl_col_names_ucase(fctrl.GetUpperBound(0)) As String
                        For j = 0 To fctrl_col_names_ucase.GetUpperBound(0)
                            fctrl_col_names_ucase(j) = fctrl(j).FieldColumnName.ToUpper
                        Next
                        Field_Order(fdef_ord_str, fctrl_col_names_ucase)
                    End If
                Next

                ReDim fdef_ord2(fdef_ord.GetUpperBound(0))
                For i = 0 To fdef_ord2.GetUpperBound(0)
                    fdef_ord2(i) = fdef_ord(i)
                Next
                fdef_ord2_upperbound0 = fdef_ord2.GetUpperBound(0)

            Catch ex As Exception
                Try
                    fdef_ord2_upperbound0 = fdef_ord2.GetUpperBound(0)
                Catch ex2 As Exception
                    fdef_ord2_upperbound0 = -1
                End Try
            End Try


        End If


        set_GUI_Defaults_and_Inits()

        ControlFile_func_Array_Parse_first_call = False

routineExit:

        ControlFile_Active = True

        Sys_Files_Create_Control_File_button.Visible = False

        NFC_button_Add_NFC_to_Combo_If_Necess()

        speciesCnt_fctrl()

        VIE_fctrl()

        relationship_fctrl()

        CommonTailored_fctrl()

        clear()

        History_Tolerance_Days = 3
        History_Tolerance_Length_Shrink = 3
        History_Tolerance_Length_Grow = 3
        History_Tolerance_Weight_Shrink = 3
        History_Tolerance_Weight_Grow = 3


        If Not (IsNothing(rctrl(rdef_enum.field_History_Tolerance).Combo_Items)) Then
            If rctrl(rdef_enum.field_History_Tolerance).Combo_Items.GetUpperBound(0) >= 0 Then
                For i = 0 To rctrl(rdef_enum.field_History_Tolerance).Combo_Items.GetUpperBound(0)
                    If Not (IsNothing(rctrl(rdef_enum.field_History_Tolerance).Combo_Items(i).Trim)) Then

                        Dim line As String = rctrl(rdef_enum.field_History_Tolerance).Combo_Items(i).Trim

                        If line.Trim.Length > 0 Then

                            Do While line.IndexOf("  ") >= 0
                                line = line.Replace("  ", " ")
                            Loop

                            Dim tokens() = Split(line)
                            Dim chk As String = tokens(0).Trim.ToLower
                            Dim chk_val As Integer = 3
                            Dim chk_val_sng As Single = 3

                            If tokens.GetUpperBound(0) > 0 Then
                                If IsNumeric(tokens(1).Trim) Then
                                    chk_val = CInt(tokens(1).Trim)
                                    chk_val_sng = CSng(tokens(1).Trim)
                                Else
                                    MsgBox("Control file error in field_History_Tolerance group {NonNumeric Value} on line:" &
                                       vbNewLine & "->" & line & "<-")
                                End If
                            End If
                            If chk = "days" Then
                                History_Tolerance_Days = chk_val
                            ElseIf chk = "length_shrink" Then
                                History_Tolerance_Length_Shrink = chk_val
                            ElseIf chk = "length_grow" Then
                                History_Tolerance_Length_Grow = chk_val
                            ElseIf chk = "weight_shrink" Then
                                History_Tolerance_Weight_Shrink = chk_val_sng
                            ElseIf chk = "weight_grow" Then
                                History_Tolerance_Weight_Grow = chk_val_sng
                            Else
                                MsgBox("Control file error in field_History_Tolerance group {Unrecognized Tolerance Type/Name} on line:" &
                                           vbNewLine & "->" & line & "<-")
                            End If
                        End If
                    End If
                Next
            End If
        End If

    End Sub

    Dim History_Tolerance_Days As Integer = 3
    Dim History_Tolerance_Length_Shrink As Integer = 3
    Dim History_Tolerance_Length_Grow As Integer = 3
    Dim History_Tolerance_Weight_Shrink As Single = 3
    Dim History_Tolerance_Weight_Grow As Single = 3

#End Region '                                                          Control_File_Array_Parse  - read and set up program based on control file


#Region "Set GUI Defaults and Inits" '                                              Set GUI Defaults and Inits

    Private Sub set_GUI_Defaults_and_Inits()

        set_First_Defaults_Discovered_Fields()

        CommonTailored_set_GUI_Defaults_and_Inits()

        BuildFileHeader()

        Review_Init() ' setup defined columns (fields) in Review_DataGridView

        ' Review_DataGridView_Fill()

        clear() ' inits Sample, Specimen, VIE

    End Sub

#End Region '                                                        Set GUI  Defaults and Inits


#End Region '                                                     Init_Control_File


#Region "BuildFileHeader" '                                             BuildFileHeader

    Dim BuildFileHeader_first_call As Boolean = True

    Public Sub BuildFileHeader() 'determine output file header line from fdef_enum & fdef_str & control file


        DataFileHeader = ""


        Dim first_column As Boolean = True

        Dim i As Integer = 0

        For i = 0 To fctrl.GetUpperBound(0)

            If fctrl(i).FieldColumnName.Trim.Length <= 0 Then

                Select Case i

                    Case 0
                        fctrl(i).FieldColumnName = fdef_BasicStructure_Header_str(fdef_BasicStructure_Header_enum.e_ID)

                    Case 1
                        fctrl(i).FieldColumnName = fdef_BasicStructure_Header_str(fdef_BasicStructure_Header_enum.e_SAMPLE_ID)

                    Case 2
                        fctrl(i).FieldColumnName = fdef_BasicStructure_Header_str(fdef_BasicStructure_Header_enum.e_RECMOD)

                    Case Else

                        If fctrl(i).FieldColumnName.Trim.Length <= 0 Then fctrl(i).FieldColumnName = BuildFileHeader_Derive_FieldColumnName(i)

                End Select

            End If

            'If first_column Then
            '    first_column = False
            '    DataFileHeader += fctrl(i).FieldColumnName
            'Else
            '    DataFileHeader += vbTab & fctrl(i).FieldColumnName
            'End If
        Next

        For i = 0 To fctrl.GetUpperBound(0)
            If first_column Then
                first_column = False
                DataFileHeader += fctrl(fdef_ord2(i)).FieldColumnName
            Else
                DataFileHeader += vbTab & fctrl(fdef_ord2(i)).FieldColumnName
            End If
        Next


        output_field_cnt_indx = fctrl.GetUpperBound(0)

        Dim output_field_descrips_cnt_indx As Integer = -1

        For i = 0 To fctrl.GetUpperBound(0)
            If ((fctrl(i).CtrlType = sys_ctrl_types_enum.e_ComboBox) Or (fctrl(i).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox)) Then

                output_field_cnt_indx += 1

                fctrl(i).Combo_OutputFieldDescrip_indx = output_field_cnt_indx

                fctrl(i).Combo_Descrip_FieldColumnName = fctrl(i).FieldColumnName & "_DESC"

                DataFileHeader += vbTab & fctrl(i).Combo_Descrip_FieldColumnName

                output_field_descrips_cnt_indx += 1

                ReDim Preserve output_field_descrips_indx(output_field_descrips_cnt_indx)
                output_field_descrips_indx(output_field_descrips_cnt_indx) = i
            End If
        Next

        DataFileHeader += vbTab & "END_REC"

        BuildFileHeader_first_call = False
    End Sub



    Public Function BuildFileHeader_Derive_FieldColumnName(ByVal fctrl_indx As Integer) As String
        Dim result As String = ""

        Dim workingStr = fctrl(fctrl_indx).FieldName.Replace("field_", "")

        Dim upper_hit As Boolean = False

        For j = 0 To workingStr.Length - 1
            If Char.IsUpper(workingStr, j) Then
                If upper_hit = False Then
                    upper_hit = True
                    workingStr = workingStr.Insert(j, "_")
                End If
            Else
                upper_hit = False
            End If
        Next

        workingStr = workingStr.Trim(CChar("_"))

        Do While workingStr.IndexOf("__") >= 0
            workingStr = workingStr.Replace("__", "_")
        Loop

        result = workingStr.ToUpper

        Return result
    End Function



#End Region '                                                       BuildFileHeader


#Region "Build_Control_File" '                                          Build_Control_File


    Private Function Build_Control_File() As Boolean

        '    ' ~ field_		[list_begin]	[field_name]	[required]	[sticky]	[type]	[min]	[max]	[default]	[min_string_length 0]	[max_string_length 255]   [date_reset_time_only]
        '    '     0         1               2               3           4           5       6       7       8           9                       10                        11

        Dim result As Boolean = True

        Dim field_names(fctrl.GetUpperBound(0)) As String
        For i As Integer = 0 To fctrl.GetUpperBound(0)
            field_names(i) = fctrl(i).FieldName
        Next

        result = Build_Control_File_Array()

        result = Write_Control_File_Array()

        Return result
    End Function


    Private Function Build_Control_File_Array() As Boolean

        Dim result As Boolean = True

        If Init_Find_Input_Controls_first_call Then
            Init_Find_Input_Controls()
            BuildFileHeader()
        End If

        If BuildFileHeader_first_call Then BuildFileHeader()


        Dim i As Integer = 0 : Dim j As Integer = 0


        Dim ControlFile_Lines_cnt_indx As Integer = 8 + ((fctrl.GetUpperBound(0) - fdef_BasicStructure_indx.GetUpperBound(0)) * 5) + 8 ' blank line after each and header lines

        For i = 0 To fctrl.GetUpperBound(0)

            If ((fctrl(i).CtrlType = sys_ctrl_types_enum.e_ComboBox) Or (fctrl(i).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox)) Then
                If IsNothing(fctrl(i).Combo_Items) Then
                    ControlFile_Lines_cnt_indx += 3
                Else
                    ControlFile_Lines_cnt_indx += fctrl(i).Combo_Items.GetUpperBound(0)
                End If
            End If
        Next


        ReDim ControlFile_Lines(ControlFile_Lines_cnt_indx)

        For i = 0 To ControlFile_Lines.GetUpperBound(0)
            ControlFile_Lines(i) = ""
        Next

        ControlFile_Lines_cnt_indx = 8

        For i = 0 To 2
            Try
                If control_file_top_comment_lines(i).Length > 0 Then
                    ControlFile_Lines(i) = control_file_top_comment_lines(i)
                Else
                    ControlFile_Lines(i) = ControlFile_Comment_str
                End If
            Catch ex As Exception
                ControlFile_Lines(i) = ControlFile_Comment_str
            End Try
        Next

        ControlFile_Lines(3) = ControlFile_Comment_str & " Edited: " & Now.ToString("yyyy\-MM\-dd HH:mm")

        ControlFile_Lines(4) = ControlFile_Comment_str & " DataDir: " & DataDrive_c & "\" & DataDir_c

        Try
            Dim WhoAmI_array() As String = Split(WhoAmI_str).Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()
            ControlFile_Lines(5) = ControlFile_Comment_str & " Program: " & WhoAmI_array(0) & " " & WhoAmI_array(1) & " " & WhoAmI_array(2)
            ControlFile_Lines(6) = ControlFile_Comment_str & " ProgCompDir: " & WhoAmI_array(3)
        Catch ex As Exception
        End Try

        ControlFile_Lines(7) = ControlFile_Comment_str & " First 8 comment lines required: 1-3 user; 4-8 program"

        SYS_Fields_ControlFile_datagridview.Rows.Clear()

        For i = 0 To 6
            SYS_Fields_ControlFile_datagridview.Rows.Add(ControlFile_Lines(i))
            SYS_Fields_ControlFile_datagridview.Rows(i).HeaderCell.Value = (i + 1).ToString
        Next


        For i = 8 To ControlFile_Lines_cnt_indx
            ControlFile_Lines(i) = ""
        Next

        ' ~ field_		[list_begin]	[column]	[required]	[sticky]	[type]	[min]	[max]	[default]	[min_string_length 0]	[max_string_length 255] [date_reset_time_only]
        '     0         1               2               3           4           5       6       7       8           9                       10                      11


        Dim line_0(11) As String

        Dim line_item_cnt As Integer = 0

        For i = 0 To fctrl.GetUpperBound(0)

            If Array.IndexOf(fdef_BasicStructure_indx, i) >= 0 Then Continue For

            For j = 0 To line_0.GetUpperBound(0)
                line_0(j) = ""
            Next

            line_0(0) = fctrl(i).FieldName

            line_0(1) = "[" & ControlFile_KeyAll_str(ControlFile_KeyAll_enum.e_column) & " " & fctrl(i).FieldColumnName & "]"

            line_item_cnt = 1

            If fctrl(i).Required Then
                line_item_cnt += 1
                line_0(line_item_cnt) = "[" & ControlFile_KeyAll_str(ControlFile_KeyAll_enum.e_required) & "]"
            End If

            If fctrl(i).Sticky Then
                line_item_cnt += 1
                line_0(line_item_cnt) = "[" & ControlFile_KeyAll_str(ControlFile_KeyAll_enum.e_sticky) & "]"
            End If

            If fctrl(i).FieldDataType_str.Length > 0 Then
                If fctrl(i).FieldDataType_str <> ControlFile_KeyAll_str(ControlFile_KeyAll_enum.e_character) Then
                    line_item_cnt += 1
                    line_0(line_item_cnt) = "[" & fctrl(i).FieldDataType_str & "]"
                End If
            End If


            If fctrl(i).MinDate_quotidian > 0 Then
                line_item_cnt += 1
                line_0(line_item_cnt) = "[" & ControlFile_KeyAll_str(ControlFile_KeyAll_enum.e_min) & " " & ControlFile_DateRelative_quotidian_str(fctrl(i).MinDate_quotidian) & "]"
            ElseIf fctrl(i).Min_str.Length > 0 Then
                line_item_cnt += 1
                line_0(line_item_cnt) = "[" & ControlFile_KeyAll_str(ControlFile_KeyAll_enum.e_min) & " " & fctrl(i).Min_str & "]"
            End If


            If fctrl(i).MaxDate_quotidian > 0 Then
                line_item_cnt += 1
                line_0(line_item_cnt) = "[" & ControlFile_KeyAll_str(ControlFile_KeyAll_enum.e_max) & " " & ControlFile_DateRelative_quotidian_str(fctrl(i).MaxDate_quotidian) & "]"
            ElseIf fctrl(i).Max_str.Length > 0 Then
                line_item_cnt += 1
                line_0(line_item_cnt) = "[" & ControlFile_KeyAll_str(ControlFile_KeyAll_enum.e_max) & " " & fctrl(i).Max_str & "]"
            End If

            If (Not ((fctrl(i).CtrlType = sys_ctrl_types_enum.e_ComboBox) Or (fctrl(i).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox))) Then

                If fctrl(i).Default_SpecifiedInCtrlFile Then
                    line_item_cnt += 1
                    line_0(line_item_cnt) = "[" & ControlFile_KeyAll_str(ControlFile_KeyAll_enum.e_default) & " " & fctrl(i).Default_Str & "]"
                End If

                If fctrl(i).MinCharLen_SpecifiedInCtrlFile Then
                    line_item_cnt += 1
                    line_0(line_item_cnt) = "[" & ControlFile_KeyAll_str(ControlFile_KeyAll_enum.e_min_len) & " " & fctrl(i).MinCharLen.ToString & "]"
                End If


                If fctrl(i).MaxCharLen_SpecifiedInCtrlFile Then
                    line_item_cnt += 1
                    line_0(line_item_cnt) = "[" & ControlFile_KeyAll_str(ControlFile_KeyAll_enum.e_max_len) & " " & fctrl(i).MaxCharLen.ToString & "]"
                End If


                If fctrl(i).Date_ResetTimeOnly Then
                    line_item_cnt += 1
                    line_0(line_item_cnt) = "[" & ControlFile_KeyAll_str(ControlFile_KeyAll_enum.e_date_reset_time_only) & "]"
                End If

            End If


            ControlFile_Lines_cnt_indx += 1

            ControlFile_Lines(ControlFile_Lines_cnt_indx) = ""

            Dim last_used_element As Integer = line_0.GetUpperBound(0)

            For j = last_used_element To 0 Step -1
                If line_0(j).Trim.Length > 0 Then
                    last_used_element = j
                    Exit For
                End If
            Next

            For j = 0 To last_used_element

                ControlFile_Lines(ControlFile_Lines_cnt_indx) += line_0(j)

                If j < last_used_element Then
                    ControlFile_Lines(ControlFile_Lines_cnt_indx) += vbTab
                End If

            Next
            ControlFile_Lines(ControlFile_Lines_cnt_indx) = ControlFile_Lines(ControlFile_Lines_cnt_indx).TrimEnd


            If ((fctrl(i).CtrlType = sys_ctrl_types_enum.e_ComboBox) Or (fctrl(i).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox)) Then

                If IsNothing(fctrl(i).Combo_Items) Then

                    ControlFile_Lines_cnt_indx += 1
                    ControlFile_Lines(ControlFile_Lines_cnt_indx) = "[" & ControlFile_KeyAll_str(ControlFile_KeyAll_enum.e_list_begin) & "]"
                    ControlFile_Lines_cnt_indx += 2
                    ControlFile_Lines(ControlFile_Lines_cnt_indx) = "[" & ControlFile_KeyAll_str(ControlFile_KeyAll_enum.e_list_end) & "]"

                Else
                    ''                                                           [list_begin]  HBC (Humpback)  [list_end]  on same lines as selection items
                    'For j = 0 To fctrl(i).Combo_Items.GetUpperBound(0)
                    '    ControlFile_Lines_cnt_indx += 1
                    '    ControlFile_Lines(ControlFile_Lines_cnt_indx) = fctrl(i).Combo_Items(j)

                    '    If j = fctrl(i).Default_Combo_index Then
                    '        ControlFile_Lines(ControlFile_Lines_cnt_indx) += " [" & ControlFile_KeyAll_str(ControlFile_KeyAll_enum.e_default) & "] "
                    '    End If

                    '    If j = 0 Then
                    '        ControlFile_Lines(ControlFile_Lines_cnt_indx) += vbTab & "[" & ControlFile_KeyAll_str(ControlFile_KeyAll_enum.e_list_begin) & "]"
                    '    End If

                    '    If j = fctrl(i).Combo_Items.GetUpperBound(0) Then
                    '        If ControlFile_Lines(ControlFile_Lines_cnt_indx).IndexOf(ControlFile_KeyAll_str(ControlFile_KeyAll_enum.e_list_begin)) >= 0 Then ControlFile_Lines_cnt_indx += 1
                    '        ControlFile_Lines(ControlFile_Lines_cnt_indx) += vbTab & "[" & ControlFile_KeyAll_str(ControlFile_KeyAll_enum.e_list_end) & "]"
                    '    End If

                    'Next


                    '                                                                                               [list_begin]
                    '                                                                               HBC (Humpback)
                    '                                                                                               [list_end]  on separate lines from selection items
                    '
                    ControlFile_Lines_cnt_indx += 1
                    ControlFile_Lines(ControlFile_Lines_cnt_indx) += "[" & ControlFile_KeyAll_str(ControlFile_KeyAll_enum.e_list_begin) & "]"

                    For j = 0 To fctrl(i).Combo_Items.GetUpperBound(0)
                        ControlFile_Lines_cnt_indx += 1
                        ControlFile_Lines(ControlFile_Lines_cnt_indx) = fctrl(i).Combo_Items(j)

                        If j = fctrl(i).Default_Combo_index Then
                            ControlFile_Lines(ControlFile_Lines_cnt_indx) += " [" & ControlFile_KeyAll_str(ControlFile_KeyAll_enum.e_default) & "] "
                        End If
                    Next

                    ControlFile_Lines_cnt_indx += 1
                    ControlFile_Lines(ControlFile_Lines_cnt_indx) += "[" & ControlFile_KeyAll_str(ControlFile_KeyAll_enum.e_list_end) & "]"

                End If

            End If

            ControlFile_Lines_cnt_indx += 1
        Next


        If rctrl(rdef_enum.field_relationship_Length_Weight).active Then

            Dim relationship_num_lines As Integer = rctrl(rdef_enum.field_relationship_Length_Weight).Combo_Items.GetUpperBound(0)

            ReDim Preserve ControlFile_Lines(ControlFile_Lines.GetUpperBound(0) + relationship_num_lines + 7)


            ControlFile_Lines_cnt_indx += 1
            ControlFile_Lines(ControlFile_Lines_cnt_indx) = rdef_str(rdef_enum.field_relationship_Length_Weight)

            ControlFile_Lines_cnt_indx += 1
            ControlFile_Lines(ControlFile_Lines_cnt_indx) = "[" & ControlFile_KeyAll_str(ControlFile_KeyAll_enum.e_list_begin) & "]"

            ControlFile_Lines_cnt_indx += 1
            ControlFile_Lines(ControlFile_Lines_cnt_indx) = "~ 1)Species 2)N 3)a 4)b 5)sigma 6)sigma_coef 7)max_tl 8)max_fl 9)fl/tl 10)fl/tl_range"

            For i = 0 To rctrl(rdef_enum.field_relationship_Length_Weight).Combo_Items.GetUpperBound(0)
                ControlFile_Lines_cnt_indx += 1
                ControlFile_Lines(ControlFile_Lines_cnt_indx) = rctrl(rdef_enum.field_relationship_Length_Weight).Combo_Items(i)
            Next

            ControlFile_Lines_cnt_indx += 1
            ControlFile_Lines(ControlFile_Lines_cnt_indx) = "[" & ControlFile_KeyAll_str(ControlFile_KeyAll_enum.e_list_end) & "]"

        End If


        ' remove any trailing blank lines
        Try
            Dim redim_lines As Integer = ControlFile_Lines.GetUpperBound(0)

            For i = ControlFile_Lines.GetUpperBound(0) To 0 Step -1
                If Not (IsNothing(ControlFile_Lines(i))) Then
                    If ControlFile_Lines(i).Trim.Length > 0 Then
                        redim_lines = i + 1
                        Exit For
                    End If
                End If
            Next

            ReDim Preserve ControlFile_Lines(redim_lines)

        Catch ex As Exception

        End Try





        Return result
    End Function




    Private Function Write_Control_File_Array(Optional ByVal ControlFile_Path_New As String = "") As Boolean
        Dim result As Boolean = True

        ' update DateTime, compiled exe name and location
        Try
            If (ControlFile_Lines(3).IndexOf(ControlFile_Comment_str) >= 0 And
                ControlFile_Lines(3).IndexOf(" Edited: ") >= 0) Then
                ControlFile_Lines(3) = ControlFile_Comment_str & " Edited: " & Now.ToString("yyyy\-MM\-dd HH:mm")
            End If
        Catch ex As Exception
        End Try

        Try
            If (ControlFile_Lines(4).IndexOf(ControlFile_Comment_str) >= 0 And
                ControlFile_Lines(4).IndexOf(" DataDir: ") >= 0) Then
                ControlFile_Lines(4) = ControlFile_Comment_str & " DataDir: " & DataDrive_c & "\" & DataDir_c
            End If
        Catch ex As Exception
        End Try

        Try
            Dim WhoAmI_array() As String = Split(WhoAmI_str).Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()
            If (ControlFile_Lines(5).IndexOf(ControlFile_Comment_str) >= 0 And
                ControlFile_Lines(5).IndexOf(" Program: ") >= 0) Then
                ControlFile_Lines(5) = ControlFile_Comment_str & " Program: " & WhoAmI_array(0) & " " & WhoAmI_array(1) & " " & WhoAmI_array(2)
            End If
        Catch ex As Exception
        End Try

        Try
            Dim WhoAmI_array() As String = Split(WhoAmI_str).Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()
            If (ControlFile_Lines(6).IndexOf(ControlFile_Comment_str) >= 0 And
                ControlFile_Lines(6).IndexOf(" ProgCompDir: ") >= 0) Then
                ControlFile_Lines(6) = ControlFile_Comment_str & " ProgCompDir: " & WhoAmI_array(3)
            End If
        Catch ex As Exception
        End Try

        ' write Control File Template

        If ControlFile_Path_New.Trim.Length > 0 Then
            ControlFile_Path_Actual = ControlFile_Path_New
        End If

        If IsNothing(ControlFile_Path_Actual) Then
            ControlFile_Path_Actual = ControlFile_Path_Default_c
        ElseIf ControlFile_Path_Actual.Trim.Length <= 0 Then
            ControlFile_Path_Actual = ControlFile_Path_Default_c
        End If

        Dim i As Integer

        Dim controlFile_writer As System.IO.StreamWriter = Nothing

        Try

            Dim last_rec_indx As Integer = ControlFile_Lines.GetUpperBound(0)

            For last_rec_indx = last_rec_indx To 0 Step -1                              ' find last non blank line
                If Not (IsNothing(ControlFile_Lines(last_rec_indx))) Then

                    If ControlFile_Lines(last_rec_indx).Trim.Length > 0 Then Exit For

                End If
            Next



            ' ************************************************************************
            '   APPEND:=FALSE
            ' ************************************************************************


            controlFile_writer = My.Computer.FileSystem.OpenTextFileWriter(ControlFile_Path_Actual, append:=False)

            For i = 0 To last_rec_indx
                controlFile_writer.WriteLine(ControlFile_Lines(i).TrimEnd)
            Next

            '' write documentation at bottom of file --- docComments
            'Try
            '    Dim docComments As String = My.Resources.Resources.Doc_Control

            '    controlFile_writer.WriteLine(docComments)

            'Catch ex As Exception
            'End Try

            Try
                controlFile_writer.Close()
            Catch ex As Exception
            End Try

            Try
                controlFile_writer.Dispose()
            Catch ex As Exception
            End Try


        Catch ex As Exception
            result = False
            Try
                controlFile_writer.Close()
                controlFile_writer.Dispose()
            Catch ex2 As Exception
            End Try
        End Try


        Return result
    End Function


#End Region '                                                    Build_Control_File  - build control file if does not exist === template


#Region "TabChanged - enable/disable clock display, restore focus" '    TabChanged

    Public main__tabcontrol_TabPages_LastFocused As Integer = -1
    '                                                                                       enable/disable clock display and restore last focused field

    Dim main__tabcontrol_SelectedIndexChanged_busy As Boolean = False

    Sub main__tabcontrol_SelectedIndexChanged(Optional sender As Object = Nothing, Optional e As EventArgs = Nothing) Handles main__tabcontrol.SelectedIndexChanged

        If Form__main_init_in_progress() Then
            main__tabcontrol.TabPages(tab_index_enum.e_System).Focus()
            main__tabcontrol.SelectedIndex = tab_index_enum.e_System
            main__tabcontrol_TabPages_LastFocused = main__tabcontrol.SelectedIndex
            Exit Sub
        End If

        keyboard_drain(KeyCode_last)

        If SYS_Fields_EditingActive = True Then
            SYS_Fields_Required_checkbox.Checked = False
            SYS_Fields_Sticky_checkbox.Checked = False
            SYS_Fields_Combo_datagridview.Visible = False
            SYS_Fields_Date_panel.Visible = False
            SYS_Fields_TextBox_panel.Visible = False
        End If

        chkFields()                                                                 ' updates bounds display at bottom of current tab

        If Save_Button_Verify Then
            If (main__tabcontrol.SelectedIndex = tab_index_enum.e_Specimen) Then
                If edit_active Then
                    pit_compare_restore()
                    application_doevents()
                Else
                    pit_compare()
                    application_doevents()
                End If
            End If
        End If


        main__tabcontrol.TabPages(main__tabcontrol.SelectedIndex).Focus()


        If main__tabcontrol_TabPages_LastFocused = tab_index_enum.e_Sample Then

            CommonTailored_main__tabcontrol_SelectedIndexChanged(sender, e)

        End If

        main__tabcontrol_TabPages_LastFocused = main__tabcontrol.SelectedIndex


        If (main__tabcontrol.SelectedIndex = tab_index_enum.e_System) Then                 ' enable/disable clock display
            Leave_Room_For_Windows_Task_Bar_Label.Text = WhoAmI_str
            Sys_System_Clock_Display_DateTime()
            'Sys_System_Clock_Display_timer.Enabled = True
        Else
            Leave_Room_For_Windows_Task_Bar_Label.Text = ""
            'Sys_System_Clock_Display_timer.Enabled = False
        End If

        If ((main__tabcontrol.SelectedIndex = tab_index_enum.e_Sample) Or
            (main__tabcontrol.SelectedIndex = tab_index_enum.e_Specimen) Or
            (main__tabcontrol.SelectedIndex = tab_index_enum.e_VIE)) Then                  ' data input tabs

            If edit_active Then                                                     ' if edit_active - set focus to default edit input control
                If main__tabcontrol.SelectedIndex = tab_index_enum.e_Specimen Then
                    fctrl(field_tab_Specimen_DefaultFocus_indx).Ctrl.Focus()
                ElseIf main__tabcontrol.SelectedIndex = tab_index_enum.e_Sample Then
                    fctrl(field_tab_Sample_DefaultFocus_indx).Ctrl.Focus()
                ElseIf main__tabcontrol.SelectedIndex = tab_index_enum.e_VIE Then
                    fctrl(field_tab_VIE_DefaultFocus_indx).Ctrl.Focus()
                End If
            Else                                                                    ' otherwise restore focus to where it last was on current data tab


                'If (main__tabcontrol.SelectedIndex = tab_index_enum.e_VIE) Then
                '    ' set_Vie_Select_Mark_Strata_combobox_SelectedIndex()
                '    ' Vie_Recap_Color_combobox.Focus()
                'End If


                Try
                    If (tab_fctrl_last_focused_indx(main__tabcontrol.SelectedIndex) >= 0) Then
                        fctrl(tab_fctrl_last_focused_indx(main__tabcontrol.SelectedIndex)).Ctrl.Focus()
                    Else
                        If main__tabcontrol.SelectedIndex = tab_index_enum.e_Sample Then
                            fctrl(field_tab_Sample_DefaultFocus_indx).Ctrl.Focus()
                        ElseIf main__tabcontrol.SelectedIndex = tab_index_enum.e_Specimen Then
                            fctrl(field_tab_Specimen_DefaultFocus_indx).Ctrl.Focus()
                        ElseIf main__tabcontrol.SelectedIndex = tab_index_enum.e_VIE Then
                            fctrl(field_tab_VIE_DefaultFocus_indx).Ctrl.Focus()
                        End If
                    End If
                Catch ex As Exception
                End Try


            End If
        End If

        If main__tabcontrol.SelectedIndex = tab_index_enum.e_Sample Then
            NFC_set_button_visibility()
        End If

        If main__tabcontrol.SelectedIndex = tab_index_enum.e_Review Then
            Review_DatagridView_chk_user_activated()
        End If

    End Sub


    Sub main__tabcontrol_Click(Optional sender As Object = Nothing, Optional e As EventArgs = Nothing) Handles main__tabcontrol.Click,
                                                                                                               main__tabcontrol.GotFocus
        If Sys_Ports_View_Tags_ON Then
            tagHistory_dataGridView.Visible = False
            Sys_Ports_TagList_OFF_radiobutton.Checked = True
        End If
        Sys_Ports_View_Tags_ON = False
    End Sub


#End Region '              TabChanged - enable/disable clock display, restore focus


#Region "Sounds" '                                                       Tailored Sounds

    Enum occasion_enum

        e_Tag_Reader_Discovered

        e_FishTag_Accepted

        e_FishTag_Rejected

        e_Tag_Duplicate

        e_Tag_History_Found

        e_Save_Record_OK

        e_Save_Record_FAILED

        e_Tag_History_at_Odds

        e_Length_Weight_OK

        e_Length_Weight_FAILED

    End Enum
    Dim occasion_str() As String = [Enum].GetNames(GetType(occasion_enum)) _
                                         .Select((Function(p) Replace(p, "e_", "", 1, 1).Trim())) _
                                         .Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()

    Dim occasion_not_first_time([Enum].GetNames(GetType(occasion_enum)).Count - 1) As Boolean
    Dim occasion_Sound_play_buttons([Enum].GetNames(GetType(occasion_enum)).Count - 1) As Button
    Dim occasion_Sound_play_ON_radiobuttons([Enum].GetNames(GetType(occasion_enum)).Count - 1) As RadioButton

    Private Sub playSound(ByVal occasion As Integer, Optional ByVal Ignore_Sound_OFF_setting As Boolean = False, Optional WaitToComplete As Boolean = False)
        Select Case occasion

            Case occasion_enum.e_Tag_Reader_Discovered : playSound_helper(occasion, My.Resources.tagScanSynth03b, Ignore_Sound_OFF_setting, WaitToComplete)

            Case occasion_enum.e_FishTag_Accepted : playSound_helper(occasion, My.Resources.Robot_blip_Marianne_Gagnon_120342607, Ignore_Sound_OFF_setting, WaitToComplete)

            Case occasion_enum.e_FishTag_Rejected : playSound_helper(occasion, My.Resources.cuckoo_clock1_short_pcm_tag_rejected, Ignore_Sound_OFF_setting, WaitToComplete)

            Case occasion_enum.e_Tag_Duplicate : playSound_helper(occasion, My.Resources.dupTag_ltfx_035_amped_short, Ignore_Sound_OFF_setting, WaitToComplete)

            Case occasion_enum.e_Tag_History_Found : playSound_helper(occasion, My.Resources.TagAccept_TagHistoryEdited, Ignore_Sound_OFF_setting, WaitToComplete)

            Case occasion_enum.e_Save_Record_OK : playSound_helper(occasion, My.Resources.chime_pcm_save_record, Ignore_Sound_OFF_setting, WaitToComplete)

            Case occasion_enum.e_Save_Record_FAILED : playSound_helper(occasion, My.Resources.hokey_smoke, Ignore_Sound_OFF_setting, WaitToComplete)

            Case occasion_enum.e_Tag_History_at_Odds : playSound_helper(occasion, My.Resources.double_siren, Ignore_Sound_OFF_setting, WaitToComplete)

            Case occasion_enum.e_Length_Weight_OK : playSound_helper(occasion, My.Resources.chime_up, Ignore_Sound_OFF_setting, WaitToComplete)

            Case occasion_enum.e_Length_Weight_FAILED : playSound_helper(occasion, My.Resources.boing3_Short_pcm_weight_fail, Ignore_Sound_OFF_setting, WaitToComplete)

        End Select
    End Sub

    Private Sub playSound_helper(ByVal occasion As Integer, ByVal resource_sound As System.IO.Stream, Optional ByVal Ignore_Sound_OFF_setting As Boolean = False, Optional WaitToComplete As Boolean = False)

        If ((occasion_Sound_play_ON_radiobuttons(occasion).Checked) Or (Ignore_Sound_OFF_setting)) Then

            If ((occasion_not_first_time(occasion) = False) Or (WaitToComplete = True)) Then
                occasion_not_first_time(occasion) = True
                My.Computer.Audio.Play(resource_sound, AudioPlayMode.WaitToComplete)
            Else
                My.Computer.Audio.Play(resource_sound, AudioPlayMode.Background)
            End If

        End If

    End Sub

    Private Sub Sys_Options_play_sound(sender As Object, e As EventArgs)

        Dim occasioned As Integer = Array.IndexOf(occasion_Sound_play_buttons, DirectCast(sender, Button))

        playSound(occasioned, True)

    End Sub


    Private Sub playSound_setup_Init()
        Dim getAllCtls As New c_getControls

        Dim ctl_List As New List(Of Control)

        ctl_List = getAllCtls.GetAllControls(Of Control)(Me) '          find all controls contained in Form__main

        For i As Integer = 0 To ctl_List.Count - 1

            If ctl_List.Item(i).Name.IndexOf("Sys_Options_sound_") >= 0 Then

                Dim occasion_hit As Integer = -1
                For j As Integer = 0 To occasion_str.GetUpperBound(0)
                    occasion_hit = ctl_List.Item(i).Name.ToLower.IndexOf(occasion_str(j).ToLower)
                    If occasion_hit >= 0 Then occasion_hit = j : Exit For
                Next

                If occasion_hit >= 0 Then
                    If ctl_List.Item(i).GetType.Name = "Button" Then
                        ' Sys_Options_sound_FishTag_Accepted_play_button
                        If ctl_List.Item(i).Name.IndexOf("_play_") >= 0 Then
                            occasion_Sound_play_buttons(occasion_hit) = DirectCast(ctl_List.Item(i), Button)
                            AddHandler occasion_Sound_play_buttons(occasion_hit).Click, AddressOf Sys_Options_play_sound
                        End If
                    ElseIf ctl_List.Item(i).GetType.Name = "RadioButton" Then
                        'Sys_Options_sound_FishTag_Accepted_ON_radiobutton
                        If ctl_List.Item(i).Name.IndexOf("_ON_") >= 0 Then
                            occasion_Sound_play_ON_radiobuttons(occasion_hit) = DirectCast(ctl_List.Item(i), RadioButton)
                        End If
                    End If
                End If

            End If
        Next
    End Sub


#End Region '                                                                Sounds


#Region "Keyboard Convert all Return Key to Tab Key; & F keys" '        Keyboard Convert all Return Key to Tab Key; & other F keys

    '
    '
    ' converts all Return and Enter keys to Tab key  --- enter data in field, press Return, focus moves to next tab stop field
    '
    '
    '
    Dim comboBox_list_DroppedDown As Boolean = False '                                 if in comboBox and list is droppedDown, then allow 'return' key to select item


#Region "Keyboard_drain"

    Dim keyboard_drain_on As Boolean = False
    Public Sub keyboard_drain(Optional Keys_key As Keys = Nothing)

        keyboard_drain_on = True

        Dim count_down_init As Integer = 1 '3
        Dim count_down As Integer = count_down_init

        Dim key_hit As Boolean = False
        Do While count_down > 0
            key_hit = False
            If Not (Keys_key = Keys.None) Then
                Do While (GetAsyncKeyState(Keys_key) <> 0)
                    key_hit = True
                    SendKeys.Flush()
                Loop
                If key_hit = False Then
                    count_down -= 1
                    SendKeys.Flush()
                End If
            Else
                Do While (GetAsyncKeyboardState_AnythingIsCurrentlyPressed())
                    key_hit = True
                    SendKeys.Flush()
                    System.Threading.Thread.Sleep(7)
                Loop
                If key_hit = False Then
                    count_down -= 1
                    SendKeys.Flush()
                    System.Threading.Thread.Sleep(7)
                End If
            End If
        Loop

        keyboard_drain_on = False

    End Sub

#End Region


    'Private Sub Keyboard_Intercept_actions_KeyDown(ByVal sender As Object, ByVal e As KeyEventArgs) Handles MyBase.KeyDown '.PreviewKeyDown
    '    'If e.KeyCode = Keys.Tab Then
    '    ' Dim z = 3
    '    '    ' Me.Text = "TAB Capture From TextBox1_PreviewKeyDown At " & Now.ToString
    '    'End If
    '    If keyboard_drain_on Then
    '        For i = 1 To 20
    '            SendKeys.Flush()
    '            System.Threading.Thread.Sleep(7)
    '        Next
    '    End If
    'End Sub



    'Private Sub Keyboard_Intercept_actions_PreviewKeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.PreviewKeyDownEventArgs) Handles MyBase.PreviewKeyDown
    '    'If e.KeyCode = Keys.Tab Then
    '    Dim z = 3
    '    '    ' Me.Text = "TAB Capture From TextBox1_PreviewKeyDown At " & Now.ToString
    '    'End If
    'End Sub


    'Private Sub Keyboard_Intercept_actions_PreviewKeyDown(ByVal sender As Object, ByVal e As System.Windows.Forms.KeyPressEventArgs) Handles MyBase.KeyPress
    '    'If e.KeyChar = Chr(9) Then
    '    Dim z = 3
    '    ' Me.Text = "TAB Capture From TextBox1_PreviewKeyDown At " & Now.ToString
    '    'End If
    'End Sub



    Protected Overrides Function ProcessCmdKey(ByRef msg As Message, keydata As Keys) As Boolean
        ' traps tab key and substitutes enter key for all combo boxes
        '    this allows users to have drop down accept highlighted without clicking
        '    goofy to me, I would just click what I want and tab of just press enter
        '    apparently when on the river, one can not press enter...

        If keydata = Keys.Tab Then
            Dim fctrl_indx As Integer = fctrl_CtrlName_indx(ActiveControl)
            If fctrl_indx >= 0 Then
                If ((fctrl(fctrl_indx).CtrlType = sys_ctrl_types_enum.e_ComboBox) Or (fctrl(fctrl_indx).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox)) Then
                    SendKeys.SendWait("{Enter}")
                    Return True
                End If
            End If
        End If

        Return MyBase.ProcessCmdKey(msg, keydata)

        ' https://social.msdn.microsoft.com/Forums/windows/en-US/dcebeb1f-5a74-44fb-a73d-1d6e5a4c18e3/windows-form-keydown-event-doesnt-capture-tab-key?forum=winforms
    End Function


    Dim KeyCode_last As Keys = Keys.None
    Private Sub Keyboard_Intercept_actions(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyDown

        If Form__main_init_in_progress() Then Exit Sub

        KeyCode_last = e.KeyCode

        If keyboard_drain_on Then
            e.SuppressKeyPress = True : e.Handled = True : Exit Sub
        End If

        Dim fctrl_indx As Integer = fctrl_CtrlName_indx(ActiveControl)


        Select Case e.KeyCode

            'Case Keys.A
            '    If My.Computer.Keyboard.AltKeyDown Then

            '        If SetScrollock_active = False Then
            '            If My.Computer.Keyboard.ScrollLock Then
            '                Special_Advanced_Program_Mode(False, True)
            '            Else
            '                Special_Advanced_Program_Mode(True, True)
            '            End If
            '        End If
            '    End If


            'Case Keys.F
            '    If My.Computer.Keyboard.CtrlKeyDown Then
            '        If (SYS_Fields_ControlFile_datagridview.Focused) Then
            '            Dim z = 3
            '        End If
            '    End If

            Case Keys.V                                                     ' pasting into Combo list
                If My.Computer.Keyboard.CtrlKeyDown Then
                    If (SYS_Fields_Combo_datagridview.Focused Or SYS_Fields_ControlFile_datagridview.Focused) Then
                        If Clipboard.ContainsText Then
                            Dim Clipboard_Text As String = Clipboard.GetText
                            Dim Clipboard_Items() As String = Clipboard_Text.Split(ChrW(Keys.Tab))

                            If SYS_Fields_Combo_datagridview.Focused Then
                                If ((SYS_Fields_Combo_datagridview.RowCount - 1) = SYS_Fields_Combo_datagridview.CurrentRow.Index) Then ' add row
                                    SYS_Fields_Combo_datagridview.Rows.Add(Clipboard_Items)
                                Else '                                                                                                  ' replace row
                                    Try
                                        For i As Integer = 0 To Clipboard_Items.GetUpperBound(0)
                                            SYS_Fields_Combo_datagridview.CurrentRow.Cells(i).Value = Clipboard_Items(i)
                                        Next
                                    Catch ex As Exception
                                    End Try
                                End If

                            ElseIf SYS_Fields_ControlFile_datagridview.Focused Then
                                If ((SYS_Fields_ControlFile_datagridview.RowCount - 1) = SYS_Fields_ControlFile_datagridview.CurrentRow.Index) Then ' add row
                                    SYS_Fields_ControlFile_datagridview.Rows.Add(Clipboard_Items)
                                Else '                                                                                                  ' replace row
                                    Try
                                        For i As Integer = 0 To Clipboard_Items.GetUpperBound(0)
                                            SYS_Fields_ControlFile_datagridview.CurrentRow.Cells(i).Value = Clipboard_Items(i)
                                        Next
                                    Catch ex As Exception
                                    End Try
                                End If

                            End If
                        End If
                        e.SuppressKeyPress = True : e.Handled = True
                    End If
                End If


            Case Keys.Insert                                                ' insert row into Combo list
                If SYS_Fields_Combo_datagridview.Focused Then
                    If SYS_Fields_Combo_datagridview.SelectedCells.Count = SYS_Fields_Combo_datagridview.ColumnCount Then
                        SYS_Fields_Combo_datagridview.Rows.Insert(SYS_Fields_Combo_datagridview.CurrentCellAddress.Y, 1)
                        e.SuppressKeyPress = True : e.Handled = True
                    End If

                ElseIf SYS_Fields_ControlFile_datagridview.Focused Then
                    If SYS_Fields_ControlFile_datagridview.SelectedCells.Count = SYS_Fields_ControlFile_datagridview.ColumnCount Then
                        SYS_Fields_ControlFile_datagridview.Rows.Insert(SYS_Fields_ControlFile_datagridview.CurrentCellAddress.Y, 1)
                        e.SuppressKeyPress = True : e.Handled = True
                    End If
                End If


            Case Keys.Return, Keys.Enter, Keys.Tab '                                              return/enter keys function like tab key
                If ((main__tabcontrol.SelectedIndex = tab_index_enum.e_Sample) Or
                    (main__tabcontrol.SelectedIndex = tab_index_enum.e_Specimen) Or
                    (main__tabcontrol.SelectedIndex = tab_index_enum.e_VIE)) Then

                    If fctrl_indx >= 0 Then
                        If My.Computer.Keyboard.AltKeyDown Or My.Computer.Keyboard.CtrlKeyDown Then
                            Try
                                If fctrl(fctrl_indx).chk_field_Override = False Then
                                    fctrl(fctrl_indx).chk_field_Override = True
                                    Cancel_Check_Field_Override_button.Visible = True
                                    If My.Computer.Keyboard.AltKeyDown Then
                                        fctrl(fctrl_indx).Ctrl.Text = "-999"
                                        If ((fctrl(fctrl_indx).CtrlType = sys_ctrl_types_enum.e_ComboBox) Or (fctrl(fctrl_indx).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox)) Then
                                            Dim missing_indx As Integer = -1
                                            Try
                                                missing_indx = Array.IndexOf(fctrl(fctrl_indx).Combo_codes, "-999")
                                            Catch ex As Exception
                                            End Try
                                            fctrl(fctrl_indx).ctl_ComboBox_dasa.SelectedIndex = missing_indx
                                        End If
                                    End If
                                Else
                                    fctrl(fctrl_indx).chk_field_Override = False
                                    If My.Computer.Keyboard.AltKeyDown Then
                                        fctrl(fctrl_indx).Ctrl.Text = ""
                                    End If
                                End If
                            Catch ex As Exception
                            End Try

                            Check_Field_Override_arbitrate_visibility()
                            chkFields()
                        End If

                        If ((fctrl(fctrl_indx).CtrlType = sys_ctrl_types_enum.e_ComboBox) Or (fctrl(fctrl_indx).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox)) Then
                            If (fctrl(fctrl_indx).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox) Then

                                comboBox_list_DroppedDown = fctrl(fctrl_indx).ctl_ComboBox_dasa.DroppedDown
                            Else
                                comboBox_list_DroppedDown = fctrl(fctrl_indx).ctl_ComboBox.DroppedDown
                            End If
                        End If
                    End If

                    If comboBox_list_DroppedDown = False Then '                            act like tab key, (not in comboBox and list is droppedDown)
                        e.SuppressKeyPress = True : e.Handled = True
                        Keyboard_Act_as_Tab(ActiveControl, e.KeyCode, e.Shift)
                    End If
                End If


            Case Keys.Left, Keys.Right
                If LeftRightArrows_SameAs_Tabs_on Then
                    If ((e.Control = False) And (e.Shift = False) And (e.Alt = False) And (ActiveControl.ToString.IndexOf("Button") < 0)) Then
                        e.SuppressKeyPress = True : e.Handled = True
                        Keyboard_Act_as_Tab(ActiveControl, e.KeyCode, e.Shift)
                    End If
                End If


            Case Keys.Up, Keys.Down
                If fctrl_indx >= 0 Then
                    Try
                        If fctrl(fctrl_indx).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox Then
                            If fctrl(fctrl_indx).ctl_ComboBox_dasa.DroppedDown = False Then
                                fctrl(fctrl_indx).ctl_ComboBox_dasa.DroppedDown = True
                                If fctrl(fctrl_indx).ctl_ComboBox_dasa.SelectedIndex <> -1 Then
                                    e.SuppressKeyPress = True : e.Handled = True
                                End If
                            End If
                        ElseIf fctrl(fctrl_indx).CtrlType = sys_ctrl_types_enum.e_ComboBox Then
                            If fctrl(fctrl_indx).ctl_ComboBox.DroppedDown = False Then
                                fctrl(fctrl_indx).ctl_ComboBox.DroppedDown = True
                                If fctrl(fctrl_indx).ctl_ComboBox.SelectedIndex <> -1 Then
                                    e.SuppressKeyPress = True : e.Handled = True
                                End If
                            End If
                        End If
                    Catch ex As Exception
                    End Try
                End If


            Case Keys.F1, Keys.F2, Keys.F3, Keys.F4, Keys.F5 ', Keys.F6

                '   Case Keys.F1 '    system    tab
                '   Case Keys.F2 '    sample    tab
                '   Case Keys.F3 '    specimen  tab
                '   Case Keys.F4 '    vie       tab
                '   Case Keys.F5 '    review    tab
                '   Case Keys.F6 '    history   tab

                e.SuppressKeyPress = True : e.Handled = True

                If e.Shift Then
                    'If main__tabcontrol.SelectedIndex = tab_index_enum.e_System Then
                    '    System.Environment.Exit(0)
                    'Else
                    '    Exit Sub
                    'End If

                    'If e.KeyCode = Keys.F1 Then

                    '    If SetScrollock_active = False Then
                    '        If My.Computer.Keyboard.ScrollLock Then
                    '            Special_Advanced_Program_Mode(False, True)
                    '        Else
                    '            Special_Advanced_Program_Mode(True, True)
                    '        End If
                    '    End If

                    '    'If SetScrollock_active = False Then
                    '    '    If SYS_Fields_ShiftKey_Allowed = False Then
                    '    '        Special_Advanced_Program_Mode(True)
                    '    '    Else
                    '    '        Special_Advanced_Program_Mode(False)
                    '    '    End If
                    '    'End If
                    'End If
                    Exit Sub
                End If


                main__tabcontrol.TabPages(CInt(CInt(e.KeyCode) - CInt(Keys.F1))).Focus()
                main__tabcontrol.SelectedIndex = CInt(CInt(e.KeyCode) - CInt(Keys.F1))
                main__tabcontrol_SelectedIndexChanged()

                If e.Shift Then
                    Try
                        chk_first_field_not_ok_focus(CInt(CInt(e.KeyCode) - CInt(Keys.F1)))
                    Catch ex As Exception
                        MsgBox("Err: Unable to set tab index for: F" & CInt((CInt(e.KeyCode) - CInt(Keys.F1)) + 1).ToString, MsgBoxStyle.Critical)
                    End Try
                End If


            Case Keys.F7 '                                                          add one to TallyClicker 
                e.SuppressKeyPress = True : e.Handled = True
                tally_clicker_btn_Click_actions()


            Case Keys.F8 '                                                          add Mark
                e.SuppressKeyPress = True : e.Handled = True
                CommonTailored_Keyboard_Intercept_actions_F8(sender, e)


            Case Keys.F9 '                                                          add Recap Mark
                e.SuppressKeyPress = True : e.Handled = True
                If main__tabcontrol_TabPages_LastFocused = tab_index_enum.e_VIE Then
                    If Add_Recap_Mark_button.Enabled Then
                        Add_Recap_Mark_button_actions()
                    End If
                End If


            Case Keys.F10 '                                                         new sample/specimen
                e.SuppressKeyPress = True : e.Handled = True
                If main__tabcontrol_TabPages_LastFocused = tab_index_enum.e_Specimen Then
                    If New_Specimen_button.Enabled Then
                        ' newSpecimen_verify()
                        newSpecimen()
                    End If
                ElseIf main__tabcontrol_TabPages_LastFocused = tab_index_enum.e_Sample Then
                    If New_Sample_button.Enabled Then
                        ' newSample_verify()
                        newSample()
                    End If
                End If


            Case Keys.F11 '                                                         NFC
                e.SuppressKeyPress = True : e.Handled = True
                If main__tabcontrol_TabPages_LastFocused = tab_index_enum.e_Sample Then
                    If NFC_button.Visible Then
                        NFC_button_actions()
                    End If
                End If


            Case Keys.F12 '                                                         save record
                e.SuppressKeyPress = True : e.Handled = True
                If main__tabcontrol_TabPages_LastFocused = tab_index_enum.e_Specimen Then
                    If Save_button.Enabled Then
                        If Save_Button_Verify = False Then
                            Save_Button_actions()
                        End If
                    End If
                End If


            Case Keys.Scroll
                If SetScrollock_active = False Then
                    If My.Computer.Keyboard.ScrollLock Then
                        Special_Advanced_Program_Mode(True)
                    Else
                        Special_Advanced_Program_Mode(False)
                    End If
                End If


            Case Else '                                                             do nothing

        End Select

    End Sub


    Dim keyPreview_Button_hit As Integer = 0
    Private Sub Keyboard_Intercept_actions_preview_key(sender As Object, e As System.Windows.Forms.PreviewKeyDownEventArgs) Handles MyBase.PreviewKeyDown ' my base does not catch buttons

        If Form__main_init_in_progress() Then Exit Sub

        If sender.ToString.IndexOf("Button") > 0 Then ' right key from focused button needs help - action in keyUp
            If e.KeyCode = Keys.Right Then
                keyPreview_Button_hit = 1
            ElseIf e.KeyCode = Keys.Left Then
                keyPreview_Button_hit = -1
            Else
                keyPreview_Button_hit = 0
            End If
        Else
            keyPreview_Button_hit = 0
        End If

    End Sub


    Private Sub Keyboard_Intercept_actions_KeyUp(sender As Object, e As System.Windows.Forms.KeyEventArgs) Handles MyBase.KeyUp

        If keyPreview_Button_hit = 0 Then
            Select Case e.KeyCode
                Case Keys.Return, Keys.Enter '                   return/enter keys function like tab key
                    If fctrl_last_focused_indx >= 0 Then
                        Try
                            If fctrl(fctrl_last_focused_indx).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox Then
                                If comboBox_list_DroppedDown Then
                                    comboBox_list_DroppedDown = False
                                    e.SuppressKeyPress = True : e.Handled = True
                                    Keyboard_Act_as_Tab(ActiveControl, e.KeyCode, e.Shift)
                                End If
                            ElseIf fctrl(fctrl_last_focused_indx).CtrlType = sys_ctrl_types_enum.e_ComboBox Then
                                If comboBox_list_DroppedDown Then
                                    comboBox_list_DroppedDown = False
                                    e.SuppressKeyPress = True : e.Handled = True
                                    Keyboard_Act_as_Tab(ActiveControl, e.KeyCode, e.Shift)
                                End If
                            End If
                        Catch ex As Exception
                        End Try
                    End If
            End Select
        Else
            If keyPreview_Button_hit > 0 Then
                Keyboard_Act_as_Tab(ActiveControl, e.KeyCode, False)
            End If
        End If

        keyPreview_Button_hit = 0
        comboBox_list_DroppedDown = False

    End Sub


    Private Sub Keyboard_Act_as_Tab(ByVal sender As Control, ByVal e_KeyCode As Integer, ByVal e_Shift As Boolean)

        If Form__main_init_in_progress() Then Exit Sub


        If ((main__tabcontrol.SelectedIndex = tab_index_enum.e_Sample) Or
            (main__tabcontrol.SelectedIndex = tab_index_enum.e_Specimen) Or
            (main__tabcontrol.SelectedIndex = tab_index_enum.e_VIE)) Then

            If ((e_Shift = False) And (e_KeyCode <> Keys.Left)) Then
                SelectNextControl(ActiveControl, True, True, True, True) : ActiveControl.Focus() : application_doevents() '  tab forward
            Else
                SelectNextControl(ActiveControl, False, True, True, True) : ActiveControl.Focus() : application_doevents() ' tab backward
            End If

            Try
                Dim fctrl_last_focused_indx2 = fctrl_CtrlName_indx(sender)
                If fctrl(fctrl_last_focused_indx2).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox Then
                    fctrl(fctrl_last_focused_indx2).ctl_ComboBox_dasa.DroppedDown = False
                ElseIf fctrl(fctrl_last_focused_indx2).CtrlType = sys_ctrl_types_enum.e_ComboBox Then
                    fctrl(fctrl_last_focused_indx2).ctl_ComboBox.DroppedDown = False
                End If
            Catch ex As Exception
            End Try

        End If

    End Sub


#End Region '                  Keyboard Convert all Return Key to Tab Key; & process F keys


#Region "TouchPad" '                                                    TouchPad


#Region "KeyboardLikeResponse" '                                                    KeyboardLikeResponse

    Dim touch_keyboard_on As Boolean = False

    Dim touch_CAPS_on As Boolean = False
    Dim touch_Alt_on As Boolean = False
    Dim touch_Shift_on As Boolean = False
    Dim touch_Ctrl_on As Boolean = False

    Dim alpha_keys(25) As Control

    Private Sub alpha_keys_case(ByVal Upper_TRUE_lower_FALSE As Boolean)
        If Upper_TRUE_lower_FALSE Then
            For i As Integer = 0 To alpha_keys.GetUpperBound(0)
                alpha_keys(i).Text = alpha_keys(i).Text.ToUpper
            Next
        Else
            For i As Integer = 0 To alpha_keys.GetUpperBound(0)
                alpha_keys(i).Text = alpha_keys(i).Text.ToLower
            Next
        End If
    End Sub


    Dim numeric_keys(9) As Control
    Dim numeric_keys_str() As String = {"0", "1", "2", "3", "4", "5", "6", "7", "8", "9"}
    Dim numeric_keys_shift_str() As String = {"(", "!", "@", "#", "$", "%%", "^", "&&", "<", ">"}

    Private Sub numeric_keys_case(ByVal Upper_TRUE_lower_FALSE As Boolean)
        If Upper_TRUE_lower_FALSE Then
            For i As Integer = 0 To numeric_keys.GetUpperBound(0)
                numeric_keys(i).Text = numeric_keys_shift_str(i)
            Next
        Else
            For i As Integer = 0 To numeric_keys.GetUpperBound(0)
                numeric_keys(i).Text = numeric_keys_str(i)
            Next
        End If
    End Sub


    Dim symbol_keys(5) As Control
    Dim symbol_keys_str() As String = {"/", ".", ",", "+", "-", "="}
    Dim symbol_keys_shift_str() As String = {"*", ")", ";", ":", "_", "?"}

    Dim Symbols_char As Char() = CType("/.,+-=?_(!@#$%^&<>);", Char())

    Dim symbol_keys_names() As String = {"touch_Minus_symbol_label",
                                         "touch_Period_symbol_label",
                                         "touch_SemiColon_symbol_label",
                                         "touch_Comma_symbol_label",
                                         "touch_Slash_symbol_label",
                                         "touch_Equals_symbol_label"}


    Private Sub symbol_keys_case(ByVal Upper_TRUE_lower_FALSE As Boolean)
        If Upper_TRUE_lower_FALSE Then
            For i As Integer = 0 To symbol_keys.GetUpperBound(0)
                symbol_keys(i).Text = symbol_keys_shift_str(i)
            Next
        Else
            For i As Integer = 0 To symbol_keys.GetUpperBound(0)
                symbol_keys(i).Text = symbol_keys_str(i)
            Next
        End If
    End Sub


    Private Sub touch_CAPS_label_MouseDown()
        If touch_CAPS_on = False Then
            touch_CAPS_on = True
        Else
            touch_CAPS_on = False
        End If

        If touch_Shift_on = False Then alpha_keys_case(touch_CAPS_on)

        numeric_keys_case(touch_CAPS_on)

        symbol_keys_case(touch_CAPS_on)

        reverse_colors(touch_CAPS_on, touch_CAPS_label)
    End Sub


    Private Sub touch_Ctrl_label_MouseDown()
        If touch_Ctrl_on = False Then
            touch_Ctrl_on = True
        Else
            touch_Ctrl_on = False
        End If

        reverse_colors(touch_Ctrl_on, touch_Ctrl_label)
    End Sub


    Private Sub touch_Alt_label_MouseDown()
        If touch_Alt_on = False Then
            touch_Alt_on = True
        Else
            touch_Alt_on = False
        End If

        reverse_colors(touch_Alt_on, touch_Alt_label)
    End Sub


    Private Sub touch_Shift_label_MouseDown()
        If touch_Shift_on = False Then
            touch_Shift_on = True
        Else
            touch_Shift_on = False
        End If

        If touch_CAPS_on = False Then alpha_keys_case(touch_Shift_on)

        'numeric_keys_case(touch_Shift_on)

        'symbol_keys_case(touch_Shift_on)

        reverse_colors(touch_Shift_on, touch_Shift_label)
    End Sub


    Private Sub reverse_colors(ByVal on_off As Boolean, ByVal touch_ctrl_key As Control)

        If on_off = False Then
            touch_ctrl_key.BackColor = Color.FromArgb(230, 230, 230)
            touch_ctrl_key.ForeColor = SystemColors.ControlText
        Else
            touch_ctrl_key.BackColor = SystemColors.ControlText
            touch_ctrl_key.ForeColor = Color.FromArgb(230, 230, 230)
        End If

    End Sub


    Private Sub keyboardLike(Optional sender As Object = Nothing, Optional e As EventArgs = Nothing)
        Dim sender_ctrl As Control = DirectCast(sender, Control)
        Dim sender_ctrl_name As String = sender_ctrl.Name

        Dim caps_ctrl_alt_shift_hit As Boolean = False

        Select Case sender_ctrl_name

            Case "touch_CAPS_label" : touch_CAPS_label_MouseDown() : caps_ctrl_alt_shift_hit = True
            Case "touch_Ctrl_label" : touch_Ctrl_label_MouseDown() : caps_ctrl_alt_shift_hit = True
            Case "touch_Alt_label" : touch_Alt_label_MouseDown() : caps_ctrl_alt_shift_hit = True
            Case "touch_Shift_label" : touch_Shift_label_MouseDown() : caps_ctrl_alt_shift_hit = True

            Case "touch_Clear_label"

                Try
                    If ((fctrl(fctrl_last_focused_indx).CtrlType = sys_ctrl_types_enum.e_TextBox) Or
                    (fctrl(fctrl_last_focused_indx).CtrlType = sys_ctrl_types_enum.e_RichTextBox) Or
                    (fctrl(fctrl_last_focused_indx).CtrlType = sys_ctrl_types_enum.e_c_dasa_NumericTextBox_Decimal) Or
                    (fctrl(fctrl_last_focused_indx).CtrlType = sys_ctrl_types_enum.e_c_dasa_NumericTextBox_Integer)) Then

                        fctrl(fctrl_last_focused_indx).Ctrl.Text = ""
                        display_bounds()
                    End If
                Catch ex As Exception
                End Try

            Case Else

                Dim send_str As String = ""

                If touch_Alt_on Then send_str = "%"
                If touch_Shift_on Then send_str = "+"
                If touch_Ctrl_on Then send_str = "^"

                Select Case sender_ctrl_name

                    Case "touch_Enter_label"
                        send_str += "{ENTER}"

                    Case "touch_Tab_label"
                        send_str += "{TAB}"

                    Case "touch_BkSpc_label"
                        send_str += "{BACKSPACE}"


                    Case Else

                        If (sender_ctrl.Text.IndexOfAny(Symbols_char) >= 0) Then
                            send_str = "{" & sender_ctrl.Text.Substring(0, 1) & "}"
                        Else

                            If touch_Alt_on Or touch_Shift_on Or touch_Ctrl_on Then send_str += "{"

                            If sender_ctrl.Text.Length <= 1 Then
                                send_str += sender_ctrl.Text
                            Else
                                send_str += sender_ctrl.Text.Substring(0, 1)
                            End If

                            If touch_Alt_on Or touch_Shift_on Or touch_Ctrl_on Then send_str += "}"

                        End If

                End Select


                Try
                    SendKeys.SendWait(send_str)
                Catch ex As Exception
                End Try

        End Select

        If caps_ctrl_alt_shift_hit = False Then
            If touch_Ctrl_on Then touch_Ctrl_label_MouseDown()
            If touch_Alt_on Then touch_Alt_label_MouseDown()
            If touch_Shift_on Then touch_Shift_label_MouseDown()
        End If

    End Sub


    Private Sub keyboardLike_setup_Init()
        Dim getAllCtls As New c_getControls

        Dim ctl_List As New List(Of Control)

        ctl_List = getAllCtls.GetAllControls(Of Control)(Me) '          find all controls contained in Form__main

        Dim alpha_keys_cnt_indx As Integer = -1

        For i As Integer = 0 To ctl_List.Count - 1

            If ctl_List.Item(i).Name.IndexOf("touch_") >= 0 Then

                If ctl_List.Item(i).Name.IndexOf("_label") >= 0 Then

                    Dim tmp_control As Control = ctl_List.Item(i)

                    AddHandler tmp_control.MouseDown, AddressOf keyboardLike

                    If ctl_List.Item(i).Name.IndexOf("_alpha_") >= 0 Then
                        alpha_keys_cnt_indx += 1
                        alpha_keys(alpha_keys_cnt_indx) = ctl_List.Item(i)

                    ElseIf ctl_List.Item(i).Name.IndexOf("_numeric_") >= 0 Then
                        Dim indx_str As String = ctl_List.Item(i).Name.Replace("touch", "").Replace("numeric", "").Replace("label", "").Replace("_", "")
                        Dim indx As Integer = CInt(indx_str)
                        numeric_keys(indx) = ctl_List.Item(i)

                    ElseIf ctl_List.Item(i).Name.IndexOf("_symbol_") >= 0 Then
                        symbol_keys(Array.IndexOf(symbol_keys_names, ctl_List.Item(i).Name)) = ctl_List.Item(i)

                    End If

                End If

            End If
        Next
    End Sub


    Private Sub touch_keyboard_show_checkbox_CheckedChanged(sender As Object, e As EventArgs) Handles touch_keyboard_show_checkbox.CheckedChanged,
                                                                                                      touch_keyboard_show_checkbox_lab.Click

        If DirectCast(sender, Control).GetType.Name = sys_ctrl_types_str(sys_ctrl_types_enum.e_Label) Then
            touch_keyboard_show_checkbox.Checked = Not (touch_keyboard_show_checkbox.Checked)
        End If

        If touch_keyboard_show_checkbox.Checked Then
            Touch_Pad_groupbox.Visible = True
        Else
            Touch_Pad_groupbox.Visible = False
        End If
    End Sub


#End Region '                                                              KeyboardLikeResponse


#End Region '                                                              TouchPad


#Region "Check Fields" '                                                Check Fields


    ' check all fields after every key stroke in preset input fields
    'Private Sub input_TextChanged(sender As System.Object, e As System.EventArgs) Handles _
    '                                                                                      o_Species_combobox.SelectedIndexChanged,
    '                                                                                      o_Specimen_Notes_richTextBox.TextChanged,
    '                                                                                      s_Sample_Notes_richTextBox.TextChanged
    '    If Form__main_init_in_progress() Then Exit Sub

    '    chkFields(sender, e)
    'End Sub


    Public Sub input_TextChanged_Pre_chkFields(sender As System.Object, e As System.EventArgs)
        VIE_input_TextChanged_Pre_chkFields(sender, e)
        relationship_Pre_chkFields(sender, e)
        CommonTailored_input_TextChanged_Pre_chkFields(sender, e)
    End Sub

    '  Public input_TextChanged_sender_handle As IntPtr

    Public Sub input_TextChanged(sender As System.Object, e As System.EventArgs)
        If Form__main_init_in_progress() Then Exit Sub

        'input_TextChanged_sender_handle = DirectCast(sender, Control).Handle

        input_TextChanged_Pre_chkFields(sender, e)

        chkFields(sender, e)

    End Sub


    '  Dim chkFields_last_keystroke_checked As Boolean = False
    Public Sub chkFields(Optional sender As System.Object = Nothing, Optional e As System.EventArgs = Nothing)

        ' check all fields, toggle on SAVE button if all fields OK, toggle on CLEAR button if any non-sticky fields contain data

        If Form__main_init_in_progress() Then Exit Sub

        If clear_Field_ON Then Exit Sub
        If clear_Field_All_ON Then Exit Sub

        'If chkFields_last_keystroke_checked Then Exit Sub
        'chkFields_last_keystroke_checked = True

        Dim save_ok As Boolean = True
        Dim clear_erase_ok As Boolean = False

        Dim i As Integer

        Dim set_tab_indicators(tab_indicator_indx.GetUpperBound(0)) As Boolean

        For i = 0 To set_tab_indicators.GetUpperBound(0)
            set_tab_indicators(i) = False
        Next


        For i = 0 To fctrl.GetUpperBound(0)

            If chk_field(i) = False Then
                save_ok = False
                set_tab_indicators(fctrl(i).CtrlTabName_indx) = True
            End If
            If i >= field_First_ok_to_Clear Then
                If fctrl(i).Ctrl.Text.Length > 0 Then
                    clear_erase_ok = True
                End If
            End If
        Next


        If ((clear_erase_ok) And (edit_active = False)) Then
            Clear_button.Enabled = True
            Clear_button.BackColor = Color.Salmon
        Else
            Clear_button.Enabled = False
            Clear_button.BackColor = System.Drawing.SystemColors.Control
        End If


        If save_ok Then
            If ((edit_active = False) Or (editing_deleted_record = True)) Then
                If saving_record = False Then Save_button.Enabled = True
            Else
                Save_button.Enabled = False
                If edit_active Then
                    For i = 0 To fctrl.GetUpperBound(0)
                        If fctrl(i).Ctrl.Text.Trim <> field_values_from_ReviewGrid(i) Then
                            If saving_record = False Then Save_button.Enabled = True
                            Exit For
                        End If
                    Next
                End If
            End If
        Else
            Save_button.Enabled = False
        End If

        If edit_active = False Then
            If Review_DataTable.Rows.Count > 0 Then
                Edit_Last_button.Enabled = True
            Else
                Edit_Last_button.Enabled = False
            End If
        End If


        If set_tab_indicators(tab_index_enum.e_Sample) = True Then
            tab_indicator_ctrls(tab_index_enum.e_Sample).Visible = True
            NFC_button.Visible = False
        Else
            tab_indicator_ctrls(tab_index_enum.e_Sample).Visible = False
            NFC_button.Visible = True
            NFC_set_button_visibility()
        End If

        If set_tab_indicators(tab_index_enum.e_Specimen) = True Then
            tab_indicator_ctrls(tab_index_enum.e_Specimen).Visible = True
        Else
            tab_indicator_ctrls(tab_index_enum.e_Specimen).Visible = False
        End If

        If set_tab_indicators(tab_index_enum.e_VIE) = True Then
            tab_indicator_ctrls(tab_index_enum.e_VIE).Visible = True
        Else
            tab_indicator_ctrls(tab_index_enum.e_VIE).Visible = False
        End If


        If Not (IsNothing(sender)) Then
            display_bounds(sender, e)
        End If

        CommonTailored_chkFields(sender, e)

    End Sub


    Function chk_field(Optional ByVal fieldnum As Integer = -1) As Boolean


        ' individual field check

        Dim ok As Boolean = False

        If ((fieldnum < 0) Or (fieldnum > fctrl.GetUpperBound(0))) Then

            MsgBox("Err: Program Logic Error: ChkField fieldnum: " & fieldnum.ToString & vbNewLine & vbNewLine &
                   "Suggest Exiting Program")

            Return False : Exit Function '     bad call

        End If


        If fctrl(fieldnum).chk_field_Skip_StrucHiddenNote Then
            ok = True '                                                                                                                     ignore basic/hidden/notes structure fields
        ElseIf fctrl(fieldnum).chk_field_Override Then
            ok = True '                                                                                                                     field chk overridden
        ElseIf fctrl(fieldnum).Relation_failed Then
            ok = False '                                                                                                                     field chk overridden
        Else

            Select Case fctrl(fieldnum).CtrlType


                Case sys_ctrl_types_enum.e_c_dasa_ComboBox '                                                                                       ComboBox

                    ok = True

                    'If fctrl(fieldnum).ctl_ComboBox_dasa.SelectedIndex <0 Then
                    '    If fctrl(fieldnum).ctl_ComboBox_dasa.Items.Count > 0 Then
                    '        ok = False
                    '    End If
                    'ElseIf fctrl(fieldnum).Combo_Item_Inserted Then
                    '    If fctrl(fieldnum).ctl_ComboBox_dasa.SelectedIndex = 0 Then ok = True
                    'End If

                    Try
                        If (fctrl(fieldnum).ctl_ComboBox_dasa.SelectedIndex < 0) Then
                            If fctrl(fieldnum).ctl_ComboBox_dasa.Items.Count > 0 Then
                                ok = False
                            End If
                        ElseIf (((fctrl(fieldnum).Required_tmp = True) Or (fctrl(fieldnum).Required = True)) And
                                (fctrl(fieldnum).Combo_Items(fctrl(fieldnum).ctl_ComboBox_dasa.SelectedIndex).Trim.Length = 0)) Then
                            ok = False
                        ElseIf fctrl(fieldnum).Combo_Item_Inserted Then
                            If fctrl(fieldnum).ctl_ComboBox_dasa.SelectedIndex = 0 Then ok = True
                        End If
                    Catch ex As Exception

                    End Try



                Case sys_ctrl_types_enum.e_ComboBox '                                                                                       ComboBox

                    ok = True

                    'If fctrl(fieldnum).ctl_ComboBox.SelectedIndex < 0 Then
                    '    If fctrl(fieldnum).ctl_ComboBox.Items.Count > 0 Then
                    '        ok = False
                    '    End If
                    'ElseIf fctrl(fieldnum).Combo_Item_Inserted Then
                    '    If fctrl(fieldnum).ctl_ComboBox.SelectedIndex = 0 Then ok = True
                    'End If

                    Try
                        If (fctrl(fieldnum).ctl_ComboBox.SelectedIndex < 0) Then
                            If fctrl(fieldnum).ctl_ComboBox.Items.Count > 0 Then
                                ok = False
                            End If
                        ElseIf ((fctrl(fieldnum).Required_tmp = True) And
                                (fctrl(fieldnum).Combo_Items(fctrl(fieldnum).ctl_ComboBox.SelectedIndex).Trim.Length = 0)) Then
                            ok = False
                        ElseIf fctrl(fieldnum).Combo_Item_Inserted Then
                            If fctrl(fieldnum).ctl_ComboBox.SelectedIndex = 0 Then ok = True
                        End If
                    Catch ex As Exception

                    End Try



                Case sys_ctrl_types_enum.e_TextBox,
                     sys_ctrl_types_enum.e_c_dasa_NumericTextBox_Decimal,
                     sys_ctrl_types_enum.e_c_dasa_NumericTextBox_Integer '                                                              TextBox

                    ok = True

                    Dim ctrl_text = fctrl(fieldnum).Ctrl.Text.Trim

                    If (((fctrl(fieldnum).EmptyOK = True) And (fctrl(fieldnum).Required_tmp = False)) And (ctrl_text.Length <= 0)) Then
                        ok = True
                    Else
                        If ctrl_text.Length <= 0 Then
                            ok = False
                        Else
                            ok = True

                            If fctrl(fieldnum).ChkCharLenMin Then
                                If ctrl_text.Length < fctrl(fieldnum).MinCharLen Then ok = False
                            End If

                            If fctrl(fieldnum).ChkCharLenMax Then
                                If ctrl_text.Length > fctrl(fieldnum).MaxCharLen Then ok = False
                            Else
                                If ctrl_text.Length > 255 Then ok = False
                            End If

                            If fctrl(fieldnum).FieldIsNumeric Then
                                If Not (IsNumeric(ctrl_text)) Then ok = False
                            End If

                            If ((fctrl(fieldnum).ChkMinimum) Or (fctrl(fieldnum).ChkMaximum)) Then

                                If fctrl(fieldnum).FieldIsNumeric Then
                                    If Not (IsNumeric(ctrl_text)) Then
                                        ok = False
                                    Else
                                        Dim ctrl_dbl = CDbl(ctrl_text)

                                        If fctrl(fieldnum).ChkMinimum Then
                                            If ctrl_dbl < fctrl(fieldnum).MinValue Then ok = False
                                        End If

                                        If fctrl(fieldnum).ChkMaximum Then
                                            If ctrl_dbl > fctrl(fieldnum).MaxValue Then ok = False
                                        End If
                                    End If
                                Else

                                    If fctrl(fieldnum).ChkMinimum Then
                                        If ctrl_text < fctrl(fieldnum).Min_str Then ok = False
                                    End If

                                    If fctrl(fieldnum).ChkMaximum Then
                                        If ctrl_text > fctrl(fieldnum).Max_str Then ok = False
                                    End If

                                End If

                                If ctrl_text.Length < fctrl(fieldnum).MinCharLen Then ok = False

                            End If
                        End If

                        If fieldnum = FishTag_fctrl_indx Then
                            If Clear_DUP_active Then
                                ok = False
                            End If
                        End If
                    End If


                Case sys_ctrl_types_enum.e_DateTimePicker, sys_ctrl_types_enum.e_c_dasa_DateTimePicker '                                DateTimePicker

                    ok = True

                    Do
                        If ((fctrl(fieldnum).Required = False) And (fctrl(fieldnum).Required_tmp = False)) Then ok = True : Exit Do

                        Dim ctrl_value As Date = fctrl(fieldnum).ctl_DateTimePicker.Value

                        If ctrl_value = sys_default_date Then ok = False : Exit Do

                        'If ((ctrl_value.Hour = 0) And (ctrl_value.Minute = 0) And (ctrl_value.Second = 1)) Then ok = False : Exit Do
                        'If (ctrl_value.Second = 1) Then ok = False : Exit Do
                        If (ctrl_value.Minute = 1) Then
                            ok = False
                            Exit Do
                        End If

                        If fctrl(fieldnum).Default_SpecifiedInCtrlFile Then If ctrl_value = fctrl(fieldnum).Default_Date Then ok = True : Exit Do

                        If fctrl(fieldnum).ChkMinimum Then If ctrl_value < fctrl(fieldnum).MinDate Then ok = False : Exit Do

                        If fctrl(fieldnum).ChkMaximum Then If ctrl_value > fctrl(fieldnum).MaxDate Then ok = False : Exit Do

                        'If fctrl(fieldnum).Default_Date_quotidian > 0 Then If ctrl_value = quotidian_date(fctrl(fieldnum).Default_Date_quotidian) Then ok = True : Exit Do

                        'If fctrl(fieldnum).MinDate_quotidian > 0 Then If ctrl_value < quotidian_date(fctrl(fieldnum).MinDate_quotidian) Then ok = False : Exit Do

                        'If fctrl(fieldnum).MaxDate_quotidian > 0 Then If ctrl_value > quotidian_date(fctrl(fieldnum).MaxDate_quotidian, max:=True) Then ok = False : Exit Do



                    Loop Until True


                Case sys_ctrl_types_enum.e_RichTextBox '                                                                                    RichTextBox

                    ok = True

                Case Else

                    MsgBox("Err: Program Logic Error: ChkField CtrlType: " & fctrl(fieldnum).CtrlType.ToString & vbNewLine & vbNewLine &
                           "Suggest Exiting Program")

            End Select

        End If

        '                                                                                       ' set label underneath input field for OK (green); problem (red)
        If ok Then
            fctrl(fieldnum).chk_field_OK = True
            If Array.IndexOf(fdef_BasicStructure_indx, fieldnum) < 0 Then
                fctrl(fieldnum).ctl_LabelDesc.ForeColor = TextColor_Label_OK
                fctrl(fieldnum).ctl_LabelDesc.BorderStyle = BorderStyle_Label_OK
                fctrl_stars_labels(fieldnum).Visible = False
            End If
        Else
            fctrl(fieldnum).chk_field_OK = False
            If Array.IndexOf(fdef_BasicStructure_indx, fieldnum) < 0 Then
                fctrl(fieldnum).ctl_LabelDesc.ForeColor = TextColor_Label_Problem
                fctrl(fieldnum).ctl_LabelDesc.BorderStyle = BorderStyle_Label_Problem
                fctrl_stars_labels(fieldnum).Visible = Stars_Show
            End If
        End If

        Return ok
    End Function



    Private Sub chk_first_field_not_ok_focus(ByVal CtrlTabName_indx As Integer)

        If Form__main_init_in_progress() Then Exit Sub

        Const row_max_offset As Integer = 10 '  allows for slightly crooked offset in row of input fields

        chkFields()

        Dim x_lowest As Integer = 100000
        Dim y_lowest As Integer = 100000

        Dim i_hit As Integer = -1

        For i As Integer = 0 To fctrl.GetUpperBound(0)
            If fctrl(i).Ctrl.Visible Then
                If fctrl(i).chk_field_OK = False Then
                    If fctrl(i).CtrlTabName_indx = CtrlTabName_indx Then
                        Dim ScreenPos As Point = fctrl(i).Ctrl.PointToScreen(New Point(0, 0))
                        If (ScreenPos.Y <= y_lowest - (row_max_offset * 2)) Then ' higher row
                            i_hit = i
                            x_lowest = ScreenPos.X
                            y_lowest = ScreenPos.Y
                        ElseIf (ScreenPos.Y <= y_lowest + row_max_offset) Then '           same row 
                            If (ScreenPos.X <= x_lowest + row_max_offset) Then '           is left of current on same row
                                i_hit = i
                                x_lowest = ScreenPos.X
                                y_lowest = ScreenPos.Y
                            End If
                        End If
                    End If
                End If
            End If
        Next

        If i_hit >= 0 Then
            fctrl(i_hit).Ctrl.Focus()
        End If

    End Sub



    Private Sub Check_Field_Override(Optional sender As Object = Nothing, Optional e As EventArgs = Nothing) ' Handles --- Click on all star fields and all description fields

        If Form__main_init_in_progress() Then Exit Sub

        ' Console.WriteLine(DirectCast(sender, Control).Name.ToString)

        If ((My.Computer.Keyboard.AltKeyDown) Or
            (My.Computer.Keyboard.CtrlKeyDown) Or
            (Button.MouseButtons = MouseButtons.Right) Or
            (touch_Ctrl_on)) Then

            If touch_Ctrl_on Then touch_Ctrl_label_MouseDown() ' toggle ctrl button back off

            If Not IsNothing(sender) Then

                Dim fctrl_indx As Integer = fctrl_CtrlName_indx(sender)

                Try
                    fctrl(fctrl_indx).Ctrl.Focus()
                Catch ex As Exception
                End Try

                fctrl(fctrl_indx).chk_field_Override = Not fctrl(fctrl_indx).chk_field_Override

                If My.Computer.Keyboard.AltKeyDown Then
                    Try
                        If fctrl(fctrl_indx).chk_field_Override Then
                            fctrl(fctrl_indx).Ctrl.Text = "-999"
                            If ((fctrl(fctrl_indx).CtrlType = sys_ctrl_types_enum.e_ComboBox) Or (fctrl(fctrl_indx).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox)) Then
                                Dim missing_indx As Integer = -1
                                Try
                                    missing_indx = Array.IndexOf(fctrl(fctrl_indx).Combo_codes, "-999")
                                Catch ex As Exception
                                End Try
                                fctrl(fctrl_indx).ctl_ComboBox_dasa.SelectedIndex = missing_indx
                            End If
                        Else
                            If fctrl(fctrl_indx).Ctrl.Text.IndexOf("-999") >= 0 Then
                                fctrl(fctrl_indx).Ctrl.Text = ""
                            End If
                        End If
                    Catch ex As Exception
                    End Try
                End If

                If ((fctrl(fctrl_indx).CtrlType = sys_ctrl_types_enum.e_ComboBox) Or (fctrl(fctrl_indx).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox)) Then
                    fctrl(fctrl_indx).ctl_ComboBox_dasa.DroppedDown = False
                End If


                If fctrl(fctrl_indx).chk_field_Override Then
                    Cancel_Check_Field_Override_button.Visible = True
                Else
                    Check_Field_Override_arbitrate_visibility()
                End If

                chkFields()


                Try
                    fctrl(fctrl_indx).ctl_LabelDesc.Focus()
                Catch ex As Exception
                End Try

                Try
                    fctrl(fctrl_indx).Ctrl.Focus()
                Catch ex As Exception
                End Try

            End If
        Else

            If Not IsNothing(sender) Then

                Dim fctrl_indx As Integer = fctrl_CtrlName_indx(sender)

                Try
                    fctrl(fctrl_indx).Ctrl.Focus()
                    If SYS_Fields_ShiftKey_Allowed Then
                        If My.Computer.Keyboard.ShiftKeyDown Then
                            If My.Computer.Keyboard.ScrollLock Then
                                SYS_Fields_ON_radiobutton.Checked = Not SYS_Fields_ON_radiobutton.Checked
                                If SYS_Fields_EditingActive Then
                                    SYS_Fields_DisplayPanel_Fill()
                                Else
                                    SYS_Fields_Close_button_actions()
                                End If
                            End If
                        End If
                    End If
                Catch ex As Exception
                End Try

            End If

        End If

    End Sub


    Sub Check_Field_Override_arbitrate_visibility()
        Dim Cancel_Check_Field_Override_button_visible As Boolean = False
        For i As Integer = 0 To fctrl.GetUpperBound(0)
            If fctrl(i).chk_field_Override = True Then
                Cancel_Check_Field_Override_button_visible = True
                Exit For
            End If
        Next
        Cancel_Check_Field_Override_button.Visible = Cancel_Check_Field_Override_button_visible
    End Sub


    Private Sub Check_Field_Override_Clear(Optional groupbox_name_indx As GroupBoxNames_enum = GroupBoxNames_enum.e_nothing)

        If groupbox_name_indx = GroupBoxNames_enum.e_nothing Then

            For i As Integer = 0 To fctrl.GetUpperBound(0)
                fctrl(i).chk_field_Override = False
            Next

        Else

            For i As Integer = 0 To fctrl.GetUpperBound(0)
                If fctrl(i).CtrlGroupBoxName_indx = groupbox_name_indx Then fctrl(i).chk_field_Override = False
            Next

        End If

        Check_Field_Override_arbitrate_visibility()

        chkFields()
    End Sub


#End Region '                                                          Check Fields


#Region "Input Field Focus/Color" '                                     Input Field Focus/Color


    '                                                   sets background color and remembers last focused control

    Dim fctrl_last_focused_indx As Integer = -1

    Dim control_gotFocus_busy As Boolean = False

    Private Sub input_gotfocus(sender As System.Object, e As System.EventArgs)

        If Form__main_init_in_progress() Then Exit Sub

        control_gotFocus_busy = True

        Try
            If fctrl_last_focused_indx >= 0 Then
                fctrl(fctrl_last_focused_indx).Ctrl.BackColor = BackColor_Input_default '               input field back color - when not focused
                fctrl_focus_panels(fctrl_last_focused_indx).BorderStyle = BorderStyle.None
                fctrl_focus_panels(fctrl_last_focused_indx).BackColor = fctrl_focus_panels_parentColor(fctrl_last_focused_indx)
                If fctrl(fctrl_last_focused_indx).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox Then
                    fctrl(fctrl_last_focused_indx).ctl_ComboBox_dasa.DroppedDown = False
                ElseIf fctrl(fctrl_last_focused_indx).CtrlType = sys_ctrl_types_enum.e_ComboBox Then
                    fctrl(fctrl_last_focused_indx).ctl_ComboBox.DroppedDown = False
                End If
            End If
        Catch ex As Exception
        End Try

        Try
            If ((sender.GetType.ToString.ToUpper = "SYSTEM.WINDOWS.FORMS.COMBOBOX") Or
                (sender.GetType.ToString.ToUpper.IndexOf("C_DASA_COMBOBOX") >= 0)) Then
                DirectCast(sender, ComboBox).DroppedDown = False '                                      suppress standard comboBox drop down action,
            End If '                                                                                     handy for tabbing through
        Catch ex As Exception
        End Try

        display_bounds(sender, e)

        ActiveControl.BackColor = BackColor_Input_Active '                                              input field back color - when focused

        fctrl_last_focused_indx = fctrl_CtrlName_indx(sender)

        If Box_Show Then
            If fctrl_last_focused_indx >= 0 Then
                fctrl_focus_panels(fctrl_last_focused_indx).BorderStyle = BorderStyle.FixedSingle
                fctrl_focus_panels(fctrl_last_focused_indx).BackColor = SystemColors.GradientInactiveCaption
            End If
        End If

        If edit_active = False Then
            tab_fctrl_last_focused_indx(main__tabcontrol.SelectedIndex) = fctrl_last_focused_indx  '    remember last focused control
        End If '                                                                                        - for restore if overridden by intervening
        '                                                                                                 edit on another record


        SYS_Fields_DisplayPanel_Fill(fctrl_last_focused_indx)

        control_gotFocus_busy = False
    End Sub


    Dim control_lostFocus_busy As Boolean = False

    Private Sub input_lostfocus(sender As System.Object, e As System.EventArgs)

        If Form__main_init_in_progress() Then Exit Sub

        control_lostFocus_busy = True

        Try
            If fctrl_last_focused_indx >= 0 Then
                fctrl(fctrl_last_focused_indx).Ctrl.BackColor = BackColor_Input_default '               input field back color - when not focused
                ' fctrl_focus_panels(fctrl_last_focused_indx).Visible = False
                fctrl_focus_panels(fctrl_last_focused_indx).BorderStyle = BorderStyle.None
                Try
                    If fctrl(fctrl_last_focused_indx).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox Then
                        fctrl(fctrl_last_focused_indx).ctl_ComboBox_dasa.DroppedDown = False
                    ElseIf fctrl(fctrl_last_focused_indx).CtrlType = sys_ctrl_types_enum.e_ComboBox Then
                        fctrl(fctrl_last_focused_indx).ctl_ComboBox.DroppedDown = False
                    End If
                Catch ex As Exception
                End Try
            End If
        Catch ex As Exception
        End Try

        control_lostFocus_busy = False
    End Sub


#End Region '                                               Input Field Focus/Color


#Region "Display Field Bounds" '                                        Display Field Bounds


    ' display maximum value for numeric fields, simply content for any other field
    Sub display_bounds(Optional sender As System.Object = Nothing, Optional e As System.EventArgs = Nothing)

        If ((main__tabcontrol_TabPages_LastFocused <> tab_index_enum.e_Sample) And (main__tabcontrol_TabPages_LastFocused <> tab_index_enum.e_Specimen)) Then Exit Sub

        If Form__main_init_in_progress() Then Exit Sub

        Try

            Dim currentControlnum As Integer = fctrl_CtrlName_indx(ActiveControl.Name)                          ' get input_controls index from active control

            If ((currentControlnum < 0) Or (currentControlnum > fctrl_CtrlNames.GetUpperBound(0))) Then        ' outside of defined names, EXIT
                For i As Integer = 0 To 1
                    global_displayBounds_richtextboxes(i).Text = ""
                    global_displayBounds_richtextboxes(i).BackColor = BackColor_InputDisplayBounds_Invisible
                    global_displayBounds_richtextboxes(i).BorderStyle = BorderStyle_InputDisplayBounds_Invisible
                Next
                Exit Sub
            End If

            '                                                                           ' display label text from indicator label (underneath current input control)
            '                                                                           '    and current text in active input control

            Dim displayBounds_labels_indx As Integer = 0


            If fctrl(currentControlnum).CtrlGroupBoxName_indx = GroupBoxNames_enum.e_Sample_groupbox Then
                displayBounds_labels_indx = 0
            ElseIf fctrl(currentControlnum).CtrlGroupBoxName_indx = GroupBoxNames_enum.e_Specimen_groupbox Then
                displayBounds_labels_indx = 1
            Else
                MsgBox("Err: Program Logic Error: 'display_bounds' field missing Sample / Specimen groupbox: " & fctrl(currentControlnum).FieldName,
                       MsgBoxStyle.Critical)
            End If


            global_displayBounds_richtextboxes(displayBounds_labels_indx).Text = fctrl(currentControlnum).field_DisplayBounds_TopLine & vbNewLine _
                                                                               & "->" & fctrl(currentControlnum).Ctrl.Text & "<-" & vbNewLine _
                                                                               & fctrl(currentControlnum).field_DisplayBounds_BottomLine


            '                                                                           ' set label underneath input field for OK (light green); problem (light red)
            '                                                                           '                                          {Is light red the same as Pink ?}
            If fctrl(currentControlnum).chk_field_OK Then
                global_displayBounds_richtextboxes(displayBounds_labels_indx).BackColor = BackColor_InputDisplayBounds_OK
                global_displayBounds_richtextboxes(displayBounds_labels_indx).BorderStyle = BorderStyle_InputDisplayBounds_OK
            Else
                global_displayBounds_richtextboxes(displayBounds_labels_indx).BackColor = BackColor_InputDisplayBounds_Problem
                global_displayBounds_richtextboxes(displayBounds_labels_indx).BorderStyle = BorderStyle_InputDisplayBounds_Problem
            End If

        Catch ex As Exception
        End Try


    End Sub

#End Region '                                                  Display Field Bounds


#Region "Field Additional Handlers" '                                   Field Additional Handlers

    Dim fctrl_add_handlers_Check_Field_Override_first_call As Boolean = True
    Private Sub fctrl_add_handlers_Check_Field_Override()

        If fctrl_add_handlers_Check_Field_Override_first_call = False Then Exit Sub ' only execute once during life of program

        fctrl_add_handlers_Check_Field_Override_first_call = False

        For i As Integer = 0 To fctrl.GetUpperBound(0)

            Try
                AddHandler fctrl(i).ctl_LabelDesc.MouseDown, AddressOf Check_Field_Override
            Catch ex As Exception
                ControlFile_func_Array_Parse_Err_Prompt(errNum:=-221, errMsg:="Err: fctrl_add_handlers_Check_Field_Override: " & fctrl(i).FieldName & " Unable to AddHandler Click to ctl_LabelDesc")
            End Try

            Try
                AddHandler fctrl_stars_labels(i).MouseDown, AddressOf Check_Field_Override
            Catch ex As Exception
                ControlFile_func_Array_Parse_Err_Prompt(errNum:=-221, errMsg:="Err: fctrl_add_handlers_Check_Field_Override: " & fctrl(i).FieldName & " Unable to AddHandler Click to fctrl_stars_labels")
            End Try

            Try
                AddHandler fctrl_focus_panels(i).MouseDown, AddressOf Check_Field_Override
            Catch ex As Exception
                ControlFile_func_Array_Parse_Err_Prompt(errNum:=-221, errMsg:="Err: fctrl_add_handlers_Check_Field_Override: " & fctrl(i).FieldName & " Unable to AddHandler Click to fctrl_focus_panels")
            End Try

        Next

    End Sub


    Private Sub fctrl_add_handlers()

        For i As Integer = 0 To fctrl.GetUpperBound(0)

            Try
                AddHandler fctrl(i).Ctrl.MouseDown, AddressOf Check_Field_Override
            Catch ex As Exception
                ControlFile_func_Array_Parse_Err_Prompt(errNum:=-221, errMsg:="Err: Control_File_Array_Parse: TextField: " & fctrl(i).FieldName & " Unable to AddHandler Mouse Down")
            End Try


            Try
                AddHandler fctrl(i).Ctrl.GotFocus, AddressOf input_gotfocus
            Catch ex As Exception
                ControlFile_func_Array_Parse_Err_Prompt(errNum:=-221, errMsg:="Err: Control_File_Array_Parse: TextField: " & fctrl(i).FieldName & " Unable to AddHandler Got Focus")
            End Try


            Try
                AddHandler fctrl(i).Ctrl.LostFocus, AddressOf input_lostfocus
            Catch ex As Exception
                ControlFile_func_Array_Parse_Err_Prompt(errNum:=-221, errMsg:="Err: Control_File_Array_Parse: TextField: " & fctrl(i).FieldName & " Unable to AddHandler Lost Focus")
            End Try


            Try
                AddHandler fctrl(i).Ctrl.PreviewKeyDown, AddressOf Keyboard_Intercept_actions_preview_key
            Catch ex As Exception
                ControlFile_func_Array_Parse_Err_Prompt(errNum:=-221, errMsg:="Err: Control_File_Array_Parse: TextField: " & fctrl(i).FieldName & " Unable to AddHandler Preview Key")
            End Try



            Select Case fctrl(i).CtrlType

                Case sys_ctrl_types_enum.e_TextBox,
                     sys_ctrl_types_enum.e_c_dasa_NumericTextBox_Decimal,
                     sys_ctrl_types_enum.e_c_dasa_NumericTextBox_Integer

                    Try
                        AddHandler fctrl(i).Ctrl.TextChanged, AddressOf input_TextChanged
                    Catch ex As Exception
                        ControlFile_func_Array_Parse_Err_Prompt(errNum:=-222, errMsg:="Err: Control_File_Array_Parse: TextField: " & fctrl(i).FieldName & " Unable to AddHandler Text Changed")
                    End Try


                Case sys_ctrl_types_enum.e_c_dasa_ComboBox

                    Try
                        AddHandler fctrl(i).ctl_ComboBox_dasa.SelectedIndexChanged, AddressOf input_TextChanged
                    Catch ex As Exception
                        ControlFile_func_Array_Parse_Err_Prompt(errNum:=-223, errMsg:="Err: Control_File_Array_Parse: ComboBox Field: " & fctrl(i).FieldName & " Unable to AddHandler Text Changed")
                    End Try

                Case sys_ctrl_types_enum.e_ComboBox

                    Try
                        AddHandler fctrl(i).ctl_ComboBox.SelectedIndexChanged, AddressOf input_TextChanged
                    Catch ex As Exception
                        ControlFile_func_Array_Parse_Err_Prompt(errNum:=-223, errMsg:="Err: Control_File_Array_Parse: ComboBox Field: " & fctrl(i).FieldName & " Unable to AddHandler Text Changed")
                    End Try


                Case sys_ctrl_types_enum.e_DateTimePicker, sys_ctrl_types_enum.e_c_dasa_DateTimePicker

                    Try
                        AddHandler fctrl(i).ctl_DateTimePicker_dasa.ValueChanged, AddressOf input_TextChanged
                    Catch ex As Exception
                        ControlFile_func_Array_Parse_Err_Prompt(errNum:=-224, errMsg:="Err: Control_File_Array_Parse: DateTimePicker Field: " & fctrl(i).FieldName & " Unable to AddHandler Text Changed")
                    End Try


                Case Else
                    ' nothing

            End Select

        Next

    End Sub


    Private Sub fctrl_remove_handlers()

        For i As Integer = 0 To fctrl.GetUpperBound(0)

            Try
                If Not IsNothing(fctrl(i).Ctrl) Then
                    RemoveHandler fctrl(i).Ctrl.GotFocus, AddressOf input_gotfocus
                End If
            Catch ex As Exception
                ' ControlFile_func_Array_Parse_Err_Prompt(errNum:=-221, errMsg:="Err: Control_File_Array_Parse: TextField: " & fctrl(i).FieldName & " Unable to AddHandler Text Changed")
            End Try


            Try
                If Not IsNothing(fctrl(i).Ctrl) Then
                    RemoveHandler fctrl(i).Ctrl.GotFocus, AddressOf input_lostfocus
                End If
            Catch ex As Exception
                ' ControlFile_func_Array_Parse_Err_Prompt(errNum:=-221, errMsg:="Err: Control_File_Array_Parse: TextField: " & fctrl(i).FieldName & " Unable to AddHandler Text Changed")
            End Try


            Try
                If Not IsNothing(fctrl(i).Ctrl) Then
                    RemoveHandler fctrl(i).Ctrl.PreviewKeyDown, AddressOf Keyboard_Intercept_actions_preview_key
                End If
            Catch ex As Exception
                ' ControlFile_func_Array_Parse_Err_Prompt(errNum:=-221, errMsg:="Err: Control_File_Array_Parse: TextField: " & fctrl(i).FieldName & " Unable to AddHandler Text Changed")
            End Try



            Select Case fctrl(i).CtrlType

                Case sys_ctrl_types_enum.e_TextBox,
                     sys_ctrl_types_enum.e_c_dasa_NumericTextBox_Decimal,
                     sys_ctrl_types_enum.e_c_dasa_NumericTextBox_Integer

                    Try
                        RemoveHandler fctrl(i).Ctrl.TextChanged, AddressOf input_TextChanged
                    Catch ex As Exception
                        'ControlFile_func_Array_Parse_Err_Prompt(errNum:=-221, errMsg:="Err: Control_File_Array_Parse: TextField: " & fctrl(i).FieldName & " Unable to RemoveHandler Text Changed")
                    End Try


                Case sys_ctrl_types_enum.e_c_dasa_ComboBox

                    Try
                        RemoveHandler fctrl(i).ctl_ComboBox_dasa.SelectedIndexChanged, AddressOf input_TextChanged
                    Catch ex As Exception
                        ' ControlFile_func_Array_Parse_Err_Prompt(errNum:=-222, errMsg:="Err: Control_File_Array_Parse: ComboBox Field: " & fctrl(i).FieldName & " Unable to RemoveHandler Text Changed")
                    End Try


                Case sys_ctrl_types_enum.e_ComboBox

                    Try
                        RemoveHandler fctrl(i).ctl_ComboBox.SelectedIndexChanged, AddressOf input_TextChanged
                    Catch ex As Exception
                        'ControlFile_func_Array_Parse_Err_Prompt(errNum:=-222, errMsg:="Err: Control_File_Array_Parse: ComboBox Field: " & fctrl(i).FieldName & " Unable to RemoveHandler Text Changed")
                    End Try


                Case sys_ctrl_types_enum.e_DateTimePicker, sys_ctrl_types_enum.e_c_dasa_DateTimePicker

                    Try
                        RemoveHandler fctrl(i).ctl_DateTimePicker_dasa.ValueChanged, AddressOf input_TextChanged
                    Catch ex As Exception
                        'ControlFile_func_Array_Parse_Err_Prompt(errNum:=-222, errMsg:="Err: Control_File_Array_Parse: DateTimePicker Field: " & fctrl(i).FieldName & " Unable to RemoveHandler Text Changed")
                    End Try


                Case Else
                    ' nothing

            End Select

        Next

    End Sub



#End Region '                                             Field Additional Handlers


#Region "GUI fields - Get/Put/Clear/Default/New" '                      GUI fields - Get/Put/Clear

    Private Sub set_First_Defaults_Discovered_Fields()

        For i As Integer = 0 To fctrl.GetUpperBound(0)
            If Array.IndexOf(fdef_BasicStructure_indx, i) < 0 Then
                clear_Field(i, ok_to_Clear_override:=True)
            End If
        Next

    End Sub


    ' pulls text from fctrl (mirrors screen input fields) and returns in output array; gets Species code from Species_combobox
    Private Sub gui_fields_get_from_fctrl(ByRef outputArray() As String)

        ReDim outputArray(output_field_cnt_indx)

        For i As Integer = 0 To fctrl.GetUpperBound(0)

            If True Then ' ((NFC_button_active = False) Or
                '(fctrl(i).CtrlGroupBoxName_indx <> GroupBoxNames_enum.e_Specimen_groupbox)) Then

                Try

                    If fctrl(i).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox Then

                        If (fctrl(i).Combo_Item_Inserted) Then
                            If (fctrl(i).ctl_ComboBox_dasa.SelectedIndex <= 0) Then
                                outputArray(i) = fctrl(i).Combo_Item_Inserted_Code
                                outputArray(fctrl(i).Combo_OutputFieldDescrip_indx) = fctrl(i).Combo_Item_Inserted_Descrip
                            Else
                                outputArray(i) = fctrl(i).Combo_codes(fctrl(i).ctl_ComboBox.SelectedIndex - 1)
                                outputArray(fctrl(i).Combo_OutputFieldDescrip_indx) = fctrl(i).Combo_descrips(fctrl(i).ctl_ComboBox_dasa.SelectedIndex - 1)
                            End If
                        Else
                            If fctrl(i).ctl_ComboBox_dasa.SelectedIndex >= 0 Then
                                outputArray(i) = fctrl(i).Combo_codes(fctrl(i).ctl_ComboBox_dasa.SelectedIndex)
                                outputArray(fctrl(i).Combo_OutputFieldDescrip_indx) = fctrl(i).Combo_descrips(fctrl(i).ctl_ComboBox_dasa.SelectedIndex)
                            Else
                                outputArray(i) = ""
                                outputArray(fctrl(i).Combo_OutputFieldDescrip_indx) = ""
                            End If
                        End If

                    ElseIf fctrl(i).CtrlType = sys_ctrl_types_enum.e_ComboBox Then

                        If (fctrl(i).Combo_Item_Inserted) Then
                            If (fctrl(i).ctl_ComboBox.SelectedIndex <= 0) Then
                                outputArray(i) = fctrl(i).Combo_Item_Inserted_Code
                                outputArray(fctrl(i).Combo_OutputFieldDescrip_indx) = fctrl(i).Combo_Item_Inserted_Descrip
                            Else
                                outputArray(i) = fctrl(i).Combo_codes(fctrl(i).ctl_ComboBox.SelectedIndex - 1)
                                outputArray(fctrl(i).Combo_OutputFieldDescrip_indx) = fctrl(i).Combo_descrips(fctrl(i).ctl_ComboBox.SelectedIndex - 1)
                            End If
                        Else
                            If fctrl(i).ctl_ComboBox.SelectedIndex >= 0 Then
                                outputArray(i) = fctrl(i).Combo_codes(fctrl(i).ctl_ComboBox.SelectedIndex)
                                outputArray(fctrl(i).Combo_OutputFieldDescrip_indx) = fctrl(i).Combo_descrips(fctrl(i).ctl_ComboBox.SelectedIndex)
                            Else
                                outputArray(i) = ""
                                outputArray(fctrl(i).Combo_OutputFieldDescrip_indx) = ""
                            End If
                        End If


                    ElseIf ((fctrl(i).CtrlType = sys_ctrl_types_enum.e_DateTimePicker) Or
                                (fctrl(i).CtrlType = sys_ctrl_types_enum.e_c_dasa_DateTimePicker)) Then

                        outputArray(i) = fctrl(i).ctl_DateTimePicker.Value.ToString("MM/dd/yyyy HH:mm")

                    Else
                        outputArray(i) = fctrl(i).Ctrl.Text.Trim
                    End If

                Catch ex As Exception
                End Try

            End If
        Next

    End Sub


    Private Sub gui_fields_put_to_fctrl_Screen_Combo_Item_DeInsert(Optional ByVal fieldnum As Integer = Integer.MinValue)

        Dim i As Integer = 0
        Dim i_begin As Integer = 0
        Dim i_end As Integer = fctrl.GetUpperBound(0)

        If fieldnum <> Integer.MinValue Then
            i_begin = fieldnum
            i_end = fieldnum
        End If

        For i = i_begin To i_end
            If fctrl(i).Combo_Item_Inserted Then
                fctrl(i).ctl_ComboBox.Items.Clear()
                fctrl(i).ctl_ComboBox.Items.AddRange(fctrl(i).Combo_Items)
                fctrl(i).Combo_Item_Inserted = False
                fctrl(i).Combo_Item_Inserted_Code = ""
                fctrl(i).Combo_Item_Inserted_Descrip = ""
            End If
        Next

    End Sub


    ' fills screen input fields from string values in input array;
    Private Sub gui_fields_put_to_fctrl_Screen(ByVal inputArray() As String)

        gui_fields_put_to_fctrl_Screen_Combo_Item_DeInsert()

        For i As Integer = 0 To fctrl.GetUpperBound(0)

            fctrl(i).Ctrl.Text = inputArray(i)

            If (fctrl(i).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox) Then

                fctrl(i).Combo_Item_Inserted = False

                If ((gui_fields_restore_active = True) Or (Array.IndexOf(fctrl(i).Combo_codes, inputArray(i)) >= 0)) Then
                    fctrl(i).ctl_ComboBox_dasa.SelectedIndex = Array.IndexOf(fctrl(i).Combo_codes, inputArray(i))
                Else
                    fctrl(i).Combo_Item_Inserted = True
                    fctrl(i).Combo_Item_Inserted_Code = inputArray(i).Trim
                    fctrl(i).Combo_Item_Inserted_Descrip = inputArray(fctrl(i).Combo_OutputFieldDescrip_indx).Trim
                    fctrl(i).ctl_ComboBox_dasa.Items.Insert(0, fctrl(i).Combo_Item_Inserted_Code & " " & fctrl(i).Combo_Item_Inserted_Descrip)
                    fctrl(i).ctl_ComboBox_dasa.SelectedIndex = 0
                End If

            ElseIf (fctrl(i).CtrlType = sys_ctrl_types_enum.e_ComboBox) Then

                fctrl(i).Combo_Item_Inserted = False

                If ((gui_fields_restore_active = True) Or (Array.IndexOf(fctrl(i).Combo_codes, inputArray(i)) >= 0)) Then
                    fctrl(i).ctl_ComboBox.SelectedIndex = Array.IndexOf(fctrl(i).Combo_codes, inputArray(i))
                Else
                    fctrl(i).Combo_Item_Inserted = True
                    fctrl(i).Combo_Item_Inserted_Code = inputArray(i).Trim
                    fctrl(i).Combo_Item_Inserted_Descrip = inputArray(fctrl(i).Combo_OutputFieldDescrip_indx).Trim
                    fctrl(i).ctl_ComboBox.Items.Insert(0, fctrl(i).Combo_Item_Inserted_Code & " " & fctrl(i).Combo_Item_Inserted_Descrip)
                    fctrl(i).ctl_ComboBox.SelectedIndex = 0
                End If

            ElseIf ((fctrl(i).CtrlType = sys_ctrl_types_enum.e_DateTimePicker) Or
                    (fctrl(i).CtrlType = sys_ctrl_types_enum.e_c_dasa_DateTimePicker)) Then
                Try
                    fctrl(i).ctl_DateTimePicker.Value = Date.Parse(inputArray(i))
                Catch ex As Exception
                    Try
                        fctrl(i).ctl_DateTimePicker.Value = fctrl(i).Default_Date
                    Catch ex2 As Exception
                        MsgBox("Error: DateTimeSelector not accepting date in: " & fdef_str(i), MsgBoxStyle.Critical)
                    End Try
                End Try
            End If

        Next

        chkFields()

    End Sub


    ' saves current screen input field user input values, and current field with focus
    Private Sub gui_fields_save_temp()
        tab_fctrl_last_focused_indx.CopyTo(tab_fctrl_last_focused_indx_restore, 0)
        gui_fields_get_from_fctrl(field_values_from_GUI_tmp_buffer)
    End Sub


    ' restores previously saved screen input field user input values, and current field with focus
    Dim gui_fields_restore_active As Boolean = False
    Private Sub gui_fields_restore()
        gui_fields_restore_active = True
        Try
            fctrl(tab_fctrl_last_focused_indx_restore(main__tabcontrol.SelectedIndex)).Ctrl.Focus()
        Catch ex As Exception
        End Try
        gui_fields_put_to_fctrl_Screen(field_values_from_GUI_tmp_buffer)
        gui_fields_restore_active = False
    End Sub


    ' clears non-sticky fields, and sets focus to BranchialArchID_comboBox
    Private Sub clear()

        Form__main_init_in_progress_Exception = True
        Do
            clear_Field_All_ON = True

            clear_Sample()

            clear_Field_All_ON = False

            chkFields()

        Loop Until True
        Form__main_init_in_progress_Exception = False

    End Sub


    Sub clear_GroupBox_fields(ByVal GroupBoxNames_enum_val As Integer)
        For i As Integer = 0 To fctrl.GetUpperBound(0)
            If fctrl(i).CtrlGroupBoxName_indx = GroupBoxNames_enum_val Then
                fctrl((i)).Required_tmp = False
                fctrl((i)).Relation_failed = False
                clear_Field(i)
            End If
        Next
    End Sub


    Private Sub clear_Sample()

        gui_fields_put_to_fctrl_Screen_Combo_Item_DeInsert()

        Check_Field_Override_Clear()

        clear_GroupBox_fields(GroupBoxNames_enum.e_Sample_groupbox)

        Sample_ID_textbox.Text = Create_Sample_ID()

        CommonTailored_Clear_Sample()

        clear_Specimen()

    End Sub


    Private Sub clear_Specimen()

        gui_fields_put_to_fctrl_Screen_Combo_Item_DeInsert()

        Check_Field_Override_Clear(GroupBoxNames_enum.e_Specimen_groupbox)

        clear_GroupBox_fields(GroupBoxNames_enum.e_Specimen_groupbox)

        '   MarkStrata_Clear_For_New_Specimen()

        clear_VIE()

        'clear_Replicates()

        Batch_Cnt_Done()


        ' *** Tailored

        CommonTailored_Clear_Specimen()

        If Not NFC_button_active Then NFC_get_current_values()

        chkFields()
    End Sub


    Private Sub clear_VIE()

        gui_fields_put_to_fctrl_Screen_Combo_Item_DeInsert()

        Check_Field_Override_Clear(GroupBoxNames_enum.e_VIE_groupbox)

        clear_GroupBox_fields(GroupBoxNames_enum.e_VIE_groupbox)

        VIE_Satisfied = False
        VIE_Mark_Strata_suggest = False
        tab_indicator_ctrls(tab_index_enum.e_VIE).Visible = False

        chkFields()
    End Sub




    'Private Sub Clear_Replicate_button_Click(sender As Object, e As EventArgs) Handles Clear_Replicate_button.Click
    '    clear_Replicates()
    'End Sub

    'Private Sub clear_Replicates()
    '    For i As Integer = 0 To Replicate_Controls_NotSticky.GetUpperBound(0)
    '        clear_Field(Replicate_Controls_NotSticky(i))
    '    Next

    '    chkFields()
    'End Sub



    Private Sub clear_Field(ByVal fctrl_index As Integer, Optional ByVal ok_to_Clear_override As Boolean = False)
        clear_Field_ON = True


        If fctrl(fctrl_index).ok_to_Clear Or ok_to_Clear_override Then

            Try
                If (fctrl(fctrl_index).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox) Then

                    Try
                        fctrl(fctrl_index).ctl_ComboBox_dasa.DroppedDown = False

                        If fctrl(fctrl_index).Default_SpecifiedInCtrlFile Then
                            fctrl(fctrl_index).ctl_ComboBox_dasa.SelectedIndex = fctrl(fctrl_index).Default_Combo_index
                            fctrl(fctrl_index).Ctrl.Text = fctrl(fctrl_index).Default_Combo_str
                        Else
                            fctrl(fctrl_index).ctl_ComboBox_dasa.SelectedIndex = -1
                            fctrl(fctrl_index).Ctrl.Text = ""
                        End If

                        If fctrl(fctrl_index).Default_Combo_index < 0 Then
                        Else
                        End If
                    Catch ex As Exception

                    End Try

                ElseIf (fctrl(fctrl_index).CtrlType = sys_ctrl_types_enum.e_ComboBox) Then

                    fctrl(fctrl_index).ctl_ComboBox.DroppedDown = False

                    If fctrl(fctrl_index).Default_SpecifiedInCtrlFile Then
                        fctrl(fctrl_index).ctl_ComboBox.SelectedIndex = fctrl(fctrl_index).Default_Combo_index
                        fctrl(fctrl_index).Ctrl.Text = fctrl(fctrl_index).Default_Combo_str
                    Else
                        fctrl(fctrl_index).ctl_ComboBox.SelectedIndex = -1
                        fctrl(fctrl_index).Ctrl.Text = ""
                    End If

                    If fctrl(fctrl_index).Default_Combo_index < 0 Then
                    Else
                    End If

                ElseIf ((fctrl(fctrl_index).CtrlType = sys_ctrl_types_enum.e_DateTimePicker) Or
                            (fctrl(fctrl_index).CtrlType = sys_ctrl_types_enum.e_c_dasa_DateTimePicker)) Then

                    'If fctrl(fctrl_index).Default_SpecifiedInCtrlFile Then
                    '    If fctrl(fctrl_index).Date_ResetTimeOnly Then
                    '        Dim dateTime As Date = fctrl(fctrl_index).ctl_DateTimePicker.Value
                    '        If dateTime.Date <> sys_default_date Then
                    '            fctrl(fctrl_index).ctl_DateTimePicker.Value = dateTime.Date + New TimeSpan(0, 0, 1)
                    '        Else
                    '            fctrl(fctrl_index).ctl_DateTimePicker.Value = fctrl(fctrl_index).Default_Date
                    '        End If
                    '    Else
                    '        fctrl(fctrl_index).ctl_DateTimePicker.Value = fctrl(fctrl_index).Default_Date
                    '    End If
                    'Else
                    '    If fctrl(fctrl_index).Date_ResetTimeOnly Then
                    '        ' JCM_LCR tailored request: clear time but not date.
                    '        Dim dateTime As Date = fctrl(fctrl_index).ctl_DateTimePicker.Value
                    '        fctrl(fctrl_index).ctl_DateTimePicker.Value = dateTime.Date + New TimeSpan(0, 0, 1)
                    '    Else
                    '        fctrl(fctrl_index).ctl_DateTimePicker.Value = sys_default_date + New TimeSpan(0, 0, 1)
                    '    End If
                    'End If


                    'If fctrl(fctrl_index).Default_SpecifiedInCtrlFile Then
                    '    fctrl(fctrl_index).ctl_DateTimePicker.Value = fctrl(fctrl_index).Default_Date
                    'Else
                    '    If fctrl(fctrl_index).Date_ResetTimeOnly Then
                    '        ' JCM_LCR tailored request: clear time but not date.
                    '        Dim dateTime As Date = fctrl(fctrl_index).ctl_DateTimePicker.Value
                    '        fctrl(fctrl_index).ctl_DateTimePicker.Value = dateTime.Date + New TimeSpan(0, 0, 1)
                    '    Else
                    '        fctrl(fctrl_index).ctl_DateTimePicker.Value = sys_default_date_01
                    '    End If
                    'End If



                    If fctrl(fctrl_index).Date_ResetTimeOnly Then
                        Dim dateTime As Date = fctrl(fctrl_index).ctl_DateTimePicker.Value
                        If ((fctrl(fctrl_index).Default_SpecifiedInCtrlFile) And ((dateTime <> sys_default_date) And (dateTime <> sys_default_date_01))) Then
                            fctrl(fctrl_index).ctl_DateTimePicker.Value = dateTime.Date + New TimeSpan(0, 1, 0)
                        Else
                            If fctrl(fctrl_index).Default_SpecifiedInCtrlFile Then
                                fctrl(fctrl_index).ctl_DateTimePicker.Value = fctrl(fctrl_index).Default_Date
                            Else
                                fctrl(fctrl_index).ctl_DateTimePicker.Value = sys_default_date_01
                            End If
                        End If

                    ElseIf fctrl(fctrl_index).Default_SpecifiedInCtrlFile Then
                        fctrl(fctrl_index).ctl_DateTimePicker.Value = fctrl(fctrl_index).Default_Date
                    Else
                        fctrl(fctrl_index).ctl_DateTimePicker.Value = sys_default_date_01
                    End If



                Else

                    If fctrl(fctrl_index).Default_SpecifiedInCtrlFile Then
                        fctrl(fctrl_index).Ctrl.Text = fctrl(fctrl_index).Default_Str
                    Else
                        fctrl(fctrl_index).Ctrl.Text = ""
                    End If

                End If

                chk_field(fctrl_index)

                application_doevents()
            Catch ex As Exception
                MsgBox("Err: Unable to clear field: " & fctrl(fctrl_index).FieldName, MsgBoxStyle.Critical)
            End Try

        End If


        clear_Field_ON = False
    End Sub



#End Region '                                GUI fields - Get/Put/Clear


#Region "Grid Fields" '                                                 Grid Fields - Get/Put


    ' copies grid fields to output array, and sets flag for 'editing_deleted_record' (editing deleted record activates SAVE button without field change detection - sort of a restore feature)
    Private Sub Review_grid_get_row(ByRef outputArray() As String, Optional ByVal gridview_rowNum As Integer = -1,
                                    Optional ByRef outputArray_rownum As Integer = -1,
                                    Optional ByRef outputArray_nix As Boolean = False,
                                    Optional ByVal outputArray_beginningElement As Integer = 0)

        If gridview_rowNum = -1 Then
            gridview_rowNum = Review_dataGridView.Rows.Count - 1
        End If
        If gridview_rowNum < 0 Then Exit Sub

        Dim datatable_rownum As Integer = CInt(Review_dataGridView.Rows(gridview_rowNum).Cells(gridviewCell_rownum).Value) - 1

        Dim dataTableItems() As Object = Review_DataTable.Rows(datatable_rownum).ItemArray

        outputArray_rownum = CInt(dataTableItems(datatableCell_rownum))
        outputArray_nix = CBool(dataTableItems(datatableCell_nix))

        ReDim outputArray(outputArray_beginningElement + (dataTableItems.GetUpperBound(0) - datatableCell_SkipToDataCell))

        Dim outputArray_indx As Integer = outputArray_beginningElement - 1
        For i As Integer = datatableCell_SkipToDataCell To dataTableItems.GetUpperBound(0)
            outputArray_indx += 1
            If outputArray_indx <= fdef_ord2_upperbound0 Then

                If Not (IsDBNull(dataTableItems(i))) Then
                    outputArray(fdef_ord2(outputArray_indx)) = CStr(dataTableItems(i))
                Else
                    outputArray(fdef_ord2(outputArray_indx)) = ""
                End If

            Else

                If Not (IsDBNull(dataTableItems(i))) Then
                    outputArray(outputArray_indx) = CStr(dataTableItems(i))
                Else
                    outputArray(outputArray_indx) = ""
                End If

            End If

        Next


        If (IsDBNull(dataTableItems(datatableCell_RECMOD))) Then
            editing_deleted_record = False
        ElseIf CStr(dataTableItems(datatableCell_RECMOD)).IndexOf(recmod_DELETE_str) >= 0 Then
            editing_deleted_record = True
        Else
            editing_deleted_record = False
        End If

    End Sub


    ' copies input array to Review grid, hides any row with same record ID if 'Nixed_Hide_radioButton' is checked, fills 'last_saved' buffer
    Private Sub Review_grid_add_row(ByVal inputArray() As String,
                                    Optional ByVal delete_record As Boolean = False) ',
        '                           Optional ByRef out_datatable_rownum As Integer = -1,
        '                           Optional ByVal inputArray_beginningElement As Integer = 0)

        If IsNothing(inputArray) Then Exit Sub

        Dim inputArray_beginningElement As Integer = 0

        If delete_record = False Then
            ' save in last_saved_buffer
            ReDim field_values_LastSaved(inputArray.GetUpperBound(0) - inputArray_beginningElement)
            Array.Copy(inputArray, inputArray_beginningElement, field_values_LastSaved, 0, (inputArray.Length - inputArray_beginningElement))
        End If



        Dim datatableCells_indx As Integer = datatableCell_SkipToDataCell - 1

        If ((inputArray.Length + inputArray_beginningElement) = datatableCells.Length) Then '               passed full data row array
            Array.Copy(inputArray, 0, datatableCells, 0, inputArray.Count)

            ' Try
            Dim input_i_plus_begining As Integer = 0
            Dim inputArray_element_str As String = ""

            For i As Integer = inputArray_beginningElement To fdef_ord2.GetUpperBound(0) ' inputArray.GetUpperBound(0)
                datatableCells_indx += 1
                input_i_plus_begining = i + inputArray_beginningElement
                datatableCells(datatableCells_indx) = inputArray(fdef_ord2(input_i_plus_begining))
            Next
            'Catch ex As Exception
            'End Try
        Else '                                                                                              passed only GUI elements
            '  Array.Copy(inputArray, 0, datatableCells, 2, inputArray.Count)
            Array.Copy(inputArray, fdef_ord2.GetUpperBound(0) + 1, datatableCells, fdef_ord2.GetUpperBound(0) + 3, inputArray.Count - fdef_ord2.GetUpperBound(0) - 1)

            'Try
            Dim input_i_plus_begining As Integer = 0
            Dim inputArray_element_str As String = ""
            datatableCells_indx = datatableCell_SkipToDataCell - 1
            For i As Integer = inputArray_beginningElement To fdef_ord2.GetUpperBound(0)
                datatableCells_indx += 1
                input_i_plus_begining = i + inputArray_beginningElement
                'Try
                'datatableCells(datatableCells_indx + datatableCell_SkipToDataCell) = CStr(inputArray(fdef_ord2(i + inputArray_beginningElement)))
                datatableCells(datatableCells_indx) = inputArray(fdef_ord2(input_i_plus_begining))
                ' Catch ex As Exception
                '   datatableCells(datatableCells_indx) = ""
                ' End Try
            Next
            'Catch ex As Exception
            ' End Try
        End If

        ''Try
        'For i As Integer = fdef_ord2.GetUpperBound(0) + 1 To datatableCells_cols_indx
        '        Try
        '            datatableCells(i + 2) = inputArray(i)
        '        Catch ex As Exception
        '            datatableCells(i + 2) = ""
        '        End Try
        '    Next
        ''Catch ex As Exception
        ''End Try


        '
        '  this link query to set NIXed records is alarmingly slow
        '
        '
        'Dim chk_ID As String = CStr(datatableCells(datatableCell_ID))
        '
        'Dim matches = From row In Review_DataTable.AsEnumerable
        '              Let row_ID = CStr(row.Field(Of String)("ID"))
        '              Where (row_ID Is chk_ID)
        '
        ''Dim matches = From row In Review_DataTable.AsEnumerable
        ''row_ID = row.Field(Of String)("ID")
        ''Where(row_ID Is chk_ID)
        '
        'If Not (IsNothing(matches)) Then
        '    Dim datatable_rows_indx As Integer = 0
        '    For i = 0 To matches.Count - 1
        '        datatable_rows_indx = CInt(matches(i).row.Item(datatableCell_rownum)) - 1
        '        Review_DataTable.Rows(datatable_rows_indx).Item(datatableCell_nix) = True
        '    Next
        'End If
        '

        datatableCells(datatableCell_rownum) = CInt(Review_DataTable.Rows.Count) + 1
        datatableCells(datatableCell_nix) = delete_record

        If edit_active Then
            If edit_active_datatable_rowIndex >= 0 Then
                Review_DataTable.Rows(edit_active_datatable_rowIndex).Item(datatableCell_nix) = True
            End If
        End If

        Review_DataTable.Rows.Add(datatableCells)

        If Batch_Cnt_Save = False Then
            tickerTape_addrow(datatableCells)
        Else
            If batch_num = 1 Then
                tickerTape_addrow(datatableCells)
            End If
        End If



        'out_datatable_rownum = CInt(datatableCells(datatableCell_rownum))


    End Sub


#End Region '                                                           Grid Fields - Get/Put


#Region "Relation Fields" '                                             Relation Fields
    Public field_relationship_activated As Boolean = False


    Structure rel_species_len_weight_struc
        Public species As String
        Public N As Integer ' dummy allows for internal doc in control file
        Public a As Double
        Public b As Double
        Public sigma As Double
        Public sigma_coeff As Double
        Public sigma_product As Double
        Public max_tl As Integer
        Public max_fl As Integer
        Public fl_tl_ratio As Double
        Public fl_tl_ratio_range As Double
        Public fl_tl_ratio_min As Double
        Public fl_tl_ratio_max As Double
        Public weight_len_ok As Boolean
        Public max_tl_ok As Boolean
        Public max_fl_ok As Boolean
        Public fl_tl_ratio_ok As Boolean
    End Structure
    Public rel_species_len_weight_lu() As rel_species_len_weight_struc
    Public rel_species_len_weight_species() As String
    Public rel_species_len_weight__weightLowerBound As Integer
    Public rel_species_len_weight__weightUpperBound As Integer

    Public relationship_o_Species_combobox_indx As Integer = -1
    Public relationship_o_Fish_Total_Length_textbox_indx As Integer = -1
    Public relationship_o_Fish_Fork_Length_textbox_indx As Integer = -1
    Public relationship_o_Fish_Weight_textbox_indx As Integer = -1


    Public relationship_names() As String



    Public Sub relationship_fctrl()
        field_relationship_activated = False
        If rctrl(rdef_enum.field_relationship_Length_Weight).active Then
            field_relationship_activated = True
            Dim i As Integer = 0
            Dim tmp As String = ""

            relationship_o_Species_combobox_indx = Array.IndexOf(fdef_str, "field_Species")
            relationship_o_Fish_Total_Length_textbox_indx = Array.IndexOf(fdef_str, "field_Total_Length")
            relationship_o_Fish_Fork_Length_textbox_indx = Array.IndexOf(fdef_str, "field_Fork_Length")
            relationship_o_Fish_Weight_textbox_indx = Array.IndexOf(fdef_str, "field_Weight")

            ReDim relationship_names(3)
            relationship_names(0) = fctrl(relationship_o_Species_combobox_indx).CtrlName
            relationship_names(1) = fctrl(relationship_o_Fish_Total_Length_textbox_indx).CtrlName
            relationship_names(2) = fctrl(relationship_o_Fish_Fork_Length_textbox_indx).CtrlName
            relationship_names(3) = fctrl(relationship_o_Fish_Weight_textbox_indx).CtrlName


            Try
                ReDim rel_species_len_weight_lu(rctrl(rdef_enum.field_relationship_Length_Weight).Combo_Items.GetUpperBound(0))

                ReDim rel_species_len_weight_species(rctrl(rdef_enum.field_relationship_Length_Weight).Combo_Items.GetUpperBound(0))

                Dim item_split() As String = Nothing

                For i = 0 To rctrl(rdef_enum.field_relationship_Length_Weight).Combo_Items.GetUpperBound(0)

                    Try

                    Catch ex As Exception

                    End Try
                    tmp = rctrl(rdef_enum.field_relationship_Length_Weight).Combo_Items(i)

                    Do While tmp.IndexOf("  ") >= 0
                        tmp = tmp.Replace("  ", " ")
                    Loop
                    Do While tmp.IndexOf("- ") >= 0
                        tmp = tmp.Replace("- ", "-")
                    Loop

                    tmp = tmp.Replace(vbTab, " ").Trim

                    Do While tmp.IndexOf("  ") >= 0
                        tmp = tmp.Replace("  ", " ")
                    Loop

                    item_split = Split(tmp, " ")

                    Dim item_split_ubound As Integer = item_split.GetUpperBound(0)

                    If item_split_ubound >= 0 Then rel_species_len_weight_lu(i).species = item_split(0).Trim
                    If item_split_ubound >= 1 Then rel_species_len_weight_lu(i).N = CInt(item_split(1).Trim)
                    If item_split_ubound >= 2 Then rel_species_len_weight_lu(i).a = CDbl(item_split(2).Trim)
                    If item_split_ubound >= 3 Then rel_species_len_weight_lu(i).b = CDbl(item_split(3).Trim)
                    If item_split_ubound >= 4 Then rel_species_len_weight_lu(i).sigma = CDbl(item_split(4).Trim)
                    If item_split_ubound >= 5 Then rel_species_len_weight_lu(i).sigma_coeff = CDbl(item_split(5).Trim)
                    If item_split_ubound >= 5 Then rel_species_len_weight_lu(i).sigma_product = rel_species_len_weight_lu(i).sigma * rel_species_len_weight_lu(i).sigma_coeff
                    If item_split_ubound >= 6 Then rel_species_len_weight_lu(i).max_tl = CInt(item_split(6).Trim)
                    If item_split_ubound >= 7 Then rel_species_len_weight_lu(i).max_fl = CInt(item_split(7).Trim)
                    If item_split_ubound >= 8 Then rel_species_len_weight_lu(i).fl_tl_ratio = CDbl(item_split(8).Trim)
                    If item_split_ubound >= 9 Then rel_species_len_weight_lu(i).fl_tl_ratio_range = CDbl(item_split(9).Trim)

                    If rel_species_len_weight_lu(i).species.Length > 0 Then
                        If (rel_species_len_weight_lu(i).a <> -999) And (rel_species_len_weight_lu(i).a <> 0) Then
                            If (rel_species_len_weight_lu(i).b <> -999) And (rel_species_len_weight_lu(i).b <> 0) Then
                                If (rel_species_len_weight_lu(i).sigma <> -999) And (rel_species_len_weight_lu(i).sigma <> 0) Then
                                    If (rel_species_len_weight_lu(i).sigma_coeff <> -999) And (rel_species_len_weight_lu(i).sigma_coeff <> 0) Then
                                        rel_species_len_weight_lu(i).weight_len_ok = True
                                    End If
                                End If
                            End If
                        End If
                    End If

                    rel_species_len_weight_species(i) = rel_species_len_weight_lu(i).species

                    If rel_species_len_weight_lu(i).max_tl > 0 Then
                        rel_species_len_weight_lu(i).max_tl_ok = True
                    End If

                    If rel_species_len_weight_lu(i).max_fl > 0 Then
                        rel_species_len_weight_lu(i).max_fl_ok = True
                    End If

                    If rel_species_len_weight_lu(i).fl_tl_ratio > 0 Then
                        If rel_species_len_weight_lu(i).fl_tl_ratio_range >= 0 Then
                            rel_species_len_weight_lu(i).fl_tl_ratio_ok = True
                            rel_species_len_weight_lu(i).fl_tl_ratio_min = rel_species_len_weight_lu(i).fl_tl_ratio - rel_species_len_weight_lu(i).fl_tl_ratio_range
                            rel_species_len_weight_lu(i).fl_tl_ratio_max = rel_species_len_weight_lu(i).fl_tl_ratio + rel_species_len_weight_lu(i).fl_tl_ratio_range
                        End If
                    End If

                Next

            Catch ex As Exception
                MsgBox("Error in Control file:" &
                        rdef_str(rdef_enum.field_relationship_Length_Weight) & vbNewLine &
                        " " & tmp & vbNewLine &
                        ex.ToString)
                field_relationship_activated = False
            End Try

        End If

        '
        '			pWgtUCL=exp(a+(b*ln(FL))+(sigma*sigma_coefficient))
        '			pWgtLCL=exp(a+b*ln(FL)-sigma*sigma_coefficient)
        '									
        '									
        'Species	N	    a	            b	          sigma	sigma_coefficient	FL	LC	        UC
        'RBT    46012	-11.15844852	2.94859781	    0.153933682	    1.96	    1	1.05418E-05	1.92743E-05
        'BNT      166	-11.34026253	2.991581156	    0.156134283 	1.96		2	8.13828E-05	0.000148797
        'HBC	 5446	-11.84123267	3.092781012	    0.140632652	    1.96		3	0.000269002	0.000491832
        'FMS	 818	-11.52138562	3.016045954	    0.134535757	    1.96		4	0.000628274	0.001148712
        'BHS	 338	-11.93701449	3.091538959	    0.143230959 	1.96		5	0.001213103	0.002217991
        '
        '
        'In control file:
        ' field_relationship_Length_Weight
        ' ~ Species	N	    a	            b	    sigma	    sigma_coef  max_tl max_fl fl/tl fl/tl_range
        ' [list_begin]
        '       RBT	46012	-11.15844852	2.94859781	0.153933682	1.96        0   0       0       0
        '       BNT	  166	-11.34026253	2.991581156	0.156134283	1.96        0   0       0       0
        '       HBC	 5446	-11.84123267	3.092781012	0.140632652	1.96        0   0       0       0
        '       FMS	  818	-11.52138562	3.016045954	0.134535757	1.96        0   0       0       0
        '       BHS	  338	-11.93701449	3.091538959	0.143230959	1.96        0   0       0       0
        ' [list_end]

        ' field_relationship_Length_Weight
        ' [list_begin]
        ' ~ Species	  N	    a	            b	    sigma	    sigma_coef  max_tl max_fl fl/tl fl/tl_range
        ' RBT     46012 - 11.15844852	2.94859781	0.153933682	1.96        0       0       0	0
        ' BNT       166 - 11.34026253	2.991581156	0.156134283	1.96        0       0       0	0
        ' HBC      5446 - 11.84123267	3.092781012	0.140632652	1.96        0       0       0	0
        ' FMS       818 - 11.52138562	3.016045954	0.134535757	1.96        0       0       0	0
        ' BHS       338 - 11.93701449	3.091538959	0.143230959	1.96        0       0       0	0
        ' [list_end]

    End Sub

    Dim relationship_Pre_chkFields_sound_played As Boolean = False

    Public Sub relationship_Pre_chkFields(sender As System.Object, e As System.EventArgs)
        If form__main_IsLoading Then Exit Sub
        Do

            If rctrl(rdef_enum.field_relationship_Length_Weight).active Then
                ' turns out that the handles may change from initial values so comparisons are not certain
                'If ((input_TextChanged_sender_handle <> fctrl(relationship_o_Species_combobox_indx).Ctrl_handle) And
                '    (input_TextChanged_sender_handle <> fctrl(relationship_o_Fish_Total_Length_textbox_indx).Ctrl_handle) And
                '    (input_TextChanged_sender_handle <> fctrl(relationship_o_Fish_Fork_Length_textbox_indx).Ctrl_handle) And
                '    (input_TextChanged_sender_handle <> fctrl(relationship_o_Fish_Weight_textbox_indx).Ctrl_handle)) Then

                '    Exit Do
                'End If


                If IsNothing(relationship_names) Then Exit Do

                If Array.IndexOf(relationship_names, DirectCast(sender, Control).Name) < 0 Then
                    Exit Do
                End If


                fctrl(relationship_o_Fish_Total_Length_textbox_indx).Relation_failed = False
                fctrl(relationship_o_Fish_Fork_Length_textbox_indx).Relation_failed = False
                fctrl(relationship_o_Fish_Weight_textbox_indx).Relation_failed = False


                Relation_Err_RichTextBox.Text = ""
                Relation_Err_RichTextBox.BackColor = System.Drawing.SystemColors.Control
                Relation_Err_RichTextBox.BorderStyle = BorderStyle.None

                If fctrl(relationship_o_Species_combobox_indx).ctl_ComboBox_dasa.SelectedIndex < 0 Then
                    Exit Do
                End If

                If fctrl(relationship_o_Species_combobox_indx).Combo_Items(fctrl(relationship_o_Species_combobox_indx).ctl_ComboBox_dasa.SelectedIndex).Trim.Length <= 0 Then
                    Exit Do
                End If

                Dim species_hit As Integer = Array.IndexOf(rel_species_len_weight_species,
                                                           fctrl(relationship_o_Species_combobox_indx).Combo_codes(fctrl(relationship_o_Species_combobox_indx).ctl_ComboBox_dasa.SelectedIndex))

                If species_hit < 0 Then Exit Do

                Dim TL As Integer = -1
                If Not (IsNothing(fctrl(relationship_o_Fish_Total_Length_textbox_indx).Ctrl.Text)) Then
                    If fctrl(relationship_o_Fish_Total_Length_textbox_indx).Ctrl.Text.Trim.Length > 0 Then
                        Try
                            TL = CInt(fctrl(relationship_o_Fish_Total_Length_textbox_indx).Ctrl.Text.Trim)
                        Catch ex As Exception
                        End Try
                    End If
                End If

                Dim FL As Integer = -1
                If Not (IsNothing(fctrl(relationship_o_Fish_Fork_Length_textbox_indx).Ctrl.Text)) Then
                    If fctrl(relationship_o_Fish_Fork_Length_textbox_indx).Ctrl.Text.Trim.Length > 0 Then
                        Try
                            FL = CInt(fctrl(relationship_o_Fish_Fork_Length_textbox_indx).Ctrl.Text.Trim)
                        Catch ex As Exception
                        End Try
                    End If
                End If


                If rel_species_len_weight_lu(species_hit).weight_len_ok Then

                    If (fctrl(relationship_o_Fish_Weight_textbox_indx).chk_field_Override = False) Then

                        If FL > 0 Then

                            Dim W As Integer = -1
                            If Not (IsNothing(fctrl(relationship_o_Fish_Weight_textbox_indx).Ctrl.Text)) Then
                                If fctrl(relationship_o_Fish_Weight_textbox_indx).Ctrl.Text.Trim.Length > 0 Then
                                    Try
                                        W = CInt(fctrl(relationship_o_Fish_Weight_textbox_indx).Ctrl.Text.Trim)
                                    Catch ex As Exception
                                    End Try
                                End If
                            End If

                            If (W > 0) Then

                                Dim Weight_low As Double = CInt(Math.Exp(rel_species_len_weight_lu(species_hit).a _
                                                             + rel_species_len_weight_lu(species_hit).b * Math.Log(FL) _
                                                             - rel_species_len_weight_lu(species_hit).sigma_product))

                                Dim Weight_high As Double = CInt(Math.Exp(rel_species_len_weight_lu(species_hit).a _
                                                             + rel_species_len_weight_lu(species_hit).b * Math.Log(FL) _
                                                             + rel_species_len_weight_lu(species_hit).sigma_product))

                                If ((W < Weight_low) Or (W > Weight_high)) Then

                                    fctrl(relationship_o_Fish_Weight_textbox_indx).Relation_failed = True

                                    Relation_Err_RichTextBox.Text &=
                                        " {(" & rel_species_len_weight_species(species_hit) &
                                        ") Fork_Len_Weight: " &
                                        " w_min: " & Weight_low.ToString &
                                        "  w_max: " & Weight_high.ToString & "}"

                                    'Relation_Err_RichTextBox.BackColor = System.Drawing.Color.MistyRose
                                    Relation_Err_RichTextBox.BackColor = System.Drawing.Color.Yellow
                                    Relation_Err_RichTextBox.BorderStyle = BorderStyle.FixedSingle

                                End If
                            End If
                        End If
                    End If
                End If

                If rel_species_len_weight_lu(species_hit).max_tl_ok Then
                    If (TL > rel_species_len_weight_lu(species_hit).max_tl) Then

                        fctrl(relationship_o_Fish_Total_Length_textbox_indx).Relation_failed = True

                        Relation_Err_RichTextBox.Text &=
                             " {(" & rel_species_len_weight_species(species_hit) &
                             ") Max_Total_Len: " &
                             rel_species_len_weight_lu(species_hit).max_tl.ToString & "}"

                        Relation_Err_RichTextBox.BackColor = System.Drawing.Color.MistyRose
                        Relation_Err_RichTextBox.BorderStyle = BorderStyle.FixedSingle
                    End If
                End If

                If rel_species_len_weight_lu(species_hit).max_fl_ok Then
                    If (FL > rel_species_len_weight_lu(species_hit).max_fl) Then

                        fctrl(relationship_o_Fish_Fork_Length_textbox_indx).Relation_failed = True

                        Relation_Err_RichTextBox.Text &=
                             " {(" & rel_species_len_weight_species(species_hit) &
                             ") Max_ForkLen: " &
                             rel_species_len_weight_lu(species_hit).max_fl.ToString & "}"

                        Relation_Err_RichTextBox.BackColor = System.Drawing.Color.MistyRose
                        Relation_Err_RichTextBox.BorderStyle = BorderStyle.FixedSingle
                    End If
                End If

                If rel_species_len_weight_lu(species_hit).fl_tl_ratio_ok Then
                    If (TL > 0) Then
                        If (FL > 0) Then
                            Dim FL_TL_Ratio As Double = FL / TL

                            If ((FL_TL_Ratio < rel_species_len_weight_lu(species_hit).fl_tl_ratio_min) Or
                                (FL_TL_Ratio > rel_species_len_weight_lu(species_hit).fl_tl_ratio_max)) Then

                                fctrl(relationship_o_Fish_Fork_Length_textbox_indx).Relation_failed = True

                                Relation_Err_RichTextBox.Text &=
                                    " {(" & rel_species_len_weight_species(species_hit) &
                                    ") ForkLen/TotLen_Ratio entered: " & FL_TL_Ratio.ToString("0.0#") &
                                    "  min:" & rel_species_len_weight_lu(species_hit).fl_tl_ratio_min.ToString("0.0#") &
                                    "  max:" & rel_species_len_weight_lu(species_hit).fl_tl_ratio_max.ToString("0.0#") & "}"

                                Relation_Err_RichTextBox.BackColor = System.Drawing.Color.MistyRose
                                Relation_Err_RichTextBox.BorderStyle = BorderStyle.FixedSingle
                            End If
                        End If
                    End If
                End If

            End If

        Loop Until True


    End Sub




#End Region '                                                       Relation Fields


#Region "File Output - Save Record" '                                   File Output - Save Record


    ' append record to all available data drives, display OK / Failed status on screen 
    Function SaveRecord(Optional ByVal fieldValues() As String = Nothing) As Boolean
        Dim result As Boolean = False

        If IsNothing(program_DisplayedDriveLabels) Then Return result : Exit Function

        '                                                                               ' Display Saving/Saved OK...
        datasave_status_label.Text = "Saving Record ..."
        datasave_status_label.ForeColor = TextColor_DataDrives_Neutral
        datasave_status_label.BorderStyle = BorderStyle_DataDrives_Neutral
        datasave_status_label.Visible = True

        For i As Integer = 0 To dataDrive_Writeable.GetUpperBound(0)
            program_DisplayedDriveLabels(i).Visible = False
        Next

        application_doevents()                                                          ' display screen updates now

        If IsNothing(fieldValues) Then                                                  ' no save values passed, so use last Review grid row
            Review_grid_get_row(fieldValues)
        End If

        '                                                                               ' build output file record string
        Dim fileOutputRecord As String = ""

        For i As Integer = 0 To fieldValues.GetUpperBound(0)
            If i <= fdef_ord2_upperbound0 Then
                fileOutputRecord += fieldValues(fdef_ord2(i))
            Else
                fileOutputRecord += fieldValues(i)
            End If

            If i <> fieldValues.GetUpperBound(0) Then
                fileOutputRecord += vbTab
            End If
        Next

        fileOutputRecord &= vbTab & "ENDREC"

        '                                                                               ' try to append record to all available data drives
        Dim saveOK As Boolean = True

        Dim writeThroughResult As Integer = 0
        For i As Integer = 0 To dataDrive_Writeable.GetUpperBound(0)
            If dataDrive_Writeable(i) Then
                program_DisplayedDriveLabels(i).ForeColor = TextColor_DataDrives_Neutral
                program_DisplayedDriveLabels(i).BorderStyle = BorderStyle_DataDrives_Neutral
                program_DisplayedDriveLabels(i).Visible = True
                ' Application_DoEvents()                                                                ' display updates
                writeThroughResult = writeThrough(dataDrive_Prime_DataFile_Paths(i), fileOutputRecord)  ' append to file
                If writeThroughResult = 0 Then
                    program_DisplayedDriveLabels(i).ForeColor = TextColor_DataDrives_OK
                    program_DisplayedDriveLabels(i).BorderStyle = BorderStyle_DataDrives_OK
                Else
                    program_DisplayedDriveLabels(i).ForeColor = TextColor_DataDrives_Problem
                    program_DisplayedDriveLabels(i).BorderStyle = BorderStyle_DataDrives_Problem
                    saveOK = False
                End If
            End If
            application_doevents() ' display updates
        Next

        '                                                                               ' display Save results on screen
        If saveOK Then
            result = True
            datasave_status_label.Text = "Data Saved OK"
            datasave_status_label.ForeColor = TextColor_DataDrives_OK
            datasave_status_label.BorderStyle = BorderStyle_DataDrives_OK
        Else
            result = False
            datasave_status_label.Text = "Data Save Failure"
            datasave_status_label.ForeColor = TextColor_DataDrives_Problem
            datasave_status_label.BorderStyle = BorderStyle_DataDrives_Problem
            playSound(occasion_enum.e_Save_Record_FAILED)
        End If
        application_doevents()                                                          ' display updates

        Return result
    End Function

    ' write/append string to a file - bypass operating system write buffer - hopefully maintains a more complete data file if any program/system problems
    Function writeThrough(ByVal fullPath As String, ByVal strToWrite As String) As Integer
        Dim returnStatus As Integer = 0

        If IsNothing(strToWrite) Then
            strToWrite = vbNewLine
        ElseIf strToWrite.Length <= 0 Then
            strToWrite = vbNewLine
        End If

        If strToWrite.Last() <> vbNewLine Then strToWrite += vbNewLine

        Dim encoding As New System.Text.UTF8Encoding()
        Dim byteArray() As Byte = encoding.GetBytes(strToWrite)

        Dim fwrite As System.IO.FileStream = Nothing

        ' ************************************************************************
        '   APPEND:=TRUE
        ' ************************************************************************

        Try
            fwrite = New System.IO.FileStream(path:=fullPath,
                                              mode:=IO.FileMode.Append,
                                              access:=System.IO.FileAccess.Write,
                                              bufferSize:=512,
                                              options:=System.IO.FileOptions.WriteThrough,
                                              share:=System.IO.FileShare.None)
            fwrite.Write(byteArray, 0, byteArray.Length)
            fwrite.Flush()
            fwrite.Close()
            fwrite.Dispose()
        Catch ex As Exception
            returnStatus = -1
            Try
                fwrite.Close()
            Catch ex2 As Exception
                returnStatus = -2
            End Try
            Try
                fwrite.Dispose()
            Catch ex2 As Exception
                returnStatus = -3
            End Try
        End Try

        Return returnStatus
    End Function


#End Region '                                             File Output - Save Record


#Region "PitTag Binary" '                                               PitTag Binary


#Region "Load PitTag Lookup Array" '                                        Load PitTag Lookup Array


    Dim pittag_dir As String = "c:\dasa\program\pittag_lookup"
    Dim pittag_BigBoy_filename As String = "pittag_BigBoy"
    Dim pittag_Provisional_filename As String = "pittag_provisional"
    Dim pittag_Trip_filename As String = "pittag_trip"

    Dim pittag_binary_input_filepath As String = pittag_dir & "\" & pittag_Trip_filename & ".bin"
    Dim pittag_tabdelimited_output_filepath As String = pittag_dir & "\" & pittag_Trip_filename & ".txt"
    Dim pittag_tabdelimited_input_filepath As String = pittag_dir & "\" & pittag_Provisional_filename & ".txt"
    Dim pittag_binary_output_filepath As String = pittag_dir & "\" & pittag_Provisional_filename & ".bin"

    Dim pittag_lu_bigboy_filepath As String = pittag_dir & ""
    Dim pittag_lu_provisional_filepath As String = pittag_dir & "\" & pittag_Provisional_filename & ".bin"
    Dim pittag_lu_trip_filepath As String = pittag_dir & "\" & pittag_Trip_filename & ".bin"


    ' <Serializable()>
    Public Structure pit_binary_struc
        Public a_0_tag_int64 As Int64           ' 8
        Public a_1_datetime As Date             ' 8
        Public a_2_species_bytes() As Byte      ' 3
        Public a_3_tot_len_int16 As Int16       ' 2
        Public a_4_fork_len_int16 As Int16      ' 2
        Public a_5_weight_single As Single      ' 4
        Public a_6_sex_byte As Byte             ' 1
        Public a_7_location_single As Single    ' 4
    End Structure                               '32

    Public Structure pit_binary_compare_struc
        Public a_0_tag_int64 As Int64
        Public a_1_datetime As Date
        Public a_2_species_str As String
        Public a_3_tot_len_int16 As Int16
        Public a_4_fork_len_int16 As Int16
        Public a_5_weight_single As Single
        Public a_6_sex_str As String
        Public a_7_location_single As Single
    End Structure

    Dim pit_compare_history As New pit_binary_compare_struc
    Dim pit_compare_current As New pit_binary_compare_struc

    Enum pit_compare_field_names_enum
        e_field_Species
        e_field_Total_Length
        e_field_Fork_Length
        e_field_Weight
        e_field_Sex
    End Enum
    Dim pit_compare_field_names_str() As String = [Enum].GetNames(GetType(pit_compare_field_names_enum)) _
                                                 .Select((Function(p) Replace(p, "e_", "", 1, 1).Trim())) _
                                                 .Where(Function(p) Not String.IsNullOrWhiteSpace(p)).ToArray()

    Dim pit_compare_fctrl_indices(pit_compare_field_names_str.GetUpperBound(0)) As Integer

    Dim pittag_RM_lcr_adder As Integer = 1000
    Dim pittag_RM_lcr_trip As Boolean = False

    Dim pittag_lu_bigboy_exists As Boolean = False
    Dim pittag_bigboy_base10_lu() As Long = Nothing

    Dim pittag_lu_provisional_exists As Boolean = False
    Dim pittag_provisional_base10_lu() As Long = Nothing

    Dim pittag_lu_trip_exists As Boolean = False
    Dim pittag_lu_trip_file_exists As Boolean = False

    Dim pittag_trip_base10_lu() As Long = Nothing
    Dim pittag_trip_base10_lu_initial_count As Integer = 0
    Dim pittag_trip_base10_list As List(Of Long) = New List(Of Long)

    Public pittag_lookup_exists As Boolean = False

    Dim pit_tag_hex_str As String = "" : Dim pit_tag_long As Long = 0
    Dim pit_saved_date As Date = Now

    Dim pit_field_Species_indx As Integer = -1 : Dim pit_field_Species_str As String = ""
    Dim pit_field_Species_str_ver As String = "" : Dim pit_field_Species_str_ver_fail As Boolean = False

    Dim pit_field_Total_Length_indx As Integer = -1 : Dim pit_field_Total_Length As Int16 = -999
    Dim pit_field_Total_Length_ver As Int16 = -999 : Dim pit_field_Total_Length_ver_fail As Boolean = False

    Dim pit_field_Fork_Length_indx As Integer = -1 : Dim pit_field_Fork_Length As Int16 = -999
    Dim pit_field_Fork_Length_ver As Int16 = -999 : Dim pit_field_Fork_Length_ver_fail As Boolean = False

    Dim pit_field_Weight_indx As Integer = -1 : Dim pit_field_Weight As Single = -999
    Dim pit_field_Weight_ver As Single = -999 : Dim ver_pit_field_Weight_ver_fail As Boolean = False

    Dim pit_field_Sex_indx As Integer = -1 : Dim pit_field_Sex As Byte
    Dim pit_field_Sex_ver As Byte : Dim pit_field_Sex_ver_fail As Boolean = False

    Dim pit_field_s_RM_indx As Integer = -1 : Dim pit_field_s_RM As Single = -999


    Public Sub PitTag_Verify()

        'If tagHistory_ON = False Then Exit Sub

        If FishTag_textbox_TextChanged_found_Tag_History = False Then Exit Sub

        Try
            If pit_field_Species_indx >= 0 Then
                pit_field_Species_str_ver = (fctrl(pit_field_Species_indx).Ctrl.Text.Trim)
                If pit_field_Species_str_ver.Length <> 3 Then
                    pit_field_Species_str_ver = (pit_field_Species_str_ver & Space(3)).Substring(0, 3)
                End If
            Else
                pit_field_Species_str_ver = Space(3)
            End If
        Catch ex As Exception
            pit_field_Species_str_ver = Space(3)
        End Try
        pit_field_Species_str_ver_fail = (pit_field_Species_str_ver <> pit_field_Species_str)

        Try
            If pit_field_Total_Length_indx >= 0 Then
                If fctrl(pit_field_Total_Length_indx).Ctrl.Text.Trim.Length > 0 Then
                    pit_field_Total_Length_ver = CShort(fctrl(pit_field_Total_Length_indx).Ctrl.Text)
                Else
                    pit_field_Total_Length_ver = -999
                End If
            Else
                pit_field_Total_Length_ver = -999
            End If
        Catch ex As Exception
            pit_field_Total_Length_ver = -999
        End Try


        Try
            If pit_field_Fork_Length_indx >= 0 Then
                If fctrl(pit_field_Fork_Length_indx).Ctrl.Text.Trim.Length > 0 Then
                    pit_field_Fork_Length = CShort(fctrl(pit_field_Fork_Length_indx).Ctrl.Text)
                Else
                    pit_field_Fork_Length = -999
                End If
            Else
                pit_field_Fork_Length = -999
            End If

        Catch ex As Exception
            pit_field_Fork_Length = -999
        End Try


        Try
            If pit_field_Weight_indx >= 0 Then
                If fctrl(pit_field_Weight_indx).Ctrl.Text.Trim.Length > 0 Then
                    pit_field_Weight = CSng(fctrl(pit_field_Weight_indx).Ctrl.Text)
                Else
                    pit_field_Weight = -999
                End If
            Else
                pit_field_Weight = -999
            End If
        Catch ex As Exception
            pit_field_Weight = -999
        End Try


        Try
            If pit_field_Sex_indx >= 0 Then
                If fctrl(pit_field_Sex_indx).Ctrl.Text.Trim.Length > 0 Then
                    pit_field_Sex = str_2_byte_ascii(fctrl(pit_field_Sex_indx).Ctrl.Text.Trim)
                Else
                    pit_field_Sex = 32
                End If
            Else
                pit_field_Sex = 32
            End If
        Catch ex As Exception
            pit_field_Sex = 32
        End Try


        Try
            If pit_field_s_RM_indx >= 0 Then
                If fctrl(pit_field_s_RM_indx).Ctrl.Text.Trim.Length > 0 Then
                    pit_field_s_RM = CSng(fctrl(pit_field_s_RM_indx).Ctrl.Text)
                    If pittag_RM_lcr_trip Then
                        pit_field_s_RM += pittag_RM_lcr_adder
                    End If
                Else
                    pit_field_s_RM = -999
                End If
            Else
                pit_field_s_RM = -999
            End If
        Catch ex As Exception
            pit_field_s_RM = -999
        End Try


        Try
            Dim rec As New pit_binary_struc

            rec.a_0_tag_int64 = pit_tag_long
            rec.a_1_datetime = pit_saved_date
            rec.a_2_species_bytes = str_2_bytes_ascii(pit_field_Species_str)
            rec.a_3_tot_len_int16 = pit_field_Total_Length
            rec.a_4_fork_len_int16 = pit_field_Fork_Length
            rec.a_5_weight_single = pit_field_Weight
            rec.a_6_sex_byte = pit_field_Sex
            rec.a_7_location_single = pit_field_s_RM

            Dim new_pittag_trip_file As Boolean = False
            If pittag_lu_trip_file_exists = False Then
                My.Computer.FileSystem.WriteAllText(pittag_lu_trip_filepath, "", True)
                pittag_lu_trip_file_exists = True
                new_pittag_trip_file = True
            End If

            Dim binary_file_writer As New IO.BinaryWriter(System.IO.File.OpenWrite(pittag_lu_trip_filepath))
            If new_pittag_trip_file Then
                binary_file_writer.Seek(0, IO.SeekOrigin.Begin)
            Else
                Dim file_length As Long = binary_file_writer.BaseStream.Length

                Dim num_recs As Integer = CInt(file_length / 32)

                binary_file_writer.BaseStream.Seek((num_recs * 32), IO.SeekOrigin.Begin)

                '  binary_file_writer.Seek(0, IO.SeekOrigin.End)
            End If

            Dim memory_stream As New IO.MemoryStream()
            Dim binary_mem_writer As New IO.BinaryWriter(memory_stream)
            Dim bytes As Byte() = Nothing

            memory_stream = New IO.MemoryStream()

            binary_mem_writer = New IO.BinaryWriter(memory_stream)

            ' 32 byte record length
            binary_mem_writer.Write(rec.a_0_tag_int64)
            binary_mem_writer.Write(rec.a_1_datetime.ToBinary)
            binary_mem_writer.Write(rec.a_2_species_bytes)
            binary_mem_writer.Write(rec.a_3_tot_len_int16)
            binary_mem_writer.Write(rec.a_4_fork_len_int16)
            binary_mem_writer.Write(rec.a_5_weight_single)
            binary_mem_writer.Write(rec.a_6_sex_byte)
            binary_mem_writer.Write(rec.a_7_location_single)

            memory_stream.Seek(0, IO.SeekOrigin.Begin)
            bytes = Nothing
            bytes = memory_stream.ToArray

            binary_file_writer.Write(bytes)
            binary_mem_writer.Close()
            binary_file_writer.Close()

            pittag_trip_base10_list.Add(pit_tag_long)

        Catch ex As Exception

        End Try

    End Sub




    Public Sub PitTag_Add_To_Trip()

        ' If tagHistory_ON = False Then Exit Sub

        pit_tag_hex_str = o_FishTag_textbox.Text.Trim

        If IsNothing(pit_tag_hex_str) Then Exit Sub

        If pit_tag_hex_str.Trim.Length <> 14 Then Exit Sub

        If pit_tag_hex_str.Substring(3, 1) <> "." Then Exit Sub

        pit_tag_long = tag_hex_2_long(pit_tag_hex_str)

        pit_saved_date = SaveDateTime


        Try
            If pit_field_Species_indx >= 0 Then
                pit_field_Species_str = (fctrl(pit_field_Species_indx).Ctrl.Text.Trim)
                If pit_field_Species_str.Length <> 3 Then
                    pit_field_Species_str = (pit_field_Species_str & Space(3)).Substring(0, 3)
                End If
            Else
                pit_field_Species_str = Space(3)
            End If
        Catch ex As Exception
            pit_field_Species_str = Space(3)
        End Try


        Try
            If pit_field_Total_Length_indx >= 0 Then
                If fctrl(pit_field_Total_Length_indx).Ctrl.Text.Trim.Length > 0 Then
                    pit_field_Total_Length = CShort(fctrl(pit_field_Total_Length_indx).Ctrl.Text)
                Else
                    pit_field_Total_Length = -999
                End If
            Else
                pit_field_Total_Length = -999
            End If
        Catch ex As Exception
            pit_field_Total_Length = -999
        End Try

        Try
            If pit_field_Fork_Length_indx >= 0 Then
                If fctrl(pit_field_Fork_Length_indx).Ctrl.Text.Trim.Length > 0 Then
                    pit_field_Fork_Length = CShort(fctrl(pit_field_Fork_Length_indx).Ctrl.Text)
                Else
                    pit_field_Fork_Length = -999
                End If
            Else
                pit_field_Fork_Length = -999
            End If

        Catch ex As Exception
            pit_field_Fork_Length = -999
        End Try


        Try
            If pit_field_Weight_indx >= 0 Then
                If fctrl(pit_field_Weight_indx).Ctrl.Text.Trim.Length > 0 Then
                    pit_field_Weight = CSng(fctrl(pit_field_Weight_indx).Ctrl.Text)
                Else
                    pit_field_Weight = -999
                End If
            Else
                pit_field_Weight = -999
            End If
        Catch ex As Exception
            pit_field_Weight = -999
        End Try


        Try
            If pit_field_Sex_indx >= 0 Then
                If fctrl(pit_field_Sex_indx).Ctrl.Text.Trim.Length > 0 Then
                    pit_field_Sex = str_2_byte_ascii(fctrl(pit_field_Sex_indx).Ctrl.Text.Trim)
                Else
                    pit_field_Sex = 32
                End If
            Else
                pit_field_Sex = 32
            End If
        Catch ex As Exception
            pit_field_Sex = 32
        End Try


        Try
            If pit_field_s_RM_indx >= 0 Then
                If fctrl(pit_field_s_RM_indx).Ctrl.Text.Trim.Length > 0 Then
                    pit_field_s_RM = CSng(fctrl(pit_field_s_RM_indx).Ctrl.Text)
                    If pittag_RM_lcr_trip Then
                        pit_field_s_RM += pittag_RM_lcr_adder
                    End If
                Else
                    pit_field_s_RM = -999
                End If
            Else
                pit_field_s_RM = -999
            End If
        Catch ex As Exception
            pit_field_s_RM = -999
        End Try


        Try
            Dim rec As New pit_binary_struc

            rec.a_0_tag_int64 = pit_tag_long
            rec.a_1_datetime = pit_saved_date
            rec.a_2_species_bytes = str_2_bytes_ascii(pit_field_Species_str)
            rec.a_3_tot_len_int16 = pit_field_Total_Length
            rec.a_4_fork_len_int16 = pit_field_Fork_Length
            rec.a_5_weight_single = pit_field_Weight
            rec.a_6_sex_byte = pit_field_Sex
            rec.a_7_location_single = pit_field_s_RM

            Dim new_pittag_trip_file As Boolean = False
            If pittag_lu_trip_file_exists = False Then
                My.Computer.FileSystem.WriteAllText(pittag_lu_trip_filepath, "", True)
                pittag_lu_trip_file_exists = True
                new_pittag_trip_file = True
            End If

            Dim binary_file_writer As New IO.BinaryWriter(System.IO.File.OpenWrite(pittag_lu_trip_filepath))
            If new_pittag_trip_file Then
                binary_file_writer.Seek(0, IO.SeekOrigin.Begin)
            Else
                Dim file_length As Long = binary_file_writer.BaseStream.Length

                Dim num_recs As Integer = CInt(file_length / 32)

                binary_file_writer.BaseStream.Seek((num_recs * 32), IO.SeekOrigin.Begin)

                '  binary_file_writer.Seek(0, IO.SeekOrigin.End)
            End If

            Dim memory_stream As New IO.MemoryStream()
            Dim binary_mem_writer As New IO.BinaryWriter(memory_stream)
            Dim bytes As Byte() = Nothing

            memory_stream = New IO.MemoryStream()

            binary_mem_writer = New IO.BinaryWriter(memory_stream)

            ' 32 byte record length
            binary_mem_writer.Write(rec.a_0_tag_int64)
            binary_mem_writer.Write(rec.a_1_datetime.ToBinary)
            binary_mem_writer.Write(rec.a_2_species_bytes)
            binary_mem_writer.Write(rec.a_3_tot_len_int16)
            binary_mem_writer.Write(rec.a_4_fork_len_int16)
            binary_mem_writer.Write(rec.a_5_weight_single)
            binary_mem_writer.Write(rec.a_6_sex_byte)
            binary_mem_writer.Write(rec.a_7_location_single)

            memory_stream.Seek(0, IO.SeekOrigin.Begin)
            bytes = Nothing
            bytes = memory_stream.ToArray

            binary_file_writer.Write(bytes)
            binary_mem_writer.Close()
            binary_file_writer.Close()

            pittag_trip_base10_list.Add(pit_tag_long)

        Catch ex As Exception

        End Try

    End Sub


    Public Sub Load_PitTag_Lookup()

        If Form__main_init_in_progress() = False Then Curtain_Lower()
        Dim Display_Notice_indx As Integer = -1
        Sys_Display_Action_Notice(on_TRUE_off_FALSE:=True, Display_Notice_indx:=Display_Notice_indx, Display_Notice:="Loading PitTag History")

        pit_field_Species_indx = Array.IndexOf(fdef_str, "field_Species")
        pit_field_Total_Length_indx = Array.IndexOf(fdef_str, "field_Total_Length")
        pit_field_Fork_Length_indx = Array.IndexOf(fdef_str, "field_Fork_Length")
        pit_field_Weight_indx = Array.IndexOf(fdef_str, "field_Weight")
        pit_field_Sex_indx = Array.IndexOf(fdef_str, "field_Sex")

        pit_field_s_RM_indx = Array.IndexOf(fdef_str, "field_s_RM")
        If pit_field_s_RM_indx < 0 Then
            pit_field_s_RM_indx = Array.IndexOf(fdef_str, "field_s_RiverMile")
        End If
        If pit_field_s_RM_indx < 0 Then
            pit_field_s_RM_indx = Array.IndexOf(fdef_str, "field_s_RKM")
            pittag_RM_lcr_trip = True
        End If
        If pit_field_s_RM_indx < 0 Then
            pit_field_s_RM_indx = Array.IndexOf(fdef_str, "field_s_Start_RKM")
            pittag_RM_lcr_trip = True
        End If

        Try
            Do
                If My.Settings.last_tagHistory_ON Then
                    tagHistory_show_checkbox.CheckState = CheckState.Checked
                    tagHistory_ON = True
                Else
                    tagHistory_show_checkbox.CheckState = CheckState.Unchecked
                    tagHistory_ON = False
                End If

                If Not (My.Computer.FileSystem.DirectoryExists(pittag_dir)) Then
                    Try
                        My.Computer.FileSystem.CreateDirectory(pittag_dir)
                    Catch ex As Exception

                    End Try
                    ' tagHistory_show_checkbox.CheckState = CheckState.Unchecked
                    ' tagHistory_show_checkbox.Enabled = False
                    ' tagHistory_show_lab.Enabled = False
                    Exit Do
                End If

                Dim dir_list() = System.IO.Directory.GetFiles(pittag_dir, "pittag_bigboy*.bin")
                Dim dir_list_provisional() = System.IO.Directory.GetFiles(pittag_dir, "pittag_provisional*.bin")
                Dim dir_list_trip() = System.IO.Directory.GetFiles(pittag_dir, "pittag_trip*.bin")

                If ((dir_list.Length = 0) And (dir_list_provisional.Length = 0) And (dir_list_trip.Length = 0)) Then
                    '  tagHistory_show_checkbox.CheckState = CheckState.Unchecked
                    '  tagHistory_show_checkbox.Enabled = False
                    '  tagHistory_show_lab.Enabled = False
                    Exit Do
                End If


                If dir_list.Length > 0 Then
                    pittag_lu_bigboy_exists = True
                    Array.Sort(dir_list)
                    Array.Reverse(dir_list)
                    pittag_lu_bigboy_filepath = dir_list(0)
                    Load_PitTag_Lookup_read_base10_tags(pittag_lu_bigboy_filepath, pittag_bigboy_base10_lu)
                End If

                If dir_list_provisional.Length > 0 Then
                    pittag_lu_provisional_exists = True
                    Array.Sort(dir_list_provisional)
                    Array.Reverse(dir_list_provisional)
                    pittag_lu_provisional_filepath = dir_list_provisional(0)
                    Load_PitTag_Lookup_read_base10_tags(pittag_lu_provisional_filepath, pittag_provisional_base10_lu)
                End If

                If dir_list_trip.Length > 0 Then
                    pittag_lu_trip_exists = True
                    pittag_lu_trip_file_exists = True
                    Array.Sort(dir_list_trip)
                    Array.Reverse(dir_list_trip)
                    pittag_lu_trip_filepath = dir_list_trip(0)
                    Load_PitTag_Lookup_read_base10_tags(pittag_lu_trip_filepath, pittag_trip_base10_lu)
                    pittag_trip_base10_lu_initial_count = pittag_trip_base10_lu.Length
                End If

                tagHistory_show_checkbox.Enabled = True
                tagHistory_show_lab.Enabled = True

                If My.Settings.last_tagHistory_ON Then
                    tagHistory_show_checkbox.CheckState = CheckState.Checked
                Else
                    tagHistory_show_checkbox.CheckState = CheckState.Unchecked
                End If

            Loop Until True
        Catch ex As Exception

        End Try

        Sys_Display_Action_Notice(on_TRUE_off_FALSE:=False, Display_Notice_indx:=Display_Notice_indx)
        If Form__main_init_in_progress() = False Then Curtain_Raise()

    End Sub


    Private Sub Load_PitTag_Lookup_read_base10_tags(ByVal pittag_filepath As String, ByRef pittag_base10() As Long)

        pittag_lookup_exists = False

        Dim record_len As Integer = 32

        Dim bytes As Byte() = Nothing : ReDim bytes(7)

        Dim binary_reader As IO.BinaryReader = Nothing
        Dim binary_mem_reader As IO.BinaryReader = Nothing

        Try
            binary_reader = New IO.BinaryReader(System.IO.File.OpenRead(pittag_filepath))

            Dim file_length As Long = binary_reader.BaseStream.Length

            Dim num_recs As Integer = CInt(file_length / 32)

            Dim memory_stream As New IO.MemoryStream()

            binary_mem_reader = New IO.BinaryReader(memory_stream)

            Dim rec As New pit_binary_struc

            ReDim pittag_base10(num_recs - 1)

            Dim goofy_binary_date As Int64 = -1


            For i As Integer = 0 To num_recs - 1

                binary_reader.BaseStream.Seek(i * record_len, IO.SeekOrigin.Begin)

                binary_reader.Read(bytes, 0, 8)

                memory_stream = New IO.MemoryStream(bytes)

                binary_mem_reader = New IO.BinaryReader(memory_stream)

                rec.a_0_tag_int64 = binary_mem_reader.ReadInt64

                pittag_base10(i) = rec.a_0_tag_int64
            Next
            pittag_lookup_exists = True

        Catch ex As Exception
            pittag_lookup_exists = False
        End Try

        Try
            binary_mem_reader.Close()
        Catch ex As Exception
        End Try

        Try
            binary_reader.Close()
        Catch ex As Exception
        End Try


    End Sub


    Public Function PitTag_Lookup(ByVal tag_in_hex As String, Optional output_array As Boolean = False) As Boolean

        Dim result As Boolean = False

        'tag_in_hex = "3D9.1BF194EC41"

        If IsNothing(tag_in_hex) Then Return result : Exit Function


        If (tag_in_hex.IndexOf(".") <> 3) Then
            tagHistory_dataGridView.Visible = False
            Return result : Exit Function
        End If

        Dim a_tag_base10 As Long = tag_hex_2_long(tag_in_hex)

        If (a_tag_base10 < 0) Then
            tagHistory_dataGridView.Visible = False
            Return result : Exit Function
        End If


        Dim tag_hit As Integer = -1

        If pittag_trip_base10_list.Count > 0 Then
            tag_hit = pittag_trip_base10_list.FindLastIndex(Function(value As Long) value = a_tag_base10)
            If tag_hit >= 0 Then
                PitTag_Lookup_attributes(tag_hit + pittag_trip_base10_lu_initial_count, pittag_lu_trip_filepath, output_array)
                result = True : Return result : Exit Function
            End If
        End If

        If pittag_lu_trip_exists Then
            tag_hit = Array.LastIndexOf(pittag_trip_base10_lu, a_tag_base10)
            If tag_hit >= 0 Then
                PitTag_Lookup_attributes(tag_hit, pittag_lu_trip_filepath, output_array)
                result = True : Return result : Exit Function
            End If
        End If

        If pittag_lu_provisional_exists Then
            tag_hit = Array.LastIndexOf(pittag_provisional_base10_lu, a_tag_base10)
            If tag_hit >= 0 Then
                PitTag_Lookup_attributes(tag_hit, pittag_lu_provisional_filepath, output_array)
                result = True : Return result : Exit Function
            End If
        End If

        If pittag_lu_bigboy_exists Then
            tag_hit = Array.LastIndexOf(pittag_bigboy_base10_lu, a_tag_base10)
            If tag_hit >= 0 Then
                PitTag_Lookup_attributes(tag_hit, pittag_lu_bigboy_filepath, output_array)
                result = True : Return result : Exit Function
            End If
        End If

        Return result
    End Function


    Public PitTag_Lookup_attributes_array(7) As String

    Private Sub PitTag_Lookup_attributes(ByVal tag_hit As Integer, ByVal tag_filepath As String, Optional output_array As Boolean = False)

        Dim rec As New pit_binary_struc

        Dim goofy_binary_date As Int64 = -1

        Dim a_2_species_string As String = ""

        Dim a_6_sex_str As String = ""

        Dim record_len As Integer = 32

        Dim bytes As Byte() = Nothing : ReDim bytes(31) 'ReDim bytes(record_len - 1)

        Dim binary_reader As IO.BinaryReader = Nothing

        Dim binary_mem_reader As IO.BinaryReader = Nothing

        Try
            tagHistory_dataGridView.Rows.Clear()

            binary_reader = New IO.BinaryReader(System.IO.File.OpenRead(tag_filepath))

            Dim memory_stream As New IO.MemoryStream()

            binary_mem_reader = New IO.BinaryReader(memory_stream)

            binary_reader.BaseStream.Seek(tag_hit * record_len, IO.SeekOrigin.Begin)

            binary_reader.Read(bytes, 0, 32)

            memory_stream = New IO.MemoryStream(bytes)

            binary_mem_reader = New IO.BinaryReader(memory_stream)

            rec.a_0_tag_int64 = binary_mem_reader.ReadInt64
            pit_compare_history.a_0_tag_int64 = rec.a_0_tag_int64

            goofy_binary_date = binary_mem_reader.ReadInt64
            rec.a_1_datetime = DateTime.FromBinary(goofy_binary_date)
            pit_compare_history.a_1_datetime = rec.a_1_datetime

            rec.a_2_species_bytes = binary_mem_reader.ReadBytes(3)
            a_2_species_string = bytes_2_str_ascii(rec.a_2_species_bytes)
            pit_compare_history.a_2_species_str = a_2_species_string.Trim

            rec.a_3_tot_len_int16 = binary_mem_reader.ReadInt16
            pit_compare_history.a_3_tot_len_int16 = rec.a_3_tot_len_int16

            rec.a_4_fork_len_int16 = binary_mem_reader.ReadInt16
            pit_compare_history.a_4_fork_len_int16 = rec.a_4_fork_len_int16

            rec.a_5_weight_single = binary_mem_reader.ReadSingle
            pit_compare_history.a_5_weight_single = rec.a_5_weight_single

            rec.a_6_sex_byte = binary_mem_reader.ReadByte
            pit_compare_history.a_0_tag_int64 = rec.a_0_tag_int64

            a_6_sex_str = byte_2_str_ascii(rec.a_6_sex_byte)
            pit_compare_history.a_6_sex_str = a_6_sex_str.Trim

            rec.a_7_location_single = binary_mem_reader.ReadSingle
            pit_compare_history.a_7_location_single = rec.a_7_location_single
        Catch ex As Exception
        End Try

        Try
            binary_mem_reader.Close()
        Catch ex As Exception
        End Try

        Try
            binary_reader.Close()
        Catch ex As Exception
        End Try

        If output_array = False Then ' write to screen datagridview
            Try
                tagHistory_dataGridView.Rows(0).Cells(0).Value = tag_long_2_hex_str(rec.a_0_tag_int64)
                tagHistory_dataGridView.Rows(0).Cells(1).Value = rec.a_1_datetime.ToString("MM/dd/yyyy HH:mm")
                tagHistory_dataGridView.Rows(0).Cells(2).Value = a_2_species_string
                If rec.a_3_tot_len_int16 <> -999 Then tagHistory_dataGridView.Rows(0).Cells(3).Value = rec.a_3_tot_len_int16
                If rec.a_4_fork_len_int16 <> -999 Then tagHistory_dataGridView.Rows(0).Cells(4).Value = rec.a_4_fork_len_int16
                If rec.a_5_weight_single <> -999 Then tagHistory_dataGridView.Rows(0).Cells(5).Value = rec.a_5_weight_single.ToString("#0.#")
                tagHistory_dataGridView.Rows(0).Cells(6).Value = a_6_sex_str

                If rec.a_7_location_single <> -999 Then
                    If rec.a_7_location_single < pittag_RM_lcr_adder Then
                        tagHistory_dataGridView.Rows(0).Cells(7).Value = rec.a_7_location_single.ToString("#0.##")
                    Else
                        tagHistory_dataGridView.Rows(0).Cells(7).Value = (rec.a_7_location_single Mod pittag_RM_lcr_adder).ToString("#0.##k")
                    End If
                Else
                    tagHistory_dataGridView.Rows(0).Cells(7).Value = ""
                End If

                tagHistory_dataGridView.Visible = True
            Catch ex As Exception
            End Try

        Else                        ' write to string array

            PitTag_Lookup_attributes_array(0) = tag_long_2_hex_str(rec.a_0_tag_int64)
            PitTag_Lookup_attributes_array(1) = rec.a_1_datetime.ToString("MM/dd/yyyy HH:mm")
            PitTag_Lookup_attributes_array(2) = a_2_species_string
            If rec.a_3_tot_len_int16 <> -999 Then
                PitTag_Lookup_attributes_array(3) = rec.a_3_tot_len_int16.ToString
            Else
                PitTag_Lookup_attributes_array(3) = ""
            End If
            If rec.a_4_fork_len_int16 <> -999 Then
                PitTag_Lookup_attributes_array(4) = rec.a_4_fork_len_int16.ToString
            Else
                PitTag_Lookup_attributes_array(4) = ""
            End If
            If rec.a_5_weight_single <> -999 Then
                PitTag_Lookup_attributes_array(5) = rec.a_5_weight_single.ToString("#0.#")
            Else
                PitTag_Lookup_attributes_array(5) = ""
            End If
            PitTag_Lookup_attributes_array(6) = a_6_sex_str


            If rec.a_7_location_single <> -999 Then
                If rec.a_7_location_single < pittag_RM_lcr_adder Then
                    PitTag_Lookup_attributes_array(7) = rec.a_7_location_single.ToString("#0.##")
                Else
                    PitTag_Lookup_attributes_array(7) = (rec.a_7_location_single Mod pittag_RM_lcr_adder).ToString("#0.##k")
                End If
            Else
                PitTag_Lookup_attributes_array(7) = ""
            End If

        End If


    End Sub



    ' ========================================================================================================


    Public Function PitTag_Lookup_2(ByVal tag_in_hex As String, Optional output_array As Boolean = False) As Boolean

        Dim result As Boolean = False

        'tag_in_hex = "3D9.1BF194EC41"

        If IsNothing(tag_in_hex) Then Return result : Exit Function


        If (tag_in_hex.IndexOf(".") <> 3) Then
            tagHistory_dataGridView.Visible = False
            Return result : Exit Function
        End If

        Dim a_tag_base10 As Long = tag_hex_2_long(tag_in_hex)

        If (a_tag_base10 < 0) Then
            tagHistory_dataGridView.Visible = False
            Return result : Exit Function
        End If


        Dim tag_hit As Integer = -1

        If pittag_trip_base10_list.Count > 0 Then
            tag_hit = pittag_trip_base10_list.FindLastIndex(Function(value As Long) value = a_tag_base10)
            If tag_hit >= 0 Then
                PitTag_Lookup_attributes_2(tag_hit + pittag_trip_base10_lu_initial_count, pittag_lu_trip_filepath, output_array, 0)
                result = True : Return result : Exit Function
            End If
        End If

        If pittag_lu_trip_exists Then
            tag_hit = Array.LastIndexOf(pittag_trip_base10_lu, a_tag_base10)
            If tag_hit >= 0 Then
                PitTag_Lookup_attributes(tag_hit, pittag_lu_trip_filepath, output_array)
                result = True : Return result : Exit Function
            End If
        End If

        If pittag_lu_provisional_exists Then
            tag_hit = Array.LastIndexOf(pittag_provisional_base10_lu, a_tag_base10)
            If tag_hit >= 0 Then
                PitTag_Lookup_attributes_2(tag_hit, pittag_lu_provisional_filepath, output_array, 1)
                result = True : Return result : Exit Function
            End If
        End If

        If pittag_lu_bigboy_exists Then
            tag_hit = Array.LastIndexOf(pittag_bigboy_base10_lu, a_tag_base10)
            If tag_hit >= 0 Then
                PitTag_Lookup_attributes_2(tag_hit, pittag_lu_bigboy_filepath, output_array, 2)
                result = True : Return result : Exit Function
            End If
        End If

        Return result
    End Function



    Private Sub PitTag_Lookup_attributes_2_open()
        Try
            binary_reader_trip = New IO.BinaryReader(System.IO.File.OpenRead(pittag_lu_trip_filepath))
        Catch ex As Exception
        End Try

        Try
            binary_reader_provisional = New IO.BinaryReader(System.IO.File.OpenRead(pittag_lu_provisional_filepath))
        Catch ex As Exception
        End Try

        Try
            binary_reader_bigboy = New IO.BinaryReader(System.IO.File.OpenRead(pittag_lu_bigboy_filepath))
        Catch ex As Exception
        End Try

    End Sub
    Private Sub PitTag_Lookup_attributes_2_close()
        Try
            binary_reader_trip.Close()
        Catch ex As Exception
        End Try

        Try
            binary_reader_provisional.Close()
        Catch ex As Exception
        End Try

        Try
            binary_reader_bigboy.Close()
        Catch ex As Exception
        End Try
    End Sub

    Dim binary_reader_trip As IO.BinaryReader = Nothing             ' 0
    Dim binary_reader_provisional As IO.BinaryReader = Nothing      ' 1
    Dim binary_reader_bigboy As IO.BinaryReader = Nothing           ' 2

    Public PitTag_Lookup_attributes_array_2(7) As String
    Private Sub PitTag_Lookup_attributes_2(ByVal tag_hit As Integer, ByVal tag_filepath As String,
                                           Optional output_array As Boolean = False,
                                           Optional pittag_lookup_file_num As Integer = -1)

        Dim rec As New pit_binary_struc

        Dim goofy_binary_date As Int64 = -1

        Dim a_2_species_string As String = ""

        Dim a_6_sex_str As String = ""

        Dim record_len As Integer = 32

        Dim bytes As Byte() = Nothing : ReDim bytes(31) 'ReDim bytes(record_len - 1)

        Dim binary_reader As IO.BinaryReader = Nothing

        Dim binary_mem_reader As IO.BinaryReader = Nothing

        Try
            tagHistory_dataGridView.Rows.Clear()

            ' binary_reader = New IO.BinaryReader(System.IO.File.OpenRead(tag_filepath))
            Select Case pittag_lookup_file_num
                Case 0
                    binary_reader = binary_reader_trip
                Case 1
                    binary_reader = binary_reader_provisional
                Case 2
                    binary_reader = binary_reader_bigboy
            End Select

            Dim memory_stream As New IO.MemoryStream()

            binary_mem_reader = New IO.BinaryReader(memory_stream)

            binary_reader.BaseStream.Seek(tag_hit * record_len, IO.SeekOrigin.Begin)

            binary_reader.Read(bytes, 0, 32)

            memory_stream = New IO.MemoryStream(bytes)

            binary_mem_reader = New IO.BinaryReader(memory_stream)

            rec.a_0_tag_int64 = binary_mem_reader.ReadInt64

            goofy_binary_date = binary_mem_reader.ReadInt64
            rec.a_1_datetime = DateTime.FromBinary(goofy_binary_date)

            rec.a_2_species_bytes = binary_mem_reader.ReadBytes(3)
            a_2_species_string = bytes_2_str_ascii(rec.a_2_species_bytes)

            rec.a_3_tot_len_int16 = binary_mem_reader.ReadInt16

            rec.a_4_fork_len_int16 = binary_mem_reader.ReadInt16

            rec.a_5_weight_single = binary_mem_reader.ReadSingle

            rec.a_6_sex_byte = binary_mem_reader.ReadByte

            a_6_sex_str = byte_2_str_ascii(rec.a_6_sex_byte)

            rec.a_7_location_single = binary_mem_reader.ReadSingle
        Catch ex As Exception
        End Try

        Try
            binary_mem_reader.Close()
        Catch ex As Exception
        End Try

        'Try
        '    binary_reader.Close()
        'Catch ex As Exception
        'End Try

        If output_array = False Then ' write to screen datagridview
            Try
                tagHistory_dataGridView.Rows(0).Cells(0).Value = tag_long_2_hex_str(rec.a_0_tag_int64)
                tagHistory_dataGridView.Rows(0).Cells(1).Value = rec.a_1_datetime.ToString("MM/dd/yyyy HH:mm")
                tagHistory_dataGridView.Rows(0).Cells(2).Value = a_2_species_string
                If rec.a_3_tot_len_int16 <> -999 Then tagHistory_dataGridView.Rows(0).Cells(3).Value = rec.a_3_tot_len_int16
                If rec.a_4_fork_len_int16 <> -999 Then tagHistory_dataGridView.Rows(0).Cells(4).Value = rec.a_4_fork_len_int16
                If rec.a_5_weight_single <> -999 Then tagHistory_dataGridView.Rows(0).Cells(5).Value = rec.a_5_weight_single.ToString("#0.#")
                tagHistory_dataGridView.Rows(0).Cells(6).Value = a_6_sex_str

                If rec.a_7_location_single <> -999 Then
                    If rec.a_7_location_single < pittag_RM_lcr_adder Then
                        tagHistory_dataGridView.Rows(0).Cells(7).Value = rec.a_7_location_single.ToString("#0.##")
                    Else
                        tagHistory_dataGridView.Rows(0).Cells(7).Value = (rec.a_7_location_single Mod pittag_RM_lcr_adder).ToString("#0.##k")
                    End If
                End If

                tagHistory_dataGridView.Visible = True
            Catch ex As Exception
            End Try

        Else                        ' write to string array

            PitTag_Lookup_attributes_array(0) = tag_long_2_hex_str(rec.a_0_tag_int64)
            PitTag_Lookup_attributes_array(1) = rec.a_1_datetime.ToString("MM/dd/yyyy HH:mm")
            PitTag_Lookup_attributes_array(2) = a_2_species_string
            If rec.a_3_tot_len_int16 <> -999 Then
                PitTag_Lookup_attributes_array(3) = rec.a_3_tot_len_int16.ToString
            Else
                PitTag_Lookup_attributes_array(3) = ""
            End If
            If rec.a_4_fork_len_int16 <> -999 Then
                PitTag_Lookup_attributes_array(4) = rec.a_4_fork_len_int16.ToString
            Else
                PitTag_Lookup_attributes_array(4) = ""
            End If
            If rec.a_5_weight_single <> -999 Then
                PitTag_Lookup_attributes_array(5) = rec.a_5_weight_single.ToString("#0.#")
            Else
                PitTag_Lookup_attributes_array(5) = ""
            End If
            PitTag_Lookup_attributes_array(6) = a_6_sex_str

            If rec.a_7_location_single <> -999 Then
                If rec.a_7_location_single < pittag_RM_lcr_adder Then
                    PitTag_Lookup_attributes_array(7) = rec.a_7_location_single.ToString("#0.##")
                Else
                    tagHistory_dataGridView.Rows(0).Cells(7).Value = (rec.a_7_location_single Mod pittag_RM_lcr_adder).ToString("#0.##k")
                End If
            Else
                PitTag_Lookup_attributes_array(7) = ""
            End If

        End If


    End Sub









#End Region  '                                             Load PitTag Lookup Array


#Region "Create PitTag Lookup Array" '                                  Create PitTag Lookup Array


    Dim record_len As Integer = 32

    Dim r_list As New List(Of pit_binary_struc)



    ' =========================================================================================================



    Private Sub pittag_text_to_binary_radiobutton_CheckedChanged(sender As Object, e As EventArgs) Handles pittag_text_to_binary_radiobutton.CheckedChanged,
                                                                                                              pittag_text_to_binary_radiobutton.CheckedChanged,
                                                                                                              pittag_antenna_add_species_radiobutton.CheckedChanged
        If Form__main_init_in_progress() Then Exit Sub

        pittag_text_to_binary_radiobutton_CheckedChanged_actions()

    End Sub

    Private Sub pittag_text_to_binary_radiobutton_CheckedChanged_actions()

        Dim back_color As Color = Color.Red

        If pittag_text_to_binary_radiobutton.Checked Then
            back_color = pittag_text_to_binary_radiobutton.BackColor
            pittag_header_label.Text = pittag_text_to_binary_radiobutton.Text
            pittag_footer_label.Text = "Create PitTag binary lookup file"
            pittag_Input_btn.Text = "1)   Select Input File:     PitTag format tab-delimited text"
            pittag_Output_btn.Text = "2)   Name Output File:   PitTag binary"
            pittag_Create_btn.Text = "3)   Create:   PitTag binary lookup file"
            pittag_input_filepath_label.Text = "c:\dasa\program\pittag_lookup\pittag_provisional.txt"
            pittag_output_filepath_label.Text = "c:\dasa\program\pittag_lookup\pittag_provisional.bin"
            pittag_antenna_add_species_cnt_label.Visible = False
            pittag_antenna_add_species_label.Visible = False
            pittag_antenna_add_species_column_textbox.Visible = False

        ElseIf pittag_binary_to_text_radiobutton.Checked Then
            back_color = pittag_binary_to_text_radiobutton.BackColor
            pittag_header_label.Text = pittag_binary_to_text_radiobutton.Text
            pittag_footer_label.Text = "Create PitTag tab-delimited export file"
            pittag_Input_btn.Text = "1)   Select Input File:     PitTag binary"
            pittag_Output_btn.Text = "2)   Name Output File:   PitTag format tab-delimited text"
            pittag_Create_btn.Text = "3)   Create:   PitTag tab-delimited export file"
            pittag_input_filepath_label.Text = "c:\dasa\program\pittag_lookup\pittag_provisional.bin"
            pittag_output_filepath_label.Text = "c:\dasa\program\pittag_lookup\pittag_provisional.txt"
            pittag_antenna_add_species_cnt_label.Visible = False
            pittag_antenna_add_species_label.Visible = False
            pittag_antenna_add_species_column_textbox.Visible = False

        ElseIf pittag_antenna_add_species_radiobutton.Checked Then
            back_color = pittag_antenna_add_species_radiobutton.BackColor
            pittag_header_label.Text = pittag_antenna_add_species_radiobutton.Text
            pittag_footer_label.Text = pittag_header_label.Text
            pittag_footer_label.Text = "Create Antenna file with Species etc. added"
            pittag_Input_btn.Text = "1)   Select Input File:     Antenna tab-delimited text"
            pittag_Output_btn.Text = "2)   Name Output File:   Antenna tab-delimited text species added"
            pittag_Create_btn.Text = "3)   Create:   Antenna file with Species etc. added"
            pittag_input_filepath_label.Text = "c:\dasa\program\pittag_lookup\antenna.txt"
            pittag_output_filepath_label.Text = "c:\dasa\program\pittag_lookup\antenna_species.txt"
            pittag_antenna_add_species_cnt_label.Visible = True
            pittag_antenna_add_species_cnt_label.Text = "..."
            pittag_antenna_add_species_label.Visible = False 'True
            pittag_antenna_add_species_column_textbox.Visible = False 'True

        End If

        pittag_header_label.BackColor = back_color
        pittag_input_filepath_label.BackColor = back_color
        pittag_output_filepath_label.BackColor = back_color
        pittag_create_status_label.BackColor = back_color
        pittag_create_status_label.Text = "..."
        pittag_output_cnt_label.BackColor = back_color
        pittag_output_cnt_label.Text = "..."
        pittag_footer_label.BackColor = back_color

        pittag_Input_btn.Enabled = True
        pittag_Output_btn.Enabled = True
        pittag_Create_btn.Enabled = True

        pittag_create_status_label.Visible = False
        pittag_output_cnt_label.Visible = False
    End Sub


    Private Sub pittag_input_dialog_btn_Click(sender As Object, e As EventArgs) Handles pittag_Input_btn.Click

        pittag_Input_btn.Enabled = False

        If Not (My.Computer.FileSystem.DirectoryExists(pittag_dir)) Then
            My.Computer.FileSystem.CreateDirectory(pittag_dir)
        End If

        If pittag_text_to_binary_radiobutton.Checked Then
            pittag_input_text_dialog_TextToBinary()

        ElseIf pittag_binary_to_text_radiobutton.Checked Then
            pittag_input_binary_dialog_BinaryToText()

        ElseIf pittag_antenna_add_species_radiobutton.Checked Then
            pittag_input_text_dialog_PitTagAntenna()
        End If

        pittag_Input_btn.Enabled = True
    End Sub


    Private Sub pittag_output_dialog_btn_Click(sender As Object, e As EventArgs) Handles pittag_Output_btn.Click

        pittag_Output_btn.Enabled = False

        If Not (My.Computer.FileSystem.DirectoryExists(pittag_dir)) Then
            My.Computer.FileSystem.CreateDirectory(pittag_dir)
        End If

        If pittag_text_to_binary_radiobutton.Checked Then
            pittag_output_binary_dialog_TextToBinary()

        ElseIf pittag_binary_to_text_radiobutton.Checked Then
            pittag_output_text_dialog_BinaryToText()

        ElseIf pittag_antenna_add_species_radiobutton.Checked Then
            pittag_output_text_dialog_PitTagAntenna()
        End If

        pittag_Output_btn.Enabled = True
    End Sub


    Private Sub pittag_create_btn_Click(sender As Object, e As EventArgs) Handles pittag_Create_btn.Click

        pittag_Create_btn.Enabled = False

        If Not (My.Computer.FileSystem.DirectoryExists(pittag_dir)) Then
            My.Computer.FileSystem.CreateDirectory(pittag_dir)
        End If

        pittag_create_status_label.Visible = True
        pittag_output_cnt_label.Visible = True

        If pittag_text_to_binary_radiobutton.Checked Then
            pittag_output_binary_file_create_TextToBinary()

        ElseIf pittag_binary_to_text_radiobutton.Checked Then
            pittag_output_text_file_create_BinaryToText()

        ElseIf pittag_antenna_add_species_radiobutton.Checked Then
            pittag_output_text_file_create_PitTagAntenna()
        End If

        pittag_Create_btn.Enabled = True
    End Sub



    ' ---------------------------------------------------------------------------------------------
    ' Text to Binary
    ' ---------------------------------------------------------------------------------------------


    Private Sub pittag_input_text_dialog_TextToBinary()

        Dim tabdelimited_input_file_dialog As New OpenFileDialog()
        tabdelimited_input_file_dialog.Title = "Select PitTag Tab Delimited input .txt file"
        tabdelimited_input_file_dialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*"
        tabdelimited_input_file_dialog.FilterIndex = 1
        tabdelimited_input_file_dialog.DefaultExt = "txt"
        tabdelimited_input_file_dialog.InitialDirectory = pittag_dir
        tabdelimited_input_file_dialog.RestoreDirectory = True
        tabdelimited_input_file_dialog.CheckPathExists = True
        tabdelimited_input_file_dialog.CheckFileExists = True
        tabdelimited_input_file_dialog.Multiselect = False
        tabdelimited_input_file_dialog.SupportMultiDottedExtensions = True
        tabdelimited_input_file_dialog.ValidateNames = True
        tabdelimited_input_file_dialog.InitialDirectory = pittag_dir
        tabdelimited_input_file_dialog.FileName = pittag_Provisional_filename & ".txt"

        Dim tabdelimited_input_file_dialog_result As DialogResult = DialogResult.No

        tabdelimited_input_file_dialog_result = tabdelimited_input_file_dialog.ShowDialog

        If Not (tabdelimited_input_file_dialog_result = DialogResult.OK) Then
            pittag_tabdelimited_input_filepath = ""
            pittag_input_filepath_label.Text = "..."
            Exit Sub
        End If

        pittag_tabdelimited_input_filepath = tabdelimited_input_file_dialog.FileName
        pittag_input_filepath_label.Text = pittag_tabdelimited_input_filepath
    End Sub

    Private Sub pittag_output_binary_dialog_TextToBinary()

        If Not (My.Computer.FileSystem.DirectoryExists(pittag_dir)) Then
            My.Computer.FileSystem.CreateDirectory(pittag_dir)
        End If

        Dim binary_output_file_dialog As New SaveFileDialog()
        binary_output_file_dialog.Title = "Set output .bin file"
        binary_output_file_dialog.Filter = "bin files (*.bin)|*.bin|All files (*.*)|*.*"
        binary_output_file_dialog.FilterIndex = 1
        binary_output_file_dialog.DefaultExt = "bin"
        binary_output_file_dialog.RestoreDirectory = True
        binary_output_file_dialog.CheckPathExists = True
        binary_output_file_dialog.CheckFileExists = False
        binary_output_file_dialog.SupportMultiDottedExtensions = True
        binary_output_file_dialog.ValidateNames = True
        binary_output_file_dialog.InitialDirectory = pittag_dir
        binary_output_file_dialog.FileName = pittag_Provisional_filename & ".bin"

        Dim binary_output_file_dialog_result As DialogResult = DialogResult.No

        binary_output_file_dialog_result = binary_output_file_dialog.ShowDialog

        If Not (binary_output_file_dialog_result = DialogResult.OK) Then
            pittag_binary_output_filepath = ""
            pittag_output_filepath_label.Text = "..."
            Exit Sub
        End If

        pittag_binary_output_filepath = binary_output_file_dialog.FileName
        pittag_output_filepath_label.Text = pittag_binary_output_filepath
    End Sub

    Private Sub pittag_output_binary_file_create_TextToBinary()

        Dim back_color As Color = Color.Red
        If pittag_text_to_binary_radiobutton.Checked Then
            back_color = pittag_text_to_binary_radiobutton.BackColor
        ElseIf pittag_binary_to_text_radiobutton.Checked Then
            back_color = pittag_binary_to_text_radiobutton.BackColor
        ElseIf pittag_antenna_add_species_radiobutton.Checked Then
            back_color = pittag_antenna_add_species_radiobutton.BackColor
        End If
        pittag_create_status_label.BackColor = back_color
        pittag_output_cnt_label.BackColor = back_color
        back_color = System.Drawing.Color.LightCoral

        pittag_create_status_label.Text = "Creating PitTag binary lookup file ..."
        pittag_output_cnt_label.Text = "..."
        application_doevents(doevents_true)


        pittag_tabdelimited_input_filepath = pittag_input_filepath_label.Text.Trim

        Dim pittag_inFile As IO.StreamReader = Nothing
        Try
            pittag_inFile = My.Computer.FileSystem.OpenTextFileReader(pittag_tabdelimited_input_filepath)
        Catch ex As Exception
            pittag_create_status_label.Text = "Error unable to open ->" & pittag_tabdelimited_input_filepath & "<-"
            pittag_create_status_label.BackColor = back_color
            pittag_output_cnt_label.BackColor = back_color
            Exit Sub
        End Try


        pittag_binary_output_filepath = pittag_output_filepath_label.Text.Trim

        Dim binary_file_writer As IO.BinaryWriter = Nothing
        Try
            My.Computer.FileSystem.WriteAllText(pittag_binary_output_filepath, "", False)
            binary_file_writer = New IO.BinaryWriter(System.IO.File.OpenWrite(pittag_binary_output_filepath))
        Catch ex As Exception
            pittag_create_status_label.Text = "Error unable to write to ->" & pittag_binary_output_filepath & "<-"
            pittag_create_status_label.BackColor = back_color
            pittag_output_cnt_label.BackColor = back_color
            Exit Sub
        End Try


        r_list = New List(Of pit_binary_struc)

        Dim rec As New pit_binary_struc

        Dim line As String

        Dim reader() As String
        Dim reader_ubound As Integer = 0

        Dim cnt As Integer = 0

        pittag_output_cnt_label.Text = "..." : application_doevents(doevents_true)

        While Not (pittag_inFile.EndOfStream)

            line = pittag_inFile.ReadLine

            If line.Trim.Length > 0 Then

                reader = Split(line.Trim, vbTab)

                reader_ubound = reader.GetUpperBound(0)

                If reader_ubound >= 0 Then
                    If reader(0).Trim.Length > 0 Then
                        Try
                            rec.a_0_tag_int64 = tag_hex_2_long(reader(0).Trim)
                        Catch ex As Exception
                            rec.a_0_tag_int64 = -1
                        End Try
                    Else
                        rec.a_0_tag_int64 = -1
                    End If
                Else
                    rec.a_0_tag_int64 = -1
                End If

                If rec.a_0_tag_int64 <> -1 Then

                    If reader_ubound >= 1 Then
                        If reader(1).Trim.Length > 0 Then
                            Try
                                rec.a_1_datetime = CDate(reader(1).Trim)
                            Catch ex As Exception
                                rec.a_1_datetime = CDate("1/1/1900 00:00")
                            End Try
                        Else
                            rec.a_1_datetime = CDate("1/1/1900 00:00")
                        End If
                    Else
                        rec.a_1_datetime = CDate("1/1/1900 00:00")
                    End If

                    If reader_ubound >= 2 Then
                        If reader(2).Trim.Length > 0 Then
                            Try
                                rec.a_2_species_bytes = str_2_bytes_ascii(reader(2).Trim)
                            Catch ex As Exception
                                rec.a_2_species_bytes = str_2_bytes_ascii("   ")
                            End Try
                        Else
                            rec.a_2_species_bytes = str_2_bytes_ascii("   ")
                        End If
                    Else
                        rec.a_2_species_bytes = str_2_bytes_ascii("   ")
                    End If

                    If reader_ubound >= 3 Then
                        If reader(3).Trim.Length > 0 Then
                            Try
                                rec.a_3_tot_len_int16 = CShort(reader(3).Trim)
                            Catch ex As Exception
                                rec.a_3_tot_len_int16 = -999
                            End Try
                        Else
                            rec.a_3_tot_len_int16 = -999
                        End If
                    Else
                        rec.a_3_tot_len_int16 = -999
                    End If

                    If reader_ubound >= 4 Then
                        If reader(4).Trim.Length > 0 Then
                            Try
                                rec.a_4_fork_len_int16 = CShort(reader(4).Trim)
                            Catch ex As Exception
                                rec.a_4_fork_len_int16 = -999
                            End Try
                        Else
                            rec.a_4_fork_len_int16 = -999
                        End If
                    Else
                        rec.a_4_fork_len_int16 = -999
                    End If

                    If reader_ubound >= 5 Then
                        If reader(5).Trim.Length > 0 Then
                            Try
                                rec.a_5_weight_single = CSng(reader(5).Trim)
                            Catch ex As Exception
                                rec.a_5_weight_single = -999
                            End Try
                        Else
                            rec.a_5_weight_single = -999
                        End If
                    Else
                        rec.a_5_weight_single = -999
                    End If

                    If reader_ubound >= 6 Then
                        If reader(6).Trim.Length > 0 Then
                            Try
                                rec.a_6_sex_byte = str_2_byte_ascii(reader(6).Trim)
                            Catch ex As Exception
                                rec.a_6_sex_byte = 32
                            End Try
                        Else
                            rec.a_6_sex_byte = 32
                        End If
                    Else
                        rec.a_6_sex_byte = 32
                    End If

                    If reader_ubound >= 7 Then
                        If reader(7).Trim.Length > 0 Then
                            Try
                                rec.a_7_location_single = CSng(reader(7).Trim)
                            Catch ex As Exception
                                rec.a_7_location_single = -999
                            End Try
                        Else
                            rec.a_7_location_single = -999
                        End If
                    Else
                        rec.a_7_location_single = -999
                    End If

                    r_list.Add(rec)

                    cnt += 1

                    If (cnt Mod 1000) = 0 Then
                        pittag_output_cnt_label.Text = cnt.ToString : application_doevents(doevents_true)
                    End If

                End If

            End If

        End While

        pittag_inFile.Close()


        Dim memory_stream As New IO.MemoryStream()

        Dim binary_mem_writer As New IO.BinaryWriter(memory_stream)

        Dim bytes As Byte() = Nothing

        pittag_output_cnt_label.Text = "0" : application_doevents(doevents_true)

        Dim i As Integer = 0
        For i = 0 To r_list.Count - 1

            memory_stream = New IO.MemoryStream()

            binary_mem_writer = New IO.BinaryWriter(memory_stream)

            ' 32 byte record length
            binary_mem_writer.Write(r_list.Item(i).a_0_tag_int64)
            binary_mem_writer.Write(r_list.Item(i).a_1_datetime.ToBinary)
            binary_mem_writer.Write(r_list.Item(i).a_2_species_bytes)
            binary_mem_writer.Write(r_list.Item(i).a_3_tot_len_int16)
            binary_mem_writer.Write(r_list.Item(i).a_4_fork_len_int16)
            binary_mem_writer.Write(r_list.Item(i).a_5_weight_single)
            binary_mem_writer.Write(r_list.Item(i).a_6_sex_byte)
            binary_mem_writer.Write(r_list.Item(i).a_7_location_single)

            memory_stream.Seek(0, IO.SeekOrigin.Begin)

            bytes = Nothing

            bytes = memory_stream.ToArray

            binary_file_writer.Write(bytes)

            If ((i Mod 1000) = 0) Then
                pittag_output_cnt_label.Text = i.ToString : application_doevents(doevents_true)
            End If
        Next

        binary_mem_writer.Close()

        binary_file_writer.Close()

        pittag_output_cnt_label.Text = i.ToString("#,###")

        pittag_create_status_label.Text = "Reloading PitTag Lookup Files..." : application_doevents(doevents_true)
        Load_PitTag_Lookup()

        pittag_create_status_label.Text &= " DONE"

        back_color = Color.PaleGreen
        pittag_create_status_label.BackColor = back_color
        pittag_output_cnt_label.BackColor = back_color
    End Sub





    ' ---------------------------------------------------------------------------------------------
    ' Binary to Text
    ' ---------------------------------------------------------------------------------------------

    Private Sub pittag_input_binary_dialog_BinaryToText()

        Dim pittag_binary_input_dialog As New OpenFileDialog()
        pittag_binary_input_dialog.Title = "Select PitTag Binary Input .bin file"
        pittag_binary_input_dialog.Filter = "bin files (*.bin)|*.bin|All files (*.*)|*.*"
        pittag_binary_input_dialog.FilterIndex = 1
        pittag_binary_input_dialog.DefaultExt = "bin"
        pittag_binary_input_dialog.InitialDirectory = pittag_dir
        pittag_binary_input_dialog.RestoreDirectory = True
        pittag_binary_input_dialog.CheckPathExists = True
        pittag_binary_input_dialog.CheckFileExists = True
        pittag_binary_input_dialog.Multiselect = False
        pittag_binary_input_dialog.SupportMultiDottedExtensions = True
        pittag_binary_input_dialog.ValidateNames = True
        pittag_binary_input_dialog.InitialDirectory = pittag_dir
        pittag_binary_input_dialog.FileName = pittag_Provisional_filename & ".bin"

        Dim pittag_binary_input_dialog_result As DialogResult = DialogResult.No

        pittag_binary_input_dialog_result = pittag_binary_input_dialog.ShowDialog

        If Not (pittag_binary_input_dialog_result = DialogResult.OK) Then
            pittag_binary_input_filepath = ""
            pittag_input_filepath_label.Text = "..."
            Exit Sub
        End If

        pittag_binary_input_filepath = pittag_binary_input_dialog.FileName
        pittag_input_filepath_label.Text = pittag_binary_input_filepath
    End Sub

    Private Sub pittag_output_text_dialog_BinaryToText()
        If Not (My.Computer.FileSystem.DirectoryExists(pittag_dir)) Then
            My.Computer.FileSystem.CreateDirectory(pittag_dir)
        End If

        Dim pittag_tabdelimited_output__dialog As New SaveFileDialog()
        pittag_tabdelimited_output__dialog.Title = "Set PitTag Tab Delimited Output .txt file"
        pittag_tabdelimited_output__dialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*"
        pittag_tabdelimited_output__dialog.FilterIndex = 1
        pittag_tabdelimited_output__dialog.DefaultExt = "txt"
        pittag_tabdelimited_output__dialog.InitialDirectory = pittag_dir
        pittag_tabdelimited_output__dialog.RestoreDirectory = True
        pittag_tabdelimited_output__dialog.CheckPathExists = True
        pittag_tabdelimited_output__dialog.CheckFileExists = False
        pittag_tabdelimited_output__dialog.SupportMultiDottedExtensions = True
        pittag_tabdelimited_output__dialog.ValidateNames = True
        pittag_tabdelimited_output__dialog.InitialDirectory = pittag_dir
        pittag_tabdelimited_output__dialog.FileName = pittag_Provisional_filename & ".txt"

        Dim pittag_tabdelimited_output__dialog_result As DialogResult = DialogResult.No

        pittag_tabdelimited_output__dialog_result = pittag_tabdelimited_output__dialog.ShowDialog

        If Not (pittag_tabdelimited_output__dialog_result = DialogResult.OK) Then
            pittag_output_filepath_label.Text = "..."
            pittag_tabdelimited_output_filepath = ""
            Exit Sub
        End If

        pittag_tabdelimited_output_filepath = pittag_tabdelimited_output__dialog.FileName
        pittag_output_filepath_label.Text = pittag_tabdelimited_output_filepath
        pittag_Create_btn.Enabled = True
    End Sub

    Private Sub pittag_output_text_file_create_BinaryToText()

        Dim back_color As Color = Color.Red
        If pittag_text_to_binary_radiobutton.Checked Then
            back_color = pittag_text_to_binary_radiobutton.BackColor
        ElseIf pittag_binary_to_text_radiobutton.Checked Then
            back_color = pittag_binary_to_text_radiobutton.BackColor
        ElseIf pittag_antenna_add_species_radiobutton.Checked Then
            back_color = pittag_antenna_add_species_radiobutton.BackColor
        End If
        pittag_create_status_label.BackColor = back_color
        pittag_output_cnt_label.BackColor = back_color
        back_color = System.Drawing.Color.LightCoral


        pittag_create_status_label.Text = "Creating PitTag tab-delimited export file ..."
        pittag_output_cnt_label.Text = "..."
        application_doevents(doevents_true)


        pittag_binary_input_filepath = pittag_input_filepath_label.Text.Trim

        Dim binary_reader As IO.BinaryReader
        Try
            binary_reader = New IO.BinaryReader(System.IO.File.OpenRead(pittag_binary_input_filepath))
        Catch ex As Exception
            pittag_create_status_label.Text = "Error unable to open ->" & pittag_binary_input_filepath & "<-"
            pittag_create_status_label.BackColor = back_color
            pittag_output_cnt_label.BackColor = back_color
            Exit Sub
        End Try


        pittag_tabdelimited_output_filepath = pittag_output_filepath_label.Text.Trim

        Dim pittag_outFile As IO.StreamWriter = Nothing
        Try
            pittag_outFile = My.Computer.FileSystem.OpenTextFileWriter(pittag_tabdelimited_output_filepath, append:=False)
        Catch ex As Exception
            pittag_create_status_label.Text = "Error unable to write to ->" & pittag_tabdelimited_output_filepath & "<-"
            pittag_create_status_label.BackColor = back_color
            pittag_output_cnt_label.BackColor = back_color
            Exit Sub
        End Try



        Dim outLine As String = ""

        Dim bytes As Byte() = Nothing : ReDim bytes(record_len - 1)

        Dim file_length As Long = binary_reader.BaseStream.Length

        Dim num_recs As Integer = CInt(file_length / record_len)

        Dim memory_stream As New IO.MemoryStream()

        Dim binary_mem_reader As New IO.BinaryReader(memory_stream)

        Dim rec As New pit_binary_struc

        Dim goofy_binary_date As Int64 = -1

        Dim a_2_species_string As String = ""
        Dim a_6_sex_str As String = ""


        Dim i As Integer = 0

        For i = 0 To (num_recs - 1)

            binary_reader.BaseStream.Seek(i * record_len, IO.SeekOrigin.Begin)

            binary_reader.Read(bytes, 0, record_len)

            memory_stream = New IO.MemoryStream(bytes)

            binary_mem_reader = New IO.BinaryReader(memory_stream)

            rec.a_0_tag_int64 = binary_mem_reader.ReadInt64

            goofy_binary_date = binary_mem_reader.ReadInt64

            rec.a_1_datetime = DateTime.FromBinary(goofy_binary_date)

            rec.a_2_species_bytes = binary_mem_reader.ReadBytes(3)

            a_2_species_string = bytes_2_str_ascii(rec.a_2_species_bytes)

            rec.a_3_tot_len_int16 = binary_mem_reader.ReadInt16

            rec.a_4_fork_len_int16 = binary_mem_reader.ReadInt16

            rec.a_5_weight_single = binary_mem_reader.ReadSingle

            rec.a_6_sex_byte = binary_mem_reader.ReadByte
            a_6_sex_str = byte_2_str_ascii(rec.a_6_sex_byte)

            rec.a_7_location_single = binary_mem_reader.ReadSingle


            outLine = tag_long_2_hex_str(rec.a_0_tag_int64) & vbTab
            outLine &= rec.a_1_datetime.ToString("MM/dd/yyyy HH:mm") & vbTab
            outLine &= a_2_species_string & vbTab
            outLine &= rec.a_3_tot_len_int16.ToString & vbTab
            outLine &= rec.a_4_fork_len_int16.ToString & vbTab
            outLine &= rec.a_5_weight_single.ToString & vbTab
            outLine &= a_6_sex_str & vbTab
            outLine &= rec.a_7_location_single.ToString

            pittag_outFile.WriteLine(outLine)

            If ((i Mod 1000) = 0) Then
                pittag_output_cnt_label.Text = i.ToString : application_doevents(doevents_true)
            End If
        Next

        binary_mem_reader.Close()
        binary_reader.Close()

        pittag_outFile.Close()

        pittag_output_cnt_label.Text = i.ToString("#,###")
        pittag_create_status_label.Text &= " DONE"

        back_color = Color.PaleGreen
        pittag_output_cnt_label.BackColor = back_color
        pittag_create_status_label.BackColor = back_color

    End Sub




    ' ---------------------------------------------------------------------------------------------
    ' PitTag Antenna
    ' ---------------------------------------------------------------------------------------------


    Private Sub pittag_input_text_dialog_PitTagAntenna()

        Dim tabdelimited_input_file_dialog As New OpenFileDialog()
        tabdelimited_input_file_dialog.Title = "Select Tab Delimited Input Antenna.txt file"
        tabdelimited_input_file_dialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*"
        tabdelimited_input_file_dialog.FilterIndex = 1
        tabdelimited_input_file_dialog.DefaultExt = "txt"
        tabdelimited_input_file_dialog.InitialDirectory = pittag_dir
        tabdelimited_input_file_dialog.RestoreDirectory = True
        tabdelimited_input_file_dialog.CheckPathExists = True
        tabdelimited_input_file_dialog.CheckFileExists = True
        tabdelimited_input_file_dialog.Multiselect = False
        tabdelimited_input_file_dialog.SupportMultiDottedExtensions = True
        tabdelimited_input_file_dialog.ValidateNames = True
        tabdelimited_input_file_dialog.InitialDirectory = pittag_dir
        tabdelimited_input_file_dialog.FileName = "Antenna.txt"

        Dim tabdelimited_input_file_dialog_result As DialogResult = DialogResult.No

        tabdelimited_input_file_dialog_result = tabdelimited_input_file_dialog.ShowDialog

        If Not (tabdelimited_input_file_dialog_result = DialogResult.OK) Then
            pittag_input_filepath_label.Text = "..."
            pittag_tabdelimited_input_filepath = ""
            Exit Sub
        End If

        pittag_tabdelimited_input_filepath = tabdelimited_input_file_dialog.FileName
        pittag_input_filepath_label.Text = pittag_tabdelimited_input_filepath
    End Sub

    Private Sub pittag_output_text_dialog_PitTagAntenna()

        If Not (My.Computer.FileSystem.DirectoryExists(pittag_dir)) Then
            My.Computer.FileSystem.CreateDirectory(pittag_dir)
        End If

        Dim pittag_tabdelimited_output__dialog As New SaveFileDialog()
        pittag_tabdelimited_output__dialog.Title = "Set Tab Delimited Output Antenna_species.txt file"
        pittag_tabdelimited_output__dialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*"
        pittag_tabdelimited_output__dialog.FilterIndex = 1
        pittag_tabdelimited_output__dialog.DefaultExt = "txt"
        pittag_tabdelimited_output__dialog.InitialDirectory = pittag_dir
        pittag_tabdelimited_output__dialog.RestoreDirectory = True
        pittag_tabdelimited_output__dialog.CheckPathExists = True
        pittag_tabdelimited_output__dialog.CheckFileExists = False
        pittag_tabdelimited_output__dialog.SupportMultiDottedExtensions = True
        pittag_tabdelimited_output__dialog.ValidateNames = True
        pittag_tabdelimited_output__dialog.InitialDirectory = pittag_dir
        pittag_tabdelimited_output__dialog.FileName = "Antenna_species.txt"

        Dim pittag_tabdelimited_output__dialog_result As DialogResult = DialogResult.No

        pittag_tabdelimited_output__dialog_result = pittag_tabdelimited_output__dialog.ShowDialog

        If Not (pittag_tabdelimited_output__dialog_result = DialogResult.OK) Then
            pittag_output_filepath_label.Text = "..."
            pittag_tabdelimited_output_filepath = ""
            Exit Sub
        End If

        pittag_tabdelimited_output_filepath = pittag_tabdelimited_output__dialog.FileName
        pittag_output_filepath_label.Text = pittag_tabdelimited_output_filepath
    End Sub

    Private Sub pittag_output_text_file_create_PitTagAntenna()

        Dim back_color As Color = Color.Red
        If pittag_text_to_binary_radiobutton.Checked Then
            back_color = pittag_text_to_binary_radiobutton.BackColor
        ElseIf pittag_binary_to_text_radiobutton.Checked Then
            back_color = pittag_binary_to_text_radiobutton.BackColor
        ElseIf pittag_antenna_add_species_radiobutton.Checked Then
            back_color = pittag_antenna_add_species_radiobutton.BackColor
        End If
        pittag_create_status_label.BackColor = back_color
        pittag_output_cnt_label.BackColor = back_color
        back_color = System.Drawing.Color.LightCoral


        pittag_create_status_label.Text = "Creating Antenna file with Species etc. added ..."
        pittag_output_cnt_label.Text = "..."
        pittag_antenna_add_species_cnt_label.Text = "..."
        application_doevents(doevents_true)


        'Dim read_column_prob As Boolean = False
        'If IsNothing(pittag_antenna_add_species_column_textbox.Text) Then
        '    read_column_prob = True
        'ElseIf pittag_antenna_add_species_column_textbox.Text.Trim.Length <= 0 Then
        '    read_column_prob = True
        'ElseIf Not (IsNumeric(pittag_antenna_add_species_column_textbox.Text.Trim)) Then
        '    read_column_prob = True
        'End If
        'If read_column_prob Then
        '    pittag_create_status_label.Text = "Error unable to convert column to a number->" & pittag_antenna_add_species_column_textbox.Text.Trim & "<-"
        '    pittag_create_status_label.BackColor = back_color
        '    pittag_output_cnt_label.BackColor = back_color
        '    Exit Sub
        'End If
        'Dim read_column As Integer = -1
        'Try
        '    read_column = CInt(Val(pittag_antenna_add_species_column_textbox.Text.Trim))
        '    read_column -= -1
        'Catch ex As Exception
        '    pittag_create_status_label.Text = "Error unable to convert column to a number->" & pittag_antenna_add_species_column_textbox.Text.Trim & "<-"
        '    pittag_create_status_label.BackColor = back_color
        '    pittag_output_cnt_label.BackColor = back_color
        '    Exit Sub
        'End Try


        pittag_tabdelimited_input_filepath = pittag_input_filepath_label.Text.Trim

        Dim pittag_inFile As IO.StreamReader = Nothing
        Try
            pittag_inFile = My.Computer.FileSystem.OpenTextFileReader(pittag_tabdelimited_input_filepath)
        Catch ex As Exception
            pittag_create_status_label.Text = "Error unable to open ->" & pittag_tabdelimited_input_filepath & "<-"
            pittag_create_status_label.BackColor = back_color
            pittag_output_cnt_label.BackColor = back_color
            Try
                pittag_inFile.Close()
            Catch ex2 As Exception
            End Try
            Exit Sub
        End Try

        pittag_tabdelimited_output_filepath = pittag_output_filepath_label.Text.Trim

        Dim pittag_outFile As IO.StreamWriter = Nothing
        Try
            My.Computer.FileSystem.WriteAllText(pittag_tabdelimited_output_filepath, "", False)
            pittag_outFile = My.Computer.FileSystem.OpenTextFileWriter(pittag_tabdelimited_output_filepath, append:=False)
        Catch ex As Exception
            pittag_create_status_label.Text = "Error unable to write to ->" & pittag_tabdelimited_output_filepath & "<-"
            pittag_create_status_label.BackColor = back_color
            pittag_output_cnt_label.BackColor = back_color
            Try
                pittag_outFile.Close()
            Catch ex2 As Exception
                ' Dim z = 3
            End Try
            Exit Sub
        End Try


        PitTag_Lookup_attributes_2_open()



        Dim line As String
        Dim line_out As String
        Dim read_column As Integer = -1
        Dim reader() As String
        Dim found_Tag_History As Boolean

        Dim cnt_tag_history As Integer = 0
        Dim cnt_recs As Integer = 0


        ' find pittag column

        '   define read_column

        While Not (pittag_inFile.EndOfStream)

            line = pittag_inFile.ReadLine

            If line.Trim.Length > 0 Then

                reader = Split(line.Trim, vbTab)

                For i = 0 To reader.GetUpperBound(0)
                    If reader(i).Trim.Length = 14 Then
                        If reader(i).Substring(3, 1) = "." Then
                            read_column = i
                            Exit For
                        End If
                    End If
                Next
            End If

            If read_column >= 0 Then Exit While

        End While

        pittag_inFile.Close()


        If read_column >= 0 Then

            Dim tmp_date As Date = Nothing

            '
            ' none of this pointer repositioning works like it should 2019-11-06
            ' - closed and reopended file to get to begining
            '
            'pittag_inFile.BaseStream.Seek(0, 0)
            'pittag_inFile.BaseStream.Position = 0
            'pittag_inFile.BaseStream.Flush()
            'pittag_inFile.BaseStream.Position = 0
            'pittag_inFile.BaseStream.Seek(0, 0)
            '
            '

            pittag_inFile = My.Computer.FileSystem.OpenTextFileReader(pittag_tabdelimited_input_filepath)


            While Not (pittag_inFile.EndOfStream)

                line = pittag_inFile.ReadLine

                If line.Trim.Length > 0 Then

                    line_out = line.Trim

                    reader = Split(line.Trim, vbTab)
                    Try
                        If reader.GetUpperBound(0) >= read_column Then
                            found_Tag_History = PitTag_Lookup_2(reader(read_column).Trim, output_array:=True)
                        End If
                    Catch ex As Exception
                        pittag_create_status_label.Text = "Error unable to read line: " & (cnt_recs + 1).ToString & " column: ->" & pittag_antenna_add_species_column_textbox.Text.Trim & "<-"
                        pittag_create_status_label.BackColor = back_color
                        pittag_output_cnt_label.BackColor = back_color
                        pittag_inFile.Close()
                        pittag_outFile.Close()
                        PitTag_Lookup_attributes_2_close()
                        Exit Sub
                    End Try

                    If found_Tag_History Then

                        For i = 0 To 7
                            'If i = 1 Then
                            '    Try
                            '        tmp_date = DateTime.Parse(PitTag_Lookup_attributes_array(i))
                            '        PitTag_Lookup_attributes_array(i) = tmp_date.ToString("MM/dd/yyyy HH:mm")
                            '    Catch ex As Exception
                            '        Dim z = 3

                            '        PitTag_Lookup_attributes_array(i) = "08/23/2018 16:40:00"
                            '        tmp_date = DateTime.Parse(PitTag_Lookup_attributes_array(i))
                            '        PitTag_Lookup_attributes_array(i) = tmp_date.ToString("MM/dd/yyyy HH:mm")
                            '    End Try
                            'End If
                            line_out += vbTab & PitTag_Lookup_attributes_array(i)
                        Next

                        cnt_tag_history += 1
                        If (cnt_tag_history Mod 1000) = 0 Then
                            'pittag_antenna_add_species_cnt_label.Text = cnt_tag_history.ToString
                            'pittag_output_cnt_label.Text = cnt_recs.ToString

                            c_ctrl_invoke.decoderRing_Set(pittag_antenna_add_species_cnt_label, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Text, cnt_tag_history.ToString)
                            c_ctrl_invoke.decoderRing_Set(pittag_output_cnt_label, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Text, cnt_recs.ToString)

                        End If
                    End If

                    pittag_outFile.WriteLine(line_out)

                    cnt_recs += 1
                    If (cnt_recs Mod 1000) = 0 Then
                        'pittag_antenna_add_species_cnt_label.Text = cnt_tag_history.ToString
                        'pittag_output_cnt_label.Text = cnt_recs.ToString

                        c_ctrl_invoke.decoderRing_Set(pittag_antenna_add_species_cnt_label, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Text, cnt_tag_history.ToString)
                        c_ctrl_invoke.decoderRing_Set(pittag_output_cnt_label, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Text, cnt_recs.ToString)

                    End If
                    application_doevents(doevents_true)
                End If

            End While

        End If

        Try
            pittag_inFile.Close()
        Catch ex As Exception
        End Try

        pittag_outFile.Close()

        PitTag_Lookup_attributes_2_close()


        pittag_antenna_add_species_cnt_label.Text = cnt_tag_history.ToString("#,###")
        pittag_output_cnt_label.Text = cnt_recs.ToString("#,###")
        pittag_create_status_label.Text &= " Done"

        back_color = Color.PaleGreen
        pittag_output_cnt_label.BackColor = back_color
        pittag_create_status_label.BackColor = back_color

    End Sub



#End Region'                                             Create PitTag Lookup Array


#Region "Util Pittag"


    ' =========================================================================================================


    Public Function byte_2_str_ascii(ByVal b As Byte) As String
        Dim result As String = ""
        Try
            result = Chr(b)
        Catch ex As Exception
            result = ""
        End Try
        Return result
    End Function
    Public Function bytes_2_str_ascii(ByVal bytes() As Byte) As String
        Dim result As String = ""

        Try
            result = System.Text.ASCIIEncoding.ASCII.GetString(bytes)
        Catch ex As Exception
            result = ""
        End Try

        Return result
    End Function

    Public Function str_2_byte_ascii(ByVal str As String) As Byte
        Dim result As Byte = Nothing

        Try
            result = CByte(Asc(str))
        Catch ex As Exception
            result = Nothing
        End Try

        Return result
    End Function
    Public Function str_2_bytes_ascii(ByVal str As String) As Byte()
        Dim result As Byte() = Nothing

        Try
            result = System.Text.Encoding.ASCII.GetBytes(str)
        Catch ex As Exception
            result = Nothing
        End Try

        Return result
    End Function


    Public Function tag_hex_2_long(ByVal tag_hex As String) As Long

        Dim result As Long = -1

        Const ten_14 As Long = CLng(10 ^ 14)
        Try
            Dim tag_split = Split(tag_hex.Trim, ".")
            result = (Convert.ToInt64(tag_split(0), 16) * ten_14) + Convert.ToInt64(tag_split(1), 16)
        Catch ex As Exception
            result = -1
        End Try

        Return result

        '
        '  3D9.1BF260EE97       hex     (base 16)
        '  985 120030555799     decimal (base 10)
        '
        ' 4095               = FFF
        '      1099511627775 =     FFFFFFFFFF
        ' 409501099511627775 = FFF.FFFFFFFFFF max tag num {threw in 0 in between low and high parts of tag}
        '9223372036854775807 max long (signed)
        '
        ' http://www.npafc.org/new/publications/Documents/PDF%202008/1106(USA).pdf
        '
    End Function


    Public Function tag_long_2_hex_str(ByVal tag_long As Long) As String

        Dim result As String = ""

        Const ten_14 As Long = CLng(10 ^ 14)

        Dim high_str As String = ""
        Dim low_str As String = ""
        Try
            high_str = Hex(CLng(tag_long / ten_14)).ToString
            If high_str.Length < 3 Then
                high_str = StrDup((3 - high_str.Length), "0") & high_str
            End If

            low_str = Hex(CLng(tag_long - (CLng(tag_long / ten_14) * ten_14))).ToString
            If low_str.Length < 10 Then
                low_str = StrDup(10 - low_str.Length, "0") & low_str
            End If

            result = high_str & "." & low_str
        Catch ex As Exception
            result = ""
        End Try

        Return result

        '
        '  3D9.1BF260EE97       hex     (base 16)
        '  985 120030555799     decimal (base 10)
        '
        ' 4095               = FFF
        '      1099511627775 =     FFFFFFFFFF
        ' 409501099511627775 = FFF.FFFFFFFFFF max tag num {threw in 0 in between low and high parts of tag}
        '9223372036854775807 max long (signed)
        '
        ' http://www.npafc.org/new/publications/Documents/PDF%202008/1106(USA).pdf
        '
    End Function


    ' =========================================================================================================


#End Region


#End Region '                                                         PitTag BinaryReview_first_time_visible


#Region "form__main" '                                                  form__Main


#Region "Main --- Form__main_init_in_progress_label - Click"


    Private Sub Form__main_init_in_progress_label_Click(sender As Object, e As EventArgs) Handles Form__main_Curtain_label.Click
        Form__main_Curtain_label.Visible = False
    End Sub


#End Region


#Region "Main --- Sys_Action_Status_label_ - Click"
    Private Sub Sys_Action_Status_label_Click(sender As Object, e As EventArgs) Handles Sys_Action_Status_label.Click
        Try
            If status_window_external_exists Then
                status_window_external_form.BringToFront()
            End If
        Catch ex As Exception
        End Try
    End Sub

    Dim discoverTagReader_canceling As Boolean = False
    Private Sub Sys_Action_Status_label_DoubleClick(sender As Object, e As EventArgs) Handles Sys_Action_Status_label.DoubleClick
        Sys_Action_Status_label_DoubleClick_actions()
    End Sub

    Sub Sys_Action_Status_label_DoubleClick_actions()
        Try
            If ((status_window_external_exists) And (discoverTagReader_canceling = False)) Then
                discoverTagReader_canceling = True
                Sys_Display_Action_Notice(on_TRUE_off_FALSE:=True, Display_Notice:="Discover Tag Reader", Canceling:=True)
                c_dasa_FishTagReader.discoverTagReader_cancel()
                discoverTagReader_canceling = False
            End If
        Catch ex As Exception
            discoverTagReader_canceling = False
        End Try
    End Sub

#End Region


#Region "Main --- Scan Dups"

    Dim Main_Dups_AllowRejectPrompt_123 As Integer = 1

    Private Sub Main_Dups_Allow_checkbox_MouseUp(sender As Object, e As EventArgs) Handles Main_Dups_Allow_checkbox.MouseUp
        Main_Dups_AllowRejectPrompt_123 = 1
        Main_Dups_Allow_checkbox.Checked = True : Main_Dups_Allow_checkbox.ForeColor = TextColor_Main_TagDupsAllow
        Main_Dups_Reject_checkbox.Checked = False : Main_Dups_Reject_checkbox.ForeColor = SystemColors.ControlText
        Main_Dups_Prompt_checkbox.Checked = False : Main_Dups_Prompt_checkbox.ForeColor = SystemColors.ControlText
    End Sub

    Private Sub Main_Dups_Reject_checkbox_MouseUp(sender As Object, e As EventArgs) Handles Main_Dups_Reject_checkbox.MouseUp
        Main_Dups_AllowRejectPrompt_123 = 2
        Main_Dups_Allow_checkbox.Checked = False : Main_Dups_Allow_checkbox.ForeColor = SystemColors.ControlText
        Main_Dups_Reject_checkbox.Checked = True : Main_Dups_Reject_checkbox.ForeColor = TextColor_Main_TagDupsReject
        Main_Dups_Prompt_checkbox.Checked = False : Main_Dups_Prompt_checkbox.ForeColor = SystemColors.ControlText
    End Sub

    Private Sub Main_Dups_Prompt_checkbox_MouseUp(sender As Object, e As EventArgs) Handles Main_Dups_Prompt_checkbox.MouseUp
        Main_Dups_AllowRejectPrompt_123 = 3
        Main_Dups_Allow_checkbox.Checked = False : Main_Dups_Allow_checkbox.ForeColor = SystemColors.ControlText
        Main_Dups_Reject_checkbox.Checked = False : Main_Dups_Reject_checkbox.ForeColor = SystemColors.ControlText
        Main_Dups_Prompt_checkbox.Checked = True : Main_Dups_Prompt_checkbox.ForeColor = TextColor_Main_TagDupsPrompt
    End Sub



    Private Sub Main_Dups_PromptAccept_button_Click(sender As Object, e As EventArgs) Handles Main_Dups_PromptAccept_button.Click

    End Sub

    Private Sub Main_Dups_PromptClear_button_Click(sender As Object, e As EventArgs) Handles Main_Dups_PromptClear_button.Click

    End Sub



    'Private Sub Main_Dups_Allow_button_Click(sender As Object, e As EventArgs) Handles Main_Dups_Allow_button.Click
    '    Main_Dups_Allow_button.BackColor = BackColor_Main_TagDupsAllow
    '    Main_Dups_Reject_button.BackColor = SystemColors.Control
    '    Main_Dups_Prompt_button.BackColor = SystemColors.Control
    'End Sub

    'Private Sub Main_Dups_Reject_button_Click(sender As Object, e As EventArgs) Handles Main_Dups_Reject_button.Click
    '    Main_Dups_Allow_button.BackColor = SystemColors.Control
    '    Main_Dups_Reject_button.BackColor = BackColor_Main_TagDupsReject
    '    Main_Dups_Prompt_button.BackColor = SystemColors.Control
    'End Sub

    'Private Sub Main_Dups_Prompt_button_Click(sender As Object, e As EventArgs) Handles Main_Dups_Prompt_button.Click
    '    Main_Dups_Allow_button.BackColor = SystemColors.Control
    '    Main_Dups_Reject_button.BackColor = SystemColors.Control
    '    Main_Dups_Prompt_button.BackColor = BackColor_Main_TagDupsPrompt
    'End Sub


    'Private Sub Main_ScanBuf_AllowDUPS_btn_rad_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
    '    If Form__main_init_in_progress() Then Exit Sub


    '    'If Main_ScanBuf_AllowDUPS_btn_rad.Checked = True Then
    '    ' scanAllowDups = True
    '    'End If
    'End Sub


    'Private Sub Main_ScanBuf_NoDUPS_btn_rad_CheckedChanged(ByVal sender As System.Object, ByVal e As System.EventArgs)
    '    If Form__main_init_in_progress() Then Exit Sub

    '    'If Main_ScanBuf_NoDUPS_btn_rad.Checked = True Then
    '    '    scanAllowDups = False
    '    'End If
    'End Sub


#End Region


#Region "Main --- Battery Status"

    Private Sub Main_Timer_Battery_Status_Tick(sender As Object, e As EventArgs) Handles Main_Timer_Battery_Status_timer.Tick
        If StatusTimers_TrueON_FalseDEBUG Then batteryStatus()
    End Sub


    Private Sub batteryStatus()

        If SystemInformation.PowerStatus.PowerLineStatus = PowerLineStatus.Online Then
            Main_pwrSource_Display_lab.Text = "power: External"
            If (SystemInformation.PowerStatus.BatteryChargeStatus And BatteryChargeStatus.Charging) = BatteryChargeStatus.Charging Then
                Main_pwrSource_Display_lab.Text += " Charging"
            End If
        Else
            Main_pwrSource_Display_lab.Text = "power: Internal"
        End If

        Dim batteryPercent As Integer = CInt((SystemInformation.PowerStatus.BatteryLifePercent * 100.0))
        If (SystemInformation.PowerStatus.BatteryChargeStatus And BatteryChargeStatus.NoSystemBattery) = BatteryChargeStatus.NoSystemBattery Then
            batteryPercent = 0
        End If
        If batteryPercent < 0 Then batteryPercent = 0

        If batteryPercent >= 25 Then
            Main_pwrBattery_Display_progbar.ForeColor = ProgressBarColor_BatteryStatus_OK
        ElseIf batteryPercent >= 15 Then
            Main_pwrBattery_Display_progbar.ForeColor = ProgressBarColor_BatteryStatus_Warn
        Else
            Main_pwrBattery_Display_progbar.ForeColor = ProgressBarColor_BatteryStatus_Low
        End If

        Main_pwrBattery_Display_lab.Text = batteryPercent.ToString & "%"

        Main_pwrBattery_Display_progbar.Value = CInt(batteryPercent)

        application_doevents()
    End Sub


    Private Sub Main_pwrBattery_Display_progbar_Click(sender As Object, e As EventArgs) Handles Main_pwrBattery_Display_progbar.Click,
                                                                                                Main_pwrBattery_Display_lab.Click,
                                                                                                Main_pwrSource_Display_lab.Click
        If My.Computer.Keyboard.AltKeyDown = False Then
            ' main point here is to blank the screen fields so user will know battery update happened, otherwise the screen update is too fast for the eye to catch.
            For i As Integer = 0 To 3
                Dim sw As Stopwatch = Stopwatch.StartNew()
                Do
                    Me.Main_pwrBattery_Display_lab.Text = ""
                    Me.Main_pwrSource_Display_lab.Text = ""
                    application_doevents()
                Loop Until sw.ElapsedMilliseconds > 70
                sw.Stop()
            Next

            batteryStatus()
            application_doevents()

        Else                                        ' for debugging, turn off battery status

            If Main_Timer_Battery_Status_timer.Enabled Then
                Main_Timer_Battery_Status_timer.Enabled = False
                MsgBox("Battery Status Checking (once/minute): NOT ENABLED")
            Else
                Main_Timer_Battery_Status_timer.Enabled = True
                MsgBox("Battery Status Checking (once/minute): ENABLED")
            End If

        End If

    End Sub

#End Region


#Region "Main --- Display Time"

    Private Sub main_DateTimeDisplay_label_Click(sender As Object, e As EventArgs) Handles main_DateTimeDisplay_label.Click
        If My.Computer.Keyboard.AltKeyDown = True Then
            System_Clock_Display_toggle()
        Else
            If SetScrollock_active = False Then
                If My.Computer.Keyboard.ScrollLock Then
                    Special_Advanced_Program_Mode(False, True)
                Else
                    Special_Advanced_Program_Mode(True, True)
                End If
            End If
        End If
    End Sub

#End Region


#Region "Main --- Cancel_Check_Field_Override_button_setup_Init"
    Private Sub Cancel_Check_Field_Override_button_setup_Init()
        Cancel_Check_Field_Override_button.Size = New System.Drawing.Size(180, 24)
    End Sub
#End Region


#Region "Main --- Cancel_Check_Field_Override_button"


    Private Sub Cancel_Check_Field_Override_button_Click(sender As Object, e As EventArgs) Handles Cancel_Check_Field_Override_button.Click
        Cancel_Check_Field_Override_button.Visible = False
        For i As Integer = 0 To fctrl.GetUpperBound(0)
            fctrl(i).chk_field_Override = False
            If fctrl(i).Ctrl.Text = "-999" Then
                fctrl(i).Ctrl.Text = ""
            End If
        Next
        chkFields()
    End Sub


#End Region


#Region "Main --- Tab Indicators - Click"


    Private Sub tab_indicator_label_mouseketeered(sender As Object, e As EventArgs) Handles tab_system_indicator_label.MouseUp,
                                                                                            tab_sample_indicator_label.MouseUp,
                                                                                            tab_specimen_indicator_label.MouseUp,
                                                                                            tab_vie_indicator_label.MouseUp,
                                                                                            tab_review_indicator_label.MouseUp
        Dim sender_name As String = DirectCast(sender, Control).Name

        Try
            main__tabcontrol.SelectedIndex = Array.IndexOf(tab_indicator_str, sender_name)
            application_doevents()
            main__tabcontrol_SelectedIndexChanged()
            application_doevents()
            chk_first_field_not_ok_focus(Array.IndexOf(tab_indicator_str, sender_name))
        Catch ex As Exception
            MsgBox("Err: Unable to set tab index for: " & sender_name, MsgBoxStyle.Critical)
        End Try

    End Sub


#End Region


#Region "Main --- tagHistory, tickerTape, species_cnt, tallyCounter"

    Private Sub tagHistory_show_checkbox_CheckedChanged(sender As Object, e As EventArgs) Handles tagHistory_show_checkbox.CheckedChanged,
                                                                                                  tagHistory_show_lab.Click

        If Form__main_init_in_progress() Then Exit Sub

        If DirectCast(sender, Control).GetType.Name = sys_ctrl_types_str(sys_ctrl_types_enum.e_Label) Then
            tagHistory_show_checkbox.Checked = Not (tagHistory_show_checkbox.Checked)
        End If

        If tagHistory_show_checkbox.Checked Then
            tagHistory_ON = True
            ' tagHistory_dataGridView.Visible = True
        Else
            tagHistory_ON = False
            tagHistory_dataGridView.Visible = False
        End If

        My.Settings.last_tagHistory_ON = tagHistory_ON
        My.Settings.Save()

    End Sub


    Private Sub tickerTape_show_checkbox_CheckedChanged(sender As Object, e As EventArgs) Handles tickerTape_show_checkbox.CheckedChanged,
                                                                                                  tickerTape_show_lab.Click

        If DirectCast(sender, Control).GetType.Name = sys_ctrl_types_str(sys_ctrl_types_enum.e_Label) Then
            tickerTape_show_checkbox.Checked = Not (tickerTape_show_checkbox.Checked)
        End If

        If tickerTape_show_checkbox.Checked Then
            tickerTape_dataGridView.Rows.Clear()
            tickerTape_dataGridView.Location = New Point(514, 0)
            tickerTape_dataGridView.Size = New Size(494, 124)
            tickerTape_dataGridView.Visible = True
            tickerTape_ON = True
        Else
            tickerTape_ON = False
            tickerTape_dataGridView.Visible = False
        End If
    End Sub

    Private Sub tickerTape_addrow(Optional ByVal datatableCells() As Object = Nothing)
        If tickerTape_ON = False Then Exit Sub

        If tickerTape_dataGridView.Rows.Count >= tickerTape_max_rows Then
            tickerTape_dataGridView.Rows.RemoveAt(0)
        End If

        For i As Integer = 0 To tickerTape_field_indexes.GetUpperBound(0)
            If i = 1 Then
                If (edit_active Or delete_active) Then
                    Dim tmp As String = datatableCells(tickerTape_field_indexes(i) + datatableCell_SkipToDataCell).ToString
                    tickerTape_row_add_vals(1) = Mid(tmp, 8, 2) & "/" &
                                                 Mid(tmp, 10, 2) & "/" &
                                                 Mid(tmp, 6, 2) & " " &
                                                 Mid(tmp, 13, 2) & ":" &
                                                 Mid(tmp, 15, 2) & ":" &
                                                 Mid(tmp, 18, 2)
                Else
                    tickerTape_row_add_vals(1) = CreateDateTime_external.ToString("MM/dd/yyyy HH:mm")
                End If
            ElseIf i = 2 Then
                If delete_active Then
                    tickerTape_row_add_vals(i) = datatableCells(tickerTape_field_indexes(i) + datatableCell_SkipToDataCell).ToString
                Else
                    Dim species_code() As String = Split(fctrl(tickerTape_field_indexes(i)).Ctrl.Text, " ")
                    tickerTape_row_add_vals(i) = species_code(0)
                End If

            ElseIf i = 6 Then
                If delete_active Then
                    tickerTape_row_add_vals(i) = datatableCells(tickerTape_field_indexes(i) + datatableCell_SkipToDataCell).ToString
                Else
                    Dim sex_code() As String = Split(fctrl(tickerTape_field_indexes(i)).Ctrl.Text, " ")
                    tickerTape_row_add_vals(i) = Mid(sex_code(0), 1, 2)
                End If

            ElseIf i = 7 Then
                If edit_active Then
                    tickerTape_row_add_vals(i) = "e"
                ElseIf delete_active Then
                    tickerTape_row_add_vals(i) = "d"
                Else
                    tickerTape_row_add_vals(i) = ""
                End If
            Else
                If delete_active Then
                    tickerTape_row_add_vals(i) = datatableCells(tickerTape_field_indexes(i) + datatableCell_SkipToDataCell).ToString
                Else
                    Try
                        If tickerTape_field_indexes(i) >= 0 Then
                            tickerTape_row_add_vals(i) = fctrl(tickerTape_field_indexes(i)).Ctrl.Text
                        End If
                    Catch ex As Exception

                    End Try
                End If

            End If
        Next

        tickerTape_dataGridView.Rows.Add(tickerTape_row_add_vals)

        tickerTape_dataGridView.ClearSelection()
    End Sub



    Private Sub speciesCnt_show_checkbox_CheckedChanged(sender As Object, e As EventArgs) Handles speciesCnt_show_checkbox.CheckedChanged,
                                                                                                  speciesCnt_show_lab.Click

        If DirectCast(sender, Control).GetType.Name = sys_ctrl_types_str(sys_ctrl_types_enum.e_Label) Then
            speciesCnt_show_checkbox.Checked = Not (speciesCnt_show_checkbox.Checked)
        End If

        If speciesCnt_show_checkbox.Checked Then
            speciesCnt_ON = True
            speciesCntRefresh()
            SpeciesCnt_panel.Visible = True
        Else
            speciesCnt_ON = False
            SpeciesCnt_panel.Visible = False
        End If
    End Sub


    Private Sub tallyCounter_show_checkbox_CheckedChanged(sender As Object, e As EventArgs) Handles tallyCounter_show_checkbox.CheckedChanged,
                                                                                                    tallyCounter_show_lab.Click

        If DirectCast(sender, Control).GetType.Name = sys_ctrl_types_str(sys_ctrl_types_enum.e_Label) Then
            tallyCounter_show_checkbox.Checked = Not (tallyCounter_show_checkbox.Checked)
        End If

        If tallyCounter_show_checkbox.Checked Then
            tallyCounter_panel.Visible = True
        Else
            tallyCounter_panel.Visible = False
        End If
    End Sub

    Private Sub tally_clicker_btn_Click(sender As Object, e As EventArgs) Handles tally_clicker_btn.Click
        tally_clicker_btn_Click_actions()
    End Sub
    Private Sub tally_clicker_btn_Click_actions()

        keyboard_drain(KeyCode_last)

        If My.Computer.Keyboard.ShiftKeyDown Then
            Tally_cnt -= 1
            If Tally_cnt < 0 Then Tally_cnt = 0
        ElseIf My.Computer.Keyboard.AltKeyDown Then
            Tally_cnt = 0
        ElseIf My.Computer.Keyboard.CtrlKeyDown Then
            Tally_cnt = 0
        Else
            Tally_cnt += 1
        End If

        tally_click_Display()
    End Sub
    Private Sub tally_click_Reset_btn_Click(sender As Object, e As EventArgs) Handles tally_click_Reset_btn.Click
        Tally_cnt = 0 : tally_click_Display()
    End Sub

    Private Sub tally_click_Minus_btn_Click(sender As Object, e As EventArgs) Handles tally_click_Minus_btn.Click
        Tally_cnt -= 1
        If Tally_cnt < 0 Then Tally_cnt = 0
        tally_click_Display()
    End Sub

    Private Sub tally_click_Plus()
        Tally_cnt += 1
        tally_click_Display()
    End Sub

    Dim tally_click_display_alternate As Boolean = False
    Dim tally_click_display_alternate_label As Label = Nothing
    Dim tally_click_display_alternate_panel As Panel = Nothing
    Private Sub tally_click_Display()
        tally_cnt_label.Text = Tally_cnt.ToString
        If tally_click_display_alternate Then tally_click_display_alternate_label.Text = Tally_cnt.ToString
    End Sub




#End Region



#End Region '                                                            form__Main - Scan dupes - Battery status


#Region "tab_System" '                                                  tab_System


#Region "Sys_Devices" '                                                             Sys_Devices


    ' ----------------------------------------------------------------------------------------------------------------------------------------------------------------
    '                                                                               tab_Devices
    ' ----------------------------------------------------------------------------------------------------------------------------------------------------------------

    ' System_devices_Exit_button
    Private Sub System_devices_Exit_button_Click(sender As Object, e As EventArgs) Handles System_devices_Exit_button.Click
        System.Environment.Exit(0)
    End Sub


    ' Sys_System_Clock_Display_timer_Tick
    Private Sub Sys_System_Clock_Display_timer_Tick(sender As System.Object, e As System.EventArgs) Handles Sys_System_Clock_Display_timer.Tick
        If StatusTimers_TrueON_FalseDEBUG Then Sys_System_Clock_Display_DateTime()
    End Sub

    ' Sys_System_Clock_Display_DateTime
    Private Sub Sys_System_Clock_Display_DateTime()
        Dim current_time As Date = Now
        If main__tabcontrol_TabPages_LastFocused = tab_index_enum.e_System Then
            Sys_System_Clock_Display_label.Text = current_time.ToString("MM/dd/yyyy HH:mm:ss")
        End If
        main_DateTimeDisplay_label.Text = current_time.ToString("yyyy\-MMM\-dd   HH:mm:ss")
        application_doevents()
    End Sub

    ' Sys_System_Clock_Display_label --- same as clicking Sys_System_Clock_Adjust_button
    Private Sub Sys_System_Clock_Display_label_Click(sender As System.Object, e As System.EventArgs) Handles Sys_System_Clock_Display_label.Click
        If My.Computer.Keyboard.AltKeyDown = False Then
            Sys_System_Clock_Adjust_button_action()
        Else
            System_Clock_Display_toggle()
        End If
    End Sub

    Dim Sys_System_Clock_Adjust_flag_default As Boolean = True
    'Sys_System_Clock_Adjust_button
    Private Sub Sys_System_Clock_Adjust_button_Click(sender As System.Object, e As System.EventArgs) Handles Sys_System_Clock_Adjust_button.Click
        Sys_System_Clock_Adjust_button_action()
    End Sub

    ' Sys_System_Clock_Adjust_button__Action  --- set other Sys time setting controls visible, etc.
    Private Sub Sys_System_Clock_Adjust_button_action()
        If Sys_System_Clock_Adjust_flag_default Then
            Sys_System_Clock_Adjust_flag_default = False
            Sys_System_Clock_Adjust_button.Text = "Cancel Adjust Date Time"
            'Sys_System_Clock_Display_label.Visible = False
            'Sys_System_Clock_Desc_label.Visible = False
            Sys_System_Clock_Set_button.Visible = True
            'Sys_System_Clock_dateTimePicker.Focus()
            'Sys_System_Clock_dateTimePicker.Value = Now
            Sys_System_Clock_Adjust_button.Focus()
        Else
            Sys_System_Clock_Adjust_flag_default = True
            Sys_System_Clock_Adjust_button.Text = "Adjust System Date Time"
            Sys_System_Clock_Display_label.BringToFront()
            Sys_System_Clock_Display_label.Visible = True
            Sys_System_Clock_Desc_label.Visible = False ' True
            Sys_System_Clock_Set_button.Visible = False
            Sys_System_Clock_Adjust_button.Focus()
        End If
        application_doevents()
    End Sub

    ' Sys_System_Clock_Set_button - does the actual System Date Time set - if user has the juice
    Private Sub Sys_System_Clock_Set_button_Click(sender As System.Object, e As System.EventArgs) Handles Sys_System_Clock_Set_button.Click
        Me.Sys_System_Clock_Set_button.Enabled = False
        Me.Sys_System_Clock_Adjust_button.Enabled = False


        '
        '=============================================================================================================
        '
        'If My.Computer.Info.OSFullName.IndexOf("XP") >= 0 Then
        '    Try
        '        Sys_System_Clock_Display_timer.Stop()
        '        ' this works for windows XP 2017-04-25
        '        DateAndTime.TimeString = Sys_System_Clock_dateTimePicker.Value.ToString("HH:mm")
        '        DateAndTime.DateString = Sys_System_Clock_dateTimePicker.Value.ToShortDateString.Replace("/", "-")
        '        Sys_System_Clock_Display_DateTime()
        '        Sys_System_Clock_Display_timer.Start()
        '    Catch ex As Exception
        '        MsgBox("Unable to Set System Date / Time: " & ex.Message, MsgBoxStyle.Critical)
        '    End Try
        'Else
        '    ' sorta works for windows 7/10  - 2017-04-26 - requires Admin Privilege
        '    Try
        '        Dim datetime_to_set As Date = Sys_System_Clock_dateTimePicker.Value

        '        Dim dasa_set_System_set_SystemDateTime As New dasa_class_set_SystemDateTime

        '        If Not dasa_set_System_set_SystemDateTime.set_SystemDateTime(datetime_to_set) Then
        '            MsgBox("Unable to Set System Date / Time: Insufficient Privilege.", MsgBoxStyle.Critical)
        '        End If
        '    Catch ex As Exception
        '        MsgBox("Unable to Set System Date / Time: " & ex.Message, MsgBoxStyle.Critical)
        '    End Try
        'End If
        '
        '=============================================================================================================
        '


        Try
            Dim date_time_set_exe As String = My.Application.Info.DirectoryPath & "\dasa_set_DateTime.exe"

            If Not (My.Computer.FileSystem.FileExists(date_time_set_exe)) Then
                Dim B() As Byte = My.Resources.dasa_set_DateTime
                System.IO.File.WriteAllBytes(date_time_set_exe, B)
            End If

            Dim datetime_to_set As Date = Sys_System_Clock_dateTimePicker.Value

            Dim p As Process = New Process
            p.StartInfo.FileName = date_time_set_exe
            ' p.StartInfo.Arguments = datetime_to_set.ToString("MM-dd-yyyy hh:mm tt")
            p.StartInfo.CreateNoWindow = True
            Try
                p.Start()
            Catch ex As Exception
                If (ex.ToString.IndexOf("The operation was canceled by the user") < 0) Then
                    MsgBox("Unable to set DateTime: " & datetime_to_set.ToString("MM-dd-yyyy hh:mm tt") & vbNewLine &
                   ex.ToString, MsgBoxStyle.Critical)
                End If
            End Try
        Catch ex As Exception
        End Try


        Sys_System_Clock_Display_DateTime()
        Sys_System_Clock_Display_timer.Start()
        Me.Sys_System_Clock_Set_button.Enabled = True
        Me.Sys_System_Clock_Adjust_button.Enabled = True
        Sys_System_Clock_Adjust_button_action()
    End Sub

    Sub System_Clock_TimeSet_controls_setup_Init()
        Sys_System_Clock_dateTimePicker = New c_dasa_DateTimePicker(Sys_System_Clock_dateTimePicker_designPlaceHolder, BackColor_Input_Active)
        Sys_System_Clock_dateTimePicker.Visible = False

        Dim aPoint As Point = New Point(Sys_System_Clock_dateTimePicker.Location.X - 1, Sys_System_Clock_dateTimePicker.Location.Y + 1)
        Sys_System_Clock_Display_label.Location = aPoint
        Sys_System_Clock_Display_label.Width = Sys_System_Clock_dateTimePicker.Width + 1
        Sys_System_Clock_Display_label.Height = Sys_System_Clock_dateTimePicker.Height - 1
        Sys_System_Clock_Display_label.BringToFront()
        Sys_System_Clock_Display_label.Visible = False

        Sys_System_Clock_Set_button.Visible = False

        Dim locationPoint As System.Drawing.Point = Sys_System_Clock_Set_button.Location
        locationPoint.Y += 0                                                               ' center middle with date time display label
        Sys_System_Clock_Desc_label.Location = locationPoint
        Sys_System_Clock_Desc_label.BringToFront()
        Sys_System_Clock_Desc_label.Visible = False

        Sys_System_Clock_Adjust_button.Visible = False
        Sys_System_Clock_Adjust_button.Focus()
    End Sub

    Sub System_Clock_Display_toggle()
        If Sys_System_Clock_Display_timer.Enabled = True Then
            System_Clock_TimeSet_controls_display(False)
        Else
            System_Clock_TimeSet_controls_display(True)
        End If
    End Sub

    Sub System_Clock_TimeSet_controls_display(Optional ByVal clock_timer_enabled As Boolean = True)

        If StatusTimers_TrueON_FalseDEBUG = False Then Exit Sub

        Dim Display_Notice_indx As Integer = -1
        Sys_Display_Action_Notice(on_TRUE_off_FALSE:=True, Display_Notice_indx:=Display_Notice_indx, Display_Notice:="Synchronizing Date Time Display with System Clock")

        Sys_System_Clock_Display_label.BackColor = BackColor_SystemTab_Problem
        Sys_System_Clock_Display_label.Text = ""
        main_DateTimeDisplay_label.Text = ""

        Sys_System_Clock_dateTimePicker.Visible = True
        Sys_System_Clock_Display_label.BringToFront()
        Sys_System_Clock_Display_label.Visible = True
        Sys_System_Clock_Desc_label.Visible = False 'True
        Sys_System_Clock_Adjust_button.Visible = True
        application_doevents()

        If clock_timer_enabled = True Then

            main__tabcontrol_TabPages_LastFocused = tab_index_enum.e_System

            Do While Now.Millisecond > 20 : Loop

            Sys_System_Clock_Display_timer.Enabled = True

            Sys_System_Clock_Display_DateTime()

            Sys_System_Clock_Display_label.BackColor = BackColor_SystemTab_OK

        Else
            Sys_System_Clock_Display_timer.Enabled = False
        End If

        Sys_Display_Action_Notice(on_TRUE_off_FALSE:=False, Display_Notice_indx:=Display_Notice_indx)

    End Sub


    'Private Sub Sys_Rediscover_Tag_Reader_button_ForeColorChanged(sender As Object, e As EventArgs) Handles Sys_Rediscover_Tag_Reader_button.ForeColorChanged
    '    If Sys_Rediscover_Tag_Reader_button.ForeColor = TextColor_SystemTab_Button_OK Then
    '        playSound(occasion_enum.e_Tag_Reader_Discovered)
    '    End If
    'End Sub


    Private Sub Sys_Rediscover_Tag_Reader_button_EnabledChanged(sender As Object, e As EventArgs) Handles Sys_Rediscover_Tag_Reader_button.EnabledChanged
        Sys_Ports_Discover_btn.Enabled = Sys_Rediscover_Tag_Reader_button.Enabled
    End Sub

    Private Sub Sys_Rediscover_Tag_Reader_button_Click(sender As Object, e As EventArgs) Handles Sys_Rediscover_Tag_Reader_button.Click
        'Sys_Rediscover_Tag_Reader_button_actions()
        Sys_Rediscover_Tag_Reader_button_actions_task()
    End Sub

    Dim COM_portName As String = ""
    Dim COM_readerName As String = ""

    Private Sub Sys_Rediscover_Tag_Reader_button_actions()

        '  If Form__main_init_in_progress() = False Then Curtain_Lower()

        Dim Display_Notice_indx As Integer = -1
        Sys_Display_Action_Notice(on_TRUE_off_FALSE:=True, Display_Notice_indx:=Display_Notice_indx, Display_Notice:="Discovering Tag Reader")

        c_ctrl_invoke.decoderRing_Set(Sys_Rediscover_Tag_Reader_button, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_ForeColor, TextColor_SystemTab_Button_Problem)
        c_ctrl_invoke.decoderRing_Set(Sys_Ports_Discover_btn, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_ForeColor, TextColor_SystemTab_Button_Problem)
        c_ctrl_invoke.decoderRing_GetSet(Sys_Rediscover_Tag_Reader_button, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Enabled, True, False)
        c_ctrl_invoke.decoderRing_GetSet(Sys_Rediscover_Tag_Reader_button, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Visible, True, True)

        c_ctrl_invoke.decoderRing_GetSet(Sys_Rediscover_Tag_Reader_label, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Text, True, "")
        c_ctrl_invoke.decoderRing_Set(Sys_Rediscover_Tag_Reader_label, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_BackColor, BackColor_SystemTab_Problem)
        c_ctrl_invoke.decoderRing_GetSet(Sys_Rediscover_Tag_Reader_label, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Visible, True, True)

        c_ctrl_invoke.decoderRing_Set(Sys_Rediscover_Tag_Reader_desc_label, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_BackColor, BackColor_SystemTab_Problem)
        c_ctrl_invoke.decoderRing_GetSet(Sys_Rediscover_Tag_Reader_desc_label, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Visible, True, True)

        COM_portName = ""
        COM_readerName = ""


        Dim serial_port_names() As String = Nothing
        If Not (IsNothing(selected_serial_ports)) Then
            ReDim serial_port_names(selected_serial_ports.GetUpperBound(0))
            For i As Integer = 0 To selected_serial_ports.GetUpperBound(0)
                serial_port_names(i) = selected_serial_ports(i)
            Next
        End If


        Dim numReaders As Integer = 0
        Dim port_names() As String = Nothing
        Dim readerNames() As String = Nothing

        Dim ReaderReady As Boolean = False

        If dasa_FishTagReader.discoverTagReader(serial_port_names, numReaders, port_names, readerNames, AddressOf Sys_Display_Action_Notice_cancel_for_delegate, Display_Notice_indx) Then
            COM_portName = port_names(0)
            COM_readerName = readerNames(0)

            If readerNames(0) = dasa_FishTagReader.TagReaderNames(c_dasa_FishTagReader.TagReaderNames_enum.Destron_2001) Then
                'Sys_Tag_Reader_Set_DateTime_button.Visible = True
                c_ctrl_invoke.decoderRing_GetSet(Sys_Tag_Reader_Set_DateTime_button, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Visible, True, True)
            Else
                'Sys_Tag_Reader_Set_DateTime_button.Visible = False
                c_ctrl_invoke.decoderRing_GetSet(Sys_Tag_Reader_Set_DateTime_button, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Visible, True, False)
            End If

            ReaderReady = dasa_FishTagReader.serialPort_A_Read_FishTags_Begin(COM_portName, COM_readerName)
        End If

        c_ctrl_invoke.decoderRing_GetSet(Sys_Rediscover_Tag_Reader_label, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Text, True, COM_portName & "  " & COM_readerName)

        If ((ReaderReady) And (COM_readerName.ToUpper <> "UNKNOWN")) Then
            c_ctrl_invoke.decoderRing_Set(Sys_Rediscover_Tag_Reader_button, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_ForeColor, TextColor_SystemTab_Button_OK)
            c_ctrl_invoke.decoderRing_Set(Sys_Ports_Discover_btn, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_ForeColor, TextColor_SystemTab_Button_OK)
            c_ctrl_invoke.decoderRing_Set(Sys_Rediscover_Tag_Reader_desc_label, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_BackColor, BackColor_SystemTab_OK)
            c_ctrl_invoke.decoderRing_Set(Sys_Rediscover_Tag_Reader_label, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_BackColor, BackColor_SystemTab_OK)
            playSound(occasion_enum.e_Tag_Reader_Discovered)
        Else
            COM_portName = ""
            COM_readerName = ""

            c_ctrl_invoke.decoderRing_GetSet(Sys_Tag_Reader_Set_DateTime_button, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Visible, True, False)
            c_ctrl_invoke.decoderRing_Set(Sys_Rediscover_Tag_Reader_button, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_ForeColor, TextColor_SystemTab_Button_Problem)
            c_ctrl_invoke.decoderRing_Set(Sys_Ports_Discover_btn, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_ForeColor, TextColor_SystemTab_Button_Problem)
            c_ctrl_invoke.decoderRing_GetSet(Sys_Rediscover_Tag_Reader_label, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Text, True, "")
        End If

        Sys_Display_Action_Notice(on_TRUE_off_FALSE:=False, Display_Notice_indx:=Display_Notice_indx)

        c_ctrl_invoke.decoderRing_GetSet(Sys_Rediscover_Tag_Reader_button, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Enabled, True, True)

        application_doevents()


        ' If Form__main_init_in_progress() = False Then Curtain_Raise()
        ' Curtain_Raise()
    End Sub


    Public Rediscover_Tag_Reader_tsk As Global.System.Threading.Tasks.Task

    Private Sub Sys_Rediscover_Tag_Reader_button_actions_task()

        Rediscover_Tag_Reader_tsk = New Global.System.Threading.Tasks.Task((Sub() Sys_Rediscover_Tag_Reader_button_actions()))
        Rediscover_Tag_Reader_tsk.Start()

    End Sub


    Private Sub Sys_Tag_Reader_Set_DateTime_button_Click(sender As Object, e As EventArgs) Handles Sys_Tag_Reader_Set_DateTime_button.Click
        dasa_FishTagReader.FS2001_setDateTime(COM_portName)
    End Sub




    Private Sub Sys_Select_Control_File_button_Click(sender As Object, e As EventArgs) Handles Sys_Select_Control_File_button.Click,
                                                                                               Sys_Files_Select_Control_File_button.Click
        Sys_Select_Control_File_Actions()

    End Sub


    Private Sub Sys_Select_Control_File_Actions()

        Sys_Select_Control_File_button.Enabled = False
        Sys_Files_Select_Control_File_button.Enabled = False

        If Form__main_init_in_progress() = False Then Curtain_Lower()

        Dim control_file_Input_dialog As New OpenFileDialog()
        control_file_Input_dialog.Title = "Select Control File"
        control_file_Input_dialog.InitialDirectory = "C:\" & DataDir_c
        control_file_Input_dialog.Filter = "txt files (*Control*.txt)|*Control*.txt|All files (*.*)|*.*"
        control_file_Input_dialog.FilterIndex = 1
        control_file_Input_dialog.DefaultExt = "txt"
        control_file_Input_dialog.RestoreDirectory = True
        control_file_Input_dialog.CheckPathExists = True
        control_file_Input_dialog.CheckFileExists = True
        control_file_Input_dialog.Multiselect = False
        control_file_Input_dialog.SupportMultiDottedExtensions = True
        control_file_Input_dialog.ValidateNames = True


        If (ControlFile_Path_Actual & " ").Length > 1 Then
            control_file_Input_dialog.FileName = System.IO.Path.GetFileName(ControlFile_Path_Actual)
            control_file_Input_dialog.InitialDirectory = System.IO.Path.GetDirectoryName(ControlFile_Path_Actual)
        Else
            control_file_Input_dialog.FileName = ControlFile_Name_c
            control_file_Input_dialog.InitialDirectory = System.IO.Path.GetDirectoryName(ControlFile_Path_Default_c)
        End If


        Dim control_file_Input_dialog_result As DialogResult = DialogResult.No

        control_file_Input_dialog_result = control_file_Input_dialog.ShowDialog

        Dim control_file_Input_dialog_FileName As String = control_file_Input_dialog.FileName


        If control_file_Input_dialog_FileName.ToUpper.IndexOf("_DATA") >= 0 Then

            MsgBox("Great horny toads! What are ya doin'...    " & vbNewLine & vbNewLine &
                               "                                    [Yosemite Sam, 1948, High Diving Hare]" & vbNewLine & vbNewLine & vbNewLine & vbNewLine &
                               "     Open control file: " & control_file_Input_dialog_FileName & vbNewLine & vbNewLine & vbNewLine &
                               "     You are attempting to open the main data file as a control file." & vbNewLine & vbNewLine & vbNewLine &
                               "Main data file would be destroyed --- Open control file canceled." & vbNewLine & vbNewLine,
                               Buttons:=MsgBoxStyle.Critical)

            If Form__main_init_in_progress() = False Then Curtain_Raise()

            Sys_Files_Select_Control_File_button.Enabled = True
            Sys_Select_Control_File_button.Enabled = True

        Else
            If control_file_Input_dialog_result = DialogResult.OK Then
                My.Settings.last_ControlPath = control_file_Input_dialog.FileName
                remembered_control_path_put(Projects_indx, control_file_Input_dialog.FileName)
                My.Settings.Save()
                Discover_Drives(control_file_Input_dialog.FileName, skip_init_control_file:=True)
            End If

            If Form__main_init_in_progress() = False Then Curtain_Raise()

            'Sys_Files_Select_Control_File_button.Enabled = True
            'Sys_Select_Control_File_button.Enabled = True


            'c_dasa_FishTagReader.discoverTagReader_exit()

            'If status_window_external_exists Then
            '    Sys_Action_Status_label_DoubleClick_actions()

            '    Do While status_window_external_exists = True
            '        Application_DoEvents()
            '        System.Threading.Thread.Sleep(30)
            '        Dim z = 3
            '    Loop

            '    Do Until Rediscover_Tag_Reader_tsk.Status = Threading.Tasks.TaskStatus.RanToCompletion
            '        Application_DoEvents()
            '        System.Threading.Thread.Sleep(30)
            '        Dim z = 3
            '    Loop

            'End If

            ' MsgBox("Startup")
            startup_with_process(project_str, Tag_Reader_tsk:=Rediscover_Tag_Reader_tsk)

        End If

    End Sub



    ' Discover_drives_button
    Private Sub Discover_drives_button_Click(sender As System.Object, e As System.EventArgs) Handles Sys_Discover_drives_button.Click
        Sys_Discover_drives_button.Enabled = False
        For i As Integer = 0 To program_DisplayedDriveLabels.GetUpperBound(0)
            program_DisplayedDriveLabels(i).Text = ""
            program_DisplayedDriveLabels(i).ForeColor = TextColor_DataDrives_Unassigned
            program_DisplayedDriveLabels(i).BorderStyle = BorderStyle_DataDrives_Unassigned
        Next
        application_doevents()
        Discover_Drives(skip_init_control_file:=True)
        Sys_Discover_drives_button.Enabled = True
    End Sub



    ' Display Current Action - status label
    Dim Sys_Display_Action_Notice_busy As Boolean = False
    Dim Sys_Display_Action_Notice_DateTime_start As Date = Nothing

    Dim Sys_Display_Action_Notices(10) As String
    Dim Sys_Display_Action_DateTime(10) As Date

    Public Sub Sys_Display_Action_Notice_cancel_for_delegate(Display_Notice_indx As Integer)
        Sys_Display_Action_Notice(on_TRUE_off_FALSE:=True, Display_Notice_indx:=Display_Notice_indx, Display_Notice:="", Canceling:=True)
    End Sub

    Public Sub Sys_Display_Action_Notice_cancel(Optional ByRef Display_Notice_indx As Integer = -1)
        Sys_Display_Action_Notice(on_TRUE_off_FALSE:=True, Display_Notice_indx:=Display_Notice_indx, Display_Notice:="", Canceling:=True)
    End Sub

    Public Sub Sys_Display_Action_Notice(ByVal on_TRUE_off_FALSE As Boolean,
                                         Optional ByRef Display_Notice_indx As Integer = 0,
                                         Optional ByVal Display_Notice As String = "",
                                         Optional ByVal Canceling As Boolean = False)

        If Sys_Display_Action_Notice_busy Then
            Dim in_time As Date = Now
            Do While Sys_Display_Action_Notice_busy
                application_doevents()
                System.Threading.Thread.Sleep(7)
                If (Now - in_time).Milliseconds > 100 Then Exit Do
            Loop
        End If

        Sys_Display_Action_Notice_busy = True

        Sys_Display_Action_Notice_process(on_TRUE_off_FALSE, Display_Notice_indx, Display_Notice, Canceling)

        Sys_Display_Action_Notice_busy = False

    End Sub

    Public Sub Sys_Display_Action_Notice_process(ByVal on_TRUE_off_FALSE As Boolean,
                                                 Optional ByRef Display_Notice_indx As Integer = 0,
                                                 Optional ByVal Display_Notice As String = "",
                                                 Optional ByVal Canceling As Boolean = False)
        If Canceling Then '                                                                             Canceling

            Dim Canceling_Display_Notice As String = "Canceling ...  "

            If Display_Notice <> "" Then
                Canceling_Display_Notice = Canceling_Display_Notice & Display_Notice
            Else
                Canceling_Display_Notice = Canceling_Display_Notice & Sys_Display_Action_Notices(Display_Notice_indx)
            End If

            c_ctrl_invoke.decoderRing_Set(Sys_Action_Status_label, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Text, Canceling_Display_Notice)
            Sys_Display_Action_Notices(Display_Notice_indx) = ""

        ElseIf on_TRUE_off_FALSE Then '                                                                 New Message Display

            Sys_Display_Action_Notice_DateTime_start = Now
            For i As Integer = 0 To Sys_Display_Action_Notices.GetUpperBound(0)
                If IsNothing(Sys_Display_Action_Notices(i)) Then Sys_Display_Action_Notices(i) = ""
                If Sys_Display_Action_Notices(i).Length <= 0 Then
                    Display_Notice_indx = i
                    Sys_Display_Action_Notices(i) = Display_Notice
                    Sys_Display_Action_DateTime(i) = Now
                    Exit For
                End If
            Next
            c_ctrl_invoke.decoderRing_Set(Sys_Action_Status_label, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Text, Display_Notice)
            c_ctrl_invoke.decoderRing_GetSet(Sys_Action_Status_label, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Visible, True, True)

        Else '                                                                                          Clear Message Display

            Sys_Display_Action_Notices(Display_Notice_indx) = ""

            Dim Existing_Notice_indx As Integer = -1

            For i As Integer = 0 To Sys_Display_Action_Notices.GetUpperBound(0)
                If Not (IsNothing(Sys_Display_Action_Notices(i))) Then
                    If Sys_Display_Action_Notices(i).Length > 0 Then
                        Existing_Notice_indx = i
                        Exit For
                    End If
                End If
            Next

            If Existing_Notice_indx < 0 Then
                c_dasa_StopWatchWait.wait_a_bit(waitMilliseconds:=CInt(pause_display() / 3), sinceDateTime:=Sys_Display_Action_DateTime(Display_Notice_indx))
                c_ctrl_invoke.decoderRing_GetSet(Sys_Action_Status_label, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Text, True, "...")
                c_ctrl_invoke.decoderRing_GetSet(Sys_Action_Status_label, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Visible, True, False)
            Else
                c_ctrl_invoke.decoderRing_GetSet(Sys_Action_Status_label, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Text, True, Sys_Display_Action_Notices(Existing_Notice_indx))
                c_ctrl_invoke.decoderRing_GetSet(Sys_Action_Status_label, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Visible, True, True)
            End If

        End If

        application_doevents()

    End Sub



#End Region '                                                                       Sys_Devices


#Region "Sys_Ports" '                                                               Sys_Ports

    Friend Shared selected_serial_ports() As String = Nothing

    Private Sub Sys_Refresh_Port_List_btn_Click(sender As Object, e As EventArgs) Handles Sys_Ports_Refresh_List_btn.Click

        Sys_Ports_Refresh_List_btn.Enabled = False

        Sys_Ports_CheckedListBox.Items.Clear()

        Dim p() As String = Nothing

        Dim y() As String = GetBluetoothPort()

        Array.Sort(y)

        If Not (IsNothing(y)) Then
            If y.Length > 0 Then
                For i As Integer = 0 To y.GetUpperBound(0)
                    Sys_Ports_CheckedListBox.Items.Add(y(i))
                    If IsNothing(p) Then
                        ReDim Preserve p(0)
                    Else
                        ReDim Preserve p(p.Length)
                    End If
                    Try
                        Dim tmp() As String = Split(y(i), " ")
                        p(p.GetUpperBound(0)) = tmp(0)
                    Catch ex As Exception
                        p(p.GetUpperBound(0)) = ""
                    End Try
                Next
            End If
        End If


        'Dim objWMI As New clsWMI()

        Dim x = My.Computer.Ports.SerialPortNames


        If Not (IsNothing(x)) Then
            If x.Count > 0 Then
                Dim x2(x.Count - 1) As String

                For i As Integer = 0 To x.Count - 1
                    x2(i) = x(i).ToString.Trim
                Next
                Array.Sort(x2)

                For i As Integer = 0 To x2.GetUpperBound(0)
                    If Not (IsNothing(p)) Then
                        If Array.IndexOf(p, x2(i)) <= -1 Then
                            Sys_Ports_CheckedListBox.Items.Add(x2(i))
                        End If
                    Else
                        Sys_Ports_CheckedListBox.Items.Add(x2(i))
                    End If
                Next
            End If
        End If

        'For i As Integer = 0 To Sys_Ports_CheckedListBox.Items.Count - 1
        '    Sys_Ports_CheckedListBox.SetItemCheckState(i, CheckState.Checked)
        'Next

        Sys_Ports_Refresh_List_btn.Enabled = True

    End Sub

    Private Sub Sys_Ports_Select_ALL_btn_Click(sender As Object, e As EventArgs) Handles Sys_Ports_Select_ALL_btn.Click
        Sys_Ports_Select_ALL_btn.Enabled = False
        For i As Integer = 0 To Sys_Ports_CheckedListBox.Items.Count - 1
            Sys_Ports_CheckedListBox.SetItemCheckState(i, CheckState.Checked)
        Next
        Sys_Ports_Select_ALL_btn.Enabled = True
    End Sub

    Private Sub Sys_Ports_Select_NONE_btn_Click(sender As Object, e As EventArgs) Handles Sys_Ports_Select_NONE_btn.Click
        For i As Integer = 0 To Sys_Ports_CheckedListBox.Items.Count - 1
            Sys_Ports_CheckedListBox.SetItemCheckState(i, CheckState.Unchecked)
        Next
    End Sub

    Private Sub Sys_Ports_Discover_btn_Click(sender As Object, e As EventArgs) Handles Sys_Ports_Discover_btn.Click

        Sys_Ports_Discover_btn.Enabled = False

        If Sys_Ports_CheckedListBox.CheckedItems.Count <= 0 Then
            selected_serial_ports = Nothing
        Else
            Try
                ReDim selected_serial_ports(Sys_Ports_CheckedListBox.CheckedItems.Count - 1)
                Dim cnt As Integer = -1
                For i As Integer = 0 To Sys_Ports_CheckedListBox.Items.Count - 1
                    If Sys_Ports_CheckedListBox.GetItemCheckState(i) = CheckState.Checked Then
                        Dim tmp() As String = Split(Sys_Ports_CheckedListBox.Items(i).ToString, " ")
                        cnt += 1
                        selected_serial_ports(cnt) = tmp(0)
                    End If
                Next
            Catch ex As Exception
                selected_serial_ports = Nothing
            End Try
        End If

        If Sys_Ports_View_Tags_ON = False Then
            System_tabcontrol.SelectTab(0)
            Sys_Rediscover_Tag_Reader_button.Focus()
        End If

        Sys_Rediscover_Tag_Reader_button_actions_task()

    End Sub


    Private Sub Sys_Ports_ClearTagList_btn_Click(sender As Object, e As EventArgs) Handles Sys_Ports_ClearTagList_btn.Click

        Sys_Ports_TagList_listbox.Items.Clear()
        Sys_Ports_TagList_cnt_label.Text = ""
    End Sub


    Dim Sys_Ports_View_Tags_ON As Boolean = False
    Private Sub Sys_Ports_TagList_ON_radiobutton_CheckedChanged(sender As Object, e As EventArgs) Handles Sys_Ports_TagList_ON_radiobutton.CheckedChanged
        If Sys_Ports_TagList_ON_radiobutton.Checked Then Sys_Ports_View_Tags_ON = True
    End Sub

    Private Sub Sys_Ports_TagList_OFF_radiobutton_CheckedChanged(sender As Object, e As EventArgs) Handles Sys_Ports_TagList_OFF_radiobutton.CheckedChanged
        If Sys_Ports_TagList_OFF_radiobutton.Checked Then Sys_Ports_View_Tags_ON = False
    End Sub


#End Region '                                                                         Sys_Ports


#Region "Sys_Options" '                                                             Sys_Options


    Private Sub screen_view_ON_RadioButton_CheckedChanged(sender As Object, e As EventArgs) Handles screen_view_ON_RadioButton.CheckedChanged

        If form__main_IsLoading Then Exit Sub

        If screen_view_ON_RadioButton.Checked Then
            screen_view_notice_ON_label.Visible = True
            Screen_chk_Timer.Enabled = True
        Else
            screen_view_notice_ON_label.Visible = False
            Screen_chk_Timer.Enabled = False
            application_doevents()
            System.Threading.Thread.Sleep(30)
            Screen_chk_top_label.Visible = False
            Screen_chk_bottom_label.Visible = False
            Screen_chk_left_label.Visible = False
            Screen_chk_right_label.Visible = False
        End If

    End Sub



    Private Sub Screen_chk_Timer_Tick(sender As Object, e As EventArgs) Handles Screen_chk_Timer.Tick
        If Screen_chk_bottom_label.Visible Then
            Screen_chk_top_label.Visible = False
            Screen_chk_bottom_label.Visible = False
            Screen_chk_left_label.Visible = False
            Screen_chk_right_label.Visible = False
        Else
            If main__tabcontrol.TabPages(0).Visible Then
                Screen_Chk_Set_Bottom_Location(Sys_ProgVersionDTandCompileDir)

            ElseIf main__tabcontrol.TabPages(1).Visible Then
                Screen_Chk_Set_Bottom_Location(Sample_groupbox)

            ElseIf main__tabcontrol.TabPages(2).Visible Then
                Screen_Chk_Set_Bottom_Location(Specimen_groupbox)

            ElseIf main__tabcontrol.TabPages(3).Visible Then
                Screen_Chk_Set_Bottom_Location(VIE_groupbox)

            ElseIf main__tabcontrol.TabPages(4).Visible Then
                Screen_Chk_Set_Bottom_Location(Review_Nixed_GroupBox)
            End If

            Screen_chk_top_label.Visible = True
            Screen_chk_bottom_label.Visible = True
            Screen_chk_left_label.Visible = True
            Screen_chk_right_label.Visible = True
        End If
    End Sub

    Private Sub Screen_Chk_Set_Bottom_Location(ByVal bottom_of_what_ctrl As Control)

        ' Dim pnt As System.Drawing.Point = bottom_of_what_ctrl.PointToScreen(New Point(x_offset, y_offset))
        Dim pnt As System.Drawing.Point = bottom_of_what_ctrl.PointToScreen(New Point(0, 0))
        pnt = New Point(0, (pnt.Y + bottom_of_what_ctrl.Height))
        pnt = New Point(0, pnt.Y - Me.Location.Y - 28)
        Screen_chk_bottom_label.Location = pnt
        Screen_chk_left_label.Height = pnt.Y
        Screen_chk_right_label.Height = pnt.Y
    End Sub


    Private Sub Sys_Options_OpenProjectMenuPage_button_Click(sender As Object, e As EventArgs) Handles Sys_Options_OpenProjectMenuPage_button.Click
        Sys_Options_OpenProjectMenuPage_button.Enabled = False
        Sys_Options_OpenProjectMenuPage_button.Text = "Loading Menu Page..."
        application_doevents()
        startup_with_process()
        System.Environment.Exit(0)
        ' Sys_Options_OpenProjectMenuPage_button.Enabled = True
    End Sub


    ' ----------------------------------------------------------------------------------------------------------------------------------------------------------------
    '                                                                               tab_Look_and_Feel --- Preferences
    ' ----------------------------------------------------------------------------------------------------------------------------------------------------------------


    Private Sub Stars_Show_Blank_RadioButtons_CheckedChanged(sender As Object, e As EventArgs) Handles Sys_Options_Stars_Show_RadioButton.CheckedChanged,
                                                                                                       Sys_Options_Stars_Blank_RadioButton.CheckedChanged
        If Sys_Options_Stars_Show_RadioButton.Checked Then
            Stars_Show = True
        Else
            Stars_Show = False
        End If

        Sys_Stars_label.Visible = Stars_Show

        chkFields()
    End Sub

    Private Sub Box_Show_Blank_RadioButtons_CheckedChanged(sender As Object, e As EventArgs) Handles Sys_Options_Box_Show_RadioButton.CheckedChanged,
                                                                                                     Sys_Options_Box_Blank_RadioButton.CheckedChanged
        If Sys_Options_Box_Show_RadioButton.Checked Then
            Box_Show = True
        Else
            Box_Show = False
        End If

        If Box_Show Then
            Sys_Box_Panel.BorderStyle = BorderStyle.FixedSingle
            Sys_Box_Panel.BackColor = SystemColors.GradientInactiveCaption
        Else
            Sys_Box_Panel.BorderStyle = BorderStyle.None
            Sys_Box_Panel.BackColor = SystemColors.Control
        End If

        chkFields()
    End Sub

    Private Sub Sys_Options_sound_FishTag_Rejected_milliseconds_combobox_INIT()
        'If Form__main_init_in_progress() Then
        '    Dim i As Integer = 0
        '    For i = 0 To Sys_Options_sound_FishTag_Rejected_milliseconds_combobox.Items.Count - 1
        '        If CInt(CDbl(Sys_Options_sound_FishTag_Rejected_milliseconds_combobox.Items(i)) * 1000.0#) = Tag_Ignored_milliseconds_delay_sound Then
        '            Sys_Options_sound_FishTag_Rejected_milliseconds_combobox.SelectedIndex = i
        '            Exit For
        '        End If
        '    Next
        '    If i > Sys_Options_sound_FishTag_Rejected_milliseconds_combobox.Items.Count - 1 Then
        '        Sys_Options_sound_FishTag_Rejected_milliseconds_combobox.SelectedIndex = 0
        '    End If
        '    Sys_Options_sound_FishTag_Rejected_milliseconds_combobox.Text = Sys_Options_sound_FishTag_Rejected_milliseconds_combobox.Items(Sys_Options_sound_FishTag_Rejected_milliseconds_combobox.SelectedIndex).ToString
        'End If
    End Sub

    Private Sub Sys_Options_sound_FishTag_Rejected_milliseconds_combobox_SelectedIndexChanged(sender As Object, e As EventArgs) Handles Sys_Options_sound_FishTag_Rejected_milliseconds_combobox.SelectedIndexChanged
        Tag_Ignored_milliseconds_delay_sound = CInt(CDbl(Sys_Options_sound_FishTag_Rejected_milliseconds_combobox.SelectedItem.ToString) * 1000.0#)
    End Sub

    Private Sub LeftRight_Arrows_radiobutton_CheckedChanged(sender As Object, e As EventArgs) Handles Sys_Options_LeftRight_Arrows_radiobutton.CheckedChanged
        LeftRightArrows_SameAs_Tabs_on = Not (Sys_Options_LeftRight_Arrows_radiobutton.Checked)
    End Sub




#Region "Sys_Background_PictureBox" '                                               Sys_Background_PictureBox

    Private Sub Sys_Background_PictureBox_Click(sender As Object, e As EventArgs) Handles Sys_Devices_picturebox.MouseDown,
                                                                                          Sys_Ports_picturebox.MouseDown,
                                                                                          Sys_Options_picturebox.MouseDown,
                                                                                          Sys_Files_picturebox.MouseDown,
                                                                                          Sys_Fields_picturebox.MouseDown,
                                                                                          Sys_Pittag_picturebox.MouseDown

        Dim sender_PictureBox As PictureBox = DirectCast(sender, PictureBox)

        If My.Computer.Keyboard.CtrlKeyDown Or My.Computer.Keyboard.AltKeyDown Or My.Computer.Keyboard.ShiftKeyDown Then
            If Sys_Options_GUI_Interface_Normal_or_DataSteward_Is_Picture(sender_PictureBox) Then
                If Sys_Options_GUI_Interface_DataSteward_radiobutton.Checked Then
                    Sys_Options_GUI_Interface_Normal_radiobutton.Checked = True
                Else
                    Sys_Options_GUI_Interface_DataSteward_radiobutton.Checked = True
                End If
            End If
        Else
            sender_PictureBox.BringToFront()

            Do Until Button.MouseButtons = Windows.Forms.MouseButtons.None
                application_doevents(doevents_true)
                System.Threading.Thread.Sleep(7)
            Loop

            Sys_Options_GUI_Interface_Normal_or_DataSteward_radiobuttons()
        End If

    End Sub

    Dim SYS_Fields_ShiftKey_Allowed As Boolean = False

    Dim Special_Advanced_Program_Mode_active As Boolean = False
    Private Sub Special_Advanced_Program_Mode(ByVal ONtrue_OFFfalse As Boolean,
                                              Optional skip_field_edit_window As Boolean = False)

        If Form__main_init_in_progress() Then Exit Sub

        If Special_Advanced_Program_Mode_active = True Then Exit Sub

        Special_Advanced_Program_Mode_active = True

        SYS_Fields_ShiftKey_Allowed = ONtrue_OFFfalse

        If ONtrue_OFFfalse Then
            Sys_Options_GUI_Interface_DataSteward_radiobutton.Checked = True
            SetScrollock(True)
            Sys_Fields_ProgramMode_label.Text = "Program Mode *"
            main_DateTimeDisplay_label.BackColor = Color.Violet
            Application.DoEvents()
            If Not (skip_field_edit_window) Then
                SYS_Fields_ON_radiobutton.Checked = True
                If SYS_Fields_EditingActive Then
                    Try
                        SYS_Fields_DisplayPanel_Fill()
                    Catch ex As Exception
                    End Try
                End If
                Application.DoEvents()
            End If
        Else
            SetScrollock(False)
            Sys_Fields_ProgramMode_label.Text = "Program Mode"
            main_DateTimeDisplay_label.BackColor = SystemColors.Control
            If Not (skip_field_edit_window) Then
                SYS_Fields_OFF_radiobutton.Checked = True
                Application.DoEvents()
            End If
            Sys_Options_GUI_Interface_Normal_radiobutton.Checked = True
            Application.DoEvents()
        End If

        Special_Advanced_Program_Mode_active = False

    End Sub

    Dim Normal_or_DataSteward_radiobuttons_CheckedChanged_active As Boolean = False
    Private Sub Sys_Options_GUI_Interface_Normal_radiobutton_CheckedChanged(sender As Object, e As EventArgs) Handles Sys_Options_GUI_Interface_DataSteward_radiobutton.CheckedChanged
        Normal_or_DataSteward_radiobuttons_CheckedChanged_active = True
        Sys_Options_GUI_Interface_Normal_or_DataSteward_radiobuttons()
        Normal_or_DataSteward_radiobuttons_CheckedChanged_active = False
    End Sub

    Private Function Sys_Options_GUI_Interface_Normal_or_DataSteward_radiobuttons(Optional sender_PictureBox As PictureBox = Nothing) As Boolean
        Dim result As Boolean = False

        'Sys_Options_GUI_Interface_DataSteward_radiobutton.Checked = False
        'Sys_Options_GUI_Interface_Normal_radiobutton.Checked = True


        If Sys_Options_GUI_Interface_DataSteward_radiobutton.Checked Then
            Sys_Devices_picturebox.SendToBack()
            Sys_Ports_picturebox.SendToBack()
            Sys_Options_picturebox.SendToBack()
            Sys_Files_picturebox.SendToBack()
            Sys_Fields_picturebox.SendToBack()
            Sys_Pittag_picturebox.SendToBack()
            result = False
        Else
            Sys_Devices_picturebox.SendToBack()
            Sys_Ports_picturebox.SendToBack()
            Sys_Options_picturebox.SendToBack()
            Sys_Files_picturebox.BringToFront()
            Sys_Fields_picturebox.BringToFront()
            Sys_Pittag_picturebox.BringToFront()
            Special_Advanced_Program_Mode(False)
            result = True
        End If

        Return result
    End Function


    Private Function Sys_Options_GUI_Interface_Normal_or_DataSteward_Is_Picture(Optional sender_PictureBox As PictureBox = Nothing) As Boolean
        Dim result As Boolean = False

        If Not (IsNothing(sender_PictureBox)) Then
            If ((sender_PictureBox Is Sys_Options_picturebox) Or
                (sender_PictureBox Is Sys_Files_picturebox) Or
                (sender_PictureBox Is Sys_Fields_picturebox) Or
                (sender_PictureBox Is Sys_Pittag_picturebox)) Then
                result = True
            End If
        End If

        Return result
    End Function



#End Region '                                                         Sys_Background_PictureBox



#End Region '                                                                       Sys_Options


#Region "Sys_Pittag" '                                                              Sys_Pittag

    'Sub Create_tabdelimited_pittag_btnVisibleChanged_() Handles pittag_Create_btn.VisibleChanged
    '    'If pittag_Create_btn.Visible = True Then

    '    '    pittag_binary_input_filepath = pittag_dir & "\" & pittag_Provisional_filename & ".txt"
    '    '    pittag_input_filepath_label.Text = pittag_binary_input_filepath

    '    '    pittag_tabdelimited_output_filepath = pittag_dir & "\" & pittag_Provisional_filename & ".bin"
    '    '    pittag_output_filepath_label.Text = pittag_tabdelimited_output_filepath

    '    '    pittag_create_status_label.Visible = False
    '    '    pittag_output_cnt_label.Visible = False

    '    '    pittag_Create_btn.Enabled = True 'False

    '    'End If
    'End Sub

#End Region '                                                                        Sys_Pittag


#Region "Sys_Fields" '                                                              Sys_Fields


    ' ----------------------------------------------------------------------------------------------------------------------------------------------------------------
    '                                                                               tab_Fields
    ' ----------------------------------------------------------------------------------------------------------------------------------------------------------------

    Private Sub SYS_Fields_ON_radiobutton_CheckedChanged(sender As Object, e As EventArgs) Handles SYS_Fields_ON_radiobutton.CheckedChanged
        SYS_Fields_ON_radiobutton_CheckedChanged_actions()
    End Sub

    Private Sub SYS_Fields_ON_radiobutton_CheckedChanged_actions()
        If SYS_Fields_ON_radiobutton.Checked Then
            SYS_Fields_EditingActive = True
            SYS_Fields_panel.Size = New System.Drawing.Size(1005, 140)
            SYS_Fields_panel.BringToFront()
            SYS_Fields_FieldName_textbox.Text = ""
            SYS_Fields_ColumnName_textbox.Text = ""
            SYS_Fields_Required_checkbox.Checked = False
            SYS_Fields_Sticky_checkbox.Checked = False
            SYS_Fields_Combo_datagridview.Visible = False
            SYS_Fields_Date_panel.Visible = False
            SYS_Fields_TextBox_panel.Visible = False
            SYS_Fields_panel.Visible = True
        Else
            SYS_Fields_EditingActive = False
            SYS_Fields_EditingActiveField = -1
            SYS_Fields_panel.Visible = False
            SYS_Fields_panel.Size = New System.Drawing.Size(1005, 140)
            ControlFile_Lines = Nothing
        End If
    End Sub

    Private Sub SYS_Fields_Close_button_Click(sender As Object, e As EventArgs) Handles SYS_Fields_Close_button.Click
        SYS_Fields_Close_button_actions()
    End Sub
    Private Sub SYS_Fields_Close_button_actions()
        'If SYS_Fields_panel.Height < 200 Then
        '    SYS_Fields_panel.Size = New System.Drawing.Size(1005, 240)
        'Else
        '    SYS_Fields_panel.Size = New System.Drawing.Size(1005, 140)
        'End If
        SYS_Fields_Save_button_actions()
        SYS_Fields_OFF_radiobutton.Checked = True
    End Sub

    Private Sub SYS_Fields_Close_Save_Session_button_Click(sender As Object, e As EventArgs) Handles SYS_Fields_Close_Save_Session_button.Click
        SYS_Fields_Close_Save_Session_button_actions()
    End Sub

    Private Sub SYS_Fields_Close_Save_Session_button_actions()
        SYS_Fields_Save_button_actions()
        SYS_Fields_OFF_radiobutton.Checked = True
        Sys_Options_GUI_Interface_Normal_radiobutton.Checked = True
        Sys_Options_GUI_Interface_Normal_or_DataSteward_radiobuttons(Sys_Fields_picturebox)
    End Sub

    Private Sub SYS_Fields_Close_Without_Save_button_Click(sender As Object, e As EventArgs) Handles SYS_Fields_Close_Without_Save_button.Click
        SYS_Fields_Close_Without_Save_button_actions()
    End Sub

    Private Sub SYS_Fields_Close_Without_Save_button_actions()
        SYS_Fields_OFF_radiobutton.Checked = True
        'Sys_Options_GUI_Interface_Normal_radiobutton.Checked = True
        'Sys_Options_GUI_Interface_Normal_or_DataSteward_radiobuttons(Sys_Fields_picturebox)
    End Sub


    Private Sub SYS_Fields_Close_Save_ControlFile_button_Click(sender As Object, e As EventArgs) Handles SYS_Fields_Close_Save_ControlFile_button.Click
        SYS_Fields_Save_button_actions()
        SYS_Fields_Save_NewControlFile_Actions()
        SYS_Fields_OFF_radiobutton.Checked = True
        Sys_Options_GUI_Interface_Normal_radiobutton.Checked = True
        Sys_Options_GUI_Interface_Normal_or_DataSteward_radiobuttons(Sys_Fields_picturebox)
    End Sub

    'Private Sub SYS_Fields_Close_Cancel_button_Click(sender As Object, e As EventArgs) Handles SYS_Fields_Close_Cancel_button.Click
    '    SYS_Fields_Close_button_actions()
    'End Sub



    'SYS_Fields_Date_Min_combobox
    'SYS_Fields_Date_Max_combobox
    'SYS_Fields_Date_Default_combobox
    'MinDate_quotidian
    'MaxDate_quotidian
    'Default_Date_quotidian

    Sub SYS_Fields_DisplayPanel_Fill(Optional ByVal fctrl_indx As Integer = -1)

        If SYS_Fields_EditingActive = False Then Exit Sub

        If SYS_Fields_Save_button_Active Then Exit Sub

        Dim f_indx As Integer = fctrl_indx : If f_indx < 0 Then f_indx = fctrl_last_focused_indx

        If f_indx < 0 Then Exit Sub

        ' If SYS_Fields_EditingActiveField = f_indx Then Exit Sub

        SYS_Fields_EditingActiveField = f_indx

        SYS_Fields_FieldName_textbox.Text = fctrl(f_indx).FieldName

        SYS_Fields_ColumnName_textbox.Text = fctrl(f_indx).FieldColumnName

        If fctrl(f_indx).Required Then SYS_Fields_Required_checkbox.Checked = True Else SYS_Fields_Required_checkbox.Checked = False

        If fctrl(f_indx).Sticky Then SYS_Fields_Sticky_checkbox.Checked = True Else SYS_Fields_Sticky_checkbox.Checked = False


        SYS_Fields_Combo_datagridview.Visible = False
        SYS_Fields_Date_panel.Visible = False
        SYS_Fields_TextBox_panel.Visible = False

        If ((fctrl(f_indx).CtrlType = sys_ctrl_types_enum.e_ComboBox) Or
            (fctrl(f_indx).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox)) Then
            SYS_Fields_Combo_datagridview.Visible = True
            SYS_Fields_Combo_datagridview.Rows.Clear()
            For i As Integer = 0 To fctrl(f_indx).Combo_Items.GetUpperBound(0)
                If i = fctrl(f_indx).Default_Combo_index Then
                    SYS_Fields_Combo_datagridview.Rows.Add({"x", fctrl(f_indx).Combo_Items(i).ToString})
                Else
                    SYS_Fields_Combo_datagridview.Rows.Add({"", fctrl(f_indx).Combo_Items(i).ToString})
                End If
            Next

        ElseIf ((fctrl(f_indx).CtrlType = sys_ctrl_types_enum.e_DateTimePicker) Or (fctrl(f_indx).CtrlType = sys_ctrl_types_enum.e_c_dasa_DateTimePicker)) Then
            SYS_Fields_Date_panel.Visible = True

            SYS_Fields_Date_Min_combobox.SelectedIndex = fctrl(f_indx).MinDate_quotidian
            If fctrl(f_indx).ChkMinimum Then
                SYS_Fields_Date_Min_checkbox.Checked = True
                SYS_Fields_Date_Min_datetimepicker.Value = fctrl(f_indx).MinDate
            Else
                SYS_Fields_Date_Min_checkbox.Checked = False
                SYS_Fields_Date_Min_datetimepicker.Value = sys_default_date ' + New TimeSpan(0, 1, 0)
            End If

            SYS_Fields_Date_Max_combobox.SelectedIndex = fctrl(f_indx).MaxDate_quotidian
            If fctrl(f_indx).ChkMaximum Then
                SYS_Fields_Date_Max_checkbox.Checked = True
                SYS_Fields_Date_Max_datetimepicker.Value = fctrl(f_indx).MaxDate
            Else
                SYS_Fields_Date_Max_checkbox.Checked = False
                SYS_Fields_Date_Max_datetimepicker.Value = sys_default_date + New TimeSpan(11, 59, 59)
            End If

            SYS_Fields_Date_Default_combobox.SelectedIndex = fctrl(f_indx).Default_Date_quotidian
            If fctrl(f_indx).Default_SpecifiedInCtrlFile Then
                SYS_Fields_Date_Default_checkbox.Checked = True
                SYS_Fields_Date_Default_datetimepicker.Value = fctrl(f_indx).Default_Date
            Else
                SYS_Fields_Date_Default_checkbox.Checked = False
                SYS_Fields_Date_Default_datetimepicker.Value = sys_default_date + New TimeSpan(0, 1, 0)
            End If

            If fctrl(f_indx).Date_ResetTimeOnly Then
                SYS_Fields_Date_ResetTimeOnly_checkbox.Checked = True
            Else
                SYS_Fields_Date_ResetTimeOnly_checkbox.Checked = False
            End If

        Else
            SYS_Fields_TextBox_panel.Visible = True

            If fctrl(f_indx).FieldDataType = ControlFile_KeyAll_enum.e_decimal Then
                SYS_Fields_TextBox_Decimal_radiobutton.Checked = True

            ElseIf fctrl(f_indx).FieldDataType = ControlFile_KeyAll_enum.e_integer Then
                SYS_Fields_TextBox_Integer_radiobutton.Checked = True

            ElseIf fctrl(f_indx).FieldDataType = ControlFile_KeyAll_enum.e_character Then
                SYS_Fields_TextBox_Character_radiobutton.Checked = True

            Else
                MsgBox("Program Error: FieldDataType " & fctrl(f_indx).FieldName, MsgBoxStyle.Critical)
            End If


            If fctrl(f_indx).Min_SpecifiedInCtrlFile Then
                SYS_Fields_TextBox_Min_checkbox.Checked = True
                SYS_Fields_TextBox_Min_textbox.Text = fctrl(f_indx).Min_str
            Else
                SYS_Fields_TextBox_Min_checkbox.Checked = False
                SYS_Fields_TextBox_Min_textbox.Text = ""
            End If


            If fctrl(f_indx).Max_SpecifiedInCtrlFile Then
                SYS_Fields_TextBox_Max_checkbox.Checked = True
                SYS_Fields_TextBox_Max_textbox.Text = fctrl(f_indx).Max_str
            Else
                SYS_Fields_TextBox_Max_checkbox.Checked = False
                SYS_Fields_TextBox_Max_textbox.Text = ""
            End If


            If fctrl(f_indx).Default_SpecifiedInCtrlFile Then
                SYS_Fields_TextBox_Default_checkbox.Checked = True
                SYS_Fields_TextBox_Default_textbox.Text = fctrl(f_indx).Default_Str
            Else
                SYS_Fields_TextBox_Default_checkbox.Checked = False
                SYS_Fields_TextBox_Default_textbox.Text = ""
            End If


            If fctrl(f_indx).MinCharLen_SpecifiedInCtrlFile Then
                SYS_Fields_TextBox_MinChars_checkbox.Checked = True
                SYS_Fields_TextBox_MinChars_textbox.Text = fctrl(f_indx).MinCharLen.ToString
            Else
                SYS_Fields_TextBox_MinChars_checkbox.Checked = False
                SYS_Fields_TextBox_MinChars_textbox.Text = ""
            End If


            If fctrl(f_indx).MaxCharLen_SpecifiedInCtrlFile Then
                SYS_Fields_TextBox_MaxChars_checkbox.Checked = True
                SYS_Fields_TextBox_MaxChars_textbox.Text = fctrl(f_indx).MaxCharLen.ToString
            Else
                SYS_Fields_TextBox_MaxChars_checkbox.Checked = False
                SYS_Fields_TextBox_MaxChars_textbox.Text = ""
            End If

        End If


    End Sub





    Dim SYS_Fields_Save_button_Active As Boolean = False
    Dim SYS_Fields_Save_button_Active_DateTime As Date = sys_default_date

    Private Sub SYS_Fields_Save_button_Click(sender As Object, e As EventArgs) Handles SYS_Fields_Save_button.Click
        SYS_Fields_Save_button_actions()
    End Sub
    Private Sub SYS_Fields_Save_button_actions()

        If SYS_Fields_EditingActive = False Then Exit Sub

        If SYS_Fields_EditingActiveField < 0 Then Exit Sub

        SYS_Fields_Save_button_Active = True

        SYS_Fields_Save_button.Enabled = False

        SYS_Fields_Save_button_Active_DateTime = Now

        Dim f_indx As Integer = SYS_Fields_EditingActiveField

        fctrl(f_indx).FieldColumnName = SYS_Fields_ColumnName_textbox.Text.Trim

        If SYS_Fields_Required_checkbox.Checked Then fctrl(f_indx).Required = True Else fctrl(f_indx).Required = False

        If SYS_Fields_Sticky_checkbox.Checked Then fctrl(f_indx).Sticky = True Else fctrl(f_indx).Sticky = False

        If ((fctrl(f_indx).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox) Or
            (fctrl(f_indx).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox)) Then

            fctrl(f_indx).Default_Combo_index = -1
            fctrl(f_indx).Default_Combo_str = ""

            Dim zero_out As Boolean = (SYS_Fields_Combo_datagridview.Rows.Count <= 1)

            'If Not (zero_out) Then zero_out = (IsNothing(SYS_Fields_Combo_datagridview.Rows(0).Cells(0).Value) _
            '                              And (IsNothing(SYS_Fields_Combo_datagridview.Rows(0).Cells(1).Value)))

            'If Not (zero_out) Then zero_out = ((SYS_Fields_Combo_datagridview.Rows(0).Cells(0).Value.ToString.Trim.Length <= 0) _
            '                              And ((SYS_Fields_Combo_datagridview.Rows(0).Cells(1).Value.ToString.Trim.Length <= 0)))

            If zero_out Then

                ReDim fctrl(f_indx).Combo_Items(0)
                fctrl(f_indx).Combo_Items(0) = ""

                ReDim fctrl(f_indx).Combo_codes(0)
                fctrl(f_indx).Combo_codes(0) = ""

                ReDim fctrl(f_indx).Combo_descrips(0)
                fctrl(f_indx).Combo_descrips(0) = ""

            Else

                Dim editGrid_numRows_indx As Integer = (SYS_Fields_Combo_datagridview.Rows.Count - 2)

                ReDim fctrl(f_indx).Combo_Items(editGrid_numRows_indx)
                ReDim fctrl(f_indx).Combo_codes(editGrid_numRows_indx)
                ReDim fctrl(f_indx).Combo_descrips(editGrid_numRows_indx)

                Dim i As Integer = 0

                For i = 0 To editGrid_numRows_indx
                    If fctrl(f_indx).Default_Combo_index < 0 Then
                        If Not (IsNothing(SYS_Fields_Combo_datagridview.Rows(i).Cells(0).Value)) Then
                            If SYS_Fields_Combo_datagridview.Rows(i).Cells(0).Value.ToString.Trim.Length > 0 Then
                                fctrl(f_indx).Default_Combo_index = i
                                fctrl(f_indx).Default_Combo_str = SYS_Fields_Combo_datagridview.Rows(i).Cells(1).Value.ToString.TrimEnd
                            End If
                        End If
                    End If


                    If IsNothing(SYS_Fields_Combo_datagridview.Rows(i).Cells(1).Value) Then
                        SYS_Fields_Combo_datagridview.Rows(i).Cells(1).Value = ""
                    End If
                    If SYS_Fields_Combo_datagridview.Rows(i).Cells(1).Value.ToString.TrimEnd.Length <= 0 Then

                        fctrl(f_indx).Combo_Items(i) = ""
                        fctrl(f_indx).Combo_codes(i) = ""
                        fctrl(f_indx).Combo_descrips(i) = ""

                    Else

                        fctrl(f_indx).Combo_Items(i) = SYS_Fields_Combo_datagridview.Rows(i).Cells(1).Value.ToString.TrimEnd()

                        Dim left_trim As String = fctrl(f_indx).Combo_Items(i).TrimStart

                        Dim left_trim_array() As String = Split(left_trim)

                        fctrl(f_indx).Combo_codes(i) = left_trim_array(0)

                        fctrl(f_indx).Combo_descrips(i) = left_trim.Replace(fctrl(f_indx).Combo_codes(i), "").Trim
                    End If

                Next


                If fctrl(f_indx).Required = False Then ' add initial blank row

                    If fctrl(f_indx).Combo_Items(0).Trim.Length > 0 Then
                        Dim tmp_str() As String = Nothing

                        ReDim tmp_str(fctrl(f_indx).Combo_Items.GetUpperBound(0))
                        fctrl(f_indx).Combo_Items.CopyTo(tmp_str, 0)
                        ReDim fctrl(f_indx).Combo_Items(tmp_str.GetUpperBound(0) + 1)
                        tmp_str.CopyTo(fctrl(f_indx).Combo_Items, 1)
                        fctrl(f_indx).Combo_Items(0) = ""

                        ReDim tmp_str(fctrl(f_indx).Combo_codes.GetUpperBound(0))
                        fctrl(f_indx).Combo_codes.CopyTo(tmp_str, 0)
                        ReDim fctrl(f_indx).Combo_codes(tmp_str.GetUpperBound(0) + 1)
                        tmp_str.CopyTo(fctrl(f_indx).Combo_codes, 1)
                        fctrl(f_indx).Combo_codes(0) = ""

                        ReDim tmp_str(fctrl(f_indx).Combo_descrips.GetUpperBound(0))
                        fctrl(f_indx).Combo_descrips.CopyTo(tmp_str, 0)
                        ReDim fctrl(f_indx).Combo_descrips(tmp_str.GetUpperBound(0) + 1)
                        tmp_str.CopyTo(fctrl(f_indx).Combo_descrips, 1)
                        fctrl(f_indx).Combo_descrips(0) = ""

                        If fctrl(f_indx).Default_Combo_index > -1 Then fctrl(f_indx).Default_Combo_index += 1
                    End If
                End If
            End If


            If (fctrl(f_indx).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox) Then
                fctrl(f_indx).ctl_ComboBox_dasa.Items.Clear()
                For i As Integer = 0 To fctrl(f_indx).Combo_Items.GetUpperBound(0)
                    fctrl(f_indx).ctl_ComboBox_dasa.Items.Add(fctrl(f_indx).Combo_Items(i))
                Next
            Else
                fctrl(f_indx).ctl_ComboBox.Items.Clear()
                For i As Integer = 0 To fctrl(f_indx).Combo_Items.GetUpperBound(0)
                    fctrl(f_indx).ctl_ComboBox.Items.Add(fctrl(f_indx).Combo_Items(i))
                Next
            End If



        ElseIf ((fctrl(f_indx).CtrlType = sys_ctrl_types_enum.e_DateTimePicker) Or (fctrl(f_indx).CtrlType = sys_ctrl_types_enum.e_c_dasa_DateTimePicker)) Then

            fctrl(f_indx).MinDate_quotidian = SYS_Fields_Date_Min_combobox.SelectedIndex
            If SYS_Fields_Date_Min_checkbox.Checked Then
                fctrl(f_indx).ChkMinimum = True
                fctrl(f_indx).MinDate = SYS_Fields_Date_Min_datetimepicker.Value
                fctrl(f_indx).Min_str = fctrl(f_indx).MinDate.ToString("MM/dd/yyyy HH:mm")
            Else
                fctrl(f_indx).ChkMinimum = False
                fctrl(f_indx).MinDate = sys_default_date
                fctrl(f_indx).Min_str = ""
            End If


            fctrl(f_indx).MaxDate_quotidian = SYS_Fields_Date_Max_combobox.SelectedIndex
            If SYS_Fields_Date_Max_checkbox.Checked Then
                fctrl(f_indx).ChkMaximum = True
                fctrl(f_indx).MaxDate = SYS_Fields_Date_Max_datetimepicker.Value
                fctrl(f_indx).Max_str = fctrl(f_indx).MaxDate.ToString("MM/dd/yyyy HH:mm")
            Else
                fctrl(f_indx).ChkMaximum = False
                fctrl(f_indx).MaxDate = sys_default_date + New TimeSpan(11, 59, 59)
                fctrl(f_indx).Max_str = ""
            End If


            fctrl(f_indx).Default_Date_quotidian = SYS_Fields_Date_Default_combobox.SelectedIndex
            If SYS_Fields_Date_Default_checkbox.Checked Then
                fctrl(f_indx).Default_SpecifiedInCtrlFile = True
                If fctrl(f_indx).Default_Date_quotidian > 0 Then
                    fctrl(f_indx).Default_Date_quotidian_date = quotidian_date(fctrl(f_indx).Default_Date_quotidian, default_add_one_sec:=True)
                    fctrl(f_indx).Default_Date = fctrl(f_indx).Default_Date_quotidian_date
                    fctrl(f_indx).Default_Str = SYS_Fields_Date_Default_combobox.Items(fctrl(f_indx).Default_Date_quotidian).ToString
                Else
                    fctrl(f_indx).Default_Date = SYS_Fields_Date_Default_datetimepicker.Value
                    fctrl(f_indx).Default_Str = fctrl(f_indx).Default_Date.ToString("MM/dd/yyyy HH:mm")
                End If

            Else
                fctrl(f_indx).Default_SpecifiedInCtrlFile = False
                fctrl(f_indx).Default_Date = sys_default_date
                fctrl(f_indx).Default_Str = ""
            End If


            If SYS_Fields_Date_ResetTimeOnly_checkbox.Checked Then
                fctrl(f_indx).Date_ResetTimeOnly = True
            Else
                fctrl(f_indx).Date_ResetTimeOnly = False
            End If


        Else


            If SYS_Fields_TextBox_Min_checkbox.Checked Then
                fctrl(f_indx).Min_SpecifiedInCtrlFile = True
                fctrl(f_indx).Min_str = SYS_Fields_TextBox_Min_textbox.Text
            Else
                fctrl(f_indx).Min_SpecifiedInCtrlFile = False
                fctrl(f_indx).Min_str = ""
            End If

            If SYS_Fields_TextBox_Max_checkbox.Checked Then
                fctrl(f_indx).Max_SpecifiedInCtrlFile = True
                fctrl(f_indx).Max_str = SYS_Fields_TextBox_Max_textbox.Text
            Else
                fctrl(f_indx).Max_SpecifiedInCtrlFile = False
                fctrl(f_indx).Max_str = ""
            End If

            If SYS_Fields_TextBox_Default_checkbox.Checked Then
                fctrl(f_indx).Default_SpecifiedInCtrlFile = True
                fctrl(f_indx).Default_Str = SYS_Fields_TextBox_Default_textbox.Text
            Else
                fctrl(f_indx).Default_SpecifiedInCtrlFile = False
                fctrl(f_indx).Default_Str = ""
            End If


            If SYS_Fields_TextBox_Decimal_radiobutton.Checked Then

                fctrl(f_indx).FieldDataType = ControlFile_KeyAll_enum.e_decimal

                If fctrl(f_indx).Min_SpecifiedInCtrlFile Then
                    Try
                        fctrl(f_indx).MinValue = CDbl(fctrl(f_indx).Min_str)
                    Catch ex As Exception
                        fctrl(f_indx).MinValue = -999
                        fctrl(f_indx).Min_str = "-999"
                    End Try
                End If

                If fctrl(f_indx).Max_SpecifiedInCtrlFile Then
                    Try
                        fctrl(f_indx).MaxValue = CDbl(fctrl(f_indx).Max_str)
                    Catch ex As Exception
                        fctrl(f_indx).MaxValue = -999
                        fctrl(f_indx).Max_str = "-999"
                    End Try
                End If

                If fctrl(f_indx).Default_SpecifiedInCtrlFile Then
                    Try
                        fctrl(f_indx).Default_Number = CDbl(fctrl(f_indx).Default_Str)
                    Catch ex As Exception
                        fctrl(f_indx).Default_Number = -999
                        fctrl(f_indx).Default_Str = "-999"
                    End Try
                End If


            ElseIf SYS_Fields_TextBox_Integer_radiobutton.Checked Then
                fctrl(f_indx).FieldDataType = ControlFile_KeyAll_enum.e_integer

                If fctrl(f_indx).Min_SpecifiedInCtrlFile Then
                    Try
                        fctrl(f_indx).MinValue = CInt(fctrl(f_indx).Min_str)
                    Catch ex As Exception
                        fctrl(f_indx).MinValue = -999
                        fctrl(f_indx).Min_str = "-999"
                    End Try
                End If

                If fctrl(f_indx).Max_SpecifiedInCtrlFile Then
                    Try
                        fctrl(f_indx).MaxValue = CInt(fctrl(f_indx).Max_str)
                    Catch ex As Exception
                        fctrl(f_indx).MaxValue = -999
                        fctrl(f_indx).Max_str = "-999"
                    End Try
                End If

                If fctrl(f_indx).Default_SpecifiedInCtrlFile Then
                    Try
                        fctrl(f_indx).Default_Number = CInt(fctrl(f_indx).Default_Str)
                    Catch ex As Exception
                        fctrl(f_indx).Default_Number = -999
                        fctrl(f_indx).Default_Str = "-999"
                    End Try
                End If

            ElseIf SYS_Fields_TextBox_Character_radiobutton.Checked Then
                fctrl(f_indx).FieldDataType = ControlFile_KeyAll_enum.e_character
                fctrl(f_indx).MinValue = -999
                fctrl(f_indx).MaxValue = -999
                fctrl(f_indx).Default_Number = -999

            Else
                MsgBox("Program Error: FieldDataType Button not identified" & fctrl(f_indx).FieldName, MsgBoxStyle.Critical)
            End If


            If SYS_Fields_TextBox_MinChars_checkbox.Checked Then
                fctrl(f_indx).MinCharLen_SpecifiedInCtrlFile = True
                Try
                    fctrl(f_indx).MinCharLen = CInt(SYS_Fields_TextBox_MinChars_textbox.Text)
                Catch ex As Exception
                    fctrl(f_indx).MinCharLen = 0
                End Try
            Else
                fctrl(f_indx).MinCharLen_SpecifiedInCtrlFile = False
                fctrl(f_indx).MinCharLen = 0
            End If


            If SYS_Fields_TextBox_MaxChars_checkbox.Checked Then
                fctrl(f_indx).MaxCharLen_SpecifiedInCtrlFile = True
                Try
                    fctrl(f_indx).MaxCharLen = CInt(SYS_Fields_TextBox_MaxChars_textbox.Text)
                Catch ex As Exception
                    fctrl(f_indx).MaxCharLen = 255
                End Try
            Else
                fctrl(f_indx).MaxCharLen_SpecifiedInCtrlFile = False
                fctrl(f_indx).MaxCharLen = 255
            End If


            fctrl(f_indx).FieldDataType_str = ControlFile_KeyAll_str(fctrl(f_indx).FieldDataType)
        End If


        SYS_Fields_Save_button_Active = False

        Build_Control_File_Array()

        Control_File_Array_Parse()

        SYS_Fields_DisplayPanel_Fill(f_indx)

        fctrl(f_indx).Ctrl.Focus()

        SYS_Fields_Altered = True

        SYS_Fields_Save_button_Active_DateTime = Now
        Field_Changes_Made_With_Context_Editor = True
        SYS_Fields_Save_NewControlFile_button_chk_set_enabled()

        If SYS_Fields_View_ControlFile_Active Then
            SYS_Fields_ControlFile_datagridview_FILL()
        End If

        SYS_Fields_Save_button.Enabled = True

    End Sub


    Private Sub SYS_Fields_TextBox_Min_textbox_TextChanged(sender As Object, e As EventArgs) Handles SYS_Fields_TextBox_Min_textbox.TextChanged
        If SYS_Fields_TextBox_Min_textbox.Text.Trim.Length > 0 Then
            SYS_Fields_TextBox_Min_checkbox.Checked = True
        Else
            SYS_Fields_TextBox_Min_checkbox.Checked = False
        End If
    End Sub


    Private Sub SYS_Fields_TextBox_Max_textbox_TextChanged(sender As Object, e As EventArgs) Handles SYS_Fields_TextBox_Max_textbox.TextChanged
        If SYS_Fields_TextBox_Max_textbox.Text.Trim.Length > 0 Then
            SYS_Fields_TextBox_Max_checkbox.Checked = True
        Else
            SYS_Fields_TextBox_Max_checkbox.Checked = False
        End If
    End Sub


    Private Sub SYS_Fields_TextBox_Default_textbox_TextChanged(sender As Object, e As EventArgs) Handles SYS_Fields_TextBox_Default_textbox.TextChanged
        If SYS_Fields_TextBox_Default_textbox.Text.Trim.Length > 0 Then
            SYS_Fields_TextBox_Default_checkbox.Checked = True
        Else
            SYS_Fields_TextBox_Default_checkbox.Checked = False
        End If
    End Sub


    Private Sub SYS_Fields_TextBox_MinChars_textbox_TextChanged(sender As Object, e As EventArgs)
        If SYS_Fields_TextBox_MinChars_textbox.Text.Trim.Length > 0 Then
            SYS_Fields_TextBox_MinChars_checkbox.Checked = True
        Else
            SYS_Fields_TextBox_MinChars_checkbox.Checked = False
        End If
    End Sub

    Private Sub SYS_Fields_TextBox_MaxChars_textbox_TextChanged(sender As Object, e As EventArgs) Handles SYS_Fields_TextBox_MaxChars_textbox.TextChanged
        If SYS_Fields_TextBox_MaxChars_textbox.Text.Trim.Length > 0 Then
            SYS_Fields_TextBox_MaxChars_checkbox.Checked = True
        Else
            SYS_Fields_TextBox_MaxChars_checkbox.Checked = False
        End If
    End Sub


    Dim SYS_Fields_View_ControlFile_Active As Boolean = False

    Dim SYS_Fields_View_ControlFile_entry_date As Date

    Private Sub SYS_Fields_View_ControlFile_button_Click(sender As Object, e As EventArgs) Handles SYS_Fields_View_ControlFile_button.Click

        SYS_Fields_View_ControlFile_button.Enabled = False

        If SYS_Fields_View_ControlFile_Active Then
            SYS_Fields_View_ControlFile_button_CLOSE()
        Else
            SYS_Fields_View_ControlFile_button_OPEN()
            SYS_Fields_View_ControlFile_entry_date = Now
        End If

        SYS_Fields_View_ControlFile_button.Enabled = True

    End Sub

    Dim field_order_index As Integer = -1

    Sub SYS_Fields_View_ControlFile_button_OPEN()
        SYS_Fields_ControlFile_datagridview.Visible = True
        SYS_Fields_ControlFile_datagridview_FILL()
        SYS_Fields_View_ControlFile_button.Text = "Close Control File Editor"
        ' Fields_groupbox.Visible = True
        Try
            For i As Integer = 0 To fctrl.GetUpperBound(0)
                If fctrl(i).FieldName.ToUpper = "FIELD_ORDER" Then
                    field_order_index = i
                    Exit For
                End If
            Next
            ReDim field_order_current(fctrl(field_order_index).Combo_codes.GetUpperBound(0))
            For i As Integer = 0 To fctrl(field_order_index).Combo_codes.GetUpperBound(0)
                field_order_current(i) = fctrl(field_order_index).Combo_codes(i)
            Next
        Catch ex As Exception
            Dim z = 3
        End Try
        SYS_Fields_View_ControlFile_Active = True
        Field_Changes_Made_With_Control_File_Editor = False
        SYS_Fields_Save_NewControlFile_button_chk_set_enabled()
    End Sub


    Sub SYS_Fields_View_ControlFile_button_CLOSE()
        SYS_Fields_View_ControlFile_Active = False
        SYS_Fields_ControlFile_datagridview_CLEAR()
        SYS_Fields_ControlFile_datagridview.Visible = False
        SYS_Fields_View_ControlFile_button.Text = "View/Edit Control File"
        ' Fields_groupbox.Visible = False
    End Sub

    Dim SYS_Fields_ControlFile_datagridview_filled_datetime As Date = sys_default_date
    Sub SYS_Fields_ControlFile_datagridview_FILL()

        'If SYS_Fields_Altered Then
        '    Build_Control_File_Array()
        '    SYS_Fields_ControlFile_datagridview.Columns(0).HeaderText = "MODIFIED Control File  " & ControlFile_Path_Actual
        'Else
        '    ControlFile_func_Read_To_Array()
        '    SYS_Fields_ControlFile_datagridview.Columns(0).HeaderText = "Control File  " & ControlFile_Path_Actual
        'End If


        Build_Control_File_Array()
        SYS_Fields_ControlFile_datagridview.Columns(0).HeaderText = ControlFile_Path_Actual

        SYS_Fields_ControlFile_datagridview.Rows.Clear()
        SYS_Fields_ControlFile_datagridview.Visible = True

        For i As Integer = 0 To ControlFile_Lines.GetUpperBound(0)
            If IsNothing(ControlFile_Lines(i)) Then ControlFile_Lines(i) = ""
            SYS_Fields_ControlFile_datagridview.Rows.Add(ControlFile_Lines(i).Replace(vbTab, "  "))
            SYS_Fields_ControlFile_datagridview.Rows(i).HeaderCell.Value = (i + 1).ToString
        Next
        SYS_Fields_ControlFile_datagridview_filled_datetime = Now
    End Sub


    Sub SYS_Fields_ControlFile_datagridview_CLEAR()
        If (SYS_Fields_ControlFile_datagridview_Changed_DateTime > SYS_Fields_ControlFile_datagridview_filled_datetime) Then ' <> sys_default_date) Then
            Dim ans As MsgBoxResult = MsgBox("Save Control File Changes ?", MsgBoxStyle.YesNo)
            If ans = MsgBoxResult.Yes Then
                SYS_Fields_Save_NewControlFile_Actions()
            End If
        Else
            SYS_Fields_ControlFile_datagridview.Rows.Clear()
        End If
        SYS_Fields_Save_NewControlFile_button_chk_set_enabled()
    End Sub


    Dim Field_Changes_Made_With_Control_File_Editor As Boolean = False
    Dim Field_Changes_Made_With_Context_Editor As Boolean = False

    Private Sub SYS_Fields_Save_NewControlFile_button_Click(sender As Object, e As EventArgs) Handles SYS_Fields_Save_NewControlFile_button.Click
        SYS_Fields_Save_NewControlFile_button.Enabled = False

        SYS_Fields_Save_NewControlFile_Actions()

        SYS_Fields_Save_NewControlFile_button_chk_set_enabled()
    End Sub

    Private Sub SYS_Fields_Save_NewControlFile_button_chk_set_enabled()
        If (Field_Changes_Made_With_Context_Editor Or
            Field_Changes_Made_With_Control_File_Editor) Then
            SYS_Fields_Save_NewControlFile_button.Enabled = True
        Else
            SYS_Fields_Save_NewControlFile_button.Enabled = False
        End If
    End Sub


    Sub SYS_Fields_Save_NewControlFile_Actions()

        If ((SYS_Fields_Save_button_Active_DateTime <> sys_default_date) Or (SYS_Fields_ControlFile_datagridview_Changed_DateTime <> sys_default_date)) Then


            If SYS_Fields_Save_button_Active_DateTime > SYS_Fields_ControlFile_datagridview_Changed_DateTime Then
                Build_Control_File_Array()

            ElseIf SYS_Fields_ControlFile_datagridview_Changed_DateTime > SYS_Fields_Save_button_Active_DateTime Then
                Dim i As Integer = 0 : Dim i_last_record As Integer = SYS_Fields_ControlFile_datagridview.Rows.Count - 1

                For i = i_last_record To 0 Step -1
                    If Not (IsNothing(SYS_Fields_ControlFile_datagridview.Rows(i).Cells.Item(0).Value)) Then
                        If SYS_Fields_ControlFile_datagridview.Rows(i).Cells.Item(0).Value.ToString.Trim.Length > 0 Then i_last_record = i : Exit For
                    End If
                Next

                ReDim ControlFile_Lines(i_last_record)
                For i = 0 To ControlFile_Lines.GetUpperBound(0)
                    ControlFile_Lines(i) = ""
                Next

                For i = 0 To i_last_record
                    If Not (IsNothing(SYS_Fields_ControlFile_datagridview.Rows(i).Cells.Item(0).Value)) Then
                        ControlFile_Lines(i) = SYS_Fields_ControlFile_datagridview.Rows(i).Cells.Item(0).Value.ToString.TrimEnd
                    Else
                        ControlFile_Lines(i) = ""
                    End If
                    If IsNothing(ControlFile_Lines(i)) Then
                        ControlFile_Lines(i) = ""
                    End If
                Next

            End If

            Dim control_file_Output_dialog As New SaveFileDialog()

            Dim control_file_Output_dialog_FileName = ""
            Do
                If IsNothing(ControlFile_Path_Actual) Then
                    control_file_Output_dialog.FileName = Project_version_str & "_Control.txt"
                ElseIf ControlFile_Path_Actual.Trim.Length <= 0 Then
                    control_file_Output_dialog.FileName = Project_version_str & "_Control.txt"
                Else
                    control_file_Output_dialog.FileName = ControlFile_Path_Actual.Trim
                End If

                control_file_Output_dialog.InitialDirectory = "C:\" & DataDir_c
                control_file_Output_dialog.OverwritePrompt = True
                control_file_Output_dialog.RestoreDirectory = True
                control_file_Output_dialog.Filter = "txt files (*.txt)|*.txt|All files (*.*)|*.*"
                control_file_Output_dialog.FilterIndex = 1

                If control_file_Output_dialog.ShowDialog() = System.Windows.Forms.DialogResult.OK Then
                    control_file_Output_dialog_FileName = System.IO.Path.GetFileName(control_file_Output_dialog.FileName)
                    If control_file_Output_dialog_FileName.ToUpper.IndexOf("_DATA") >= 0 Then

                        MsgBox("Great horny toads! What are ya doin'...    " & vbNewLine & vbNewLine &
                               "                                    [Yosemite Sam, 1948, High Diving Hare]" & vbNewLine & vbNewLine & vbNewLine & vbNewLine &
                               "     Save control to file: " & control_file_Output_dialog_FileName & vbNewLine & vbNewLine & vbNewLine &
                               "     You are attempting to save control file on top of main data file." & vbNewLine & vbNewLine & vbNewLine &
                               "Main data file would be destroyed --- Save control file canceled." & vbNewLine & vbNewLine,
                               Buttons:=MsgBoxStyle.Critical)
                    Else
                        If Write_Control_File_Array(control_file_Output_dialog.FileName) Then
                            SYS_Fields_Save_button_Active_DateTime = sys_default_date
                            SYS_Fields_ControlFile_datagridview_Changed_DateTime = sys_default_date
                            Field_Changes_Made_With_Control_File_Editor = False
                            Field_Changes_Made_With_Context_Editor = False

                            ' reset gridview
                            Review_Init_first_run = True
                            Init_Control_File(control_file_Output_dialog.FileName)
                            SYS_Fields_View_ControlFile_button_CLOSE()
                            MsgBox("Control File Saved to: " & control_file_Output_dialog.FileName, MsgBoxStyle.Information)
                            SYS_Fields_Save_NewControlFile_button.Enabled = False
                            control_file_Output_dialog_FileName = ""
                        Else
                            MsgBox("Control File Save Failed", MsgBoxStyle.Critical)
                            control_file_Output_dialog_FileName = ""
                            SYS_Fields_Save_NewControlFile_button.Enabled = True
                        End If
                    End If
                Else
                    control_file_Output_dialog_FileName = ""
                    SYS_Fields_Save_NewControlFile_button.Enabled = True
                End If

            Loop While control_file_Output_dialog_FileName.ToUpper.IndexOf("_DATA") >= 0


        End If

    End Sub


    'SYS_Fields_Combo_datagridview


    Dim SYS_Fields_ControlFile_datagridview_Changed_DateTime As Date = sys_default_date
    Private Sub SYS_Fields_ControlFile_datagridview_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles SYS_Fields_ControlFile_datagridview.CellValueChanged
        If Not (Form__main_init_in_progress()) Then
            SYS_Fields_ControlFile_datagridview_Changed_DateTime = Now
            If (SYS_Fields_ControlFile_datagridview_Changed_DateTime > SYS_Fields_ControlFile_datagridview_filled_datetime) Then
                Field_Changes_Made_With_Control_File_Editor = True
            Else
                Field_Changes_Made_With_Control_File_Editor = False
            End If
            SYS_Fields_Save_NewControlFile_button_chk_set_enabled()
        End If
    End Sub


#End Region '                                                                        Sys_Fields


#Region "Sys_Files" '                                                               Sys_Files


#Region "Buttons" '                                                                 Buttons

    ' Backup Data Files
    Private Sub Sys_Backup_Data_Files_button_Click(sender As Object, e As EventArgs) Handles Sys_Backup_Data_Files_button.Click
        Form_01_Backup_Data.ShowDialog()
    End Sub


    ' Perform Steps 1 to 3 (Verify, Synchronize, Export)
    Private Sub Sys_Perform_1_3_Data_Files_button_Click(sender As Object, e As EventArgs) Handles Sys_Perform_1_3_Data_Files_button.Click

        Sys_Perform_1_3_Data_Files_button.Enabled = False
        Sys_Verify_Data_Files_button.Enabled = False
        Sys_Synchronize_Data_Files_button.Enabled = False
        Sys_Export_Data_button.Enabled = False
        Sys_Backup_Data_Files_button.Enabled = False
        Application.DoEvents()

        Sys_Perform_1_3_Data_Files_button_Click_actions()

        Sys_Perform_1_3_Data_Files_button.Enabled = True
        Sys_Verify_Data_Files_button.Enabled = True
        Sys_Synchronize_Data_Files_button.Enabled = True
        Sys_Export_Data_button.Enabled = True
        Sys_Backup_Data_Files_button.Enabled = True

    End Sub

    Private Sub Sys_Perform_1_3_Data_Files_button_Click_actions()

        Dim export_filePath As String = Form_04_Export_Data.Export_Data_Select_Output_File()
        Application.DoEvents()

        If export_filePath.Trim.Length = 0 Then
            MsgBox("Error encountered: Execution stops ...  No output Export File path selected.", MsgBoxStyle.Critical)
            Exit Sub
        End If

        Dim OK As Integer = 0

        OK = Form_02_Verify_Data.Verify_Data_button_Click_actions(True)
        If OK <> 0 Then
            MsgBox("Error encountered: Execution stops ...  Error in Step 1) Verify Data",
                   MsgBoxStyle.Critical)
            Exit Sub
        End If

        OK = Form_03_Snychronize_Data.Synchronize_Data_button_Click_actions(True)

        Form_04_Export_Data.Export_Data_To_Selected_File_button_Click_actions(True, export_filePath)

    End Sub


    ' Verify Data Files
    Private Sub Sys_Verify_Data_Files_button_Click(sender As Object, e As EventArgs) Handles Sys_Verify_Data_Files_button.Click
        Form_02_Verify_Data.ShowDialog()
    End Sub


    ' Synchronize Data Files
    Private Sub Sys_Synchronize_Data_Files_button_Click(sender As System.Object, e As System.EventArgs) Handles Sys_Synchronize_Data_Files_button.Click
        Form_03_Snychronize_Data.ShowDialog()
    End Sub


    ' Export data file --- filter any 'Nixed' records, and any 'xdel' RecMod records
    Private Sub Sys_Export_Data_button_Click(sender As System.Object, e As System.EventArgs) Handles Sys_Export_Data_button.Click
        Form_04_Export_Data.ShowDialog()
    End Sub


    Private Sub Sys_Files_Create_Control_File_button_Click(sender As Object, e As EventArgs) Handles Sys_Files_Create_Control_File_button.Click
        Sys_Files_Create_Control_File_button.Enabled = False
        Dim result As Boolean = Build_Control_File()
        If result Then
            ControlFile_Path_Actual = ControlFile_Path_Default_c
        End If
        Sys_Files_Create_Control_File_button.Enabled = True
        Sys_Files_Create_Control_File_button.Visible = False
        startup_with_process(project_str)
    End Sub



#End Region '                                                                           Buttons


#Region "Backup Data Files" '                                                       Backup Data Files

    Dim Backup_date_dir_str As String = Now.ToString("yyyyMMdd_HHmm")
    Public Function Backup_input(Optional ByRef Backup_InputList As ListBox = Nothing,
                                 Optional ByRef Backup_OutputList As ListBox = Nothing,
                                 Optional ByRef Backup_progressbar As ProgressBar = Nothing,
                                 Optional ByRef dataDrive_Prime_Dirs_OK_for_backup() As Boolean = Nothing) As Integer

        Dim result As Integer = 0

        Backup_InputList.Items.Clear()
        Backup_OutputList.Items.Clear()

        Dim file_collection As ObjectModel.ReadOnlyCollection(Of String)

        Backup_date_dir_str = Now.ToString("yyyyMMdd_HHmm")

        Dim i As Integer = 0 : Dim j As Integer = 0 : Dim k As Integer = 0

        Dim chk_integer As Integer = 0

        Dim dasaback_cnt As Integer = 0

        ReDim dataDrive_Prime_Dirs_OK_for_backup(dataDrive_Writeable_cnt_indx)

        For i = 0 To dataDrive_Writeable_cnt_indx                                              ' i=file under consideration

            dataDrive_Prime_Dirs_OK_for_backup(i) = True

            file_collection = My.Computer.FileSystem.GetFiles(dataDrive_Prime_Dirs(i), FileIO.SearchOption.SearchAllSubDirectories)

            Dim add_to_Backup_InputList As Boolean = True
            If file_collection.Count <= 1 Then
                Try
                    If file_collection.Count = 1 Then
                        Dim filepath As String = file_collection(0).Trim
                        Dim filename As String = IO.Path.GetFileName(filepath).Trim
                        If filename = DataFileName_c Then
                            Dim numRecords As Integer = 0
                            Dim tempFile = My.Computer.FileSystem.OpenTextFileReader(dataDrive_Prime_DataFile_Paths(i))
                            Try
                                Do While Not (tempFile.EndOfStream)
                                    numRecords += 1
                                    If numRecords > 1 Then
                                        Exit Do
                                    End If
                                    tempFile.ReadLine()
                                Loop
                                If numRecords <= 1 Then
                                    add_to_Backup_InputList = False
                                    dataDrive_Prime_Dirs_OK_for_backup(i) = False
                                End If
                                tempFile.Close()
                            Catch ex2 As Exception
                                Try
                                    tempFile.Close()
                                Catch ex3 As Exception
                                End Try
                            End Try
                        End If
                    End If
                Catch ex As Exception
                End Try
            End If

            If add_to_Backup_InputList Then
                For j = 0 To file_collection.Count - 1
                    Backup_InputList.Items.Add(file_collection(j))
                Next
                Backup_InputList.Items.Add("")
            End If

            If My.Computer.FileSystem.DirectoryExists(Mid(dataDrive_Prime_Dirs(i), 1, 2) & "\dasaback") Then
                Backup_OutputList.Items.Add(Mid(dataDrive_Prime_Dirs(i), 1, 2) & "\dasaback\" &
                                            ProjectShort_NoVersion_c & "\" & ProjectShort_c & "\" &
                                            Backup_date_dir_str & "\*.*")
                dasaback_cnt += 1
            End If
        Next

        If dasaback_cnt <= 0 Then
            result = -1
            Backup_OutputList.Items.Add("")
            Backup_OutputList.Items.Add("   *** This isn't going to work --- Unable to find any drives with 'dasaback'")
        End If

        Return result
    End Function


    Public Function Backup_output(Optional ByRef Backup_InputList As ListBox = Nothing,
                                  Optional ByRef Backup_OutputList As ListBox = Nothing,
                                  Optional ByRef Backup_progressbar As ProgressBar = Nothing,
                                  Optional ByRef dataDrive_Prime_Dirs_OK_for_backup() As Boolean = Nothing) As Integer

        Dim result As Integer = 0

        Backup_progressbar.Maximum = dataDrive_Writeable_cnt_indx + 1
        Backup_progressbar.Visible = True

        Backup_OutputList.Items.Clear()
        application_doevents(doevents_true)

        Dim i As Integer = 0 : Dim j As Integer = 0

        Dim dasaback_cnt As Integer = 0

        Dim output_dir As String = ""
        Dim output_dir_full As String = ""


        For i = 0 To dataDrive_Writeable_cnt_indx                                              ' i=file under consideration

            Backup_progressbar.Value = i + 1 : application_doevents(doevents_true)

            If My.Computer.FileSystem.DirectoryExists(Mid(dataDrive_Prime_Dirs(i), 1, 2) & "\dasaback") Then

                dasaback_cnt += 1

                output_dir = Mid(dataDrive_Prime_Dirs(i), 1, 2) & "\dasaback\" & ProjectShort_NoVersion_c &
                                 "\" & ProjectShort_c & "\" & Backup_date_dir_str

                Dim output_dir_chk As String = output_dir
                If My.Computer.FileSystem.DirectoryExists(output_dir_chk) Then
                    Dim backup_dir_version As Integer = 0
                    Do
                        backup_dir_version += 1
                        output_dir_chk = output_dir & Chr(96 + backup_dir_version)
                    Loop While My.Computer.FileSystem.DirectoryExists(output_dir_chk)
                End If

                For j = 0 To dataDrive_Writeable_cnt_indx
                    If dataDrive_Prime_Dirs_OK_for_backup(j) Then
                        Try
                            output_dir_full = (output_dir_chk & "\" & Mid(dataDrive_Prime_Dirs(j), 1, 1))
                            Backup_OutputList.Items.Add(output_dir_full)
                            application_doevents(doevents_true)

                            My.Computer.FileSystem.CopyDirectory(dataDrive_Prime_Dirs(j), output_dir_full,
                                                                 FileIO.UIOption.AllDialogs)

                        Catch ex As Exception
                            result = -1
                            MsgBox("Backup ERROR: " & output_dir)
                        End Try
                    End If
                Next
            End If

        Next

        If dasaback_cnt <= 0 Then
            result = -1
            Backup_OutputList.Items.Add("")
            Backup_OutputList.Items.Add("   *** This didn't work --- Unable to find any drives with 'dasaback'")
        End If


        Return result
    End Function


    'Public Function Verify(Optional ByRef Verify_dataGridView_Display_Stats As DataGridView = Nothing,
    '                       Optional ByRef Verify_progressBar As ProgressBar = Nothing) As Integer

    '    Dim result As Integer = 0

#End Region '                                                                 Backup Data Files


#Region "Verify Data Files" '                                                       Verify Data Files

    '
    ' read all drives - check for errors
    '

    Public Function Verify_Header(ByVal Header_str As String, Optional ByRef Header_fields() As String = Nothing) As Integer
        Dim result As Integer = 0

        If IsNothing(Header_str) Then result = -1 : Return result : Exit Function

        If Header_str.Trim.Length <= 0 Then result = -2 : Return result : Exit Function

        If Header_str.IndexOf(Header_Fields_chk_end) < 0 Then result = -3 : Return result : Exit Function

        Header_str = Header_str.Trim.ToUpper

        Header_fields = Split(Header_str, vbTab)

        If IsNothing(Header_fields) Then
            result = -4 : Return result : Exit Function
        Else
            For i As Integer = 0 To Header_fields.GetUpperBound(0)
                Header_fields(i) = Header_fields(i).Trim
                If i <= Header_Fields_chk.GetUpperBound(0) Then
                    If Header_fields(i) <> Header_Fields_chk(i) Then
                        result = -5 : Return result : Exit Function
                    End If
                ElseIf i = Header_fields.GetUpperBound(0) Then
                    If Header_fields(i) <> Header_Fields_chk_end Then
                        result = -6 : Return result : Exit Function
                    End If
                End If
            Next
            result = Header_fields.GetUpperBound(0) + 1
        End If

        'If Header_str.IndexOf("END_REC") < 0 Then result = -3 : Return result : Exit Function
        'Dim header_field_ubound As Integer = Header_str.Count(Function(x) x = vbTab)
        'If header_field_ubound <= 2 Then result = -3 : Return result : Exit Function
        'result = header_field_ubound + 1 ' return field count

        Return result
    End Function



    Public Function Verify(Optional ByRef Verify_dataGridView_Display_Stats As DataGridView = Nothing,
                           Optional ByRef Verify_progressBar As ProgressBar = Nothing) As Integer

        Dim result As Integer = 0

        ' Verify_dataGridView_Display_Stats
        Dim active_Verify_dataGridView_Display_Stats As Boolean = False
        Dim Verify_dataGridView_Display_Stats_gridviewCells(6) As String

        If Not (IsNothing(Verify_dataGridView_Display_Stats)) Then
            active_Verify_dataGridView_Display_Stats = True
            Verify_dataGridView_Display_Stats.Rows.Clear()
            application_doevents(doevents_true)
        End If

        ' simple progress - number of files are the number of progress steps
        Dim active_Verify_progressBar As Boolean = False
        Dim progress_inc As Integer = 0
        If Not (IsNothing(Verify_progressBar)) Then
            active_Verify_progressBar = True
            Verify_progressBar.Value = 0
            Verify_progressBar.Maximum = Sys_Discover_Drives_dataGridView.RowCount
            progress_inc = 1
            application_doevents(doevents_true)
        End If


        Dim TotalLines As Integer = 0                                            ' total lines in data file
        Dim NumLinesWithLength As Integer = 0                                    ' total lines in data file
        Dim NumDataRecords As Integer = 0                                        ' total data records in data file
        Dim NumProblemLines As Integer = 0

        Dim headers(dataDrive_Writeable_cnt_indx)() As String
        Dim headers_field_cnt(dataDrive_Writeable_cnt_indx)() As Integer
        Dim headers_fields(dataDrive_Writeable_cnt_indx)() As String
        Dim headers_cnt(dataDrive_Writeable_cnt_indx) As Integer
        Dim headers_problem(dataDrive_Writeable_cnt_indx) As Boolean
        Dim headers_line_num(dataDrive_Writeable_cnt_indx)() As Integer
        Dim num_problem_headers As Integer = 0

        Dim headers_first_err_line_num As Integer = 0

        Dim Verify_Header_cnt As Integer = -1

        Dim input_line As String = ""
        Dim input_fields() As String = Nothing

        Dim inputFile As System.IO.StreamReader = Nothing
        '  Dim outputFile As System.IO.StreamWriter = Nothing

        Dim header_field_ubound As Integer = 0

        Dim i As Integer = 0 : Dim j As Integer = 0 : Dim k As Integer = 0

        Dim chk_integer As Integer = 0

        For i = 0 To dataDrive_Writeable_cnt_indx                                              ' i=file under consideration


            If active_Verify_dataGridView_Display_Stats Then                                   ' display status
                For j = 0 To Verify_dataGridView_Display_Stats_gridviewCells.GetUpperBound(0)
                    Verify_dataGridView_Display_Stats_gridviewCells(j) = ""
                Next
                Verify_dataGridView_Display_Stats_gridviewCells(0) = dataDrive_Prime_DataFile_Paths(i).Substring(0, 2)  ' drive Letter
                'Verify_dataGridView_Display_Stats.Rows.Add(Verify_dataGridView_Display_Stats_gridviewCells)
                application_doevents(doevents_true)
            End If

            inputFile = My.Computer.FileSystem.OpenTextFileReader(dataDrive_Prime_DataFile_Paths(i))    ' read in file under consideration ID and RecMod fields into a string arrays

            header_field_ubound = 0
            TotalLines = 0
            NumLinesWithLength = 0
            NumDataRecords = 0
            NumProblemLines = 0

            Do While Not (inputFile.EndOfStream)

                input_line = inputFile.ReadLine().Trim

                TotalLines += 1

                chk_integer = Synchronize_chk_input_data_line(input_fields, input_line)

                If (chk_integer = 0 Or chk_integer = -1 Or chk_integer = -2) Then '0=datalineOK -1=header -2=header_damaged
                    If (chk_integer = -1 Or chk_integer = -2) Then
                        If TotalLines <> 1 Then NumProblemLines += 1
                        NumLinesWithLength += 1
                        headers_cnt(i) += 1
                        If IsNothing(headers(i)) Then
                            ReDim headers(i)(1)
                            ReDim headers_field_cnt(i)(1)
                            ReDim headers_line_num(i)(1)
                        Else
                            ReDim Preserve headers(i)(headers(i).Count)
                            ReDim Preserve headers_field_cnt(i)(headers(i).Count)
                            ReDim Preserve headers_line_num(i)(headers(i).Count)
                        End If
                        headers(i)(headers(i).GetUpperBound(0)) = input_line
                        header_field_ubound = input_line.Count(Function(x) x = vbTab)
                        headers_field_cnt(i)(headers(i).GetUpperBound(0)) = header_field_ubound
                        headers_line_num(i)(headers(i).GetUpperBound(0)) = TotalLines
                        'Verify_Header_cnt = Verify_Header(input_line)
                        'headers_problem(i)(headers(i).GetUpperBound(0)) = (Verify_Header_cnt > 0)
                    Else
                        NumLinesWithLength += 1
                        NumDataRecords += 1
                    End If
                End If

            Loop
            inputFile.Close()

            headers_first_err_line_num = 0
            num_problem_headers = 0
            For j = 2 To headers_cnt(i)
                If headers(i)(j) <> headers(i)(j - 1) Then
                    result = -7
                    headers_problem(i) = True
                    num_problem_headers += 1
                    If num_problem_headers = 1 Then
                        headers_first_err_line_num = headers_line_num(i)(j)
                    End If
                End If
            Next

            If active_Verify_dataGridView_Display_Stats Then                                    ' display status
                Verify_dataGridView_Display_Stats_gridviewCells(1) = TotalLines.ToString            ' Total_Rows
                Verify_dataGridView_Display_Stats_gridviewCells(2) = NumProblemLines.ToString       ' Problem_Rows
                Verify_dataGridView_Display_Stats_gridviewCells(3) = headers_cnt(i).ToString        ' Num_Headers
                Verify_dataGridView_Display_Stats_gridviewCells(4) = num_problem_headers.ToString   ' Problem_Headers
                If headers_problem(i) Then
                    Verify_dataGridView_Display_Stats_gridviewCells(5) = "YES"
                    Verify_dataGridView_Display_Stats_gridviewCells(6) = headers_first_err_line_num.ToString
                End If
                Verify_dataGridView_Display_Stats.Rows.Add(Verify_dataGridView_Display_Stats_gridviewCells)
                application_doevents(doevents_true)
            End If

            'Verify_progressBar.Value = i + 1
            c_ctrl_invoke.decoderRing_Set(Verify_progressBar, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Value_ProgressBar, i + 1)

        Next

        'If num_problem_headers <= 0 Then
        '    Sys_Synchronize_Data_Files_button.Enabled = True
        '    ' Sys_Export_Data_button.Enabled = True
        'Else
        '    Sys_Synchronize_Data_Files_button.Enabled = False
        '    ' Sys_Export_Data_button.Enabled = False
        'End If

        Return result
    End Function


#End Region '                                                                 Verify Data Files


#Region "Synchronize Data Files" '                                                  Synchronize Data Files


    Public Function Synchronize_chk_input_data_line(ByRef input_fields() As String,
                                                    ByVal input_line As String,
                                                    Optional ByVal array_ID() As String = Nothing,
                                                    Optional ByVal array_RECMOD() As String = Nothing,
                                                    Optional ByVal num_fields_indx As Integer = -1) As Integer
        Dim result As Integer = 0

        If IsNothing(input_line) Then
            input_fields = Nothing
            result = -3 : Return result : Exit Function
        End If

        If input_line.Trim.Length <= 0 Then
            input_fields = Nothing
            result = -4 : Return result : Exit Function
        End If

        input_fields = Split(input_line, vbTab)
        For i As Integer = 0 To input_fields.GetUpperBound(0)
            input_fields(i) = input_fields(i).Trim
        Next

        If input_fields(input_fields.GetUpperBound(0)) = Header_Fields_chk_end Then result = -1 : Return result : Exit Function

        If input_fields(fdef_BasicStructure_Header_enum.e_ID).IndexOf("ID_20") <> 0 Then result = -2 : Return result : Exit Function

        If input_fields(input_fields.GetUpperBound(0)) <> Data_Fields_chk_end Then result = -5 : Return result : Exit Function

        If num_fields_indx > -1 Then
            If input_fields.GetUpperBound(0) <> num_fields_indx Then result = -6 : Return result : Exit Function
        End If

        If Not IsNothing(array_ID) Then            ' look for duplicates
            Dim ID_hit As Integer = -1
            Dim offset As Integer = 0
            Do
                ID_hit = Array.IndexOf(array_ID, input_fields(fdef_BasicStructure_Header_enum.e_ID), offset)

                If ID_hit >= 0 Then
                    If input_fields(fdef_BasicStructure_Header_enum.e_RECMOD) = array_RECMOD(ID_hit) Then
                        result = -7 : Return result : Exit Function
                    End If
                    offset = ID_hit + 1
                End If
            Loop Until ((ID_hit <= -1) Or (offset >= array_ID.Count))
        End If

        Return result
    End Function

    '
    ' clear review grid to make room in ram
    '
    ' read c: file first two columns into two arrays
    ' read rest of drives,
    '   chk if hit0=array.indexof(c_0_array,col[0])
    '   then chk if c_1_array(hit0)=col[1]
    '   
    '   if missing,  simply append to C: file the line that was read from the other file
    '
    ' crank through rest of files
    ' so C: file is now a union;
    '  then read drive N: into two arrays and compare to the now full union C: file
    '
    ' review_fill
    '

    ' make all data files the 'Union' of each other - note due to file journaling, the resulting files are likely to have the records in a different order
    Public Function Synchronize(Optional ByRef Synchronize_dataGridView_Display_Stats As DataGridView = Nothing,
                                Optional ByRef Synchronize_progressBar As ProgressBar = Nothing,
                                Optional ByRef count_label As Label = Nothing) As Integer

        Dim count_label_ok As Boolean = Not (IsNothing(count_label))

        ' clear review grid to make room in ram - restore at end of this function
        Review_DataTable.Rows.Clear()

        ' Synchronize_dataGridView_Display_Stats - displays File Drive Letter:, num recs added to file, *failed* num recs added to file
        Dim active_Synchronize_dataGridView_Display_Stats As Boolean = False
        Dim Synchronize_dataGridView_Display_Stats_gridviewCells(2) As String
        If Not (IsNothing(Synchronize_dataGridView_Display_Stats)) Then
            active_Synchronize_dataGridView_Display_Stats = True
            Synchronize_dataGridView_Display_Stats.Rows.Clear()
            application_doevents(doevents_true)
        End If

        ' simple progress - number of files are the number of progress steps
        Dim active_Synchronize_progressBar As Boolean = False
        Dim progress_inc As Integer = 0
        If Not (IsNothing(Synchronize_progressBar)) Then
            active_Synchronize_progressBar = True
            Synchronize_progressBar.Value = 0
            Synchronize_progressBar.Maximum = Sys_Discover_Drives_dataGridView.RowCount
            progress_inc = 1
            application_doevents(doevents_true)
        End If


        Dim TotalNumRecordsAdded As Integer = 0                                             ' total records added to all data files (including *failed* record count)
        Dim numRecordsAdded As Integer = 0                                                  ' num records added to an individual file
        Dim failed_writes As Integer = 0                                                    ' *failed* num records added to an individual file

        Dim input_line As String = ""
        Dim input_fields() As String = Nothing

        Const Condsideration_array_redim As Integer = 1000
        Dim Consideration_cnt As Integer = -1
        Dim Condsideration_array_ID(Condsideration_array_redim) As String                               ' current file under consideration for additional records if records found in another file do not match
        Dim Condsideration_array_RECMOD(Condsideration_array_redim) As String

        Dim Condsideration_hit_ID As Integer = -1
        Dim Condsideration_flag_AddRecord_ID As Boolean = False

        Dim empty_Main_Consideration_File As Boolean = False
        Dim numRecords_Main_Consideration_File As Integer = 0

        Dim numRecords_New_Compare_File As Integer = 0

        Dim inputFile As System.IO.StreamReader = Nothing
        '  Dim outputFile As System.IO.StreamWriter = Nothing

        Dim i As Integer = 0 : Dim j As Integer = 0 : Dim k As Integer = 0 : Dim l As Integer = 0 : Dim m As Integer = 0

        Dim ok As Boolean = False

        Dim chk_integer As Integer = 0

        For i = 0 To dataDrive_Writeable_cnt_indx                                                                       ' i=file under consideration
            If count_label_ok Then count_label.Text = "" : application_doevents(doevents_true)
            numRecordsAdded = 0
            failed_writes = 0
            Dim jmax As Integer = 0
            If i = 0 Then jmax = dataDrive_Writeable_cnt_indx
            For j = 0 To jmax                                                                       ' j=compare file to chk for additional records not in file under consideration
                If j <> i Then
                    ReDim Condsideration_array_ID(Condsideration_array_redim)
                    ReDim Condsideration_array_RECMOD(Condsideration_array_redim)
                    Consideration_cnt = -1
                    inputFile = My.Computer.FileSystem.OpenTextFileReader(dataDrive_Prime_DataFile_Paths(i))        '   ' read in file under consideration ID and RecMod fields into a string arrays
                    inputFile.ReadLine() ' skip header
                    Do While Not (inputFile.EndOfStream)
                        input_line = inputFile.ReadLine()
                        chk_integer = Synchronize_chk_input_data_line(input_fields, input_line, Condsideration_array_ID, Condsideration_array_RECMOD)
                        If chk_integer = 0 Then
                            Consideration_cnt += 1
                            If Consideration_cnt > Condsideration_array_ID.GetUpperBound(0) Then
                                ReDim Preserve Condsideration_array_ID(Condsideration_array_ID.GetUpperBound(0) + Condsideration_array_redim)
                                ReDim Preserve Condsideration_array_RECMOD(Condsideration_array_ID.GetUpperBound(0) + Condsideration_array_redim)
                            End If
                            Condsideration_array_ID(Consideration_cnt) = input_fields(fdef_first_enum.field_ID)
                            Condsideration_array_RECMOD(Consideration_cnt) = input_fields(fdef_first_enum.field_Recmod)
                        End If
                    Loop
                    inputFile.Close()

                    inputFile = My.Computer.FileSystem.OpenTextFileReader(dataDrive_Prime_DataFile_Paths(j))        '   ' run through compare file looking for additional records
                    Do While Not (inputFile.EndOfStream)
                        input_line = inputFile.ReadLine()

                        chk_integer = Synchronize_chk_input_data_line(input_fields, input_line, Condsideration_array_ID, Condsideration_array_RECMOD)

                        If chk_integer = 0 Then                                '   ' found a record to add, add to end of file under consideration
                            If writeThrough(dataDrive_Prime_DataFile_Paths(i), input_line) = 0 Then
                                numRecordsAdded += 1
                            Else
                                failed_writes += 1
                            End If
                            TotalNumRecordsAdded += 1
                            If (TotalNumRecordsAdded Mod 10) = 0 Then
                                If count_label_ok Then count_label.Text = TotalNumRecordsAdded.ToString
                                application_doevents(doevents_true)
                            End If
                            Consideration_cnt += 1
                            If Consideration_cnt > Condsideration_array_ID.GetUpperBound(0) Then
                                ReDim Preserve Condsideration_array_ID(Condsideration_array_ID.GetUpperBound(0) + Condsideration_array_redim)
                                ReDim Preserve Condsideration_array_RECMOD(Condsideration_array_ID.GetUpperBound(0) + Condsideration_array_redim)
                            End If
                            Condsideration_array_ID(Consideration_cnt) = input_fields(fdef_first_enum.field_ID)
                            Condsideration_array_RECMOD(Consideration_cnt) = input_fields(fdef_first_enum.field_Recmod)
                        End If
                    Loop
                    inputFile.Close()
                End If

            Next
            If active_Synchronize_dataGridView_Display_Stats Then                                   '   ' display results
                Synchronize_dataGridView_Display_Stats_gridviewCells(0) = dataDrive_Prime_DataFile_Paths(i).Substring(0, 2)  '   ' drive Letter
                Synchronize_dataGridView_Display_Stats_gridviewCells(1) = numRecordsAdded.ToString           '   ' num records added
                Synchronize_dataGridView_Display_Stats_gridviewCells(2) = failed_writes.ToString             '   ' num failed record adds
                Synchronize_dataGridView_Display_Stats.Rows.Add(Synchronize_dataGridView_Display_Stats_gridviewCells)
                application_doevents(doevents_true)
            End If
            If active_Synchronize_progressBar Then
                'Synchronize_progressBar.Value = i + 1
                'application_doevents()
                c_ctrl_invoke.decoderRing_Set(Synchronize_progressBar, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Value_ProgressBar, i + 1)
            End If
        Next

        If count_label_ok Then count_label.Text = "" : application_doevents(doevents_true)

        Discover_Drives(skip_init_control_file:=True)                                                                       ' reload main data viewer - might be more records than when started this function

        If active_Synchronize_progressBar Then                                                  ' display progressbar maximum to indicate 'done'
            Synchronize_progressBar.Value = Synchronize_progressBar.Maximum
            application_doevents(doevents_true)
        End If

        ' Sys_Export_Data_button.Enabled = True

        Return TotalNumRecordsAdded
    End Function


#End Region '                                                            Synchronize Data Files



#End Region '                                                                         Sys_Files


#End Region '                                                            tab_System


#Region "tab_Sample" '                                                  tab_Sample


    Private Sub New_Sample_button_Click(sender As Object, e As EventArgs) Handles New_Sample_button.Click
        newSample()
    End Sub

    Public Sub newSample_verify()
        If MessageBox.Show("New Sample will erase any information entered on" & vbNewLine _
                         & vbTab & "Sample, Specimen and VIE screens" & vbNewLine & vbNewLine _
                         & "Verify New Sample?", "Verify New Sample", MessageBoxButtons.YesNo,
                         MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1) = System.Windows.Forms.DialogResult.No Then
            ' NO: do nothing
        Else
            ' YES:
            newSample()
        End If
    End Sub
    Private Sub newSample()
        New_Sample_button.Enabled = False

        keyboard_drain(KeyCode_last)

        ' clear_Replicates()
        ' clear_Specimen()
        clear_Sample()
        Specimen_cnt = 0 : Specimen_cnt_label.Text = Specimen_cnt.ToString
        main__tabcontrol.SelectedIndex = tab_index_enum.e_Specimen
        Specimen_groupbox.Visible = False
        fctrl(field_tab_Specimen_DefaultFocus_indx).Ctrl.Focus()
        main__tabcontrol.SelectedIndex = tab_index_enum.e_VIE
        VIE_groupbox.Visible = False
        fctrl(field_tab_VIE_DefaultFocus_indx).Ctrl.Focus()
        main__tabcontrol.SelectedIndex = tab_index_enum.e_Sample
        fctrl(field_tab_Sample_DefaultFocus_indx).Ctrl.Focus()
        New_Sample_button.Enabled = True
        NFC_button.Visible = False
        Specimen_groupbox.Visible = True
        VIE_groupbox.Visible = True

        speciesCntZero()
        Specimen_cnt = 0 : Specimen_cnt_label.Text = "0"
        Tally_cnt = 0 : tally_cnt_label.Text = "0"
        chkFields()
    End Sub


    Dim NFC_button_active As Boolean = False
    Private Sub NFC_button_Click(sender As Object, e As EventArgs) Handles NFC_button.Click
        NFC_button_actions()
    End Sub

    Private Sub NFC_button_Add_NFC_to_Combo_If_Necess()
        Try
            Dim fctrl_species_combo_indx As Integer = Array.IndexOf(fctrl_tags, "field_Species")
            Dim NFC_code_indx As Integer = Array.IndexOf(fctrl(fctrl_species_combo_indx).Combo_codes, "NFC")
            Try
                If NFC_code_indx < 0 Then
                    Try
                        'Dim fctrl_specimen_notes_indx As Integer = Array.IndexOf(fctrl_tags, "field_Specimen_notes")
                        'fctrl(fctrl_specimen_notes_indx).ctl_RichTextBox.Text = "SPECIES=NFC " & fctrl(fctrl_specimen_notes_indx).ctl_RichTextBox.Text
                        'fctrl(fctrl_specimen_notes_indx).ctl_RichTextBox.Text = fctrl(fctrl_specimen_notes_indx).ctl_RichTextBox.Text.Trim
                        Dim last_element As Integer = fctrl(fctrl_species_combo_indx).ctl_ComboBox.Items.Count - 1
                        If last_element <= 0 Then
                            last_element = 1
                        End If
                        ' fctrl(fctrl_species_combo_indx).ctl_ComboBox.Items.Add("NFC (No Fish Caught)")
                        fctrl(fctrl_species_combo_indx).ctl_ComboBox_dasa.Items.Add("NFC (No Fish Caught)")
                        ReDim fctrl(fctrl_species_combo_indx).Combo_Items(last_element)
                        If IsNothing(fctrl(fctrl_species_combo_indx).Combo_Items(0)) Then
                            fctrl(fctrl_species_combo_indx).Combo_Items(0) = ""
                        End If
                        fctrl(fctrl_species_combo_indx).Combo_Items(last_element) = "NFC (No Fish Caught)"
                        ReDim fctrl(fctrl_species_combo_indx).Combo_codes(last_element)
                        If IsNothing(fctrl(fctrl_species_combo_indx).Combo_codes(0)) Then
                            fctrl(fctrl_species_combo_indx).Combo_codes(0) = ""
                        End If
                        fctrl(fctrl_species_combo_indx).Combo_codes(last_element) = "NFC"
                        ReDim fctrl(fctrl_species_combo_indx).Combo_descrips(last_element)
                        If IsNothing(fctrl(fctrl_species_combo_indx).Combo_descrips(0)) Then
                            fctrl(fctrl_species_combo_indx).Combo_descrips(0) = ""
                        End If
                        fctrl(fctrl_species_combo_indx).Combo_descrips(last_element) = "No Fish Caught"
                        fctrl(fctrl_species_combo_indx).ctl_ComboBox.SelectedIndex = (last_element)
                    Catch ex2 As Exception
                    End Try
                Else
                    fctrl(fctrl_species_combo_indx).ctl_ComboBox.SelectedIndex = NFC_code_indx
                    fctrl(fctrl_species_combo_indx).ctl_ComboBox_dasa.SelectedIndex = NFC_code_indx
                End If
            Catch ex As Exception
                fctrl(fctrl_species_combo_indx).ctl_ComboBox.SelectedIndex = -1
                fctrl(fctrl_species_combo_indx).ctl_ComboBox_dasa.SelectedIndex = NFC_code_indx
            End Try
        Catch ex As Exception
        End Try
    End Sub

    Private Sub NFC_button_actions()
        NFC_button.Visible = False
        NFC_button_active = True
        keyboard_drain(KeyCode_last)
        NFC_get_current_values()
        NFC_zero_values()
        Dim fctrl_species_combo_indx As Integer = Array.IndexOf(fctrl_tags, "field_Species")
        Dim NFC_code_indx As Integer = Array.IndexOf(fctrl(fctrl_species_combo_indx).Combo_codes, "NFC")
        fctrl(fctrl_species_combo_indx).ctl_ComboBox_dasa.SelectedIndex = NFC_code_indx
        Save_Button_actions()
        NFC_restore_values()
        NFC_button_active = False
    End Sub


    Sub NFC_set_button_visibility()
        Do

            If Specimen_cnt > 0 Then
                NFC_button.Visible = False
            ElseIf tab_indicator_ctrls(tab_index_enum.e_Sample).Visible = True Then
                NFC_button.Visible = False
            Else
                If Not IsNothing(NFC_fctrl_num) Then
                    For i = 0 To NFC_fctrl_num.GetUpperBound(0)
                        If fctrl(NFC_fctrl_num(i)).Ctrl.Text <> fctrl(NFC_fctrl_num(i)).NFC_first_text Then
                            NFC_button.Visible = False
                            Exit Do
                        End If
                    Next
                End If
                NFC_button.Visible = True
            End If
        Loop While False
    End Sub


    Sub NFC_get_current_values()
        If Not IsNothing(NFC_fctrl_num) Then
            For i As Integer = 0 To NFC_fctrl_num.GetUpperBound(0)
                fctrl(NFC_fctrl_num(i)).NFC_first_Combo_is_type = False
                fctrl(NFC_fctrl_num(i)).NFC_first_Combo_dasa_is_type = False
                fctrl(NFC_fctrl_num(i)).NFC_first_text = fctrl(NFC_fctrl_num(i)).Ctrl.Text

                If fctrl(NFC_fctrl_num(i)).Sticky Then
                    Dim z = 3
                End If

                If fctrl(NFC_fctrl_num(i)).CtrlType = sys_ctrl_types_enum.e_ComboBox Then
                    fctrl(NFC_fctrl_num(i)).NFC_first_Combo_index = fctrl(NFC_fctrl_num(i)).ctl_ComboBox.SelectedIndex
                ElseIf fctrl(NFC_fctrl_num(i)).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox Then
                    fctrl(NFC_fctrl_num(i)).NFC_first_Combo_index = fctrl(NFC_fctrl_num(i)).ctl_ComboBox_dasa.SelectedIndex
                End If
            Next
        End If
    End Sub

    Sub NFC_restore_values()
        If Not IsNothing(NFC_fctrl_num) Then
            For i As Integer = 0 To NFC_fctrl_num.GetUpperBound(0)
                If fctrl(NFC_fctrl_num(i)).Sticky Then
                    Dim z = 3
                End If
                fctrl(NFC_fctrl_num(i)).Ctrl.Text = fctrl(NFC_fctrl_num(i)).NFC_first_text
                If fctrl(NFC_fctrl_num(i)).CtrlType = sys_ctrl_types_enum.e_ComboBox Then
                    fctrl(NFC_fctrl_num(i)).ctl_ComboBox.SelectedIndex = fctrl(NFC_fctrl_num(i)).NFC_first_Combo_index
                    Continue For
                ElseIf fctrl(NFC_fctrl_num(i)).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox Then
                    fctrl(NFC_fctrl_num(i)).ctl_ComboBox_dasa.SelectedIndex = fctrl(NFC_fctrl_num(i)).NFC_first_Combo_index
                    Continue For
                End If
            Next
        End If
    End Sub

    Sub NFC_zero_values()
        If Not IsNothing(NFC_fctrl_num) Then
            For i As Integer = 0 To NFC_fctrl_num.GetUpperBound(0)
                fctrl(NFC_fctrl_num(i)).Ctrl.Text = ""
                If fctrl(NFC_fctrl_num(i)).CtrlType = sys_ctrl_types_enum.e_ComboBox Then
                    fctrl(NFC_fctrl_num(i)).ctl_ComboBox.SelectedIndex = 0
                ElseIf fctrl(NFC_fctrl_num(i)).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox Then
                    fctrl(NFC_fctrl_num(i)).ctl_ComboBox_dasa.SelectedIndex = 0
                End If
            Next
        End If
    End Sub



#Region "Comments Box - display num chars"

    ' show number of characters used in Comments box
    Private Sub Sample_Notes_richTextBox_TextChanged(sender As System.Object, e As System.EventArgs) Handles s_Sample_Notes_richTextBox.TextChanged
        s_Sample_Notes_label.Text = "Sample Notes (" & s_Sample_Notes_richTextBox.Text.Length.ToString & " of 255 characters)"
    End Sub

#End Region '                                              Sample Comments Box


#End Region '                                                            tab_Sample


#Region "tab_Specimen" '                                                tab_Specimen


#Region "tab_Specimen - Buttons - Save, Edit_Last, Cancel_Edit_Last, Clear"

    ' &&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&
    '                                                                   tab_Specimen - Buttons - Save, Edit_Last, Cancel_Edit_Last, Clear
    ' &&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&&


    Private Sub AutoSave_handler(sender As Object, e As EventArgs)
        AutoSave = AutoSave_ON_radiobutton_ctrl.Checked
        If AutoSave Then
            AutoSave_panel_ctrl.BackColor = System.Drawing.Color.Cyan
            AutoSave_panel_ctrl.BorderStyle = BorderStyle.FixedSingle
        Else
            AutoSave_panel_ctrl.BackColor = System.Drawing.SystemColors.Control
            AutoSave_panel_ctrl.BorderStyle = BorderStyle.None
        End If
    End Sub

    Private Sub AutoSave_Click(sender As Object, e As EventArgs)

        AutoSave = Not (AutoSave)

        If AutoSave Then
            AutoSave_OFF_radiobutton_ctrl.Checked = False
            AutoSave_ON_radiobutton_ctrl.Checked = True
        Else
            AutoSave_ON_radiobutton_ctrl.Checked = False
            AutoSave_OFF_radiobutton_ctrl.Checked = True
        End If
    End Sub




    Private Sub Clear_Tag_button_Click(sender As Object, e As EventArgs) Handles Clear_Tag_button.Click
        Clear_Tag_button_actions()
    End Sub
    Private Sub Clear_Tag_button_actions()
        Clear_DUP_active = False
        Clear_Tag_button.Text = "Clear Tag"
        o_FishTag_textbox.Text = ""
        tagHistory_dataGridView.Visible = False
        CommonTailored_Clear_Tag()
        fctrl(field_tab_Specimen_DefaultFocus_indx).Ctrl.Focus()
        'SelectNextControl(ActiveControl, True, True, True, True) : ActiveControl.Focus() ': Application_DoEvents() '  tab forward
    End Sub



    Private Sub New_Specimen_button_Click(sender As Object, e As EventArgs) Handles New_Specimen_button.Click
        New_Specimen_button.Enabled = False
        newSpecimen()
        New_Specimen_button.Enabled = True
    End Sub

    Public Sub newSpecimen_verify()
        If MessageBox.Show("New Specimen will erase any information entered on" & vbNewLine _
                         & vbTab & "Specimen and VIE screens" & vbNewLine & vbNewLine _
                         & "Verify New Specimen?", "Verify New Specimen", MessageBoxButtons.YesNo,
                         MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1) = System.Windows.Forms.DialogResult.No Then
            ' NO: do nothing
        Else
            ' YES:
            newSpecimen()
        End If
    End Sub


    Private Sub newSpecimen()
        New_Specimen_button.Enabled = False

        keyboard_drain(KeyCode_last)

        If Save_Button_Verify Then
            Save_Button_Verify = False
            Save_button_change_text_back_to_Save()
        End If

        ' clear_Replicates()
        clear_Specimen()

        main__tabcontrol.SelectedIndex = tab_index_enum.e_VIE
        VIE_groupbox.Visible = False
        fctrl(field_tab_VIE_DefaultFocus_indx).Ctrl.Focus()
        main__tabcontrol.SelectedIndex = tab_index_enum.e_Specimen
        fctrl(field_tab_Specimen_DefaultFocus_indx).Ctrl.Focus()
        New_Specimen_button.Enabled = True
        VIE_groupbox.Visible = True

    End Sub


    'Batch Cancel
    Dim Batch_Cnt_Save As Boolean = False
    Dim Batch_Cnt As Integer = 0
    Dim batch_num As Integer = 0
    Private Sub Batch_Cnt_button_Click(sender As Object, e As EventArgs) Handles Batch_Cnt_button.Click
        If Batch_Cnt_Save = False Then Exit Sub
        Batch_Cnt_Done()
    End Sub

    Sub Batch_Cnt_Start()
        Batch_Cnt_Save = True
        Batch_Cnt = CInt(Batch_Cnt_textbox.Text)
        Batch_Cnt_button.FlatStyle = FlatStyle.Standard
        Batch_Cnt_button.Text = "Cancel Batch " & Batch_Cnt.ToString
        Batch_Cnt_button.TextAlign = ContentAlignment.MiddleCenter
    End Sub

    Sub Batch_Cnt_Done()
        Batch_Cnt_button.FlatStyle = FlatStyle.Flat
        Batch_Cnt_button.Text = "Batch"
        Batch_Cnt_button.TextAlign = ContentAlignment.MiddleRight
        Batch_Cnt_textbox.Text = ""

        If Batch_Cnt_Save Then
            If tickerTape_dataGridView.Rows.Count >= 1 Then
                Try
                    tickerTape_dataGridView.Rows(tickerTape_dataGridView.Rows.Count - 1).Cells(0).Value = "Batch Count   " & batch_num.ToString
                Catch ex As Exception
                    '  Dim z = 3
                End Try
            End If
        End If

        Batch_Cnt_Save = False

    End Sub

    Private Sub Batch_Cnt_textbox_TextChanged(sender As Object, e As EventArgs) Handles Batch_Cnt_textbox.TextChanged
        Dim batch_start_ok As Boolean = True

        Batch_Cnt_textbox.Text = Batch_Cnt_textbox.Text.Replace("o", "0")
        Batch_Cnt_textbox.Text = Batch_Cnt_textbox.Text.Replace("O", "0")
        Batch_Cnt_textbox.Text = Batch_Cnt_textbox.Text.Replace("l", "1")
        Batch_Cnt_textbox.Text = Batch_Cnt_textbox.Text.Replace("L", "1")
        Batch_Cnt_textbox.Select(Batch_Cnt_textbox.Text.Length + 1, 1)

        If Batch_Cnt_textbox.Text.Trim.Length <= 0 Then
            batch_start_ok = False
        ElseIf IsNumeric(Batch_Cnt_textbox.Text) = False Then
            batch_start_ok = False
        ElseIf ((CInt(Batch_Cnt_textbox.Text) < 0) Or (CInt(Batch_Cnt_textbox.Text) > 999)) Then
            batch_start_ok = False
        End If

        If batch_start_ok Then
            Batch_Cnt_Start()
        Else
            Batch_Cnt_Done()
        End If
    End Sub



    ' pit history compare

    Dim pit_compare_for_Verified As String = "" 'Species,Total_length,Fork_length, seX, Weight

    Private Sub pit_compare(Optional verified_button_pressed As Boolean = False)

        ' get current input and compare to historical

        If verified_button_pressed Then pit_compare_for_Verified = ""

        Specimen_Stars_Problem_History_ON = False

        pit_compare_current = New pit_binary_compare_struc

        If pit_compare_history.a_2_species_str.Trim.Length > 0 Then
            If fctrl(pit_compare_fctrl_indices(pit_compare_field_names_enum.e_field_Species)).Ctrl.Text.Trim.Length > 0 Then
                pit_compare_current.a_2_species_str =
                    fctrl(pit_compare_fctrl_indices(pit_compare_field_names_enum.e_field_Species)).Ctrl.Text.Trim.Substring(0, 3)
                If pit_compare_current.a_2_species_str.Trim <> pit_compare_history.a_2_species_str.Trim Then
                    Specimen_Stars_Problem_History_ON = True
                    Specimen_Stars_Problem_History(pit_compare_fctrl_indices(pit_compare_field_names_enum.e_field_Species))
                    tagHistory_dataGridView.Rows(0).Cells(2).Style.BackColor = Color.Blue
                    tagHistory_dataGridView.Rows(0).Cells(2).Style.ForeColor = Color.White
                    If verified_button_pressed Then pit_compare_for_Verified += "S"
                End If
            End If
        End If

        ' Determine the number of days between the two dates.
        Dim days_diff As Long = DateDiff(DateInterval.Day, pit_compare_history.a_1_datetime, Now)
        Dim days_diff_hit As Boolean = (days_diff <= History_Tolerance_Days)

        Dim discrepancy As Boolean = False

        If pit_compare_history.a_3_tot_len_int16 <> -999 Then
            If IsNumeric(fctrl(pit_compare_fctrl_indices(pit_compare_field_names_enum.e_field_Total_Length)).Ctrl.Text.Trim) Then
                pit_compare_current.a_3_tot_len_int16 =
                        CShort(fctrl(pit_compare_fctrl_indices(pit_compare_field_names_enum.e_field_Total_Length)).Ctrl.Text.Trim)
                If History_Tolerance_Length_Shrink >= 0 Then
                    If (pit_compare_current.a_3_tot_len_int16 < (pit_compare_history.a_3_tot_len_int16 - History_Tolerance_Length_Shrink)) Then
                        discrepancy = True
                    End If
                ElseIf days_diff_hit Then
                    If History_Tolerance_Length_Grow >= 0 Then
                        If (pit_compare_current.a_3_tot_len_int16 > (pit_compare_history.a_3_tot_len_int16 + History_Tolerance_Length_Grow)) Then
                            discrepancy = True
                        End If
                    End If
                End If
                If discrepancy Then
                    Specimen_Stars_Problem_History_ON = True
                    Specimen_Stars_Problem_History(pit_compare_fctrl_indices(pit_compare_field_names_enum.e_field_Total_Length))
                    tagHistory_dataGridView.Rows(0).Cells(3).Style.BackColor = Color.Blue
                    tagHistory_dataGridView.Rows(0).Cells(3).Style.ForeColor = Color.White
                    If verified_button_pressed Then pit_compare_for_Verified += "T"
                End If
            End If
        End If

        If pit_compare_history.a_4_fork_len_int16 <> -999 Then
            If IsNumeric(fctrl(pit_compare_fctrl_indices(pit_compare_field_names_enum.e_field_Fork_Length)).Ctrl.Text.Trim) Then
                pit_compare_current.a_4_fork_len_int16 =
                        CShort(fctrl(pit_compare_fctrl_indices(pit_compare_field_names_enum.e_field_Fork_Length)).Ctrl.Text.Trim)
                discrepancy = False
                If History_Tolerance_Length_Shrink >= 0 Then
                    If pit_compare_current.a_4_fork_len_int16 < (pit_compare_history.a_4_fork_len_int16 - History_Tolerance_Length_Shrink) Then
                        discrepancy = True
                    End If
                ElseIf days_diff_hit Then
                    If History_Tolerance_Length_Grow >= 0 Then
                        If (pit_compare_current.a_4_fork_len_int16 > (pit_compare_history.a_4_fork_len_int16 + History_Tolerance_Length_Grow)) Then
                            discrepancy = True
                        End If
                    End If
                End If
                If discrepancy Then
                    Specimen_Stars_Problem_History_ON = True
                    Specimen_Stars_Problem_History(pit_compare_fctrl_indices(pit_compare_field_names_enum.e_field_Fork_Length))
                    tagHistory_dataGridView.Rows(0).Cells(4).Style.BackColor = Color.Blue
                    tagHistory_dataGridView.Rows(0).Cells(4).Style.ForeColor = Color.White
                    If verified_button_pressed Then pit_compare_for_Verified += "F"
                End If
            End If
            End If

        If days_diff_hit Then
            If pit_compare_history.a_5_weight_single <> -999 Then
                If IsNumeric(fctrl(pit_compare_fctrl_indices(pit_compare_field_names_enum.e_field_Weight)).Ctrl.Text.Trim) Then
                    pit_compare_current.a_5_weight_single =
                            CSng(fctrl(pit_compare_fctrl_indices(pit_compare_field_names_enum.e_field_Weight)).Ctrl.Text.Trim)
                    discrepancy = False
                    If History_Tolerance_Weight_Shrink >= 0 Then
                        If pit_compare_current.a_5_weight_single < (pit_compare_history.a_5_weight_single - History_Tolerance_Weight_Shrink) Then
                            discrepancy = True
                        End If
                    End If
                    If History_Tolerance_Weight_Grow >= 0 Then
                        If pit_compare_current.a_5_weight_single > (pit_compare_history.a_5_weight_single + History_Tolerance_Weight_Grow) Then
                            discrepancy = True
                        End If
                    End If
                    If discrepancy Then
                        Specimen_Stars_Problem_History_ON = True
                        Specimen_Stars_Problem_History(pit_compare_fctrl_indices(pit_compare_field_names_enum.e_field_Weight))
                        tagHistory_dataGridView.Rows(0).Cells(5).Style.BackColor = Color.Blue
                        tagHistory_dataGridView.Rows(0).Cells(5).Style.ForeColor = Color.White
                        If verified_button_pressed Then pit_compare_for_Verified += "W"
                    End If
                End If
            End If
        End If

        If pit_compare_history.a_6_sex_str.Trim.Length > 0 Then
            If fctrl(pit_compare_fctrl_indices(pit_compare_field_names_enum.e_field_Sex)).Ctrl.Text.Trim.Length > 0 Then
                pit_compare_current.a_6_sex_str =
                        fctrl(pit_compare_fctrl_indices(pit_compare_field_names_enum.e_field_Sex)).Ctrl.Text.Trim.Substring(0, 1)
                If pit_compare_current.a_6_sex_str.Trim <> pit_compare_history.a_6_sex_str.Trim Then
                    If (((pit_compare_current.a_6_sex_str.Trim.ToUpper = "F") Or (pit_compare_current.a_6_sex_str.Trim.ToUpper = "M")) And
                        ((pit_compare_history.a_6_sex_str.Trim.ToUpper = "F") Or (pit_compare_history.a_6_sex_str.Trim.ToUpper = "M"))) Then

                        Specimen_Stars_Problem_History_ON = True
                        Specimen_Stars_Problem_History(pit_compare_fctrl_indices(pit_compare_field_names_enum.e_field_Sex))
                        tagHistory_dataGridView.Rows(0).Cells(6).Style.BackColor = Color.Blue
                        tagHistory_dataGridView.Rows(0).Cells(6).Style.ForeColor = Color.White
                        If verified_button_pressed Then pit_compare_for_Verified += "X"

                    End If
                End If
            End If
        End If

        If Specimen_Stars_Problem_History_ON Then
            Save_button_text_Verify()
            Save_button.Enabled = True
        End If

    End Sub

    Private Sub pit_compare_restore()

        tagHistory_dataGridView.Visible = False
        For k As Integer = 2 To 6
            tagHistory_dataGridView.Rows(0).Cells(k).Style = tagHistory_dataGridView.DefaultCellStyle
        Next

        Specimen_Stars_Normal(pit_compare_fctrl_indices(pit_compare_field_names_enum.e_field_Species))
        Specimen_Stars_Normal(pit_compare_fctrl_indices(pit_compare_field_names_enum.e_field_Total_Length))
        Specimen_Stars_Normal(pit_compare_fctrl_indices(pit_compare_field_names_enum.e_field_Fork_Length))
        Specimen_Stars_Normal(pit_compare_fctrl_indices(pit_compare_field_names_enum.e_field_Weight))
        Specimen_Stars_Normal(pit_compare_fctrl_indices(pit_compare_field_names_enum.e_field_Sex))

        'Specimen_Stars_Normal_Save_Button()
    End Sub



    ' Save_button

    Private Sub Save_button_change_text_back_to_Save()
        Save_button.Text = "Save (F12)"
        Save_button.BackColor = SystemColors.Control
        Save_button.ForeColor = Color.FromArgb(0, 0, 170)
    End Sub

    Private Sub Save_button_change_text_back_to_SaveEdit()
        Save_button.Text = "Save Edit"
        Save_button.BackColor = BackColor_EditLast
        Save_button.ForeColor = Color.MediumBlue
        application_doevents()
    End Sub

    Private Sub Save_button_text_Verify()
        Save_button.Text = "Verify"
        Save_button.BackColor = TextColor_Label_Problem_History
        Save_button.ForeColor = Color.White
    End Sub

    Dim CommonTailored_Save_Button_actions_wait As Boolean = False
    Private Sub Save_button_Click(sender As System.Object, e As System.EventArgs) Handles Save_button.Click
        Save_Button_actions()
    End Sub
    Public saving_record As Boolean = False
    Public SaveDateTime As Date = Now
    Public Save_Button_Verify As Boolean = False
    Private Sub Save_Button_actions()
        If CommonTailored_Save_Button_actions_wait Then
            GoTo label_CommonTailored_Save_Button_actions_continue
        End If

        If (saving_record) Then
            Exit Sub
        End If

        saving_record = True


        'Dim replicate_num As Integer = CInt(input_controls(Array.IndexOf(fctrl_CtrlNames, "Replicate_textbox")).Text)


        Save_button.Enabled = False : application_doevents()

        keyboard_drain(KeyCode_last)

        ' wait for user stop pressing F12 key or shift, alt, ctrl

        'Dim key_hit As Boolean = True

        'Do
        '    key_hit = False
        '    For iwait As Integer = 0 To 1
        '        'Do While (GetKeyState(Keys.F12) = -127)
        '        '    key_hit = True
        '        '    System.Threading.Thread.Sleep(2)
        '        '    System.Threading.Thread.Yield()
        '        '    application_doevents()
        '        'Loop
        '        Do While (GetAsyncKeyState(Keys.F12) <> 0)
        '            key_hit = True
        '            System.Threading.Thread.Sleep(2)
        '            System.Threading.Thread.Yield()
        '            application_doevents()
        '        Loop
        '        Do While (My.Computer.Keyboard.AltKeyDown _
        '               Or My.Computer.Keyboard.CtrlKeyDown _
        '               Or My.Computer.Keyboard.ShiftKeyDown)
        '            key_hit = True
        '            System.Threading.Thread.Sleep(2)
        '            application_doevents()
        '        Loop
        '        System.Threading.Thread.Sleep(2)
        '    Next
        'Loop While key_hit


        '=====================================================================================================================
        ' check tag history for discrepancies with latest entry

        If Not (edit_active) Then

            If Save_Button_Verify Then
                Save_Button_Verify = False
                pit_compare(verified_button_pressed:=True) ' get current input and compare to historical
                Verified_textbox.Text = pit_compare_for_Verified
                ' fillin verify
                pit_compare_restore()
                Save_button_change_text_back_to_Save()
            End If

            If tagHistory_dataGridView.Visible Then

                Specimen_Stars_Problem_History_ON = False

                pit_compare() ' get current input and compare to historical

                If Specimen_Stars_Problem_History_ON Then
                    Save_Button_Verify = True
                    saving_record = False
                    Save_button.Enabled = True
                    Save_button_text_Verify()
                    application_doevents()
                    playSound(occasion_enum.e_Tag_History_at_Odds)
                    Exit Sub
                End If
            End If

        End If

        ' passed check tag history for discrepancies with latest entry
        '=====================================================================================================================

        SaveDateTime = Now
        tagHistory_dataGridView.Visible = False

        Try
            CommonTailored_Save_Button_actions(SaveDateTime)
        Catch ex As Exception
        End Try

        If CommonTailored_Save_Button_actions_wait Then Exit Sub

label_CommonTailored_Save_Button_actions_continue:
        CommonTailored_Save_Button_actions_wait = False

        Try
            PitTag_Add_To_Trip()
        Catch ex As Exception
        End Try

        '                                                                               'get fields from gui
        gui_fields_get_from_fctrl(field_values_going_to_OutputFile)


        '                                                                               ' RecMod
        If delete_active Then
            ' field_values_going_to_OutputFile(fdef_first_enum.field_Recmod) = SaveDateTime.ToString("yyyyMMdd_HHmmss") & recmod_DELETE_str
            field_values_going_to_OutputFile(fdef_first_enum.field_Recmod) = Create_RecMod_str(trueDELETE_falseEDIT:=True, CreateDateTime:=SaveDateTime)
        ElseIf edit_active Then
            ' field_values_going_to_OutputFile(fdef_first_enum.field_Recmod) = SaveDateTime.ToString("yyyyMMdd_HHmmss") & recmod_EDIT_str
            field_values_going_to_OutputFile(fdef_ord2(fdef_first_enum.field_Recmod)) = Create_RecMod_str(trueDELETE_falseEDIT:=False, CreateDateTime:=SaveDateTime)
        Else
            ' ??? *** geb *** ???
            If Not (IsNothing(field_values_going_to_OutputFile)) Then If field_values_going_to_OutputFile.Length > fdef_first_enum.field_Recmod Then field_values_going_to_OutputFile(fdef_first_enum.field_Recmod) = ""
        End If


        Dim play_save_sound As Boolean = False

        Review_dataGridView.SuspendLayout()
        ' c_dasa_DataGridView.dasa_DataGridView_AutoSizing(Review_DataGridView, true_Enable_Normal__false_Disable_Faster:=False)

        Review_DataView = Review_DataTable_placeholder.DefaultView

        '                                                                               ' ID --- ID_20130320_180122.3376_28d6114a  length=32  
        If delete_active Or edit_active Then
            field_values_going_to_OutputFile(fdef_first_enum.field_ID) = field_values_from_ReviewGrid(fdef_first_enum.field_ID)
            Review_grid_add_row(field_values_going_to_OutputFile)                                ' add fields to grid
            play_save_sound = SaveRecord(field_values_going_to_OutputFile)                       ' write to file
            If delete_active Then
                Specimen_cnt -= 1 : Specimen_cnt_label.Text = Specimen_cnt.ToString
            End If
        Else
            If Batch_Cnt_Save = False Then
                If Not (IsNothing(field_values_going_to_OutputFile)) Then field_values_going_to_OutputFile(fdef_first_enum.field_ID) = Create_Record_ID(CreateDateTime:=SaveDateTime)
                Review_grid_add_row(field_values_going_to_OutputFile)                            ' add fields to grid
                play_save_sound = SaveRecord(field_values_going_to_OutputFile)                   ' write to file
                Specimen_cnt += 1 : Specimen_cnt_label.Text = Specimen_cnt.ToString
                speciesCntAdd()
            Else

                Dim batch_time As Date = Now
                'Dim batch_num As Integer = Batch_Cnt
                batch_num = 0
                For i = (Batch_Cnt - 1) To 0 Step -1
                    Specimen_cnt += 1 : Specimen_cnt_label.Text = Specimen_cnt.ToString
                    speciesCntAdd()

                    'Batch_Cnt_button.Text = "Batch Cancel " & i.ToString : application_doevents(doevents_true)
                    c_ctrl_invoke.decoderRing_Set(Batch_Cnt_button, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Text, "Batch Cancel " & i.ToString)

                    If Not (IsNothing(field_values_going_to_OutputFile)) Then
                        'field_values_going_to_OutputFile(fdef_ord2(fdef_first_enum.field_ID)) = Create_Record_ID(CreateDateTime:=batch_time, Batch_Sequence_Number:=batch_num)
                        field_values_going_to_OutputFile(fdef_first_enum.field_ID) = Create_Record_ID(CreateDateTime:=batch_time, Batch_Sequence_Number:=batch_num)
                    End If
                    batch_num += 1
                    Review_grid_add_row(field_values_going_to_OutputFile)                        ' add fields to grid
                    play_save_sound = SaveRecord(field_values_going_to_OutputFile)               ' write to file
                    If Batch_Cnt_Save = False Then Exit For
                Next
                Batch_Cnt_Done()

            End If

        End If

        Review_DataView = Review_DataTable.DefaultView
        ReviewDataViewGrid_Filter()
        ReviewDataViewGrid_Number()
        Review_dataGridView.ResumeLayout()
        ' c_dasa_DataGridView.dasa_DataGridView_AutoSizing(Review_DataGridView, true_Enable_Normal__false_Disable_Faster:=False)


        'clear()                                                                        ' clear input gui fields
        'clear_Replicates()

        If AutoSave = False Then
            newSpecimen()
        Else
            Clear_Tag_button_actions()
        End If

        '                                                                               ' delete_active Or edit_active - extra steps
        If delete_active Or edit_active Then

            play_save_sound = False                                                     ' the save sound is intended for new record saves as a cue to go on to next specimen

            '                                                                           ' change button text, colors, and visibility
            Save_button_change_text_back_to_Save()
            Edit_Last_button.BackColor = System.Drawing.SystemColors.Control
            Edit_Last_button.Enabled = True
            Cancel_Edit_Last_button.Visible = False
            New_Specimen_button.Visible = True
            New_Sample_button.Visible = True
            NFC_button.Visible = True
            Batch_Cnt_button.Visible = True
            Batch_Cnt_textbox.Visible = True


            '                                                                           ' restore previous gui user input text
            Array.Clear(field_values_from_ReviewGrid, 0, field_values_from_ReviewGrid.Count)
            gui_fields_restore()
            Array.Clear(field_values_from_GUI_tmp_buffer, 0, field_values_from_GUI_tmp_buffer.Count)

            '                                                                           ' turn off deleting/editing flags
            delete_active = False

            edit_active = False
            editing_deleted_record = False

            If editing_from_review_tab Then                                             ' if editing from review tab - return to review tab
                editing_from_review_tab = False
                Me.main__tabcontrol.SelectedIndex = tab_index_enum.e_Review
            End If
        End If

        Edit_Last_button.Visible = True                                                 ' activate Edit_Last button - field_values_LastSaved() have data

        main__tabcontrol.SelectedIndex = tab_index_enum.e_Specimen '2

        'Try
        '    fctrl(Species_combobox_INDEX).Ctrl.Focus()
        'Catch ex As Exception
        'End Try

        '  My.Computer.Audio.PlaySystemSound(Media.SystemSounds.Asterisk)


        Clear_Tag_button.Text = "Clear Tag"

        last_tag_saved = last_tag

        If play_save_sound Then playSound(occasion_enum.e_Save_Record_OK)

        saving_record = False

        ' replicate_num += 1
        ' input_controls(Array.IndexOf(fctrl_CtrlNames, "Replicate_textbox")).Text = replicate_num.ToString


        chkFields()                                                                     ' reset indicator fields and display bounds based on current field

        If Save_Button_Verify Then
            pit_compare() : application_doevents()
            Save_button_text_Verify() : application_doevents()
        End If

    End Sub



    ' Edit_Last_button

    Private Sub Edit_Last_button_Click(sender As System.Object, e As System.EventArgs) Handles Edit_Last_button.Click
        Edit_Last_button_Click_statements()
    End Sub
    ' Edit_Last_statements
    Private Sub Edit_Last_button_Click_statements(Optional ByVal gridview_rowNum As Integer = -1)

        If gridview_rowNum < 0 Then If IsNothing(field_values_LastSaved) Then Exit Sub '    ' nothing to edit - EXIT

        If Review_dataGridView.Rows.Count <= 0 Then Exit Sub '                              ' nothing to edit - EXIT

        '                                                                                   ' set edit flag and change button colors
        edit_active = True

        Edit_Last_button.Enabled = False
        Edit_Last_button.BackColor = BackColor_EditLast

        Cancel_Edit_Last_button.Enabled = True
        Cancel_Edit_Last_button.Visible = True

        Save_button_change_text_back_to_SaveEdit()

        New_Specimen_button.Visible = False
        New_Sample_button.Visible = False
        NFC_button.Visible = False

        Batch_Cnt_button.Visible = False
        Batch_Cnt_textbox.Visible = False

        application_doevents()

        gui_fields_save_temp()                                                              ' save current gui user input (if any)

        If gridview_rowNum >= 0 Then
            If Review_dataGridView.Rows(gridview_rowNum).Cells(gridviewCell_RECMOD).Value.ToString.IndexOf(recmod_DELETE_str) >= 0 Then   '   ' set editing_deleted_record flag
                editing_deleted_record = True
            Else
                editing_deleted_record = False
            End If

            Review_grid_get_row(field_values_from_ReviewGrid, gridview_rowNum:=gridview_rowNum)                                                  '   ' read values to be edited
            gui_fields_put_to_fctrl_Screen(field_values_from_ReviewGrid)                                                                   '   ' display values to be edited
        Else
            ReDim field_values_from_ReviewGrid(field_values_LastSaved.GetUpperBound(0))
            Array.Copy(field_values_LastSaved, field_values_from_ReviewGrid, field_values_LastSaved.Length)    '   ' restore field_values_from_ReviewGrid from field_values_LastSaved
            gui_fields_put_to_fctrl_Screen(field_values_LastSaved)                                                             '   ' display last saved values
        End If

        If Save_Button_Verify Then
            pit_compare_restore()
            Save_button_change_text_back_to_SaveEdit()
        End If

        chkFields()      '   ' reset indicator fields and display bounds based on current field


    End Sub

    ' Cancel_Edit_Last_button
    Private Sub Cancel_Edit_Last_button_Click(sender As System.Object, e As System.EventArgs) Handles Cancel_Edit_Last_button.Click
        Cancel_Edit_Last_button.Enabled = False

        '                                                                               ' restore Save button text and color
        Save_button_change_text_back_to_Save()
        Save_button.Enabled = False

        New_Specimen_button.Visible = True
        New_Sample_button.Visible = True
        NFC_button.Visible = True

        Batch_Cnt_button.Visible = True
        Batch_Cnt_textbox.Visible = True

        Edit_Last_button.BackColor = System.Drawing.SystemColors.Control
        Edit_Last_button.Enabled = True
        If Not (IsNothing(field_values_LastSaved)) Then
            If field_values_LastSaved.Length > 0 Then
                Edit_Last_button.Visible = True
            End If
        End If

        '                                                                               ' restore field_values_from_ReviewGrid from field_values_LastSaved
        Array.Clear(field_values_from_ReviewGrid, 0, field_values_from_ReviewGrid.Count)
        gui_fields_restore()
        Array.Clear(field_values_from_GUI_tmp_buffer, 0, field_values_from_GUI_tmp_buffer.Count)

        Cancel_Edit_Last_button.Visible = False
        Cancel_Edit_Last_button.Enabled = True
        edit_active = False


        chkFields()                                                                     ' reset indicator fields and display bounds based on current field

        editing_deleted_record = False

        If editing_from_review_tab Then
            editing_from_review_tab = False
            Me.main__tabcontrol.SelectedIndex = tab_index_enum.e_Review                 ' if editing from review tab - return to review tab
        End If

        If Save_Button_Verify Then
            pit_compare()
            Save_button_text_Verify()
        End If

    End Sub

    ' Clear_button
    Private Sub Clear_button_Click(sender As System.Object, e As System.EventArgs) Handles Clear_button.Click
        Clear_button.Enabled = False
        clear()
    End Sub


#End Region '                 tab_Specimen - Buttons - Save, Edit_Last, Cancel_Edit_Last, Clear


#Region "tab_Specimen - Special Fields: Comments" '                                 tab_Specimen - Special Fields:  Comments


#Region "Comments Box - display num chars"  '                                            Comments Box


    ' show number of characters used in Comments box
    Private Sub Specimen_Notes_richTextBox_TextChanged(sender As System.Object, e As System.EventArgs) Handles o_Specimen_Notes_richTextBox.TextChanged
        o_Specimen_Notes_label.Text = "Specimen Notes (" & o_Specimen_Notes_richTextBox.Text.Length.ToString & " of 255 characters)"
    End Sub

#End Region '                                                       Comments Box



#End Region '                                           tab_Specimen - Special Fields:  Comments


#Region "tab_Specimen - New Tag Handler" '                                          tab_Specimen - New Tag Handler

    Dim Clear_DUP_active As Boolean = False
    Dim Clear_DUP_active_last As Boolean = False

    Dim FishTag_textbox_TextChanged_GotPitTag As Boolean = False
    Dim FishTag_textbox_TextChanged_found_Tag_History As Boolean = False

    ' display length of Fish Tag string
    Private Sub FishTag_textbox_TextChanged(sender As Object, e As EventArgs) Handles o_FishTag_textbox.TextChanged

        FishTag_textbox_TextChanged_GotPitTag = False

        FishTag_textbox_TextChanged_found_Tag_History = False

        o_FishTag_label.Text = "TAG" & vbCr & "{" & o_FishTag_textbox.Text.Length.ToString & "}"

        Clear_DUP_active_last = Clear_DUP_active

        Clear_DUP_active = False

        If o_FishTag_textbox.Text.Trim.Length = 14 Then

            FishTag_textbox_TextChanged_GotPitTag = True

            last_tag = o_FishTag_textbox.Text.Trim

            If tagHistory_ON Then
                FishTag_textbox_TextChanged_found_Tag_History = PitTag_Lookup(o_FishTag_textbox.Text.Trim)
                application_doevents()
            Else
                tagHistory_dataGridView.Visible = False
            End If

            If last_tag = last_tag_saved Then
                If edit_active = False Then
                    Clear_DUP_active = True
                    Clear_Tag_button.Text = "Clear DUP"
                    application_doevents()
                    playSound(occasion_enum.e_Tag_Duplicate)
                    last_tag_dateTime_Accept_sound = Now
                End If

            ElseIf FishTag_textbox_TextChanged_found_Tag_History Then
                If edit_active = False Then
                    CommonTailored_PitTagHistory_Hit(Ytrue_Nfalse:=True)
                    playSound(occasion_enum.e_Tag_History_Found)
                    last_tag_dateTime_Accept_sound = Now
                    If AutoSave Then Save_Button_actions()
                End If
            Else
                If edit_active = False Then
                    CommonTailored_PitTagHistory_Hit(Ytrue_Nfalse:=False)
                    playSound(occasion_enum.e_FishTag_Accepted)
                    last_tag_dateTime_Accept_sound = Now
                    If AutoSave Then Save_Button_actions()
                End If
            End If

            CommonTailored_New_Tag()

        Else
            tagHistory_dataGridView.Visible = False
            'If GetKeyboardState_AnyKeyIsCurrentlyPressed() Then
            '    If o_FishTag_textbox.Text.Trim.Length = 0 Then
            '        fctrl(FishTag_fctrl_indx).Required_tmp = False
            '    Else
            '        fctrl(FishTag_fctrl_indx).Required_tmp = True
            '    End If
            '    chk_field(FishTag_fctrl_indx)
            'End If
        End If

        If Clear_DUP_active_last <> Clear_DUP_active Then
            If Not (Clear_DUP_active) Then
                Clear_Tag_button.Text = "Clear Tag"
            End If
        End If

    End Sub


    Public TagScan_AlternateTextbox As TextBox = Nothing
    Public TagScan_AlternateTextbox_redirect As Boolean = False
    Public TagScan_AlternateTextbox_redirect_was_ever_activated As Boolean = False


    Dim last_tag_saved As String = ""
    Dim last_tag As String = ""
    Dim last_tag_dateTime As Date = Nothing
    Dim last_tag_dateTime_Accept_sound As Date = Nothing
    Dim last_tag_dateTime_Reject_sound As Date = Nothing
    Dim last_tag_dateTime_Duplicate_sound As Date = Nothing


    ' New Tag Read Event Handler
    Delegate Sub SetTextCallback(ByVal [FishTag_hit] As Boolean,
                                 ByVal [FishTag_str] As String,
                                 ByVal [FishTag_datetime] As Date,
                                 ByVal [FishTag_readerID] As String,
                                 ByVal [FishTag_lat] As String,
                                 ByVal [FishTag_lon] As String,
                                 ByVal [FishTag_FullTextRec] As String,
                                 ByVal [sys_datetime] As Date) 'Added to prevent threading errors during receiving of data


    Private Sub newFishTag(ByVal [FishTag_hit] As Boolean,
                           ByVal [FishTag_str] As String,
                           ByVal [FishTag_datetime] As Date,
                           ByVal [FishTag_readerID] As String,
                           ByVal [FishTag_lat] As String,
                           ByVal [FishTag_lon] As String,
                           ByVal [FishTag_FullTextRec] As String,
                           ByVal [sys_datetime] As Date) Handles dasa_FishTagReader.NewFishTag

        If Me.InvokeRequired Then
            Dim newfishtag_x As New SetTextCallback(AddressOf newFishTag)
            Me.Invoke(newfishtag_x, New Object() {(FishTag_hit),
                                                  (FishTag_str),
                                                  (FishTag_datetime),
                                                  (FishTag_readerID),
                                                  (FishTag_lat),
                                                  (FishTag_lon),
                                                  (FishTag_FullTextRec),
                                                  (sys_datetime)})
        Else

            'Dim a As String = ""
            'a += "[FishTag_hit] ->" & [FishTag_hit].ToString
            'a += "<- [FishTag_str] ->" & [FishTag_str].ToString
            'a += "<- [FishTag_datetime] ->" & [FishTag_datetime].ToString
            'a += "<- [FishTag_readerID] ->" & [FishTag_readerID].ToString
            'a += "<- [FishTag_lat] ->" & [FishTag_lat].ToString
            'a += "<- [FishTag_lon] ->" & [FishTag_lon].ToString
            'a += "<- [FishTag_FullTextRec] ->" & [FishTag_FullTextRec].ToString & "<-"
            'Me.ListBox2.Items.Add(a)
            'Me.FishTag_label.Text = com_port_withevents.serialPort_A_ReceivedStrAccumulator.Length.ToString


            Dim play_sound_accept As Boolean = False
            Dim play_sound_reject As Boolean = False
            Dim play_sound_duplicate As Boolean = False

            Dim ok_for_new_fish_tag As Boolean = False

            If FishTag_hit Then

                If Sys_Ports_View_Tags_ON Then
                    Sys_Ports_TagList_listbox.Items.Add([FishTag_str].Trim)
                    Sys_Ports_TagList_listbox.TopIndex = Sys_Ports_TagList_listbox.Items.Count - 1
                    Sys_Ports_TagList_cnt_label.Text = Sys_Ports_TagList_listbox.Items.Count.ToString
                    FishTag_hit = False

                    If tagHistory_ON Then
                        If PitTag_Lookup([FishTag_str].Trim) Then
                            playSound(occasion_enum.e_Tag_History_Found)
                        Else
                            tagHistory_dataGridView.Visible = False
                            playSound(occasion_enum.e_FishTag_Accepted) '                                           Accept scan sound
                        End If
                        last_tag_dateTime_Accept_sound = Now
                    Else
                        tagHistory_dataGridView.Visible = False
                        playSound(occasion_enum.e_FishTag_Accepted) '                                           Accept scan sound
                        last_tag_dateTime_Accept_sound = Now
                    End If

                    dasa_FishTagReader.CallerDealingWithRaisedEvent_busy = False
                    Exit Sub
                End If


                If TagScan_AlternateTextbox_redirect = False Then

                    If ((o_FishTag_textbox.Text.Trim.Length <= 0) And (Batch_Cnt_Save = False)) Then '                                                              ' ready for next tag

                        If TagScan_AlternateTextbox_redirect_was_ever_activated = True Then
                            If IsNothing(TagScan_AlternateTextbox) Then
                                ok_for_new_fish_tag = True
                                TagScan_AlternateTextbox_redirect_was_ever_activated = False
                            ElseIf IsNothing(TagScan_AlternateTextbox.Text) Then
                                ok_for_new_fish_tag = True
                                TagScan_AlternateTextbox_redirect_was_ever_activated = False
                                'ElseIf (TagScan_AlternateTextbox.Text.IndexOf([FishTag_str].Trim) < 0) Then
                                '    ok_for_new_fish_tag = True
                            ElseIf (o_FishTag_textbox.Text.Trim.Length <= 0) Then
                                ok_for_new_fish_tag = True
                            End If
                        Else
                            ok_for_new_fish_tag = True
                        End If

                        If ok_for_new_fish_tag Then

                            'If (([FishTag_str].Trim = last_tag) Or ([FishTag_str].Trim = last_tag_saved)) Then
                            If ([FishTag_str].Trim = last_tag_saved) Then
                                o_FishTag_textbox.Text = [FishTag_str].Trim
                                play_sound_reject = True
                            Else
                                o_FishTag_textbox.Text = [FishTag_str].Trim

                                FishTagReaderTime_textbox.Text = [FishTag_datetime].ToString("M/d/yyyy HH:mm:ss")

                                FishTagSystemTime_textbox.Text = [sys_datetime].ToString("M/d/yyyy HH:mm:ss.ff")

                                If [FishTag_lat].Length > 0 Then
                                    FishTagLat_textbox.Text = [FishTag_lat]
                                End If

                                If [FishTag_lon].Length > 0 Then
                                    FishTagLon_textbox.Text = [FishTag_lon]
                                End If

                                If [FishTag_readerID].Length > 0 Then
                                    If Not (IsNothing(field_FishTag_Reader_Num_fctrl_textbox)) Then
                                        field_FishTag_Reader_Num_fctrl_textbox.Text = [FishTag_readerID]
                                    End If
                                End If

                                application_doevents()

                                last_tag = [FishTag_str].Trim
                            End If

                        Else
                            play_sound_reject = True
                        End If
                    Else
                        play_sound_reject = True
                    End If

                Else
                    TagScan_AlternateTextbox_redirect_was_ever_activated = True
                    If Not IsNothing(TagScan_AlternateTextbox.Text) Then
                        If False Then ' ((o_FishTag_textbox.Text.Trim.Length > 0) And
                            '  (o_FishTag_textbox.Text.Trim = [FishTag_str].Trim)) Then
                            play_sound_duplicate = True
                        Else
                            If TagScan_AlternateTextbox.Text.IndexOf(".") >= 0 Then
                                play_sound_reject = True
                            Else
                                TagScan_AlternateTextbox.Text = (TagScan_AlternateTextbox.Text.Trim & " " & [FishTag_str].Trim).Trim
                                play_sound_accept = True
                            End If
                        End If
                    End If
                End If

            Else
                ' Orange box sends a lot of stuff that is not a Tag - so will need to filter if turn back on here.
                ' play_sound_reject = True
            End If


            If play_sound_accept Then
                playSound(occasion_enum.e_FishTag_Accepted) '                                           Accept scan sound
                last_tag_dateTime_Accept_sound = Now
            ElseIf play_sound_duplicate Then
                playSound(occasion_enum.e_Tag_Duplicate) '                                              Duplicate Warning scan sound
                last_tag_dateTime_Accept_sound = Now
            ElseIf play_sound_reject Then
                If (Now - last_tag_dateTime).TotalMilliseconds > 250 Then
                    If ((Now - last_tag_dateTime_Accept_sound).TotalMilliseconds > Tag_Ignored_milliseconds_delay_sound) Then
                        If ((Now - last_tag_dateTime_Reject_sound).TotalMilliseconds > Tag_Ignored_milliseconds_delay_sound) Then
                            If ([FishTag_str].Trim = last_tag) Or ([FishTag_str].Trim = last_tag_saved) Then
                                If tagHistory_ON Then
                                    PitTag_Lookup([FishTag_str].Trim)
                                    application_doevents()
                                End If
                                playSound(occasion_enum.e_Tag_Duplicate)
                            Else
                                playSound(occasion_enum.e_FishTag_Rejected) '                               Reject scan
                            End If
                            last_tag_dateTime_Reject_sound = Now
                        End If
                    End If
                End If
            End If

            last_tag_dateTime = Now

            dasa_FishTagReader.CallerDealingWithRaisedEvent_busy = False
        End If
    End Sub


#End Region '                                                    tab_Specimen - New Tag Handler


#Region "tab_Specimen - Stars" '                                                    tab_Specimen - Stars


#Region "Stars Problem_History and Normal"  '                                            


    ' TextColor_Label_Problem_History - Blue Stars

    Dim Specimen_Stars_Problem_History_ON As Boolean = False
    Private Sub Specimen_Stars_Problem_History(fctrl_index As Integer)
        Specimen_Stars_Problem_History_ON = True
        fctrl_stars_labels(fctrl_index).ForeColor = TextColor_Label_Problem_History
        fctrl(fctrl_index).ctl_LabelDesc.BorderStyle = BorderStyle_Label_Problem
        fctrl(fctrl_index).ctl_LabelDesc.ForeColor = TextColor_Label_Problem_History
        fctrl_stars_labels(fctrl_index).Visible = Stars_Show
    End Sub
    Private Sub Specimen_Stars_Problem_Save_Button()
        Save_button_text_Verify()
        Save_button.Enabled = True
    End Sub

    ' Normal Stars
    Private Sub Specimen_Stars_Normal(fctrl_index As Integer)
        fctrl_stars_labels(fctrl_index).ForeColor = Sys_Stars_label.ForeColor
        fctrl(fctrl_index).ctl_LabelDesc.BorderStyle = BorderStyle_Label_OK
        fctrl(fctrl_index).ctl_LabelDesc.ForeColor = TextColor_Label_OK
        fctrl_stars_labels(fctrl_index).Visible = False
    End Sub

    Private Sub Specimen_Stars_Normal_Save_Button()
        Specimen_Stars_Problem_History_ON = False
        Save_button_change_text_back_to_Save()
    End Sub
#End Region '                                                       Comments Box



#End Region '                                                              tab_Specimen - Stars


#End Region '                                                          tab_Specimen


#Region "tab_VIE" '                                                     tab_VIE


#Region "init" '                                                        init


    Dim VIE_Mark_Strata_exists As Boolean = False

    Dim VIE_Mark_Strata_tab As Integer = -1 'tab_index_enum.e_VIE


    Dim Vie_Select_Mark_Strata_combobox_indx As Integer = -1
    Dim Vie_Mark_txtbox_indx As Integer = -1
    Dim Vie_Strata_txtbox_indx As Integer = -1
    Dim VIE_field_indexes() As Integer


    Dim VIE_Add_Mark_Strata_zbtn As Button = Nothing
    Dim VIE_Remove_Mark_Strata_zbtn As Button = Nothing
    Dim VIE_Required_ON_zradiobutton As RadioButton = Nothing
    Dim VIE_Required_OFF_zradiobutton As RadioButton = Nothing
    Dim VIE_Required_zpanel As Panel = Nothing
    Dim VIE_Mark_Strata_Auto_zlabel As Label = Nothing



    Private Sub VIE_Mark_Strata_init()

        CommonTailored_VIE_Mark_Strata_init()

        VIE_Mark_Strata_exists = False

        Vie_Select_Mark_Strata_combobox_indx = Array.IndexOf(fdef_str, "field_Vie_Select_Mark_Strata")
        If Vie_Select_Mark_Strata_combobox_indx < 0 Then Exit Sub

        Vie_Mark_txtbox_indx = Array.IndexOf(fdef_str, "field_Vie_Mark")
        If Vie_Mark_txtbox_indx < 0 Then Exit Sub

        Vie_Strata_txtbox_indx = Array.IndexOf(fdef_str, "field_Vie_Strata")
        If Vie_Mark_txtbox_indx < 0 Then Exit Sub

        Dim VIE_Add_Mark_Strata_zbtn_indx As Integer = zctrl_find_indx("VIE_Add_Mark_Strata_btn")
        If VIE_Add_Mark_Strata_zbtn_indx < 0 Then Exit Sub

        Dim VIE_Remove_Mark_Strata_zbtn_indx As Integer = zctrl_find_indx("VIE_Remove_Mark_Strata_btn")
        If VIE_Remove_Mark_Strata_zbtn_indx < 0 Then Exit Sub

        Dim VIE_Required_ON_zradiobutton_indx As Integer = zctrl_find_indx("VIE_Required_ON_radiobutton")
        If VIE_Required_ON_zradiobutton_indx < 0 Then Exit Sub

        Dim VIE_Required_OFF_zradiobutton_indx As Integer = zctrl_find_indx("VIE_Required_OFF_radiobutton")
        If VIE_Required_OFF_zradiobutton_indx < 0 Then Exit Sub

        Dim VIE_Required_zpanel_indx As Integer = zctrl_find_indx("VIE_Required_panel")
        If VIE_Required_zpanel_indx < 0 Then Exit Sub

        Dim VIE_Mark_Strata_Auto_zlabel_indx As Integer = zctrl_find_indx("VIE_Mark_Strata_Auto_label")


        VIE_Add_Mark_Strata_zbtn = zctrl_button(VIE_Add_Mark_Strata_zbtn_indx)
        AddHandler VIE_Add_Mark_Strata_zbtn.Click, AddressOf VIE_Add_Mark_Strata_button_Click

        VIE_Remove_Mark_Strata_zbtn = zctrl_button(VIE_Remove_Mark_Strata_zbtn_indx)
        AddHandler VIE_Remove_Mark_Strata_zbtn.Click, AddressOf VIE_Remove_Mark_Strata_zbtn_Click

        VIE_Required_ON_zradiobutton = zctrl_radiobutton(VIE_Required_ON_zradiobutton_indx)
        VIE_Required_ON_zradiobutton.TabStop = False

        VIE_Required_OFF_zradiobutton = zctrl_radiobutton(VIE_Required_OFF_zradiobutton_indx)
        VIE_Required_OFF_zradiobutton.TabStop = False
        AddHandler VIE_Required_OFF_zradiobutton.CheckedChanged, AddressOf VIE_Required_OFF_zradiobutton_CheckedChanged

        VIE_Required_zpanel = zctrl_panel(VIE_Required_zpanel_indx)

        VIE_Mark_Strata_Auto_zlabel = zctrl_label(VIE_Mark_Strata_Auto_zlabel_indx)

        Dim VIE_field_indexes = {Vie_Select_Mark_Strata_combobox_indx,
                                 Vie_Mark_txtbox_indx,
                                 Vie_Strata_txtbox_indx}

        VIE_Mark_Strata_exists = True

    End Sub


#End Region '                                                                      init


#Region "fctrl" '                                                       fctrl




    Dim VIE_tag_field_str_Camp As String = ""
    Dim VIE_tag_field_str_Gear As String = ""
    Dim VIE_tag_field_str_Species As String = ""
    Dim VIE_tag_field_str_Length As String = ""

    Dim VIE_fctrl_Camp_indx As Integer = -1
    Dim VIE_fctrl_Gear_indx As Integer = -1
    Dim VIE_fctrl_Species_indx As Integer = -1
    Dim VIE_fctrl_Length_indx As Integer = -1

    Dim VIE_fctrl_Camp_lu() As String = Nothing : Dim VIE_fctrl_Camp_lu_OK As Boolean = False
    Dim VIE_fctrl_Gear_lu() As String = Nothing : Dim VIE_fctrl_Gear_lu_OK As Boolean = False
    Dim VIE_fctrl_Species_lu() As String = Nothing : Dim VIE_fctrl_Species_lu_OK As Boolean = False

    Dim VIE_include_Camp_Gear As Boolean = False
    Public Sub VIE_fctrl()

        If Not (VIE_Mark_Strata_exists) Then Exit Sub

        CommonTailored_vie_fctrl()

        Dim resultant_err As Boolean = False


        Dim i As Integer = 0 : Dim j As Integer = 0 : Dim k As Integer = 0

        Dim tmp As String = "" : Dim tmp_array() As String = Nothing

        Do
            VIE_fctrl_Camp_lu_OK = False
            If VIE_tag_field_str_Camp.Trim.Length > 0 Then
                VIE_fctrl_Camp_indx = Array.IndexOf(fdef_str, VIE_tag_field_str_Camp.Trim)
                If VIE_fctrl_Camp_indx >= 0 Then
                    Try
                        ReDim VIE_fctrl_Camp_lu(fctrl(VIE_fctrl_Camp_indx).ctl_ComboBox_dasa.Items.Count - 1)
                        For i = 0 To VIE_fctrl_Camp_lu.GetUpperBound(0)
                            If fctrl(VIE_fctrl_Camp_indx).ctl_ComboBox_dasa.Items(i).ToString.Trim.Length > 0 Then
                                tmp_array = Split(fctrl(VIE_fctrl_Camp_indx).ctl_ComboBox_dasa.Items(i).ToString.Trim, " ")
                                If tmp_array.GetUpperBound(0) >= 1 Then
                                    VIE_fctrl_Camp_lu(i) = tmp_array(1).Replace("(", "").Replace(")", "").Trim
                                Else
                                    VIE_fctrl_Camp_lu(i) = "UNDEFINED"
                                End If
                            Else
                                VIE_fctrl_Camp_lu(i) = "UNDEFINED"
                            End If
                        Next
                        VIE_fctrl_Camp_lu_OK = True
                    Catch ex As Exception
                    End Try
                End If
            End If

            VIE_fctrl_Gear_lu_OK = False
            If VIE_tag_field_str_Gear.Trim.Length > 0 Then
                VIE_fctrl_Gear_indx = Array.IndexOf(fdef_str, VIE_tag_field_str_Gear.Trim)
                If VIE_fctrl_Gear_indx >= 0 Then
                    Try
                        ReDim VIE_fctrl_Gear_lu(fctrl(VIE_fctrl_Gear_indx).ctl_ComboBox_dasa.Items.Count - 1)
                        For i = 0 To VIE_fctrl_Gear_lu.GetUpperBound(0)
                            If fctrl(VIE_fctrl_Gear_indx).ctl_ComboBox_dasa.Items(i).ToString.Trim.Length > 0 Then
                                tmp_array = Split(fctrl(VIE_fctrl_Gear_indx).ctl_ComboBox_dasa.Items(i).ToString.Trim, " ")
                                If tmp_array.GetUpperBound(0) >= 1 Then
                                    VIE_fctrl_Gear_lu(i) = tmp_array(1).Replace("(", "").Replace(")", "").Trim
                                Else
                                    VIE_fctrl_Gear_lu(i) = "UNDEFINED"
                                End If
                            Else
                                VIE_fctrl_Gear_lu(i) = "UNDEFINED"
                            End If
                        Next
                        VIE_fctrl_Gear_lu_OK = True
                    Catch ex As Exception
                    End Try
                End If
            End If

            VIE_fctrl_Species_lu_OK = False
            If VIE_tag_field_str_Species.Trim.Length > 0 Then
                VIE_fctrl_Species_indx = Array.IndexOf(fdef_str, VIE_tag_field_str_Species.Trim)
                If VIE_fctrl_Species_indx >= 0 Then
                    Try
                        ReDim VIE_fctrl_Species_lu(fctrl(VIE_fctrl_Species_indx).ctl_ComboBox_dasa.Items.Count - 1)
                        For i = 0 To VIE_fctrl_Species_lu.GetUpperBound(0)
                            If fctrl(VIE_fctrl_Species_indx).ctl_ComboBox_dasa.Items(i).ToString.Trim.Length > 0 Then
                                tmp_array = Split(fctrl(VIE_fctrl_Species_indx).ctl_ComboBox_dasa.Items(i).ToString.Trim, " ")
                                If tmp_array.GetUpperBound(0) >= 0 Then
                                    VIE_fctrl_Species_lu(i) = tmp_array(0).Trim
                                Else
                                    VIE_fctrl_Species_lu(i) = "UNDEFINED"
                                End If
                            Else
                                VIE_fctrl_Species_lu(i) = "UNDEFINED"
                            End If
                        Next
                        VIE_fctrl_Species_lu_OK = True
                    Catch ex As Exception
                    End Try
                End If
            End If

            If VIE_tag_field_str_Length.Trim.Length > 0 Then
                VIE_fctrl_Length_indx = Array.IndexOf(fdef_str, VIE_tag_field_str_Length.Trim)
            End If

            If Not (IsNothing(fctrl(Vie_Select_Mark_Strata_combobox_indx).Combo_Items)) Then
                Try
                    ReDim VIE_Mark_Stratum(fctrl(Vie_Select_Mark_Strata_combobox_indx).Combo_Items.GetUpperBound(0))
                Catch ex As Exception
                    resultant_err = True
                    Exit Do
                End Try

                AddHandler fctrl(Vie_Select_Mark_Strata_combobox_indx).ctl_ComboBox_dasa.SelectedIndexChanged, AddressOf VIE_Select_Mark_Strata_SelectedIndexChanged

                For i = 0 To fctrl(Vie_Select_Mark_Strata_combobox_indx).Combo_Items.GetUpperBound(0)

                    Dim tmp_Vie_Select_Mark_Strata As String = fctrl(Vie_Select_Mark_Strata_combobox_indx).Combo_Items(i).Trim

                    If tmp_Vie_Select_Mark_Strata.Length <= 0 Then

                        VIE_Mark_Stratum(i).Mark = ""
                        VIE_Mark_Stratum(i).Camp = ""
                        VIE_Mark_Stratum(i).Gear = ""
                        VIE_Mark_Stratum(i).Species = ""
                        VIE_Mark_Stratum(i).Species_Desc = ""
                        VIE_Mark_Stratum(i).Total_Length_min = -1
                        VIE_Mark_Stratum(i).Total_Length_max = -1
                        VIE_Mark_Stratum(i).Strata = ""

                    Else

                        tmp_Vie_Select_Mark_Strata = tmp_Vie_Select_Mark_Strata.Replace("(", " ")
                        tmp_Vie_Select_Mark_Strata = tmp_Vie_Select_Mark_Strata.Replace(")", " ")
                        tmp_Vie_Select_Mark_Strata = tmp_Vie_Select_Mark_Strata.Replace("[", " ")
                        tmp_Vie_Select_Mark_Strata = tmp_Vie_Select_Mark_Strata.Replace("]", " ")
                        tmp_Vie_Select_Mark_Strata = tmp_Vie_Select_Mark_Strata.Replace("{", " ")
                        tmp_Vie_Select_Mark_Strata = tmp_Vie_Select_Mark_Strata.Replace("}", " ")
                        tmp_Vie_Select_Mark_Strata = tmp_Vie_Select_Mark_Strata.Replace("-", " ")

                        Do While tmp_Vie_Select_Mark_Strata.IndexOf("  ") > -1
                            tmp_Vie_Select_Mark_Strata = tmp_Vie_Select_Mark_Strata.Replace("  ", " ")
                        Loop

                        tmp_array = Split(tmp_Vie_Select_Mark_Strata.Trim, " ")

                        If VIE_include_Camp_Gear Then
                            Try
                                VIE_Mark_Stratum(i).Mark = tmp_array(0).Trim.ToUpper
                                VIE_Mark_Stratum(i).Camp = tmp_array(1).Trim.ToUpper
                                VIE_Mark_Stratum(i).Gear = tmp_array(2).Trim.ToUpper
                                VIE_Mark_Stratum(i).Species = "HBC"
                                VIE_Mark_Stratum(i).Species_Desc = "Humpback Chub"

                                VIE_Mark_Stratum(i).Total_Length_min = -1
                                VIE_Mark_Stratum(i).Total_Length_max = -1

                                For j = 2 To tmp_array.GetUpperBound(0) - 1
                                    If IsNumeric(tmp_array(j)) Then
                                        VIE_Mark_Stratum(i).Total_Length_min = CInt(tmp_array(j))
                                        Exit For
                                    End If
                                Next
                                If VIE_Mark_Stratum(i).Total_Length_min < 0 Then resultant_err = True

                                For k = j + 1 To tmp_array.GetUpperBound(0) - 1
                                    If IsNumeric(tmp_array(k)) Then
                                        VIE_Mark_Stratum(i).Total_Length_max = CInt(tmp_array(k))
                                        Exit For
                                    End If
                                Next
                                If VIE_Mark_Stratum(i).Total_Length_max < 0 Then resultant_err = True

                                VIE_Mark_Stratum(i).Strata = tmp_array(tmp_array.GetUpperBound(0)).Trim.ToUpper

                            Catch ex As Exception
                                resultant_err = True
                            End Try
                        Else
                            Try
                                VIE_Mark_Stratum(i).Mark = tmp_array(0).Trim.ToUpper
                                VIE_Mark_Stratum(i).Camp = ""
                                VIE_Mark_Stratum(i).Gear = ""
                                VIE_Mark_Stratum(i).Species = tmp_array(1).Trim.ToUpper
                                VIE_Mark_Stratum(i).Species_Desc = ""

                                VIE_Mark_Stratum(i).Total_Length_min = -1
                                VIE_Mark_Stratum(i).Total_Length_max = -1

                                For j = 2 To tmp_array.GetUpperBound(0) - 1
                                    If IsNumeric(tmp_array(j)) Then
                                        VIE_Mark_Stratum(i).Total_Length_min = CInt(tmp_array(j))
                                        Exit For
                                    End If
                                Next
                                If VIE_Mark_Stratum(i).Total_Length_min < 0 Then resultant_err = True

                                For k = j + 1 To tmp_array.GetUpperBound(0) - 1
                                    If IsNumeric(tmp_array(k)) Then
                                        VIE_Mark_Stratum(i).Total_Length_max = CInt(tmp_array(k))
                                        Exit For
                                    End If
                                Next
                                If VIE_Mark_Stratum(i).Total_Length_max < 0 Then resultant_err = True

                                VIE_Mark_Stratum(i).Strata = tmp_array(tmp_array.GetUpperBound(0)).Trim.ToUpper

                            Catch ex As Exception
                                resultant_err = True
                            End Try
                        End If
                    End If
                Next

            End If

        Loop Until True

        If resultant_err Then
            MsgBox("Unable to process Control File: err in: field_Vie_Select_Mark_Strata", MsgBoxStyle.Critical)
        End If

    End Sub


#End Region '                                                                     fctrl


#Region "Recap" '                                                           Recap

    Private Sub Add_Recap_Mark_button_Click(sender As Object, e As EventArgs) Handles Add_Recap_Mark_button.Click
        Add_Recap_Mark_button_actions()
    End Sub


    'Dim Vie_Recap_Color_combobox_indx As Integer = Array.IndexOf(fdef_str, "field_Vie_Recap_Color")
    'Dim Vie_Recap_Location_combobox_indx As Integer = Array.IndexOf(fdef_str, "field_Vie_Recap_Body_Location")
    Dim Vie_Recap_Color_combobox_indx As Integer = -1
    Dim Vie_Recap_Location_combobox_indx As Integer = -1

    Private Sub Add_Recap_Mark_button_actions()
        Add_Recap_Mark_button.Enabled = False

        keyboard_drain(KeyCode_last)

        If (fctrl(Vie_Recap_Color_combobox_indx).ctl_ComboBox.Text.Trim.Length <= 0) Then
            Vie_Recap_Color_combobox.Focus()
            Add_Recap_Mark_button.Enabled = True
            Exit Sub
        End If
        If (fctrl(Vie_Recap_Location_combobox_indx).ctl_ComboBox.Text.Trim.Length <= 0) Then
            Vie_Recap_Location_combobox.Focus()
            Add_Recap_Mark_button.Enabled = True
            Exit Sub
        End If

        Dim recap_color As String = ""
        Dim recap_colors() As String = Split(fctrl(Vie_Recap_Color_combobox_indx).ctl_ComboBox.Text.Trim)
        If Not (IsNothing(recap_colors)) Then
            recap_color = recap_colors(0)
        End If

        Dim recap_location As String = ""
        Dim recap_locations() As String = Split(fctrl(Vie_Recap_Location_combobox_indx).ctl_ComboBox.Text.Trim)
        If Not (IsNothing(recap_locations)) Then
            recap_location = recap_locations(0)
        End If

        Dim i As Integer = 0
        For i = 0 To fctrl_tags.GetUpperBound(0)
            If fctrl_tags(i).ToUpper.IndexOf("VIE_RECAP") >= 0 Then
                If fctrl(i).Ctrl.Text.Trim.Length <= 0 Then
                    fctrl(i).Ctrl.Text = recap_color & "_" & recap_location & "_R"
                    Exit For
                End If
            End If
        Next

        fctrl(Vie_Recap_Location_combobox_indx).ctl_ComboBox.Text = ""
        fctrl(Vie_Recap_Location_combobox_indx).ctl_ComboBox.SelectedIndex = 0

        fctrl(Vie_Recap_Color_combobox_indx).ctl_ComboBox.Text = ""
        fctrl(Vie_Recap_Color_combobox_indx).ctl_ComboBox.SelectedIndex = 0

        fctrl(Vie_Recap_Color_combobox_indx).ctl_ComboBox.Focus()

        Add_Recap_Mark_button.Enabled = True
    End Sub


#End Region '                                                                     Recap


#Region "Mark/Strata" '                                                     Mark/Strata


    'field_SubReach		[column_name SubReach]	[required]	[sticky]	[character]
    '	[list_begin]
    '  1 (BOULDERS)
    '  2 (BOULDERS)
    '  3 (BOULDERS)
    '  4 (BOULDERS)
    '  5 (BOULDERS)
    '  6 (COYOTE)
    '  7 (COYOTE)
    '  8 (COYOTE)
    '  9 (COYOTE)
    ' 10 (COYOTE)
    ' 11 (SALT)
    ' 12 (SALT)
    ' 13 (SALT)
    ' 14 (SALT)
    ' 15 (SALT)
    '	[list_end]

    '
    ' JCM_LCR
    '
    ' field_Site_ID_Gear		[column_name GEAR]	[required]	[sticky]	[character]
    ' [list_begin]
    ' H (HoopNet)
    ' D (DipNet)
    ' S (Seine)
    ' [list_end]
    '

    '
    '
    '
    ' field_Vie_Location_Strata		[column_name VIE_LOCATION_STRATA]
    ' [list_begin]
    ' B_RP2_M  Boulders  HoopNet (40 - 59)  B_MHD_S										
    ' B_RP2_M  Boulders  HoopNet (60 - 79)  B_LOP_S										
    ' B_RP2_M  Boulders  HoopNet (80 - 99)  B_ROP_S										
    ' B_LP2_M  Boulders  Seine   (40 - 59)  B_MHD_S										
    ' B_LP2_M  Boulders  Seine   (60 - 79)  B_LOP_S										
    ' B_LP2_M  Boulders  Seine   (80 - 99)  B_ROP_S										
    ' B_LP2_M  Boulders  DipNet  (40 - 59)  B_MHD_S										
    ' B_LP2_M  Boulders  DipNet  (60 - 79)  B_LOP_S										
    ' B_LP2_M  Boulders  DipNet  (80 - 99)  B_ROP_S										
    ' ~										
    ' R_RFD_M  Coyote    HoopNet (40 - 59)  R_MHD_S										
    ' R_RFD_M  Coyote    HoopNet (60 - 79)  R_LOP_S										
    ' R_RFD_M  Coyote    HoopNet (80 - 99)  R_ROP_S										
    ' R_MLP_M  Coyote    Seine   (40 - 59)  R_MHD_S										
    ' R_MLP_M  Coyote    Seine   (60 - 79)  R_LOP_S										
    ' R_MLP_M  Coyote    Seine   (80 - 99)  R_ROP_S										
    ' R_MLP_M  Coyote    DipNet  (40 - 59)  R_MHD_S										
    ' R_MLP_M  Coyote    DipNet  (60 - 79)  R_LOP_S										
    ' R_MLP_M  Coyote    DipNet  (80 - 99)  R_ROP_S
    ' [list_end]

    '
    ' JCM_MAIN, TRGD, FWS_LCR
    '
    'field_Vie_Select_Mark_Strata		[column VIE_SELECT_MARK_STRATA]			[character]
    '[list_begin]

    'O_LRD_M  HBC (Humpback Chub)  {40 - 59}  O_MHD_S
    'O_LRD_M  HBC (Humpback Chub)  {60 - 79}  O_LOP_S
    '[list_end]
    '

    Structure Vie_Select_Mark_Strata_struc

        Public Mark As String

        Public Camp As String
        Public Gear As String

        Public Species As String
        Public Species_Desc As String

        Public Total_Length_min As Integer
        Public Total_Length_max As Integer

        Public Strata As String

    End Structure


    Function VIE_Mark_Strata_chk(Optional Camp As String = "",
                                 Optional Gear As String = "",
                                 Optional Species As String = "",
                                 Optional Total_Length As String = "",
                                 Optional Camp_changed As Boolean = False,
                                 Optional Gear_changed As Boolean = False,
                                 Optional Species_changed As Boolean = False,
                                 Optional Total_Length_changed As Boolean = False) As Boolean

        Dim result As Boolean = False

        VIE_Mark_Strata_Auto_zlabel.Text = ""

        If VIE_Required_OFF_zradiobutton.Checked Then
            Return result
            Exit Function
        End If


        Dim select_index As Integer = -1

        Dim total_length_int As Integer = -1

        Do

            If (Total_Length.Trim.Length <= 0) Then
                fctrl(Vie_Select_Mark_Strata_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = 0
                Exit Do
            End If

            If (IsNumeric(Total_Length.Trim)) Then
                total_length_int = CInt(Total_Length)
            Else
                fctrl(Vie_Select_Mark_Strata_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = 0
                Exit Do
            End If

            Dim Species_str As String = Species.Trim.ToUpper : If (Species_str.Length <= 0) Then
                fctrl(Vie_Select_Mark_Strata_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = 0
                Exit Do
            End If

            Dim i As Integer = 0

            If VIE_include_Camp_Gear Then
                Dim Camp_str As String = Camp.Trim.ToUpper : If (Camp_str.Length <= 0) Then
                    fctrl(Vie_Select_Mark_Strata_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = 0
                    Exit Do
                End If
                Dim Gear_str As String = Gear.Trim.ToUpper : If (Gear_str.Length <= 0) Then
                    fctrl(Vie_Select_Mark_Strata_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = 0
                    Exit Do
                End If

                For i = 0 To VIE_Mark_Stratum.GetUpperBound(0)
                    If Camp_str = VIE_Mark_Stratum(i).Camp Then
                        If Gear_str = VIE_Mark_Stratum(i).Gear Then
                            If Species_str = VIE_Mark_Stratum(i).Species Then
                                If total_length_int >= VIE_Mark_Stratum(i).Total_Length_min Then
                                    If total_length_int <= VIE_Mark_Stratum(i).Total_Length_max Then
                                        select_index = i : Exit For
                                    End If
                                End If
                            End If
                        End If
                    End If
                Next
            Else
                For i = 0 To VIE_Mark_Stratum.GetUpperBound(0)
                    If Species_str = VIE_Mark_Stratum(i).Species Then
                        If total_length_int >= VIE_Mark_Stratum(i).Total_Length_min Then
                            If total_length_int <= VIE_Mark_Stratum(i).Total_Length_max Then
                                select_index = i : Exit For
                            End If
                        End If
                    End If
                Next
            End If

        Loop Until True


        If select_index > 0 Then
            fctrl(Vie_Select_Mark_Strata_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = select_index
            fctrl(Vie_Mark_txtbox_indx).Required_tmp = True
            fctrl(Vie_Strata_txtbox_indx).Required_tmp = True
            VIE_Mark_Strata_Auto_zlabel.Text = (Camp.Trim & "   " & Gear.Trim & "   " & Species.Trim & "   Total Length: " & total_length_int.ToString).Trim
            result = True
        Else
            fctrl(Vie_Select_Mark_Strata_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = 0
            fctrl(Vie_Mark_txtbox_indx).Required_tmp = False
            fctrl(Vie_Strata_txtbox_indx).Required_tmp = False
        End If

        Return result
    End Function



    Dim VIE_Mark_Stratum_hit_indx As Integer = 0
    Dim VIE_Mark_Stratum() As Vie_Select_Mark_Strata_struc

    Public Sub VIE_Select_Mark_Strata_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) ' handler added at startup
        If Form__main_init_in_progress() Then Exit Sub

        If fctrl(Vie_Select_Mark_Strata_combobox_indx).ctl_ComboBox.SelectedIndex <= 0 Then
            VIE_Add_Mark_Strata_zbtn.Enabled = True 'False
        Else
            VIE_Add_Mark_Strata_zbtn.Enabled = True
        End If
        chkFields(sender, e)
    End Sub


    Public VIE_Mark_Strata_suggest As Boolean = False
    Private Sub VIE_Mark_Strata_suggest_test(Optional sender As System.Object = Nothing, Optional e As System.EventArgs = Nothing)

        If Not (VIE_Mark_Strata_exists) Then Exit Sub

        CommonTailored_VIE_Mark_Strata_suggest_test()

    End Sub


    Private Sub VIE_Required_OFF_zradiobutton_CheckedChanged(sender As Object, e As EventArgs) ' handler added at startup
        If VIE_Required_OFF_zradiobutton.Checked Then
            VIE_Satisfied = True
            VIE_Required_zpanel.BorderStyle = BorderStyle.None
            fctrl(Vie_Mark_txtbox_indx).Required_tmp = False
            fctrl(Vie_Strata_txtbox_indx).Required_tmp = False
        Else
            VIE_Satisfied = False
            VIE_Required_zpanel.BorderStyle = BorderStyle.Fixed3D
        End If
        CommonTailored_VIE_Mark_Strata_suggest_test()
        chkFields()
    End Sub


    Public Sub VIE_input_TextChanged_Pre_chkFields(Optional sender As System.Object = Nothing, Optional e As System.EventArgs = Nothing)

        If Not (VIE_Mark_Strata_exists) Then Exit Sub

        Dim sender_tag_str As String = ""

        Try
            sender_tag_str = DirectCast(sender, Control).Tag.ToString.Trim
        Catch ex As Exception
            sender_tag_str = ""
        End Try

        If sender_tag_str.Length <= 0 Then Exit Sub

        Select Case sender_tag_str
            Case VIE_tag_field_str_Species
                VIE_Mark_Strata_suggest_test()

            Case VIE_tag_field_str_Length
                VIE_Mark_Strata_suggest_test()

            Case VIE_tag_field_str_Camp
                VIE_Mark_Strata_suggest_test()

            Case VIE_tag_field_str_Gear
                VIE_Mark_Strata_suggest_test()

            Case "field_Vie_Mark", "field_Vie_Strata"
                If fctrl(Vie_Mark_txtbox_indx).Ctrl.Text.Length > 0 Or
                   fctrl(Vie_Strata_txtbox_indx).Ctrl.Text.Length > 0 Then
                    VIE_Remove_Mark_Strata_zbtn.Enabled = True
                Else
                    'If tab_indicator_ctrls(tab_index_enum.e_VIE).Visible = False Then
                    '    VIE_Remove_Mark_Strata_zbtn.Enabled = False
                    'End If
                End If
        End Select

    End Sub


    Public VIE_chkFields_VIE_skip As Boolean = False
    Public Sub VIE_chkFields_VIE(Optional sender As System.Object = Nothing, Optional e As System.EventArgs = Nothing) ' handler added at startup
        If form__main_IsLoading Then Exit Sub
        If VIE_chkFields_VIE_skip Then Exit Sub

        Try
            If ((VIE_Mark_Strata_suggest = True) And (VIE_Satisfied = False) And ((VIE_Required_OFF_zradiobutton.Checked = False))) Then
                Save_button.Enabled = False
            End If
        Catch ex As Exception

        End Try


    End Sub


    Public VIE_Satisfied As Boolean = True
    Private Sub VIE_Add_Mark_Strata_button_Click(sender As Object, e As EventArgs) ' handler added at startup
        VIE_Add_Mark_Strata_button_actions()
    End Sub
    Public Sub VIE_Add_Mark_Strata_button_actions() ' F8

        VIE_Satisfied = True

        Dim selected_indx As Integer = 0
        Try
            selected_indx = fctrl(Vie_Select_Mark_Strata_combobox_indx).ctl_ComboBox.SelectedIndex
            fctrl(Vie_Mark_txtbox_indx).ctl_TextBox.Text = VIE_Mark_Stratum(selected_indx).Mark
            fctrl(Vie_Strata_txtbox_indx).ctl_TextBox.Text = VIE_Mark_Stratum(selected_indx).Strata
            VIE_Remove_Mark_Strata_zbtn.Enabled = True
        Catch ex As Exception

        End Try

        tab_indicator_ctrls(tab_index_enum.e_VIE).Visible = False
        Save_button.Enabled = True

        chkFields()
    End Sub
    Private Sub VIE_Remove_Mark_Strata_zbtn_Click(sender As Object, e As EventArgs) ' handler added at startup
        VIE_Remove_Mark_Strata_zbtn_actions()
    End Sub
    Public Sub VIE_Remove_Mark_Strata_zbtn_actions(Optional satisfied As Boolean = True) ' shift-F8
        Try
            fctrl(Vie_Mark_txtbox_indx).ctl_TextBox.Text = ""
            fctrl(Vie_Strata_txtbox_indx).ctl_TextBox.Text = ""
            fctrl(Vie_Mark_txtbox_indx).Required_tmp = False
            fctrl(Vie_Strata_txtbox_indx).Required_tmp = False
            'fctrl(VIE_field_Vie_Select_Mark_Strata_indx).ctl_ComboBox.SelectedIndex = 0
        Catch ex As Exception

        End Try

        VIE_Satisfied = satisfied
        tab_indicator_ctrls(tab_index_enum.e_VIE).Visible = False
        Save_button.Enabled = True

        chkFields()

    End Sub





#End Region '                                                               Mark/Strata


#End Region '                                                               tab_VIE


#Region "tab_Review" '                                                  tab_Review - Review_DataGridView - Export Data


#Region "Review_Init" '                                                             Review_Init

    'Dim Review_resize_timer As New Timer
    'Sub Review_resize_timer_sub(sender As System.Object, e As System.EventArgs)
    '    Review_resize_timer.Enabled = False
    '    Review_ReSize_Columns_button_actions()
    'End Sub

    Dim Review_dataGridView_row_height As Integer

    Dim Review_DataTable_placeholder As New DataTable
    Dim Review_DataView_placeholder As New DataView

    Dim Review_DataTable As New DataTable
    Dim Review_DataView As New DataView

    Dim datatableCells_cols_indx As Integer = -1
    Dim datatableCells() As Object

    '   Review_Init
    Dim Review_Init_first_run As Boolean = True

    Sub Review_Init()


        'Review_resize_timer.Interval = 50
        'AddHandler Review_resize_timer.Tick, AddressOf Review_resize_timer_sub

        If Review_Init_first_run = False Then Exit Sub
        Review_Init_first_run = False

        Review_DataTable = New DataTable()
        Review_DataView = New DataView()

        Review_DataTable.Columns.Add("nix", GetType(Boolean))

        Dim AutoNumberColumn As New DataColumn()
        AutoNumberColumn.ColumnName = "row"
        AutoNumberColumn.DataType = GetType(Integer)
        AutoNumberColumn.AutoIncrement = True
        AutoNumberColumn.AutoIncrementSeed = 1
        AutoNumberColumn.AutoIncrementStep = 1
        Review_DataTable.Columns.Add(AutoNumberColumn)

        Dim i As Integer
        For i = 0 To output_field_cnt_indx
            If i <= fctrl.GetUpperBound(0) Then
                Review_DataTable.Columns.Add(fctrl(fdef_ord2(i)).FieldColumnName, GetType(String))
            Else
                Dim fctrl_indx = output_field_descrips_indx(i - fctrl.GetUpperBound(0) - 1)
                Review_DataTable.Columns.Add(fctrl(fctrl_indx).Combo_Descrip_FieldColumnName)
            End If
        Next

        Dim btn_del As New DataGridViewButtonColumn() '                                                     add 'Delete' column
        Review_dataGridView.Columns.Insert(0, btn_del)
        btn_del.HeaderText = "del"
        'btn_del.Text = "d"
        btn_del.Text = "x"
        btn_del.Name = "DEL"
        btn_del.UseColumnTextForButtonValue = True

        Dim btn_edit As New DataGridViewButtonColumn() '                                                    add 'Edit' column
        Review_dataGridView.Columns.Insert(1, btn_edit)
        btn_edit.HeaderText = "edit"
        btn_edit.Text = "e"
        btn_edit.Name = "COR"
        btn_edit.UseColumnTextForButtonValue = True


        Review_DataView = Review_DataTable.DefaultView

        Review_dataGridView.DataSource = Review_DataView

        Review_dataGridView.BringToFront()

        c_dasa_DataGridView.dasa_DataGridView_AutoSizing(Review_dataGridView, Review_dataGridView_row_height, True)

        c_dasa_DataGridView.dasa_DataGridView_SetDoubleBuffered(Review_dataGridView, True) '                prevents flickering on dataGridView during scrolling


        Review_DataTable.Rows.Clear()                                    ' clear any existing rows

        Dim Review_DataTable_Row As DataRow = Review_DataTable.NewRow

        datatableCells_cols_indx = (Review_DataTable.Columns.Count - 1) : If datatableCells_cols_indx < 0 Then datatableCells_cols_indx = 0
        ReDim datatableCells(datatableCells_cols_indx)

        Dim datatableRowParamArray(Review_DataTable_Row.ItemArray.GetUpperBound(0)) As Object

        Dim datatableRowParamArray_blank(datatableRowParamArray.GetUpperBound(0)) As Object

        datatableRowParamArray_blank(datatableCell_nix) = False
        datatableRowParamArray_blank(datatableCell_rownum) = 0

        For i = 2 To datatableRowParamArray_blank.GetUpperBound(0)
            datatableRowParamArray_blank(i) = ""
        Next

        Review_dataGridView.SuspendLayout()

        datatableRowParamArray(datatableCell_nix) = False
        datatableRowParamArray(datatableCell_rownum) = 9999
        'datatableRowParamArray(datatableCell_ID) = Create_Record_ID() & "W"
        'datatableRowParamArray(datatableCell_RECMOD) = Create_RecMod_str() & "W"
        'datatableRowParamArray(datatableCell_SAMPLE_ID) = Create_Sample_ID()

        Dim Review_DataGridView_font As Font = Review_dataGridView.DefaultCellStyle.Font

        For i = fdef_FIRST_OBSERVATIONAL_DATA To fctrl.GetUpperBound(0)

            If ((fctrl(i).CtrlType = sys_ctrl_types_enum.e_DateTimePicker) Or (fctrl(i).CtrlType = sys_ctrl_types_enum.e_c_dasa_DateTimePicker)) Then

                datatableRowParamArray(i + datatableCell_SkipToDataCell) = Now.ToString("MM/dd/yyyy HH:mm")

            ElseIf ((fctrl(i).CtrlType = sys_ctrl_types_enum.e_ComboBox) Or (fctrl(i).CtrlType = sys_ctrl_types_enum.e_c_dasa_ComboBox)) Then

                Dim combo_width As Integer = -1 : Dim combo_widest As Integer = -1 : Dim combo_widest_indx As Integer = -1

                If Not (IsNothing(fctrl(i).Combo_codes)) Then
                    For j As Integer = 0 To fctrl(i).Combo_codes.GetUpperBound(0)
                        combo_width = c_text_measure.text_pixel_length(Review_DataGridView_font, fctrl(i).Combo_codes(j))
                        If combo_widest < combo_width Then
                            combo_widest = combo_width
                            combo_widest_indx = j
                        End If
                    Next
                    datatableRowParamArray(i + datatableCell_SkipToDataCell) = fctrl(i).Combo_codes(combo_widest_indx)
                End If

                combo_width = -1 : combo_widest = -1 : combo_widest_indx = -1

                If Not (IsNothing(fctrl(i).Combo_descrips)) Then
                    For j As Integer = 0 To fctrl(i).Combo_descrips.GetUpperBound(0)
                        combo_width = c_text_measure.text_pixel_length(Review_DataGridView_font, fctrl(i).Combo_descrips(j))
                        If combo_widest < combo_width Then
                            combo_widest = combo_width
                            combo_widest_indx = j
                        End If
                    Next
                    datatableRowParamArray(fctrl(i).Combo_OutputFieldDescrip_indx + datatableCell_SkipToDataCell) = fctrl(i).Combo_descrips(combo_widest_indx)
                End If

            Else
                Dim Param_string As String = ""

                If fctrl(i).Min_SpecifiedInCtrlFile Then
                    Param_string = Microsoft.VisualBasic.StrDup(fctrl(i).Min_str.Length, "W")
                End If

                If fctrl(i).MinCharLen_SpecifiedInCtrlFile Then
                    If fctrl(i).MinCharLen > Param_string.Length Then
                        Param_string = Microsoft.VisualBasic.StrDup(fctrl(i).MinCharLen, "W")
                    End If
                End If

                If fctrl(i).Max_SpecifiedInCtrlFile Then
                    Param_string = Microsoft.VisualBasic.StrDup(fctrl(i).Max_str.Length, "W")
                End If

                If fctrl(i).MaxCharLen_SpecifiedInCtrlFile Then
                    If fctrl(i).MaxCharLen > Param_string.Length Then
                        Param_string = Microsoft.VisualBasic.StrDup(fctrl(i).MaxCharLen, "W")
                    End If
                End If

                If Param_string.Length > 250 Then Param_string = ""

                datatableRowParamArray(i + datatableCell_SkipToDataCell) = Param_string

            End If

        Next


        Try
            Review_DataTable.Rows.Add(datatableRowParamArray)

        Catch ex As Exception
            ' Dim z = 3
        End Try

        ' Review_DataTable.Rows.Add(datatableRowParamArray)

        c_dasa_DataGridView.dasa_DataGridView_ColumnFixedSizing(Review_dataGridView)

        Review_dataGridView_row_height = Review_dataGridView.RowTemplate.Height + 3
        Review_dataGridView.RowTemplate.MinimumHeight = Review_dataGridView.RowTemplate.Height + 3

        Review_DataTable.Rows.Clear()                                    ' clear any existing rows


        Review_DataTable_placeholder = New DataTable()
        Review_DataTable_placeholder = Review_DataTable.Clone()
        Review_DataView_placeholder = Review_DataTable_placeholder.DefaultView


        Review_Show_Hide_ID(Show_true_Hide_false:=False)


        application_doevents()

        Exit Sub



        ' this will create dummy row to check all fields fit, etc.
        'Dim row((output_field_cnt_indx + 1) + gridviewCell_SkipToDataCell) As String
        'For i = 0 To row.GetUpperBound(0)
        '    row(i) = "abc"
        'Next
        'Review_DataGridView.Rows.Add(row)
        'Review_DataGridView.Rows(0).HeaderCell.Value = "1"

    End Sub



#End Region '                                                                       Review_Init


#Region "Review_Events" '                                                           Review_Events

    Private Sub Review_DataGridView_DataBindingComplete(sender As System.Object, e As System.Windows.Forms.DataGridViewBindingCompleteEventArgs) Handles Review_dataGridView.DataBindingComplete
        If saving_record Then Exit Sub
        ReviewDataViewGrid_Filter()
        ReviewDataViewGrid_Number(sender)
    End Sub


    Sub ReviewDataViewGrid_Number(Optional sender As System.Object = Nothing)

        'Dim gridView As DataGridView = Nothing

        'If Not (IsNothing(sender)) Then
        '    gridView = TryCast(sender, DataGridView)
        'Else
        '    gridView = Review_DataGridView
        'End If

        'gridView.Columns(gridviewCell_rownum).Visible = False
        'For i As Integer = 0 To gridView.Rows.Count - 1
        '    gridView.Rows(i).HeaderCell.Value = CStr(gridView.Rows(i).Cells(gridviewCell_rownum).Value)
        'Next

    End Sub


    Sub ReviewDataViewGrid_Filter()
        If Review_Nixed_Hide_radioButton.Checked = True Then                                               ' hide column if display Nixed = false
            Review_DataView.RowFilter = "nix <> true"
            Review_dataGridView.Columns(gridviewCell_nix).Visible = False
        Else
            Review_DataView.RowFilter = [String].Empty
            Review_dataGridView.Columns(gridviewCell_nix).Visible = True
        End If
    End Sub


    ' allow user to set column width to 'AllCells' instead of displayed cells - slows speed but gets around goofy MicroSoft not updating on scroll
    Private Sub Review_DataGridView_MouseClick(sender As System.Object, e As System.Windows.Forms.DataGridViewCellMouseEventArgs) Handles Review_dataGridView.CellMouseClick ' handled after cell click
        If ((My.Computer.Keyboard.AltKeyDown) Or (e.Button = MouseButtons.Right) Or (touch_Alt_on)) Then
            '            If e.ColumnIndex >= gridviewCell_SkipToDataCell Then
            Dim cur_color As Color = Review_dataGridView.Columns(e.ColumnIndex).HeaderCell.Style.BackColor
            Review_dataGridView.Columns(e.ColumnIndex).HeaderCell.Style.BackColor = Color.Gold : application_doevents()

            'Review_DataGridView.Columns(e.ColumnIndex).AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells
            'Review_DataGridView.Columns(e.ColumnIndex).HeaderCell.Style.BackColor = SystemColors.ControlLightLight : Application_DoEvents()

            c_dasa_DataGridView.dasa_DataGridView_ColumnFixedSizing(Review_dataGridView, e.ColumnIndex)

            Review_dataGridView.Columns(e.ColumnIndex).HeaderCell.Style.BackColor = cur_color : application_doevents()
            'End If
        End If
    End Sub


    '' columnIndex delete=0 edit=1

    Public edit_active_datatable_rowIndex As Integer = -1

    ' Review_DataGridView_CellClick - Edit/Delete internal buttons
    Private Sub Review_DataGridView_CellClick(sender As System.Object, e As System.Windows.Forms.DataGridViewCellEventArgs) Handles Review_dataGridView.CellClick

        If ((e.RowIndex < 0) Or (My.Computer.Keyboard.AltKeyDown = True)) Then Exit Sub
        ' If Review_DataGridView.Rows(e.RowIndex).Cells(gridviewCell_nix).Value.ToString.Length > 0 Then Exit Sub

        If (((e.ColumnIndex) = gridviewCell_Delete) Or ((e.ColumnIndex) = gridviewCell_Edit)) Then
            If e.RowIndex < 0 Then Exit Sub
            Dim gridview_rowindex As Integer = e.RowIndex
            Dim datatable_rowIndex As Integer = CInt(Review_dataGridView.Rows(e.RowIndex).Cells(gridviewCell_rownum).Value) - 1
            If (e.ColumnIndex) = gridviewCell_Delete Then                                                                       ' del=1
                Dim YesNo As MsgBoxResult = MsgBox("Verify Delete Record", MsgBoxStyle.YesNo)
                If YesNo = MsgBoxResult.Yes Then
                    delete_active = True
                    Dim gridviewCells(output_field_cnt_indx) As String
                    Review_grid_get_row(gridviewCells, gridview_rowNum:=gridview_rowindex)
                    gridviewCells(fdef_ord2(fdef_first_enum.field_Recmod)) = Create_RecMod_str(trueDELETE_falseEDIT:=True)
                    Review_grid_add_row(gridviewCells, delete_record:=True)
                    Review_DataTable.Rows(datatable_rowIndex).Item(datatableCell_nix) = True
                    SaveRecord(gridviewCells)
                    Dim rel_diff As Integer = Review_dataGridView.Rows.Count - e.RowIndex
                    If rel_diff <= Specimen_cnt Then
                        Specimen_cnt -= 1 : If Specimen_cnt < 0 Then Specimen_cnt = 0
                        Specimen_cnt_label.Text = Specimen_cnt.ToString
                    End If
                    delete_active = False
                End If
            Else                                                                                                                ' edit=2
                If edit_active Then                                                                         '                   ' edit_acive means already editing another record
                    MsgBox("Wait a minute, ya long-eared galoot...    " & vbNewLine & vbNewLine &
                           "                                                                  [Yosemite Sam, 1950, Mutiny on the Bunny]" & vbNewLine & vbNewLine & vbNewLine &
                           "You're already editing another record." & vbNewLine & vbNewLine & vbNewLine &
                           "Go back to the Sample/Specimen/VIE tab and finish or cancel current edit." & vbNewLine & vbNewLine)
                    Exit Sub
                End If
                edit_active = True
                edit_active_datatable_rowIndex = datatable_rowIndex
                editing_from_review_tab = True
                Edit_Last_button_Click_statements(gridview_rowNum:=gridview_rowindex)
                Me.main__tabcontrol.SelectedIndex = tab_index_enum.e_Specimen                                               ' switch tab to Input tab

                If CStr(Review_DataTable.Rows(datatable_rowIndex).Item(datatableCell_RECMOD)).IndexOf(recmod_DELETE_str) >= 0 Then
                    If saving_record = False Then Save_button.Enabled = True
                End If

            End If
        End If
    End Sub


    'Private Sub Review_DataGridView_VisibleChanged(sender As System.Object, e As EventArgs) Handles Review_dataGridView.VisibleChanged
    '    If Review_dataGridView.Visible = False Then Exit Sub
    '    Review_DatagridView_chk_user_activated()
    'End Sub


    Private Sub Review_DatagridView_chk_user_activated()
        If (MouseButtons.HasFlag(MouseButtons.Left)) Or (GetKeyState(Keys.F5) = -127) Then
            Review_GoTo_Last_Row()
        End If
    End Sub



#End Region '                                                                     Review_Events


#Region "Review_Util" '                                                             Review_Util

    Private Review_first_time_visible As Boolean = True

    Private Sub Review_GoTo_Last_Row()

        If Review_first_time_visible Then
            Review_first_time_visible = False
            Review_ReSize_Columns_button_actions()
        End If

        Dim last_row_index As Integer = Review_dataGridView.Rows.Count - 1

        Review_dataGridView.SuspendLayout()
        For i = 0 To 3
            Try
                Review_dataGridView.FirstDisplayedCell = Review_dataGridView.Rows(last_row_index).Cells(0)
                Review_dataGridView.Refresh()
            Catch ex As Exception
                Exit For
            End Try
        Next
        Review_dataGridView.ResumeLayout()

    End Sub


#End Region '                                                                       Review_Util


#Region "Review_Buttons" '                                                          Review_Buttons

    Private Sub Review_ReSize_Columns_button_Click(sender As Object, e As EventArgs) Handles Review_ReSize_Columns_button.Click
        Review_ReSize_Columns_button_actions()
    End Sub

    Private Sub Review_ReSize_Columns_button_actions()

        Review_ReSize_Columns_button.Enabled = False

        Review_dataGridView.SuspendLayout()

        c_dasa_DataGridView.dasa_DataGridView_AutoSizing(Review_dataGridView, Review_dataGridView_row_height,
                                                         true_Enable_Normal__false_Disable_Faster:=True)
        application_doevents()

        Dim col_widths(Review_dataGridView.ColumnCount - 1) As Integer
        For i As Integer = 0 To Review_dataGridView.ColumnCount - 1
            col_widths(i) = Review_dataGridView.Columns(i).Width
        Next

        For i As Integer = 0 To Review_dataGridView.ColumnCount - 1
            Review_dataGridView.Columns(i).Width = col_widths(i)
        Next
        application_doevents()


        c_dasa_DataGridView.dasa_DataGridView_AutoSizing(Review_dataGridView, Review_dataGridView_row_height,
                                                         true_Enable_Normal__false_Disable_Faster:=False)
        application_doevents()

        Review_dataGridView.ResumeLayout()

        Review_ReSize_Columns_button.Enabled = True
    End Sub



    Private Sub Review_Show_Hide_button_Click(sender As Object, e As EventArgs) Handles Review_Show_Hide_button.Click

        Try
            If Review_dataGridView.Columns(gridviewCell_rownum).Visible = True Then
                Review_Show_Hide_ID(False)
            Else
                Review_Show_Hide_ID(True)
            End If
        Catch ex As Exception
        End Try

    End Sub


    Private Sub Review_Show_Hide_ID(ByVal Show_true_Hide_false As Boolean)

        If Show_true_Hide_false Then
            Review_Show_Hide_button.Text = "Hide ID"
            Review_dataGridView.Columns(gridviewCell_rownum).Visible = True
            application_doevents()
            For i As Integer = gridviewCell_ID To gridviewCell_RECMOD
                Review_dataGridView.Columns(i).Visible = True
                application_doevents()
            Next
        Else
            Review_Show_Hide_button.Text = "Show ID"
            Review_dataGridView.Columns(gridviewCell_rownum).Visible = False
            application_doevents()
            For i As Integer = gridviewCell_ID To gridviewCell_RECMOD
                Review_dataGridView.Columns(i).Visible = False
                application_doevents()
            Next
        End If

    End Sub









    '
    ' Review_Load_Data_File_GroupBox
    ' location 5, 480
    ' size 150, 48
    ' 
    ' Review_Nixed_GroupBox
    ' 
    ' location 707, 480
    ' size 286, 48
    ' 
    ' location 5, 480
    ' size 988, 48
    ' 
    ' 
    ' Review_Nixed_Working_label
    ' location       
    ' size          10,10 
    ' 
    ' location       11, 15
    ' size           686, 26
    ' 

    ' 
    ' Review_Nixed_Records_label
    ' location 4, 18
    ' location 705, 18
    ' 
    ' 
    ' Review_Nixed_Show_radioButton
    ' location 140, 16
    ' location 842, 16
    ' 
    ' 
    ' Review_Nixed_Hide_radioButton
    ' location 218, 16
    ' location 921, 16
    ' 

    ' Nixed_Hide_radioButton - Hide/Show Nixed records {file journaling records that have been superseded by either "_edit" or "__del"
    Private Sub Review_Nixed_Hide_radioButton_CheckedChanged(sender As System.Object, e As System.EventArgs) Handles Review_Nixed_Hide_radioButton.CheckedChanged
        If Form__main_init_in_progress() Then Exit Sub

        Review_Nixed_GroupBox.BringToFront()
        Review_dataGridView.BringToFront()
        application_doevents()

        Dim Review_Nixed_GroupBox_location As Drawing.Point = Review_Nixed_GroupBox.Location
        Review_Nixed_GroupBox.Location = Review_Load_Data_File_GroupBox.Location

        Dim Review_Nixed_GroupBox_size As Drawing.Size = Review_Nixed_GroupBox.Size
        Review_Nixed_GroupBox.Size = New Drawing.Size(988, 48)


        Dim Review_Nixed_Records_label_Location As Drawing.Point = Review_Nixed_Records_label.Location
        Review_Nixed_Records_label.Location = New Drawing.Point(705, 18)


        Dim Review_Nixed_Show_radioButton_Location As Drawing.Point = Review_Nixed_Show_radioButton.Location
        Review_Nixed_Show_radioButton.Location = New Drawing.Point(842, 16)
        Review_Nixed_Show_radioButton.Enabled = False

        Dim Review_Nixed_Hide_radioButton_Location As Drawing.Point = Review_Nixed_Hide_radioButton.Location
        Review_Nixed_Hide_radioButton.Location = New Drawing.Point(921, 16)
        Review_Nixed_Hide_radioButton.Enabled = False


        Dim Review_Nixed_Working_label_Location As Drawing.Point = Review_Nixed_Working_label.Location
        Review_Nixed_Working_label.Location = New Drawing.Point(11, 15)

        Dim Review_Nixed_Working_label_size As Drawing.Size = Review_Nixed_Working_label.Size
        Review_Nixed_Working_label.Size = New Drawing.Size(686, 26)

        Review_Nixed_Working_label.BackColor = Color.Transparent
        Review_Nixed_Working_label.Visible = True

        application_doevents()

        Review_dataGridView.SuspendLayout()

        ReviewDataViewGrid_Filter()

        Review_dataGridView.ResumeLayout()

        application_doevents()

        Review_Nixed_Working_label.Visible = False
        Review_Nixed_Working_label.Location = Review_Nixed_Working_label_Location
        Review_Nixed_Working_label.Size = Review_Nixed_Working_label_size

        Review_Nixed_GroupBox.Size = Review_Nixed_GroupBox_size
        Review_Nixed_GroupBox.Location = Review_Nixed_GroupBox_location

        Review_Nixed_Hide_radioButton.Location = Review_Nixed_Hide_radioButton_Location
        Review_Nixed_Hide_radioButton.Enabled = True

        Review_Nixed_Show_radioButton.Location = Review_Nixed_Show_radioButton_Location
        Review_Nixed_Show_radioButton.Enabled = True

        Review_Nixed_Records_label.Location = Review_Nixed_Records_label_Location

        application_doevents()

    End Sub


    ' Sort_By_Row_Number_button
    Private Sub Review_Sort_By_Row_Number_button_Click(sender As System.Object, e As System.EventArgs) Handles Review_Sort_By_Row_Number_button.Click
        Review_Sort_By_Row_Number_button.Enabled = False
        Review_Sort_By_Row_Number_button_actions()
        Review_Sort_By_Row_Number_button.Enabled = True
        application_doevents()
        Review_Sort_By_Row_Number_button.Focus()
    End Sub

    Private Sub Review_Sort_By_Row_Number_button_actions()
        Try
            Review_DataView.Sort = Review_DataTable.Columns(datatableCell_rownum).ColumnName
        Catch ex As Exception
        End Try
    End Sub


    ' Sort_By_Record_ID_button
    Private Sub Review_Sort_By_Record_ID_button_Click(sender As System.Object, e As System.EventArgs) Handles Review_Sort_By_Record_ID_button.Click
        Review_Sort_By_Record_ID_button.Enabled = False
        Review_Sort_By_Record_ID_button_actions()
        Review_Sort_By_Record_ID_button.Enabled = True
        Review_Sort_By_Record_ID_button.Focus()
    End Sub

    Private Sub Review_Sort_By_Record_ID_button_actions()
        Try
            Review_DataView.Sort = Review_DataTable.Columns(datatableCell_ID).ColumnName _
                                 & ", " & Review_DataTable.Columns(datatableCell_RECMOD).ColumnName
        Catch ex As Exception
        End Try
    End Sub


    ' Sort_By_Sample_ID_button
    Private Sub Review_Sort_By_Sample_ID_button_Click(sender As System.Object, e As System.EventArgs) Handles Review_Sort_By_Sample_ID_button.Click
        Review_Sort_By_Sample_ID_button.Enabled = False
        Review_Sort_By_Sample_ID_button_actions()
        Review_Sort_By_Sample_ID_button.Enabled = True
        Review_Sort_By_Sample_ID_button.Focus()
    End Sub

    Private Sub Review_Sort_By_Sample_ID_button_actions()
        Try
            Review_DataView.Sort = Review_DataTable.Columns(datatableCell_SAMPLE_ID).ColumnName _
                                 & ", " & Review_DataTable.Columns(datatableCell_ID).ColumnName _
                                 & ", " & Review_DataTable.Columns(datatableCell_RECMOD).ColumnName
        Catch ex As Exception
        End Try
    End Sub



    ' Review_Load_Data_File_button_Click - read data file into Review grid
    Private Sub Review_Load_Data_File_button_Click(sender As Object, e As EventArgs) Handles Review_Load_Data_File_button.Click
        Review_Load_Data_File_button.Enabled = False

        Review_Load_Data_File_label.BringToFront()
        Review_Load_Data_File_label.Visible = True
        application_doevents()

        Review_DataGridView_Fill()

        Review_ReSize_Columns_button_actions()

        Review_Show_Hide_ID(False)

        Review_Load_Data_File_label.Visible = False
        Review_Load_Data_File_label.SendToBack()

        Review_Load_Data_File_button.Enabled = True
    End Sub


#End Region '                                                                    Review_Buttons


#Region "Review_Fill" '                                                             Review_Fill

    'Review_DataGridView_Fill
    Private Function Review_DataGridView_Fill(Optional ByVal inputFilePath As String = "") As Integer

        If inputFilePath.Length <= 0 Then
            '  inputFilePath = dataDrive_Prime_DataFile_Paths(0)                            ' set default drive path
            inputFilePath = DataFileNameFullPath_c
        End If


        Dim i As Integer = 0

        Dim numrecords As Integer = -1                                           ' skip header {-1 instead of 0}

        Dim inputLine As String = ""
        Dim inputFieldValues() As String = Nothing


        '
        ' consider setting column widths, keeping an integer array of column widths
        ' change only columns that are wider after a Save operation
        ' use place holder with current saved record to get auto widths to apply to main
        '
        'Dim inputFieldPixelLengths() As Integer = Nothing
        'Dim inputFieldPixelLengths_Max_index As Integer = (Review_DataTable.Columns.Count - 1 - gridviewCell_SkipToDataCell)
        'Dim inputFieldPixelLengths_Max(inputFieldPixelLengths_Max_index) As Integer
        'For i = 0 To inputFieldPixelLengths_Max.GetUpperBound(0)
        '    inputFieldPixelLengths_Max(i) = 0
        'Next
        '
        '

        '                                                                     get record count

        Dim tempReadstream As System.IO.StreamReader = Nothing
        Dim tmp_line As String = ""
        Try
            tempReadstream = My.Computer.FileSystem.OpenTextFileReader(inputFilePath)
            Do While Not (tempReadstream.EndOfStream)                       ' loop through input file - fill datagridview - one row at a time
                tmp_line = tempReadstream.ReadLine()
                If Not (IsNothing(tmp_line)) Then
                    If tmp_line.Length > 0 Then
                        ' ??? *** geb *** ???
                        If (CInt(Split(tmp_line, vbTab).Length) - 1) > fdef_first_enum.field_Recmod Then
                            numrecords += 1
                        End If
                    End If
                End If
            Loop
            tempReadstream.Close()
        Catch ex As Exception
            Try
                tempReadstream.Close()
            Catch ex2 As Exception
            End Try
        End Try
        If numrecords < 1 Then Return numrecords : Exit Function

        '                                                                     fill  nix lookup & rows
        Dim nix_lookup(numrecords - 1) As String



        c_dasa_DataGridView.dasa_DataGridView_AutoSizing(Review_dataGridView, Review_dataGridView_row_height, False)

        c_dasa_DataGridView.dasa_DataGridView_SetDoubleBuffered(Review_dataGridView, False) '                prevents flickering on dataGridView during scrolling

        Review_dataGridView.DataSource = Review_DataView_placeholder

        For i = 0 To Review_dataGridView.ColumnCount - 1
            Review_dataGridView.Columns(i).HeaderCell.Style.BackColor = SystemColors.Control
            Review_dataGridView.Columns(i).AutoSizeMode = DataGridViewAutoSizeColumnMode.NotSet
        Next

        Review_DataView = Review_DataTable_placeholder.DefaultView

        Review_DataTable.Rows.Clear()                                    ' clear any existing rows

        Dim Review_DataTable_Row As DataRow = Review_DataTable.NewRow

        Dim datatableRowParamArray(Review_DataTable_Row.ItemArray.GetUpperBound(0)) As Object

        Dim datatableRowParamArray_blank(datatableRowParamArray.GetUpperBound(0)) As Object

        datatableRowParamArray_blank(datatableCell_nix) = False
        datatableRowParamArray_blank(datatableCell_rownum) = 0

        For i = 2 To datatableRowParamArray_blank.GetUpperBound(0)
            datatableRowParamArray_blank(i) = ""
        Next


        Review_dataGridView.SuspendLayout()

        Try
            tempReadstream = My.Computer.FileSystem.OpenTextFileReader(inputFilePath)
            tempReadstream.ReadLine() '                                      skip header line
            Dim rec_cnt_indx As Integer = -1
            Dim chk_integer As Integer = 0
            Do While Not (tempReadstream.EndOfStream)
                inputLine = tempReadstream.ReadLine()

                'If IsNothing(inputLine) Then Continue Do

                'If inputLine.Trim.Length <= 0 Then Continue Do

                'inputFieldValues = Split(inputLine, vbTab)

                '' ??? *** geb *** ???

                'If Not ((inputFieldValues.Length - 1) > fdef_first_enum.field_Recmod) Then Continue Do

                chk_integer = Synchronize_chk_input_data_line(inputFieldValues, inputLine)

                If chk_integer <> 0 Then Continue Do

                rec_cnt_indx += 1

                nix_lookup(rec_cnt_indx) = inputFieldValues(fdef_ord2(fdef_first_enum.field_ID)) + " " + inputFieldValues(fdef_ord2(fdef_first_enum.field_Recmod))

                Dim num_elements_to_copy As Integer = inputFieldValues.Length
                If num_elements_to_copy > (datatableRowParamArray.Length - 2) Then num_elements_to_copy = (datatableRowParamArray.Length - 2)

                datatableRowParamArray_blank.CopyTo(datatableRowParamArray, 0)
                Array.Copy(inputFieldValues, 0, datatableRowParamArray, 2, num_elements_to_copy)

                datatableRowParamArray(datatableCell_rownum) = rec_cnt_indx + 1
                datatableRowParamArray(datatableCell_nix) = False

                Review_DataTable.Rows.Add(datatableRowParamArray)

            Loop
            tempReadstream.Close()
        Catch ex As Exception
            Try
                tempReadstream.Close()
            Catch ex2 As Exception
            End Try
        End Try


        Dim nix_row_num(nix_lookup.GetUpperBound(0)) As Integer
        Dim nix(nix_lookup.GetUpperBound(0)) As Boolean

        For i = 0 To nix_row_num.GetUpperBound(0)
            nix_row_num(i) = i
            nix(i) = False
        Next

        Array.Sort(nix_lookup, nix_row_num)

        Dim nix_split() As String = Nothing
        Dim nix_next_split() As String = Nothing


        For i = 0 To nix_lookup.GetUpperBound(0)
            nix_split = Split(nix_lookup(i))

            If nix_split.Length > 1 Then
                If nix_split(1).IndexOf(recmod_DELETE_str) >= 0 Then
                    nix(i) = True
                End If
            End If

            If i <= (nix_lookup.GetUpperBound(0) - 1) Then
                nix_next_split = Split(nix_lookup(i + 1))
                If nix_split(0) = nix_next_split(0) Then nix(nix_row_num(i)) = True
            End If

        Next


        For i = 0 To Review_DataTable.Rows.Count - 1
            If nix(i) Then Review_DataTable.Rows(i).Item(datatableCell_nix) = True
        Next

        Review_DataView = Review_DataTable.DefaultView

        Review_dataGridView.SuspendLayout()

        ReviewDataViewGrid_Filter()

        Review_dataGridView.DataSource = Review_DataView

        'Review_DataGridView.AutoResizeRowHeadersWidth(DataGridViewRowHeadersWidthSizeMode.AutoSizeToAllHeaders)

        'Review_DataGridView.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells

        '  c_dasa_DataGridView.dasa_DataGridView_ColumnFixedSizing(Review_DataGridView)

        c_dasa_DataGridView.dasa_DataGridView_AutoSizing(Review_dataGridView, Review_dataGridView_row_height,
                                                         true_Enable_Normal__false_Disable_Faster:=False)
        c_dasa_DataGridView.dasa_DataGridView_SetDoubleBuffered(Review_dataGridView, True) '                prevents flickering on dataGridView during scrolling

        Review_GoTo_Last_Row()

        Review_dataGridView.ResumeLayout()

        application_doevents()

        Return numrecords
    End Function




#End Region '                                                                       Review_Fill


#Region "Review_Export" '                                                           Review_Export

    'Review_DataGridView_Export
    Public Function Review_DataGridView_Export(ByVal outputFilePath As String, Optional ByRef outputProgressbar As ProgressBar = Nothing) As Integer

        Review_DataGridView_Fill()

        If Review_DataTable.Rows.Count <= 0 Then
            MsgBox("No data found to export", MsgBoxStyle.Critical)
            Return 0
            Exit Function
        End If

        Review_Sort_By_Sample_ID_button_actions()

        Dim progressBarPassed As Boolean = False                                            ' initialize progress bar
        Dim progress_inc As Integer = 0
        If Not (IsNothing(outputProgressbar)) Then
            progressBarPassed = True
            outputProgressbar.Value = 0
            outputProgressbar.Maximum = Review_DataTable.Rows.Count - 1
            progress_inc = CInt(outputProgressbar.Maximum / 20.0#)
            If progress_inc < 1 Then progress_inc = 1
            application_doevents(doevents_true)
        End If

        Dim i As Integer = 0 : Dim j As Integer = 0
        Dim numRecords As Integer = 0
        Dim output_line As String = ""
        Dim outputFile As System.IO.StreamWriter = Nothing

        Try                                                                                 ' write output file
            ' OutputToFile_Marker *** have had rare troubles with unintentional truncating data
            '                     --- so use True = Append

            ' ************************************************************************
            '   APPEND:=TRUE
            ' ************************************************************************

            outputFile = My.Computer.FileSystem.OpenTextFileWriter(outputFilePath, append:=True)

            outputFile.WriteLine(DataFileHeader)

            Dim Review_DataTable_Columns_Count_less_one As Integer = Review_DataTable.Columns.Count - 1

            For i = 0 To Review_DataTable.Rows.Count - 1
                If progressBarPassed Then
                    If (i Mod progress_inc) = 0 Then
                        outputProgressbar.Value = i
                        application_doevents(doevents_true)
                        'c_ctrl_invoke.decoderRing_Set(outputProgressbar, c_ctrl_invoke.decoderRing_GetSet_ENUM.dr_Value_ProgressBar, i)
                    End If
                End If
                If CBool(Review_DataTable.Rows(i).Item(datatableCell_nix)) = False Then                              ' skip nixed records
                    If CStr(Review_DataTable.Rows(i).Item(datatableCell_RECMOD)).IndexOf(recmod_DELETE_str) < 0 Then
                        output_line = ""
                        For j = datatableCell_SkipToDataCell To Review_DataTable_Columns_Count_less_one
                            output_line += Review_DataTable.Rows(i).Item(j).ToString
                            If j < Review_DataTable_Columns_Count_less_one Then
                                output_line += vbTab
                            End If
                        Next
                        outputFile.WriteLine(output_line)
                        numRecords += 1
                    End If
                End If
            Next
            outputFile.Close()
        Catch ex As Exception
            Try
                If Not (IsNothing(outputFile)) Then
                    outputFile.Close()
                End If
            Catch ex2 As Exception
            End Try
        End Try

        If progressBarPassed Then
            outputProgressbar.Value = outputProgressbar.Maximum
            application_doevents(doevents_true)
        End If

        Return numRecords
    End Function

#End Region '                                                                     Review_Export


#Region "Review_Sort_Class" '                                                       Review_Sort_Class

    Private Class Review_DataGridView_RowComparer
        Implements System.Collections.IComparer

        Private sortByRowNum As Boolean = False
        Private sortByRecID As Boolean = True
        Private sortBySampleID As Boolean = False

        Private sortOrderModifier As Integer = 1

        Private sort_field_ID As Integer = 0 + gridviewCell_SkipToDataCell
        Private sort_field_Recmod As Integer = 1 + gridviewCell_SkipToDataCell
        Private sort_field_Sample_ID As Integer = 2 + gridviewCell_SkipToDataCell

        Public Sub New(Optional ByVal sortOrder As SortOrder = Windows.Forms.SortOrder.Ascending,
                       Optional ByVal rowNum_0_RecID_1_SampleID_2 As Integer = 1,
                       Optional ByVal field_ID As Integer = 0,
                       Optional ByVal field_Recmod As Integer = 1,
                       Optional ByVal field_Sample_ID As Integer = 2
                      )

            '
            ' example call:
            '               Review_DataGridView.Sort(New Review_DataGridView_RowComparer(sortOrder.Descending, rowNum_0_RecID_1_SampleID_2:=1))
            '

            If sortOrder = SortOrder.Descending Then
                sortOrderModifier = -1
            ElseIf sortOrder = SortOrder.Ascending Then
                sortOrderModifier = 1
            End If

            sortByRowNum = False
            sortByRecID = False
            sortBySampleID = False

            Select Case rowNum_0_RecID_1_SampleID_2

                Case 0 : sortByRowNum = True

                Case 1 : sortByRecID = True

                Case 2 : sortBySampleID = True

                Case Else : sortByRecID = True

            End Select

            sort_field_ID = field_ID + gridviewCell_SkipToDataCell
            sort_field_Recmod = field_Recmod + gridviewCell_SkipToDataCell
            sort_field_Sample_ID = field_Sample_ID + gridviewCell_SkipToDataCell
        End Sub


        Public Function Compare(ByVal x As Object, ByVal y As Object) As Integer _
            Implements System.Collections.IComparer.Compare

            '
            ' example call:
            '               Review_DataGridView.Sort(New Review_DataGridView_RowComparer(sortOrder.Descending, rowNum_0_RecID_1_SampleID_2:=1))
            '

            Dim DataGridViewRow1 As DataGridViewRow = CType(x, DataGridViewRow)
            Dim DataGridViewRow2 As DataGridViewRow = CType(y, DataGridViewRow)

            Dim CompareResult As Integer


            If sortByRecID Then

                ' Try to sort based on the record_ID column. 
                CompareResult = System.String.Compare(
                    DataGridViewRow1.Cells(sort_field_ID).Value.ToString(),
                    DataGridViewRow2.Cells(sort_field_ID).Value.ToString())

                ' If the record_IDs are equal, sort based on the RECMOD. 
                If CompareResult = 0 Then
                    CompareResult = System.String.Compare(
                        DataGridViewRow1.Cells(sort_field_Recmod).Value.ToString(),
                        DataGridViewRow2.Cells(sort_field_Recmod).Value.ToString())
                End If

            ElseIf sortBySampleID Then

                ' Try to sort based on the Sample_ID column. 
                CompareResult = System.String.Compare(
                    DataGridViewRow1.Cells(sort_field_Sample_ID).Value.ToString(),
                    DataGridViewRow2.Cells(sort_field_Sample_ID).Value.ToString())

                ' If the Sample_IDs are equal, sort based on the record_ID. 
                If CompareResult = 0 Then
                    CompareResult = System.String.Compare(
                        DataGridViewRow1.Cells(sort_field_ID).Value.ToString(),
                        DataGridViewRow2.Cells(sort_field_ID).Value.ToString())
                End If

                ' If the record_IDs are equal, sort based on the RECMOD. 
                If CompareResult = 0 Then
                    CompareResult = System.String.Compare(
                        DataGridViewRow1.Cells(sort_field_Recmod).Value.ToString(),
                        DataGridViewRow2.Cells(sort_field_Recmod).Value.ToString())
                End If

            Else ' sortByRowNum - old school optimization says put least used options at bottom - since this is a sort compare - maybe helps a little

                ' Try to sort based on the row number in row header field - sometimes dicey. 

                'CompareResult = System.String.Compare(
                '    If(DataGridViewRow1.HeaderCell.Value IsNot Nothing, DataGridViewRow1.HeaderCell.Value.ToString, ""), _
                '    If(DataGridViewRow1.HeaderCell.Value IsNot Nothing, DataGridViewRow2.HeaderCell.Value.ToString, ""))


                CompareResult = System.String.Compare(
                    DataGridViewRow1.Cells(gridviewCell_rownum).Value.ToString,
                    DataGridViewRow2.Cells(gridviewCell_rownum).Value.ToString)

            End If


            Return CompareResult * sortOrderModifier
        End Function
    End Class

#End Region '                                                                 Review_Sort_Class


#End Region '                                                            tab_Review - Review_DataGridView - Export Data


#Region "Util" '                                                        Util


#Region "Util --- GetAsyncKeyState"

    '
    ' http://www.pinvoke.net/default.aspx/user32.GetAsyncKeyState
    '
    '

    'http://www.pinvoke.net/default.aspx/user32.GetAsyncKeyState
    <Runtime.InteropServices.DllImport("user32.dll")>
    Shared Function GetAsyncKeyState(ByVal vKey As System.Windows.Forms.Keys) As Short
    End Function


    'http://www.pinvoke.net/default.aspx/user32.GetAsyncKeyState
    <Runtime.InteropServices.DllImport("user32.dll")>
    Shared Function GetAsyncKeyState(ByVal vKey As Integer) As Short
    End Function



    Public Function GetAsyncKeyboardState_AnythingIsCurrentlyPressed() As Boolean
        Dim result As Boolean = False

        For i As Integer = 0 To windowsKeys_nums.GetUpperBound(0)
            If GetAsyncKeyState(windowsKeys_nums(i)) >= 1 Then
                result = True
                Exit For
            End If
        Next

        Return result
    End Function

    Private windowsKeys_nums() As Integer = [Enum].GetNames(GetType(windowsKeys_enum)) _
                                                         .Select((Function(p) CInt(Replace(p, "e_", "", 1, 1).Trim()))) _
                                                         .Where(Function(p) Not (p = 0)).ToArray()
    Enum windowsKeys_enum
        'e_0   ' No key pressed.
        e_1   ' The left mouse button.
        e_2   ' The right mouse button.
        e_3   ' The CANCEL key.
        e_4   ' The middle mouse button (three-button mouse).
        e_5   ' The first x mouse button (five-button mouse).
        e_6   ' The second x mouse button (five-button mouse).
        e_8   ' The BACKSPACE key.
        e_9   ' The TAB key.
        e_10   ' The LINEFEED key.
        e_12   ' The CLEAR key.
        e_13   ' The ENTER key.
        e_16   ' The SHIFT key.
        e_17   ' The CTRL key.
        e_18   ' The ALT key.
        e_19   ' The PAUSE key.
        e_20   ' The CAPS LOCK key.
        e_21   ' The IME Kana mode key.
        e_23   ' The IME Junja mode key.
        e_24   ' The IME final mode key.
        e_25   ' The IME Kanji mode key.
        e_27   ' The ESC key.
        e_28   ' The IME convert key.
        e_29   ' The IME nonconvert key.
        e_30   ' The IME accept key, replaces IMEAceept.
        e_31   ' The IME mode change key.
        e_32   ' The SPACEBAR key.
        e_33   ' The PAGE UP key.
        e_34   ' The PAGE DOWN key.
        e_35   ' The END key.
        e_36   ' The HOME key.
        e_37   ' The LEFT ARROW key.
        e_38   ' The UP ARROW key.
        e_39   ' The RIGHT ARROW key.
        e_40   ' The DOWN ARROW key.
        e_41   ' The SELECT key.
        e_42   ' The PRINT key.
        e_43   ' The EXECUTE key.
        e_44   ' The PRINT SCREEN key.
        e_45   ' The INS key.
        e_46   ' The DEL key.
        e_47   ' The HELP key.
        e_48   ' The 0 key.
        e_49   ' The 1 key.
        e_50   ' The 2 key.
        e_51   ' The 3 key.
        e_52   ' The 4 key.
        e_53   ' The 5 key.
        e_54   ' The 6 key.
        e_55   ' The 7 key.
        e_56   ' The 8 key.
        e_57   ' The 9 key.
        e_65   ' The A key.
        e_66   ' The B key.
        e_67   ' The C key.
        e_68   ' The D key.
        e_69   ' The E key.
        e_70   ' The F key.
        e_71   ' The G key.
        e_72   ' The H key.
        e_73   ' The I key.
        e_74   ' The J key.
        e_75   ' The K key.
        e_76   ' The L key.
        e_77   ' The M key.
        e_78   ' The N key.
        e_79   ' The O key.
        e_80   ' The P key.
        e_81   ' The Q key.
        e_82   ' The R key.
        e_83   ' The S key.
        e_84   ' The T key.
        e_85   ' The U key.
        e_86   ' The V key.
        e_87   ' The W key.
        e_88   ' The X key.
        e_89   ' The Y key.
        e_90   ' The Z key.
        e_91   ' The left Windows logo key (Microsoft Natural Keyboard).
        e_92   ' The right Windows logo key (Microsoft Natural Keyboard).
        e_93   ' The application key (Microsoft Natural Keyboard).
        e_95   ' The computer sleep key.
        e_96   ' The 0 key on the numeric keypad.
        e_97   ' The 1 key on the numeric keypad.
        e_98   ' The 2 key on the numeric keypad.
        e_99   ' The 3 key on the numeric keypad.
        e_100   ' The 4 key on the numeric keypad.
        e_101   ' The 5 key on the numeric keypad.
        e_102   ' The 6 key on the numeric keypad.
        e_103   ' The 7 key on the numeric keypad.
        e_104   ' The 8 key on the numeric keypad.
        e_105   ' The 9 key on the numeric keypad.
        e_106   ' The multiply key.
        e_107   ' The add key.
        e_108   ' The separator key.
        e_109   ' The subtract key.
        e_110   ' The decimal key.
        e_111   ' The divide key.
        e_112   ' The F1 key.
        e_113   ' The F2 key.
        e_114   ' The F3 key.
        e_115   ' The F4 key.
        e_116   ' The F5 key.
        e_117   ' The F6 key.
        e_118   ' The F7 key.
        e_119   ' The F8 key.
        e_120   ' The F9 key.
        e_121   ' The F10 key.
        e_122   ' The F11 key.
        e_123   ' The F12 key.
        e_124   ' The F13 key.
        e_125   ' The F14 key.
        e_126   ' The F15 key.
        e_127   ' The F16 key.
        e_128   ' The F17 key.
        e_129   ' The F18 key.
        e_130   ' The F19 key.
        e_131   ' The F20 key.
        e_132   ' The F21 key.
        e_133   ' The F22 key.
        e_134   ' The F23 key.
        e_135   ' The F24 key.
        e_144   ' The NUM LOCK key.
        e_145   ' The SCROLL LOCK key.
        e_160   ' The left SHIFT key.
        e_161   ' The right SHIFT key.
        e_162   ' The left CTRL key.
        e_163   ' The right CTRL key.
        e_164   ' The left ALT key.
        e_165   ' The right ALT key.
        e_166   ' The browser back key (Windows 2000 or later).
        e_167   ' The browser forward key (Windows 2000 or later).
        e_168   ' The browser refresh key (Windows 2000 or later).
        e_169   ' The browser stop key (Windows 2000 or later).
        e_170   ' The browser search key (Windows 2000 or later).
        e_171   ' The browser favorites key (Windows 2000 or later).
        e_172   ' The browser home key (Windows 2000 or later).
        e_173   ' The volume mute key (Windows 2000 or later).
        e_174   ' The volume down key (Windows 2000 or later).
        e_175   ' The volume up key (Windows 2000 or later).
        e_176   ' The media next track key (Windows 2000 or later).
        e_177   ' The media previous track key (Windows 2000 or later).
        e_178   ' The media Stop key (Windows 2000 or later).
        e_179   ' The media play pause key (Windows 2000 or later).
        e_180   ' The launch mail key (Windows 2000 or later).
        e_181   ' The select media key (Windows 2000 or later).
        e_182   ' The start application one key (Windows 2000 or later).
        e_183   ' The start application two key (Windows 2000 or later).
        e_186   ' The OEM Semicolon key on a US standard keyboard (Windows 2000 or later).
        e_187   ' The OEM plus key on any country/region keyboard (Windows 2000 or later).
        e_188   ' The OEM comma key on any country/region keyboard (Windows 2000 or later).
        e_189   ' The OEM minus key on any country/region keyboard (Windows 2000 or later).
        e_190   ' The OEM period key on any country/region keyboard (Windows 2000 or later).
        e_191   ' The OEM question mark key on a US standard keyboard (Windows 2000 or later).
        e_192   ' The OEM tilde key on a US standard keyboard (Windows 2000 or later).
        e_219   ' The OEM open bracket key on a US standard keyboard (Windows 2000 or later).
        e_220   ' The OEM pipe key on a US standard keyboard (Windows 2000 or later).
        e_221   ' The OEM close bracket key on a US standard keyboard (Windows 2000 or later).
        e_222   ' The OEM singled/double quote key on a US standard keyboard (Windows 2000 or later).
        e_223   ' The OEM 8 key.
        e_226   ' The OEM 102 key.
        e_229   ' The PROCESS KEY key.
        e_231   ' Used to pass Unicode characters as if they were keystrokes. The Packet key value is the low word of a 32-bit virtual-key value used for non-keyboard input methods.
        e_246   ' The ATTN key.
        e_247   ' The CRSEL key.
        e_248   ' The EXSEL key.
        e_249   ' The ERASE EOF key.
        e_250   ' The PLAY key.
        e_251   ' The ZOOM key.
        e_252   ' A constant reserved for future use.
        e_253   ' The PA1 key.
        e_254   ' The CLEAR key.
        e_65535   ' The bitmask to extract a key code from a key value.
        e_65536   ' The SHIFT modifier key.
        e_131072   ' The CTRL modifier key.
        e_262144   ' The ALT modifier key.
    End Enum



#End Region


#Region "Util --- GetKeyboardState"



    <Runtime.InteropServices.DllImport("user32.dll")>
    Shared Function GetKeyState(ByVal vKey As System.Windows.Forms.Keys) As Short
    End Function



    '
    '  http://www.pinvoke.net/default.aspx/user32.GetKeyboardState
    '
    '



    'http://www.pinvoke.net/default.aspx/user32.GetKeyboardState
    <Runtime.InteropServices.DllImport("user32.dll")>
    Shared Function GetKeyboardState(ByVal keyState() As Byte) As Boolean
    End Function


    Public Function GetKeyboardState_AnyKeyIsCurrentlyPressed() As Boolean
        Dim result As Boolean = False

        Dim keyState = New Byte(256) {}
        Dim keyState_result As Boolean = GetKeyboardState(keyState)

        If keyState_result = True Then
            For i As Integer = 0 To 256
                If keyState(i) = 1 Then
                    result = True
                    Exit For
                End If
            Next
        Else
            result = False
        End If

        Return result
    End Function
#End Region


#Region "Util --- Set Scroll Lock / Caps Lock"

    '
    '  http://www.vbforums.com/showthread.php?537891-Toggle(Turn-On-Off)-Caps-Lock-Num-Lock-Scroll-Lock-keys
    '
    '
    Private Declare Sub keybd_event Lib "user32" (
        ByVal bVk As Byte,
        ByVal bScan As Byte,
        ByVal dwFlags As Integer,
        ByVal dwExtraInfo As Integer
    )
    Private Const VK_SCROLL As Integer = &H91
    Private Const VK_CAPITAL As Integer = &H14
    Private Const VK_NUMLOCK As Integer = &H90
    Private Const KEYEVENTF_EXTENDEDKEY As Integer = &H1
    Private Const KEYEVENTF_KEYUP As Integer = &H2

    Private SetScrollock_active As Boolean = False
    Private Sub SetScrollock(ByVal ONtrue_OFFfalse As Boolean)
        If Form__main_init_in_progress() Then Exit Sub

        If SetScrollock_active Then Exit Sub

        SetScrollock_active = True

        If My.Computer.Keyboard.ScrollLock Then
            If ONtrue_OFFfalse = False Then
                'SendKeys.Send("{SCROLLLOCK}")
                ' Toggle Scroll Lock
                keybd_event(VK_SCROLL, &H45, KEYEVENTF_EXTENDEDKEY Or 0, 0) '               Simulate the Key Press
                keybd_event(VK_SCROLL, &H45, KEYEVENTF_EXTENDEDKEY Or KEYEVENTF_KEYUP, 0) ' Simulate the Key Release
            End If
        Else
            If ONtrue_OFFfalse = True Then
                'SendKeys.Send("{SCROLLLOCK}")
                ' Toggle Scroll Lock
                keybd_event(VK_SCROLL, &H45, KEYEVENTF_EXTENDEDKEY Or 0, 0) '               Simulate the Key Press
                keybd_event(VK_SCROLL, &H45, KEYEVENTF_EXTENDEDKEY Or KEYEVENTF_KEYUP, 0) ' Simulate the Key Release
            End If
        End If

        SetScrollock_active = False
    End Sub

    Private SetCAPSlock_active As Boolean = False
    Private Sub SetCAPSlock(ByVal ONtrue_OFFfalse As Boolean)
        If My.Computer.Keyboard.CapsLock = ONtrue_OFFfalse Then Exit Sub
        SetCAPSlock_active = True
        ' Toggle CAPSlock Lock
        keybd_event(VK_CAPITAL, &H45, KEYEVENTF_EXTENDEDKEY Or 0, 0) '               Simulate the Key Press
        keybd_event(VK_CAPITAL, &H45, KEYEVENTF_EXTENDEDKEY Or KEYEVENTF_KEYUP, 0) ' Simulate the Key Release
        SetCAPSlock_active = False
    End Sub

    Private SetNumlock_active As Boolean = False
    Private Sub SetNumlock(ByVal ONtrue_OFFfalse As Boolean)
        If My.Computer.Keyboard.NumLock = ONtrue_OFFfalse Then Exit Sub
        ' Toggle NUMlock Lock
        SetNumlock_active = True
        keybd_event(VK_NUMLOCK, &H45, KEYEVENTF_EXTENDEDKEY Or 0, 0) '               Simulate the Key Press
        keybd_event(VK_NUMLOCK, &H45, KEYEVENTF_EXTENDEDKEY Or KEYEVENTF_KEYUP, 0) ' Simulate the Key Release
        SetNumlock_active = False
    End Sub


#End Region


#End Region '                                                                  Util






    ' ================================================================
    '                   Project Particulars
    ' ================================================================



#Region "CommonTailored Calls" '                                        CommonTailored Calls

    Private Sub CommonTailored_Field_Editor_save()
        CommonTailored_zctrl()
        CommonTailored_fctrl()
        CommonTailored_VIE_Mark_Strata_init()
        CommonTailored_vie_fctrl()
        CommonTailored_Init_Beyond_Declarative()
        CommonTailored_set_GUI_Defaults_and_Inits()
    End Sub



    Private Sub CommonTailored_zctrl()
        Select Case Projects_indx
            Case Projects_enum.e_AGFD_HP

            Case Projects_enum.e_AGG_HP

            Case Projects_enum.e_AGG_SN

            Case Projects_enum.e_FWS_LCR
                FWS_LCR_zctrl()
            Case Projects_enum.e_JCM_LCR
                JCM_LCR_zctrl()
            Case Projects_enum.e_JCM_MAIN
                JCM_MAIN_zctrl()
            Case Projects_enum.e_TRGD
                TRGD_zctrl()
        End Select
    End Sub


    Private Sub CommonTailored_fctrl()
        Select Case Projects_indx
            Case Projects_enum.e_AGFD_EF
                AGFD_EF_fctrl()
            Case Projects_enum.e_AGFD_HP
                AGFD_HP_fctrl()
            Case Projects_enum.e_AGG_HP
                AGG_SN_HP_fctrl()
            Case Projects_enum.e_AGG_SN
                AGG_SN_HP_fctrl()
            Case Projects_enum.e_FWS_LCR
                FWS_LCR_fctrl()
            Case Projects_enum.e_JCM_LCR
                JCM_LCR_fctrl()
            Case Projects_enum.e_JCM_MAIN
                JCM_MAIN_fctrl()
            Case Projects_enum.e_TRGD
                TRGD_fctrl()
        End Select
    End Sub


    Private Sub CommonTailored_VIE_Mark_Strata_init()
        Select Case Projects_indx
            Case Projects_enum.e_AGFD_HP
                VIE_include_Camp_Gear = False
                VIE_tag_field_str_Species = "field_Species"
                VIE_tag_field_str_Length = "field_Total_Length"
                VIE_Mark_Strata_tab = tab_index_enum.e_VIE
            Case Projects_enum.e_AGG_HP
                VIE_include_Camp_Gear = False
                VIE_tag_field_str_Species = "field_Species"
                VIE_tag_field_str_Length = "field_Total_Length"
                VIE_Mark_Strata_tab = tab_index_enum.e_VIE
            Case Projects_enum.e_AGG_SN
                VIE_include_Camp_Gear = False
                VIE_tag_field_str_Species = "field_Species"
                VIE_tag_field_str_Length = "field_Total_Length"
                VIE_Mark_Strata_tab = tab_index_enum.e_VIE
            Case Projects_enum.e_FWS_LCR
                VIE_include_Camp_Gear = False
                VIE_tag_field_str_Species = "field_Species"
                VIE_tag_field_str_Length = "field_Total_Length"
                VIE_Mark_Strata_tab = tab_index_enum.e_VIE
            Case Projects_enum.e_JCM_LCR
                VIE_include_Camp_Gear = True
                VIE_tag_field_str_Camp = "field_SubReach"
                VIE_tag_field_str_Gear = "field_Site_ID_Gear"
                VIE_tag_field_str_Species = "field_Species"
                VIE_tag_field_str_Length = "field_Total_Length"
                VIE_Mark_Strata_tab = tab_index_enum.e_Specimen
            Case Projects_enum.e_JCM_MAIN
                VIE_include_Camp_Gear = False
                VIE_tag_field_str_Species = "field_Species"
                VIE_tag_field_str_Length = "field_Total_Length"
                VIE_Mark_Strata_tab = tab_index_enum.e_VIE
            Case Projects_enum.e_TRGD
                VIE_include_Camp_Gear = False
                VIE_tag_field_str_Species = "field_Species"
                VIE_tag_field_str_Length = "field_Total_Length"
                VIE_Mark_Strata_tab = tab_index_enum.e_VIE
        End Select
    End Sub


    Private Sub CommonTailored_vie_fctrl()
        Select Case Projects_indx
            Case Projects_enum.e_AGFD_HP
                VIE_include_Camp_Gear = False
            Case Projects_enum.e_AGG_HP
                VIE_include_Camp_Gear = False
            Case Projects_enum.e_AGG_SN
                VIE_include_Camp_Gear = False
            Case Projects_enum.e_FWS_LCR
                VIE_include_Camp_Gear = False
            Case Projects_enum.e_JCM_LCR
                VIE_include_Camp_Gear = True
            Case Projects_enum.e_JCM_MAIN
                VIE_include_Camp_Gear = False
            Case Projects_enum.e_TRGD
                VIE_include_Camp_Gear = False
        End Select
    End Sub


    Private Sub CommonTailored_VIE_Mark_Strata_suggest_test(Optional sender As System.Object = Nothing, Optional e As System.EventArgs = Nothing)
        Select Case Projects_indx
            Case Projects_enum.e_AGFD_HP
                CommonTailored_VIE_Mark_Strata_suggest_test_helper()
            Case Projects_enum.e_AGG_HP
                CommonTailored_VIE_Mark_Strata_suggest_test_helper()
            Case Projects_enum.e_AGG_SN
                CommonTailored_VIE_Mark_Strata_suggest_test_helper()
            Case Projects_enum.e_FWS_LCR
                CommonTailored_VIE_Mark_Strata_suggest_test_helper()
            Case Projects_enum.e_JCM_LCR
                CommonTailored_VIE_Mark_Strata_suggest_test_helper()
            Case Projects_enum.e_JCM_MAIN
                CommonTailored_VIE_Mark_Strata_suggest_test_helper()
            Case Projects_enum.e_TRGD
                CommonTailored_VIE_Mark_Strata_suggest_test_helper()
        End Select
    End Sub
    Private Sub CommonTailored_VIE_Mark_Strata_suggest_test_helper()

        Dim Species As String = ""
        'Try
        '    Dim Species_tmp() As String = Split(fctrl(VIE_fctrl_Species_indx).ctl_ComboBox_dasa.SelectedItem.ToString.Trim, " ")
        '    Species = Species_tmp(0).Trim
        'Catch ex As Exception
        'End Try
        Try
            If VIE_fctrl_Species_lu_OK Then
                If fctrl(VIE_fctrl_Species_indx).ctl_ComboBox_dasa.SelectedIndex >= 0 Then
                    If fctrl(VIE_fctrl_Species_indx).ctl_ComboBox_dasa.SelectedIndex <= VIE_fctrl_Species_lu.GetUpperBound(0) Then
                        Species = VIE_fctrl_Species_lu(fctrl(VIE_fctrl_Species_indx).ctl_ComboBox_dasa.SelectedIndex)
                    End If
                End If
            End If
        Catch ex As Exception
        End Try

        Dim Total_Length As String = ""
        Try
            If VIE_fctrl_Length_indx >= 0 Then
                Total_Length = fctrl(VIE_fctrl_Length_indx).Ctrl.Text.Trim
            End If
        Catch ex As Exception
        End Try


        Dim Camp As String = ""
        Dim Gear As String = ""
        If VIE_include_Camp_Gear Then
            Try
                If VIE_fctrl_Camp_lu_OK Then
                    Camp = VIE_fctrl_Camp_lu(fctrl(VIE_fctrl_Camp_indx).ctl_ComboBox_dasa.SelectedIndex)
                End If
                If VIE_fctrl_Gear_lu_OK Then
                    Gear = VIE_fctrl_Gear_lu(fctrl(VIE_fctrl_Gear_indx).ctl_ComboBox_dasa.SelectedIndex)
                End If
            Catch ex As Exception
            End Try
        End If


        VIE_Mark_Strata_chk(Camp:=Camp,
                            Gear:=Gear,
                            Species:=Species,
                            Total_Length:=Total_Length,
                            Camp_changed:=False,
                            Gear_changed:=False,
                            Species_changed:=False,
                            Total_Length_changed:=False)

    End Sub


    Private Sub CommonTailored_Init_Beyond_Declarative()
        Select Case Projects_indx
            Case Projects_enum.e_AGFD_HP
                AGFD_HP_Init_Beyond_Declarative()
            Case Projects_enum.e_AGG_HP
                AGG_SN_HP_Init_Beyond_Declarative()
            Case Projects_enum.e_AGG_SN
                AGG_SN_HP_Init_Beyond_Declarative()
            Case Projects_enum.e_FWS_LCR
                FWS_LCR_Init_Beyond_Declarative()
            Case Projects_enum.e_JCM_LCR
                JCM_LCR_Init_Beyond_Declarative()
            Case Projects_enum.e_JCM_MAIN
                JCM_MAIN_Init_Beyond_Declarative()
            Case Projects_enum.e_TRGD
                TRGD_Init_Beyond_Declarative()
        End Select
    End Sub


    Private Sub CommonTailored_set_GUI_Defaults_and_Inits()
        Select Case Projects_indx
            Case Projects_enum.e_AGFD_HP

            Case Projects_enum.e_AGG_HP

            Case Projects_enum.e_AGG_SN

            Case Projects_enum.e_FWS_LCR
                FWS_LCR_set_GUI_Defaults_and_Inits()
            Case Projects_enum.e_JCM_LCR
                JCM_LCR_set_GUI_Defaults_and_Inits()
            Case Projects_enum.e_JCM_MAIN
                JCM_MAIN_set_GUI_Defaults_and_Inits()
            Case Projects_enum.e_TRGD
                TRGD_set_GUI_Defaults_and_Inits()
        End Select
    End Sub



    Private Sub CommonTailored_input_TextChanged_Pre_chkFields(Optional sender As System.Object = Nothing, Optional e As System.EventArgs = Nothing)
        Select Case Projects_indx
            Case Projects_enum.e_AGFD_HP

            Case Projects_enum.e_AGG_HP

            Case Projects_enum.e_AGG_SN

            Case Projects_enum.e_FWS_LCR
                FWS_LCR_input_TextChanged_Pre_chkFields(sender, e)
            Case Projects_enum.e_JCM_LCR
                JCM_LCR_input_TextChanged_Pre_chkFields(sender, e)
            Case Projects_enum.e_JCM_MAIN
                JCM_MAIN_input_TextChanged_Pre_chkFields(sender, e)
            Case Projects_enum.e_TRGD
                TRGD_input_TextChanged_Pre_chkFields(sender, e)
        End Select
    End Sub


    Private Sub CommonTailored_chkFields(Optional sender As System.Object = Nothing, Optional e As System.EventArgs = Nothing)
        Select Case Projects_indx
            Case Projects_enum.e_AGFD_HP

            Case Projects_enum.e_AGG_HP

            Case Projects_enum.e_AGG_SN

            Case Projects_enum.e_FWS_LCR
                FWS_LCR_chkFields(sender, e)
            Case Projects_enum.e_JCM_LCR
                JCM_LCR_chkFields(sender, e)
            Case Projects_enum.e_JCM_MAIN
                JCM_MAIN_chkFields(sender, e)
            Case Projects_enum.e_TRGD
                TRGD_chkFields(sender, e)
        End Select
    End Sub


    Private Sub CommonTailored_Save_Button_actions(Optional ByVal SaveDateTime As Date = sys_default_date)
        Select Case Projects_indx
            Case Projects_enum.e_AGFD_HP

            Case Projects_enum.e_AGG_HP

            Case Projects_enum.e_AGG_SN

            Case Projects_enum.e_FWS_LCR
                FWS_LCR_Save_Button_actions(SaveDateTime)
            Case Projects_enum.e_JCM_LCR
                JCM_LCR_Save_Button_actions(SaveDateTime)
            Case Projects_enum.e_JCM_MAIN
                JCM_MAIN_Save_Button_actions(SaveDateTime)
            Case Projects_enum.e_TRGD
                TRGD_Save_Button_actions(SaveDateTime)
        End Select
    End Sub


    Private Sub CommonTailored_Keyboard_Intercept_actions_F8(Optional sender As Object = Nothing, Optional e As System.Windows.Forms.KeyEventArgs = Nothing)

        keyboard_drain(KeyCode_last)

        If VIE_Mark_Strata_exists Then
            If main__tabcontrol_TabPages_LastFocused = VIE_Mark_Strata_tab Then
                If e.Shift = False Then
                    VIE_Add_Mark_Strata_button_actions()
                Else
                    VIE_Remove_Mark_Strata_zbtn_actions()
                End If
            End If
        End If

        Select Case Projects_indx
            Case Projects_enum.e_AGFD_HP

            Case Projects_enum.e_AGG_HP

            Case Projects_enum.e_AGG_SN

            Case Projects_enum.e_FWS_LCR
                FWS_LCR_Keyboard_Intercept_actions_F8(sender, e)
            Case Projects_enum.e_JCM_LCR
                JCM_LCR_Keyboard_Intercept_actions_F8(sender, e)
            Case Projects_enum.e_JCM_MAIN
                JCM_MAIN_Keyboard_Intercept_actions_F8(sender, e)
            Case Projects_enum.e_TRGD
                TRGD_Keyboard_Intercept_actions_F8(sender, e)
        End Select
    End Sub


    Private Sub CommonTailored_main__tabcontrol_SelectedIndexChanged(Optional sender As Object = Nothing, Optional e As EventArgs = Nothing)
        Select Case Projects_indx
            Case Projects_enum.e_AGFD_HP
                AGFD_HP_main__tabcontrol_SelectedIndexChanged(Site_label, sender, e)
            Case Projects_enum.e_AGG_HP
                AGG_SN_HP_main__tabcontrol_SelectedIndexChanged(Site_label, sender, e)
            Case Projects_enum.e_AGG_SN
                AGG_SN_HP_main__tabcontrol_SelectedIndexChanged(Site_label, sender, e)
            Case Projects_enum.e_FWS_LCR
                FWS_LCR_main__tabcontrol_SelectedIndexChanged(Site_label, sender, e)
            Case Projects_enum.e_JCM_LCR
                JCM_LCR_main__tabcontrol_SelectedIndexChanged(Site_label, sender, e)
            Case Projects_enum.e_JCM_MAIN
                JCM_MAIN_main__tabcontrol_SelectedIndexChanged(Site_label, sender, e)
            Case Projects_enum.e_TRGD
                TRGD_main__tabcontrol_SelectedIndexChanged(Site_label, sender, e)
        End Select
    End Sub



    Private Sub CommonTailored_PitTagHistory_Hit(Optional Ytrue_Nfalse As Boolean = True)
        Select Case Projects_indx
            Case Projects_enum.e_AGFD_HP

            Case Projects_enum.e_AGG_HP

            Case Projects_enum.e_AGG_SN

            Case Projects_enum.e_FWS_LCR

            Case Projects_enum.e_JCM_LCR

            Case Projects_enum.e_JCM_MAIN
                JCM_MAIN_PitTagHistory_Hit(Ytrue_Nfalse)
            Case Projects_enum.e_TRGD
                TRGD_PitTagHistory_Hit(Ytrue_Nfalse)
        End Select
    End Sub



    Private Sub CommonTailored_New_Tag()
        Select Case Projects_indx
            Case Projects_enum.e_AGFD_HP

            Case Projects_enum.e_AGG_HP

            Case Projects_enum.e_AGG_SN

            Case Projects_enum.e_FWS_LCR

            Case Projects_enum.e_JCM_LCR

            Case Projects_enum.e_JCM_MAIN
                JCM_MAIN_New_Tag()
            Case Projects_enum.e_TRGD
                TRGD_New_Tag()
        End Select
    End Sub




    Private Sub CommonTailored_Clear_Tag()
        Select Case Projects_indx
            Case Projects_enum.e_AGFD_HP

            Case Projects_enum.e_AGG_HP

            Case Projects_enum.e_AGG_SN

            Case Projects_enum.e_FWS_LCR

            Case Projects_enum.e_JCM_LCR

            Case Projects_enum.e_JCM_MAIN
                JCM_MAIN_Clear_Tag()
            Case Projects_enum.e_TRGD
                TRGD_Clear_Tag()
        End Select
    End Sub


    Private Sub CommonTailored_Clear_Sample()
        Select Case Projects_indx
            Case Projects_enum.e_AGFD_HP

            Case Projects_enum.e_AGG_HP

            Case Projects_enum.e_AGG_SN

            Case Projects_enum.e_FWS_LCR

            Case Projects_enum.e_JCM_LCR

            Case Projects_enum.e_JCM_MAIN
                JCM_MAIN_Clear_Sample()
            Case Projects_enum.e_TRGD
                TRGD_Clear_Sample()
        End Select
    End Sub


    Private Sub CommonTailored_Clear_Specimen()
        Select Case Projects_indx
            Case Projects_enum.e_AGFD_HP

            Case Projects_enum.e_AGG_HP

            Case Projects_enum.e_AGG_SN

            Case Projects_enum.e_FWS_LCR

            Case Projects_enum.e_JCM_LCR

            Case Projects_enum.e_JCM_MAIN
                JCM_MAIN_Clear_Specimen()
            Case Projects_enum.e_TRGD
                TRGD_Clear_Specimen()
        End Select
    End Sub





#End Region '                                                  CommonTailored Calls



#Region "AGFD_EF" '                                                   AGFD_EF


#Region "AGFD_EF_fctrl" '                                             AGFD_EF_fctrl

    Public AGFD_EF_field_s_Site_ID_textbox As TextBox = New TextBox
    Public AGFD_EF_field_s_Clipboard_combobox As ComboBox = New ComboBox
    Public AGFD_EF_field_s_RiverMile_textbox As TextBox = New TextBox
    Public AGFD_EF_field_s_Side_combobox As ComboBox = New ComboBox
    Public AGFD_EF_field_s_Set_Num_textbox As TextBox = New TextBox

    Public AGFD_EF_field_Total_Length_textbox As TextBox = New TextBox

    Public AGFD_EF_field_Sex_set_selected_index As Integer = -1
    Public AGFD_EF_field_Sex_indx As Integer = -1
    Public AGFD_EF_field_Sex_combobox As ComboBox = New ComboBox

    Public AGFD_EF_field_Sex_Cond_set_selected_index As Integer = -1
    Public AGFD_EF_field_Sex_Cond_indx As Integer = -1
    Public AGFD_EF_field_Sex_Cond_combobox As ComboBox = New ComboBox


    Private Sub AGFD_EF_fctrl()

        Dim indx As Integer = Array.IndexOf(fdef_str, "field_s_Site_ID")
        If indx >= 0 Then
            AGFD_EF_field_s_Site_ID_textbox = fctrl(indx).ctl_TextBox
            AddHandler AGFD_EF_field_s_Site_ID_textbox.LostFocus,
             AddressOf AGFD_EF_main__tabcontrol_SelectedIndexChanged_addHandler
        End If


        indx = Array.IndexOf(fdef_str, "field_s_Clipboard")
        If indx >= 0 Then
            AGFD_EF_field_s_Clipboard_combobox = fctrl(indx).ctl_ComboBox
            AddHandler AGFD_EF_field_s_Clipboard_combobox.LostFocus,
             AddressOf AGFD_EF_main__tabcontrol_SelectedIndexChanged_addHandler
        End If


        indx = Array.IndexOf(fdef_str, "field_s_RiverMile")
        If indx >= 0 Then
            AGFD_EF_field_s_RiverMile_textbox = fctrl(indx).ctl_TextBox
            AddHandler AGFD_EF_field_s_RiverMile_textbox.LostFocus,
             AddressOf AGFD_EF_main__tabcontrol_SelectedIndexChanged_addHandler
        End If


        indx = Array.IndexOf(fdef_str, "field_s_Side")
        If indx >= 0 Then
            AGFD_EF_field_s_Side_combobox = fctrl(indx).ctl_ComboBox
            AddHandler AGFD_EF_field_s_Side_combobox.LostFocus,
             AddressOf AGFD_EF_main__tabcontrol_SelectedIndexChanged_addHandler
        End If


        indx = Array.IndexOf(fdef_str, "field_s_Set_Num")
        If indx >= 0 Then
            AGFD_EF_field_s_Set_Num_textbox = fctrl(indx).ctl_TextBox
            AddHandler AGFD_EF_field_s_Set_Num_textbox.LostFocus,
             AddressOf AGFD_EF_main__tabcontrol_SelectedIndexChanged_addHandler
        End If


        indx = Array.IndexOf(fdef_str, "field_Total_Length")
        If indx >= 0 Then
            AGFD_EF_field_Total_Length_textbox = fctrl(indx).ctl_TextBox
        End If


        ' U (UNDETERMINED)
        AGFD_EF_field_Sex_set_selected_index = 0
        AGFD_EF_field_Sex_indx = Array.IndexOf(fdef_str, "field_Sex")
        If AGFD_EF_field_Sex_indx >= 0 Then
            AGFD_EF_field_Sex_combobox = fctrl(AGFD_EF_field_Sex_indx).ctl_ComboBox
            If Not (IsNothing(fctrl(AGFD_EF_field_Sex_indx).Combo_codes)) Then
                AGFD_EF_field_Sex_set_selected_index = Array.IndexOf(fctrl(AGFD_EF_field_Sex_indx).Combo_codes, "U")
                If AGFD_EF_field_Sex_set_selected_index < 0 Then AGFD_EF_field_Sex_set_selected_index = 0
            End If
        End If


        ' N (NOT RIPE)
        AGFD_EF_field_Sex_Cond_set_selected_index = 0
        AGFD_EF_field_Sex_Cond_indx = Array.IndexOf(fdef_str, "field_Sex_Cond")
        If AGFD_EF_field_Sex_indx >= 0 Then
            AGFD_EF_field_Sex_Cond_combobox = fctrl(AGFD_EF_field_Sex_indx).ctl_ComboBox
            If Not (IsNothing(fctrl(AGFD_EF_field_Sex_indx).Combo_codes)) Then
                AGFD_EF_field_Sex_Cond_set_selected_index = Array.IndexOf(fctrl(AGFD_EF_field_Sex_Cond_indx).Combo_codes, "N")
                If AGFD_EF_field_Sex_Cond_set_selected_index < 0 Then AGFD_EF_field_Sex_Cond_set_selected_index = 0
            End If
        End If

    End Sub




#Region "AGFD_EF_input_TextChanged_Pre_chkFields" '                              AGFD_EF_input_TextChanged_Pre_chkFields

    Public Sub AGFD_EF_input_TextChanged_Pre_chkFields(Optional sender As System.Object = Nothing, Optional e As System.EventArgs = Nothing)

        '  FWS_LCR_input_TextChanged_Pre_chkFields_VIE(sender, e)

    End Sub


#End Region '                                     AGFD_EF_input_TextChanged_Pre_chkFields


    Sub AGFD_EF_field_Total_Length_text_changed_addHandler(sender As Object, e As EventArgs)



    End Sub



#End Region '                                                       AGFD_EF_fctrl


#Region "AGFD_EF_Init_Beyond_Declarative" '                           AGFD_EF_Init_Beyond_Declarative

    Public Sub AGFD_EF_Init_Beyond_Declarative()


    End Sub

#End Region '                                     AGFD_EF_Init_Beyond_Declarative


#Region "AGFD_EF_main__tabcontrol_SelectedIndexChanged" '                         AGFD_EF_main__tabcontrol_SelectedIndexChanged


    Private Sub AGFD_EF_main__tabcontrol_SelectedIndexChanged_addHandler(sender As Object, e As EventArgs)
        AGFD_EF_main__tabcontrol_SelectedIndexChanged(Site_label)
    End Sub

    Public Sub AGFD_EF_main__tabcontrol_SelectedIndexChanged(ByRef Site_label As Label, Optional sender As Object = Nothing, Optional e As EventArgs = Nothing)
        Try
            Site_label.Text = "SiteID: " & AGFD_EF_field_s_Site_ID_textbox.Text &
                              "  boat: " & AGFD_EF_field_s_Clipboard_combobox.Text &
                              "  rm: " & AGFD_EF_field_s_RiverMile_textbox.Text &
                              "  side: " & AGFD_EF_field_s_Side_combobox.Text &
                              "  set: " & AGFD_EF_field_s_Set_Num_textbox.Text
        Catch ex As Exception
            Site_label.Text = ""
        End Try
    End Sub





#End Region '                       AGFD_EF_main__tabcontrol_SelectedIndexChanged


#End Region '                                                               AGFD_EF



#Region "AGFD_HP" '                                                   AGFD_HP


#Region "AGFD_HP_fctrl" '                                             AGFD_HP_fctrl

    Public AGFD_HP_field_s_Site_ID_textbox As TextBox = New TextBox
    Public AGFD_HP_field_s_Clipboard_combobox As ComboBox = New ComboBox
    Public AGFD_HP_field_s_RiverMile_textbox As TextBox = New TextBox
    Public AGFD_HP_field_s_Side_combobox As ComboBox = New ComboBox
    Public AGFD_HP_field_s_Set_Num_textbox As TextBox = New TextBox

    Public AGFD_HP_field_Total_Length_textbox As TextBox = New TextBox

    Public AGFD_HP_field_Sex_set_selected_index As Integer = -1
    Public AGFD_HP_field_Sex_indx As Integer = -1
    Public AGFD_HP_field_Sex_combobox As ComboBox = New ComboBox

    Public AGFD_HP_field_Sex_Cond_set_selected_index As Integer = -1
    Public AGFD_HP_field_Sex_Cond_indx As Integer = -1
    Public AGFD_HP_field_Sex_Cond_combobox As ComboBox = New ComboBox


    Private Sub AGFD_HP_fctrl()

        Dim indx As Integer = Array.IndexOf(fdef_str, "field_s_Site_ID")
        If indx >= 0 Then
            AGFD_HP_field_s_Site_ID_textbox = fctrl(indx).ctl_TextBox
            AddHandler AGFD_HP_field_s_Site_ID_textbox.LostFocus,
             AddressOf AGFD_HP_main__tabcontrol_SelectedIndexChanged_addHandler
        End If


        indx = Array.IndexOf(fdef_str, "field_s_Clipboard")
        If indx >= 0 Then
            AGFD_HP_field_s_Clipboard_combobox = fctrl(indx).ctl_ComboBox
            AddHandler AGFD_HP_field_s_Clipboard_combobox.LostFocus,
             AddressOf AGFD_HP_main__tabcontrol_SelectedIndexChanged_addHandler
        End If


        indx = Array.IndexOf(fdef_str, "field_s_RiverMile")
        If indx >= 0 Then
            AGFD_HP_field_s_RiverMile_textbox = fctrl(indx).ctl_TextBox
            AddHandler AGFD_HP_field_s_RiverMile_textbox.LostFocus,
             AddressOf AGFD_HP_main__tabcontrol_SelectedIndexChanged_addHandler
        End If


        indx = Array.IndexOf(fdef_str, "field_s_Side")
        If indx >= 0 Then
            AGFD_HP_field_s_Side_combobox = fctrl(indx).ctl_ComboBox
            AddHandler AGFD_HP_field_s_Side_combobox.LostFocus,
             AddressOf AGFD_HP_main__tabcontrol_SelectedIndexChanged_addHandler
        End If


        indx = Array.IndexOf(fdef_str, "field_s_Set_Num")
        If indx >= 0 Then
            AGFD_HP_field_s_Set_Num_textbox = fctrl(indx).ctl_TextBox
            AddHandler AGFD_HP_field_s_Set_Num_textbox.LostFocus,
             AddressOf AGFD_HP_main__tabcontrol_SelectedIndexChanged_addHandler
        End If


        indx = Array.IndexOf(fdef_str, "field_Total_Length")
        If indx >= 0 Then
            AGFD_HP_field_Total_Length_textbox = fctrl(indx).ctl_TextBox
        End If


        ' U (UNDETERMINED)
        AGFD_HP_field_Sex_set_selected_index = 0
        AGFD_HP_field_Sex_indx = Array.IndexOf(fdef_str, "field_Sex")
        If AGFD_HP_field_Sex_indx >= 0 Then
            AGFD_HP_field_Sex_combobox = fctrl(AGFD_HP_field_Sex_indx).ctl_ComboBox
            If Not (IsNothing(fctrl(AGFD_HP_field_Sex_indx).Combo_codes)) Then
                AGFD_HP_field_Sex_set_selected_index = Array.IndexOf(fctrl(AGFD_HP_field_Sex_indx).Combo_codes, "U")
                If AGFD_HP_field_Sex_set_selected_index < 0 Then AGFD_HP_field_Sex_set_selected_index = 0
            End If
        End If


        ' N (NOT RIPE)
        AGFD_HP_field_Sex_Cond_set_selected_index = 0
        AGFD_HP_field_Sex_Cond_indx = Array.IndexOf(fdef_str, "field_Sex_Cond")
        If AGFD_HP_field_Sex_indx >= 0 Then
            AGFD_HP_field_Sex_Cond_combobox = fctrl(AGFD_HP_field_Sex_indx).ctl_ComboBox
            If Not (IsNothing(fctrl(AGFD_HP_field_Sex_indx).Combo_codes)) Then
                AGFD_HP_field_Sex_Cond_set_selected_index = Array.IndexOf(fctrl(AGFD_HP_field_Sex_Cond_indx).Combo_codes, "N")
                If AGFD_HP_field_Sex_Cond_set_selected_index < 0 Then AGFD_HP_field_Sex_Cond_set_selected_index = 0
            End If
        End If

    End Sub




#Region "AGFD_HP_input_TextChanged_Pre_chkFields" '                              AGFD_HP_input_TextChanged_Pre_chkFields

    Public Sub AGFD_HP_input_TextChanged_Pre_chkFields(Optional sender As System.Object = Nothing, Optional e As System.EventArgs = Nothing)

        '  FWS_LCR_input_TextChanged_Pre_chkFields_VIE(sender, e)

    End Sub


#End Region '                                     AGFD_HP_input_TextChanged_Pre_chkFields


    Sub AGFD_HP_field_Total_Length_text_changed_addHandler(sender As Object, e As EventArgs)



    End Sub



#End Region '                                                       AGFD_HP_fctrl


#Region "AGFD_HP_Init_Beyond_Declarative" '                           AGFD_HP_Init_Beyond_Declarative

    Public Sub AGFD_HP_Init_Beyond_Declarative()


    End Sub

#End Region '                                     AGFD_HP_Init_Beyond_Declarative


#Region "AGFD_HP_main__tabcontrol_SelectedIndexChanged" '                         AGFD_HP_main__tabcontrol_SelectedIndexChanged


    Private Sub AGFD_HP_main__tabcontrol_SelectedIndexChanged_addHandler(sender As Object, e As EventArgs)
        AGFD_HP_main__tabcontrol_SelectedIndexChanged(Site_label)
    End Sub

    Public Sub AGFD_HP_main__tabcontrol_SelectedIndexChanged(ByRef Site_label As Label, Optional sender As Object = Nothing, Optional e As EventArgs = Nothing)
        Try
            Site_label.Text = "SiteID: " & AGFD_HP_field_s_Site_ID_textbox.Text &
                              "  boat: " & AGFD_HP_field_s_Clipboard_combobox.Text &
                              "  rm: " & AGFD_HP_field_s_RiverMile_textbox.Text &
                              "  side: " & AGFD_HP_field_s_Side_combobox.Text &
                              "  set: " & AGFD_HP_field_s_Set_Num_textbox.Text
        Catch ex As Exception
            Site_label.Text = ""
        End Try
    End Sub





#End Region '                       AGFD_HP_main__tabcontrol_SelectedIndexChanged


#End Region '                                                               AGFD_HP



#Region "AGG_SN_HP" '                                                   AGG_SN_HP


#Region "AGG_SN_HP_fctrl" '                                             AGG_SN_HP_fctrl

    Public AGG_SN_HP_field_MapPage_textbox As TextBox = New TextBox
    Public AGG_SN_HP_field_RiverMile_textbox As TextBox = New TextBox
    Public AGG_SN_HP_field_SampleNum_textbox As TextBox = New TextBox
    Public AGG_SN_HP_field_Haul_combobox As ComboBox = New ComboBox


    Private Sub AGG_SN_HP_fctrl()

        Dim indx As Integer = Array.IndexOf(fdef_str, "field_s_Map_Page")
        If indx >= 0 Then
            AGG_SN_HP_field_MapPage_textbox = fctrl(indx).ctl_TextBox
            AddHandler AGG_SN_HP_field_MapPage_textbox.LostFocus,
             AddressOf AGG_SN_HP_main__tabcontrol_SelectedIndexChanged_addHandler
        End If

        indx = Array.IndexOf(fdef_str, "field_s_RiverMile")
        If indx >= 0 Then
            AGG_SN_HP_field_RiverMile_textbox = fctrl(indx).ctl_TextBox
            AddHandler AGG_SN_HP_field_RiverMile_textbox.LostFocus,
             AddressOf AGG_SN_HP_main__tabcontrol_SelectedIndexChanged_addHandler
        End If

        indx = Array.IndexOf(fdef_str, "field_s_Set_Num")
        If indx >= 0 Then
            AGG_SN_HP_field_SampleNum_textbox = fctrl(indx).ctl_TextBox
            AddHandler AGG_SN_HP_field_SampleNum_textbox.LostFocus,
             AddressOf AGG_SN_HP_main__tabcontrol_SelectedIndexChanged_addHandler
        End If

        indx = Array.IndexOf(fdef_str, "field_s_Haul")
        If indx >= 0 Then
            AGG_SN_HP_field_Haul_combobox = fctrl(indx).ctl_ComboBox_dasa
            AddHandler AGG_SN_HP_field_Haul_combobox.SelectedIndexChanged,
             AddressOf AGG_SN_HP_main__tabcontrol_SelectedIndexChanged_addHandler
        End If

    End Sub


#End Region '                                                       AGG_SN_HP_fctrl


#Region "AGG_SN_HP_Init_Beyond_Declarative" '                           AGG_SN_HP_Init_Beyond_Declarative

    Public Sub AGG_SN_HP_Init_Beyond_Declarative()


    End Sub

#End Region '                                     AGG_SN_HP_Init_Beyond_Declarative


#Region "AGG_SN_HP_main__tabcontrol_SelectedIndexChanged" '                         AGG_SN_HP_main__tabcontrol_SelectedIndexChanged


    Private Sub AGG_SN_HP_main__tabcontrol_SelectedIndexChanged_addHandler(sender As Object, e As EventArgs)
        AGG_SN_HP_main__tabcontrol_SelectedIndexChanged(Site_label)
    End Sub

    Public Sub AGG_SN_HP_main__tabcontrol_SelectedIndexChanged(ByRef Site_label As Label, Optional sender As Object = Nothing, Optional e As EventArgs = Nothing)
        Try
            Site_label.Text = "map: " & AGG_SN_HP_field_MapPage_textbox.Text &
                   "  rm: " & AGG_SN_HP_field_RiverMile_textbox.Text &
                   "  set: " & AGG_SN_HP_field_SampleNum_textbox.Text &
                   "  haul: " & AGG_SN_HP_field_Haul_combobox.Text
        Catch ex As Exception
            Site_label.Text = ""
        End Try
    End Sub





#End Region '                       AGG_SN_HP_main__tabcontrol_SelectedIndexChanged


#End Region '                                                             AGG_SN_HP



#Region "FWS_LCR" '                                                     FWS_LCR


#Region "FWS_LCR_zctrl" '                                                        FWS_LCR_zctrl

    Public Sub FWS_LCR_zctrl()


    End Sub


#End Region '                                                               FWS_LCR_zctrl


#Region "FWS_LCR_fctrl" '                                                        FWS_LCR_fctrl

    Dim FWS_LCR_field_Set_Num_indx As Integer = -1  ' field_s_Set_Num
    Dim FWS_LCR_field_Haul_indx As Integer = -1     ' field_s_Haul
    Dim FWS_LCR_field_RKM_indx As Integer = -1      ' field_s_RKM

    Public Sub FWS_LCR_fctrl()

        FWS_LCR_field_Set_Num_indx = Array.IndexOf(fdef_str, "field_s_Set_Num")
        If FWS_LCR_field_Set_Num_indx >= 0 Then
            AddHandler fctrl(FWS_LCR_field_Set_Num_indx).Ctrl.LostFocus, AddressOf FWS_LCR_main__tabcontrol_SelectedIndexChanged_addhandler
        End If

        FWS_LCR_field_Haul_indx = Array.IndexOf(fdef_str, "field_s_Haul")
        If FWS_LCR_field_Haul_indx >= 0 Then
            AddHandler fctrl(FWS_LCR_field_Haul_indx).Ctrl.LostFocus, AddressOf FWS_LCR_main__tabcontrol_SelectedIndexChanged_addhandler
        End If

        FWS_LCR_field_RKM_indx = Array.IndexOf(fdef_str, "field_s_RKM")
        If FWS_LCR_field_RKM_indx >= 0 Then
            AddHandler fctrl(FWS_LCR_field_RKM_indx).Ctrl.LostFocus, AddressOf FWS_LCR_main__tabcontrol_SelectedIndexChanged_addhandler
        End If

    End Sub

#End Region '                                                               FWS_LCR_zctrl


#Region "FWS_LCR_Init_Beyond_Declarative" '                                      FWS_LCR_Init_Beyond_Declarative

    Public Sub FWS_LCR_Init_Beyond_Declarative()

        'FWS_LCR_Tailored_Init_Beyond_Declarative_Bottle_ID()

        'FWS_LCR_Tailored_Init_Beyond_Declarative_VIE()

    End Sub


#End Region '                                             FWS_LCR_Init_Beyond_Declarative


#Region "FWS_LCR_GUI_Defaults_and_Inits"

    Private Sub FWS_LCR_set_GUI_Defaults_and_Inits()

        'FWS_LCR_set_GUI_Defaults_and_Inits_Mark_Strata()

    End Sub

#End Region '                                              FWS_LCR_GUI_Defaults_and_Inits


#Region "FWS_LCR_input_TextChanged_Pre_chkFields" '                              FWS_LCR_input_TextChanged_Pre_chkFields

    Public Sub FWS_LCR_input_TextChanged_Pre_chkFields(Optional sender As System.Object = Nothing, Optional e As System.EventArgs = Nothing)

        '  FWS_LCR_input_TextChanged_Pre_chkFields_VIE(sender, e)

    End Sub


#End Region '                                     FWS_LCR_input_TextChanged_Pre_chkFields


#Region "FWS_LCR_chkFields" '                                                    FWS_LCR_chkFields

    Public Sub FWS_LCR_chkFields(Optional sender As System.Object = Nothing, Optional e As System.EventArgs = Nothing)

        '  FWS_LCR_chkFields_VIE()

    End Sub

#End Region '                                                           FWS_LCR_chkFields


#Region "FWS_LCR_Save_Button_actions" '                                          FWS_LCR_Save_Button_actions

    Public Sub FWS_LCR_Save_Button_actions(Optional ByVal SaveDateTime As Date = sys_default_date)


    End Sub



#End Region '                                                 FWS_LCR_Save_Button_actions


#Region "FWS_LCR_Keyboard_Intercept_actions_F8" '                                FWS_LCR_Keyboard_Intercept_actions_F8 - add Mark

    Public Sub FWS_LCR_Keyboard_Intercept_actions_F8(Optional sender As Object = Nothing, Optional e As System.Windows.Forms.KeyEventArgs = Nothing)

    End Sub

#End Region '                                       FWS_LCR_Keyboard_Intercept_actions_F8 - add Mark


#Region "FWS_LCR_Clear_Specimen" '                                               FWS_LCR_Clear_Specimen

    Public Sub FWS_LCR_Clear_Specimen()

    End Sub

#End Region '                                                      FWS_LCR_Clear_Specimen


#Region "FWS_LCR_main__tabcontrol_SelectedIndexChanged" '                        FWS_LCR_main__tabcontrol_SelectedIndexChanged


    Private Sub FWS_LCR_main__tabcontrol_SelectedIndexChanged_addhandler(sender As Object, e As EventArgs)
        FWS_LCR_main__tabcontrol_SelectedIndexChanged(Site_label)
    End Sub

    Public Sub FWS_LCR_main__tabcontrol_SelectedIndexChanged(ByRef Site_label As Label, Optional sender As Object = Nothing, Optional e As EventArgs = Nothing)

        Dim haul_str As String = ""
        Try
            Dim tmp() As String = Split(fctrl(FWS_LCR_field_Haul_indx).Ctrl.Text.Trim, " ")
            haul_str = tmp(0)
        Catch ex As Exception
            haul_str = ""
        End Try

        Try
            Site_label.Text = "set: " & fctrl(FWS_LCR_field_Set_Num_indx).Ctrl.Text.Trim &
                              "     haul: " & haul_str &
                              "     rkm: " & fctrl(FWS_LCR_field_RKM_indx).Ctrl.Text.Trim
        Catch ex As Exception
            Site_label.Text = ""
        End Try

    End Sub

#End Region '                               FWS_LCR_main__tabcontrol_SelectedIndexChanged


#Region "tab_Sample" '                                                          tab_Sample


#End Region '                                                                  tab_Sample


#Region "tab_Specimen" '                                                          tab_Specimen


#End Region '                                                                tab_Specimen


#Region "tab_VIE" '                                                               tab_VIE


#Region "FWS_LCR_VIE" '                                                          FWS_LCR_VIE


#End Region '                                                                    FWS_LCR_VIE



#End Region '                                                                     tab_VIE


#End Region '                                                               FWS_LCR



#Region "JCM_LCR" '                                                              JCM_LCR


#Region "JCM_LCR_zctrl" '                                                        JCM_LCR_zctrl

    Dim JCM_LCR_Site_ID_label As Label = Nothing

    Private Sub JCM_LCR_zctrl()
        'zctrl_find()
        Dim JCM_LCR_Site_ID_label_indx As Integer = zctrl_find_indx("Site_ID_label")
        If JCM_LCR_Site_ID_label_indx >= 0 Then
            JCM_LCR_Site_ID_label = zctrl_label(JCM_LCR_Site_ID_label_indx)
        End If
    End Sub


#End Region '                                                                  JCM_LCR_zctrl


#Region "JCM_LCR_fctrl" '                                                        JCM_LCR_fctrl

    Const JCM_LCR_tag_field_Period_str As String = "field_Site_ID_Period"
    Const JCM_LCR_tag_field_Gear_str As String = "field_Site_ID_Gear"
    Const JCM_LCR_tag_field_Sample_str As String = "field_Site_ID_Set_Num"
    Const JCM_LCR_tag_field_Haul_str As String = "field_s_Haul"
    Const JCM_LCR_tag_field_KM_str As String = "field_s_Start_RKM"

    Dim JCM_LCR_tag_field_Period_indx As Integer = -1
    Dim JCM_LCR_tag_field_Gear_indx As Integer = -1
    Dim JCM_LCR_tag_field_Sample_indx As Integer = -1
    Dim JCM_LCR_tag_field_Haul_indx As Integer = -1
    Dim JCM_LCR_tag_field_KM_indx As Integer = -1

    Public Sub JCM_LCR_fctrl()

        JCM_LCR_tag_field_Period_indx = Array.IndexOf(fdef_str, JCM_LCR_tag_field_Period_str)
        If JCM_LCR_tag_field_Period_indx >= 0 Then
            AddHandler fctrl(JCM_LCR_tag_field_Period_indx).Ctrl.LostFocus, AddressOf JCM_LCR_main__tabcontrol_SelectedIndexChanged_addhandler
        End If

        JCM_LCR_tag_field_Gear_indx = Array.IndexOf(fdef_str, JCM_LCR_tag_field_Gear_str)
        If JCM_LCR_tag_field_Gear_indx >= 0 Then
            AddHandler fctrl(JCM_LCR_tag_field_Gear_indx).Ctrl.LostFocus, AddressOf JCM_LCR_main__tabcontrol_SelectedIndexChanged_addhandler
        End If

        JCM_LCR_tag_field_Sample_indx = Array.IndexOf(fdef_str, JCM_LCR_tag_field_Sample_str)
        If JCM_LCR_tag_field_Sample_indx >= 0 Then
            AddHandler fctrl(JCM_LCR_tag_field_Sample_indx).Ctrl.LostFocus, AddressOf JCM_LCR_main__tabcontrol_SelectedIndexChanged_addhandler
        End If

        JCM_LCR_tag_field_Haul_indx = Array.IndexOf(fdef_str, JCM_LCR_tag_field_Haul_str)
        If JCM_LCR_tag_field_Haul_indx >= 0 Then
            AddHandler fctrl(JCM_LCR_tag_field_Haul_indx).Ctrl.LostFocus, AddressOf JCM_LCR_main__tabcontrol_SelectedIndexChanged_addhandler
        End If

        JCM_LCR_tag_field_KM_indx = Array.IndexOf(fdef_str, JCM_LCR_tag_field_KM_str)
        If JCM_LCR_tag_field_KM_indx >= 0 Then
            AddHandler fctrl(JCM_LCR_tag_field_KM_indx).Ctrl.LostFocus, AddressOf JCM_LCR_main__tabcontrol_SelectedIndexChanged_addhandler
        End If

    End Sub

#End Region '                                                                  JCM_LCR_zctrl


#Region "JCM_LCR_Init_Beyond_Declarative" '                                      JCM_LCR_Init_Beyond_Declarative

    Public Sub JCM_LCR_Init_Beyond_Declarative()


    End Sub


#End Region '                                                JCM_LCR_Init_Beyond_Declarative


#Region "JCM_LCR_GUI_Defaults_and_Inits"

    Private Sub JCM_LCR_set_GUI_Defaults_and_Inits()


    End Sub

#End Region '                                                 JCM_LCR_GUI_Defaults_and_Inits


#Region "JCM_LCR_input_TextChanged_Pre_chkFields" '                              JCM_LCR_input_TextChanged_Pre_chkFields

    Public Sub JCM_LCR_input_TextChanged_Pre_chkFields(Optional sender As System.Object = Nothing, Optional e As System.EventArgs = Nothing)


    End Sub


#End Region '                                        JCM_LCR_input_TextChanged_Pre_chkFields


#Region "JCM_LCR_chkFields" '                                                    JCM_LCR_chkFields

    Public Sub JCM_LCR_chkFields(Optional sender As System.Object = Nothing, Optional e As System.EventArgs = Nothing)



    End Sub

#End Region '                                                              JCM_LCR_chkFields


#Region "JCM_LCR_Save_Button_actions" '                                          JCM_LCR_Save_Button_actions

    Public Sub JCM_LCR_Save_Button_actions(Optional ByVal SaveDateTime As Date = sys_default_date)


    End Sub



#End Region '                                                    JCM_LCR_Save_Button_actions


#Region "JCM_LCR_Keyboard_Intercept_actions_F8" '                                JCM_LCR_Keyboard_Intercept_actions_F8 - add Mark

    Public Sub JCM_LCR_Keyboard_Intercept_actions_F8(Optional sender As Object = Nothing, Optional e As System.Windows.Forms.KeyEventArgs = Nothing)

    End Sub

#End Region '                                          JCM_LCR_Keyboard_Intercept_actions_F8 - add Mark


#Region "JCM_LCR_Clear_Specimen" '                                               JCM_LCR_Clear_Specimen

    Public Sub JCM_LCR_Clear_Specimen()

    End Sub

#End Region '                                                         JCM_LCR_Clear_Specimen


#Region "JCM_LCR_main__tabcontrol_SelectedIndexChanged" '                        JCM_LCR_main__tabcontrol_SelectedIndexChanged


    Private Sub JCM_LCR_main__tabcontrol_SelectedIndexChanged_addhandler(sender As Object, e As EventArgs)
        JCM_LCR_main__tabcontrol_SelectedIndexChanged(Site_label)
    End Sub


    Public Sub JCM_LCR_main__tabcontrol_SelectedIndexChanged(ByRef Site_label As Label, Optional sender As Object = Nothing, Optional e As EventArgs = Nothing)
        If Not (IsNothing(JCM_LCR_Site_ID_label)) Then

            JCM_LCR_Site_ID_label.Text = ""
            If Not (IsNothing(fctrl(JCM_LCR_tag_field_Period_indx).Ctrl.Text)) Then
                If Not (IsNothing(fctrl(JCM_LCR_tag_field_Gear_indx).Ctrl.Text)) Then
                    If Not (IsNothing(fctrl(JCM_LCR_tag_field_Gear_indx).Ctrl.Text)) Then
                        If fctrl(JCM_LCR_tag_field_Period_indx).Ctrl.Text.Trim.Length > 0 Then
                            If fctrl(JCM_LCR_tag_field_Gear_indx).Ctrl.Text.Trim.Length > 0 Then
                                If fctrl(JCM_LCR_tag_field_Sample_indx).Ctrl.Text.Trim.Length > 0 Then
                                    Dim tmp_array() As String = Split(fctrl(JCM_LCR_tag_field_Period_indx).Ctrl.Text, " ")
                                    JCM_LCR_Site_ID_label.Text = tmp_array(0).Trim
                                    tmp_array = Split(fctrl(JCM_LCR_tag_field_Gear_indx).Ctrl.Text, " ")
                                    JCM_LCR_Site_ID_label.Text &= tmp_array(0).Trim
                                    tmp_array = Split(fctrl(JCM_LCR_tag_field_Sample_indx).Ctrl.Text, " ")
                                    JCM_LCR_Site_ID_label.Text &= tmp_array(0).Trim
                                End If
                            End If
                        End If
                    End If
                End If
            End If

            Dim haul As String = ""
            If Not (IsNothing(fctrl(JCM_LCR_tag_field_Haul_indx).Ctrl.Text)) Then
                Dim tmp_array() As String = Split(fctrl(JCM_LCR_tag_field_Haul_indx).Ctrl.Text.Trim, " ")
                haul = tmp_array(0).Trim
            End If

            Dim KM As String = ""
            If Not (IsNothing(fctrl(JCM_LCR_tag_field_KM_indx).Ctrl.Text)) Then
                KM = fctrl(JCM_LCR_tag_field_KM_indx).Ctrl.Text.Trim
            End If

            Site_label.Text = "site_id: " & JCM_LCR_Site_ID_label.Text &
                              "   haul: " & haul &
                              "   km: " & KM

        Else
            Site_label.Text = ""
        End If
    End Sub

#End Region '                                  JCM_LCR_main__tabcontrol_SelectedIndexChanged


#Region "tab_Sample" '                                                          tab_Sample



#End Region '                                                                      tab_Sample


#Region "tab_Specimen" '                                                          tab_Specimen



#Region "JCM_LCR_Bottle_ID"



#End Region '                                                              JCM_LCR_Bottle_ID




#End Region '                                                                    tab_Specimen


#Region "tab_VIE" '                                                               tab_VIE


#Region "JCM_LCR_VIE"


#End Region '                                                                    JCM_LCR_VIE



#End Region '                                                                         tab_VIE



#End Region '                                                               JCM_LCR




    ' diff between JCM_MAIN and TRGD
    '   TRGD
    ' 1) any scanned tag will set 'mark_type' to 'PIT_CLIP'
    ' 2) if scanned tag not in history file *** use control file settings
    '
    '   JCM_MAIN
    ' 1) any scanned tag will NOT set 'mark_type' to 'PIT_CLIP'
    ' 2) if scanned tag not in history file *** sets recapYN to BLANK



#Region "JCM_MAIN" '                                                              JCM_MAIN


#Region "JCM_MAIN_zctrl" '                                                        JCM_MAIN_zctrl

    Public JCM_MAIN_Bottle_ID_zbtn As Button = Nothing
    Public JCM_MAIN_Bottle_ID_zbtn_indx As Integer = -1
    Public JCM_MAIN_Bottle_ID_zbtn_orig_loc As System.Drawing.Point = Nothing

    Public JCM_MAIN_ScanBottleID_zpanel As Panel
    Public JCM_MAIN_ScanBottleID_zpanel_indx As Integer = -1

    Public JCM_MAIN_ScanFishTag_zradiobutton As RadioButton
    Public JCM_MAIN_ScanFishTag_zradiobutton_indx As Integer = -1

    Public JCM_MAIN_ScanBottleTag_zradiobutton As RadioButton
    Public JCM_MAIN_ScanBottleTag_zradiobutton_indx As Integer = -1

    Public JCM_MAIN_o_New_RBT_cnt_zpanel As Panel = New Panel
    Public JCM_MAIN_o_New_RBT_cnt_zpanel_indx As Integer = -1

    Public JCM_MAIN_o_New_RBT_cnt_zbutton_indx As Integer = -1
    Public JCM_MAIN_o_New_RBT_cnt_zbutton As Button = New Button
    Public JCM_MAIN_o_New_RBT_cnt As Integer = 0

    Public JCM_MAIN_o_New_RBT_CAUDAL_cnt_zbutton_indx As Integer = -1
    Public JCM_MAIN_o_New_RBT_CAUDAL_cnt_zbutton As Button = New Button
    Public JCM_MAIN_o_New_RBT_CAUDAL_cnt As Integer = 0

    Public JCM_MAIN_o_New_BNT_cnt_zpanel As Panel = New Panel
    Public JCM_MAIN_o_New_BNT_cnt_zpanel_indx As Integer = -1

    Public JCM_MAIN_o_New_BNT_cnt_zbutton_indx As Integer = -1
    Public JCM_MAIN_o_New_BNT_cnt_zbutton As Button = New Button
    Public JCM_MAIN_o_New_BNT_cnt As Integer = 0

    Public JCM_MAIN_o_New_BNT_CAUDAL_cnt_zbutton_indx As Integer = -1
    Public JCM_MAIN_o_New_BNT_CAUDAL_cnt_zbutton As Button = New Button
    Public JCM_MAIN_o_New_BNT_CAUDAL_cnt As Integer = 0


    Public Sub JCM_MAIN_zctrl()

        JCM_MAIN_Bottle_ID_zbtn_indx = zctrl_find_indx("Bottle_ID_btn") ' Bottle_ID_btn
        If JCM_MAIN_Bottle_ID_zbtn_indx >= 0 Then
            JCM_MAIN_Bottle_ID_zbtn = zctrl_button(JCM_MAIN_Bottle_ID_zbtn_indx)
            JCM_MAIN_Bottle_ID_zbtn_orig_loc = JCM_MAIN_Bottle_ID_zbtn.Location

            AddHandler JCM_MAIN_Bottle_ID_zbtn.Click, AddressOf JCM_MAIN_Bottle_ID_zbtn_Click
            AddHandler JCM_MAIN_Bottle_ID_zbtn.KeyUp, AddressOf JCM_MAIN_Bottle_ID_zbtn_KeyUp

        End If

        JCM_MAIN_ScanBottleID_zpanel_indx = zctrl_find_indx("ScanBottleID_panel")
        If JCM_MAIN_ScanBottleID_zpanel_indx >= 0 Then
            JCM_MAIN_ScanBottleID_zpanel = zctrl_panel(JCM_MAIN_ScanBottleID_zpanel_indx)
        End If

        JCM_MAIN_ScanFishTag_zradiobutton_indx = zctrl_find_indx("ScanFishTag_radiobutton")
        If JCM_MAIN_ScanFishTag_zradiobutton_indx >= 0 Then
            JCM_MAIN_ScanFishTag_zradiobutton = zctrl_radiobutton(JCM_MAIN_ScanFishTag_zradiobutton_indx)
            JCM_MAIN_ScanFishTag_zradiobutton.TabStop = True
        End If

        JCM_MAIN_ScanBottleTag_zradiobutton_indx = zctrl_find_indx("ScanBottleTag_radiobutton")
        If JCM_MAIN_ScanBottleTag_zradiobutton_indx >= 0 Then
            JCM_MAIN_ScanBottleTag_zradiobutton = zctrl_radiobutton(JCM_MAIN_ScanBottleTag_zradiobutton_indx)
            JCM_MAIN_ScanBottleTag_zradiobutton.TabStop = True

            AddHandler JCM_MAIN_ScanBottleTag_zradiobutton.CheckedChanged,
                AddressOf JCM_MAIN_ScanBottleTag_zradiobutton_CheckedChanged

            AddHandler JCM_MAIN_ScanBottleTag_zradiobutton.VisibleChanged,
                AddressOf JCM_MAIN_ScanBottleTag_zradiobutton_VisibleChanged

        End If

        'New_RBT_cnt_panel
        JCM_MAIN_o_New_RBT_cnt_zpanel_indx = zctrl_find_indx("CountR_panel")
        If JCM_MAIN_o_New_RBT_cnt_zpanel_indx >= 0 Then
            JCM_MAIN_o_New_RBT_cnt_zpanel = zctrl_panel(JCM_MAIN_o_New_RBT_cnt_zpanel_indx)
            JCM_MAIN_o_New_RBT_cnt_zpanel.TabStop = False
            JCM_MAIN_o_New_RBT_cnt_zpanel.Visible = True
        End If

        JCM_MAIN_o_New_RBT_cnt_zbutton_indx = zctrl_find_indx("New_RBT_cnt_button")
        If JCM_MAIN_o_New_RBT_cnt_zbutton_indx >= 0 Then
            JCM_MAIN_o_New_RBT_cnt_zbutton = zctrl_button(JCM_MAIN_o_New_RBT_cnt_zbutton_indx)
            JCM_MAIN_o_New_RBT_cnt_zbutton.TabStop = False

            AddHandler JCM_MAIN_o_New_RBT_cnt_zbutton.Click,
                AddressOf JCM_MAIN_New_RBT_cnt_CLICK

            'tally_click_display_alternate = True
            'tally_click_display_alternate_label = JCM_MAIN_o_New_RBT_cnt_zbutton
        End If

        JCM_MAIN_o_New_RBT_CAUDAL_cnt_zbutton_indx = zctrl_find_indx("New_RBT_CAUDAL_cnt_button")
        If JCM_MAIN_o_New_RBT_CAUDAL_cnt_zbutton_indx >= 0 Then
            JCM_MAIN_o_New_RBT_CAUDAL_cnt_zbutton = zctrl_button(JCM_MAIN_o_New_RBT_CAUDAL_cnt_zbutton_indx)
            JCM_MAIN_o_New_RBT_CAUDAL_cnt_zbutton.TabStop = False

            AddHandler JCM_MAIN_o_New_RBT_CAUDAL_cnt_zbutton.Click,
                AddressOf JCM_MAIN_New_RBT_CAUDAL_cnt_CLICK

            'tally_click_display_alternate = True
            'tally_click_display_alternate_label = JCM_MAIN_o_New_RBT_CAUDAL_cnt_zlabel
        End If

        'New_BNT_cnt_panel
        JCM_MAIN_o_New_BNT_cnt_zpanel_indx = zctrl_find_indx("CountB_panel")
        If JCM_MAIN_o_New_BNT_cnt_zpanel_indx >= 0 Then
            JCM_MAIN_o_New_BNT_cnt_zpanel = zctrl_panel(JCM_MAIN_o_New_BNT_cnt_zpanel_indx)
            JCM_MAIN_o_New_BNT_cnt_zpanel.TabStop = False
            JCM_MAIN_o_New_BNT_cnt_zpanel.Visible = True
        End If

        JCM_MAIN_o_New_BNT_cnt_zbutton_indx = zctrl_find_indx("New_BNT_cnt_button")
        If JCM_MAIN_o_New_BNT_cnt_zbutton_indx >= 0 Then
            JCM_MAIN_o_New_BNT_cnt_zbutton = zctrl_button(JCM_MAIN_o_New_BNT_cnt_zbutton_indx)
            JCM_MAIN_o_New_BNT_cnt_zbutton.TabStop = False

            AddHandler JCM_MAIN_o_New_BNT_cnt_zbutton.Click,
                AddressOf JCM_MAIN_New_BNT_cnt_CLICK

            'tally_click_display_alternate = True
            'tally_click_display_alternate_label = JCM_MAIN_o_New_BNT_cnt_zbutton
        End If

        JCM_MAIN_o_New_BNT_CAUDAL_cnt_zbutton_indx = zctrl_find_indx("New_BNT_CAUDAL_cnt_button")
        If JCM_MAIN_o_New_BNT_CAUDAL_cnt_zbutton_indx >= 0 Then
            JCM_MAIN_o_New_BNT_CAUDAL_cnt_zbutton = zctrl_button(JCM_MAIN_o_New_BNT_CAUDAL_cnt_zbutton_indx)
            JCM_MAIN_o_New_BNT_CAUDAL_cnt_zbutton.TabStop = False

            AddHandler JCM_MAIN_o_New_BNT_CAUDAL_cnt_zbutton.Click,
                AddressOf JCM_MAIN_New_BNT_CAUDAL_cnt_CLICK

            'tally_click_display_alternate = True
            'tally_click_display_alternate_label = JCM_MAIN_o_New_BNT_CAUDAL_cnt_zlabel
        End If

    End Sub

#End Region '                                                                  JCM_MAIN_zctrl


#Region "JCM_MAIN_fctrl" '                                                        JCM_MAIN_fctrl


    Public JCM_MAIN_field_Site_indx As Integer = -1
    Public JCM_MAIN_field_Length_indx As Integer = -1
    Public JCM_MAIN_field_Side_indx As Integer = -1
    Public JCM_MAIN_field_Reach_indx As Integer = -1
    Public JCM_MAIN_field_SubReach_indx As Integer = -1
    Public JCM_MAIN_field_RM_indx As Integer = -1
    Public JCM_MAIN_field_KM_indx As Integer = -1
    Public JCM_MAIN_field_Lat_indx As Integer = -1
    Public JCM_MAIN_field_Lon_indx As Integer = -1
    Public JCM_MAIN_field_GIS_Y_indx As Integer = -1
    Public JCM_MAIN_field_GIS_X_indx As Integer = -1
    Public JCM_MAIN_field_Site_2_indx As Integer = -1


    Public JCM_MAIN_field_Gear_indx As Integer = -1

    Public JCM_MAIN_Site_combobox As ComboBox = Nothing
    Public JCM_MAIN_Site_combobox_indx As Integer = -1

    Public JCM_MAIN_field_EF_SECS_textbox_indx As Integer = -1
    Public JCM_MAIN_field_EF_Minutes_textbox As TextBox = Nothing
    Public JCM_MAIN_field_EF_Minutes_textbox_indx As Integer = -1
    Public JCM_MAIN_field_EF_Seconds_textbox As TextBox = Nothing
    Public JCM_MAIN_field_EF_Seconds_textbox_indx As Integer = -1

    Public JCM_MAIN_field_Tag_SAVE_SYS_DT_indx As Integer = -1

    Public JCM_MAIN_field_Disposition_indx As Integer = -1
    Public JCM_MAIN_field_Bottle_ID_indx As Integer = -1


    Public JCM_MAIN_o_Mark_Type_combobox_indx As Integer = -1
    Public JCM_MAIN_o_Mark_Type_comboitems_PIT_indx As Integer = -2
    Public JCM_MAIN_o_Mark_Type_comboitems_PIT_CLIP_indx As Integer = -2
    Public JCM_MAIN_o_Mark_Type_comboitems_LC_indx As Integer = -2
    Public JCM_MAIN_o_Mark_Type_comboitems_UC_indx As Integer = -2

    Public JCM_MAIN_o_Species_combobox_indx As Integer = -1
    Public JCM_MAIN_o_Species_comboitems_HBC_indx As Integer = -1
    Public JCM_MAIN_o_Species_comboitems_RBT_indx As Integer = -1
    Public JCM_MAIN_o_Species_comboitems_BNT_indx As Integer = -1

    Public JCM_MAIN_o_Fish_Total_Length_textbox_indx As Integer = -1
    Public JCM_MAIN_o_Fish_Fork_Length_textbox_indx As Integer = -1
    Public JCM_MAIN_o_Fish_Weight_textbox_indx As Integer = -1

    Public JCM_MAIN_o_RecapYN_combobox_indx As Integer = -1
    Public JCM_MAIN_o_RecapYN_comboitems_Y_indx As Integer = -2
    Public JCM_MAIN_o_RecapYN_comboitems_N_indx As Integer = -2
    Public JCM_MAIN_o_RecapYN_comboitems_BLANK_indx As Integer = -2

    Public JCM_MAIN_TripClipRecap_combobox_indx As Integer = -1
    Public JCM_MAIN_TripClipRecap_comboitems_Y_indx As Integer = -2
    Public JCM_MAIN_TripClipRecap_comboitems_N_indx As Integer = -2
    Public JCM_MAIN_TripClipRecap_comboitems_BLANK_indx As Integer = -2

    Public JCM_MAIN_Clip2_Recap_combobox_indx As Integer = -1
    Public JCM_MAIN_Clip2_Recap_comboitems_Y_indx As Integer = -2
    Public JCM_MAIN_Clip2_Recap_comboitems_N_indx As Integer = -2
    Public JCM_MAIN_Clip2_Recap_comboitems_BLANK_indx As Integer = -2

    Public JCM_MAIN_Clip3_Recap_combobox_indx As Integer = -1
    Public JCM_MAIN_Clip3_Recap_comboitems_Y_indx As Integer = -3
    Public JCM_MAIN_Clip3_Recap_comboitems_N_indx As Integer = -3
    Public JCM_MAIN_Clip3_Recap_comboitems_BLANK_indx As Integer = -3




    Public Sub JCM_MAIN_fctrl()

        Dim i As Integer = 0


        JCM_MAIN_field_Disposition_indx = Array.IndexOf(fdef_str, "field_Disposition")
        JCM_MAIN_field_Bottle_ID_indx = Array.IndexOf(fdef_str, "field_Bottle_ID")

        JCM_MAIN_field_Site_indx = Array.IndexOf(fdef_str, "field_Site")
        JCM_MAIN_field_Length_indx = Array.IndexOf(fdef_str, "field_Length")
        JCM_MAIN_field_Side_indx = Array.IndexOf(fdef_str, "field_Side")
        JCM_MAIN_field_Reach_indx = Array.IndexOf(fdef_str, "field_Reach")
        JCM_MAIN_field_SubReach_indx = Array.IndexOf(fdef_str, "field_SubReach")
        JCM_MAIN_field_RM_indx = Array.IndexOf(fdef_str, "field_RM")
        JCM_MAIN_field_KM_indx = Array.IndexOf(fdef_str, "field_KM")
        JCM_MAIN_field_Lat_indx = Array.IndexOf(fdef_str, "field_Lat")
        JCM_MAIN_field_Lon_indx = Array.IndexOf(fdef_str, "field_Lon")
        JCM_MAIN_field_GIS_X_indx = Array.IndexOf(fdef_str, "field_GIS_X")
        JCM_MAIN_field_GIS_Y_indx = Array.IndexOf(fdef_str, "field_GIS_Y")
        JCM_MAIN_field_Site_2_indx = Array.IndexOf(fdef_str, "field_Site_2")
        JCM_MAIN_field_Gear_indx = Array.IndexOf(fdef_str, "field_Gear")


        JCM_MAIN_Site_combobox_indx = Array.IndexOf(fdef_str, "field_Site")
        If JCM_MAIN_Site_combobox_indx >= 0 Then
            JCM_MAIN_Site_combobox = fctrl(JCM_MAIN_Site_combobox_indx).ctl_ComboBox_dasa
            AddHandler JCM_MAIN_Site_combobox.SelectedIndexChanged, AddressOf JCM_MAIN_Site_combobox_SelectedIndexChanged
            AddHandler JCM_MAIN_Site_combobox.SelectedIndexChanged, AddressOf JCM_MAIN_main__tabcontrol_SelectedIndexChanged_addhandler
        End If


        JCM_MAIN_field_EF_SECS_textbox_indx = Array.IndexOf(fdef_str, "field_EF_TOTSEC")
        JCM_MAIN_field_EF_Minutes_textbox_indx = Array.IndexOf(fdef_str, "field_EF_Minutes")
        JCM_MAIN_field_EF_Seconds_textbox_indx = Array.IndexOf(fdef_str, "field_EF_Seconds")
        If JCM_MAIN_field_EF_SECS_textbox_indx >= 0 Then
            If JCM_MAIN_field_EF_Minutes_textbox_indx >= 0 Then
                If JCM_MAIN_field_EF_Seconds_textbox_indx >= 0 Then
                    JCM_MAIN_field_EF_Minutes_textbox = fctrl(JCM_MAIN_field_EF_Minutes_textbox_indx).ctl_TextBox
                    JCM_MAIN_field_EF_Seconds_textbox = fctrl(JCM_MAIN_field_EF_Seconds_textbox_indx).ctl_TextBox
                    AddHandler JCM_MAIN_field_EF_Minutes_textbox.Validated, AddressOf JCM_MAIN_EF_MinutesSeconds_textbox_TextChanged_addhandler
                    AddHandler JCM_MAIN_field_EF_Seconds_textbox.Validated, AddressOf JCM_MAIN_EF_MinutesSeconds_textbox_TextChanged_addhandler
                End If
            End If
        End If

        JCM_MAIN_field_Tag_SAVE_SYS_DT_indx = Array.IndexOf(fdef_str, "field_Tag_SAVE_SYS_DT")

        JCM_MAIN_o_Mark_Type_combobox_indx = Array.IndexOf(fdef_str, "field_Mark_Type")

        If JCM_MAIN_o_Mark_Type_combobox_indx > -1 Then

            JCM_MAIN_o_Mark_Type_comboitems_PIT_indx = -2
            JCM_MAIN_o_Mark_Type_comboitems_PIT_CLIP_indx = -2

            If Not (IsNothing(fctrl(JCM_MAIN_o_Mark_Type_combobox_indx).Combo_codes)) Then
                For i = 0 To fctrl(JCM_MAIN_o_Mark_Type_combobox_indx).Combo_codes.GetUpperBound(0)

                    If JCM_MAIN_o_Mark_Type_comboitems_PIT_indx < 0 Then
                        If (fctrl(JCM_MAIN_o_Mark_Type_combobox_indx).Combo_codes(i).ToString.ToUpper = "PIT") Then
                            JCM_MAIN_o_Mark_Type_comboitems_PIT_indx = i
                        End If
                    End If

                    If JCM_MAIN_o_Mark_Type_comboitems_PIT_CLIP_indx < 0 Then
                        If ((fctrl(JCM_MAIN_o_Mark_Type_combobox_indx).Combo_codes(i).ToString.ToUpper = "PIT_CLIP") Or
                            (fctrl(JCM_MAIN_o_Mark_Type_combobox_indx).Combo_codes(i).ToString.ToUpper = "PITCLIP")) Then
                            JCM_MAIN_o_Mark_Type_comboitems_PIT_CLIP_indx = i
                        End If
                    End If

                    If JCM_MAIN_o_Mark_Type_comboitems_LC_indx < 0 Then
                        If (fctrl(JCM_MAIN_o_Mark_Type_combobox_indx).Combo_codes(i).ToString.ToUpper = "LC") Then
                            JCM_MAIN_o_Mark_Type_comboitems_LC_indx = i
                        End If
                    End If

                    If JCM_MAIN_o_Mark_Type_comboitems_UC_indx < 0 Then
                        If (fctrl(JCM_MAIN_o_Mark_Type_combobox_indx).Combo_codes(i).ToString.ToUpper = "UC") Then
                            JCM_MAIN_o_Mark_Type_comboitems_UC_indx = i
                        End If
                    End If

                Next
            End If
        End If


        JCM_MAIN_o_Species_combobox_indx = Array.IndexOf(fdef_str, "field_Species")
        If JCM_MAIN_o_Species_combobox_indx > -1 Then

            AddHandler fctrl(JCM_MAIN_o_Species_combobox_indx).ctl_ComboBox_dasa.SelectedIndexChanged, AddressOf JCM_MAIN_o_Species_combobox_SelectedIndexChanged

            JCM_MAIN_o_Species_comboitems_HBC_indx = -2
            JCM_MAIN_o_Species_comboitems_RBT_indx = -2
            JCM_MAIN_o_Species_comboitems_BNT_indx = -2
            If Not (IsNothing(fctrl(JCM_MAIN_o_Species_combobox_indx).Combo_codes)) Then
                For i = 0 To fctrl(JCM_MAIN_o_Species_combobox_indx).Combo_codes.GetUpperBound(0)

                    If JCM_MAIN_o_Species_comboitems_HBC_indx < 0 Then
                        If (fctrl(JCM_MAIN_o_Species_combobox_indx).Combo_codes(i).ToString.ToUpper = "HBC") Then
                            JCM_MAIN_o_Species_comboitems_HBC_indx = i
                        End If
                    End If

                    If JCM_MAIN_o_Species_comboitems_RBT_indx < 0 Then
                        If (fctrl(JCM_MAIN_o_Species_combobox_indx).Combo_codes(i).ToString.ToUpper = "RBT") Then
                            JCM_MAIN_o_Species_comboitems_RBT_indx = i
                        End If
                    End If

                    If JCM_MAIN_o_Species_comboitems_BNT_indx < 0 Then
                        If (fctrl(JCM_MAIN_o_Species_combobox_indx).Combo_codes(i).ToString.ToUpper = "BNT") Then
                            JCM_MAIN_o_Species_comboitems_BNT_indx = i
                        End If
                    End If

                Next
            End If
        End If

        JCM_MAIN_o_Fish_Total_Length_textbox_indx = Array.IndexOf(fdef_str, "field_Total_Length")

        JCM_MAIN_o_Fish_Fork_Length_textbox_indx = Array.IndexOf(fdef_str, "field_Fork_Length")

        JCM_MAIN_o_Fish_Weight_textbox_indx = Array.IndexOf(fdef_str, "field_Weight")

        JCM_MAIN_o_RecapYN_combobox_indx = Array.IndexOf(fdef_str, "field_RecapYN")

        JCM_MAIN_o_RecapYN_comboitems_Y_indx = -2
        JCM_MAIN_o_RecapYN_comboitems_N_indx = -2
        JCM_MAIN_o_RecapYN_comboitems_BLANK_indx = -2

        If JCM_MAIN_o_RecapYN_combobox_indx >= 0 Then
            If Not (IsNothing(fctrl(JCM_MAIN_o_RecapYN_combobox_indx).Combo_codes)) Then

                AddHandler fctrl(JCM_MAIN_o_RecapYN_combobox_indx).ctl_ComboBox_dasa.SelectedIndexChanged, AddressOf JCM_MAIN_o_RecapYN_combobox_SelectedIndexChanged


                For i = 0 To fctrl(JCM_MAIN_o_RecapYN_combobox_indx).Combo_codes.GetUpperBound(0)

                    If JCM_MAIN_o_RecapYN_comboitems_BLANK_indx < 0 Then
                        If ((fctrl(JCM_MAIN_o_RecapYN_combobox_indx).Combo_codes(i).Trim.Length <= 0)) Then
                            JCM_MAIN_o_RecapYN_comboitems_BLANK_indx = i
                        End If
                    End If

                    If JCM_MAIN_o_RecapYN_comboitems_Y_indx < 0 Then
                        If ((fctrl(JCM_MAIN_o_RecapYN_combobox_indx).Combo_codes(i).ToString.ToUpper.IndexOf("Y") >= 0 Or
                            (fctrl(JCM_MAIN_o_RecapYN_combobox_indx).Combo_codes(i).ToString.ToUpper.IndexOf("YES") >= 0))) Then
                            JCM_MAIN_o_RecapYN_comboitems_Y_indx = i
                        End If
                    End If

                    If JCM_MAIN_o_RecapYN_comboitems_N_indx < 0 Then
                        If ((fctrl(JCM_MAIN_o_RecapYN_combobox_indx).Combo_codes(i).ToString.ToUpper = "N") Or
                            (fctrl(JCM_MAIN_o_RecapYN_combobox_indx).Combo_codes(i).ToString.ToUpper = "NO")) Then
                            JCM_MAIN_o_RecapYN_comboitems_N_indx = i
                        End If
                    End If
                Next
            End If
        End If

        JCM_MAIN_TripClipRecap_combobox_indx = Array.IndexOf(fdef_str, "field_TripClipRecap")

        JCM_MAIN_TripClipRecap_comboitems_Y_indx = -2
        JCM_MAIN_TripClipRecap_comboitems_N_indx = -2
        JCM_MAIN_TripClipRecap_comboitems_BLANK_indx = -2

        If JCM_MAIN_TripClipRecap_combobox_indx >= 0 Then
            If Not (IsNothing(fctrl(JCM_MAIN_TripClipRecap_combobox_indx).Combo_codes)) Then

                AddHandler fctrl(JCM_MAIN_TripClipRecap_combobox_indx).ctl_ComboBox_dasa.SelectedIndexChanged, AddressOf JCM_MAIN_TripClipRecap_combobox_SelectedIndexChanged

                For i = 0 To fctrl(JCM_MAIN_TripClipRecap_combobox_indx).Combo_codes.GetUpperBound(0)

                    If JCM_MAIN_TripClipRecap_comboitems_BLANK_indx < 0 Then
                        If ((fctrl(JCM_MAIN_TripClipRecap_combobox_indx).Combo_codes(i).Trim.Length <= 0)) Then
                            JCM_MAIN_TripClipRecap_comboitems_BLANK_indx = i
                        End If
                    End If

                    If JCM_MAIN_TripClipRecap_comboitems_Y_indx < 0 Then
                        If (fctrl(JCM_MAIN_TripClipRecap_combobox_indx).Combo_codes(i).ToString.ToUpper.IndexOf("_R") >= 0) Then
                            JCM_MAIN_TripClipRecap_comboitems_Y_indx = i
                        End If
                    End If

                    If JCM_MAIN_TripClipRecap_comboitems_N_indx < 0 Then
                        If (fctrl(JCM_MAIN_TripClipRecap_combobox_indx).Combo_codes(i).ToString.ToUpper.IndexOf("NEW") >= 0) Then
                            JCM_MAIN_TripClipRecap_comboitems_N_indx = i
                        End If
                    End If
                Next
            End If
        End If

        JCM_MAIN_Clip2_Recap_combobox_indx = Array.IndexOf(fdef_str, "field_Clip2_Recap")

        JCM_MAIN_Clip2_Recap_comboitems_Y_indx = -2
        JCM_MAIN_Clip2_Recap_comboitems_N_indx = -2
        JCM_MAIN_Clip2_Recap_comboitems_BLANK_indx = -2

        If JCM_MAIN_Clip2_Recap_combobox_indx >= 0 Then
            If Not (IsNothing(fctrl(JCM_MAIN_Clip2_Recap_combobox_indx).Combo_codes)) Then

                AddHandler fctrl(JCM_MAIN_Clip2_Recap_combobox_indx).ctl_ComboBox_dasa.SelectedIndexChanged, AddressOf JCM_MAIN_Clip2_Recap_combobox_SelectedIndexChanged

                For i = 0 To fctrl(JCM_MAIN_Clip2_Recap_combobox_indx).Combo_codes.GetUpperBound(0)

                    If JCM_MAIN_Clip2_Recap_comboitems_BLANK_indx < 0 Then
                        If ((fctrl(JCM_MAIN_Clip2_Recap_combobox_indx).Combo_codes(i).Trim.Length <= 0)) Then
                            JCM_MAIN_Clip2_Recap_comboitems_BLANK_indx = i
                            JCM_MAIN_Clip2_Recap_comboitems_N_indx = i
                        End If
                    End If

                    If JCM_MAIN_Clip2_Recap_comboitems_Y_indx < 0 Then
                        If ((fctrl(JCM_MAIN_Clip2_Recap_combobox_indx).Combo_codes(i).Trim.Length > 0)) Then
                            JCM_MAIN_Clip2_Recap_comboitems_Y_indx = i
                        End If
                    End If

                Next
            End If
        End If

        JCM_MAIN_Clip3_Recap_combobox_indx = Array.IndexOf(fdef_str, "field_Clip3_Recap")

        JCM_MAIN_Clip3_Recap_comboitems_Y_indx = -3
        JCM_MAIN_Clip3_Recap_comboitems_N_indx = -3
        JCM_MAIN_Clip3_Recap_comboitems_BLANK_indx = -3

        If JCM_MAIN_Clip3_Recap_combobox_indx >= 0 Then
            If Not (IsNothing(fctrl(JCM_MAIN_Clip3_Recap_combobox_indx).Combo_codes)) Then

                AddHandler fctrl(JCM_MAIN_Clip3_Recap_combobox_indx).ctl_ComboBox_dasa.SelectedIndexChanged, AddressOf JCM_MAIN_Clip3_Recap_combobox_SelectedIndexChanged

                For i = 0 To fctrl(JCM_MAIN_Clip3_Recap_combobox_indx).Combo_codes.GetUpperBound(0)

                    If JCM_MAIN_Clip3_Recap_comboitems_BLANK_indx < 0 Then
                        If ((fctrl(JCM_MAIN_Clip3_Recap_combobox_indx).Combo_codes(i).Trim.Length <= 0)) Then
                            JCM_MAIN_Clip3_Recap_comboitems_BLANK_indx = i
                            JCM_MAIN_Clip3_Recap_comboitems_N_indx = i
                        End If
                    End If

                    If JCM_MAIN_Clip3_Recap_comboitems_Y_indx < 0 Then
                        If ((fctrl(JCM_MAIN_Clip3_Recap_combobox_indx).Combo_codes(i).Trim.Length > 0)) Then
                            JCM_MAIN_Clip3_Recap_comboitems_Y_indx = i
                        End If
                    End If

                Next
            End If
        End If

        If JCM_MAIN_field_Disposition_indx >= 0 Then
            AddHandler(fctrl(JCM_MAIN_field_Disposition_indx).ctl_ComboBox_dasa).SelectedValueChanged,
                AddressOf JCM_MAIN_Disposition_SelectedValueChanged
        End If

    End Sub

#End Region '                                                                  JCM_MAIN_fctrl


#Region "JCM_MAIN_Init_Beyond_Declarative" '                                      JCM_MAIN_Init_Beyond_Declarative

    Public Sub JCM_MAIN_Init_Beyond_Declarative()

        ' Sys_Options_GUI_Interface_DataSteward_radiobutton.Checked = True


        'JCM_MAIN_Tailored_Init_Beyond_Declarative_Bottle_ID()
        'JCM_MAIN_Tailored_Init_Beyond_Declarative_VIE()

    End Sub


#End Region '                                                JCM_MAIN_Init_Beyond_Declarative


#Region "JCM_MAIN_GUI_Defaults_and_Inits"

    Private Sub JCM_MAIN_set_GUI_Defaults_and_Inits()


    End Sub

#End Region '                                                 JCM_MAIN_GUI_Defaults_and_Inits


#Region "JCM_MAIN_input_TextChanged_Pre_chkFields" '                              JCM_MAIN_input_TextChanged_Pre_chkFields

    Public Sub JCM_MAIN_input_TextChanged_Pre_chkFields(Optional sender As System.Object = Nothing, Optional e As System.EventArgs = Nothing)


    End Sub


#End Region '                                        JCM_MAIN_input_TextChanged_Pre_chkFields


#Region "JCM_MAIN_chkFields" '                                                    JCM_MAIN_chkFields

    Public Sub JCM_MAIN_chkFields(Optional sender As System.Object = Nothing, Optional e As System.EventArgs = Nothing)


    End Sub

#End Region '                                                              JCM_MAIN_chkFields


#Region "JCM_MAIN_Disposition_actions" '                                          JCM_MAIN_Disposition_actions

    Public Sub JCM_MAIN_Disposition_SelectedValueChanged(sender As Object, e As EventArgs)

        If form__main_IsLoading Then Exit Sub

        Dim JCM_MAIN_disposition_code_split() As String = Nothing
        Try
            JCM_MAIN_disposition_code_split = Split(fctrl(JCM_MAIN_field_Disposition_indx).Ctrl.Text.Trim.ToUpper, " ")
        Catch ex As Exception
        End Try

        Dim JCM_MAIN_disposition_code_hit As Boolean = False
        Try
            JCM_MAIN_disposition_code_hit = (JCM_MAIN_disposition_code_split(0) = "DO") _
                                         Or (JCM_MAIN_disposition_code_split(0) = "DP") _
                                         Or (JCM_MAIN_disposition_code_split(0) = "DS")
        Catch ex As Exception
        End Try

        fctrl(JCM_MAIN_field_Bottle_ID_indx).Ctrl.Visible = JCM_MAIN_disposition_code_hit
        fctrl(JCM_MAIN_field_Bottle_ID_indx).ctl_LabelDesc.Visible = JCM_MAIN_disposition_code_hit

        If JCM_MAIN_ScanBottleID_zpanel_indx >= 0 Then
            If JCM_MAIN_disposition_code_hit Then TagScan_AlternateTextbox_redirect_was_ever_activated = True
            JCM_MAIN_ScanBottleID_zpanel.Visible = JCM_MAIN_disposition_code_hit
        End If

    End Sub


#End Region '                                                    JCM_MAIN_Disposition_actions


#Region "JCM_MAIN_ScanBottleTag_zradiobutton_actions" '                           JCM_MAIN_ScanBottleTag_zradiobutton_actions


    Public Sub JCM_MAIN_ScanBottleTag_zradiobutton_CheckedChanged(sender As Object, e As EventArgs) 'Handles JCM_MAIN_ScanBottleTag_zradiobutton.CheckedChanged
        If form__main_IsLoading Then Exit Sub

        Dim JCM_MAIN_ScanBottleTag_zradiobutton_Checked As Boolean = JCM_MAIN_ScanBottleTag_zradiobutton.Checked

        If JCM_MAIN_ScanBottleTag_zradiobutton.Checked Then
            TagScan_AlternateTextbox_redirect = True
            TagScan_AlternateTextbox = fctrl(JCM_MAIN_field_Bottle_ID_indx).ctl_TextBox
        Else
            TagScan_AlternateTextbox_redirect = False
        End If

        JCM_MAIN_ScanFishTag_zradiobutton.TabStop = True
        JCM_MAIN_ScanBottleTag_zradiobutton.TabStop = True

    End Sub


    Public Sub JCM_MAIN_ScanBottleTag_zradiobutton_VisibleChanged(sender As Object, e As EventArgs) 'Handles JCM_MAIN_ScanBottleTag_zradiobutton
        If form__main_IsLoading Then Exit Sub
        JCM_MAIN_ScanFishTag_zradiobutton.Checked = True
    End Sub


#End Region '                                     JCM_MAIN_ScanBottleTag_zradiobutton_actions


#Region "JCM_MAIN_Save_Button_actions" '                                          JCM_MAIN_Save_Button_actions

    Public Sub JCM_MAIN_Save_Button_actions(Optional ByVal SaveDateTime As Date = sys_default_date)

        If JCM_MAIN_field_Tag_SAVE_SYS_DT_indx >= 0 Then
            fctrl(JCM_MAIN_field_Tag_SAVE_SYS_DT_indx).Ctrl.Text = SaveDateTime.ToString("MM/dd/yyyy HH:mm:ss")
        End If


        '  Bottle label logic
        '
        ' fill-in Bottle_ID field and make field and button visible.
        '
        '

        If Batch_Cnt_Save Then Exit Sub


        Dim JCM_MAIN_disposition_code_split() As String = Nothing
        Try
            JCM_MAIN_disposition_code_split = Split(fctrl(JCM_MAIN_field_Disposition_indx).Ctrl.Text.Trim.ToUpper, " ")
        Catch ex As Exception
        End Try

        Dim JCM_MAIN_disposition_code_hit As Boolean = False
        Try
            JCM_MAIN_disposition_code_hit = (JCM_MAIN_disposition_code_split(0) = "DO") _
                                         Or (JCM_MAIN_disposition_code_split(0) = "DP") _
                                         Or (JCM_MAIN_disposition_code_split(0) = "DS")
        Catch ex As Exception
        End Try

        If JCM_MAIN_disposition_code_hit Then

            If fctrl(JCM_MAIN_field_Bottle_ID_indx).Ctrl.Text.IndexOf("_") < 0 Then
                If fctrl(JCM_MAIN_field_Bottle_ID_indx).Ctrl.Text.ToUpper.IndexOf("G") < 0 Then
                    fctrl(JCM_MAIN_field_Bottle_ID_indx).Ctrl.Text = (SaveDateTime.ToString("yyyy_MMdd_HHmm_ss") & " " & fctrl(JCM_MAIN_field_Bottle_ID_indx).Ctrl.Text).Trim
                End If
            End If

            fctrl(JCM_MAIN_field_Bottle_ID_indx).Ctrl.Visible = True
            fctrl(JCM_MAIN_field_Bottle_ID_indx).ctl_LabelDesc.Visible = True

            JCM_MAIN_Bottle_ID_zbtn_Clicked = False
            JCM_MAIN_Bottle_ID_zbtn.Visible = True
            JCM_MAIN_Bottle_ID_zbtn.Focus() : application_doevents(doevents_true)

            ' wait for user to press Bottle Labeled button

            Dim JCM_MAIN_Bottle_ID_zbtn_new_loc = New Point((JCM_MAIN_Bottle_ID_zbtn_orig_loc.X), (JCM_MAIN_Bottle_ID_zbtn_orig_loc.Y - 5))
            Dim flip As Boolean = True
            Dim flipcnt As Integer = 0
            Do While JCM_MAIN_Bottle_ID_zbtn_Clicked = False
                flipcnt += 1
                If flipcnt > 20 Then
                    flipcnt = 0
                    If flip Then
                        flip = False
                        JCM_MAIN_Bottle_ID_zbtn.Location = JCM_MAIN_Bottle_ID_zbtn_new_loc
                    Else
                        flip = True
                        JCM_MAIN_Bottle_ID_zbtn.Location = JCM_MAIN_Bottle_ID_zbtn_orig_loc
                    End If
                End If
                application_doevents(doevents_true)
                System.Threading.Thread.Sleep(7)
                application_doevents(doevents_true)
            Loop

            JCM_MAIN_Bottle_ID_zbtn.Location = JCM_MAIN_Bottle_ID_zbtn_orig_loc

            JCM_MAIN_Bottle_ID_zbtn.Visible = False : application_doevents(doevents_true)
            JCM_MAIN_Bottle_ID_zbtn_Clicked = False

            Dim key_hit As Boolean = False
            Do
                key_hit = False
                For iwait As Integer = 0 To 1
                    Do While (GetKeyState(Keys.F12) = -127)
                        key_hit = True
                        System.Threading.Thread.Sleep(2)
                        application_doevents(doevents_true)
                    Loop
                    Do While (GetAsyncKeyState(Keys.F12) <> 0)
                        key_hit = True
                        System.Threading.Thread.Sleep(2)
                        application_doevents(doevents_true)
                    Loop
                    Do While (My.Computer.Keyboard.AltKeyDown _
                   Or My.Computer.Keyboard.CtrlKeyDown _
                   Or My.Computer.Keyboard.ShiftKeyDown)
                        key_hit = True
                        System.Threading.Thread.Sleep(2)
                        application_doevents(doevents_true)
                    Loop
                    System.Threading.Thread.Sleep(2)
                Next
            Loop While key_hit

            keyboard_drain(Keys.F12)

            fctrl(JCM_MAIN_field_Bottle_ID_indx).Ctrl.Visible = False
            fctrl(JCM_MAIN_field_Bottle_ID_indx).ctl_LabelDesc.Visible = False

        End If

        If ((fctrl(JCM_MAIN_o_Mark_Type_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = JCM_MAIN_o_Mark_Type_comboitems_PIT_indx) Or
            (fctrl(JCM_MAIN_o_Mark_Type_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = JCM_MAIN_o_Mark_Type_comboitems_PIT_CLIP_indx)) Then

            If fctrl(JCM_MAIN_o_RecapYN_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = JCM_MAIN_o_RecapYN_comboitems_N_indx Then

                If fctrl(JCM_MAIN_o_Species_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = JCM_MAIN_o_Species_comboitems_RBT_indx Then
                    JCM_MAIN_o_New_RBT_cnt += 1
                    JCM_MAIN_New_RBT_cnt_display()
                    ' tally_click_Plus()
                ElseIf fctrl(JCM_MAIN_o_Species_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = JCM_MAIN_o_Species_comboitems_BNT_indx Then
                    JCM_MAIN_o_New_BNT_cnt += 1
                    JCM_MAIN_New_BNT_cnt_display()
                    ' tally_click_Plus()
                End If
            End If

        ElseIf ((fctrl(JCM_MAIN_o_Mark_Type_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = JCM_MAIN_o_Mark_Type_comboitems_LC_indx) Or
                (fctrl(JCM_MAIN_o_Mark_Type_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = JCM_MAIN_o_Mark_Type_comboitems_UC_indx)) Then

            If fctrl(JCM_MAIN_o_Species_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = JCM_MAIN_o_Species_comboitems_RBT_indx Then
                JCM_MAIN_o_New_RBT_CAUDAL_cnt += 1
                JCM_MAIN_New_RBT_CAUDAL_cnt_display()
            ElseIf fctrl(JCM_MAIN_o_Species_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = JCM_MAIN_o_Species_comboitems_BNT_indx Then
                JCM_MAIN_o_New_BNT_CAUDAL_cnt += 1
                JCM_MAIN_New_BNT_CAUDAL_cnt_display()
            End If

        End If


    End Sub


#End Region '                                                    JCM_MAIN_Save_Button_actions


#Region "JCM_MAIN_Keyboard_Intercept_actions_F8" '                                JCM_MAIN_Keyboard_Intercept_actions_F8 - add Mark

    Public Sub JCM_MAIN_Keyboard_Intercept_actions_F8(Optional sender As Object = Nothing, Optional e As System.Windows.Forms.KeyEventArgs = Nothing)

    End Sub

#End Region '                                          JCM_MAIN_Keyboard_Intercept_actions_F8 - add Mark


#Region "JCM_MAIN_Clear_Sample" '                                                 JCM_MAIN_Clear_Sample

    Public Sub JCM_MAIN_Clear_Sample()

        If JCM_MAIN_o_New_RBT_cnt_zbutton_indx >= 0 Then
            JCM_MAIN_o_New_RBT_cnt = 0
            JCM_MAIN_New_RBT_cnt_display()
        End If
        '  If JCM_MAIN_o_New_RBT_cnt_zpanel_indx >= 0 Then JCM_MAIN_o_New_RBT_cnt_zpanel.Visible = False

        If JCM_MAIN_o_New_RBT_CAUDAL_cnt_zbutton_indx >= 0 Then
            JCM_MAIN_o_New_RBT_CAUDAL_cnt = 0
            JCM_MAIN_New_RBT_CAUDAL_cnt_display()
        End If
        '  If JCM_MAIN_o_New_RBT_cnt_zpanel_indx >= 0 Then JCM_MAIN_o_New_RBT_cnt_zpanel.Visible = False

        If JCM_MAIN_o_New_BNT_cnt_zbutton_indx >= 0 Then
            JCM_MAIN_o_New_BNT_cnt = 0
            JCM_MAIN_New_BNT_cnt_display()
        End If
        '  If JCM_MAIN_o_New_BNT_cnt_zpanel_indx >= 0 Then JCM_MAIN_o_New_BNT_cnt_zpanel.Visible = False

        If JCM_MAIN_o_New_BNT_CAUDAL_cnt_zbutton_indx >= 0 Then
            JCM_MAIN_o_New_BNT_CAUDAL_cnt = 0
            JCM_MAIN_New_BNT_CAUDAL_cnt_display()
        End If
        '  If JCM_MAIN_o_New_BNT_cnt_zpanel_indx >= 0 Then JCM_MAIN_o_New_BNT_cnt_zpanel.Visible = False

    End Sub


#End Region '                                                           JCM_MAIN_Clear_Sample


#Region "JCM_MAIN_Clear_Specimen" '                                               JCM_MAIN_Clear_Specimen

    Public Sub JCM_MAIN_Clear_Specimen()

    End Sub


#End Region '                                                         JCM_MAIN_Clear_Specimen


#Region "JCM_MAIN_main__tabcontrol_SelectedIndexChanged" '                        JCM_MAIN_main__tabcontrol_SelectedIndexChanged


    Private Sub JCM_MAIN_main__tabcontrol_SelectedIndexChanged_addhandler(sender As Object, e As EventArgs)
        JCM_MAIN_main__tabcontrol_SelectedIndexChanged(Site_label)
    End Sub

    Public Sub JCM_MAIN_main__tabcontrol_SelectedIndexChanged(ByRef Site_label As Label, Optional sender As Object = Nothing, Optional e As EventArgs = Nothing)
        If Not (IsNothing(JCM_MAIN_Site_combobox)) Then
            If Not (IsNothing(JCM_MAIN_Site_combobox.Text)) Then
                Site_label.Text = JCM_MAIN_Site_combobox.Text
            Else
                Site_label.Text = ""
            End If
        Else
            Site_label.Text = ""
        End If
    End Sub

#End Region '                                  JCM_MAIN_main__tabcontrol_SelectedIndexChanged


#Region "JCM_MAIN_PitTagHistory_Hit" '                                            JCM_MAIN_PitTagHistory_Hit

    Public Sub JCM_MAIN_PitTagHistory_Hit(Optional Ytrue_Nfalse As Boolean = True)
        If Ytrue_Nfalse Then
            If JCM_MAIN_o_RecapYN_comboitems_Y_indx < 0 Then Exit Sub
            fctrl(JCM_MAIN_o_RecapYN_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = JCM_MAIN_o_RecapYN_comboitems_Y_indx
        Else
            'If JCM_MAIN_o_RecapYN_comboitems_N_indx < 0 Then Exit Sub
            'fctrl(JCM_MAIN_o_RecapYN_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = JCM_MAIN_o_RecapYN_comboitems_N_indx
            If JCM_MAIN_o_RecapYN_comboitems_BLANK_indx < 0 Then Exit Sub
            fctrl(JCM_MAIN_o_RecapYN_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = JCM_MAIN_o_RecapYN_comboitems_BLANK_indx
        End If
    End Sub


#End Region '                                                      JCM_MAIN_PitTagHistory_Hit


#Region "JCM_MAIN_Clear_Tag" '                                                    JCM_MAIN_Clear_Tag

    Public Sub JCM_MAIN_Clear_Tag()
        If JCM_MAIN_o_RecapYN_comboitems_N_indx < 0 Then Exit Sub
        fctrl(JCM_MAIN_o_RecapYN_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = JCM_MAIN_o_RecapYN_comboitems_N_indx
    End Sub


#End Region '                                                              JCM_MAIN_Clear_Tag



#Region "JCM_MAIN_New_Tag" '                                                    JCM_MAIN_New_Tag

    Public Sub JCM_MAIN_New_Tag()
        If JCM_MAIN_o_RecapYN_combobox_indx >= 0 Then
            fctrl(JCM_MAIN_o_RecapYN_combobox_indx).Required_tmp = True
        End If
        If JCM_MAIN_o_Mark_Type_comboitems_PIT_indx >= 0 Then
            fctrl(JCM_MAIN_o_Mark_Type_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = JCM_MAIN_o_Mark_Type_comboitems_PIT_indx
        End If
    End Sub


#End Region '                                                                JCM_MAIN_New_Tag



#Region "tab_Sample" '                                                          tab_Sample


    Private Sub JCM_MAIN_EF_MinutesSeconds_textbox_TextChanged_addhandler(sender As Object, e As EventArgs)
        If Form__main_init_in_progress() Then Exit Sub

        Dim minutes As Integer = 0
        Try
            minutes = CInt(JCM_MAIN_field_EF_Minutes_textbox.Text)
        Catch ex As Exception
            minutes = 0
        End Try

        Dim seconds As Integer = 0
        Try
            seconds = CInt(JCM_MAIN_field_EF_Seconds_textbox.Text)
        Catch ex As Exception
            seconds = 0
        End Try

        Dim tot_seconds = (minutes * 60) + seconds

        If JCM_MAIN_field_EF_SECS_textbox_indx >= 0 Then
            fctrl(JCM_MAIN_field_EF_SECS_textbox_indx).Ctrl.Text = tot_seconds.ToString
        End If

    End Sub


    Private Sub JCM_MAIN_Site_combobox_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) ' handler added at startup
        If Form__main_init_in_progress() Then Exit Sub

        ' parse site description
        '
        ' 0    (L LCR RM:  KM:  LAT:  LON: GIS_X:  GIS_Y:  )
        '
        ' 0    (L REACH: LCR SubReach: Upper  RM:  KM:  LAT:  LON: GIS_X:  GIS_Y: )
        '
        ' 60 (LCR R GEAR: EF RM:128.5 KM: 64.01 LAT: 222781.7611 LON: 572921.9212 GIS_X: -111.8119403 GIS_Y: 36.1658769 )							
        '

        Dim JCM_MAIN_Site_combobox_text As String = JCM_MAIN_Site_combobox.Text.Trim

        If JCM_MAIN_Site_combobox_text.Length <= 0 Then Exit Sub

        JCM_MAIN_Site_combobox_text = JCM_MAIN_Site_combobox_text.Replace("(", "").Trim
        JCM_MAIN_Site_combobox_text = JCM_MAIN_Site_combobox_text.Replace(")", "").Trim

        Do While (JCM_MAIN_Site_combobox_text.IndexOf("  ") >= 0)
            JCM_MAIN_Site_combobox_text = JCM_MAIN_Site_combobox_text.Replace("  ", " ")
        Loop

        JCM_MAIN_Site_combobox_text = JCM_MAIN_Site_combobox_text.Replace(": ", ":")


        If JCM_MAIN_Site_combobox_text.Length <= 0 Then Exit Sub

        Dim hit_Reach As Boolean = False

        Dim tokens() As String = Split(JCM_MAIN_Site_combobox_text, " ")

        For i As Integer = tokens.GetUpperBound(0) To 1 Step -1

            tokens(i) = tokens(i).ToUpper.Trim

            If tokens(i).IndexOf("GIS_X:") >= 0 Then
                fctrl(JCM_MAIN_field_GIS_X_indx).Ctrl.Text = tokens(i).Replace("GIS_X:", "").Trim
                tokens(i) = ""
            ElseIf tokens(i).IndexOf("GIS_Y:") >= 0 Then
                fctrl(JCM_MAIN_field_GIS_Y_indx).Ctrl.Text = tokens(i).Replace("GIS_Y:", "").Trim
                tokens(i) = ""
            ElseIf tokens(i).IndexOf("LAT:") >= 0 Then
                fctrl(JCM_MAIN_field_Lat_indx).Ctrl.Text = tokens(i).Replace("LAT:", "").Trim
                tokens(i) = ""
            ElseIf tokens(i).IndexOf("LON:") >= 0 Then
                fctrl(JCM_MAIN_field_Lon_indx).Ctrl.Text = tokens(i).Replace("LON:", "").Trim
                tokens(i) = ""
            ElseIf tokens(i).IndexOf("RM:") >= 0 Then
                fctrl(JCM_MAIN_field_RM_indx).Ctrl.Text = tokens(i).Replace("RM:", "").Trim
                tokens(i) = ""
            ElseIf tokens(i).IndexOf("KM:") >= 0 Then
                fctrl(JCM_MAIN_field_KM_indx).Ctrl.Text = tokens(i).Replace("KM:", "").Trim
                tokens(i) = ""
            ElseIf tokens(i).IndexOf("SUBREACH:") >= 0 Then
                fctrl(JCM_MAIN_field_SubReach_indx).Ctrl.Text = tokens(i).Replace("SUBREACH:", "").Trim
                tokens(i) = ""
            ElseIf tokens(i).IndexOf("REACH:") >= 0 Then
                fctrl(JCM_MAIN_field_Reach_indx).Ctrl.Text = tokens(i).Replace("REACH:", "").Trim
                tokens(i) = ""
                hit_Reach = True
            ElseIf tokens(i).IndexOf("LENGTH:") >= 0 Then
                fctrl(JCM_MAIN_field_Length_indx).Ctrl.Text = tokens(i).Replace("LENGTH:", "").Trim
                tokens(i) = ""

            ElseIf tokens(i).IndexOf("SITE_2:") >= 0 Then
                fctrl(JCM_MAIN_field_Site_2_indx).Ctrl.Text = tokens(i).Replace("SITE_2:", "").Trim
                tokens(i) = ""

            ElseIf tokens(i) = "L" Then
                fctrl(JCM_MAIN_field_Side_indx).Ctrl.Text = tokens(i)
                tokens(i) = ""
            ElseIf tokens(i) = "R" Then
                fctrl(JCM_MAIN_field_Side_indx).Ctrl.Text = tokens(i)
                tokens(i) = ""
            ElseIf tokens(i).IndexOf("SIDE:") >= 0 Then
                fctrl(JCM_MAIN_field_GIS_Y_indx).Ctrl.Text = tokens(i).Replace("SIDE:", "").Trim
                tokens(i) = ""

            ElseIf tokens(i).IndexOf("GEAR:") >= 0 Then
                tokens(i) = tokens(i).Replace("GEAR:", "").Trim
                Dim gear_indx As Integer = -1
                Try
                    gear_indx = Array.IndexOf(fctrl(JCM_MAIN_field_Gear_indx).Combo_codes, tokens(i))
                Catch ex As Exception
                End Try
                fctrl(JCM_MAIN_field_Gear_indx).ctl_ComboBox_dasa.SelectedIndex = gear_indx
                tokens(i) = ""
            End If
        Next


        If hit_Reach = False Then
            For i As Integer = 1 To tokens.GetUpperBound(0)
                If tokens(i).Length > 0 Then
                    fctrl(JCM_MAIN_field_Reach_indx).Ctrl.Text = tokens(i).Trim
                    Exit For
                End If
            Next
        End If


        JCM_MAIN_o_Species_combobox_SelectedIndexChanged(sender, e)
    End Sub


#End Region '                                                                      tab_Sample


#Region "tab_Specimen" '                                                          tab_Specimen

#Region "JCM_MAIN_o_Species_combobox_SelectedIndexChanged" '                      JCM_MAIN_o_Species_combobox

    Private Sub JCM_MAIN_o_Species_combobox_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) ' handler added at startup
        If Form__main_init_in_progress() Then Exit Sub

        If JCM_MAIN_o_Species_combobox_indx >= 0 Then

            If FishTag_textbox_TextChanged_GotPitTag Then

                If JCM_MAIN_o_Mark_Type_combobox_indx >= 0 Then

                    If ((fctrl(JCM_MAIN_o_Species_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = JCM_MAIN_o_Species_comboitems_RBT_indx) Or
                        (fctrl(JCM_MAIN_o_Species_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = JCM_MAIN_o_Species_comboitems_BNT_indx)) Then
                        If JCM_MAIN_o_Mark_Type_comboitems_PIT_CLIP_indx >= 0 Then
                            fctrl(JCM_MAIN_o_Mark_Type_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = JCM_MAIN_o_Mark_Type_comboitems_PIT_CLIP_indx
                        End If
                    Else
                        If JCM_MAIN_o_Mark_Type_comboitems_PIT_indx >= 0 Then
                            fctrl(JCM_MAIN_o_Mark_Type_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = JCM_MAIN_o_Mark_Type_comboitems_PIT_indx
                        End If
                    End If
                End If
            End If

            If fctrl(JCM_MAIN_o_Species_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = JCM_MAIN_o_Species_comboitems_HBC_indx Then
                fctrl(JCM_MAIN_o_Mark_Type_combobox_indx).Required_tmp = True
                ' fctrl(JCM_MAIN_o_Fish_Total_Length_textbox_indx).Required_tmp = True
                fctrl(JCM_MAIN_o_Fish_Fork_Length_textbox_indx).Required_tmp = True
                fctrl(JCM_MAIN_o_Fish_Weight_textbox_indx).Required_tmp = True
            Else
                fctrl(JCM_MAIN_o_Mark_Type_combobox_indx).Required_tmp = False
                ' fctrl(JCM_MAIN_o_Fish_Total_Length_textbox_indx).Required_tmp = False
                fctrl(JCM_MAIN_o_Fish_Fork_Length_textbox_indx).Required_tmp = False
                fctrl(JCM_MAIN_o_Fish_Weight_textbox_indx).Required_tmp = False
            End If
        End If

        JCM_MAIN_check_req_Fish_Total_Length()

        chkFields(sender, e)
    End Sub


    Private Sub JCM_MAIN_o_RecapYN_combobox_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) ' handler added at startup
        If Form__main_init_in_progress() Then Exit Sub
        JCM_MAIN_check_req_Fish_Total_Length()
        chkFields(sender, e)
    End Sub

    Private Sub JCM_MAIN_TripClipRecap_combobox_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) ' handler added at startup
        If Form__main_init_in_progress() Then Exit Sub
        JCM_MAIN_check_req_Fish_Total_Length()
        chkFields(sender, e)
    End Sub

    Private Sub JCM_MAIN_Clip2_Recap_combobox_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) ' handler added at startup
        If Form__main_init_in_progress() Then Exit Sub
        JCM_MAIN_check_req_Fish_Total_Length()
        chkFields(sender, e)
    End Sub

    Private Sub JCM_MAIN_Clip3_Recap_combobox_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) ' handler added at startup
        If Form__main_init_in_progress() Then Exit Sub
        JCM_MAIN_check_req_Fish_Total_Length()
        chkFields(sender, e)
    End Sub


    Private Sub JCM_MAIN_check_req_Fish_Total_Length()

        If Form__main_init_in_progress() Then Exit Sub

        fctrl(JCM_MAIN_o_Fish_Total_Length_textbox_indx).Required_tmp = False

        If fctrl(JCM_MAIN_o_Species_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = JCM_MAIN_o_Species_comboitems_HBC_indx Then
            'fctrl(JCM_MAIN_o_Fish_Total_Length_textbox_indx).Required_tmp = True
            'Exit Sub
            If fctrl(JCM_MAIN_o_RecapYN_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = JCM_MAIN_o_RecapYN_comboitems_Y_indx Then
                fctrl(JCM_MAIN_o_Fish_Total_Length_textbox_indx).Required_tmp = True
                Exit Sub
            End If
        End If

        If fctrl(JCM_MAIN_o_RecapYN_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = JCM_MAIN_o_RecapYN_comboitems_Y_indx Then
            fctrl(JCM_MAIN_o_Fish_Total_Length_textbox_indx).Required_tmp = True
            Exit Sub
        End If

        If fctrl(JCM_MAIN_TripClipRecap_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = JCM_MAIN_TripClipRecap_comboitems_Y_indx Then
            fctrl(JCM_MAIN_o_Fish_Total_Length_textbox_indx).Required_tmp = True
            Exit Sub
        End If

        If fctrl(JCM_MAIN_Clip2_Recap_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = JCM_MAIN_Clip2_Recap_comboitems_Y_indx Then
            fctrl(JCM_MAIN_o_Fish_Total_Length_textbox_indx).Required_tmp = True
            Exit Sub
        End If

        If fctrl(JCM_MAIN_Clip3_Recap_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = JCM_MAIN_Clip3_Recap_comboitems_Y_indx Then
            fctrl(JCM_MAIN_o_Fish_Total_Length_textbox_indx).Required_tmp = True
            Exit Sub
        End If

    End Sub


#End Region '                                JCM_MAIN_o_Species_combobox


#Region "JCM_MAIN_Bottle_ID"


    Public JCM_MAIN_Bottle_ID_zbtn_Clicked As Boolean = False
    Private Sub JCM_MAIN_Bottle_ID_zbtn_Click(sender As Object, e As EventArgs) ' handler added at startup
        JCM_MAIN_Bottle_ID_zbtn_Clicked = True
    End Sub
    Private Sub JCM_MAIN_Bottle_ID_zbtn_KeyUp(sender As Object, e As EventArgs) ' handler added at startup - Handles Bottle_ID_btn.KeyUp
        If (GetAsyncKeyState(Keys.Return) = 0) Then
            If (GetAsyncKeyState(Keys.Enter) = 0) Then
                Exit Sub
            End If
        End If
        JCM_MAIN_Bottle_ID_zbtn_Clicked = True
    End Sub

#End Region '                                                              JCM_MAIN_Bottle_ID


#Region "JCM_MAIN_Counts" '                      JCM_MAIN_Counts

    Private Sub JCM_MAIN_New_RBT_cnt_CLICK(sender As System.Object, e As System.EventArgs) ' handler added at startup

        If My.Computer.Keyboard.ShiftKeyDown Then
            JCM_MAIN_o_New_RBT_cnt -= 1
            If JCM_MAIN_o_New_RBT_cnt < 0 Then JCM_MAIN_o_New_RBT_cnt = 0
        Else
            JCM_MAIN_o_New_RBT_cnt += 1
        End If

        JCM_MAIN_New_RBT_cnt_display()
    End Sub
    Private Sub JCM_MAIN_New_RBT_cnt_display()
        JCM_MAIN_o_New_RBT_cnt_zbutton.Text = JCM_MAIN_o_New_RBT_cnt & " Rtag"
    End Sub

    Private Sub JCM_MAIN_New_RBT_CAUDAL_cnt_CLICK(sender As System.Object, e As System.EventArgs) ' handler added at startup

        If My.Computer.Keyboard.ShiftKeyDown Then
            JCM_MAIN_o_New_RBT_CAUDAL_cnt -= 1
            If JCM_MAIN_o_New_RBT_CAUDAL_cnt < 0 Then JCM_MAIN_o_New_RBT_CAUDAL_cnt = 0
        Else
            JCM_MAIN_o_New_RBT_CAUDAL_cnt += 1
        End If

        JCM_MAIN_New_RBT_CAUDAL_cnt_display()
    End Sub
    Private Sub JCM_MAIN_New_RBT_CAUDAL_cnt_display()
        JCM_MAIN_o_New_RBT_CAUDAL_cnt_zbutton.Text = JCM_MAIN_o_New_RBT_CAUDAL_cnt & " UC/LC"
    End Sub

    Private Sub JCM_MAIN_New_BNT_cnt_CLICK(sender As System.Object, e As System.EventArgs) ' handler added at startup

        If My.Computer.Keyboard.ShiftKeyDown Then
            JCM_MAIN_o_New_BNT_cnt -= 1
            If JCM_MAIN_o_New_BNT_cnt < 0 Then JCM_MAIN_o_New_BNT_cnt = 0
        Else
            JCM_MAIN_o_New_BNT_cnt += 1
        End If

        JCM_MAIN_New_BNT_cnt_display()
    End Sub
    Private Sub JCM_MAIN_New_BNT_cnt_display()
        JCM_MAIN_o_New_BNT_cnt_zbutton.Text = JCM_MAIN_o_New_BNT_cnt & " Btag"
    End Sub

    Private Sub JCM_MAIN_New_BNT_CAUDAL_cnt_CLICK(sender As System.Object, e As System.EventArgs) ' handler added at startup

        If My.Computer.Keyboard.ShiftKeyDown Then
            JCM_MAIN_o_New_BNT_CAUDAL_cnt -= 1
            If JCM_MAIN_o_New_BNT_CAUDAL_cnt < 0 Then JCM_MAIN_o_New_BNT_CAUDAL_cnt = 0
        Else
            JCM_MAIN_o_New_BNT_CAUDAL_cnt += 1
        End If

        JCM_MAIN_New_BNT_CAUDAL_cnt_display()
    End Sub
    Private Sub JCM_MAIN_New_BNT_CAUDAL_cnt_display()
        JCM_MAIN_o_New_BNT_CAUDAL_cnt_zbutton.Text = JCM_MAIN_o_New_BNT_CAUDAL_cnt & " UC/LC"
    End Sub


#End Region '                                                                 JCM_MAIN_Counts


#End Region '                                                                    tab_Specimen


#Region "tab_VIE" '                                                               tab_VIE


#Region "JCM_MAIN_VIE"


#End Region '                                                                    JCM_MAIN_VIE



#End Region '                                                                         tab_VIE



#End Region '                                                              JCM_MAIN



#Region "TRGD" '                                                        TRGD


#Region "TRGD_zctrl" '                                                        TRGD_zctrl

    Public TRGD_Bottle_ID_zbtn As Button = Nothing
    Public TRGD_Bottle_ID_zbtn_indx As Integer = -1
    Public TRGD_Bottle_ID_zbtn_orig_loc As System.Drawing.Point = Nothing

    Public TRGD_ScanBottleID_zpanel As Panel
    Public TRGD_ScanBottleID_zpanel_indx As Integer = -1

    Public TRGD_ScanFishTag_zradiobutton As RadioButton
    Public TRGD_ScanFishTag_zradiobutton_indx As Integer = -1

    Public TRGD_ScanBottleTag_zradiobutton As RadioButton
    Public TRGD_ScanBottleTag_zradiobutton_indx As Integer = -1

    Public TRGD_o_New_RBT_cnt_zpanel As Panel = New Panel
    Public TRGD_o_New_RBT_cnt_zpanel_indx As Integer = -1

    Public TRGD_o_New_RBT_cnt_zbutton_indx As Integer = -1
    Public TRGD_o_New_RBT_cnt_zbutton As Button = New Button
    Public TRGD_o_New_RBT_cnt As Integer = 0

    Public TRGD_o_New_RBT_CAUDAL_cnt_zbutton_indx As Integer = -1
    Public TRGD_o_New_RBT_CAUDAL_cnt_zbutton As Button = New Button
    Public TRGD_o_New_RBT_CAUDAL_cnt As Integer = 0

    Public TRGD_o_New_BNT_cnt_zpanel As Panel = New Panel
    Public TRGD_o_New_BNT_cnt_zpanel_indx As Integer = -1

    Public TRGD_o_New_BNT_cnt_zbutton_indx As Integer = -1
    Public TRGD_o_New_BNT_cnt_zbutton As Button = New Button
    Public TRGD_o_New_BNT_cnt As Integer = 0

    Public TRGD_o_New_BNT_CAUDAL_cnt_zbutton_indx As Integer = -1
    Public TRGD_o_New_BNT_CAUDAL_cnt_zbutton As Button = New Button
    Public TRGD_o_New_BNT_CAUDAL_cnt As Integer = 0



    Public Sub TRGD_zctrl()

        TRGD_Bottle_ID_zbtn_indx = zctrl_find_indx("Bottle_ID_btn") ' Bottle_ID_btn
        If TRGD_Bottle_ID_zbtn_indx >= 0 Then
            TRGD_Bottle_ID_zbtn = zctrl_button(TRGD_Bottle_ID_zbtn_indx)
            TRGD_Bottle_ID_zbtn_orig_loc = TRGD_Bottle_ID_zbtn.Location

            AddHandler TRGD_Bottle_ID_zbtn.Click, AddressOf TRGD_Bottle_ID_zbtn_Click
            AddHandler TRGD_Bottle_ID_zbtn.KeyUp, AddressOf TRGD_Bottle_ID_zbtn_KeyUp

        End If

        TRGD_ScanBottleID_zpanel_indx = zctrl_find_indx("ScanBottleID_panel")
        If TRGD_ScanBottleID_zpanel_indx >= 0 Then
            TRGD_ScanBottleID_zpanel = zctrl_panel(TRGD_ScanBottleID_zpanel_indx)
        End If

        TRGD_ScanFishTag_zradiobutton_indx = zctrl_find_indx("ScanFishTag_radiobutton")
        If TRGD_ScanFishTag_zradiobutton_indx >= 0 Then
            TRGD_ScanFishTag_zradiobutton = zctrl_radiobutton(TRGD_ScanFishTag_zradiobutton_indx)
            TRGD_ScanFishTag_zradiobutton.TabStop = True
        End If

        TRGD_ScanBottleTag_zradiobutton_indx = zctrl_find_indx("ScanBottleTag_radiobutton")
        If TRGD_ScanBottleTag_zradiobutton_indx >= 0 Then
            TRGD_ScanBottleTag_zradiobutton = zctrl_radiobutton(TRGD_ScanBottleTag_zradiobutton_indx)
            TRGD_ScanBottleTag_zradiobutton.TabStop = True

            AddHandler TRGD_ScanBottleTag_zradiobutton.CheckedChanged,
                AddressOf TRGD_ScanBottleTag_zradiobutton_CheckedChanged

            AddHandler TRGD_ScanBottleTag_zradiobutton.VisibleChanged,
                AddressOf TRGD_ScanBottleTag_zradiobutton_VisibleChanged

        End If

        'New_RBT_cnt_panel
        TRGD_o_New_RBT_cnt_zpanel_indx = zctrl_find_indx("CountR_panel")
        If TRGD_o_New_RBT_cnt_zpanel_indx >= 0 Then
            TRGD_o_New_RBT_cnt_zpanel = zctrl_panel(TRGD_o_New_RBT_cnt_zpanel_indx)
            TRGD_o_New_RBT_cnt_zpanel.TabStop = False
            TRGD_o_New_RBT_cnt_zpanel.Visible = True
        End If

        TRGD_o_New_RBT_cnt_zbutton_indx = zctrl_find_indx("New_RBT_cnt_button")
        If TRGD_o_New_RBT_cnt_zbutton_indx >= 0 Then
            TRGD_o_New_RBT_cnt_zbutton = zctrl_button(TRGD_o_New_RBT_cnt_zbutton_indx)
            TRGD_o_New_RBT_cnt_zbutton.TabStop = False

            AddHandler TRGD_o_New_RBT_cnt_zbutton.Click,
                AddressOf TRGD_New_RBT_cnt_CLICK

            'tally_click_display_alternate = True
            'tally_click_display_alternate_label = TRGD_o_New_RBT_cnt_zbutton
        End If

        TRGD_o_New_RBT_CAUDAL_cnt_zbutton_indx = zctrl_find_indx("New_RBT_CAUDAL_cnt_button")
        If TRGD_o_New_RBT_CAUDAL_cnt_zbutton_indx >= 0 Then
            TRGD_o_New_RBT_CAUDAL_cnt_zbutton = zctrl_button(TRGD_o_New_RBT_CAUDAL_cnt_zbutton_indx)
            TRGD_o_New_RBT_CAUDAL_cnt_zbutton.TabStop = False

            AddHandler TRGD_o_New_RBT_CAUDAL_cnt_zbutton.Click,
                AddressOf TRGD_New_RBT_CAUDAL_cnt_CLICK

            'tally_click_display_alternate = True
            'tally_click_display_alternate_label = TRGD_o_New_RBT_CAUDAL_cnt_zlabel
        End If


        'New_BNT_cnt_panel
        TRGD_o_New_BNT_cnt_zpanel_indx = zctrl_find_indx("CountB_panel")
        If TRGD_o_New_BNT_cnt_zpanel_indx >= 0 Then
            TRGD_o_New_BNT_cnt_zpanel = zctrl_panel(TRGD_o_New_BNT_cnt_zpanel_indx)
            TRGD_o_New_BNT_cnt_zpanel.TabStop = False
            TRGD_o_New_BNT_cnt_zpanel.Visible = True
        End If

        TRGD_o_New_BNT_cnt_zbutton_indx = zctrl_find_indx("New_BNT_cnt_button")
        If TRGD_o_New_BNT_cnt_zbutton_indx >= 0 Then
            TRGD_o_New_BNT_cnt_zbutton = zctrl_button(TRGD_o_New_BNT_cnt_zbutton_indx)
            TRGD_o_New_BNT_cnt_zbutton.TabStop = False

            AddHandler TRGD_o_New_BNT_cnt_zbutton.Click,
                AddressOf TRGD_New_BNT_cnt_CLICK

            'tally_click_display_alternate = True
            'tally_click_display_alternate_label = TRGD_o_New_BNT_cnt_zbutton
        End If


        TRGD_o_New_BNT_CAUDAL_cnt_zbutton_indx = zctrl_find_indx("New_BNT_CAUDAL_cnt_button")
        If TRGD_o_New_BNT_CAUDAL_cnt_zbutton_indx >= 0 Then
            TRGD_o_New_BNT_CAUDAL_cnt_zbutton = zctrl_button(TRGD_o_New_BNT_CAUDAL_cnt_zbutton_indx)
            TRGD_o_New_BNT_CAUDAL_cnt_zbutton.TabStop = False

            AddHandler TRGD_o_New_BNT_CAUDAL_cnt_zbutton.Click,
                AddressOf TRGD_New_BNT_CAUDAL_cnt_CLICK

            'tally_click_display_alternate = True
            'tally_click_display_alternate_label = TRGD_o_New_BNT_CAUDAL_cnt_zlabel
        End If

    End Sub


#End Region '                                                                  TRGD_zctrl


#Region "TRGD_fctrl" '                                                        TRGD_fctrl


    Public TRGD_field_s_Site_indx As Integer = -1
    Public TRGD_field_s_Length_indx As Integer = -1
    Public TRGD_field_s_Side_indx As Integer = -1
    Public TRGD_field_s_Reach_indx As Integer = -1
    Public TRGD_field_s_SubReach_indx As Integer = -1
    Public TRGD_field_s_RM_indx As Integer = -1
    Public TRGD_field_s_KM_indx As Integer = -1
    Public TRGD_field_s_Lat_indx As Integer = -1
    Public TRGD_field_s_Lon_indx As Integer = -1
    Public TRGD_field_s_GIS_Y_indx As Integer = -1
    Public TRGD_field_s_GIS_X_indx As Integer = -1
    Public TRGD_field_s_Site_2_indx As Integer = -1

    Public TRGD_field_s_Gear_indx As Integer = -1

    Public TRGD_s_Site_combobox As ComboBox = Nothing
    Public TRGD_s_Site_combobox_indx As Integer = -1

    Public TRGD_field_s_EF_SECS_textbox_indx As Integer = -1
    Public TRGD_field_s_EF_Minutes_textbox As TextBox = Nothing
    Public TRGD_field_s_EF_Minutes_textbox_indx As Integer = -1
    Public TRGD_field_s_EF_Seconds_textbox As TextBox = Nothing
    Public TRGD_field_s_EF_Seconds_textbox_indx As Integer = -1

    Public TRGD_s_Pass_combobox As ComboBox = Nothing
    Public TRGD_s_Pass_combobox_indx As Integer = -1
    Public TRGD_s_Pass_comboitems_1_indx As Integer = -2
    Public TRGD_s_Pass_comboitems_2_indx As Integer = -2
    Public TRGD_s_Pass_comboitems_BLANK_indx As Integer = -2

    Public TRGD_field_Tag_SAVE_SYS_DT_indx As Integer = -1

    Public TRGD_field_Disposition_indx As Integer = -1
    Public TRGD_field_Bottle_ID_indx As Integer = -1


    Public TRGD_o_Mark_Type_combobox_indx As Integer = -1
    Public TRGD_o_Mark_Type_comboitems_PIT_indx As Integer = -2
    Public TRGD_o_Mark_Type_comboitems_PIT_CLIP_indx As Integer = -2
    Public TRGD_o_Mark_Type_comboitems_LC_indx As Integer = -2
    Public TRGD_o_Mark_Type_comboitems_UC_indx As Integer = -2
    Public TRGD_o_Mark_Type_comboitems_AD_NEW_indx As Integer = -2
    Public TRGD_o_Mark_Type_comboitems_AD_OLD_indx As Integer = -2

    Public TRGD_o_Species_combobox_indx As Integer = -1
    Public TRGD_o_Species_comboitems_HBC_indx As Integer = -1
    Public TRGD_o_Species_comboitems_RBT_indx As Integer = -1
    Public TRGD_o_Species_comboitems_BNT_indx As Integer = -1

    Public TRGD_o_Fish_Total_Length_textbox_indx As Integer = -1
    Public TRGD_o_Fish_Fork_Length_textbox_indx As Integer = -1
    Public TRGD_o_Fish_Weight_textbox_indx As Integer = -1

    Public TRGD_o_RecapYN_combobox_indx As Integer = -1
    Public TRGD_o_RecapYN_comboitems_Y_indx As Integer = -2
    Public TRGD_o_RecapYN_comboitems_N_indx As Integer = -2
    Public TRGD_o_RecapYN_comboitems_BLANK_indx As Integer = -2


    Public Sub TRGD_fctrl()

        Dim i As Integer = 0


        TRGD_field_Disposition_indx = Array.IndexOf(fdef_str, "field_Disposition")
        TRGD_field_Bottle_ID_indx = Array.IndexOf(fdef_str, "field_Bottle_ID")

        TRGD_field_s_Site_indx = Array.IndexOf(fdef_str, "field_s_Site")
        TRGD_field_s_Length_indx = Array.IndexOf(fdef_str, "field_s_Length")
        TRGD_field_s_Side_indx = Array.IndexOf(fdef_str, "field_s_Side")
        TRGD_field_s_Reach_indx = Array.IndexOf(fdef_str, "field_s_Reach")
        TRGD_field_s_SubReach_indx = Array.IndexOf(fdef_str, "field_s_SubReach")
        TRGD_field_s_RM_indx = Array.IndexOf(fdef_str, "field_s_RM")
        TRGD_field_s_KM_indx = Array.IndexOf(fdef_str, "field_s_KM")
        TRGD_field_s_Lat_indx = Array.IndexOf(fdef_str, "field_s_Lat")
        TRGD_field_s_Lon_indx = Array.IndexOf(fdef_str, "field_s_Lon")
        TRGD_field_s_GIS_X_indx = Array.IndexOf(fdef_str, "field_s_GIS_X")
        TRGD_field_s_GIS_Y_indx = Array.IndexOf(fdef_str, "field_s_GIS_Y")
        TRGD_field_s_Site_2_indx = Array.IndexOf(fdef_str, "field_s_Site_2")
        TRGD_field_s_Gear_indx = Array.IndexOf(fdef_str, "field_s_Gear")


        TRGD_s_Site_combobox_indx = Array.IndexOf(fdef_str, "field_s_Site")
        If TRGD_s_Site_combobox_indx >= 0 Then
            TRGD_s_Site_combobox = fctrl(TRGD_s_Site_combobox_indx).ctl_ComboBox_dasa
            AddHandler TRGD_s_Site_combobox.SelectedIndexChanged, AddressOf TRGD_s_Site_combobox_SelectedIndexChanged
            AddHandler TRGD_s_Site_combobox.SelectedIndexChanged, AddressOf TRGD_main__tabcontrol_SelectedIndexChanged_addhandler
        End If


        TRGD_s_Site_combobox_indx = Array.IndexOf(fdef_str, "field_s_Pass")
        If TRGD_s_Pass_combobox_indx >= 0 Then
            TRGD_s_Pass_combobox = fctrl(TRGD_s_Pass_combobox_indx).ctl_ComboBox_dasa
            'AddHandler TRGD_s_Site_combobox.SelectedIndexChanged, AddressOf TRGD_s_Site_combobox_SelectedIndexChanged
            'AddHandler TRGD_s_Site_combobox.SelectedIndexChanged, AddressOf TRGD_main__tabcontrol_SelectedIndexChanged_addhandler

            If Not (IsNothing(fctrl(TRGD_s_Pass_combobox_indx).Combo_codes)) Then
                For i = 0 To fctrl(TRGD_s_Pass_combobox_indx).Combo_codes.GetUpperBound(0)
                    If TRGD_s_Pass_comboitems_1_indx < 0 Then
                        If (fctrl(TRGD_s_Pass_combobox_indx).Combo_codes(i).ToString.Trim = "1") Then
                            TRGD_s_Pass_comboitems_1_indx = i
                        End If
                    End If

                    If TRGD_s_Pass_comboitems_2_indx < 0 Then
                        If (fctrl(TRGD_s_Pass_combobox_indx).Combo_codes(i).ToString.Trim = "2") Then
                            TRGD_s_Pass_comboitems_2_indx = i
                        End If
                    End If

                    If TRGD_s_Pass_comboitems_BLANK_indx < 0 Then
                        If (fctrl(TRGD_s_Pass_combobox_indx).Combo_codes(i).ToString.Trim = "") Then
                            TRGD_s_Pass_comboitems_BLANK_indx = i
                        End If
                    End If
                Next
            End If
        End If


        TRGD_field_s_EF_SECS_textbox_indx = Array.IndexOf(fdef_str, "field_s_EF_SECS")
        TRGD_field_s_EF_Minutes_textbox_indx = Array.IndexOf(fdef_str, "field_s_EF_Minutes")
        TRGD_field_s_EF_Seconds_textbox_indx = Array.IndexOf(fdef_str, "field_s_EF_Seconds")
        If TRGD_field_s_EF_SECS_textbox_indx >= 0 Then
            If TRGD_field_s_EF_Minutes_textbox_indx >= 0 Then
                If TRGD_field_s_EF_Seconds_textbox_indx >= 0 Then
                    TRGD_field_s_EF_Minutes_textbox = fctrl(TRGD_field_s_EF_Minutes_textbox_indx).ctl_TextBox
                    TRGD_field_s_EF_Seconds_textbox = fctrl(TRGD_field_s_EF_Seconds_textbox_indx).ctl_TextBox
                    AddHandler TRGD_field_s_EF_Minutes_textbox.Validated, AddressOf TRGD_s_EF_MinutesSeconds_textbox_TextChanged_addhandler
                    AddHandler TRGD_field_s_EF_Seconds_textbox.Validated, AddressOf TRGD_s_EF_MinutesSeconds_textbox_TextChanged_addhandler
                End If
            End If
        End If

        TRGD_field_Tag_SAVE_SYS_DT_indx = Array.IndexOf(fdef_str, "field_Tag_SAVE_SYS_DT")

        TRGD_o_Mark_Type_combobox_indx = Array.IndexOf(fdef_str, "field_Mark_Type")

        If TRGD_o_Mark_Type_combobox_indx > -1 Then

            TRGD_o_Mark_Type_comboitems_PIT_indx = -2
            TRGD_o_Mark_Type_comboitems_PIT_CLIP_indx = -2

            If Not (IsNothing(fctrl(TRGD_o_Mark_Type_combobox_indx).Combo_codes)) Then
                For i = 0 To fctrl(TRGD_o_Mark_Type_combobox_indx).Combo_codes.GetUpperBound(0)

                    If TRGD_o_Mark_Type_comboitems_PIT_indx < 0 Then
                        If (fctrl(TRGD_o_Mark_Type_combobox_indx).Combo_codes(i).ToString.ToUpper = "PIT") Then
                            TRGD_o_Mark_Type_comboitems_PIT_indx = i
                        End If
                    End If

                    If TRGD_o_Mark_Type_comboitems_PIT_CLIP_indx < 0 Then
                        If ((fctrl(TRGD_o_Mark_Type_combobox_indx).Combo_codes(i).ToString.ToUpper = "PIT_CLIP") Or
                            (fctrl(TRGD_o_Mark_Type_combobox_indx).Combo_codes(i).ToString.ToUpper = "PITCLIP")) Then
                            TRGD_o_Mark_Type_comboitems_PIT_CLIP_indx = i
                        End If
                    End If

                    If TRGD_o_Mark_Type_comboitems_LC_indx < 0 Then
                        If (fctrl(TRGD_o_Mark_Type_combobox_indx).Combo_codes(i).ToString.ToUpper = "LC") Then
                            TRGD_o_Mark_Type_comboitems_LC_indx = i
                        End If
                    End If

                    If TRGD_o_Mark_Type_comboitems_UC_indx < 0 Then
                        If (fctrl(TRGD_o_Mark_Type_combobox_indx).Combo_codes(i).ToString.ToUpper = "UC") Then
                            TRGD_o_Mark_Type_comboitems_UC_indx = i
                        End If
                    End If


                    If TRGD_o_Mark_Type_comboitems_AD_NEW_indx < 0 Then
                        If (fctrl(TRGD_o_Mark_Type_combobox_indx).Combo_codes(i).ToString.ToUpper = "AD_NEW") Then
                            TRGD_o_Mark_Type_comboitems_UC_indx = i
                        End If
                    End If


                    If TRGD_o_Mark_Type_comboitems_AD_OLD_indx < 0 Then
                        If (fctrl(TRGD_o_Mark_Type_combobox_indx).Combo_codes(i).ToString.ToUpper = "AD_OLD") Then
                            TRGD_o_Mark_Type_comboitems_UC_indx = i
                        End If
                    End If

                Next
            End If
        End If


        TRGD_o_Species_combobox_indx = Array.IndexOf(fdef_str, "field_Species")
        If TRGD_o_Species_combobox_indx > -1 Then

            AddHandler fctrl(TRGD_o_Species_combobox_indx).ctl_ComboBox_dasa.SelectedIndexChanged, AddressOf TRGD_o_Species_combobox_SelectedIndexChanged

            TRGD_o_Species_comboitems_HBC_indx = -2
            TRGD_o_Species_comboitems_RBT_indx = -2
            TRGD_o_Species_comboitems_BNT_indx = -2
            If Not (IsNothing(fctrl(TRGD_o_Species_combobox_indx).Combo_codes)) Then
                For i = 0 To fctrl(TRGD_o_Species_combobox_indx).Combo_codes.GetUpperBound(0)

                    If TRGD_o_Species_comboitems_HBC_indx < 0 Then
                        If (fctrl(TRGD_o_Species_combobox_indx).Combo_codes(i).ToString.ToUpper = "HBC") Then
                            TRGD_o_Species_comboitems_HBC_indx = i
                        End If
                    End If

                    If TRGD_o_Species_comboitems_RBT_indx < 0 Then
                        If (fctrl(TRGD_o_Species_combobox_indx).Combo_codes(i).ToString.ToUpper = "RBT") Then
                            TRGD_o_Species_comboitems_RBT_indx = i
                        End If
                    End If

                    If TRGD_o_Species_comboitems_BNT_indx < 0 Then
                        If (fctrl(TRGD_o_Species_combobox_indx).Combo_codes(i).ToString.ToUpper = "BNT") Then
                            TRGD_o_Species_comboitems_BNT_indx = i
                        End If
                    End If

                Next
            End If
        End If

        TRGD_o_Fish_Total_Length_textbox_indx = Array.IndexOf(fdef_str, "field_Total_Length")

        TRGD_o_Fish_Fork_Length_textbox_indx = Array.IndexOf(fdef_str, "field_Fork_Length")

        TRGD_o_Fish_Weight_textbox_indx = Array.IndexOf(fdef_str, "field_Weight")

        TRGD_o_RecapYN_combobox_indx = Array.IndexOf(fdef_str, "field_RecapYN")

        TRGD_o_RecapYN_comboitems_Y_indx = -2
        TRGD_o_RecapYN_comboitems_N_indx = -2
        TRGD_o_RecapYN_comboitems_BLANK_indx = -2

        If TRGD_o_RecapYN_combobox_indx >= 0 Then
            If Not (IsNothing(fctrl(TRGD_o_RecapYN_combobox_indx).Combo_codes)) Then
                For i = 0 To fctrl(TRGD_o_RecapYN_combobox_indx).Combo_codes.GetUpperBound(0)

                    If TRGD_o_RecapYN_comboitems_BLANK_indx < 0 Then
                        If ((fctrl(TRGD_o_RecapYN_combobox_indx).Combo_codes(i).Trim.Length <= 0)) Then
                            TRGD_o_RecapYN_comboitems_BLANK_indx = i
                        End If
                    End If

                    If TRGD_o_RecapYN_comboitems_Y_indx < 0 Then
                        If ((fctrl(TRGD_o_RecapYN_combobox_indx).Combo_codes(i).ToString.ToUpper = "Y") Or
                            (fctrl(TRGD_o_RecapYN_combobox_indx).Combo_codes(i).ToString.ToUpper = "YES")) Then
                            TRGD_o_RecapYN_comboitems_Y_indx = i
                        End If
                    End If

                    If TRGD_o_RecapYN_comboitems_N_indx < 0 Then
                        If ((fctrl(TRGD_o_RecapYN_combobox_indx).Combo_codes(i).ToString.ToUpper = "N") Or
                            (fctrl(TRGD_o_RecapYN_combobox_indx).Combo_codes(i).ToString.ToUpper = "NO")) Then
                            TRGD_o_RecapYN_comboitems_N_indx = i
                        End If
                    End If
                Next
            End If
        End If

        If TRGD_field_Disposition_indx >= 0 Then
            AddHandler(fctrl(TRGD_field_Disposition_indx).ctl_ComboBox_dasa).SelectedValueChanged,
                AddressOf TRGD_Disposition_SelectedValueChanged
        End If

        If ((TRGD_s_Pass_combobox_indx >= 0) And (TRGD_o_Mark_Type_combobox_indx >= 0)) Then
            AddHandler(fctrl(TRGD_s_Pass_combobox_indx).ctl_ComboBox_dasa).SelectedValueChanged,
                AddressOf TRGD_Pass_MarkType_SelectedValueChanged
            AddHandler(fctrl(TRGD_o_Mark_Type_combobox_indx).ctl_ComboBox_dasa).SelectedValueChanged,
                AddressOf TRGD_Pass_MarkType_SelectedValueChanged
        End If

    End Sub

#End Region '                                                                  TRGD_fctrl


#Region "TRGD_Init_Beyond_Declarative" '                                      TRGD_Init_Beyond_Declarative

    Public Sub TRGD_Init_Beyond_Declarative()

        ' Sys_Options_GUI_Interface_DataSteward_radiobutton.Checked = True


        'TRGD_Tailored_Init_Beyond_Declarative_Bottle_ID()
        'TRGD_Tailored_Init_Beyond_Declarative_VIE()

    End Sub


#End Region '                                                TRGD_Init_Beyond_Declarative


#Region "TRGD_GUI_Defaults_and_Inits"

    Private Sub TRGD_set_GUI_Defaults_and_Inits()


    End Sub

#End Region '                                                 TRGD_GUI_Defaults_and_Inits


#Region "TRGD_input_TextChanged_Pre_chkFields" '                              TRGD_input_TextChanged_Pre_chkFields

    Public Sub TRGD_input_TextChanged_Pre_chkFields(Optional sender As System.Object = Nothing, Optional e As System.EventArgs = Nothing)


    End Sub


#End Region '                                        TRGD_input_TextChanged_Pre_chkFields


#Region "TRGD_chkFields" '                                                    TRGD_chkFields

    Public Sub TRGD_chkFields(Optional sender As System.Object = Nothing, Optional e As System.EventArgs = Nothing)


    End Sub

#End Region '                                                              TRGD_chkFields


#Region "TRGD_Disposition_actions" '                                          TRGD_Disposition_actions

    Public Sub TRGD_Disposition_SelectedValueChanged(sender As Object, e As EventArgs)

        If form__main_IsLoading Then Exit Sub

        Dim TRGD_disposition_code_split() As String = Nothing
        Try
            TRGD_disposition_code_split = Split(fctrl(TRGD_field_Disposition_indx).Ctrl.Text.Trim.ToUpper, " ")
        Catch ex As Exception
        End Try

        Dim TRGD_disposition_code_hit As Boolean = False
        Try
            TRGD_disposition_code_hit = (TRGD_disposition_code_split(0) = "DO") _
                                         Or (TRGD_disposition_code_split(0) = "DP") _
                                         Or (TRGD_disposition_code_split(0) = "DS")
        Catch ex As Exception
            TRGD_disposition_code_hit = False
        End Try

        fctrl(TRGD_field_Bottle_ID_indx).Ctrl.Visible = TRGD_disposition_code_hit
        fctrl(TRGD_field_Bottle_ID_indx).ctl_LabelDesc.Visible = TRGD_disposition_code_hit

        If TRGD_ScanBottleID_zpanel_indx >= 0 Then
            If TRGD_disposition_code_hit Then TagScan_AlternateTextbox_redirect_was_ever_activated = True
            TRGD_ScanBottleID_zpanel.Visible = TRGD_disposition_code_hit
        End If

    End Sub


#End Region '                                                    TRGD_Disposition_actions


#Region "TRGD_ScanBottleTag_zradiobutton_actions" '                           TRGD_ScanBottleTag_zradiobutton_actions


    Public Sub TRGD_ScanBottleTag_zradiobutton_CheckedChanged(sender As Object, e As EventArgs) 'Handles TRGD_ScanBottleTag_zradiobutton.CheckedChanged
        If form__main_IsLoading Then Exit Sub

        Dim TRGD_ScanBottleTag_zradiobutton_Checked As Boolean = TRGD_ScanBottleTag_zradiobutton.Checked

        If TRGD_ScanBottleTag_zradiobutton.Checked Then
            TagScan_AlternateTextbox_redirect = True
            TagScan_AlternateTextbox = fctrl(TRGD_field_Bottle_ID_indx).ctl_TextBox
        Else
            TagScan_AlternateTextbox_redirect = False
        End If

        TRGD_ScanFishTag_zradiobutton.TabStop = True
        TRGD_ScanBottleTag_zradiobutton.TabStop = True

    End Sub


    Public Sub TRGD_ScanBottleTag_zradiobutton_VisibleChanged(sender As Object, e As EventArgs) 'Handles TRGD_ScanBottleTag_zradiobutton
        If form__main_IsLoading Then Exit Sub
        TRGD_ScanFishTag_zradiobutton.Checked = True
    End Sub


#End Region '                                     TRGD_ScanBottleTag_zradiobutton_actions


#Region "TRGD_Save_Button_actions" '                                          TRGD_Save_Button_actions

    Public Sub TRGD_Save_Button_actions(Optional ByVal SaveDateTime As Date = sys_default_date)

        If TRGD_field_Tag_SAVE_SYS_DT_indx >= 0 Then
            fctrl(TRGD_field_Tag_SAVE_SYS_DT_indx).Ctrl.Text = SaveDateTime.ToString("MM/dd/yyyy HH:mm:ss")
        End If


        '  Bottle label logic
        '
        ' fill-in Bottle_ID field and make field and button visible.
        '
        '

        If Batch_Cnt_Save Then Exit Sub


        Dim TRGD_disposition_code_split() As String = Nothing
        Try
            TRGD_disposition_code_split = Split(fctrl(TRGD_field_Disposition_indx).Ctrl.Text.Trim.ToUpper, " ")
        Catch ex As Exception
        End Try

        Dim TRGD_disposition_code_hit As Boolean = False
        Try
            TRGD_disposition_code_hit = (TRGD_disposition_code_split(0) = "DO") _
                                         Or (TRGD_disposition_code_split(0) = "DP") _
                                         Or (TRGD_disposition_code_split(0) = "DS")
        Catch ex As Exception
        End Try

        If TRGD_disposition_code_hit Then

            Save_button.Enabled = False
            CommonTailored_Save_Button_actions_wait = True

            If fctrl(TRGD_field_Bottle_ID_indx).Ctrl.Text.IndexOf("_") < 0 Then
                If fctrl(TRGD_field_Bottle_ID_indx).Ctrl.Text.ToUpper.IndexOf("G") < 0 Then
                    fctrl(TRGD_field_Bottle_ID_indx).Ctrl.Text = (SaveDateTime.ToString("yyyy_MMdd_HHmm_ss") & " " & fctrl(TRGD_field_Bottle_ID_indx).Ctrl.Text).Trim
                End If
            End If


            fctrl(TRGD_field_Bottle_ID_indx).Ctrl.Visible = True
            fctrl(TRGD_field_Bottle_ID_indx).ctl_LabelDesc.Visible = True

            TRGD_Bottle_ID_zbtn_Clicked = False
            TRGD_Bottle_ID_zbtn.Visible = True
            TRGD_Bottle_ID_zbtn.Focus() ': application_doevents(doevents_true)

            ' wait for user to press Bottle Labeled button

            Dim TRGD_Bottle_ID_zbtn_new_loc = New Point((TRGD_Bottle_ID_zbtn_orig_loc.X), (TRGD_Bottle_ID_zbtn_orig_loc.Y - 5))
            Dim flip As Boolean = True
            Dim flipcnt As Integer = 0
            'Do While TRGD_Bottle_ID_zbtn_Clicked = False
            '    flipcnt += 1
            '    If flipcnt > 20 Then
            '        flipcnt = 0
            '        If flip Then
            '            flip = False
            '            TRGD_Bottle_ID_zbtn.Location = TRGD_Bottle_ID_zbtn_new_loc
            '        Else
            '            flip = True
            '            TRGD_Bottle_ID_zbtn.Location = TRGD_Bottle_ID_zbtn_orig_loc
            '        End If
            '    End If
            '    'application_doevents(doevents_true)
            '    System.Threading.Thread.Sleep(7)
            'Loop

            TRGD_Bottle_ID_zbtn.Location = TRGD_Bottle_ID_zbtn_orig_loc

            'TRGD_Bottle_ID_zbtn.Visible = False ': application_doevents(doevents_true)
            'TRGD_Bottle_ID_zbtn_Clicked = False

            'Dim key_hit As Boolean = False
            'Do
            '    key_hit = False
            '    For iwait As Integer = 0 To 1
            '        'Do While (GetKeyState(Keys.F12) = -127)
            '        '    key_hit = True
            '        '    System.Threading.Thread.Sleep(2)
            '        '    application_doevents(doevents_true)
            '        'Loop
            '        Do While (GetAsyncKeyState(Keys.F12) <> 0)
            '            key_hit = True
            '            System.Threading.Thread.Sleep(2)
            '            application_doevents(doevents_true)
            '        Loop
            '        ' Do While (My.Computer.Keyboard.AltKeyDown _
            '        'Or My.Computer.Keyboard.CtrlKeyDown _
            '        'Or My.Computer.Keyboard.ShiftKeyDown)
            '        '     key_hit = True
            '        '     System.Threading.Thread.Sleep(2)
            '        '     application_doevents(doevents_true)
            '        ' Loop
            '        System.Threading.Thread.Sleep(2)
            '    Next
            'Loop While key_hit

            keyboard_drain(Keys.F12)

            'fctrl(TRGD_field_Bottle_ID_indx).Ctrl.Visible = False
            'fctrl(TRGD_field_Bottle_ID_indx).ctl_LabelDesc.Visible = False

        End If

        If ((fctrl(TRGD_o_Mark_Type_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = TRGD_o_Mark_Type_comboitems_PIT_indx) Or
           ((fctrl(TRGD_o_Mark_Type_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = TRGD_o_Mark_Type_comboitems_PIT_CLIP_indx))) Then

            If fctrl(TRGD_o_RecapYN_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = TRGD_o_RecapYN_comboitems_N_indx Then

                If fctrl(TRGD_o_Species_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = TRGD_o_Species_comboitems_RBT_indx Then
                    TRGD_o_New_RBT_cnt += 1
                    TRGD_New_RBT_cnt_display()
                    ' tally_click_Plus()
                ElseIf fctrl(TRGD_o_Species_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = TRGD_o_Species_comboitems_BNT_indx Then
                    TRGD_o_New_BNT_cnt += 1
                    TRGD_New_BNT_cnt_display()
                    ' tally_click_Plus()
                End If
            End If

        ElseIf ((fctrl(TRGD_o_Mark_Type_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = TRGD_o_Mark_Type_comboitems_LC_indx) Or
                (fctrl(TRGD_o_Mark_Type_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = TRGD_o_Mark_Type_comboitems_UC_indx)) Then

            If fctrl(TRGD_o_Species_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = TRGD_o_Species_comboitems_RBT_indx Then
                TRGD_o_New_RBT_CAUDAL_cnt += 1
                TRGD_New_RBT_CAUDAL_cnt_display()
            ElseIf fctrl(TRGD_o_Species_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = TRGD_o_Species_comboitems_BNT_indx Then
                TRGD_o_New_BNT_CAUDAL_cnt += 1
                TRGD_New_BNT_CAUDAL_cnt_display()
            End If

        End If


    End Sub


#End Region '                                                    TRGD_Save_Button_actions


#Region "TRGD_Keyboard_Intercept_actions_F8" '                                TRGD_Keyboard_Intercept_actions_F8 - add Mark

    Public Sub TRGD_Keyboard_Intercept_actions_F8(Optional sender As Object = Nothing, Optional e As System.Windows.Forms.KeyEventArgs = Nothing)

    End Sub

#End Region '                                          TRGD_Keyboard_Intercept_actions_F8 - add Mark


#Region "TRGD_Clear_Sample" '                                                 TRGD_Clear_Sample

    Public Sub TRGD_Clear_Sample()

        If TRGD_o_New_RBT_cnt_zbutton_indx >= 0 Then
            TRGD_o_New_RBT_cnt = 0
            TRGD_New_RBT_cnt_display()
        End If
        '  If TRGD_o_New_RBT_cnt_zpanel_indx >= 0 Then TRGD_o_New_RBT_cnt_zpanel.Visible = False

        If TRGD_o_New_RBT_CAUDAL_cnt_zbutton_indx >= 0 Then
            TRGD_o_New_RBT_CAUDAL_cnt = 0
            TRGD_New_RBT_CAUDAL_cnt_display()
        End If
        '  If TRGD_o_New_RBT_cnt_zpanel_indx >= 0 Then TRGD_o_New_RBT_cnt_zpanel.Visible = False

        If TRGD_o_New_BNT_cnt_zbutton_indx >= 0 Then
            TRGD_o_New_BNT_cnt = 0
            TRGD_New_BNT_cnt_display()
        End If
        '  If TRGD_o_New_BNT_cnt_zpanel_indx >= 0 Then TRGD_o_New_BNT_cnt_zpanel.Visible = False

        If TRGD_o_New_BNT_CAUDAL_cnt_zbutton_indx >= 0 Then
            TRGD_o_New_BNT_CAUDAL_cnt = 0
            TRGD_New_BNT_CAUDAL_cnt_display()
        End If
        '  If TRGD_o_New_BNT_cnt_zpanel_indx >= 0 Then TRGD_o_New_BNT_cnt_zpanel.Visible = False

    End Sub


#End Region '                                                           TRGD_Clear_Sample


#Region "TRGD_Clear_Specimen" '                                               TRGD_Clear_Specimen

    Public Sub TRGD_Clear_Specimen()

    End Sub


#End Region '                                                         TRGD_Clear_Specimen


#Region "TRGD_main__tabcontrol_SelectedIndexChanged" '                        TRGD_main__tabcontrol_SelectedIndexChanged


    Private Sub TRGD_main__tabcontrol_SelectedIndexChanged_addhandler(sender As Object, e As EventArgs)
        TRGD_main__tabcontrol_SelectedIndexChanged(Site_label)
    End Sub

    Public Sub TRGD_main__tabcontrol_SelectedIndexChanged(ByRef Site_label As Label, Optional sender As Object = Nothing, Optional e As EventArgs = Nothing)
        If Not (IsNothing(TRGD_s_Site_combobox)) Then
            If Not (IsNothing(TRGD_s_Site_combobox.Text)) Then
                Site_label.Text = TRGD_s_Site_combobox.Text
            Else
                Site_label.Text = ""
            End If
        Else
            Site_label.Text = ""
        End If
    End Sub

#End Region '                                  TRGD_main__tabcontrol_SelectedIndexChanged


#Region "TRGD_PitTagHistory_Hit" '                                            TRGD_PitTagHistory_Hit

    Public Sub TRGD_PitTagHistory_Hit(Optional Ytrue_Nfalse As Boolean = True)
        If Ytrue_Nfalse Then
            If TRGD_o_RecapYN_comboitems_Y_indx < 0 Then Exit Sub
            fctrl(TRGD_o_RecapYN_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = TRGD_o_RecapYN_comboitems_Y_indx
        Else
            'If TRGD_o_RecapYN_comboitems_N_indx < 0 Then Exit Sub
            'fctrl(TRGD_o_RecapYN_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = TRGD_o_RecapYN_comboitems_N_indx

            ' 2018-09-06 pre Josh - turned off blanking of ReCap Yes/No
            'If TRGD_o_RecapYN_comboitems_BLANK_indx < 0 Then Exit Sub
            'fctrl(TRGD_o_RecapYN_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = TRGD_o_RecapYN_comboitems_BLANK_indx
        End If
    End Sub


#End Region '                                                      TRGD_PitTagHistory_Hit


    ' TRGD_New_Tag
#Region "TRGD_New_Tag" '                                                    TRGD_New_Tag

    Public Sub TRGD_New_Tag()
        If TRGD_o_RecapYN_combobox_indx >= 0 Then
            fctrl(TRGD_o_RecapYN_combobox_indx).Required_tmp = True
        End If

        '    If TRGD_o_Mark_Type_comboitems_PIT_CLIP_indx >= 0 Then
        '        fctrl(TRGD_o_Mark_Type_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = TRGD_o_Mark_Type_comboitems_PIT_CLIP_indx
        '    ElseIf TRGD_o_Mark_Type_comboitems_PIT_indx >= 0 Then
        '        fctrl(TRGD_o_Mark_Type_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = TRGD_o_Mark_Type_comboitems_PIT_indx
        '    End If
    End Sub


#End Region '                                                                TRGD_New_Tag


#Region "TRGD_Clear_Tag" '                                                    TRGD_Clear_Tag

    Public Sub TRGD_Clear_Tag()
        If TRGD_o_RecapYN_comboitems_N_indx < 0 Then Exit Sub
        fctrl(TRGD_o_RecapYN_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = TRGD_o_RecapYN_comboitems_N_indx
    End Sub


#End Region '                                                              TRGD_Clear_Tag


#Region "tab_Sample" '                                                          tab_Sample


    Private Sub TRGD_s_EF_MinutesSeconds_textbox_TextChanged_addhandler(sender As Object, e As EventArgs)
        If Form__main_init_in_progress() Then Exit Sub

        Dim minutes As Integer = 0
        Try
            minutes = CInt(TRGD_field_s_EF_Minutes_textbox.Text)
        Catch ex As Exception
            minutes = 0
        End Try

        Dim seconds As Integer = 0
        Try
            seconds = CInt(TRGD_field_s_EF_Seconds_textbox.Text)
        Catch ex As Exception
            seconds = 0
        End Try

        Dim tot_seconds = (minutes * 60) + seconds

        If TRGD_field_s_EF_SECS_textbox_indx >= 0 Then
            fctrl(TRGD_field_s_EF_SECS_textbox_indx).Ctrl.Text = tot_seconds.ToString
        End If

    End Sub


    Private Sub TRGD_s_Site_combobox_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) ' handler added at startup
        If Form__main_init_in_progress() Then Exit Sub

        ' parse site description
        '
        ' 0    (L LCR RM:  KM:  LAT:  LON: GIS_X:  GIS_Y:  )
        '
        ' 0    (L REACH: LCR SubReach: Upper  RM:  KM:  LAT:  LON: GIS_X:  GIS_Y: )
        '
        ' 60 (LCR R GEAR: EF RM:128.5 KM: 64.01 LAT: 222781.7611 LON: 572921.9212 GIS_X: -111.8119403 GIS_Y: 36.1658769 )							
        '

        Dim TRGD_s_Site_combobox_text As String = TRGD_s_Site_combobox.Text.Trim

        If TRGD_s_Site_combobox_text.Length <= 0 Then Exit Sub

        TRGD_s_Site_combobox_text = TRGD_s_Site_combobox_text.Replace("(", "").Trim
        TRGD_s_Site_combobox_text = TRGD_s_Site_combobox_text.Replace(")", "").Trim

        Do While (TRGD_s_Site_combobox_text.IndexOf("  ") >= 0)
            TRGD_s_Site_combobox_text = TRGD_s_Site_combobox_text.Replace("  ", " ")
        Loop

        TRGD_s_Site_combobox_text = TRGD_s_Site_combobox_text.Replace(": ", ":")


        If TRGD_s_Site_combobox_text.Length <= 0 Then Exit Sub

        Dim hit_Reach As Boolean = False

        Dim tokens() As String = Split(TRGD_s_Site_combobox_text, " ")

        For i As Integer = tokens.GetUpperBound(0) To 1 Step -1

            tokens(i) = tokens(i).ToUpper.Trim

            If tokens(i).IndexOf("GIS_X:") >= 0 Then
                fctrl(TRGD_field_s_GIS_X_indx).Ctrl.Text = tokens(i).Replace("GIS_X:", "").Trim
                tokens(i) = ""
            ElseIf tokens(i).IndexOf("GIS_Y:") >= 0 Then
                fctrl(TRGD_field_s_GIS_Y_indx).Ctrl.Text = tokens(i).Replace("GIS_Y:", "").Trim
                tokens(i) = ""
            ElseIf tokens(i).IndexOf("LAT:") >= 0 Then
                fctrl(TRGD_field_s_Lat_indx).Ctrl.Text = tokens(i).Replace("LAT:", "").Trim
                tokens(i) = ""
            ElseIf tokens(i).IndexOf("LON:") >= 0 Then
                fctrl(TRGD_field_s_Lon_indx).Ctrl.Text = tokens(i).Replace("LON:", "").Trim
                tokens(i) = ""
            ElseIf tokens(i).IndexOf("RM:") >= 0 Then
                fctrl(TRGD_field_s_RM_indx).Ctrl.Text = tokens(i).Replace("RM:", "").Trim
                tokens(i) = ""
            ElseIf tokens(i).IndexOf("KM:") >= 0 Then
                fctrl(TRGD_field_s_KM_indx).Ctrl.Text = tokens(i).Replace("KM:", "").Trim
                tokens(i) = ""
            ElseIf tokens(i).IndexOf("SUBREACH:") >= 0 Then
                fctrl(TRGD_field_s_SubReach_indx).Ctrl.Text = tokens(i).Replace("SUBREACH:", "").Trim
                tokens(i) = ""
            ElseIf tokens(i).IndexOf("REACH:") >= 0 Then
                fctrl(TRGD_field_s_Reach_indx).Ctrl.Text = tokens(i).Replace("REACH:", "").Trim
                tokens(i) = ""
                hit_Reach = True
            ElseIf tokens(i).IndexOf("LENGTH:") >= 0 Then
                fctrl(TRGD_field_s_Length_indx).Ctrl.Text = tokens(i).Replace("LENGTH:", "").Trim
                tokens(i) = ""

            ElseIf tokens(i).IndexOf("SITE_2:") >= 0 Then
                fctrl(TRGD_field_s_Site_2_indx).Ctrl.Text = tokens(i).Replace("SITE_2:", "").Trim
                tokens(i) = ""

            ElseIf tokens(i) = "L" Then
                fctrl(TRGD_field_s_Side_indx).Ctrl.Text = tokens(i)
                tokens(i) = ""
            ElseIf tokens(i) = "R" Then
                fctrl(TRGD_field_s_Side_indx).Ctrl.Text = tokens(i)
                tokens(i) = ""
            ElseIf tokens(i).IndexOf("SIDE:") >= 0 Then
                fctrl(TRGD_field_s_GIS_Y_indx).Ctrl.Text = tokens(i).Replace("SIDE:", "").Trim
                tokens(i) = ""

            ElseIf tokens(i).IndexOf("GEAR:") >= 0 Then
                tokens(i) = tokens(i).Replace("GEAR:", "").Trim
                Dim gear_indx As Integer = -1
                Try
                    gear_indx = Array.IndexOf(fctrl(TRGD_field_s_Gear_indx).Combo_codes, tokens(i))
                Catch ex As Exception
                End Try
                fctrl(TRGD_field_s_Gear_indx).ctl_ComboBox_dasa.SelectedIndex = gear_indx
                tokens(i) = ""
            End If
        Next


        If hit_Reach = False Then
            For i As Integer = 1 To tokens.GetUpperBound(0)
                If tokens(i).Length > 0 Then
                    fctrl(TRGD_field_s_Reach_indx).Ctrl.Text = tokens(i).Trim
                    Exit For
                End If
            Next
        End If


        TRGD_o_Species_combobox_SelectedIndexChanged(sender, e)
    End Sub


#End Region '                                                                  tab_Sample


#Region "tab_Specimen" '                                                          tab_Specimen

#Region "TRGD_o_Species_combobox_SelectedIndexChanged" '                      TRGD_o_Species_combobox

    Private Sub TRGD_o_Species_combobox_SelectedIndexChanged(sender As System.Object, e As System.EventArgs) ' handler added at startup
        If Form__main_init_in_progress() Then Exit Sub

        If TRGD_o_Species_combobox_indx >= 0 Then

            If FishTag_textbox_TextChanged_GotPitTag Then

                If TRGD_o_Mark_Type_combobox_indx >= 0 Then

                    If ((fctrl(TRGD_o_Species_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = TRGD_o_Species_comboitems_RBT_indx) Or
                        (fctrl(TRGD_o_Species_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = TRGD_o_Species_comboitems_BNT_indx)) Then
                        If TRGD_o_Mark_Type_comboitems_PIT_CLIP_indx >= 0 Then
                            fctrl(TRGD_o_Mark_Type_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = TRGD_o_Mark_Type_comboitems_PIT_CLIP_indx
                        End If
                    Else
                        If TRGD_o_Mark_Type_comboitems_PIT_indx >= 0 Then
                            fctrl(TRGD_o_Mark_Type_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = TRGD_o_Mark_Type_comboitems_PIT_indx
                        End If
                    End If
                End If
            End If

            If fctrl(TRGD_o_Species_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = TRGD_o_Species_comboitems_HBC_indx Then
                fctrl(TRGD_o_Mark_Type_combobox_indx).Required_tmp = True
                fctrl(TRGD_o_Fish_Total_Length_textbox_indx).Required_tmp = True
                fctrl(TRGD_o_Fish_Fork_Length_textbox_indx).Required_tmp = True
                fctrl(TRGD_o_Fish_Weight_textbox_indx).Required_tmp = True
            Else
                fctrl(TRGD_o_Mark_Type_combobox_indx).Required_tmp = False
                fctrl(TRGD_o_Fish_Total_Length_textbox_indx).Required_tmp = False
                fctrl(TRGD_o_Fish_Fork_Length_textbox_indx).Required_tmp = False
                fctrl(TRGD_o_Fish_Weight_textbox_indx).Required_tmp = False
            End If
        End If

        chkFields(sender, e)
    End Sub

#End Region '                                TRGD_o_Species_combobox


#Region "TRGD_Bottle_ID"


    Public TRGD_Bottle_ID_zbtn_Clicked As Boolean = False
    Private Sub TRGD_Bottle_ID_zbtn_Click(sender As Object, e As EventArgs) ' handler added at startup
        TRGD_Bottle_ID_zbtn_Clicked = True
        TRGD_Bottle_ID_zbtn.Visible = False ': application_doevents(doevents_true)
        fctrl(TRGD_field_Bottle_ID_indx).Ctrl.Visible = False
        fctrl(TRGD_field_Bottle_ID_indx).ctl_LabelDesc.Visible = False
        TRGD_ScanBottleID_zpanel.Visible = False
        Save_button.Enabled = True
        Save_Button_actions()
    End Sub
    Private Sub TRGD_Bottle_ID_zbtn_KeyUp(sender As Object, e As EventArgs) ' handler added at startup - Handles Bottle_ID_btn.KeyUp
        If (GetAsyncKeyState(Keys.Return) = 0) Then
            If (GetAsyncKeyState(Keys.Enter) = 0) Then
                Exit Sub
            End If
        End If
        TRGD_Bottle_ID_zbtn_Clicked = True
    End Sub

#End Region '                                                              TRGD_Bottle_ID


#Region "TRGD_Counts" '                      TRGD_Counts

    Private Sub TRGD_New_RBT_cnt_CLICK(sender As System.Object, e As System.EventArgs) ' handler added at startup

        If My.Computer.Keyboard.ShiftKeyDown Then
            TRGD_o_New_RBT_cnt -= 1
            If TRGD_o_New_RBT_cnt < 0 Then TRGD_o_New_RBT_cnt = 0
        Else
            TRGD_o_New_RBT_cnt += 1
        End If

        TRGD_New_RBT_cnt_display()
    End Sub
    Private Sub TRGD_New_RBT_cnt_display()
        TRGD_o_New_RBT_cnt_zbutton.Text = TRGD_o_New_RBT_cnt & " Rtag"
    End Sub


    Private Sub TRGD_New_RBT_CAUDAL_cnt_CLICK(sender As System.Object, e As System.EventArgs) ' handler added at startup

        If My.Computer.Keyboard.ShiftKeyDown Then
            TRGD_o_New_RBT_CAUDAL_cnt -= 1
            If TRGD_o_New_RBT_CAUDAL_cnt < 0 Then TRGD_o_New_RBT_CAUDAL_cnt = 0
        Else
            TRGD_o_New_RBT_CAUDAL_cnt += 1
        End If

        TRGD_New_RBT_CAUDAL_cnt_display()
    End Sub
    Private Sub TRGD_New_RBT_CAUDAL_cnt_display()
        TRGD_o_New_RBT_CAUDAL_cnt_zbutton.Text = TRGD_o_New_RBT_CAUDAL_cnt & " UC/LC"
    End Sub



    Private Sub TRGD_New_BNT_cnt_CLICK(sender As System.Object, e As System.EventArgs) ' handler added at startup

        If My.Computer.Keyboard.ShiftKeyDown Then
            TRGD_o_New_BNT_cnt -= 1
            If TRGD_o_New_BNT_cnt < 0 Then TRGD_o_New_BNT_cnt = 0
        Else
            TRGD_o_New_BNT_cnt += 1
        End If

        TRGD_New_BNT_cnt_display()
    End Sub
    Private Sub TRGD_New_BNT_cnt_display()
        TRGD_o_New_BNT_cnt_zbutton.Text = TRGD_o_New_BNT_cnt & " Btag"
    End Sub


    Private Sub TRGD_New_BNT_CAUDAL_cnt_CLICK(sender As System.Object, e As System.EventArgs) ' handler added at startup

        If My.Computer.Keyboard.ShiftKeyDown Then
            TRGD_o_New_BNT_CAUDAL_cnt -= 1
            If TRGD_o_New_BNT_CAUDAL_cnt < 0 Then TRGD_o_New_BNT_CAUDAL_cnt = 0
        Else
            TRGD_o_New_BNT_CAUDAL_cnt += 1
        End If

        TRGD_New_BNT_CAUDAL_cnt_display()
    End Sub
    Private Sub TRGD_New_BNT_CAUDAL_cnt_display()
        TRGD_o_New_BNT_CAUDAL_cnt_zbutton.Text = TRGD_o_New_BNT_CAUDAL_cnt & " UC/LC"
    End Sub



#End Region '                                                                 TRGD_Counts



#Region "TRGD_Recap_Auto" '                                                   TRGD_Recap_Auto

    Private Sub TRGD_Pass_MarkType_SelectedValueChanged(sender As System.Object, e As System.EventArgs) ' handler added at startup
        If Form__main_init_in_progress() Then Exit Sub

        If fctrl(TRGD_s_Pass_combobox_indx).ctl_ComboBox_dasa.SelectedIndex <> TRGD_s_Pass_comboitems_BLANK_indx Then
            Dim Pass_str As String = fctrl(TRGD_s_Pass_combobox_indx).Combo_Items(fctrl(TRGD_s_Pass_combobox_indx).ctl_ComboBox_dasa.SelectedIndex)
            If IsNumeric(Pass_str) Then
                Dim Pass_num As Integer = CInt(Pass_str)
                If Pass_num > 0 Then
                    If ((fctrl(TRGD_o_Mark_Type_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = TRGD_o_Mark_Type_comboitems_AD_OLD_indx) Or
                        (fctrl(TRGD_o_Mark_Type_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = TRGD_o_Mark_Type_comboitems_AD_NEW_indx)) Then
                        fctrl(TRGD_o_RecapYN_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = TRGD_o_RecapYN_comboitems_Y_indx
                    Else
                        If Pass_num >= 2 Then
                            If ((fctrl(TRGD_o_Mark_Type_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = TRGD_o_Mark_Type_comboitems_LC_indx) Or
                                (fctrl(TRGD_o_Mark_Type_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = TRGD_o_Mark_Type_comboitems_UC_indx)) Then
                                fctrl(TRGD_o_RecapYN_combobox_indx).ctl_ComboBox_dasa.SelectedIndex = TRGD_o_RecapYN_comboitems_Y_indx
                            End If
                        End If
                    End If
                End If
            End If
        End If

        chkFields(sender, e)
    End Sub


#End Region '                                TRGD_Recap_Auto



#End Region '                                                                tab_Specimen


#Region "tab_VIE" '                                                               tab_VIE


#Region "TRGD_VIE"


#End Region '                                                                    TRGD_VIE



#End Region '                                                                     tab_VIE


#End Region '                                                                  TRGD



End Class


#Region "c_dasa_FishTagReader" '                                        Class FishTagReader


Public Class c_dasa_FishTagReader

    Sub New()
        '
    End Sub


    Const discoverTagReader_num_trys_per_port As Integer = 2

    Const UserDisplayResults_delaytime As Integer = 1000                    ' milliseconds

    Const blueTooth_delay_after_open As Integer = 400                       ' milliseconds

    Const portRecognitionStr_timeout As Integer = 600                       ' milliseconds

    Const portWrite_timeout As Integer = 200                                ' milliseconds

    Const MaxComReceiveQuiteTime_between_chunks As Integer = 200            ' milliseconds

    Const Timer_SerialPort_A_MaxComReceiveQuiteTime_period As Integer = 50  ' milliseconds

    Const MaxTimeBetween_TagReads_elaspedtime As Integer = 2000             ' milliseconds

    Const MaxTimeForAnyLoop_elaspedtime As Integer = 5000                   ' milliseconds

    Public Timer_SerialPort_A_Opened_DateTime As Date = Nothing

    Public Enum TagReaderNames_enum
        Destron_2001
        Biomark_HPR
        Alltec_R601
        UnKnown
    End Enum
    Friend ReadOnly TagReaderNames() As String = [Enum].GetNames(GetType(TagReaderNames_enum))
    Public TagReaderName_str As String = ""
    Public TagReaderName_enum_index As Integer = 0


    Dim WithEvents serialPort_A_sys As New System.IO.Ports.SerialPort()


    Public comName_saved As String = ""


    Public status_ReadingTags As Boolean = False

    Public status_Setting_DateTime As Boolean = False

    Public status_Checking_Response As Boolean = False

    Public status_Finding_Reader_Ports As Boolean = False



    Public ignore_embedded_vbcr As Boolean = False

    Public Event NewFishTag(ByVal FishTag_hit As Boolean,
                            ByVal FishTag_str As String,
                            ByVal FishTag_datetime As Date,
                            ByVal FishTag_readerID As String,
                            ByVal FishTag_lat As String,
                            ByVal FishTag_lon As String,
                            ByVal FishTag_FullTextRec As String,
                            ByVal sys_datetime As Date)

    Public NewFishTag_Event_On As Boolean = False
    Public CallerDealingWithRaisedEvent_busy As Boolean = False

    Public Timer_SerialPort_A_MaxComReceiveQuiteTime As System.Threading.Timer
    Public TimerMaxComReceiveQuiteTime_Tick_busy As Boolean = False

    Public receive_busy As Boolean = False

    Public receive_time As Date = Nothing

    Public transmit_busy As Boolean = False

    Public process_Accumulator_busy As Boolean = False


    Public serialPort_A_ReceivedStrAccumulator As String = ""
    Public serialPort_A_ReceivedStrFinal As String = ""
    Public serialPort_A_ReceivedStrFinal_hit As Boolean = False

    ' ------------------------------------------------------------------------------------------------------------


    ' ------------------------------------------------------------------------------------------------------------
    Private Sub status_default()
        ignore_embedded_vbcr = False
        NewFishTag_Event_On = False
    End Sub


    Structure status_struct
        Public status_ReadingTags_save As Boolean
        Public status_Setting_DateTime_save As Boolean
        Public status_Checking_Response_save As Boolean
        Public status_Finding_Reader_Ports_save As Boolean
        Public ignore_embedded_vbcr_save As Boolean
        Public NewFishTag_Event_On_save As Boolean
        Public comName_saved As String
    End Structure


    Private Sub status_save(ByRef s As status_struct)
        s.status_ReadingTags_save = status_ReadingTags
        s.status_Setting_DateTime_save = status_Setting_DateTime
        s.status_Checking_Response_save = status_Checking_Response
        s.ignore_embedded_vbcr_save = ignore_embedded_vbcr
        s.status_Finding_Reader_Ports_save = status_Finding_Reader_Ports
        s.NewFishTag_Event_On_save = NewFishTag_Event_On
        Try
            comName_saved = serialPort_A_sys.PortName
        Catch ex As Exception
            comName_saved = ""
        End Try
    End Sub


    Private Sub status_restore(ByVal s As status_struct)
        status_ReadingTags = s.status_ReadingTags_save
        status_Setting_DateTime = s.status_Setting_DateTime_save
        status_Checking_Response = s.status_Checking_Response_save
        status_Finding_Reader_Ports = s.status_Finding_Reader_Ports_save
        ignore_embedded_vbcr = s.ignore_embedded_vbcr_save
        NewFishTag_Event_On = s.NewFishTag_Event_On_save
    End Sub

    ' ------------------------------------------------------------------------------------------------------------

    Private Sub serialPort_A_ClearClassStrBuffers()
        serialPort_A_ReceivedStrAccumulator = ""
    End Sub


    Private Sub serialPort_A_ClearClassStrFinal()
        serialPort_A_ReceivedStrFinal = ""
        serialPort_A_ReceivedStrFinal_hit = False
    End Sub


    ' ------------------------------------------------------------------------------------------------------------





    ' ------------------------------------------------------------------------------------------------------------

    Public Function serialPort_A_Open(ByVal comName As String, Optional ByRef comErr As String = "") As Boolean
        Dim result As Boolean = False

        comErr = ""

        Try
            If serialPort_A_sys.IsOpen Then
                serialPort_A_Close()
            End If
        Catch ex As Exception
        End Try
        Try
            serialPort_A_sys.PortName = comName.ToUpper
            serialPort_A_sys.Parity = IO.Ports.Parity.None
            serialPort_A_sys.StopBits = IO.Ports.StopBits.One
            serialPort_A_sys.DataBits = 8
            serialPort_A_sys.BaudRate = 9600
            serialPort_A_sys.WriteTimeout = portWrite_timeout
            serialPort_A_sys.Open()
            Timer_SerialPort_A_Opened_DateTime = Now
            result = True
        Catch ex As Exception
            comErr = "Unable to open port: " & comName.ToUpper & vbNewLine & " Err: " & ex.ToString()
        End Try

        Return result
    End Function


    Public Function serialPort_A_Close(Optional ByRef comErr As String = "") As Boolean
        Dim result As Boolean = False

        comErr = ""

        Dim ex_last As String = ""

        If serialPort_A_sys.IsOpen Then
            For i = 0 To 3
                Try
                    serialPort_A_sys.DiscardOutBuffer()
                Catch ex As Exception
                End Try
                Try
                    serialPort_A_sys.DiscardInBuffer()
                Catch ex As Exception
                End Try
                Try
                    ex_last = ""
                    If serialPort_A_sys.IsOpen Then serialPort_A_sys.Close()
                    result = True
                Catch ex As Exception
                    ex_last = ex.ToString
                    System.Threading.Thread.Sleep(10)
                End Try
                If result Then Exit For
            Next
        Else
            result = True
        End If

        Try
            serialPort_A_ClearClassStrBuffers()
        Catch ex As Exception
        End Try
        Try
            serialPort_A_ClearClassStrFinal()
        Catch ex As Exception
        End Try

        If result Then
            comErr = ""
        Else
            comErr = "Unable to Close Port: " & serialPort_A_sys.PortName & " Err: " & ex_last.ToString
        End If

        Return result
    End Function


    Public Function serialPort_A_Write(ByVal txStringToSend As String, Optional ByRef comErr As String = "") As Boolean
        Dim result As Boolean = False

        transmit_busy = True

        comErr = ""

        Do While ((Now - Timer_SerialPort_A_Opened_DateTime).Milliseconds < blueTooth_delay_after_open)
            Application_DoEvents()
            System.Threading.Thread.Sleep(7)
        Loop

        Try
            serialPort_A_sys.DiscardInBuffer()
        Catch ex As Exception
        End Try
        Try
            serialPort_A_sys.DiscardOutBuffer()
        Catch ex As Exception
        End Try
        Try
            serialPort_A_sys.Write(txStringToSend)
            result = True
        Catch ex As Exception
            comErr = "Unable to Write to Port: " & serialPort_A_sys.PortName & " Err: " & comErr.ToString
        End Try
        transmit_busy = False

        Return result
    End Function


    Private Sub serialPort_A_DataReceived(ByVal sender As Object, ByVal e As System.IO.Ports.SerialDataReceivedEventArgs) Handles serialPort_A_sys.DataReceived

        If receive_busy Then Exit Sub

        receive_busy = True

        If TimerMaxComReceiveQuiteTime_Tick_busy Then

            c_dasa_StopWatchWait.wait_a_bit(waitMilliseconds:=MaxTimeForAnyLoop_elaspedtime,
                                                BooleanFlagExitWhen_False:=TimerMaxComReceiveQuiteTime_Tick_busy)
        End If

        If ((Now - receive_time).Milliseconds > MaxTimeBetween_TagReads_elaspedtime) Then serialPort_A_ReceivedStrAccumulator = ""
        '                                                                                                                     ' clear buffer from 'long ago' read 

        Dim Accumulator_length As Integer = 0
        Do
            Accumulator_length = serialPort_A_ReceivedStrAccumulator.Length
            Try
                serialPort_A_ReceivedStrAccumulator &= serialPort_A_sys.ReadExisting()
            Catch ex As Exception
            End Try
            System.Threading.Thread.Sleep(7)
            Try
                serialPort_A_ReceivedStrAccumulator &= serialPort_A_sys.ReadExisting()
            Catch ex2 As Exception
            End Try
        Loop Until Accumulator_length >= serialPort_A_ReceivedStrAccumulator.Length

        receive_time = Now

        If ((serialPort_A_ReceivedStrAccumulator.IndexOf(vbCr) >= 0) And (ignore_embedded_vbcr = False)) Then process_Accumulator()

        Accumulator_length = serialPort_A_ReceivedStrAccumulator.Length
        If Accumulator_length > 0 Then
            If IsNothing(Timer_SerialPort_A_MaxComReceiveQuiteTime) Then
                Timer_SerialPort_A_MaxComReceiveQuiteTime = New System.Threading.Timer(AddressOf TimerMaxComReceiveQuiteTime_Tick, Nothing, 0, Timer_SerialPort_A_MaxComReceiveQuiteTime_period)
            End If
        End If


        receive_busy = False

    End Sub


    Private Sub process_Accumulator()
        process_Accumulator_busy = True

        If Not (IsNothing(serialPort_A_ReceivedStrAccumulator)) Then


            Do
                If serialPort_A_ReceivedStrAccumulator.Length > 0 Then
                    Dim vbcr_hit As Integer = serialPort_A_ReceivedStrAccumulator.IndexOf(vbCr)
                    If ((vbcr_hit < 0) Or (ignore_embedded_vbcr = True)) Then
                        serialPort_A_ReceivedStrFinal = serialPort_A_ReceivedStrAccumulator
                        serialPort_A_ReceivedStrAccumulator = ""
                    Else
                        If vbcr_hit >= 0 Then
                            serialPort_A_ReceivedStrFinal = serialPort_A_ReceivedStrAccumulator.Substring(0, vbcr_hit)
                            serialPort_A_ReceivedStrAccumulator = serialPort_A_ReceivedStrAccumulator.Substring(vbcr_hit + 1).Trim
                        Else
                            serialPort_A_ReceivedStrFinal = ""
                        End If
                    End If
                Else
                    serialPort_A_ReceivedStrFinal = ""
                End If

                If serialPort_A_ReceivedStrFinal.Trim.Length > 0 Then
                    If NewFishTag_Event_On Then

                        Dim FishTag_hit As Boolean = False
                        Dim FishTag_str As String = ""
                        Dim FishTag_datetime As Date = Nothing
                        Dim FishTag_readerID As String = ""
                        Dim FishTag_lat As String = ""
                        Dim FishTag_lon As String = ""
                        Dim FishTag_FullTextRec As String = ""
                        Dim sys_datetime As Date = Now

                        Dim splitsville() As String = Split(serialPort_A_ReceivedStrFinal.Trim, " ")
                        Dim splitsville_ubound As Integer = splitsville.GetUpperBound(0)

                        Select Case TagReaderName_enum_index

                            Case TagReaderNames_enum.Destron_2001               ' 20-06-2014 13:56:48 3DD.003BA5C22B
                                '                                               '     0         1        2 
                                '
                                If splitsville_ubound = 2 Then
                                    FishTag_hit = True
                                    FishTag_str = splitsville(2)
                                    Dim date_split() As String = Split(splitsville(0), "-")
                                    If date_split.GetUpperBound(0) >= 2 Then
                                        FishTag_datetime = Date.Parse(date_split(1) & "/" & (date_split(0) & "/" & date_split(2) & " " & splitsville(1)))
                                    Else
                                        FishTag_datetime = Nothing
                                    End If
                                Else
                                    FishTag_hit = False
                                    FishTag_str = ""
                                    FishTag_datetime = Nothing
                                End If
                                FishTag_readerID = ""
                                FishTag_lat = ""
                                FishTag_lon = ""
                                FishTag_FullTextRec = serialPort_A_ReceivedStrFinal.Trim
                            Case TagReaderNames_enum.Biomark_HPR                ' 06-20-2014 20:59:22 A0 TAG 3DD.003BA5C22B
                                '                                               '     0        1       2   3    4
                                '                                               ' 06-20-2014 20:59:22 A0 TAG 3DD.003BA5C22B 35.215111 N 111.633698 W{IF GSP ON}
                                '                                               '     0        1       2   3    4             5       6    7       8
                                '
                                '                                                                     A0 is reader number set by user in reader menu
                                '
                                If (splitsville_ubound >= 4) Then
                                    If (((splitsville_ubound = 4) Or (splitsville_ubound = 8)) And (splitsville(3) = "TAG")) Then
                                        FishTag_hit = True
                                        FishTag_str = splitsville(4)
                                        FishTag_datetime = Date.Parse(splitsville(0) & " " & splitsville(1))
                                        FishTag_readerID = splitsville(2)
                                        If (splitsville_ubound = 8) Then
                                            FishTag_lat = splitsville(5)
                                            FishTag_lon = splitsville(7)
                                        Else
                                            FishTag_lat = ""
                                            FishTag_lon = ""
                                        End If
                                    Else
                                        FishTag_hit = False
                                        FishTag_str = ""
                                        FishTag_datetime = Nothing
                                        FishTag_readerID = ""
                                        FishTag_lat = ""
                                        FishTag_lon = ""
                                    End If
                                Else
                                    FishTag_hit = False
                                    FishTag_str = ""
                                    FishTag_datetime = Nothing
                                    FishTag_readerID = ""
                                    FishTag_lat = ""
                                    FishTag_lon = ""
                                End If

                                FishTag_FullTextRec = serialPort_A_ReceivedStrFinal.Trim

                            Case TagReaderNames_enum.Alltec_R601
                                FishTag_hit = False
                                FishTag_str = ""
                                FishTag_datetime = Nothing
                                FishTag_readerID = ""
                                FishTag_lat = ""
                                FishTag_lon = ""
                                FishTag_FullTextRec = ""

                                If Not (IsNothing(serialPort_A_ReceivedStrFinal)) Then
                                    If serialPort_A_ReceivedStrFinal.Length >= 14 Then
                                        FishTag_hit = True
                                        FishTag_str = serialPort_A_ReceivedStrFinal.Trim.Substring(0, 14)
                                        FishTag_datetime = Nothing
                                        If serialPort_A_ReceivedStrFinal.Trim.Length > 14 Then
                                            If Date.TryParse((Mid(serialPort_A_ReceivedStrFinal.Trim, 15).Replace(".", " ")), FishTag_datetime) = False Then
                                                FishTag_datetime = Nothing
                                            End If
                                        End If
                                        FishTag_readerID = ""
                                        FishTag_lat = ""
                                        FishTag_lon = ""
                                        FishTag_FullTextRec = serialPort_A_ReceivedStrFinal.Trim
                                    End If
                                End If


                            Case TagReaderNames_enum.UnKnown
                                FishTag_hit = True
                                FishTag_str = serialPort_A_ReceivedStrFinal
                                FishTag_datetime = Nothing
                                FishTag_readerID = ""
                                FishTag_lat = ""
                                FishTag_lon = ""
                                FishTag_FullTextRec = serialPort_A_ReceivedStrFinal.Trim
                        End Select


                        CallerDealingWithRaisedEvent_busy = True

                        RaiseEvent NewFishTag(FishTag_hit, FishTag_str, FishTag_datetime, FishTag_readerID, FishTag_lat, FishTag_lon, FishTag_FullTextRec, sys_datetime)

                        System.Threading.Thread.Sleep(10)

                        c_dasa_StopWatchWait.wait_a_bit(waitMilliseconds:=MaxTimeForAnyLoop_elaspedtime,
                                                            BooleanFlagExitWhen_False:=CallerDealingWithRaisedEvent_busy)

                        serialPort_A_ReceivedStrFinal = ""
                    End If
                End If

                serialPort_A_ReceivedStrFinal_hit = True

            Loop While ((serialPort_A_ReceivedStrAccumulator.IndexOf(vbCr) >= 0) And (ignore_embedded_vbcr = False))

        End If

        process_Accumulator_busy = False
    End Sub


    Private Sub TimerMaxComReceiveQuiteTime_Tick(state As Object) 'Handles Timer_SerialPort_A_MaxComReceiveQuiteTime.Tick

        If process_Accumulator_busy Then Exit Sub

        If TimerMaxComReceiveQuiteTime_Tick_busy Then Exit Sub

        If transmit_busy Then Exit Sub

        If receive_busy Then Exit Sub

        If (Now - receive_time).Milliseconds < MaxComReceiveQuiteTime_between_chunks Then Exit Sub

        TimerMaxComReceiveQuiteTime_Tick_busy = True

        Timer_SerialPort_A_MaxComReceiveQuiteTime.Dispose()
        Timer_SerialPort_A_MaxComReceiveQuiteTime = Nothing

        process_Accumulator()

        TimerMaxComReceiveQuiteTime_Tick_busy = False
    End Sub




    ' ------------------------------------------------------------------------------------------------------------
    ' ------------------------------------------------------------------------------------------------------------
    ' ------------------------------------------------------------------------------------------------------------


    Public Function serialPort_A_Chk_Response(ByVal comName As String, ByVal RecogitionSendStr As String, ByRef RecognitionReceiveStr As String, Optional ByRef comErr As String = "", Optional ByVal timeout_milliseconds As Integer = portRecognitionStr_timeout) As Boolean

        Dim result As Boolean = False

        RecognitionReceiveStr = ""
        comErr = ""

        Dim s As status_struct = New status_struct

        status_save(s)

        If status_ReadingTags Then
            serialPort_A_Read_FishTags_End(comName_saved)
        End If

        NewFishTag_Event_On = False

        ignore_embedded_vbcr = True


        If serialPort_A_Open(comName, comErr) = False Then
            result = False
        Else
            If serialPort_A_ReadAfterWrite(RecogitionSendStr, RecognitionReceiveStr, comErr, timeout_milliseconds) = False Then result = False

            If serialPort_A_Close(comErr) = False Then result = False

            If RecognitionReceiveStr.Length > 0 Then result = True Else result = False

        End If


        status_restore(s)
        If s.status_ReadingTags_save Then
            serialPort_A_Read_FishTags_Begin(comName_saved, TagReaderNames(TagReaderName_enum_index))
        End If

        Return result
    End Function


    Public Function serialPort_A_ReadAfterWrite(ByVal txStringToSend As String, ByRef rxStringReceived As String, Optional ByRef comErr As String = "", Optional ByVal timeout_milliseconds As Integer = portRecognitionStr_timeout) As Boolean

        Dim result As Boolean = False

        comErr = ""

        serialPort_A_ReceivedStrFinal_hit = False

        If serialPort_A_Write(txStringToSend, comErr) = False Then Return result


        c_dasa_StopWatchWait.wait_a_bit(waitMilliseconds:=MaxTimeForAnyLoop_elaspedtime,
                                            BooleanFlagExitWhen_True:=serialPort_A_ReceivedStrFinal_hit)

        rxStringReceived = serialPort_A_ReceivedStrFinal

        result = serialPort_A_ReceivedStrFinal_hit

        Return result
    End Function


    ' ------------------------------------------------------------------------------------------------------------


    Public Function serialPort_A_Read_FishTags_Begin(ByVal comName As String,
                                                      ByVal comReaderName As String,
                                                      Optional ByRef comErr As String = "") As Boolean
        Dim result As Boolean = False

        comErr = ""

        Dim status_window = New c_form_status_window_class(Nothing, Nothing)

        status_window.t_form_title_text = "Opening port: " & comName & "  " & comReaderName

        status_window.t_form_label_descrip_text = "Pausing before ReOpening port: " & comName & "  " & comReaderName

        status_window.t_form_show()

        c_dasa_StopWatchWait.wait_a_bit(waitMilliseconds:=blueTooth_delay_after_open)

        status_window.t_form_label_descrip_text = "Opening port: " & comName & "  " & comReaderName

        Application_DoEvents()

        TagReaderName_enum_index = Array.IndexOf(TagReaderNames, comReaderName)


        ignore_embedded_vbcr = False

        If serialPort_A_Open(comName, comErr) Then
            result = True
            NewFishTag_Event_On = True
            status_ReadingTags = True
            status_window.t_form_label_status_text = "Port " & comName & "  " & comReaderName & " Ready to Read Fish Tags"
            c_dasa_StopWatchWait.wait_a_bit(waitMilliseconds:=CInt((UserDisplayResults_delaytime / 3)))
        Else
            result = False
            NewFishTag_Event_On = True
            status_ReadingTags = False
            Dim errMsg As String = "Port " & comName & vbNewLine _
                                 & " ***  Error  *** Problem Opening Port" & vbNewLine _
                                 & "... Danger Will Robinson ... (Lost in Space - Robot 1967)"
            status_window.t_form_label_status_text = errMsg
            Application_DoEvents()
            c_dasa_StopWatchWait.wait_a_bit(waitMilliseconds:=UserDisplayResults_delaytime)
            MsgBox(errMsg, MsgBoxStyle.Critical)
        End If

        status_window.t_form_close()

        Return result
    End Function


    Public Function serialPort_A_Read_FishTags_End(ByVal comName As String, Optional ByRef comErr As String = "") As Boolean
        Dim result As Boolean = False

        comErr = ""

        status_default()

        status_ReadingTags = False

        result = serialPort_A_Close(comErr)

        Return result
    End Function

    ' ------------------------------------------------------------------------------------------------------------

    ' ------------------------------------------------------------------------------------------------------------


    ' ------------------------------------------------------------------------------------------------------------

    ' ByRef Cancel_Notice_Display_Sub As c_form_status_window_class.Cancel_Notice_Display_Sub_Delegate

    ' ------------------------------------------------------------------------------------------------------------



    Friend Shared Sub discoverTagReader_exit()
        discoverTagReader_status_window_external = Nothing
    End Sub



    Friend Shared Sub discoverTagReader_cancel()
        discoverTagReader_status_window_external.t_form_close()
    End Sub


    Friend Shared Sub discoverTagReader_cancel_wait()
        Dim z = 1
        discoverTagReader_status_window_external.t_form_close()
        Dim z2 = 4
    End Sub




    Friend Shared discoverTagReader_status_window_external As c_form_status_window_class

    Public Function discoverTagReader(ByRef serial_port_names() As String,
                                      ByRef numReaders As Integer,
                                      ByRef port_names() As String,
                                      ByRef readerNames() As String,
                                      Optional ByRef Cancel_Notice_Display_Sub As c_form_status_window_class_delegate.Cancel_Notice_Display_Sub_Delegate = Nothing,
                                      Optional ByRef Display_Notice_indx As Integer = -1) As Boolean
        Dim result As Boolean = False

        status_default()

        status_ReadingTags = False
        status_Finding_Reader_Ports = True

        numReaders = 0
        port_names = Nothing
        readerNames = Nothing

        If IsNothing(serial_port_names) Then serial_port_names = IO.Ports.SerialPort.GetPortNames

        If IsNothing(serial_port_names) Then result = False : Return result

        Dim i As Integer = 0 : Dim j As Integer = 0

        Array.Sort(serial_port_names)

        Dim lastTimePort As String = My.Settings.last_TagReader_ComPort.ToString.Trim

        If lastTimePort.Length > 0 Then
            If Array.IndexOf(serial_port_names, lastTimePort) > -1 Then
                Dim tmpPortNames(serial_port_names.GetUpperBound(0)) As String
                For i = 0 To serial_port_names.GetUpperBound(0)
                    tmpPortNames(i) = serial_port_names(i)
                    serial_port_names(i) = ""
                Next
                serial_port_names(0) = lastTimePort
                Dim j_hit As Integer = 0
                For i = 1 To serial_port_names.GetUpperBound(0)
                    j_hit = -1
                    For j = 0 To tmpPortNames.GetUpperBound(0)
                        If Array.IndexOf(serial_port_names, tmpPortNames(j)) < 0 Then
                            j_hit = j
                            Exit For
                        End If
                    Next
                    serial_port_names(i) = tmpPortNames(j_hit)
                Next
            End If
        End If


        Dim serial_port_names_ubound As Integer = serial_port_names.GetUpperBound(0)

        Dim comErr(serial_port_names_ubound) As String
        Dim receivedStr(serial_port_names_ubound) As String

        Dim status_window = New c_form_status_window_class(Cancel_Notice_Display_Sub, Display_Notice_indx)

        discoverTagReader_status_window_external = status_window

        status_window.t_form_title_text = "Scanning Serial Ports"

        status_window.t_form_label_descrip_text = "Scanning Serial Ports: "

        Dim t As String = ""
        For i = 0 To serial_port_names_ubound
            t += "   " & serial_port_names(i)
        Next

        status_window.t_form_label_descrip_text = t

        status_window.t_form_progressBar_progress_steps = ((serial_port_names_ubound + 1) * discoverTagReader_num_trys_per_port)

        status_window.t_form_show()

        Dim cnt_zerobased As Integer = -1
        For i = 0 To serial_port_names_ubound
            For j = 1 To discoverTagReader_num_trys_per_port

                If status_window.t_form_is_open = False Then
                    Exit For
                End If

                If Not (IsNothing(readerNames)) Then
                    Exit For
                End If

                status_window.t_form_label_status_text = "Port: " & (i + 1).ToString & " of " & (serial_port_names_ubound + 1).ToString _
                                                       & "   " & serial_port_names(i) & "   Scan: " & j.ToString & " of " & discoverTagReader_num_trys_per_port.ToString

                serialPort_A_Chk_Response(serial_port_names(i), vbCr, receivedStr(i), comErr(i))

                If receivedStr(i).Length > 0 Then

                    Dim OK As Boolean = False

                    If receivedStr(i).IndexOf("*E") >= 0 Then
                        cnt_zerobased += 1
                        ReDim Preserve port_names(cnt_zerobased)
                        ReDim Preserve readerNames(cnt_zerobased)
                        port_names(cnt_zerobased) = serial_port_names(i)
                        readerNames(cnt_zerobased) = TagReaderNames(TagReaderNames_enum.Alltec_R601)
                        OK = True
                    ElseIf receivedStr(i).IndexOf(">") >= 0 Then
                        cnt_zerobased += 1
                        ReDim Preserve port_names(cnt_zerobased)
                        ReDim Preserve readerNames(cnt_zerobased)
                        port_names(cnt_zerobased) = serial_port_names(i)
                        readerNames(cnt_zerobased) = TagReaderNames(TagReaderNames_enum.Destron_2001)
                        OK = True
                    ElseIf receivedStr(i).IndexOf(vbLf) >= 0 Then
                        cnt_zerobased += 1
                        ReDim Preserve port_names(cnt_zerobased)
                        ReDim Preserve readerNames(cnt_zerobased)
                        port_names(cnt_zerobased) = serial_port_names(i)
                        readerNames(cnt_zerobased) = TagReaderNames(TagReaderNames_enum.Biomark_HPR)
                        OK = True
                    Else
                        'cnt_zerobased -= 1
                        'readerNames(cnt_zerobased) = TagReaderNames(TagReaderNames_enum.UnKnown)
                    End If
                    If OK Then
                        If Len(status_window.t_form_label_found_text) > 0 Then
                            status_window.t_form_label_found_text += vbNewLine
                        End If
                        status_window.t_form_label_found_text += port_names(cnt_zerobased) & "   " & readerNames(cnt_zerobased)

                        lastTimePort = port_names(cnt_zerobased).Trim
                        If ((Not (IsNothing(lastTimePort))) AndAlso (lastTimePort.Trim.Length > 0)) Then
                            My.Settings.last_TagReader_ComPort = lastTimePort.Trim
                            My.Settings.Save()
                        End If
                        Application_DoEvents()
                    End If
                    Exit For

                End If

                status_window.t_form_progressBar_progress_next_step()

                If status_window.t_form_is_open = False Then Exit For
            Next
            If status_window.t_form_is_open = False Then Exit For
        Next

        numReaders = cnt_zerobased + 1

        If ((numReaders > 0) And (status_window.t_form_is_open)) Then
            result = True
            System.Threading.Thread.Sleep(CInt(UserDisplayResults_delaytime / 4)) ' let user visualize results
        Else
            result = False
        End If

        status_window.t_form_close()

        status_window = Nothing

        status_Finding_Reader_Ports = False

        Return result
    End Function

    ' ------------------------------------------------------------------------------------------------------------



    Public Function FS2001_setDateTime(ByVal comName As String, Optional ByRef comErr As String = "") As Boolean
        Dim result As Boolean = False

        Dim status_window = New c_form_status_window_class(Nothing, Nothing)

        status_window.t_form_title_text = "Syncing Tag Reader Date Time with System Date Time " & comName

        status_window.t_form_label_descrip_text = "Syncing Tag Reader Date Time with System Date Time: " & comName

        status_window.t_form_label_status_text = "Setting Date: 1 of 4"

        status_window.t_form_show()


        Dim s As status_struct = New status_struct
        status_save(s)
        If status_ReadingTags Then
            serialPort_A_Read_FishTags_End(comName_saved)
        End If


        status_Setting_DateTime = True

        NewFishTag_Event_On = False

        ignore_embedded_vbcr = True


        Dim recognitionReceiveStr_date As String = ""

        Dim now_date As String = Now.ToString("dd\-MM\-yyyy")

        Dim recognitionStr As String = "RD" & now_date & vbCr

        Dim result_dateset As Boolean = serialPort_A_Chk_Response(comName, recognitionStr, recognitionReceiveStr_date, comErr)

        Dim result_dateset_combined As Boolean = result_dateset

        Dim result_dateset_receive_ok As Boolean = (recognitionReceiveStr_date.IndexOf(now_date) >= 0)

        Dim result_dateset_receive_ok_combined As Boolean = result_dateset_receive_ok

        Dim i As Integer = 0

        For i = 0 To 2
            status_window.t_form_label_status_text = "Setting Date: " & (i + 2).ToString & " of 4"
            System.Threading.Thread.Sleep(50)
            now_date = Now.ToString("dd\-MM\-yyyy")
            recognitionStr = "RD" & now_date & vbCr
            result_dateset = serialPort_A_Chk_Response(comName, recognitionStr, recognitionReceiveStr_date, comErr)
            If result_dateset_combined = False Then result_dateset_combined = result_dateset
            result_dateset_receive_ok = (recognitionReceiveStr_date.IndexOf(now_date) >= 0)
            If result_dateset_receive_ok_combined = False Then result_dateset_receive_ok_combined = result_dateset_receive_ok
        Next


        status_window.t_form_label_status_text = "Setting Time: 1 of 4"

        Dim recognitionReceiveStr_time As String = ""

        Do While Now.Millisecond > 10
            Dim do_something As Date = Now
        Loop
        Dim now_time As String = Now.ToString("HH:mm:ss")

        recognitionStr = "RT" & now_time & vbCr

        Dim result_timeset As Boolean = serialPort_A_Chk_Response(comName, recognitionStr, recognitionReceiveStr_time, comErr)

        Dim result_timeset_combined As Boolean = result_timeset

        Dim result_timeset_receive_ok As Boolean = (recognitionReceiveStr_time.IndexOf(now_time) >= 0)

        Dim result_timeset_receive_ok_combined As Boolean = result_timeset_receive_ok


        For i = 0 To 2
            status_window.t_form_label_status_text = "Setting Time: " & (i + 2).ToString & " of 4"
            System.Threading.Thread.Sleep(50)
            Do While Now.Millisecond > 10
                Dim do_something As Date = Now
            Loop
            now_time = Now.ToString("HH:mm:ss")
            recognitionStr = now_time & vbCr
            result_timeset = serialPort_A_Chk_Response(comName, recognitionStr, recognitionReceiveStr_time, comErr)
            If result_timeset_combined = False Then result_timeset_combined = result_timeset
            result_timeset_receive_ok = (recognitionReceiveStr_time.IndexOf(now_time) >= 0)
            If result_timeset_receive_ok_combined = False Then result_timeset_receive_ok_combined = result_timeset_receive_ok
        Next


        status_restore(s)
        If s.status_ReadingTags_save Then
            serialPort_A_Read_FishTags_Begin(comName_saved, TagReaderNames(TagReaderName_enum_index))
        End If

        result = True
        If result_dateset_combined = False Then result = False
        If result_dateset_receive_ok_combined = False Then result = False
        If result_timeset_combined = False Then result = False
        If result_timeset_receive_ok_combined = False Then result = False


        status_window.t_form_close()

        status_Setting_DateTime = False

        Return result
    End Function

End Class

#End Region '                                                  Class FishTagReader


#Region "c_dasa_StopWatchWait" '                                        Class StopWatchWait

Public Class c_dasa_StopWatchWait

    Public Const dateTime_Anasazi As Date = #1/1/1000#

    Public Sub New(Optional ByVal waitMilliseconds As Integer = 100,
                   Optional ByVal sinceDateTime As Date = dateTime_Anasazi,
                   Optional ByVal skipDoEvents As Boolean = False,
                   Optional ByRef BooleanFlagExitWhen_True As Boolean = False,
                   Optional ByRef BooleanFlagExitWhen_False As Boolean = True)

        wait_a_bit(waitMilliseconds, sinceDateTime, skipDoEvents, BooleanFlagExitWhen_True, BooleanFlagExitWhen_False)

    End Sub


    Friend Shared Sub wait_a_bit(Optional ByVal waitMilliseconds As Integer = 100,
                                 Optional ByVal sinceDateTime As Date = dateTime_Anasazi,
                                 Optional ByVal skipDoEvents As Boolean = False,
                                 Optional ByRef BooleanFlagExitWhen_True As Boolean = False,
                                 Optional ByRef BooleanFlagExitWhen_False As Boolean = True)

        Dim done As Boolean = False

        Dim sw As Stopwatch = Stopwatch.StartNew

        Do
            If skipDoEvents = False Then Application_DoEvents()

            If BooleanFlagExitWhen_True Then done = True : Exit Do

            If BooleanFlagExitWhen_False = False Then done = True : Exit Do

            If (sinceDateTime <> dateTime_Anasazi) Then
                If ((Now - sinceDateTime).TotalMilliseconds > waitMilliseconds) Then
                    done = True : Exit Do
                End If
            Else
                If sw.ElapsedMilliseconds >= waitMilliseconds Then done = True : Exit Do
            End If

            If done = False Then System.Threading.Thread.Sleep(3)

        Loop Until done

        sw.Reset()


    End Sub


    'Public Sub New(Optional ByVal waitMilliseconds As Integer = 100, _
    '               Optional ByVal sinceDateTime As Date = Nothing, _
    '               Optional ByVal skipDoEvents As Boolean = False, _
    '               Optional ByRef booleanExitWaitFlag As System.Runtime.InteropServices.GCHandle = Nothing)
    '    wait_a_bit(waitMilliseconds, sinceDateTime, skipDoEvents, booleanExitWaitFlag)
    'End Sub
    'Friend Shared Sub wait_a_bit(Optional ByVal waitMilliseconds As Integer = 100, _
    '                             Optional ByVal sinceDateTime As Date = dateTime_as_Nothing, _
    '                             Optional ByVal skipDoEvents As Boolean = False, _
    '                             Optional ByRef BooleanFlagExitWhen_True As System.Runtime.InteropServices.GCHandle = Nothing, _
    '                             Optional ByRef BooleanFlagExitWhen_False As System.Runtime.InteropServices.GCHandle = Nothing)
    '    Dim done As Boolean = False
    '    Dim sw As Stopwatch = Stopwatch.StartNew
    '    Do
    '        If skipDoEvents = False Then Application_DoEvents()
    '        If BooleanFlagExitWhen_True.IsAllocated Then
    '            Try
    '                If DirectCast(System.Runtime.InteropServices.GCHandle.FromIntPtr(CType(BooleanFlagExitWhen_True, IntPtr)).Target(), Boolean) = True Then
    '                    done = True
    '                End If
    '            Catch ex As Exception
    '            End Try
    '        End If
    '        If BooleanFlagExitWhen_False.IsAllocated Then
    '            Try
    '                If DirectCast(System.Runtime.InteropServices.GCHandle.FromIntPtr(CType(BooleanFlagExitWhen_False, IntPtr)).Target(), Boolean) = False Then
    '                    done = True
    '                End If
    '            Catch ex As Exception
    '            End Try
    '        End If
    '        If Not (sinceDateTime = dateTime_as_Nothing) Then
    '            If ((Now - sinceDateTime).TotalMilliseconds > waitMilliseconds) Then
    '                done = True
    '            End If
    '        Else
    '            If sw.ElapsedMilliseconds > waitMilliseconds Then
    '                done = True
    '            End If
    '        End If
    '        If done = False Then System.Threading.Thread.Sleep(7)
    '    Loop Until done
    '    sw.Reset()
    '    Try
    '        BooleanFlagExitWhen_True.Free()
    '    Catch ex As Exception
    '    End Try
    '    Try
    '        BooleanFlagExitWhen_False.Free()
    '    Catch ex As Exception
    '    End Try
    'End Sub
    'Friend Shared Function dasa_GC_handle(ByVal obj As Object) As System.Runtime.InteropServices.GCHandle
    '    '      Dim GC As System.Runtime.InteropServices.GCHandle = System.Runtime.InteropServices.GCHandle.Alloc(obj, System.Runtime.InteropServices.GCHandleType.Pinned)
    '    Dim GC As System.Runtime.InteropServices.GCHandle = System.Runtime.InteropServices.GCHandle.Alloc(obj)
    '    Return GC
    'End Function
    'Friend Shared Function dasa_GC_handle_done(ByVal GC As System.Runtime.InteropServices.GCHandle) As Boolean
    '    Dim result As Boolean = True
    '    GC.Free()
    '    Return result
    'End Function

End Class


#End Region '                                                  Class StopWatchWait


#Region "c_FileFind" '                                                  Class c_FileFind


''' <summary>
''' This class contains directory helper method(s).
''' </summary>
Public Class c_FileFind

    ''' <summary>
    ''' This method starts at the specified directory.
    ''' It traverses all subdirectories.
    ''' It returns a List of those directories.
    ''' </summary>
    Friend Shared Function GetFiles_WalkSubTree(ByVal initial_path As String,
                                                Optional ByVal fileSearch_Expression As String = "*.*") As List(Of String)

        ' www.dotnetperls.com/recursive-file-directory-vbnet

        ' Dim list_txt As List(Of String) = FileFind.GetFiles_WalkSubTree("C:\Users\Sam\Documents\Perls", "*.txt")

        ' This list stores the results.
        Dim result As New List(Of String)

        ' This stack stores the directories to process.
        Dim stack As New Stack(Of String)

        ' Add the initial_path directory
        stack.Push(initial_path)

        ' Continue processing for each stacked directory
        Do While (stack.Count > 0)
            ' Get top directory string
            Dim dir As String = stack.Pop
            Try
                ' Add all immediate file paths
                result.AddRange(System.IO.Directory.GetFiles(dir, fileSearch_Expression))

                ' Loop through all subdirectories and add them to the stack.
                Dim directoryName As String
                For Each directoryName In System.IO.Directory.GetDirectories(dir)
                    stack.Push(directoryName)
                Next

            Catch ex As Exception
            End Try
        Loop

        ' Return the list
        Return result
    End Function

End Class

#End Region '                                                            Class c_FileFind





