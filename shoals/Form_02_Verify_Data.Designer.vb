<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Form_02_Verify_Data
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim DataGridViewCellStyle1 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle3 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle4 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Dim DataGridViewCellStyle2 As System.Windows.Forms.DataGridViewCellStyle = New System.Windows.Forms.DataGridViewCellStyle()
        Me.Verify_dataGridView = New System.Windows.Forms.DataGridView()
        Me.Drive = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Lines_Total = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Problem_Data_Row = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Num_Headers = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Problem_Header = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Requires_Manual_Correction = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.First_Err_Line_Num = New System.Windows.Forms.DataGridViewTextBoxColumn()
        Me.Verify_Done_label = New System.Windows.Forms.Label()
        Me.Verify_Data_progressBar = New System.Windows.Forms.ProgressBar()
        Me.Verify_Data_Narrative_label = New System.Windows.Forms.Label()
        Me.Verify_Data_button = New System.Windows.Forms.Button()
        CType(Me.Verify_dataGridView, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'Verify_dataGridView
        '
        Me.Verify_dataGridView.AllowUserToAddRows = False
        Me.Verify_dataGridView.AllowUserToDeleteRows = False
        Me.Verify_dataGridView.Anchor = CType((((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Bottom) _
            Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Verify_dataGridView.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.AllCells
        Me.Verify_dataGridView.AutoSizeRowsMode = System.Windows.Forms.DataGridViewAutoSizeRowsMode.AllCells
        Me.Verify_dataGridView.BackgroundColor = System.Drawing.Color.PaleGreen
        DataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle1.BackColor = System.Drawing.Color.PaleGreen
        DataGridViewCellStyle1.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Verify_dataGridView.ColumnHeadersDefaultCellStyle = DataGridViewCellStyle1
        Me.Verify_dataGridView.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize
        Me.Verify_dataGridView.Columns.AddRange(New System.Windows.Forms.DataGridViewColumn() {Me.Drive, Me.Lines_Total, Me.Problem_Data_Row, Me.Num_Headers, Me.Problem_Header, Me.Requires_Manual_Correction, Me.First_Err_Line_Num})
        DataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle3.BackColor = System.Drawing.Color.PaleGreen
        DataGridViewCellStyle3.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle3.ForeColor = System.Drawing.SystemColors.ControlText
        DataGridViewCellStyle3.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle3.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.[False]
        Me.Verify_dataGridView.DefaultCellStyle = DataGridViewCellStyle3
        Me.Verify_dataGridView.Location = New System.Drawing.Point(11, 157)
        Me.Verify_dataGridView.Name = "Verify_dataGridView"
        Me.Verify_dataGridView.ReadOnly = True
        DataGridViewCellStyle4.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft
        DataGridViewCellStyle4.BackColor = System.Drawing.Color.PaleGreen
        DataGridViewCellStyle4.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle4.ForeColor = System.Drawing.SystemColors.WindowText
        DataGridViewCellStyle4.SelectionBackColor = System.Drawing.SystemColors.Highlight
        DataGridViewCellStyle4.SelectionForeColor = System.Drawing.SystemColors.HighlightText
        DataGridViewCellStyle4.WrapMode = System.Windows.Forms.DataGridViewTriState.[True]
        Me.Verify_dataGridView.RowHeadersDefaultCellStyle = DataGridViewCellStyle4
        Me.Verify_dataGridView.Size = New System.Drawing.Size(728, 338)
        Me.Verify_dataGridView.TabIndex = 188
        Me.Verify_dataGridView.Visible = False
        '
        'Drive
        '
        Me.Drive.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        DataGridViewCellStyle2.BackColor = System.Drawing.Color.PaleGreen
        DataGridViewCellStyle2.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        DataGridViewCellStyle2.ForeColor = System.Drawing.SystemColors.ControlText
        Me.Drive.DefaultCellStyle = DataGridViewCellStyle2
        Me.Drive.HeaderText = "Drive"
        Me.Drive.Name = "Drive"
        Me.Drive.ReadOnly = True
        Me.Drive.Width = 60
        '
        'Lines_Total
        '
        Me.Lines_Total.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.Lines_Total.HeaderText = "Total Lines"
        Me.Lines_Total.Name = "Lines_Total"
        Me.Lines_Total.ReadOnly = True
        Me.Lines_Total.Width = 90
        '
        'Problem_Data_Row
        '
        Me.Problem_Data_Row.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.Problem_Data_Row.HeaderText = "Total Errors"
        Me.Problem_Data_Row.Name = "Problem_Data_Row"
        Me.Problem_Data_Row.ReadOnly = True
        Me.Problem_Data_Row.Width = 90
        '
        'Num_Headers
        '
        Me.Num_Headers.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.Num_Headers.HeaderText = "Num Headers"
        Me.Num_Headers.Name = "Num_Headers"
        Me.Num_Headers.ReadOnly = True
        Me.Num_Headers.Width = 90
        '
        'Problem_Header
        '
        Me.Problem_Header.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.Problem_Header.HeaderText = "Header Problems"
        Me.Problem_Header.Name = "Problem_Header"
        Me.Problem_Header.ReadOnly = True
        '
        'Requires_Manual_Correction
        '
        Me.Requires_Manual_Correction.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.Requires_Manual_Correction.HeaderText = "Requires Manual Correction"
        Me.Requires_Manual_Correction.Name = "Requires_Manual_Correction"
        Me.Requires_Manual_Correction.ReadOnly = True
        Me.Requires_Manual_Correction.Width = 160
        '
        'First_Err_Line_Num
        '
        Me.First_Err_Line_Num.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.None
        Me.First_Err_Line_Num.HeaderText = "Line Number"
        Me.First_Err_Line_Num.Name = "First_Err_Line_Num"
        Me.First_Err_Line_Num.ReadOnly = True
        Me.First_Err_Line_Num.Width = 93
        '
        'Verify_Done_label
        '
        Me.Verify_Done_label.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.Verify_Done_label.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Verify_Done_label.Location = New System.Drawing.Point(294, 505)
        Me.Verify_Done_label.Name = "Verify_Done_label"
        Me.Verify_Done_label.Size = New System.Drawing.Size(163, 59)
        Me.Verify_Done_label.TabIndex = 187
        Me.Verify_Done_label.Text = "Done"
        Me.Verify_Done_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Verify_Done_label.Visible = False
        '
        'Verify_Data_progressBar
        '
        Me.Verify_Data_progressBar.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Verify_Data_progressBar.ForeColor = System.Drawing.Color.Gold
        Me.Verify_Data_progressBar.Location = New System.Drawing.Point(19, 572)
        Me.Verify_Data_progressBar.Name = "Verify_Data_progressBar"
        Me.Verify_Data_progressBar.Size = New System.Drawing.Size(713, 23)
        Me.Verify_Data_progressBar.TabIndex = 186
        Me.Verify_Data_progressBar.Visible = False
        '
        'Verify_Data_Narrative_label
        '
        Me.Verify_Data_Narrative_label.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Verify_Data_Narrative_label.BackColor = System.Drawing.Color.LightYellow
        Me.Verify_Data_Narrative_label.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Verify_Data_Narrative_label.Location = New System.Drawing.Point(19, 6)
        Me.Verify_Data_Narrative_label.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Verify_Data_Narrative_label.Name = "Verify_Data_Narrative_label"
        Me.Verify_Data_Narrative_label.Size = New System.Drawing.Size(713, 140)
        Me.Verify_Data_Narrative_label.TabIndex = 185
        Me.Verify_Data_Narrative_label.Text = "Verify Data Files" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Checks data files on each drive" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "All files checked for Hea" &
    "der and Data Row issues"
        Me.Verify_Data_Narrative_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Verify_Data_button
        '
        Me.Verify_Data_button.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.Verify_Data_button.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Verify_Data_button.Location = New System.Drawing.Point(315, 509)
        Me.Verify_Data_button.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Verify_Data_button.Name = "Verify_Data_button"
        Me.Verify_Data_button.Size = New System.Drawing.Size(121, 52)
        Me.Verify_Data_button.TabIndex = 189
        Me.Verify_Data_button.Text = "Verify Data Files"
        Me.Verify_Data_button.UseVisualStyleBackColor = True
        '
        'Form_02_Verify_Data
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(751, 600)
        Me.Controls.Add(Me.Verify_dataGridView)
        Me.Controls.Add(Me.Verify_Data_progressBar)
        Me.Controls.Add(Me.Verify_Data_Narrative_label)
        Me.Controls.Add(Me.Verify_Done_label)
        Me.Controls.Add(Me.Verify_Data_button)
        Me.Name = "Form_02_Verify_Data"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Verify Data Files"
        Me.TopMost = True
        CType(Me.Verify_dataGridView, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Verify_dataGridView As DataGridView
    Friend WithEvents Verify_Done_label As Label
    Friend WithEvents Verify_Data_progressBar As ProgressBar
    Friend WithEvents Verify_Data_Narrative_label As Label
    Friend WithEvents Verify_Data_button As Button
    Friend WithEvents Drive As DataGridViewTextBoxColumn
    Friend WithEvents Lines_Total As DataGridViewTextBoxColumn
    Friend WithEvents Problem_Data_Row As DataGridViewTextBoxColumn
    Friend WithEvents Num_Headers As DataGridViewTextBoxColumn
    Friend WithEvents Problem_Header As DataGridViewTextBoxColumn
    Friend WithEvents Requires_Manual_Correction As DataGridViewTextBoxColumn
    Friend WithEvents First_Err_Line_Num As DataGridViewTextBoxColumn
End Class
