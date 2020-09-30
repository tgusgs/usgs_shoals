<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form_03_Snychronize_Data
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
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Synchronize_Data_button = New System.Windows.Forms.Button()
        Me.Synchronize_Data_Narrative_label = New System.Windows.Forms.Label()
        Me.Synchronize_Data_progressBar = New System.Windows.Forms.ProgressBar()
        Me.Synchronize_Done_label = New System.Windows.Forms.Label()
        Me.Synchronize_dataGridView = New System.Windows.Forms.DataGridView()
        Me.Drive = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Records_Added = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Failed_Writes = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.count_label = New System.Windows.Forms.Label()
        CType(Me.Synchronize_dataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Synchronize_Data_button
        '
        Me.Synchronize_Data_button.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Synchronize_Data_button.Location = New System.Drawing.Point(214, 369)
        Me.Synchronize_Data_button.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Synchronize_Data_button.Name = "Synchronize_Data_button"
        Me.Synchronize_Data_button.Size = New System.Drawing.Size(121, 52)
        Me.Synchronize_Data_button.TabIndex = 0
        Me.Synchronize_Data_button.Text = "Synchronize Data Files"
        Me.Synchronize_Data_button.UseVisualStyleBackColor = True
        '
        'Synchronize_Data_Narrative_label
        '
        Me.Synchronize_Data_Narrative_label.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Synchronize_Data_Narrative_label.BackColor = System.Drawing.Color.LightYellow
        Me.Synchronize_Data_Narrative_label.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Synchronize_Data_Narrative_label.Location = New System.Drawing.Point(19, 6)
        Me.Synchronize_Data_Narrative_label.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Synchronize_Data_Narrative_label.Name = "Synchronize_Data_Narrative_label"
        Me.Synchronize_Data_Narrative_label.Size = New System.Drawing.Size(510, 140)
        Me.Synchronize_Data_Narrative_label.TabIndex = 1
        Me.Synchronize_Data_Narrative_label.Text = "Synchronize Data Files" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Creates a Union of all data on each drive" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "All files " &
    "checked for missing records"
        Me.Synchronize_Data_Narrative_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Synchronize_Data_progressBar
        '
        Me.Synchronize_Data_progressBar.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Synchronize_Data_progressBar.ForeColor = System.Drawing.Color.Gold
        Me.Synchronize_Data_progressBar.Location = New System.Drawing.Point(19, 432)
        Me.Synchronize_Data_progressBar.Name = "Synchronize_Data_progressBar"
        Me.Synchronize_Data_progressBar.Size = New System.Drawing.Size(510, 23)
        Me.Synchronize_Data_progressBar.TabIndex = 2
        Me.Synchronize_Data_progressBar.Visible = False
        '
        'Synchronize_Done_label
        '
        Me.Synchronize_Done_label.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Synchronize_Done_label.Location = New System.Drawing.Point(193, 366)
        Me.Synchronize_Done_label.Name = "Synchronize_Done_label"
        Me.Synchronize_Done_label.Size = New System.Drawing.Size(163, 59)
        Me.Synchronize_Done_label.TabIndex = 4
        Me.Synchronize_Done_label.Text = "Done"
        Me.Synchronize_Done_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Synchronize_Done_label.Visible = False
        '
        'Synchronize_dataGridView
        '
        Me.Synchronize_dataGridView.AllowUserToAddRows = False
        Me.Synchronize_dataGridView.AllowUserToDeleteRows = False
        Me.Synchronize_dataGridView.Anchor = CType((System.Windows.Forms.AnchorStyles.Left Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Synchronize_dataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.Synchronize_dataGridView.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.Synchronize_dataGridView.BackgroundColor = System.Drawing.Color.PaleGreen
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.PaleGreen
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Synchronize_dataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.Synchronize_dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Synchronize_dataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Drive, Me.Records_Added, Me.Failed_Writes})
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.PaleGreen
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.Synchronize_dataGridView.DefaultCellStyle = DataGridViewCellStyle3
        Me.Synchronize_dataGridView.Location = New System.Drawing.Point(11, 157)
        Me.Synchronize_dataGridView.Name = "Synchronize_dataGridView"
        Me.Synchronize_dataGridView.ReadOnly = True
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.PaleGreen
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Synchronize_dataGridView.RowHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.Synchronize_dataGridView.Size = New System.Drawing.Size(525, 198)
        Me.Synchronize_dataGridView.TabIndex = 184
        Me.Synchronize_dataGridView.Visible = False
        '
        'Drive
        '
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.PaleGreen
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Drive.DefaultCellStyle = DataGridViewCellStyle2
        Me.Drive.HeaderText = "Drive"
        Me.Drive.Name = "Drive"
        Me.Drive.ReadOnly = True
        Me.Drive.Width = 70
        '
        'Records_Added
        '
        Me.Records_Added.HeaderText = "Records_Added"
        Me.Records_Added.Name = "Records_Added"
        Me.Records_Added.ReadOnly = True
        Me.Records_Added.Width = 150
        '
        'Failed_Writes
        '
        Me.Failed_Writes.HeaderText = "Failed_Writes"
        Me.Failed_Writes.Name = "Failed_Writes"
        Me.Failed_Writes.ReadOnly = True
        Me.Failed_Writes.Width = 131
        '
        'count_label
        '
        Me.count_label.AutoSize = True
        Me.count_label.Location = New System.Drawing.Point(7, 386)
        Me.count_label.Name = "count_label"
        Me.count_label.Size = New System.Drawing.Size(21, 20)
        Me.count_label.TabIndex = 185
        Me.count_label.Text = "..."
        '
        'Form_03_Snychronize_Data
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(548, 460)
        Me.Controls.Add(Me.count_label)
        Me.Controls.Add(Me.Synchronize_dataGridView)
        Me.Controls.Add(Me.Synchronize_Done_label)
        Me.Controls.Add(Me.Synchronize_Data_progressBar)
        Me.Controls.Add(Me.Synchronize_Data_Narrative_label)
        Me.Controls.Add(Me.Synchronize_Data_button)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "Form_03_Snychronize_Data"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Synchronize Data Files"
        Me.TopMost = True
        CType(Me.Synchronize_dataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Synchronize_Data_button As System.Windows.Forms.Button
    Friend WithEvents Synchronize_Data_Narrative_label As System.Windows.Forms.Label
    Friend WithEvents Synchronize_Data_progressBar As System.Windows.Forms.ProgressBar
    Friend WithEvents Synchronize_Done_label As System.Windows.Forms.Label
    Friend WithEvents Synchronize_dataGridView As System.Windows.Forms.DataGridView
    Friend WithEvents Drive As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Records_Added As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents Failed_Writes As System.Windows.Forms.DataGridViewTextBoxColumn
    Friend WithEvents count_label As Label
End Class
