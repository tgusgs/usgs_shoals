<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form_ScratchPad
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.SYS_Fields_panel = New System.Windows.Forms.Panel()
        Me.SYS_Fields_FieldEditor_label = New System.Windows.Forms.Label()
        Me.SYS_Fields_Combo_datagridview = New System.Windows.Forms.DataGridView()
        Me.col_Default = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.col_Items = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.SYS_Fields_TextBox_panel = New System.Windows.Forms.Panel()
        Me.Panel19 = New System.Windows.Forms.Panel()
        Me.Panel21 = New System.Windows.Forms.Panel()
        Me.SYS_Fields_TextBox_MaxChars_textbox = New System.Windows.Forms.TextBox()
        Me.SYS_Fields_TextBox_MaxChars_checkbox = New System.Windows.Forms.CheckBox()
        Me.Panel20 = New System.Windows.Forms.Panel()
        Me.SYS_Fields_TextBox_MinChars_textbox = New System.Windows.Forms.TextBox()
        Me.SYS_Fields_TextBox_MinChars_checkbox = New System.Windows.Forms.CheckBox()
        Me.Label51 = New System.Windows.Forms.Label()
        Me.SYS_Fields_TextBox_Default_textbox = New System.Windows.Forms.TextBox()
        Me.SYS_Fields_TextBox_Max_textbox = New System.Windows.Forms.TextBox()
        Me.SYS_Fields_TextBox_Default_checkbox = New System.Windows.Forms.CheckBox()
        Me.SYS_Fields_TextBox_Max_checkbox = New System.Windows.Forms.CheckBox()
        Me.SYS_Fields_TextBox_Min_checkbox = New System.Windows.Forms.CheckBox()
        Me.SYS_Fields_TextBox_Min_textbox = New System.Windows.Forms.TextBox()
        Me.Panel11 = New System.Windows.Forms.Panel()
        Me.SYS_Fields_TextBox_Integer_radiobutton = New System.Windows.Forms.RadioButton()
        Me.SYS_Fields_TextBox_Character_radiobutton = New System.Windows.Forms.RadioButton()
        Me.SYS_Fields_TextBox_Decimal_radiobutton = New System.Windows.Forms.RadioButton()
        Me.SYS_Fields_Date_panel = New System.Windows.Forms.Panel()
        Me.SYS_Fields_Date_ResetTimeOnly_checkbox = New System.Windows.Forms.CheckBox()
        Me.SYS_Fields_Date_Default_datetimepicker = New System.Windows.Forms.DateTimePicker()
        Me.SYS_Fields_Date_Max_datetimepicker = New System.Windows.Forms.DateTimePicker()
        Me.SYS_Fields_Date_Min_datetimepicker = New System.Windows.Forms.DateTimePicker()
        Me.SYS_Fields_Date_Default_checkbox = New System.Windows.Forms.CheckBox()
        Me.SYS_Fields_Date_Max_checkbox = New System.Windows.Forms.CheckBox()
        Me.SYS_Fields_Date_Min_checkbox = New System.Windows.Forms.CheckBox()
        Me.SYS_Fields_Save_button = New System.Windows.Forms.Button()
        Me.SYS_Fields_Sticky_checkbox = New System.Windows.Forms.CheckBox()
        Me.SYS_Fields_Required_checkbox = New System.Windows.Forms.CheckBox()
        Me.SYS_Fields_ColumnName_textbox = New System.Windows.Forms.TextBox()
        Me.SYS_Fields_ColumnName_label = New System.Windows.Forms.Label()
        Me.SYS_Fields_FieldName_label = New System.Windows.Forms.Label()
        Me.SYS_Fields_Date_Min_combobox = New System.Windows.Forms.ComboBox()
        Me.SYS_Fields_Date_Max_combobox = New System.Windows.Forms.ComboBox()
        Me.SYS_Fields_Date_Default_combobox = New System.Windows.Forms.ComboBox()
        Me.SYS_Fields_panel.SuspendLayout()
        CType(Me.SYS_Fields_Combo_datagridview, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SYS_Fields_TextBox_panel.SuspendLayout()
        Me.Panel19.SuspendLayout()
        Me.Panel21.SuspendLayout()
        Me.Panel20.SuspendLayout()
        Me.Panel11.SuspendLayout()
        Me.SYS_Fields_Date_panel.SuspendLayout()
        Me.SuspendLayout()
        '
        'SYS_Fields_panel
        '
        Me.SYS_Fields_panel.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.SYS_Fields_panel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SYS_Fields_panel.Controls.Add(Me.SYS_Fields_FieldEditor_label)
        Me.SYS_Fields_panel.Controls.Add(Me.SYS_Fields_Combo_datagridview)
        Me.SYS_Fields_panel.Controls.Add(Me.SYS_Fields_TextBox_panel)
        Me.SYS_Fields_panel.Controls.Add(Me.SYS_Fields_Date_panel)
        Me.SYS_Fields_panel.Controls.Add(Me.SYS_Fields_Save_button)
        Me.SYS_Fields_panel.Controls.Add(Me.SYS_Fields_Sticky_checkbox)
        Me.SYS_Fields_panel.Controls.Add(Me.SYS_Fields_Required_checkbox)
        Me.SYS_Fields_panel.Controls.Add(Me.SYS_Fields_ColumnName_textbox)
        Me.SYS_Fields_panel.Controls.Add(Me.SYS_Fields_ColumnName_label)
        Me.SYS_Fields_panel.Controls.Add(Me.SYS_Fields_FieldName_label)
        Me.SYS_Fields_panel.Location = New System.Drawing.Point(1, 123)
        Me.SYS_Fields_panel.Name = "SYS_Fields_panel"
        Me.SYS_Fields_panel.Size = New System.Drawing.Size(10, 10)
        Me.SYS_Fields_panel.TabIndex = 239
        Me.SYS_Fields_panel.Visible = False
        '
        'SYS_Fields_FieldEditor_label
        '
        Me.SYS_Fields_FieldEditor_label.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.SYS_Fields_FieldEditor_label.Font = New System.Drawing.Font("Microsoft Sans Serif", 18.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SYS_Fields_FieldEditor_label.ForeColor = System.Drawing.SystemColors.ControlText
        Me.SYS_Fields_FieldEditor_label.Location = New System.Drawing.Point(0, 0)
        Me.SYS_Fields_FieldEditor_label.Name = "SYS_Fields_FieldEditor_label"
        Me.SYS_Fields_FieldEditor_label.Size = New System.Drawing.Size(1, 1)
        Me.SYS_Fields_FieldEditor_label.TabIndex = 239
        Me.SYS_Fields_FieldEditor_label.Text = "Field Editor"
        Me.SYS_Fields_FieldEditor_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'SYS_Fields_Combo_datagridview
        '
        Me.SYS_Fields_Combo_datagridview.AllowDrop = True
        Me.SYS_Fields_Combo_datagridview.ClipboardCopyMode = System.Windows.Forms.DataGridViewClipboardCopyMode.EnableWithoutHeaderText
        Me.SYS_Fields_Combo_datagridview.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.SYS_Fields_Combo_datagridview.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.col_Default, Me.col_Items})
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Window
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.SYS_Fields_Combo_datagridview.DefaultCellStyle = DataGridViewCellStyle1
        Me.SYS_Fields_Combo_datagridview.ImeMode = System.Windows.Forms.ImeMode.[On]
        Me.SYS_Fields_Combo_datagridview.Location = New System.Drawing.Point(310, 0)
        Me.SYS_Fields_Combo_datagridview.Name = "SYS_Fields_Combo_datagridview"
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Courier New", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SYS_Fields_Combo_datagridview.RowsDefaultCellStyle = DataGridViewCellStyle2
        Me.SYS_Fields_Combo_datagridview.Size = New System.Drawing.Size(690, 137)
        Me.SYS_Fields_Combo_datagridview.TabIndex = 7
        Me.SYS_Fields_Combo_datagridview.TabStop = False
        Me.SYS_Fields_Combo_datagridview.Visible = False
        '
        'col_Default
        '
        Me.col_Default.HeaderText = "Default"
        Me.col_Default.Name = "col_Default"
        Me.col_Default.Width = 56
        '
        'col_Items
        '
        Me.col_Items.HeaderText = "Pull Down Menu Items"
        Me.col_Items.Name = "col_Items"
        Me.col_Items.Width = 570
        '
        'SYS_Fields_TextBox_panel
        '
        Me.SYS_Fields_TextBox_panel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SYS_Fields_TextBox_panel.Controls.Add(Me.Panel19)
        Me.SYS_Fields_TextBox_panel.Controls.Add(Me.SYS_Fields_TextBox_Default_textbox)
        Me.SYS_Fields_TextBox_panel.Controls.Add(Me.SYS_Fields_TextBox_Max_textbox)
        Me.SYS_Fields_TextBox_panel.Controls.Add(Me.SYS_Fields_TextBox_Default_checkbox)
        Me.SYS_Fields_TextBox_panel.Controls.Add(Me.SYS_Fields_TextBox_Max_checkbox)
        Me.SYS_Fields_TextBox_panel.Controls.Add(Me.SYS_Fields_TextBox_Min_checkbox)
        Me.SYS_Fields_TextBox_panel.Controls.Add(Me.SYS_Fields_TextBox_Min_textbox)
        Me.SYS_Fields_TextBox_panel.Controls.Add(Me.Panel11)
        Me.SYS_Fields_TextBox_panel.Location = New System.Drawing.Point(310, 0)
        Me.SYS_Fields_TextBox_panel.Name = "SYS_Fields_TextBox_panel"
        Me.SYS_Fields_TextBox_panel.Size = New System.Drawing.Size(690, 137)
        Me.SYS_Fields_TextBox_panel.TabIndex = 238
        Me.SYS_Fields_TextBox_panel.Visible = False
        '
        'Panel19
        '
        Me.Panel19.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel19.Controls.Add(Me.Panel21)
        Me.Panel19.Controls.Add(Me.Panel20)
        Me.Panel19.Controls.Add(Me.Label51)
        Me.Panel19.Location = New System.Drawing.Point(272, 98)
        Me.Panel19.Name = "Panel19"
        Me.Panel19.Size = New System.Drawing.Size(417, 38)
        Me.Panel19.TabIndex = 12
        '
        'Panel21
        '
        Me.Panel21.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel21.Controls.Add(Me.SYS_Fields_TextBox_MaxChars_textbox)
        Me.Panel21.Controls.Add(Me.SYS_Fields_TextBox_MaxChars_checkbox)
        Me.Panel21.Location = New System.Drawing.Point(275, 4)
        Me.Panel21.Name = "Panel21"
        Me.Panel21.Size = New System.Drawing.Size(136, 30)
        Me.Panel21.TabIndex = 4
        '
        'SYS_Fields_TextBox_MaxChars_textbox
        '
        Me.SYS_Fields_TextBox_MaxChars_textbox.Location = New System.Drawing.Point(92, 2)
        Me.SYS_Fields_TextBox_MaxChars_textbox.Name = "SYS_Fields_TextBox_MaxChars_textbox"
        Me.SYS_Fields_TextBox_MaxChars_textbox.Size = New System.Drawing.Size(38, 20)
        Me.SYS_Fields_TextBox_MaxChars_textbox.TabIndex = 3
        Me.SYS_Fields_TextBox_MaxChars_textbox.TabStop = False
        Me.SYS_Fields_TextBox_MaxChars_textbox.Text = "255"
        Me.SYS_Fields_TextBox_MaxChars_textbox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'SYS_Fields_TextBox_MaxChars_checkbox
        '
        Me.SYS_Fields_TextBox_MaxChars_checkbox.AutoSize = True
        Me.SYS_Fields_TextBox_MaxChars_checkbox.Location = New System.Drawing.Point(3, 3)
        Me.SYS_Fields_TextBox_MaxChars_checkbox.Name = "SYS_Fields_TextBox_MaxChars_checkbox"
        Me.SYS_Fields_TextBox_MaxChars_checkbox.Size = New System.Drawing.Size(76, 17)
        Me.SYS_Fields_TextBox_MaxChars_checkbox.TabIndex = 8
        Me.SYS_Fields_TextBox_MaxChars_checkbox.TabStop = False
        Me.SYS_Fields_TextBox_MaxChars_checkbox.Text = "Max Chars"
        Me.SYS_Fields_TextBox_MaxChars_checkbox.UseVisualStyleBackColor = True
        '
        'Panel20
        '
        Me.Panel20.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Panel20.Controls.Add(Me.SYS_Fields_TextBox_MinChars_textbox)
        Me.Panel20.Controls.Add(Me.SYS_Fields_TextBox_MinChars_checkbox)
        Me.Panel20.Location = New System.Drawing.Point(133, 4)
        Me.Panel20.Name = "Panel20"
        Me.Panel20.Size = New System.Drawing.Size(136, 30)
        Me.Panel20.TabIndex = 3
        '
        'SYS_Fields_TextBox_MinChars_textbox
        '
        Me.SYS_Fields_TextBox_MinChars_textbox.Location = New System.Drawing.Point(92, 2)
        Me.SYS_Fields_TextBox_MinChars_textbox.Name = "SYS_Fields_TextBox_MinChars_textbox"
        Me.SYS_Fields_TextBox_MinChars_textbox.Size = New System.Drawing.Size(38, 20)
        Me.SYS_Fields_TextBox_MinChars_textbox.TabIndex = 3
        Me.SYS_Fields_TextBox_MinChars_textbox.TabStop = False
        Me.SYS_Fields_TextBox_MinChars_textbox.Text = "0"
        Me.SYS_Fields_TextBox_MinChars_textbox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'SYS_Fields_TextBox_MinChars_checkbox
        '
        Me.SYS_Fields_TextBox_MinChars_checkbox.AutoSize = True
        Me.SYS_Fields_TextBox_MinChars_checkbox.Location = New System.Drawing.Point(4, 3)
        Me.SYS_Fields_TextBox_MinChars_checkbox.Name = "SYS_Fields_TextBox_MinChars_checkbox"
        Me.SYS_Fields_TextBox_MinChars_checkbox.Size = New System.Drawing.Size(73, 17)
        Me.SYS_Fields_TextBox_MinChars_checkbox.TabIndex = 8
        Me.SYS_Fields_TextBox_MinChars_checkbox.TabStop = False
        Me.SYS_Fields_TextBox_MinChars_checkbox.Text = "Min Chars"
        Me.SYS_Fields_TextBox_MinChars_checkbox.UseVisualStyleBackColor = True
        '
        'Label51
        '
        Me.Label51.BackColor = System.Drawing.SystemColors.Control
        Me.Label51.Location = New System.Drawing.Point(2, 1)
        Me.Label51.Name = "Label51"
        Me.Label51.Size = New System.Drawing.Size(131, 37)
        Me.Label51.TabIndex = 2
        Me.Label51.Text = "Number of Required Characters"
        Me.Label51.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'SYS_Fields_TextBox_Default_textbox
        '
        Me.SYS_Fields_TextBox_Default_textbox.Location = New System.Drawing.Point(493, 31)
        Me.SYS_Fields_TextBox_Default_textbox.Name = "SYS_Fields_TextBox_Default_textbox"
        Me.SYS_Fields_TextBox_Default_textbox.Size = New System.Drawing.Size(181, 20)
        Me.SYS_Fields_TextBox_Default_textbox.TabIndex = 11
        Me.SYS_Fields_TextBox_Default_textbox.TabStop = False
        Me.SYS_Fields_TextBox_Default_textbox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'SYS_Fields_TextBox_Max_textbox
        '
        Me.SYS_Fields_TextBox_Max_textbox.Location = New System.Drawing.Point(250, 31)
        Me.SYS_Fields_TextBox_Max_textbox.Name = "SYS_Fields_TextBox_Max_textbox"
        Me.SYS_Fields_TextBox_Max_textbox.Size = New System.Drawing.Size(181, 20)
        Me.SYS_Fields_TextBox_Max_textbox.TabIndex = 10
        Me.SYS_Fields_TextBox_Max_textbox.TabStop = False
        Me.SYS_Fields_TextBox_Max_textbox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'SYS_Fields_TextBox_Default_checkbox
        '
        Me.SYS_Fields_TextBox_Default_checkbox.AutoSize = True
        Me.SYS_Fields_TextBox_Default_checkbox.Location = New System.Drawing.Point(549, 57)
        Me.SYS_Fields_TextBox_Default_checkbox.Name = "SYS_Fields_TextBox_Default_checkbox"
        Me.SYS_Fields_TextBox_Default_checkbox.Size = New System.Drawing.Size(60, 17)
        Me.SYS_Fields_TextBox_Default_checkbox.TabIndex = 9
        Me.SYS_Fields_TextBox_Default_checkbox.TabStop = False
        Me.SYS_Fields_TextBox_Default_checkbox.Text = "Default"
        Me.SYS_Fields_TextBox_Default_checkbox.UseVisualStyleBackColor = True
        '
        'SYS_Fields_TextBox_Max_checkbox
        '
        Me.SYS_Fields_TextBox_Max_checkbox.AutoSize = True
        Me.SYS_Fields_TextBox_Max_checkbox.Location = New System.Drawing.Point(314, 57)
        Me.SYS_Fields_TextBox_Max_checkbox.Name = "SYS_Fields_TextBox_Max_checkbox"
        Me.SYS_Fields_TextBox_Max_checkbox.Size = New System.Drawing.Size(46, 17)
        Me.SYS_Fields_TextBox_Max_checkbox.TabIndex = 8
        Me.SYS_Fields_TextBox_Max_checkbox.TabStop = False
        Me.SYS_Fields_TextBox_Max_checkbox.Text = "Max"
        Me.SYS_Fields_TextBox_Max_checkbox.UseVisualStyleBackColor = True
        '
        'SYS_Fields_TextBox_Min_checkbox
        '
        Me.SYS_Fields_TextBox_Min_checkbox.AutoSize = True
        Me.SYS_Fields_TextBox_Min_checkbox.Location = New System.Drawing.Point(73, 57)
        Me.SYS_Fields_TextBox_Min_checkbox.Name = "SYS_Fields_TextBox_Min_checkbox"
        Me.SYS_Fields_TextBox_Min_checkbox.Size = New System.Drawing.Size(43, 17)
        Me.SYS_Fields_TextBox_Min_checkbox.TabIndex = 7
        Me.SYS_Fields_TextBox_Min_checkbox.TabStop = False
        Me.SYS_Fields_TextBox_Min_checkbox.Text = "Min"
        Me.SYS_Fields_TextBox_Min_checkbox.UseVisualStyleBackColor = True
        '
        'SYS_Fields_TextBox_Min_textbox
        '
        Me.SYS_Fields_TextBox_Min_textbox.Location = New System.Drawing.Point(7, 31)
        Me.SYS_Fields_TextBox_Min_textbox.Name = "SYS_Fields_TextBox_Min_textbox"
        Me.SYS_Fields_TextBox_Min_textbox.Size = New System.Drawing.Size(181, 20)
        Me.SYS_Fields_TextBox_Min_textbox.TabIndex = 1
        Me.SYS_Fields_TextBox_Min_textbox.TabStop = False
        Me.SYS_Fields_TextBox_Min_textbox.TextAlign = System.Windows.Forms.HorizontalAlignment.Right
        '
        'Panel11
        '
        Me.Panel11.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel11.Controls.Add(Me.SYS_Fields_TextBox_Integer_radiobutton)
        Me.Panel11.Controls.Add(Me.SYS_Fields_TextBox_Character_radiobutton)
        Me.Panel11.Controls.Add(Me.SYS_Fields_TextBox_Decimal_radiobutton)
        Me.Panel11.Location = New System.Drawing.Point(-1, 106)
        Me.Panel11.Name = "Panel11"
        Me.Panel11.Size = New System.Drawing.Size(262, 30)
        Me.Panel11.TabIndex = 0
        '
        'SYS_Fields_TextBox_Integer_radiobutton
        '
        Me.SYS_Fields_TextBox_Integer_radiobutton.AutoSize = True
        Me.SYS_Fields_TextBox_Integer_radiobutton.Location = New System.Drawing.Point(93, 4)
        Me.SYS_Fields_TextBox_Integer_radiobutton.Name = "SYS_Fields_TextBox_Integer_radiobutton"
        Me.SYS_Fields_TextBox_Integer_radiobutton.Size = New System.Drawing.Size(58, 17)
        Me.SYS_Fields_TextBox_Integer_radiobutton.TabIndex = 2
        Me.SYS_Fields_TextBox_Integer_radiobutton.Text = "Integer"
        Me.SYS_Fields_TextBox_Integer_radiobutton.UseVisualStyleBackColor = True
        '
        'SYS_Fields_TextBox_Character_radiobutton
        '
        Me.SYS_Fields_TextBox_Character_radiobutton.AutoSize = True
        Me.SYS_Fields_TextBox_Character_radiobutton.Location = New System.Drawing.Point(170, 4)
        Me.SYS_Fields_TextBox_Character_radiobutton.Name = "SYS_Fields_TextBox_Character_radiobutton"
        Me.SYS_Fields_TextBox_Character_radiobutton.Size = New System.Drawing.Size(71, 17)
        Me.SYS_Fields_TextBox_Character_radiobutton.TabIndex = 0
        Me.SYS_Fields_TextBox_Character_radiobutton.Text = "Character"
        Me.SYS_Fields_TextBox_Character_radiobutton.UseVisualStyleBackColor = True
        '
        'SYS_Fields_TextBox_Decimal_radiobutton
        '
        Me.SYS_Fields_TextBox_Decimal_radiobutton.AutoSize = True
        Me.SYS_Fields_TextBox_Decimal_radiobutton.Location = New System.Drawing.Point(7, 4)
        Me.SYS_Fields_TextBox_Decimal_radiobutton.Name = "SYS_Fields_TextBox_Decimal_radiobutton"
        Me.SYS_Fields_TextBox_Decimal_radiobutton.Size = New System.Drawing.Size(63, 17)
        Me.SYS_Fields_TextBox_Decimal_radiobutton.TabIndex = 1
        Me.SYS_Fields_TextBox_Decimal_radiobutton.Text = "Decimal"
        Me.SYS_Fields_TextBox_Decimal_radiobutton.UseVisualStyleBackColor = True
        '
        'SYS_Fields_Date_panel
        '
        Me.SYS_Fields_Date_panel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.SYS_Fields_Date_panel.Controls.Add(Me.SYS_Fields_Date_Default_combobox)
        Me.SYS_Fields_Date_panel.Controls.Add(Me.SYS_Fields_Date_Max_combobox)
        Me.SYS_Fields_Date_panel.Controls.Add(Me.SYS_Fields_Date_Min_combobox)
        Me.SYS_Fields_Date_panel.Controls.Add(Me.SYS_Fields_Date_ResetTimeOnly_checkbox)
        Me.SYS_Fields_Date_panel.Controls.Add(Me.SYS_Fields_Date_Default_datetimepicker)
        Me.SYS_Fields_Date_panel.Controls.Add(Me.SYS_Fields_Date_Max_datetimepicker)
        Me.SYS_Fields_Date_panel.Controls.Add(Me.SYS_Fields_Date_Min_datetimepicker)
        Me.SYS_Fields_Date_panel.Controls.Add(Me.SYS_Fields_Date_Default_checkbox)
        Me.SYS_Fields_Date_panel.Controls.Add(Me.SYS_Fields_Date_Max_checkbox)
        Me.SYS_Fields_Date_panel.Controls.Add(Me.SYS_Fields_Date_Min_checkbox)
        Me.SYS_Fields_Date_panel.Location = New System.Drawing.Point(310, 0)
        Me.SYS_Fields_Date_panel.Name = "SYS_Fields_Date_panel"
        Me.SYS_Fields_Date_panel.Size = New System.Drawing.Size(690, 137)
        Me.SYS_Fields_Date_panel.TabIndex = 238
        Me.SYS_Fields_Date_panel.Visible = False
        '
        'SYS_Fields_Date_ResetTimeOnly_checkbox
        '
        Me.SYS_Fields_Date_ResetTimeOnly_checkbox.AutoSize = True
        Me.SYS_Fields_Date_ResetTimeOnly_checkbox.Checked = True
        Me.SYS_Fields_Date_ResetTimeOnly_checkbox.CheckState = System.Windows.Forms.CheckState.Checked
        Me.SYS_Fields_Date_ResetTimeOnly_checkbox.Location = New System.Drawing.Point(524, 119)
        Me.SYS_Fields_Date_ResetTimeOnly_checkbox.Name = "SYS_Fields_Date_ResetTimeOnly_checkbox"
        Me.SYS_Fields_Date_ResetTimeOnly_checkbox.Size = New System.Drawing.Size(154, 17)
        Me.SYS_Fields_Date_ResetTimeOnly_checkbox.TabIndex = 13
        Me.SYS_Fields_Date_ResetTimeOnly_checkbox.TabStop = False
        Me.SYS_Fields_Date_ResetTimeOnly_checkbox.Text = "Reset Time Only (not Date)"
        Me.SYS_Fields_Date_ResetTimeOnly_checkbox.UseVisualStyleBackColor = True
        '
        'SYS_Fields_Date_Default_datetimepicker
        '
        Me.SYS_Fields_Date_Default_datetimepicker.CustomFormat = "MM/dd/yyyy HH:mm"
        Me.SYS_Fields_Date_Default_datetimepicker.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SYS_Fields_Date_Default_datetimepicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.SYS_Fields_Date_Default_datetimepicker.Location = New System.Drawing.Point(468, 56)
        Me.SYS_Fields_Date_Default_datetimepicker.Name = "SYS_Fields_Date_Default_datetimepicker"
        Me.SYS_Fields_Date_Default_datetimepicker.Size = New System.Drawing.Size(210, 29)
        Me.SYS_Fields_Date_Default_datetimepicker.TabIndex = 12
        Me.SYS_Fields_Date_Default_datetimepicker.TabStop = False
        Me.SYS_Fields_Date_Default_datetimepicker.Tag = ""
        Me.SYS_Fields_Date_Default_datetimepicker.Value = New Date(2015, 1, 1, 0, 0, 0, 0)
        '
        'SYS_Fields_Date_Max_datetimepicker
        '
        Me.SYS_Fields_Date_Max_datetimepicker.CustomFormat = "MM/dd/yyyy HH:mm"
        Me.SYS_Fields_Date_Max_datetimepicker.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SYS_Fields_Date_Max_datetimepicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.SYS_Fields_Date_Max_datetimepicker.Location = New System.Drawing.Point(237, 56)
        Me.SYS_Fields_Date_Max_datetimepicker.Name = "SYS_Fields_Date_Max_datetimepicker"
        Me.SYS_Fields_Date_Max_datetimepicker.Size = New System.Drawing.Size(210, 29)
        Me.SYS_Fields_Date_Max_datetimepicker.TabIndex = 11
        Me.SYS_Fields_Date_Max_datetimepicker.TabStop = False
        Me.SYS_Fields_Date_Max_datetimepicker.Tag = ""
        Me.SYS_Fields_Date_Max_datetimepicker.Value = New Date(2015, 1, 1, 0, 0, 0, 0)
        '
        'SYS_Fields_Date_Min_datetimepicker
        '
        Me.SYS_Fields_Date_Min_datetimepicker.CustomFormat = "MM/dd/yyyy HH:mm"
        Me.SYS_Fields_Date_Min_datetimepicker.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SYS_Fields_Date_Min_datetimepicker.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.SYS_Fields_Date_Min_datetimepicker.Location = New System.Drawing.Point(6, 56)
        Me.SYS_Fields_Date_Min_datetimepicker.Name = "SYS_Fields_Date_Min_datetimepicker"
        Me.SYS_Fields_Date_Min_datetimepicker.Size = New System.Drawing.Size(210, 29)
        Me.SYS_Fields_Date_Min_datetimepicker.TabIndex = 10
        Me.SYS_Fields_Date_Min_datetimepicker.TabStop = False
        Me.SYS_Fields_Date_Min_datetimepicker.Tag = ""
        Me.SYS_Fields_Date_Min_datetimepicker.Value = New Date(2015, 1, 1, 0, 0, 0, 0)
        '
        'SYS_Fields_Date_Default_checkbox
        '
        Me.SYS_Fields_Date_Default_checkbox.AutoSize = True
        Me.SYS_Fields_Date_Default_checkbox.Location = New System.Drawing.Point(539, 89)
        Me.SYS_Fields_Date_Default_checkbox.Name = "SYS_Fields_Date_Default_checkbox"
        Me.SYS_Fields_Date_Default_checkbox.Size = New System.Drawing.Size(60, 17)
        Me.SYS_Fields_Date_Default_checkbox.TabIndex = 9
        Me.SYS_Fields_Date_Default_checkbox.TabStop = False
        Me.SYS_Fields_Date_Default_checkbox.Text = "Default"
        Me.SYS_Fields_Date_Default_checkbox.UseVisualStyleBackColor = True
        '
        'SYS_Fields_Date_Max_checkbox
        '
        Me.SYS_Fields_Date_Max_checkbox.AutoSize = True
        Me.SYS_Fields_Date_Max_checkbox.Location = New System.Drawing.Point(316, 89)
        Me.SYS_Fields_Date_Max_checkbox.Name = "SYS_Fields_Date_Max_checkbox"
        Me.SYS_Fields_Date_Max_checkbox.Size = New System.Drawing.Size(46, 17)
        Me.SYS_Fields_Date_Max_checkbox.TabIndex = 8
        Me.SYS_Fields_Date_Max_checkbox.TabStop = False
        Me.SYS_Fields_Date_Max_checkbox.Text = "Max"
        Me.SYS_Fields_Date_Max_checkbox.UseVisualStyleBackColor = True
        '
        'SYS_Fields_Date_Min_checkbox
        '
        Me.SYS_Fields_Date_Min_checkbox.AutoSize = True
        Me.SYS_Fields_Date_Min_checkbox.Location = New System.Drawing.Point(87, 89)
        Me.SYS_Fields_Date_Min_checkbox.Name = "SYS_Fields_Date_Min_checkbox"
        Me.SYS_Fields_Date_Min_checkbox.Size = New System.Drawing.Size(43, 17)
        Me.SYS_Fields_Date_Min_checkbox.TabIndex = 7
        Me.SYS_Fields_Date_Min_checkbox.TabStop = False
        Me.SYS_Fields_Date_Min_checkbox.Text = "Min"
        Me.SYS_Fields_Date_Min_checkbox.UseVisualStyleBackColor = True
        '
        'SYS_Fields_Save_button
        '
        Me.SYS_Fields_Save_button.Location = New System.Drawing.Point(227, 47)
        Me.SYS_Fields_Save_button.Name = "SYS_Fields_Save_button"
        Me.SYS_Fields_Save_button.Size = New System.Drawing.Size(75, 23)
        Me.SYS_Fields_Save_button.TabIndex = 8
        Me.SYS_Fields_Save_button.Text = "Save"
        Me.SYS_Fields_Save_button.UseVisualStyleBackColor = True
        '
        'SYS_Fields_Sticky_checkbox
        '
        Me.SYS_Fields_Sticky_checkbox.AutoSize = True
        Me.SYS_Fields_Sticky_checkbox.Location = New System.Drawing.Point(102, 104)
        Me.SYS_Fields_Sticky_checkbox.Name = "SYS_Fields_Sticky_checkbox"
        Me.SYS_Fields_Sticky_checkbox.Size = New System.Drawing.Size(55, 17)
        Me.SYS_Fields_Sticky_checkbox.TabIndex = 6
        Me.SYS_Fields_Sticky_checkbox.TabStop = False
        Me.SYS_Fields_Sticky_checkbox.Text = "Sticky"
        Me.SYS_Fields_Sticky_checkbox.UseVisualStyleBackColor = True
        '
        'SYS_Fields_Required_checkbox
        '
        Me.SYS_Fields_Required_checkbox.AutoSize = True
        Me.SYS_Fields_Required_checkbox.Location = New System.Drawing.Point(6, 104)
        Me.SYS_Fields_Required_checkbox.Name = "SYS_Fields_Required_checkbox"
        Me.SYS_Fields_Required_checkbox.Size = New System.Drawing.Size(69, 17)
        Me.SYS_Fields_Required_checkbox.TabIndex = 5
        Me.SYS_Fields_Required_checkbox.TabStop = False
        Me.SYS_Fields_Required_checkbox.Text = "Required"
        Me.SYS_Fields_Required_checkbox.UseVisualStyleBackColor = True
        '
        'SYS_Fields_ColumnName_textbox
        '
        Me.SYS_Fields_ColumnName_textbox.AllowDrop = True
        Me.SYS_Fields_ColumnName_textbox.BorderStyle = System.Windows.Forms.BorderStyle.None
        Me.SYS_Fields_ColumnName_textbox.Location = New System.Drawing.Point(102, 74)
        Me.SYS_Fields_ColumnName_textbox.Name = "SYS_Fields_ColumnName_textbox"
        Me.SYS_Fields_ColumnName_textbox.ReadOnly = True
        Me.SYS_Fields_ColumnName_textbox.Size = New System.Drawing.Size(200, 13)
        Me.SYS_Fields_ColumnName_textbox.TabIndex = 2
        Me.SYS_Fields_ColumnName_textbox.TabStop = False
        '
        'SYS_Fields_ColumnName_label
        '
        Me.SYS_Fields_ColumnName_label.BackColor = System.Drawing.SystemColors.Control
        Me.SYS_Fields_ColumnName_label.Location = New System.Drawing.Point(6, 74)
        Me.SYS_Fields_ColumnName_label.Name = "SYS_Fields_ColumnName_label"
        Me.SYS_Fields_ColumnName_label.Size = New System.Drawing.Size(94, 17)
        Me.SYS_Fields_ColumnName_label.TabIndex = 4
        Me.SYS_Fields_ColumnName_label.Text = "column name:"
        Me.SYS_Fields_ColumnName_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'SYS_Fields_FieldName_label
        '
        Me.SYS_Fields_FieldName_label.AutoSize = True
        Me.SYS_Fields_FieldName_label.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.SYS_Fields_FieldName_label.Location = New System.Drawing.Point(6, 50)
        Me.SYS_Fields_FieldName_label.Name = "SYS_Fields_FieldName_label"
        Me.SYS_Fields_FieldName_label.Size = New System.Drawing.Size(10, 13)
        Me.SYS_Fields_FieldName_label.TabIndex = 0
        Me.SYS_Fields_FieldName_label.Text = "."
        '
        'SYS_Fields_Date_Min_combobox
        '
        Me.SYS_Fields_Date_Min_combobox.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SYS_Fields_Date_Min_combobox.FormattingEnabled = True
        Me.SYS_Fields_Date_Min_combobox.Items.AddRange(New Object() {"", "Yesterday", "Today", "Tomorrow"})
        Me.SYS_Fields_Date_Min_combobox.Location = New System.Drawing.Point(6, 13)
        Me.SYS_Fields_Date_Min_combobox.Name = "SYS_Fields_Date_Min_combobox"
        Me.SYS_Fields_Date_Min_combobox.Size = New System.Drawing.Size(210, 28)
        Me.SYS_Fields_Date_Min_combobox.TabIndex = 14
        '
        'SYS_Fields_Date_Max_combobox
        '
        Me.SYS_Fields_Date_Max_combobox.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SYS_Fields_Date_Max_combobox.FormattingEnabled = True
        Me.SYS_Fields_Date_Max_combobox.Items.AddRange(New Object() {"", "Yesterday", "Today", "Tomorrow"})
        Me.SYS_Fields_Date_Max_combobox.Location = New System.Drawing.Point(237, 13)
        Me.SYS_Fields_Date_Max_combobox.Name = "SYS_Fields_Date_Max_combobox"
        Me.SYS_Fields_Date_Max_combobox.Size = New System.Drawing.Size(210, 28)
        Me.SYS_Fields_Date_Max_combobox.TabIndex = 15
        '
        'SYS_Fields_Date_Default_combobox
        '
        Me.SYS_Fields_Date_Default_combobox.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SYS_Fields_Date_Default_combobox.FormattingEnabled = True
        Me.SYS_Fields_Date_Default_combobox.Items.AddRange(New Object() {"", "Yesterday", "Today", "Tomorrow"})
        Me.SYS_Fields_Date_Default_combobox.Location = New System.Drawing.Point(468, 13)
        Me.SYS_Fields_Date_Default_combobox.Name = "SYS_Fields_Date_Default_combobox"
        Me.SYS_Fields_Date_Default_combobox.Size = New System.Drawing.Size(210, 28)
        Me.SYS_Fields_Date_Default_combobox.TabIndex = 16
        '
        'Form_ScratchPad
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1008, 729)
        Me.Controls.Add(Me.SYS_Fields_panel)
        Me.Name = "Form_ScratchPad"
        Me.Text = "Form_ScratchPad"
        Me.SYS_Fields_panel.ResumeLayout(False)
        Me.SYS_Fields_panel.PerformLayout()
        CType(Me.SYS_Fields_Combo_datagridview, System.ComponentModel.ISupportInitialize).EndInit()
        Me.SYS_Fields_TextBox_panel.ResumeLayout(False)
        Me.SYS_Fields_TextBox_panel.PerformLayout()
        Me.Panel19.ResumeLayout(False)
        Me.Panel21.ResumeLayout(False)
        Me.Panel21.PerformLayout()
        Me.Panel20.ResumeLayout(False)
        Me.Panel20.PerformLayout()
        Me.Panel11.ResumeLayout(False)
        Me.Panel11.PerformLayout()
        Me.SYS_Fields_Date_panel.ResumeLayout(False)
        Me.SYS_Fields_Date_panel.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents SYS_Fields_panel As Panel
    Friend WithEvents SYS_Fields_FieldEditor_label As Label
    Friend WithEvents SYS_Fields_Combo_datagridview As DataGridView
    Friend WithEvents col_Default As DataGridViewTextBoxColumn
    Friend WithEvents col_Items As DataGridViewTextBoxColumn
    Friend WithEvents SYS_Fields_TextBox_panel As Panel
    Friend WithEvents Panel19 As Panel
    Friend WithEvents Panel21 As Panel
    Friend WithEvents SYS_Fields_TextBox_MaxChars_textbox As TextBox
    Friend WithEvents SYS_Fields_TextBox_MaxChars_checkbox As CheckBox
    Friend WithEvents Panel20 As Panel
    Friend WithEvents SYS_Fields_TextBox_MinChars_textbox As TextBox
    Friend WithEvents SYS_Fields_TextBox_MinChars_checkbox As CheckBox
    Friend WithEvents Label51 As Label
    Friend WithEvents SYS_Fields_TextBox_Default_textbox As TextBox
    Friend WithEvents SYS_Fields_TextBox_Max_textbox As TextBox
    Friend WithEvents SYS_Fields_TextBox_Default_checkbox As CheckBox
    Friend WithEvents SYS_Fields_TextBox_Max_checkbox As CheckBox
    Friend WithEvents SYS_Fields_TextBox_Min_checkbox As CheckBox
    Friend WithEvents SYS_Fields_TextBox_Min_textbox As TextBox
    Friend WithEvents Panel11 As Panel
    Friend WithEvents SYS_Fields_TextBox_Integer_radiobutton As RadioButton
    Friend WithEvents SYS_Fields_TextBox_Character_radiobutton As RadioButton
    Friend WithEvents SYS_Fields_TextBox_Decimal_radiobutton As RadioButton
    Friend WithEvents SYS_Fields_Date_panel As Panel
    Friend WithEvents SYS_Fields_Date_ResetTimeOnly_checkbox As CheckBox
    Friend WithEvents SYS_Fields_Date_Default_datetimepicker As DateTimePicker
    Friend WithEvents SYS_Fields_Date_Max_datetimepicker As DateTimePicker
    Friend WithEvents SYS_Fields_Date_Min_datetimepicker As DateTimePicker
    Friend WithEvents SYS_Fields_Date_Default_checkbox As CheckBox
    Friend WithEvents SYS_Fields_Date_Max_checkbox As CheckBox
    Friend WithEvents SYS_Fields_Date_Min_checkbox As CheckBox
    Friend WithEvents SYS_Fields_Save_button As Button
    Friend WithEvents SYS_Fields_Sticky_checkbox As CheckBox
    Friend WithEvents SYS_Fields_Required_checkbox As CheckBox
    Friend WithEvents SYS_Fields_ColumnName_textbox As TextBox
    Friend WithEvents SYS_Fields_ColumnName_label As Label
    Friend WithEvents SYS_Fields_FieldName_label As Label
    Friend WithEvents SYS_Fields_Date_Default_combobox As ComboBox
    Friend WithEvents SYS_Fields_Date_Max_combobox As ComboBox
    Friend WithEvents SYS_Fields_Date_Min_combobox As ComboBox
End Class
