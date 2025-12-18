Public Class Form1
    Private Function caree(x As Double) As Double
        Return x * x
    End Function
    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Dim nb As Double
        If Double.TryParse(txtnb.Text, nb) Then
            lblres.Text = caree(nb)
        Else
            MessageBox.Show("erreur")
        End If
    End Sub
End Class
