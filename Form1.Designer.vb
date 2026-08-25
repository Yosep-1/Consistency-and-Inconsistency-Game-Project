<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class Form1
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
        Me.components = New System.ComponentModel.Container()
        Dim resources As System.ComponentModel.ComponentResourceManager = New System.ComponentModel.ComponentResourceManager(GetType(Form1))
        Me.exp = New System.Windows.Forms.Label()
        Me.lblexperiment = New System.Windows.Forms.Label()
        Me.TimerON = New System.Windows.Forms.Timer(Me.components)
        Me.Tmilisecond = New System.Windows.Forms.Timer(Me.components)
        Me.Timerdisplay = New System.Windows.Forms.Timer(Me.components)
        Me.btoff = New System.Windows.Forms.RadioButton()
        Me.bton = New System.Windows.Forms.RadioButton()
        Me.btnResult = New System.Windows.Forms.Button()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.ms = New System.Windows.Forms.Label()
        Me.lbltime = New System.Windows.Forms.Label()
        Me.btdisplay = New System.Windows.Forms.Button()
        Me.lbldisplay = New System.Windows.Forms.Label()
        Me.btsStart = New System.Windows.Forms.PictureBox()
        Me.btstart = New System.Windows.Forms.Panel()
        Me.mobil = New System.Windows.Forms.PictureBox()
        Me.Button1 = New System.Windows.Forms.Button()
        CType(Me.btsStart, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.btstart.SuspendLayout()
        CType(Me.mobil, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'exp
        '
        Me.exp.AutoSize = True
        Me.exp.Font = New System.Drawing.Font("Times New Roman", 24.0!, CType((System.Drawing.FontStyle.Bold Or System.Drawing.FontStyle.Italic), System.Drawing.FontStyle), System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.exp.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.exp.Location = New System.Drawing.Point(20, 22)
        Me.exp.Name = "exp"
        Me.exp.Size = New System.Drawing.Size(239, 46)
        Me.exp.TabIndex = 0
        Me.exp.Text = "Experiment :"
        '
        'lblexperiment
        '
        Me.lblexperiment.AutoSize = True
        Me.lblexperiment.Font = New System.Drawing.Font("Times New Roman", 24.0!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblexperiment.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.lblexperiment.Location = New System.Drawing.Point(279, 30)
        Me.lblexperiment.Name = "lblexperiment"
        Me.lblexperiment.Size = New System.Drawing.Size(40, 45)
        Me.lblexperiment.TabIndex = 1
        Me.lblexperiment.Text = "0"
        '
        'TimerON
        '
        '
        'Tmilisecond
        '
        '
        'Timerdisplay
        '
        '
        'btoff
        '
        Me.btoff.Appearance = System.Windows.Forms.Appearance.Button
        Me.btoff.AutoSize = True
        Me.btoff.BackColor = System.Drawing.Color.Red
        Me.btoff.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btoff.Font = New System.Drawing.Font("Times New Roman", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btoff.Location = New System.Drawing.Point(37, 591)
        Me.btoff.Name = "btoff"
        Me.btoff.Size = New System.Drawing.Size(56, 36)
        Me.btoff.TabIndex = 11
        Me.btoff.TabStop = True
        Me.btoff.Text = "OF"
        Me.btoff.UseVisualStyleBackColor = False
        '
        'bton
        '
        Me.bton.Appearance = System.Windows.Forms.Appearance.Button
        Me.bton.AutoSize = True
        Me.bton.BackColor = System.Drawing.Color.Lime
        Me.bton.Cursor = System.Windows.Forms.Cursors.Hand
        Me.bton.Font = New System.Drawing.Font("Times New Roman", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.bton.Location = New System.Drawing.Point(113, 591)
        Me.bton.Name = "bton"
        Me.bton.Size = New System.Drawing.Size(58, 36)
        Me.bton.TabIndex = 12
        Me.bton.TabStop = True
        Me.bton.Text = "ON"
        Me.bton.UseVisualStyleBackColor = False
        '
        'btnResult
        '
        Me.btnResult.BackColor = System.Drawing.Color.PowderBlue
        Me.btnResult.Cursor = System.Windows.Forms.Cursors.Hand
        Me.btnResult.Font = New System.Drawing.Font("Times New Roman", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btnResult.Location = New System.Drawing.Point(1155, 613)
        Me.btnResult.Name = "btnResult"
        Me.btnResult.Size = New System.Drawing.Size(153, 38)
        Me.btnResult.TabIndex = 15
        Me.btnResult.Text = "RESULT"
        Me.btnResult.UseVisualStyleBackColor = False
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(1148, 714)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(0, 17)
        Me.Label4.TabIndex = 16
        '
        'ms
        '
        Me.ms.AutoSize = True
        Me.ms.Font = New System.Drawing.Font("Times New Roman", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.ms.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.ms.Location = New System.Drawing.Point(1252, 576)
        Me.ms.Name = "ms"
        Me.ms.Size = New System.Drawing.Size(39, 27)
        Me.ms.TabIndex = 4
        Me.ms.Text = "ms"
        '
        'lbltime
        '
        Me.lbltime.AutoSize = True
        Me.lbltime.Font = New System.Drawing.Font("Times New Roman", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbltime.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.lbltime.Location = New System.Drawing.Point(1180, 579)
        Me.lbltime.Name = "lbltime"
        Me.lbltime.Size = New System.Drawing.Size(24, 27)
        Me.lbltime.TabIndex = 3
        Me.lbltime.Text = "0"
        '
        'btdisplay
        '
        Me.btdisplay.BackColor = System.Drawing.SystemColors.ActiveCaptionText
        Me.btdisplay.Font = New System.Drawing.Font("Times New Roman", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.btdisplay.Location = New System.Drawing.Point(653, 32)
        Me.btdisplay.Name = "btdisplay"
        Me.btdisplay.Size = New System.Drawing.Size(118, 39)
        Me.btdisplay.TabIndex = 13
        Me.btdisplay.UseVisualStyleBackColor = False
        '
        'lbldisplay
        '
        Me.lbldisplay.AutoSize = True
        Me.lbldisplay.Font = New System.Drawing.Font("Times New Roman", 13.8!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lbldisplay.ForeColor = System.Drawing.SystemColors.ControlLightLight
        Me.lbldisplay.Location = New System.Drawing.Point(1189, 48)
        Me.lbldisplay.Name = "lbldisplay"
        Me.lbldisplay.Size = New System.Drawing.Size(24, 27)
        Me.lbldisplay.TabIndex = 2
        Me.lbldisplay.Text = "0"
        '
        'btsStart
        '
        Me.btsStart.BackColor = System.Drawing.SystemColors.Menu
        Me.btsStart.BackgroundImage = Global.modul6.My.Resources.Resources.Gemini_Generated_Image_manvglmanvglmanv
        Me.btsStart.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btsStart.Location = New System.Drawing.Point(669, 579)
        Me.btsStart.Name = "btsStart"
        Me.btsStart.Size = New System.Drawing.Size(91, 81)
        Me.btsStart.TabIndex = 18
        Me.btsStart.TabStop = False
        '
        'btstart
        '
        Me.btstart.BackgroundImage = Global.modul6.My.Resources.Resources.g
        Me.btstart.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.btstart.Controls.Add(Me.mobil)
        Me.btstart.Location = New System.Drawing.Point(0, 94)
        Me.btstart.Name = "btstart"
        Me.btstart.Size = New System.Drawing.Size(1369, 479)
        Me.btstart.TabIndex = 17
        '
        'mobil
        '
        Me.mobil.BackColor = System.Drawing.Color.Transparent
        Me.mobil.BackgroundImage = CType(resources.GetObject("mobil.BackgroundImage"), System.Drawing.Image)
        Me.mobil.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.mobil.Location = New System.Drawing.Point(0, 322)
        Me.mobil.Name = "mobil"
        Me.mobil.Size = New System.Drawing.Size(181, 187)
        Me.mobil.TabIndex = 6
        Me.mobil.TabStop = False
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.SandyBrown
        Me.Button1.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Button1.Font = New System.Drawing.Font("Times New Roman", 13.8!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Button1.Location = New System.Drawing.Point(953, 613)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(153, 38)
        Me.Button1.TabIndex = 19
        Me.Button1.Text = "BACK"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'Form1
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(8.0!, 16.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.Black
        Me.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch
        Me.ClientSize = New System.Drawing.Size(1369, 663)
        Me.Controls.Add(Me.Button1)
        Me.Controls.Add(Me.btsStart)
        Me.Controls.Add(Me.lbldisplay)
        Me.Controls.Add(Me.ms)
        Me.Controls.Add(Me.btdisplay)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.lbltime)
        Me.Controls.Add(Me.btnResult)
        Me.Controls.Add(Me.bton)
        Me.Controls.Add(Me.btoff)
        Me.Controls.Add(Me.lblexperiment)
        Me.Controls.Add(Me.exp)
        Me.Controls.Add(Me.btstart)
        Me.Cursor = System.Windows.Forms.Cursors.Hand
        Me.Name = "Form1"
        Me.Text = "Form1"
        CType(Me.btsStart, System.ComponentModel.ISupportInitialize).EndInit()
        Me.btstart.ResumeLayout(False)
        CType(Me.mobil, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub
    Friend WithEvents exp As System.Windows.Forms.Label
    Friend WithEvents lblexperiment As System.Windows.Forms.Label
    Friend WithEvents lbldisplay As System.Windows.Forms.Label
    Friend WithEvents lbltime As System.Windows.Forms.Label
    Friend WithEvents ms As System.Windows.Forms.Label
    Friend WithEvents TimerON As System.Windows.Forms.Timer
    Friend WithEvents Tmilisecond As System.Windows.Forms.Timer
    Friend WithEvents Timerdisplay As System.Windows.Forms.Timer
    Friend WithEvents btoff As System.Windows.Forms.RadioButton
    Friend WithEvents bton As System.Windows.Forms.RadioButton
    Friend WithEvents btnResult As System.Windows.Forms.Button
    Friend WithEvents Label4 As System.Windows.Forms.Label
    Friend WithEvents btstart As System.Windows.Forms.Panel
    Friend WithEvents mobil As System.Windows.Forms.PictureBox
    Friend WithEvents btsStart As System.Windows.Forms.PictureBox
    Friend WithEvents btdisplay As System.Windows.Forms.Button
    Friend WithEvents Button1 As System.Windows.Forms.Button

End Class
