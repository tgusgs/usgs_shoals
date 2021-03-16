<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form__splash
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
        Me.project_label = New System.Windows.Forms.Label()
        Me.Loading_label = New System.Windows.Forms.Label()
        Me.program_name_label = New System.Windows.Forms.Label()
        Me.project_panel = New System.Windows.Forms.Panel()
        Me.AGFD_EF_btn = New System.Windows.Forms.Button()
        Me.FWS_LCR_btn = New System.Windows.Forms.Button()
        Me.JCM_LCR_btn = New System.Windows.Forms.Button()
        Me.AGFD_HP_btn = New System.Windows.Forms.Button()
        Me.TRGD_btn = New System.Windows.Forms.Button()
        Me.Sys_ProgVersionDTandCompileDir = New System.Windows.Forms.Label()
        Me.Clear_Remembered_Settings_btn = New System.Windows.Forms.Button()
        Me.AGG_HP_btn = New System.Windows.Forms.Button()
        Me.AGG_SN_btn = New System.Windows.Forms.Button()
        Me.JCM_MAIN_btn = New System.Windows.Forms.Button()
        Me.BTELSS_btn = New System.Windows.Forms.Button()
        Me.project_panel.SuspendLayout()
        Me.SuspendLayout()
        '
        'project_label
        '
        Me.project_label.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.project_label.Font = New System.Drawing.Font("Microsoft Sans Serif", 72.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.project_label.ForeColor = System.Drawing.Color.LemonChiffon
        Me.project_label.Location = New System.Drawing.Point(0, 211)
        Me.project_label.Name = "project_label"
        Me.project_label.Size = New System.Drawing.Size(656, 148)
        Me.project_label.TabIndex = 5
        Me.project_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.project_label.Visible = False
        '
        'Loading_label
        '
        Me.Loading_label.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Loading_label.Font = New System.Drawing.Font("Microsoft Sans Serif", 24.0!, System.Drawing.FontStyle.Bold)
        Me.Loading_label.ForeColor = System.Drawing.Color.LightSteelBlue
        Me.Loading_label.Location = New System.Drawing.Point(0, 162)
        Me.Loading_label.Name = "Loading_label"
        Me.Loading_label.Size = New System.Drawing.Size(656, 42)
        Me.Loading_label.TabIndex = 4
        Me.Loading_label.Text = "Loading ..."
        Me.Loading_label.TextAlign = System.Drawing.ContentAlignment.MiddleLeft
        Me.Loading_label.Visible = False
        '
        'program_name_label
        '
        Me.program_name_label.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.program_name_label.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.program_name_label.Font = New System.Drawing.Font("Microsoft Sans Serif", 48.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.program_name_label.ForeColor = System.Drawing.Color.LightSteelBlue
        Me.program_name_label.Location = New System.Drawing.Point(-1, 2)
        Me.program_name_label.Name = "program_name_label"
        Me.program_name_label.Size = New System.Drawing.Size(656, 73)
        Me.program_name_label.TabIndex = 3
        Me.program_name_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'project_panel
        '
        Me.project_panel.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.project_panel.BackColor = System.Drawing.Color.SteelBlue
        Me.project_panel.Controls.Add(Me.BTELSS_btn)
        Me.project_panel.Controls.Add(Me.AGFD_EF_btn)
        Me.project_panel.Controls.Add(Me.FWS_LCR_btn)
        Me.project_panel.Controls.Add(Me.JCM_LCR_btn)
        Me.project_panel.Controls.Add(Me.AGFD_HP_btn)
        Me.project_panel.Controls.Add(Me.TRGD_btn)
        Me.project_panel.Controls.Add(Me.Sys_ProgVersionDTandCompileDir)
        Me.project_panel.Controls.Add(Me.Clear_Remembered_Settings_btn)
        Me.project_panel.Controls.Add(Me.AGG_HP_btn)
        Me.project_panel.Controls.Add(Me.AGG_SN_btn)
        Me.project_panel.Controls.Add(Me.JCM_MAIN_btn)
        Me.project_panel.Location = New System.Drawing.Point(-1, 91)
        Me.project_panel.Name = "project_panel"
        Me.project_panel.Size = New System.Drawing.Size(657, 343)
        Me.project_panel.TabIndex = 6
        Me.project_panel.Visible = False
        '
        'AGFD_EF_btn
        '
        Me.AGFD_EF_btn.BackColor = System.Drawing.SystemColors.Control
        Me.AGFD_EF_btn.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AGFD_EF_btn.Location = New System.Drawing.Point(234, 12)
        Me.AGFD_EF_btn.Name = "AGFD_EF_btn"
        Me.AGFD_EF_btn.Size = New System.Drawing.Size(188, 55)
        Me.AGFD_EF_btn.TabIndex = 9
        Me.AGFD_EF_btn.Text = "AGFD_EF"
        Me.AGFD_EF_btn.UseVisualStyleBackColor = False
        '
        'FWS_LCR_btn
        '
        Me.FWS_LCR_btn.BackColor = System.Drawing.SystemColors.Control
        Me.FWS_LCR_btn.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.FWS_LCR_btn.Location = New System.Drawing.Point(457, 12)
        Me.FWS_LCR_btn.Name = "FWS_LCR_btn"
        Me.FWS_LCR_btn.Size = New System.Drawing.Size(188, 55)
        Me.FWS_LCR_btn.TabIndex = 8
        Me.FWS_LCR_btn.Text = "FWS_LCR"
        Me.FWS_LCR_btn.UseVisualStyleBackColor = False
        '
        'JCM_LCR_btn
        '
        Me.JCM_LCR_btn.BackColor = System.Drawing.SystemColors.Control
        Me.JCM_LCR_btn.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.JCM_LCR_btn.Location = New System.Drawing.Point(13, 12)
        Me.JCM_LCR_btn.Name = "JCM_LCR_btn"
        Me.JCM_LCR_btn.Size = New System.Drawing.Size(188, 55)
        Me.JCM_LCR_btn.TabIndex = 7
        Me.JCM_LCR_btn.Text = "JCM_LCR"
        Me.JCM_LCR_btn.UseVisualStyleBackColor = False
        '
        'AGFD_HP_btn
        '
        Me.AGFD_HP_btn.BackColor = System.Drawing.SystemColors.Control
        Me.AGFD_HP_btn.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AGFD_HP_btn.Location = New System.Drawing.Point(234, 93)
        Me.AGFD_HP_btn.Name = "AGFD_HP_btn"
        Me.AGFD_HP_btn.Size = New System.Drawing.Size(188, 55)
        Me.AGFD_HP_btn.TabIndex = 6
        Me.AGFD_HP_btn.Text = "AGFD_HP"
        Me.AGFD_HP_btn.UseVisualStyleBackColor = False
        '
        'TRGD_btn
        '
        Me.TRGD_btn.BackColor = System.Drawing.SystemColors.Control
        Me.TRGD_btn.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.TRGD_btn.Location = New System.Drawing.Point(13, 93)
        Me.TRGD_btn.Name = "TRGD_btn"
        Me.TRGD_btn.Size = New System.Drawing.Size(188, 55)
        Me.TRGD_btn.TabIndex = 5
        Me.TRGD_btn.Text = "TRGD"
        Me.TRGD_btn.UseVisualStyleBackColor = False
        '
        'Sys_ProgVersionDTandCompileDir
        '
        Me.Sys_ProgVersionDTandCompileDir.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Sys_ProgVersionDTandCompileDir.BackColor = System.Drawing.Color.LightBlue
        Me.Sys_ProgVersionDTandCompileDir.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Sys_ProgVersionDTandCompileDir.Location = New System.Drawing.Point(0, 323)
        Me.Sys_ProgVersionDTandCompileDir.Name = "Sys_ProgVersionDTandCompileDir"
        Me.Sys_ProgVersionDTandCompileDir.Size = New System.Drawing.Size(656, 18)
        Me.Sys_ProgVersionDTandCompileDir.TabIndex = 4
        Me.Sys_ProgVersionDTandCompileDir.Text = "..."
        Me.Sys_ProgVersionDTandCompileDir.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Clear_Remembered_Settings_btn
        '
        Me.Clear_Remembered_Settings_btn.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Clear_Remembered_Settings_btn.BackColor = System.Drawing.Color.LightGray
        Me.Clear_Remembered_Settings_btn.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!)
        Me.Clear_Remembered_Settings_btn.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Clear_Remembered_Settings_btn.Location = New System.Drawing.Point(4, 289)
        Me.Clear_Remembered_Settings_btn.Name = "Clear_Remembered_Settings_btn"
        Me.Clear_Remembered_Settings_btn.Size = New System.Drawing.Size(651, 26)
        Me.Clear_Remembered_Settings_btn.TabIndex = 3
        Me.Clear_Remembered_Settings_btn.Text = "Clear Remembered Settings"
        Me.Clear_Remembered_Settings_btn.UseVisualStyleBackColor = False
        '
        'AGG_HP_btn
        '
        Me.AGG_HP_btn.BackColor = System.Drawing.SystemColors.Control
        Me.AGG_HP_btn.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AGG_HP_btn.Location = New System.Drawing.Point(457, 93)
        Me.AGG_HP_btn.Name = "AGG_HP_btn"
        Me.AGG_HP_btn.Size = New System.Drawing.Size(188, 55)
        Me.AGG_HP_btn.TabIndex = 2
        Me.AGG_HP_btn.Text = "AGG_HP"
        Me.AGG_HP_btn.UseVisualStyleBackColor = False
        '
        'AGG_SN_btn
        '
        Me.AGG_SN_btn.BackColor = System.Drawing.SystemColors.Control
        Me.AGG_SN_btn.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.AGG_SN_btn.Location = New System.Drawing.Point(457, 175)
        Me.AGG_SN_btn.Name = "AGG_SN_btn"
        Me.AGG_SN_btn.Size = New System.Drawing.Size(188, 55)
        Me.AGG_SN_btn.TabIndex = 1
        Me.AGG_SN_btn.Text = "AGG_SN"
        Me.AGG_SN_btn.UseVisualStyleBackColor = False
        '
        'JCM_MAIN_btn
        '
        Me.JCM_MAIN_btn.BackColor = System.Drawing.SystemColors.Control
        Me.JCM_MAIN_btn.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.JCM_MAIN_btn.Location = New System.Drawing.Point(13, 175)
        Me.JCM_MAIN_btn.Name = "JCM_MAIN_btn"
        Me.JCM_MAIN_btn.Size = New System.Drawing.Size(188, 55)
        Me.JCM_MAIN_btn.TabIndex = 0
        Me.JCM_MAIN_btn.Text = "JCM_MAIN"
        Me.JCM_MAIN_btn.UseVisualStyleBackColor = False
        '
        'BTELSS_btn
        '
        Me.BTELSS_btn.BackColor = System.Drawing.SystemColors.Control
        Me.BTELSS_btn.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.BTELSS_btn.Location = New System.Drawing.Point(234, 175)
        Me.BTELSS_btn.Name = "BTELSS_btn"
        Me.BTELSS_btn.Size = New System.Drawing.Size(188, 55)
        Me.BTELSS_btn.TabIndex = 10
        Me.BTELSS_btn.Text = "BTELSS"
        Me.BTELSS_btn.UseVisualStyleBackColor = False
        '
        'Form__splash
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.DarkOrchid
        Me.ClientSize = New System.Drawing.Size(656, 433)
        Me.Controls.Add(Me.project_panel)
        Me.Controls.Add(Me.project_label)
        Me.Controls.Add(Me.Loading_label)
        Me.Controls.Add(Me.program_name_label)
        Me.Name = "Form__splash"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Shoals Select Project"
        Me.project_panel.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents project_label As Label
    Friend WithEvents Loading_label As Label
    Friend WithEvents program_name_label As Label
    Friend WithEvents project_panel As Panel
    Friend WithEvents Clear_Remembered_Settings_btn As Button
    Friend WithEvents AGG_HP_btn As Button
    Friend WithEvents AGG_SN_btn As Button
    Friend WithEvents JCM_MAIN_btn As Button
    Friend WithEvents Sys_ProgVersionDTandCompileDir As Label
    Friend WithEvents TRGD_btn As Button
    Friend WithEvents AGFD_HP_btn As Button
    Friend WithEvents JCM_LCR_btn As Button
    Friend WithEvents FWS_LCR_btn As Button
    Friend WithEvents AGFD_EF_btn As Button
    Friend WithEvents BTELSS_btn As Button
End Class
