Public Class Form1
    Dim Price As Integer
    Dim Number As Integer
    Dim SUT As Integer
    Dim IV As Integer

    Private Sub Precio_TextChanged(sender As Object, e As EventArgs) Handles Precio.TextChanged
        Price = Precio.Text
    End Sub

    Private Sub Cantidad_TextChanged(sender As Object, e As EventArgs) Handles Cantidad.TextChanged
        Number = Cantidad.Text
    End Sub

    Private Sub SubTot_Click(sender As Object, e As EventArgs) Handles SubTot.Click
        Label2.Text = Price * Number
    End Sub

    Private Sub Menos_Click(sender As Object, e As EventArgs) Handles Menos.Click
        Cantidad.Text = Number - 1
        If Number <= 0 Then
            Cantidad.Text = 0
        End If
    End Sub

    Private Sub Mas_Click(sender As Object, e As EventArgs) Handles Mas.Click
        Cantidad.Text = Number + 1
    End Sub

    Private Sub IVA_Click(sender As Object, e As EventArgs) Handles IVA.Click
        Label3.Text = Label2.Text * 0.16
    End Sub

    Private Sub Tot_Click(sender As Object, e As EventArgs) Handles Tot.Click
        SUT = Label2.Text
        IV = Label3.Text
        Label1.Text = SUT + IV
    End Sub

    Private Sub Label9_Click(sender As Object, e As EventArgs) Handles Label9.Click

    End Sub
End Class
