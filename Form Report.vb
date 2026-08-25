Public Class report

    Private Sub btrestart_Click(sender As Object, e As EventArgs) Handles btrestart.Click
        MsgBox("Do you want to try again?", vbOKOnly)
        TrialC.Text = "0"
        TrialI.Text = "0"
        lblerrorcons.Text = "0"
        lblerrorincons.Text = "0"
        lblrtimecons.Text = "0"
        lblrtimeincons.Text = "0"

        Me.Hide()
        Form1.Show()
    End Sub

End Class