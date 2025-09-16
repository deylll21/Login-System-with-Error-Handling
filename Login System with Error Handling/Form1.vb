Public Class Form1

    ' Custom exception for empty fields
    Public Class EmptyFieldException
        Inherits ApplicationException
        Public Sub New(message As String)
            MyBase.New(message)
        End Sub
    End Class

    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click
        Dim username As String = txtUsername.Text.Trim()
        Dim password As String = txtPassword.Text.Trim()

        Try
            If username = "" Or password = "" Then
                Throw New EmptyFieldException("Username and password cannot be empty.")
            End If

            ' Simulated login check (you can replace this with real validation)
            If username = "admin" And password = "1234" Then
                lblMessage.Text = "Login successful!"
            Else
                lblMessage.Text = "Invalid username or password."
            End If

        Catch ex As EmptyFieldException
            lblMessage.Text = ex.Message

        Catch ex As Exception
            lblMessage.Text = "An unexpected error occurred: " & ex.Message
        End Try
    End Sub
End Class
