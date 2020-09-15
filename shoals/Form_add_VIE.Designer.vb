<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form_add_VIE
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
        Me.main__tabcontrol = New System.Windows.Forms.TabControl()
        Me.tab_system = New System.Windows.Forms.TabPage()
        Me.tab_sample = New System.Windows.Forms.TabPage()
        Me.Sample_groupbox = New System.Windows.Forms.GroupBox()
        Me.tab_specimen = New System.Windows.Forms.TabPage()
        Me.Specimen_groupbox = New System.Windows.Forms.GroupBox()
        Me.tab_vie = New System.Windows.Forms.TabPage()
        Me.VIE_groupbox = New System.Windows.Forms.GroupBox()
        Me.SPEC_VIE_groupbox = New System.Windows.Forms.GroupBox()
        Me.VIE_Required_panel = New System.Windows.Forms.Panel()
        Me.VIE_Required_OFF_radiobutton = New System.Windows.Forms.RadioButton()
        Me.VIE_Required_label = New System.Windows.Forms.Label()
        Me.VIE_Required_ON_radiobutton = New System.Windows.Forms.RadioButton()
        Me.VIE_Mark_Strata_Auto_label = New System.Windows.Forms.Label()
        Me.VIE_Add_Mark_Strata_btn = New System.Windows.Forms.Button()
        Me.VIE_Remove_Mark_Strata_btn = New System.Windows.Forms.Button()
        Me.Vie_Select_Mark_Strata_combobox = New System.Windows.Forms.ComboBox()
        Me.Vie_Strata_txtbox = New System.Windows.Forms.TextBox()
        Me.Vie_Strata_label = New System.Windows.Forms.Label()
        Me.Vie_Select_Mark_Strata_label = New System.Windows.Forms.Label()
        Me.Vie_Mark_label = New System.Windows.Forms.Label()
        Me.Vie_Mark_txtbox = New System.Windows.Forms.TextBox()
        Me.tab_review = New System.Windows.Forms.TabPage()
        Me.main__tabcontrol.SuspendLayout()
        Me.tab_sample.SuspendLayout()
        Me.tab_specimen.SuspendLayout()
        Me.tab_vie.SuspendLayout()
        Me.VIE_groupbox.SuspendLayout()
        Me.SPEC_VIE_groupbox.SuspendLayout()
        Me.VIE_Required_panel.SuspendLayout()
        Me.SuspendLayout()
        '
        'main__tabcontrol
        '
        Me.main__tabcontrol.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.main__tabcontrol.Controls.Add(Me.tab_system)
        Me.main__tabcontrol.Controls.Add(Me.tab_sample)
        Me.main__tabcontrol.Controls.Add(Me.tab_specimen)
        Me.main__tabcontrol.Controls.Add(Me.tab_vie)
        Me.main__tabcontrol.Controls.Add(Me.tab_review)
        Me.main__tabcontrol.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.main__tabcontrol.Location = New System.Drawing.Point(3, 138)
        Me.main__tabcontrol.Name = "main__tabcontrol"
        Me.main__tabcontrol.SelectedIndex = 0
        Me.main__tabcontrol.Size = New System.Drawing.Size(1006, 564)
        Me.main__tabcontrol.TabIndex = 2
        Me.main__tabcontrol.TabStop = False
        '
        'tab_system
        '
        Me.tab_system.BackColor = System.Drawing.SystemColors.Control
        Me.tab_system.Location = New System.Drawing.Point(4, 29)
        Me.tab_system.Name = "tab_system"
        Me.tab_system.Size = New System.Drawing.Size(998, 531)
        Me.tab_system.TabIndex = 3
        Me.tab_system.Text = "System (F1)"
        '
        'tab_sample
        '
        Me.tab_sample.BackColor = System.Drawing.SystemColors.Control
        Me.tab_sample.Controls.Add(Me.Sample_groupbox)
        Me.tab_sample.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.tab_sample.Location = New System.Drawing.Point(4, 29)
        Me.tab_sample.Name = "tab_sample"
        Me.tab_sample.Size = New System.Drawing.Size(998, 531)
        Me.tab_sample.TabIndex = 2
        Me.tab_sample.Text = "Sample (F2)"
        '
        'Sample_groupbox
        '
        Me.Sample_groupbox.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Sample_groupbox.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Sample_groupbox.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.Sample_groupbox.Location = New System.Drawing.Point(0, -10)
        Me.Sample_groupbox.Name = "Sample_groupbox"
        Me.Sample_groupbox.Size = New System.Drawing.Size(1002, 542)
        Me.Sample_groupbox.TabIndex = 0
        Me.Sample_groupbox.TabStop = False
        '
        'tab_specimen
        '
        Me.tab_specimen.BackColor = System.Drawing.SystemColors.Control
        Me.tab_specimen.Controls.Add(Me.Specimen_groupbox)
        Me.tab_specimen.Location = New System.Drawing.Point(4, 29)
        Me.tab_specimen.Name = "tab_specimen"
        Me.tab_specimen.Padding = New System.Windows.Forms.Padding(3)
        Me.tab_specimen.Size = New System.Drawing.Size(998, 531)
        Me.tab_specimen.TabIndex = 0
        Me.tab_specimen.Text = "Specimen (F3)"
        '
        'Specimen_groupbox
        '
        Me.Specimen_groupbox.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Specimen_groupbox.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink
        Me.Specimen_groupbox.BackColor = System.Drawing.SystemColors.Control
        Me.Specimen_groupbox.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Specimen_groupbox.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.Specimen_groupbox.Location = New System.Drawing.Point(0, -10)
        Me.Specimen_groupbox.Name = "Specimen_groupbox"
        Me.Specimen_groupbox.Size = New System.Drawing.Size(1002, 542)
        Me.Specimen_groupbox.TabIndex = 0
        Me.Specimen_groupbox.TabStop = False
        '
        'tab_vie
        '
        Me.tab_vie.BackColor = System.Drawing.SystemColors.Control
        Me.tab_vie.Controls.Add(Me.VIE_groupbox)
        Me.tab_vie.Location = New System.Drawing.Point(4, 29)
        Me.tab_vie.Name = "tab_vie"
        Me.tab_vie.Size = New System.Drawing.Size(998, 531)
        Me.tab_vie.TabIndex = 4
        Me.tab_vie.Text = "VIE (F4)"
        '
        'VIE_groupbox
        '
        Me.VIE_groupbox.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.VIE_groupbox.BackColor = System.Drawing.SystemColors.Control
        Me.VIE_groupbox.Controls.Add(Me.SPEC_VIE_groupbox)
        Me.VIE_groupbox.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.VIE_groupbox.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.VIE_groupbox.Location = New System.Drawing.Point(0, -10)
        Me.VIE_groupbox.Name = "VIE_groupbox"
        Me.VIE_groupbox.Size = New System.Drawing.Size(1002, 542)
        Me.VIE_groupbox.TabIndex = 1
        Me.VIE_groupbox.TabStop = False
        '
        'SPEC_VIE_groupbox
        '
        Me.SPEC_VIE_groupbox.BackColor = System.Drawing.SystemColors.Control
        Me.SPEC_VIE_groupbox.Controls.Add(Me.VIE_Required_panel)
        Me.SPEC_VIE_groupbox.Controls.Add(Me.VIE_Mark_Strata_Auto_label)
        Me.SPEC_VIE_groupbox.Controls.Add(Me.VIE_Add_Mark_Strata_btn)
        Me.SPEC_VIE_groupbox.Controls.Add(Me.VIE_Remove_Mark_Strata_btn)
        Me.SPEC_VIE_groupbox.Controls.Add(Me.Vie_Select_Mark_Strata_combobox)
        Me.SPEC_VIE_groupbox.Controls.Add(Me.Vie_Strata_txtbox)
        Me.SPEC_VIE_groupbox.Controls.Add(Me.Vie_Strata_label)
        Me.SPEC_VIE_groupbox.Controls.Add(Me.Vie_Select_Mark_Strata_label)
        Me.SPEC_VIE_groupbox.Controls.Add(Me.Vie_Mark_label)
        Me.SPEC_VIE_groupbox.Controls.Add(Me.Vie_Mark_txtbox)
        Me.SPEC_VIE_groupbox.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.SPEC_VIE_groupbox.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.SPEC_VIE_groupbox.Location = New System.Drawing.Point(0, 4)
        Me.SPEC_VIE_groupbox.Name = "SPEC_VIE_groupbox"
        Me.SPEC_VIE_groupbox.Size = New System.Drawing.Size(998, 155)
        Me.SPEC_VIE_groupbox.TabIndex = 5189
        Me.SPEC_VIE_groupbox.TabStop = False
        '
        'VIE_Required_panel
        '
        Me.VIE_Required_panel.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.VIE_Required_panel.Controls.Add(Me.VIE_Required_OFF_radiobutton)
        Me.VIE_Required_panel.Controls.Add(Me.VIE_Required_label)
        Me.VIE_Required_panel.Controls.Add(Me.VIE_Required_ON_radiobutton)
        Me.VIE_Required_panel.Location = New System.Drawing.Point(388, 121)
        Me.VIE_Required_panel.Name = "VIE_Required_panel"
        Me.VIE_Required_panel.Size = New System.Drawing.Size(218, 28)
        Me.VIE_Required_panel.TabIndex = 5201
        '
        'VIE_Required_OFF_radiobutton
        '
        Me.VIE_Required_OFF_radiobutton.AutoSize = True
        Me.VIE_Required_OFF_radiobutton.Location = New System.Drawing.Point(166, 0)
        Me.VIE_Required_OFF_radiobutton.Name = "VIE_Required_OFF_radiobutton"
        Me.VIE_Required_OFF_radiobutton.Size = New System.Drawing.Size(49, 24)
        Me.VIE_Required_OFF_radiobutton.TabIndex = 2
        Me.VIE_Required_OFF_radiobutton.Text = "Off"
        Me.VIE_Required_OFF_radiobutton.UseVisualStyleBackColor = True
        '
        'VIE_Required_label
        '
        Me.VIE_Required_label.AutoSize = True
        Me.VIE_Required_label.ForeColor = System.Drawing.SystemColors.ControlText
        Me.VIE_Required_label.Location = New System.Drawing.Point(2, 2)
        Me.VIE_Required_label.Name = "VIE_Required_label"
        Me.VIE_Required_label.Size = New System.Drawing.Size(78, 20)
        Me.VIE_Required_label.TabIndex = 1
        Me.VIE_Required_label.Text = "Required:"
        '
        'VIE_Required_ON_radiobutton
        '
        Me.VIE_Required_ON_radiobutton.AutoSize = True
        Me.VIE_Required_ON_radiobutton.Checked = True
        Me.VIE_Required_ON_radiobutton.Location = New System.Drawing.Point(96, 0)
        Me.VIE_Required_ON_radiobutton.Name = "VIE_Required_ON_radiobutton"
        Me.VIE_Required_ON_radiobutton.Size = New System.Drawing.Size(48, 24)
        Me.VIE_Required_ON_radiobutton.TabIndex = 0
        Me.VIE_Required_ON_radiobutton.TabStop = True
        Me.VIE_Required_ON_radiobutton.Text = "On"
        Me.VIE_Required_ON_radiobutton.UseVisualStyleBackColor = True
        '
        'VIE_Mark_Strata_Auto_label
        '
        Me.VIE_Mark_Strata_Auto_label.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.VIE_Mark_Strata_Auto_label.ForeColor = System.Drawing.Color.DarkGreen
        Me.VIE_Mark_Strata_Auto_label.Location = New System.Drawing.Point(6, 12)
        Me.VIE_Mark_Strata_Auto_label.Name = "VIE_Mark_Strata_Auto_label"
        Me.VIE_Mark_Strata_Auto_label.Size = New System.Drawing.Size(988, 25)
        Me.VIE_Mark_Strata_Auto_label.TabIndex = 5199
        Me.VIE_Mark_Strata_Auto_label.Text = "..."
        Me.VIE_Mark_Strata_Auto_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'VIE_Add_Mark_Strata_btn
        '
        Me.VIE_Add_Mark_Strata_btn.BackColor = System.Drawing.SystemColors.Control
        Me.VIE_Add_Mark_Strata_btn.Font = New System.Drawing.Font("Microsoft Sans Serif", 16.0!, System.Drawing.FontStyle.Bold)
        Me.VIE_Add_Mark_Strata_btn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.VIE_Add_Mark_Strata_btn.Location = New System.Drawing.Point(6, 115)
        Me.VIE_Add_Mark_Strata_btn.Name = "VIE_Add_Mark_Strata_btn"
        Me.VIE_Add_Mark_Strata_btn.Size = New System.Drawing.Size(272, 36)
        Me.VIE_Add_Mark_Strata_btn.TabIndex = 5196
        Me.VIE_Add_Mark_Strata_btn.TabStop = False
        Me.VIE_Add_Mark_Strata_btn.Text = "Add Mark/Strada (F8)"
        Me.VIE_Add_Mark_Strata_btn.UseVisualStyleBackColor = False
        '
        'VIE_Remove_Mark_Strata_btn
        '
        Me.VIE_Remove_Mark_Strata_btn.BackColor = System.Drawing.SystemColors.Control
        Me.VIE_Remove_Mark_Strata_btn.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.VIE_Remove_Mark_Strata_btn.ForeColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(0, Byte), Integer), CType(CType(170, Byte), Integer))
        Me.VIE_Remove_Mark_Strata_btn.Location = New System.Drawing.Point(684, 118)
        Me.VIE_Remove_Mark_Strata_btn.Name = "VIE_Remove_Mark_Strata_btn"
        Me.VIE_Remove_Mark_Strata_btn.Size = New System.Drawing.Size(310, 30)
        Me.VIE_Remove_Mark_Strata_btn.TabIndex = 5198
        Me.VIE_Remove_Mark_Strata_btn.TabStop = False
        Me.VIE_Remove_Mark_Strata_btn.Text = "Skip-Remove Mark/Strata (shift-F8)"
        Me.VIE_Remove_Mark_Strata_btn.UseVisualStyleBackColor = False
        '
        'Vie_Select_Mark_Strata_combobox
        '
        Me.Vie_Select_Mark_Strata_combobox.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.Suggest
        Me.Vie_Select_Mark_Strata_combobox.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.ListItems
        Me.Vie_Select_Mark_Strata_combobox.BackColor = System.Drawing.Color.Khaki
        Me.Vie_Select_Mark_Strata_combobox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList
        Me.Vie_Select_Mark_Strata_combobox.Font = New System.Drawing.Font("Courier New", 15.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Vie_Select_Mark_Strata_combobox.FormattingEnabled = True
        Me.Vie_Select_Mark_Strata_combobox.Location = New System.Drawing.Point(159, 54)
        Me.Vie_Select_Mark_Strata_combobox.Name = "Vie_Select_Mark_Strata_combobox"
        Me.Vie_Select_Mark_Strata_combobox.Size = New System.Drawing.Size(680, 31)
        Me.Vie_Select_Mark_Strata_combobox.TabIndex = 5190
        Me.Vie_Select_Mark_Strata_combobox.TabStop = False
        Me.Vie_Select_Mark_Strata_combobox.Tag = "field_Vie_Select_Mark_Strata"
        '
        'Vie_Strata_txtbox
        '
        Me.Vie_Strata_txtbox.BackColor = System.Drawing.Color.Khaki
        Me.Vie_Strata_txtbox.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Vie_Strata_txtbox.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Vie_Strata_txtbox.Location = New System.Drawing.Point(859, 55)
        Me.Vie_Strata_txtbox.MaxLength = 32
        Me.Vie_Strata_txtbox.Name = "Vie_Strata_txtbox"
        Me.Vie_Strata_txtbox.Size = New System.Drawing.Size(135, 29)
        Me.Vie_Strata_txtbox.TabIndex = 5191
        Me.Vie_Strata_txtbox.TabStop = False
        Me.Vie_Strata_txtbox.Tag = "field_Vie_Strata"
        '
        'Vie_Strata_label
        '
        Me.Vie_Strata_label.AutoSize = True
        Me.Vie_Strata_label.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Vie_Strata_label.ForeColor = System.Drawing.Color.DarkOrchid
        Me.Vie_Strata_label.Location = New System.Drawing.Point(898, 85)
        Me.Vie_Strata_label.Name = "Vie_Strata_label"
        Me.Vie_Strata_label.Size = New System.Drawing.Size(56, 24)
        Me.Vie_Strata_label.TabIndex = 5192
        Me.Vie_Strata_label.Tag = "field_Vie_Strata"
        Me.Vie_Strata_label.Text = "Strata"
        Me.Vie_Strata_label.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Vie_Select_Mark_Strata_label
        '
        Me.Vie_Select_Mark_Strata_label.AutoSize = True
        Me.Vie_Select_Mark_Strata_label.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Vie_Select_Mark_Strata_label.ForeColor = System.Drawing.Color.DarkOrchid
        Me.Vie_Select_Mark_Strata_label.Location = New System.Drawing.Point(409, 85)
        Me.Vie_Select_Mark_Strata_label.Name = "Vie_Select_Mark_Strata_label"
        Me.Vie_Select_Mark_Strata_label.Size = New System.Drawing.Size(194, 24)
        Me.Vie_Select_Mark_Strata_label.TabIndex = 5195
        Me.Vie_Select_Mark_Strata_label.Tag = "field_Vie_Select_Mark_Strata"
        Me.Vie_Select_Mark_Strata_label.Text = "Select VIE Mark/Strata"
        '
        'Vie_Mark_label
        '
        Me.Vie_Mark_label.AutoSize = True
        Me.Vie_Mark_label.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Vie_Mark_label.ForeColor = System.Drawing.Color.DarkOrchid
        Me.Vie_Mark_label.Location = New System.Drawing.Point(48, 85)
        Me.Vie_Mark_label.Name = "Vie_Mark_label"
        Me.Vie_Mark_label.Size = New System.Drawing.Size(51, 24)
        Me.Vie_Mark_label.TabIndex = 5194
        Me.Vie_Mark_label.Tag = "field_Vie_Mark"
        Me.Vie_Mark_label.Text = "Mark"
        Me.Vie_Mark_label.TextAlign = System.Drawing.ContentAlignment.TopCenter
        '
        'Vie_Mark_txtbox
        '
        Me.Vie_Mark_txtbox.BackColor = System.Drawing.Color.Khaki
        Me.Vie_Mark_txtbox.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Vie_Mark_txtbox.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Vie_Mark_txtbox.Location = New System.Drawing.Point(6, 55)
        Me.Vie_Mark_txtbox.MaxLength = 32
        Me.Vie_Mark_txtbox.Name = "Vie_Mark_txtbox"
        Me.Vie_Mark_txtbox.Size = New System.Drawing.Size(135, 29)
        Me.Vie_Mark_txtbox.TabIndex = 5193
        Me.Vie_Mark_txtbox.TabStop = False
        Me.Vie_Mark_txtbox.Tag = "field_Vie_Mark"
        '
        'tab_review
        '
        Me.tab_review.Location = New System.Drawing.Point(4, 29)
        Me.tab_review.Name = "tab_review"
        Me.tab_review.Padding = New System.Windows.Forms.Padding(3)
        Me.tab_review.Size = New System.Drawing.Size(998, 531)
        Me.tab_review.TabIndex = 1
        Me.tab_review.Text = "Review (F5)"
        Me.tab_review.UseVisualStyleBackColor = True
        '
        'Form_add_VIE
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(1008, 730)
        Me.Controls.Add(Me.main__tabcontrol)
        Me.Name = "Form_add_VIE"
        Me.Text = "Form_add_JCM_MAIN_VIE"
        Me.main__tabcontrol.ResumeLayout(False)
        Me.tab_sample.ResumeLayout(False)
        Me.tab_specimen.ResumeLayout(False)
        Me.tab_vie.ResumeLayout(False)
        Me.VIE_groupbox.ResumeLayout(False)
        Me.SPEC_VIE_groupbox.ResumeLayout(False)
        Me.SPEC_VIE_groupbox.PerformLayout()
        Me.VIE_Required_panel.ResumeLayout(False)
        Me.VIE_Required_panel.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents main__tabcontrol As TabControl
    Friend WithEvents tab_system As TabPage
    Friend WithEvents tab_sample As TabPage
    Friend WithEvents Sample_groupbox As GroupBox
    Friend WithEvents tab_specimen As TabPage
    Friend WithEvents Specimen_groupbox As GroupBox
    Friend WithEvents tab_vie As TabPage
    Friend WithEvents VIE_groupbox As GroupBox
    Friend WithEvents SPEC_VIE_groupbox As GroupBox
    Friend WithEvents VIE_Required_panel As Panel
    Friend WithEvents VIE_Required_OFF_radiobutton As RadioButton
    Friend WithEvents VIE_Required_label As Label
    Friend WithEvents VIE_Required_ON_radiobutton As RadioButton
    Friend WithEvents VIE_Mark_Strata_Auto_label As Label
    Friend WithEvents VIE_Add_Mark_Strata_btn As Button
    Friend WithEvents VIE_Remove_Mark_Strata_btn As Button
    Friend WithEvents Vie_Select_Mark_Strata_combobox As ComboBox
    Friend WithEvents Vie_Strata_txtbox As TextBox
    Friend WithEvents Vie_Strata_label As Label
    Friend WithEvents Vie_Select_Mark_Strata_label As Label
    Friend WithEvents Vie_Mark_label As Label
    Friend WithEvents Vie_Mark_txtbox As TextBox
    Friend WithEvents tab_review As TabPage
End Class
