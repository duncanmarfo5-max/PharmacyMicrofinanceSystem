<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class LoanForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Panel1 = New Panel()
        lblTotalRepayment = New Label()
        lblTotalTitle = New Label()
        lblMonthlyRepayment = New Label()
        lblMonthlyTitle = New Label()
        lblEligibility = New Label()
        lblEligibilityTitle = New Label()
        btnBack = New Button()
        btnClear = New Button()
        btnRepayment = New Button()
        btnCheckEligibility = New Button()
        txtLoanAmount = New TextBox()
        txtYears = New TextBox()
        txtIncome = New TextBox()
        txtApplicantName = New TextBox()
        lblLoanAmount = New Label()
        lblYears = New Label()
        lblIncome = New Label()
        lblApplicantName = New Label()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.BackColor = Color.Transparent
        Panel1.Controls.Add(lblTotalRepayment)
        Panel1.Controls.Add(lblTotalTitle)
        Panel1.Controls.Add(lblMonthlyRepayment)
        Panel1.Controls.Add(lblMonthlyTitle)
        Panel1.Controls.Add(lblEligibility)
        Panel1.Controls.Add(lblEligibilityTitle)
        Panel1.Controls.Add(btnBack)
        Panel1.Controls.Add(btnClear)
        Panel1.Controls.Add(btnRepayment)
        Panel1.Controls.Add(btnCheckEligibility)
        Panel1.Controls.Add(txtLoanAmount)
        Panel1.Controls.Add(txtYears)
        Panel1.Controls.Add(txtIncome)
        Panel1.Controls.Add(txtApplicantName)
        Panel1.Controls.Add(lblLoanAmount)
        Panel1.Controls.Add(lblYears)
        Panel1.Controls.Add(lblIncome)
        Panel1.Controls.Add(lblApplicantName)
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(896, 550)
        Panel1.TabIndex = 0
        ' 
        ' lblTotalRepayment
        ' 
        lblTotalRepayment.BackColor = Color.Transparent
        lblTotalRepayment.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblTotalRepayment.Location = New Point(600, 359)
        lblTotalRepayment.Name = "lblTotalRepayment"
        lblTotalRepayment.Size = New Size(224, 38)
        lblTotalRepayment.TabIndex = 35
        lblTotalRepayment.Text = "GHS 0.00"
        ' 
        ' lblTotalTitle
        ' 
        lblTotalTitle.BackColor = Color.Transparent
        lblTotalTitle.Font = New Font("Segoe UI", 15.75F)
        lblTotalTitle.Location = New Point(600, 321)
        lblTotalTitle.Name = "lblTotalTitle"
        lblTotalTitle.Size = New Size(187, 38)
        lblTotalTitle.TabIndex = 34
        lblTotalTitle.Text = "Total Repayment:"
        ' 
        ' lblMonthlyRepayment
        ' 
        lblMonthlyRepayment.BackColor = Color.Transparent
        lblMonthlyRepayment.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblMonthlyRepayment.Location = New Point(600, 283)
        lblMonthlyRepayment.Name = "lblMonthlyRepayment"
        lblMonthlyRepayment.Size = New Size(224, 38)
        lblMonthlyRepayment.TabIndex = 33
        lblMonthlyRepayment.Text = "GHS 0.00"
        ' 
        ' lblMonthlyTitle
        ' 
        lblMonthlyTitle.BackColor = Color.Transparent
        lblMonthlyTitle.Font = New Font("Segoe UI", 15.75F)
        lblMonthlyTitle.Location = New Point(600, 245)
        lblMonthlyTitle.Name = "lblMonthlyTitle"
        lblMonthlyTitle.Size = New Size(206, 38)
        lblMonthlyTitle.TabIndex = 32
        lblMonthlyTitle.Text = "Monthly Repayment:"
        ' 
        ' lblEligibility
        ' 
        lblEligibility.BackColor = Color.Honeydew
        lblEligibility.Font = New Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, CByte(0))
        lblEligibility.Location = New Point(600, 179)
        lblEligibility.Name = "lblEligibility"
        lblEligibility.Size = New Size(290, 38)
        lblEligibility.TabIndex = 31
        lblEligibility.Text = "Awaiting Application"
        ' 
        ' lblEligibilityTitle
        ' 
        lblEligibilityTitle.BackColor = Color.Transparent
        lblEligibilityTitle.Font = New Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblEligibilityTitle.Location = New Point(600, 132)
        lblEligibilityTitle.Name = "lblEligibilityTitle"
        lblEligibilityTitle.Size = New Size(187, 38)
        lblEligibilityTitle.TabIndex = 30
        lblEligibilityTitle.Text = "Loan Results"
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = SystemColors.InactiveCaption
        btnBack.Font = New Font("Segoe UI", 15.75F)
        btnBack.Location = New Point(554, 434)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(99, 40)
        btnBack.TabIndex = 29
        btnBack.Text = "Back"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.PaleTurquoise
        btnClear.Font = New Font("Segoe UI", 15.75F)
        btnClear.Location = New Point(449, 434)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(99, 40)
        btnClear.TabIndex = 28
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' btnRepayment
        ' 
        btnRepayment.BackColor = Color.MediumBlue
        btnRepayment.Font = New Font("Segoe UI", 15.75F)
        btnRepayment.ForeColor = Color.White
        btnRepayment.Location = New Point(268, 434)
        btnRepayment.Name = "btnRepayment"
        btnRepayment.Size = New Size(151, 40)
        btnRepayment.TabIndex = 27
        btnRepayment.Text = "Repayment"
        btnRepayment.UseVisualStyleBackColor = False
        ' 
        ' btnCheckEligibility
        ' 
        btnCheckEligibility.BackColor = Color.Navy
        btnCheckEligibility.Font = New Font("Segoe UI", 15.75F)
        btnCheckEligibility.ForeColor = Color.White
        btnCheckEligibility.Location = New Point(132, 387)
        btnCheckEligibility.Name = "btnCheckEligibility"
        btnCheckEligibility.Size = New Size(253, 41)
        btnCheckEligibility.TabIndex = 26
        btnCheckEligibility.Text = "Check Eligibility"
        btnCheckEligibility.UseVisualStyleBackColor = False
        ' 
        ' txtLoanAmount
        ' 
        txtLoanAmount.Font = New Font("Segoe UI", 15.75F)
        txtLoanAmount.Location = New Point(365, 332)
        txtLoanAmount.Name = "txtLoanAmount"
        txtLoanAmount.Size = New Size(183, 35)
        txtLoanAmount.TabIndex = 25
        ' 
        ' txtYears
        ' 
        txtYears.Font = New Font("Segoe UI", 15.75F)
        txtYears.Location = New Point(365, 268)
        txtYears.Name = "txtYears"
        txtYears.Size = New Size(183, 35)
        txtYears.TabIndex = 24
        ' 
        ' txtIncome
        ' 
        txtIncome.Font = New Font("Segoe UI", 15.75F)
        txtIncome.Location = New Point(383, 205)
        txtIncome.Name = "txtIncome"
        txtIncome.Size = New Size(183, 35)
        txtIncome.TabIndex = 23
        ' 
        ' txtApplicantName
        ' 
        txtApplicantName.Font = New Font("Segoe UI", 15.75F)
        txtApplicantName.Location = New Point(365, 138)
        txtApplicantName.Name = "txtApplicantName"
        txtApplicantName.Size = New Size(183, 35)
        txtApplicantName.TabIndex = 22
        ' 
        ' lblLoanAmount
        ' 
        lblLoanAmount.BackColor = Color.Transparent
        lblLoanAmount.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold)
        lblLoanAmount.Location = New Point(35, 335)
        lblLoanAmount.Name = "lblLoanAmount"
        lblLoanAmount.Size = New Size(340, 29)
        lblLoanAmount.TabIndex = 21
        lblLoanAmount.Text = vbTab & "Loan Amount Requested (GHS):"
        ' 
        ' lblYears
        ' 
        lblYears.BackColor = Color.Transparent
        lblYears.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold)
        lblYears.Location = New Point(168, 268)
        lblYears.Name = "lblYears"
        lblYears.Size = New Size(192, 31)
        lblYears.TabIndex = 20
        lblYears.Text = "Years in Business:"
        ' 
        ' lblIncome
        ' 
        lblIncome.BackColor = Color.Transparent
        lblIncome.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold)
        lblIncome.Location = New Point(45, 205)
        lblIncome.Name = "lblIncome"
        lblIncome.Size = New Size(340, 33)
        lblIncome.TabIndex = 19
        lblIncome.Text = "Monthly Business Income (GHS):"
        ' 
        ' lblApplicantName
        ' 
        lblApplicantName.BackColor = Color.Transparent
        lblApplicantName.Font = New Font("Segoe UI", 15.75F, FontStyle.Bold)
        lblApplicantName.Location = New Point(181, 138)
        lblApplicantName.Name = "lblApplicantName"
        lblApplicantName.Size = New Size(178, 33)
        lblApplicantName.TabIndex = 18
        lblApplicantName.Text = "Applicant Name:"
        ' 
        ' LoanForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = My.Resources.Resources.Microfinance_Loan_Management_Template
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(893, 548)
        Controls.Add(Panel1)
        Name = "LoanForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "LOAN FORM"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents lblTotalRepayment As Label
    Friend WithEvents lblTotalTitle As Label
    Friend WithEvents lblMonthlyRepayment As Label
    Friend WithEvents lblMonthlyTitle As Label
    Friend WithEvents lblEligibility As Label
    Friend WithEvents lblEligibilityTitle As Label
    Friend WithEvents btnBack As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents btnRepayment As Button
    Friend WithEvents btnCheckEligibility As Button
    Friend WithEvents txtLoanAmount As TextBox
    Friend WithEvents txtYears As TextBox
    Friend WithEvents txtIncome As TextBox
    Friend WithEvents txtApplicantName As TextBox
    Friend WithEvents lblLoanAmount As Label
    Friend WithEvents lblYears As Label
    Friend WithEvents lblIncome As Label
    Friend WithEvents lblApplicantName As Label
End Class
