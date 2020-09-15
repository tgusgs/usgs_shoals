<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form_01_Backup_Data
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
        Me.Backup_Data_Input_Files_ListBox = New System.Windows.Forms.ListBox()
        Me.Backup_Data_InputFiles_label = New System.Windows.Forms.Label()
        Me.Backup_Done_label = New System.Windows.Forms.Label()
        Me.Backup_Data_button = New System.Windows.Forms.Button()
        Me.Backup_Data_Narrative_label = New System.Windows.Forms.Label()
        Me.Backup_Data_progressBar = New System.Windows.Forms.ProgressBar()
        Me.Backup_Data_Output_Files_ListBox = New System.Windows.Forms.ListBox()
        Me.Backup_Data_OutputFiles_label = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Backup_Data_Input_Files_ListBox
        '
        Me.Backup_Data_Input_Files_ListBox.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Backup_Data_Input_Files_ListBox.BackColor = System.Drawing.Color.LightGreen
        Me.Backup_Data_Input_Files_ListBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Backup_Data_Input_Files_ListBox.FormattingEnabled = True
        Me.Backup_Data_Input_Files_ListBox.ItemHeight = 24
        Me.Backup_Data_Input_Files_ListBox.Location = New System.Drawing.Point(-3, 185)
        Me.Backup_Data_Input_Files_ListBox.Name = "Backup_Data_Input_Files_ListBox"
        Me.Backup_Data_Input_Files_ListBox.Size = New System.Drawing.Size(802, 148)
        Me.Backup_Data_Input_Files_ListBox.TabIndex = 0
        '
        'Backup_Data_InputFiles_label
        '
        Me.Backup_Data_InputFiles_label.AutoSize = True
        Me.Backup_Data_InputFiles_label.BackColor = System.Drawing.Color.LightGreen
        Me.Backup_Data_InputFiles_label.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Backup_Data_InputFiles_label.Location = New System.Drawing.Point(314, 160)
        Me.Backup_Data_InputFiles_label.Name = "Backup_Data_InputFiles_label"
        Me.Backup_Data_InputFiles_label.Size = New System.Drawing.Size(197, 24)
        Me.Backup_Data_InputFiles_label.TabIndex = 1
        Me.Backup_Data_InputFiles_label.Text = "dasa Data Folder Files"
        '
        'Backup_Done_label
        '
        Me.Backup_Done_label.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.Backup_Done_label.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Backup_Done_label.Location = New System.Drawing.Point(314, 550)
        Me.Backup_Done_label.Name = "Backup_Done_label"
        Me.Backup_Done_label.Size = New System.Drawing.Size(163, 62)
        Me.Backup_Done_label.TabIndex = 188
        Me.Backup_Done_label.Text = "Done"
        Me.Backup_Done_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Backup_Done_label.Visible = False
        '
        'Backup_Data_button
        '
        Me.Backup_Data_button.Anchor = System.Windows.Forms.AnchorStyles.Bottom
        Me.Backup_Data_button.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Backup_Data_button.Location = New System.Drawing.Point(338, 554)
        Me.Backup_Data_button.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Backup_Data_button.Name = "Backup_Data_button"
        Me.Backup_Data_button.Size = New System.Drawing.Size(121, 52)
        Me.Backup_Data_button.TabIndex = 190
        Me.Backup_Data_button.Text = "Backup Data Files"
        Me.Backup_Data_button.UseVisualStyleBackColor = True
        '
        'Backup_Data_Narrative_label
        '
        Me.Backup_Data_Narrative_label.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Backup_Data_Narrative_label.BackColor = System.Drawing.Color.Gainsboro
        Me.Backup_Data_Narrative_label.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Backup_Data_Narrative_label.Location = New System.Drawing.Point(11, 9)
        Me.Backup_Data_Narrative_label.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Backup_Data_Narrative_label.Name = "Backup_Data_Narrative_label"
        Me.Backup_Data_Narrative_label.Size = New System.Drawing.Size(774, 140)
        Me.Backup_Data_Narrative_label.TabIndex = 191
        Me.Backup_Data_Narrative_label.Text = "Backup Data Files" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Input: dasa Data folder files on each drive" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Output: Any d" &
    "rive with 'dasaback' directory at root   (example:  D:\dasaback)"
        Me.Backup_Data_Narrative_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Backup_Data_progressBar
        '
        Me.Backup_Data_progressBar.Anchor = CType(((System.Windows.Forms.AnchorStyles.Bottom Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Backup_Data_progressBar.ForeColor = System.Drawing.Color.Gold
        Me.Backup_Data_progressBar.Location = New System.Drawing.Point(-3, 521)
        Me.Backup_Data_progressBar.Name = "Backup_Data_progressBar"
        Me.Backup_Data_progressBar.Size = New System.Drawing.Size(802, 27)
        Me.Backup_Data_progressBar.TabIndex = 192
        Me.Backup_Data_progressBar.Visible = False
        '
        'Backup_Data_Output_Files_ListBox
        '
        Me.Backup_Data_Output_Files_ListBox.Anchor = CType(((System.Windows.Forms.AnchorStyles.Top Or System.Windows.Forms.AnchorStyles.Left) _
            Or System.Windows.Forms.AnchorStyles.Right), System.Windows.Forms.AnchorStyles)
        Me.Backup_Data_Output_Files_ListBox.BackColor = System.Drawing.Color.Cyan
        Me.Backup_Data_Output_Files_ListBox.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Backup_Data_Output_Files_ListBox.FormattingEnabled = True
        Me.Backup_Data_Output_Files_ListBox.ItemHeight = 24
        Me.Backup_Data_Output_Files_ListBox.Location = New System.Drawing.Point(-3, 367)
        Me.Backup_Data_Output_Files_ListBox.Name = "Backup_Data_Output_Files_ListBox"
        Me.Backup_Data_Output_Files_ListBox.Size = New System.Drawing.Size(802, 148)
        Me.Backup_Data_Output_Files_ListBox.TabIndex = 193
        '
        'Backup_Data_OutputFiles_label
        '
        Me.Backup_Data_OutputFiles_label.AutoSize = True
        Me.Backup_Data_OutputFiles_label.BackColor = System.Drawing.Color.Cyan
        Me.Backup_Data_OutputFiles_label.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Backup_Data_OutputFiles_label.Location = New System.Drawing.Point(308, 342)
        Me.Backup_Data_OutputFiles_label.Name = "Backup_Data_OutputFiles_label"
        Me.Backup_Data_OutputFiles_label.Size = New System.Drawing.Size(212, 24)
        Me.Backup_Data_OutputFiles_label.TabIndex = 194
        Me.Backup_Data_OutputFiles_label.Text = "Backup Directories/Files"
        '
        'Form_01_Backup_Data
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(800, 617)
        Me.Controls.Add(Me.Backup_Data_OutputFiles_label)
        Me.Controls.Add(Me.Backup_Data_Output_Files_ListBox)
        Me.Controls.Add(Me.Backup_Done_label)
        Me.Controls.Add(Me.Backup_Data_Narrative_label)
        Me.Controls.Add(Me.Backup_Data_button)
        Me.Controls.Add(Me.Backup_Data_InputFiles_label)
        Me.Controls.Add(Me.Backup_Data_Input_Files_ListBox)
        Me.Controls.Add(Me.Backup_Data_progressBar)
        Me.Name = "Form_01_Backup_Data"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Backup Data Files"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Backup_Data_Input_Files_ListBox As ListBox
    Friend WithEvents Backup_Data_InputFiles_label As Label
    Friend WithEvents Backup_Done_label As Label
    Friend WithEvents Backup_Data_button As Button
    Friend WithEvents Backup_Data_Narrative_label As Label
    Friend WithEvents Backup_Data_progressBar As ProgressBar
    Friend WithEvents Backup_Data_Output_Files_ListBox As ListBox
    Friend WithEvents Backup_Data_OutputFiles_label As Label
End Class
