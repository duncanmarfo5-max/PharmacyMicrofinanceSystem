<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class LoginForm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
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
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Panel1 = New Panel()
        Label3 = New Label()
        txtPassword = New TextBox()
        Label2 = New Label()
        btnClose = New Button()
        txtUsername = New TextBox()
        Label1 = New Label()
        btnLogin = New Button()
        Panel1.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.Anchor = AnchorStyles.None
        Panel1.BackColor = Color.Transparent
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(txtPassword)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(btnClose)
        Panel1.Controls.Add(txtUsername)
        Panel1.Controls.Add(Label1)
        Panel1.Controls.Add(btnLogin)
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(775, 449)
        Panel1.TabIndex = 8
        ' 
        ' Label3
        ' 
        Label3.AutoSize = True
        Label3.BackColor = Color.White
        Label3.Font = New Font("Georgia", 24.0F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label3.Location = New Point(468, 33)
        Label3.Name = "Label3"
        Label3.Size = New Size(114, 38)
        Label3.TabIndex = 14
        Label3.Text = "Login"
        ' 
        ' txtPassword
        ' 
        txtPassword.BackColor = SystemColors.InactiveBorder
        txtPassword.Font = New Font("Segoe UI", 15.75F)
        txtPassword.Location = New Point(509, 198)
        txtPassword.Name = "txtPassword"
        txtPassword.Size = New Size(208, 35)
        txtPassword.TabIndex = 13
        ' 
        ' Label2
        ' 
        Label2.AutoSize = True
        Label2.BackColor = Color.White
        Label2.Font = New Font("Segoe UI", 20.25F, FontStyle.Bold)
        Label2.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(64))
        Label2.Location = New Point(357, 195)
        Label2.Name = "Label2"
        Label2.Size = New Size(146, 37)
        Label2.TabIndex = 12
        Label2.Text = "Password:"
        ' 
        ' btnClose
        ' 
        btnClose.BackColor = Color.LightSkyBlue
        btnClose.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold)
        btnClose.Location = New Point(586, 311)
        btnClose.Name = "btnClose"
        btnClose.Size = New Size(158, 55)
        btnClose.TabIndex = 11
        btnClose.Text = "Close"
        btnClose.UseVisualStyleBackColor = False
        ' 
        ' txtUsername
        ' 
        txtUsername.BackColor = SystemColors.InactiveBorder
        txtUsername.Font = New Font("Segoe UI", 15.75F)
        txtUsername.Location = New Point(509, 126)
        txtUsername.Name = "txtUsername"
        txtUsername.Size = New Size(208, 35)
        txtUsername.TabIndex = 10
        ' 
        ' Label1
        ' 
        Label1.AutoSize = True
        Label1.BackColor = Color.White
        Label1.Font = New Font("Segoe UI", 20.25F, FontStyle.Bold)
        Label1.ForeColor = Color.FromArgb(CByte(0), CByte(0), CByte(64))
        Label1.Location = New Point(350, 124)
        Label1.Name = "Label1"
        Label1.Size = New Size(153, 37)
        Label1.TabIndex = 9
        Label1.Text = "Username:"
        ' 
        ' btnLogin
        ' 
        btnLogin.BackColor = Color.Navy
        btnLogin.Font = New Font("Segoe UI", 18.0F, FontStyle.Bold)
        btnLogin.ForeColor = Color.White
        btnLogin.Location = New Point(409, 311)
        btnLogin.Name = "btnLogin"
        btnLogin.Size = New Size(158, 55)
        btnLogin.TabIndex = 8
        btnLogin.Text = "Login"
        btnLogin.UseVisualStyleBackColor = False
        ' 
        ' LoginForm
        ' 
        AutoScaleDimensions = New SizeF(7.0F, 15.0F)
        AutoScaleMode = AutoScaleMode.Font
        BackColor = Color.AliceBlue
        BackgroundImage = My.Resources.Resources.Modern_Medical_Login_Background
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(772, 450)
        Controls.Add(Panel1)
        Name = "LoginForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "LOGIN"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents Label3 As Label
    Friend WithEvents txtPassword As TextBox
    Friend WithEvents Label2 As Label
    Friend WithEvents btnClose As Button
    Friend WithEvents txtUsername As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents btnLogin As Button
End Class
