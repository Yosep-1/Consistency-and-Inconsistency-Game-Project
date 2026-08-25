Public Class Form1

    Dim No_of_errorsC As Integer
    Dim No_of_errorsI As Integer
    Dim resultC As Integer
    Dim resultI As Integer
    Dim reaction_timeC As Double
    Dim reaction_timeI As Double

    Sub display()
        'sub procedure untuk mengacak warna dan text (konsistensi dan inkonsistensi) 
        Dim warna(3) As Integer
        Dim i As Integer
        warna(0) = 0
        warna(1) = 1
        warna(2) = 2
        warna(3) = 3

        Randomize()
        i = Int(Rnd() * 4)

        'consistency
        If warna(0) = i Then
            btdisplay.BackColor = Color.Red
            btdisplay.Text = "STOP"
        End If

        If warna(1) = i Then
            btdisplay.BackColor = Color.LimeGreen
            btdisplay.Text = "START"
        End If

        'inconsistency
        If warna(2) = i Then
            btdisplay.BackColor = Color.Red
            btdisplay.Text = "START"
        End If

        If warna(3) = i Then
            btdisplay.BackColor = Color.LimeGreen
            btdisplay.Text = "STOP"
        End If
    End Sub

    Sub hiden()
        ' sub procedure untuk menyembunyikan object-object yang tidak diperlukan ketika load pertama kali.
        mobil.Hide()
        exp.Hide()
        lblexperiment.Hide()
        btoff.Hide()
        bton.Hide()
        btdisplay.Hide()
        lbltime.Hide()
        lbldisplay.Hide()
        Label4.Hide()

        ' Memastikan tombol start (gambar) muncul dan ada di depan
        btsStart.Show()
        btsStart.BringToFront()

        Tmilisecond.Stop()
        lbltime.Text = "0"
        lbldisplay.Text = "0"

        btoff.Enabled = True
        btoff.Checked = False
        bton.Enabled = True
        bton.Checked = False
        TimerON.Stop()
    End Sub

    Sub disp()
        ' sub procedure untuk menampilkan object-object yang diperlukan untuk memulai eksperimen.
        lblexperiment.Show()
        lblexperiment.Text = "1"
        exp.Show()

        ' Memunculkan mobil dan memaksanya ke depan
        mobil.Show()
        mobil.BringToFront()

        btoff.Show()
        bton.Show()
        btdisplay.Show()
        lbltime.Show()
        lbltime.Visible = False
        lbldisplay.Show()
        lbldisplay.Visible = False
        Label4.Show()
        Label4.Visible = False
        Tmilisecond.Enabled = True
        Tmilisecond.Start()
        Timerdisplay.Enabled = True
        Timerdisplay.Start()

        ' Menyembunyikan tombol start
        btsStart.Hide()
    End Sub

    Private Sub TimerON_Tick(sender As Object, e As EventArgs) Handles TimerON.Tick
        TimerON.Interval = 100
        mobil.Left += 10
    End Sub

    Private Sub greencar_LocationChanged(sender As Object, e As EventArgs) Handles mobil.LocationChanged
        'tes kondisi untuk mengatur pergerakan motor agar bisa bergerak kembali ke titik awal
        If mobil.Left >= Me.Width Then
            mobil.Left = 0
        End If
    End Sub

    Private Sub bton_Click(sender As Object, e As EventArgs) Handles bton.Click
        TimerON.Enabled = True
        If bton.Checked = True Then
            TimerON.Start()
            btoff.Enabled = False
        End If

        '===================konsistensi============================'
        If bton.Checked = True And btoff.Checked = False And btdisplay.BackColor = Color.Red And btdisplay.Text = "STOP" And Val(lbldisplay.Text) <= 5 Then
            ' jumlah error 
            No_of_errorsC += 1
            resultC = No_of_errorsC
            report.lblerrorcons.Text = resultC

            'reaction time
            reaction_timeC += Val(lbltime.Text)
            report.lblrtimecons.Text = reaction_timeC
            'jumlah percobaan
            report.TrialC.Text = Val(report.TrialC.Text) + 1
        End If

        If bton.Checked = True And btoff.Checked = False And btdisplay.BackColor = Color.LimeGreen And btdisplay.Text = "START" And Val(lbldisplay.Text) <= 5 Then
            'jumlah error
            No_of_errorsC += 0
            resultC = No_of_errorsC
            report.lblerrorcons.Text = resultC
            'reaction time
            reaction_timeC += Val(lbltime.Text)
            report.lblrtimecons.Text = reaction_timeC
            'jumlah percobaan
            report.TrialC.Text = Val(report.TrialC.Text) + 1
        End If

        '===================inkonsistensi============================'
        If bton.Checked = True And btoff.Checked = False And btdisplay.BackColor = Color.Red And btdisplay.Text = "START" And Val(lbldisplay.Text) <= 5 Then
            'jumlah error 
            No_of_errorsI += 0
            resultI = No_of_errorsI
            report.lblerrorincons.Text = resultI
            'reaction time
            reaction_timeI += Val(lbltime.Text)
            report.lblrtimeincons.Text = reaction_timeI
            'jumlah percobaan
            report.TrialI.Text = Val(report.TrialI.Text) + 1
        End If

        If bton.Checked = True And btoff.Checked = False And btdisplay.BackColor = Color.LimeGreen And btdisplay.Text = "STOP" And Val(lbldisplay.Text) <= 5 Then
            'jumlah error
            No_of_errorsI += 1
            resultI = No_of_errorsI
            report.lblerrorincons.Text = resultI
            'reaction time
            reaction_timeI += Val(lbltime.Text)
            report.lblrtimeincons.Text = reaction_timeI
            'jumlah percobaan
            report.TrialI.Text = Val(report.TrialI.Text) + 1
        End If
    End Sub

    Private Sub btoff_Click(sender As Object, e As EventArgs) Handles btoff.Click
        TimerON.Stop()
        bton.Enabled = False

        '===================konsistensi============================'
        If btoff.Checked = True And bton.Checked = False And btdisplay.BackColor = Color.Red And btdisplay.Text = "STOP" And Val(lbldisplay.Text) <= 5 Then
            ' jumlah error 
            No_of_errorsC += 0
            resultC = No_of_errorsC
            report.lblerrorcons.Text = resultC
            'reaction time
            reaction_timeC += Val(lbltime.Text)
            report.lblrtimecons.Text = reaction_timeC
            'jumlah percobaan 
            report.TrialC.Text = Val(report.TrialC.Text) + 1
        End If

        If btoff.Checked = True And bton.Checked = False And btdisplay.BackColor = Color.LimeGreen And btdisplay.Text = "START" And Val(lbldisplay.Text) <= 5 Then
            'jumlah error
            No_of_errorsC += 1
            resultC = No_of_errorsC
            report.lblerrorcons.Text = resultC
            'reaction time
            reaction_timeC += Val(lbltime.Text)
            report.lblrtimecons.Text = reaction_timeC
            'jumlah percobaan
            report.TrialC.Text = Val(report.TrialC.Text) + 1
        End If

        '==================inkonsistensi======================='
        If btoff.Checked = True And bton.Checked = False And btdisplay.BackColor = Color.Red And btdisplay.Text = "START" And Val(lbldisplay.Text) <= 5 Then
            'jumlah error 
            No_of_errorsI += 1
            resultI = No_of_errorsI
            report.lblerrorincons.Text = resultI
            'reaction time
            reaction_timeI += Val(lbltime.Text)
            report.lblrtimeincons.Text = reaction_timeI
            'jumlah percobaan
            report.TrialI.Text = Val(report.TrialI.Text) + 1
        End If

        If btoff.Checked = True And bton.Checked = False And btdisplay.BackColor = Color.LimeGreen And btdisplay.Text = "STOP" And Val(lbldisplay.Text) <= 5 Then
            'jumlah error
            No_of_errorsI += 0
            resultI = No_of_errorsI
            report.lblerrorincons.Text = resultI
            'reaction time
            reaction_timeI += Val(lbltime.Text)
            report.lblrtimeincons.Text = reaction_timeI
            'jumlah percobaan
            report.TrialI.Text = Val(report.TrialI.Text) + 1
        End If
    End Sub

    Private Sub Tmilisecond_Tick(sender As Object, e As EventArgs) Handles Tmilisecond.Tick
        Tmilisecond.Interval = 1
        lbltime.Text = Val(lbltime.Text) + 1

        'tes kondisi : ketika salah satu bt (on or off) diklik, maka waktu akan memulai kembali dari 0
        'hal ini dilakukan untuk mendapatkan reaction time secara akurat 
        If btoff.Checked = True Or bton.Checked = True Then
            lbltime.Text = "0"
        End If
    End Sub

    Private Sub Timerdisplay_Tick(sender As Object, e As EventArgs) Handles Timerdisplay.Tick
        Timerdisplay.Interval = 1000

        Call display()

        lbldisplay.Text = Val(lbldisplay.Text) + 1

        If Val(lbldisplay.Text) = 5 Then
            lblexperiment.Text = Val(lblexperiment.Text) + 1
            Call display()
            bton.Enabled = True
            btoff.Enabled = True
            bton.Checked = False
            btoff.Checked = False
            lbldisplay.Text = "1"
        End If
    End Sub

    Private Sub Form1_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Call hiden()

        ' --- 1. MENGHILANGKAN GARIS PUTIH ---
        btdisplay.FlatStyle = FlatStyle.Flat
        btdisplay.FlatAppearance.BorderSize = 0
        btdisplay.UseVisualStyleBackColor = False ' Menonaktifkan warna bawaan Windows

        ' --- 2. MENGATUR UKURAN AGAR PAS (OVAL MEMANJANG) ---
        btdisplay.Size = New Size(110, 45)

        ' --- 3. MEMOTONG BUTTON MENJADI OVAL SEMPURNA ---
        Dim bentukOval As New System.Drawing.Drawing2D.GraphicsPath()
        bentukOval.AddEllipse(0, 0, btdisplay.Width, btdisplay.Height)
        btdisplay.Region = New System.Drawing.Region(bentukOval)
        ' -----------------------------------------------------
    End Sub

    Private Sub btnResult_Click(sender As Object, e As EventArgs) Handles btnResult.Click
        Timerdisplay.Stop()
        Call hiden()
        No_of_errorsC = 0
        No_of_errorsI = 0
        reaction_timeC = 0
        reaction_timeI = 0
        resultC = 0
        resultI = 0
        Me.Hide()
        MsgBox("If you will to see your result, Click OK", vbOKCancel)
        report.Show()
    End Sub

    Private Sub btsStart_Click(sender As Object, e As EventArgs) Handles btsStart.Click
        Call disp()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim pb As New pembukaan()
        pb.Show()
        Me.Hide()
    End Sub
End Class