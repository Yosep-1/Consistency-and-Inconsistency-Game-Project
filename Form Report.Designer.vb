<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class report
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.lblrtimecons = New System.Windows.Forms.Label()
        Me.lblerrorcons = New System.Windows.Forms.Label()
        Me.TrialC = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.lblrtimeincons = New System.Windows.Forms.Label()
        Me.lblerrorincons = New System.Windows.Forms.Label()
        Me.TrialI = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.btrestart = New System.Windows.Forms.Button()
        Me.Panel1.SuspendLayout()
        Me.Panel2.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Times New Roman", 28.2!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(585, 35)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(206, 54)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "RESULT"
        '
        'Panel1
        '
        Me.Panel1.BackColor = System.Drawing.SystemColors.GradientActiveCaption
        Me.Panel1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel1.Controls.Add(Me.Label8)
        Me.Panel1.Controls.Add(Me.lblrtimecons)
        Me.Panel1.Controls.Add(Me.lblerrorcons)
        Me.Panel1.Controls.Add(Me.TrialC)
        Me.Panel1.Controls.Add(Me.Label6)
        Me.Panel1.Controls.Add(Me.Label10)
        Me.Panel1.Controls.Add(Me.Label4)
        Me.Panel1.Controls.Add(Me.Label2)
        Me.Panel1.Location = New System.Drawing.Point(9, 118)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(646, 369)
        Me.Panel1.TabIndex = 1
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold)
        Me.Label8.Location = New System.Drawing.Point(433, 276)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(48, 32)
        Me.Label8.TabIndex = 9
        Me.Label8.Text = "ms"
        '
        'lblrtimecons
        '
        Me.lblrtimecons.AutoSize = True
        Me.lblrtimecons.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold)
        Me.lblrtimecons.Location = New System.Drawing.Point(295, 276)
        Me.lblrtimecons.Name = "lblrtimecons"
        Me.lblrtimecons.Size = New System.Drawing.Size(29, 32)
        Me.lblrtimecons.TabIndex = 8
        Me.lblrtimecons.Text = "0"
        '
        'lblerrorcons
        '
        Me.lblerrorcons.AutoSize = True
        Me.lblerrorcons.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold)
        Me.lblerrorcons.Location = New System.Drawing.Point(295, 193)
        Me.lblerrorcons.Name = "lblerrorcons"
        Me.lblerrorcons.Size = New System.Drawing.Size(29, 32)
        Me.lblerrorcons.TabIndex = 7
        Me.lblerrorcons.Text = "0"
        '
        'TrialC
        '
        Me.TrialC.AutoSize = True
        Me.TrialC.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold)
        Me.TrialC.Location = New System.Drawing.Point(295, 98)
        Me.TrialC.Name = "TrialC"
        Me.TrialC.Size = New System.Drawing.Size(29, 32)
        Me.TrialC.TabIndex = 6
        Me.TrialC.Text = "0"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(15, 276)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(236, 32)
        Me.Label6.TabIndex = 5
        Me.Label6.Text = "Reaction Time     ="
        '
        'Label10
        '
        Me.Label10.AutoSize = True
        Me.Label10.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label10.Location = New System.Drawing.Point(15, 193)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(230, 32)
        Me.Label10.TabIndex = 4
        Me.Label10.Text = "No. of errors       ="
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label4.Location = New System.Drawing.Point(15, 98)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(229, 32)
        Me.Label4.TabIndex = 1
        Me.Label4.Text = "Trial                    ="
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Times New Roman", 19.8!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(137, 13)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(288, 38)
        Me.Label2.TabIndex = 0
        Me.Label2.Text = "During Consistency"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.SystemColors.GradientInactiveCaption
        Me.Panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle
        Me.Panel2.Controls.Add(Me.Label11)
        Me.Panel2.Controls.Add(Me.lblrtimeincons)
        Me.Panel2.Controls.Add(Me.lblerrorincons)
        Me.Panel2.Controls.Add(Me.TrialI)
        Me.Panel2.Controls.Add(Me.Label7)
        Me.Panel2.Controls.Add(Me.Label5)
        Me.Panel2.Controls.Add(Me.Label9)
        Me.Panel2.Controls.Add(Me.Label3)
        Me.Panel2.Location = New System.Drawing.Point(711, 118)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(646, 369)
        Me.Panel2.TabIndex = 2
        '
        'Label11
        '
        Me.Label11.AutoSize = True
        Me.Label11.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold)
        Me.Label11.Location = New System.Drawing.Point(458, 276)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(48, 32)
        Me.Label11.TabIndex = 10
        Me.Label11.Text = "ms"
        '
        'lblrtimeincons
        '
        Me.lblrtimeincons.AutoSize = True
        Me.lblrtimeincons.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold)
        Me.lblrtimeincons.Location = New System.Drawing.Point(309, 276)
        Me.lblrtimeincons.Name = "lblrtimeincons"
        Me.lblrtimeincons.Size = New System.Drawing.Size(29, 32)
        Me.lblrtimeincons.TabIndex = 11
        Me.lblrtimeincons.Text = "0"
        '
        'lblerrorincons
        '
        Me.lblerrorincons.AutoSize = True
        Me.lblerrorincons.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold)
        Me.lblerrorincons.Location = New System.Drawing.Point(309, 193)
        Me.lblerrorincons.Name = "lblerrorincons"
        Me.lblerrorincons.Size = New System.Drawing.Size(29, 32)
        Me.lblerrorincons.TabIndex = 10
        Me.lblerrorincons.Text = "0"
        '
        'TrialI
        '
        Me.TrialI.AutoSize = True
        Me.TrialI.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold)
        Me.TrialI.Location = New System.Drawing.Point(309, 98)
        Me.TrialI.Name = "TrialI"
        Me.TrialI.Size = New System.Drawing.Size(29, 32)
        Me.TrialI.TabIndex = 9
        Me.TrialI.Text = "0"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(25, 276)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(236, 32)
        Me.Label7.TabIndex = 6
        Me.Label7.Text = "Reaction Time     ="
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(25, 193)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(230, 32)
        Me.Label5.TabIndex = 6
        Me.Label5.Text = "No. of errors       ="
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Times New Roman", 16.2!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(25, 98)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(229, 32)
        Me.Label9.TabIndex = 6
        Me.Label9.Text = "Trial                    ="
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Font = New System.Drawing.Font("Times New Roman", 19.8!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label3.Location = New System.Drawing.Point(199, 13)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(312, 38)
        Me.Label3.TabIndex = 1
        Me.Label3.Text = "During Inconsistency"
        '
        'btrestart
        '
        Me.btrestart.BackColor = System.Drawing.Color.Lime
        Me.btrestart.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btrestart.Font = New System.Drawing.Font("Times New Roman", 12.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btrestart.ForeColor = System.Drawing.SystemColors.InactiveCaptionText
        Me.btrestart.Location = New System.Drawing.Point(612, 522)
        Me.btrestart.Name = "btrestart"
        Me.btrestart.Size = New System.Drawing.Size(134, 31)
        Me.btrestart.TabIndex = 3
        Me.btrestart.Text = "RESTART"
        Me.btrestart.UseVisualStyleBackColor = False
        '
        'report
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ActiveCaption
        Me.ClientSize = New System.Drawing.Size(1369, 606)
        Me.Controls.Add(Me.btrestart)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.Label1)
        Me.Name = "report"
        Me.Text = "Form_Report"
        Me.Panel1.ResumeLayout(False)
        Me.Panel1.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents Label1 As System.Windows.Forms.Label
    Friend WithEvents Panel1 As System.Windows.Forms.Panel
    Friend WithEvents lblrtimecons As System.Windows.Forms.Label
    Friend WithEvents lblerrorcons As System.Windows.Forms.Label
    Friend WithEvents TrialC As System.Windows.Forms.Label
    Friend WithEvents Label6 As System.Windows.Forms.Label
    Friend WithEvents Label10 As System.Windows.Forms.Label
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents Label2 As System.Windows.Forms.Label
    Friend WithEvents Panel2 As System.Windows.Forms.Panel
    Friend WithEvents lblrtimeincons As System.Windows.Forms.Label
    Friend WithEvents lblerrorincons As System.Windows.Forms.Label
    Friend WithEvents TrialI As System.Windows.Forms.Label
    Friend WithEvents Label7 As System.Windows.Forms.Label
    Friend WithEvents Label5 As System.Windows.Forms.Label
    Friend WithEvents Label9 As System.Windows.Forms.Label
    Friend WithEvents Label3 As System.Windows.Forms.Label
    Friend WithEvents btrestart As System.Windows.Forms.Button
    Friend WithEvents Label8 As System.Windows.Forms.Label
    Friend WithEvents Label11 As System.Windows.Forms.Label
End Class
