
Public Class LoginForm

    ' FORM LOAD
    Private Sub LoginForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ' Hide password characters
        txtPassword.UseSystemPasswordChar = True

    End Sub

    ' LOGIN BUTTON
    Private Sub btnLogin_Click(sender As Object, e As EventArgs) Handles btnLogin.Click

        If txtUsername.Text = "pharmacist" AndAlso
           txtPassword.Text = "pharma300" Then

            MessageBox.Show("Login Successful", "Login", MessageBoxButtons.OK, MessageBoxIcon.Information)

            DashboardForm.Show()
            Me.Hide()

        Else

            MessageBox.Show("Invalid Login Credentials", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error)

            txtUsername.Clear()
            txtPassword.Clear()
            txtUsername.Focus()

        End If

    End Sub

    ' EXIT BUTTON
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnClose.Click

        Application.Exit()

    End Sub

End Class
