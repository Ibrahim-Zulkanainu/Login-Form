Public Class Form1
    Private Sub bntClose_Click(sender As Object, e As EventArgs) Handles bntClose.Click
        Me.Close()
    End Sub

    Private Sub btnSignin_Click(sender As Object, e As EventArgs) Handles btnSignin.Click

        If txtUsername.Text = "Signal" And txtPassword.Text = "0555" Then

            MessageBox.Show("Login Successful! Welcome.",
                            "Successful Login",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information)

            txtUsername.Clear()
            txtPassword.Clear()

        Else

            MessageBox.Show("Invalid Username or Password.",
                            "Login Failed",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Error)

            txtPassword.Clear()
            txtPassword.Focus()

        End If

    End Sub

    Private Sub txtUsername_TextChanged(sender As Object, e As EventArgs) Handles txtUsername.TextChanged
        Dim Username As String
        Console.WriteLine("Enter your username")
        Username = Console.ReadLine
    End Sub

    Private Sub txtPassword_TextChanged(sender As Object, e As EventArgs) Handles txtPassword.TextChanged
        Dim Passwword As Integer
        Console.WriteLine("Enter your username")
        Passwword = Console.ReadLine
    End Sub
End Class
