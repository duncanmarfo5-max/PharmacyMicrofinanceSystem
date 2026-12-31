
Public Class LoanForm

    ' LOAN INFORMATION
    Private Const AnnualInterestRate As Double = 0.12
    Private Const LoanDurationMonths As Integer = 24

    Private eligible As Boolean = False

    ' FORM LOAD
    Private Sub LoanForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        btnRepayment.Enabled = False

        lblEligibility.Text = "Awaiting Application"
        lblMonthlyRepayment.Text = "GHS 0.00"
        lblTotalRepayment.Text = "GHS 0.00"

    End Sub

    ' CHECK LOAN ELIGIBILITY
    Private Sub btnCheckEligibility_Click(sender As Object, e As EventArgs) Handles btnCheckEligibility.Click

        Dim income As Double
        Dim years As Integer

        ' Validate applicant name
        If txtApplicantName.Text.Trim() = "" Then

            MessageBox.Show("Please enter the applicant's name.")
            txtApplicantName.Focus()
            Exit Sub

        End If

        ' Validate monthly income
        If Not Double.TryParse(txtIncome.Text, income) OrElse income <= 0 Then

            MessageBox.Show("Please enter a valid monthly business income.")
            txtIncome.Focus()
            Exit Sub

        End If

        ' Validate years in business
        If Not Integer.TryParse(txtYears.Text, years) OrElse years < 0 Then

            MessageBox.Show("Please enter a valid number of years in business.")
            txtYears.Focus()
            Exit Sub

        End If

        ' Check eligibility requirements
        If income >= 1500 AndAlso years >= 3 Then

            eligible = True

            lblEligibility.Text = "Loan Application Approved"
            lblEligibility.ForeColor = Color.Green

            btnRepayment.Enabled = True

            MessageBox.Show("Congratulations! The applicant is eligible for a loan.")

        Else

            eligible = False

            lblEligibility.Text = "Loan Application Rejected"
            lblEligibility.ForeColor = Color.Red

            btnRepayment.Enabled = False

            lblMonthlyRepayment.Text = "GHS 0.00"
            lblTotalRepayment.Text = "GHS 0.00"

            MessageBox.Show("Loan Application Rejected. Applicant does not meet the requirements.")

        End If

    End Sub

    ' CALCULATE LOAN REPAYMENT
    Private Sub btnRepayment_Click(sender As Object, e As EventArgs) Handles btnRepayment.Click

        Dim principal As Double

        If Not eligible Then

            MessageBox.Show("The applicant must be eligible before calculating repayment.")
            Exit Sub

        End If

        ' Validate loan amount
        If Not Double.TryParse(txtLoanAmount.Text, principal) OrElse principal <= 0 Then

            MessageBox.Show("Please enter a valid loan amount.")
            txtLoanAmount.Focus()
            Exit Sub

        End If

        ' Calculate monthly interest rate
        Dim monthlyRate As Double = AnnualInterestRate / 12

        ' Calculate number of monthly payments
        Dim numberOfMonths As Integer = LoanDurationMonths

        ' Apply loan repayment formula
        Dim numerator As Double =
            principal * monthlyRate * Math.Pow(1 + monthlyRate, numberOfMonths)

        Dim denominator As Double =
            Math.Pow(1 + monthlyRate, numberOfMonths) - 1

        Dim monthlyPayment As Double = numerator / denominator

        ' Calculate total repayment
        Dim totalPayment As Double = monthlyPayment * numberOfMonths

        ' Display results
        lblMonthlyRepayment.Text = "GHS " & monthlyPayment.ToString("N2")

        lblTotalRepayment.Text = "GHS " & totalPayment.ToString("N2")

        MessageBox.Show("Loan repayment calculated successfully!")

    End Sub

    ' CLEAR BUTTON
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        txtApplicantName.Clear()
        txtIncome.Clear()
        txtYears.Clear()
        txtLoanAmount.Clear()

        lblEligibility.Text = "Awaiting Application"
        lblEligibility.ForeColor = Color.Black

        lblMonthlyRepayment.Text = "GHS 0.00"
        lblTotalRepayment.Text = "GHS 0.00"

        eligible = False

        btnRepayment.Enabled = False

        txtApplicantName.Focus()

    End Sub

    ' BACK BUTTON
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click

        DashboardForm.Show()
        Me.Hide()

    End Sub

End Class
