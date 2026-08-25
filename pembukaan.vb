Public Class pembukaan

    Private Sub btnResult_Click(sender As Object, e As EventArgs) Handles btnResult.Click
        Dim f1 As New Form1()
        f1.Show()
        Me.Hide()
    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to exit the application?",
                                                "Exit Confirmation",
                                                MessageBoxButtons.YesNo,
                                                MessageBoxIcon.Question)

        If result = DialogResult.Yes Then
            Application.Exit()
        End If
    End Sub
End Class