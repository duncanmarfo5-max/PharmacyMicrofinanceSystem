
Public Class DashboardForm

    ' OPEN PHARMACY BILLING FORM
    Private Sub btnPharmacy_Click(sender As Object, e As EventArgs) Handles btnPharmacy.Click

        PharmacyForm.Show()
        Me.Hide()

    End Sub

    ' OPEN MICROFINANCE LOAN FORM
    Private Sub btnLoan_Click(sender As Object, e As EventArgs) Handles btnLoan.Click

        LoanForm.Show()
        Me.Hide()

    End Sub

    ' LOGOUT AND RETURN TO LOGIN FORM
    Private Sub btnLogout_Click(sender As Object, e As EventArgs) Handles btnLogout.Click

        LoginForm.Show()
        Me.Hide()

    End Sub

End Class
