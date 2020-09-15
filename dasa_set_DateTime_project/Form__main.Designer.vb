<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form__main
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
        Me.DateTimePicker1 = New System.Windows.Forms.DateTimePicker()
        Me.Set_Sys_DateTime_btn = New System.Windows.Forms.Button()
        Me.Cancel_btn = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'DateTimePicker1
        '
        Me.DateTimePicker1.CustomFormat = "MM-dd-yyyy HH:mm"
        Me.DateTimePicker1.Font = New System.Drawing.Font("Microsoft Sans Serif", 15.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.DateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.DateTimePicker1.Location = New System.Drawing.Point(6, 13)
        Me.DateTimePicker1.Name = "DateTimePicker1"
        Me.DateTimePicker1.Size = New System.Drawing.Size(240, 31)
        Me.DateTimePicker1.TabIndex = 0
        '
        'Set_Sys_DateTime_btn
        '
        Me.Set_Sys_DateTime_btn.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Set_Sys_DateTime_btn.Location = New System.Drawing.Point(260, 14)
        Me.Set_Sys_DateTime_btn.Name = "Set_Sys_DateTime_btn"
        Me.Set_Sys_DateTime_btn.Size = New System.Drawing.Size(186, 29)
        Me.Set_Sys_DateTime_btn.TabIndex = 1
        Me.Set_Sys_DateTime_btn.Text = "Set System Date Time"
        Me.Set_Sys_DateTime_btn.UseVisualStyleBackColor = True
        '
        'Cancel_btn
        '
        Me.Cancel_btn.Font = New System.Drawing.Font("Microsoft Sans Serif", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Cancel_btn.Location = New System.Drawing.Point(475, 14)
        Me.Cancel_btn.Name = "Cancel_btn"
        Me.Cancel_btn.Size = New System.Drawing.Size(66, 29)
        Me.Cancel_btn.TabIndex = 2
        Me.Cancel_btn.Text = "Cancel"
        Me.Cancel_btn.UseVisualStyleBackColor = True
        '
        'Form__main
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(544, 63)
        Me.Controls.Add(Me.Cancel_btn)
        Me.Controls.Add(Me.Set_Sys_DateTime_btn)
        Me.Controls.Add(Me.DateTimePicker1)
        Me.Name = "Form__main"
        Me.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen
        Me.Text = "Set System Date Time"
        Me.TopMost = True
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents DateTimePicker1 As Windows.Forms.DateTimePicker
    Friend WithEvents Set_Sys_DateTime_btn As Windows.Forms.Button
    Friend WithEvents Cancel_btn As Windows.Forms.Button
End Class
