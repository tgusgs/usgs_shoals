<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form_04_Export_Data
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
        Me.Export_Data_To_Selected_File_button = New System.Windows.Forms.Button()
        Me.Export_Data_Narrative_label = New System.Windows.Forms.Label()
        Me.Export_Data_progressBar = New System.Windows.Forms.ProgressBar()
        Me.Export_Data_Ouput_PathLabel = New System.Windows.Forms.Label()
        Me.Done_label = New System.Windows.Forms.Label()
        Me.SuspendLayout()
        '
        'Export_Data_To_Selected_File_button
        '
        Me.Export_Data_To_Selected_File_button.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Export_Data_To_Selected_File_button.Location = New System.Drawing.Point(112, 347)
        Me.Export_Data_To_Selected_File_button.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Export_Data_To_Selected_File_button.Name = "Export_Data_To_Selected_File_button"
        Me.Export_Data_To_Selected_File_button.Size = New System.Drawing.Size(177, 74)
        Me.Export_Data_To_Selected_File_button.TabIndex = 0
        Me.Export_Data_To_Selected_File_button.Text = "Export Data"
        Me.Export_Data_To_Selected_File_button.UseVisualStyleBackColor = True
        '
        'Export_Data_Narrative_label
        '
        Me.Export_Data_Narrative_label.BackColor = System.Drawing.Color.LightYellow
        Me.Export_Data_Narrative_label.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Export_Data_Narrative_label.Location = New System.Drawing.Point(19, 6)
        Me.Export_Data_Narrative_label.Margin = New System.Windows.Forms.Padding(4, 0, 4, 0)
        Me.Export_Data_Narrative_label.Name = "Export_Data_Narrative_label"
        Me.Export_Data_Narrative_label.Size = New System.Drawing.Size(379, 140)
        Me.Export_Data_Narrative_label.TabIndex = 1
        Me.Export_Data_Narrative_label.Text = "Export Data" & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Creates Tab Separated Values file." & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & Global.Microsoft.VisualBasic.ChrW(13) & Global.Microsoft.VisualBasic.ChrW(10) & "Filters 'Deleted' and 'Nixed" &
    "' records"
        Me.Export_Data_Narrative_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        '
        'Export_Data_progressBar
        '
        Me.Export_Data_progressBar.ForeColor = System.Drawing.Color.Gold
        Me.Export_Data_progressBar.Location = New System.Drawing.Point(14, 432)
        Me.Export_Data_progressBar.Name = "Export_Data_progressBar"
        Me.Export_Data_progressBar.Size = New System.Drawing.Size(379, 23)
        Me.Export_Data_progressBar.TabIndex = 2
        Me.Export_Data_progressBar.Visible = False
        '
        'Export_Data_Ouput_PathLabel
        '
        Me.Export_Data_Ouput_PathLabel.AutoSize = True
        Me.Export_Data_Ouput_PathLabel.Location = New System.Drawing.Point(10, 197)
        Me.Export_Data_Ouput_PathLabel.Name = "Export_Data_Ouput_PathLabel"
        Me.Export_Data_Ouput_PathLabel.Size = New System.Drawing.Size(13, 20)
        Me.Export_Data_Ouput_PathLabel.TabIndex = 3
        Me.Export_Data_Ouput_PathLabel.Text = "."
        '
        'Done_label
        '
        Me.Done_label.Font = New System.Drawing.Font("Microsoft Sans Serif", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Done_label.Location = New System.Drawing.Point(112, 346)
        Me.Done_label.Name = "Done_label"
        Me.Done_label.Size = New System.Drawing.Size(177, 74)
        Me.Done_label.TabIndex = 4
        Me.Done_label.Text = "Done"
        Me.Done_label.TextAlign = System.Drawing.ContentAlignment.MiddleCenter
        Me.Done_label.Visible = False
        '
        'Form_04_Export_Data
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(417, 460)
        Me.Controls.Add(Me.Done_label)
        Me.Controls.Add(Me.Export_Data_Ouput_PathLabel)
        Me.Controls.Add(Me.Export_Data_progressBar)
        Me.Controls.Add(Me.Export_Data_Narrative_label)
        Me.Controls.Add(Me.Export_Data_To_Selected_File_button)
        Me.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Margin = New System.Windows.Forms.Padding(4, 5, 4, 5)
        Me.Name = "Form_04_Export_Data"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent
        Me.Text = "Export Data"
        Me.TopMost = True
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Export_Data_To_Selected_File_button As System.Windows.Forms.Button
    Friend WithEvents Export_Data_Narrative_label As System.Windows.Forms.Label
    Friend WithEvents Export_Data_progressBar As System.Windows.Forms.ProgressBar
    Friend WithEvents Export_Data_Ouput_PathLabel As System.Windows.Forms.Label
    Friend WithEvents Done_label As System.Windows.Forms.Label
End Class
