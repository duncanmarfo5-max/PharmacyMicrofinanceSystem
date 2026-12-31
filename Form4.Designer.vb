<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class DashboardForm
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
        btnLogout = New Button()
        btnLoan = New Button()
        btnPharmacy = New Button()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.Anchor = AnchorStyles.None
        Panel1.BackColor = Color.Transparent
        Panel1.Controls.Add(btnLogout)
        Panel1.Controls.Add(btnLoan)
        Panel1.Controls.Add(btnPharmacy)
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(780, 466)
        Panel1.TabIndex = 0
        ' 
        ' btnLogout
        ' 
        btnLogout.BackColor = Color.Crimson
        btnLogout.Font = New Font("Segoe UI", 20.25F, FontStyle.Bold)
        btnLogout.ForeColor = Color.White
        btnLogout.Location = New Point(299, 339)
        btnLogout.Name = "btnLogout"
        btnLogout.Size = New Size(150, 54)
        btnLogout.TabIndex = 5
        btnLogout.Text = "Logout"
        btnLogout.UseVisualStyleBackColor = False
        ' 
        ' btnLoan
        ' 
        btnLoan.BackColor = Color.Aquamarine
        btnLoan.Font = New Font("Segoe UI", 20.25F, FontStyle.Bold)
        btnLoan.Location = New Point(427, 134)
        btnLoan.Name = "btnLoan"
        btnLoan.Size = New Size(225, 152)
        btnLoan.TabIndex = 4
        btnLoan.Text = "Microfinance Loan"
        btnLoan.UseVisualStyleBackColor = False
        ' 
        ' btnPharmacy
        ' 
        btnPharmacy.BackColor = Color.RoyalBlue
        btnPharmacy.Font = New Font("Segoe UI", 20.25F, FontStyle.Bold)
        btnPharmacy.ForeColor = Color.White
        btnPharmacy.Location = New Point(135, 134)
        btnPharmacy.Name = "btnPharmacy"
        btnPharmacy.Size = New Size(225, 152)
        btnPharmacy.TabIndex = 3
        btnPharmacy.Text = "Pharmacy Billing"
        btnPharmacy.UseVisualStyleBackColor = False
        ' 
        ' DashboardForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = My.Resources.Resources.Pharmacy___Finance_Dashboard_Banner
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(780, 465)
        Controls.Add(Panel1)
        Name = "DashboardForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "DASHBOARD FORM"
        Panel1.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents btnLogout As Button
    Friend WithEvents btnLoan As Button
    Friend WithEvents btnPharmacy As Button
End Class
