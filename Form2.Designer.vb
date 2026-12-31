<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class PharmacyForm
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
        grpBillSummary = New GroupBox()
        lblVAT = New Label()
        lblSubtotal = New Label()
        lblCategory = New Label()
        lblFinalBill = New Label()
        lblServiceCharges = New Label()
        lblMedicineCharges = New Label()
        Label4 = New Label()
        btnBack = New Button()
        btnClear = New Button()
        chkConsultation = New CheckBox()
        chkSugar = New CheckBox()
        txtQuantity = New TextBox()
        Label3 = New Label()
        Label2 = New Label()
        txtCustomerName = New TextBox()
        Label1 = New Label()
        cmbMedicine = New ComboBox()
        chkBP = New CheckBox()
        btnCalculate = New Button()
        Panel1.SuspendLayout()
        grpBillSummary.SuspendLayout()
        SuspendLayout()
        ' 
        ' Panel1
        ' 
        Panel1.Anchor = AnchorStyles.None
        Panel1.BackColor = Color.Transparent
        Panel1.Controls.Add(grpBillSummary)
        Panel1.Controls.Add(Label4)
        Panel1.Controls.Add(btnBack)
        Panel1.Controls.Add(btnClear)
        Panel1.Controls.Add(chkConsultation)
        Panel1.Controls.Add(chkSugar)
        Panel1.Controls.Add(txtQuantity)
        Panel1.Controls.Add(Label3)
        Panel1.Controls.Add(Label2)
        Panel1.Controls.Add(txtCustomerName)
        Panel1.Controls.Add(Label1)
        Panel1.Controls.Add(cmbMedicine)
        Panel1.Controls.Add(chkBP)
        Panel1.Controls.Add(btnCalculate)
        Panel1.Location = New Point(0, 0)
        Panel1.Name = "Panel1"
        Panel1.Size = New Size(902, 561)
        Panel1.TabIndex = 0
        ' 
        ' grpBillSummary
        ' 
        grpBillSummary.BackColor = Color.Transparent
        grpBillSummary.Controls.Add(lblVAT)
        grpBillSummary.Controls.Add(lblSubtotal)
        grpBillSummary.Controls.Add(lblCategory)
        grpBillSummary.Controls.Add(lblFinalBill)
        grpBillSummary.Controls.Add(lblServiceCharges)
        grpBillSummary.Controls.Add(lblMedicineCharges)
        grpBillSummary.Font = New Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        grpBillSummary.Location = New Point(543, 128)
        grpBillSummary.Name = "grpBillSummary"
        grpBillSummary.Size = New Size(354, 304)
        grpBillSummary.TabIndex = 27
        grpBillSummary.TabStop = False
        grpBillSummary.Text = "BILL SUMMARY"
        ' 
        ' lblVAT
        ' 
        lblVAT.Font = New Font("Microsoft Sans Serif", 14.25F)
        lblVAT.Location = New Point(6, 172)
        lblVAT.Name = "lblVAT"
        lblVAT.Size = New Size(348, 33)
        lblVAT.TabIndex = 9
        lblVAT.Text = "VAT(15%):"
        ' 
        ' lblSubtotal
        ' 
        lblSubtotal.Font = New Font("Microsoft Sans Serif", 14.25F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblSubtotal.Location = New Point(6, 139)
        lblSubtotal.Name = "lblSubtotal"
        lblSubtotal.Size = New Size(348, 33)
        lblSubtotal.TabIndex = 8
        lblSubtotal.Text = "Subtotal:"
        ' 
        ' lblCategory
        ' 
        lblCategory.BackColor = Color.Honeydew
        lblCategory.Font = New Font("Microsoft Sans Serif", 15.75F)
        lblCategory.Location = New Point(6, 251)
        lblCategory.Name = "lblCategory"
        lblCategory.Size = New Size(348, 37)
        lblCategory.TabIndex = 7
        lblCategory.Text = "Category:"
        ' 
        ' lblFinalBill
        ' 
        lblFinalBill.BackColor = Color.Navy
        lblFinalBill.Font = New Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold, GraphicsUnit.Point, CByte(0))
        lblFinalBill.ForeColor = Color.White
        lblFinalBill.Location = New Point(6, 218)
        lblFinalBill.Name = "lblFinalBill"
        lblFinalBill.Size = New Size(348, 33)
        lblFinalBill.TabIndex = 6
        lblFinalBill.Text = "FinalBill:"
        ' 
        ' lblServiceCharges
        ' 
        lblServiceCharges.Anchor = AnchorStyles.Top Or AnchorStyles.Bottom Or AnchorStyles.Left
        lblServiceCharges.Font = New Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold)
        lblServiceCharges.Location = New Point(6, 73)
        lblServiceCharges.Name = "lblServiceCharges"
        lblServiceCharges.Size = New Size(348, 32)
        lblServiceCharges.TabIndex = 5
        lblServiceCharges.Text = "Service Charges:"
        ' 
        ' lblMedicineCharges
        ' 
        lblMedicineCharges.Font = New Font("Microsoft Sans Serif", 15.75F, FontStyle.Bold)
        lblMedicineCharges.Location = New Point(6, 39)
        lblMedicineCharges.Name = "lblMedicineCharges"
        lblMedicineCharges.Size = New Size(348, 34)
        lblMedicineCharges.TabIndex = 4
        lblMedicineCharges.Text = "Medicine Charges:"
        ' 
        ' Label4
        ' 
        Label4.BackColor = Color.Navy
        Label4.Font = New Font("Segoe UI Black", 20.25F, FontStyle.Bold Or FontStyle.Italic, GraphicsUnit.Point, CByte(0))
        Label4.ForeColor = Color.White
        Label4.Location = New Point(44, 280)
        Label4.Name = "Label4"
        Label4.Size = New Size(460, 38)
        Label4.TabIndex = 26
        Label4.Text = "Additional Services"
        ' 
        ' btnBack
        ' 
        btnBack.BackColor = SystemColors.InactiveCaption
        btnBack.Font = New Font("Segoe UI", 15.75F)
        btnBack.Location = New Point(484, 454)
        btnBack.Name = "btnBack"
        btnBack.Size = New Size(129, 47)
        btnBack.TabIndex = 25
        btnBack.Text = "Back"
        btnBack.UseVisualStyleBackColor = False
        ' 
        ' btnClear
        ' 
        btnClear.BackColor = Color.PaleTurquoise
        btnClear.Font = New Font("Segoe UI", 15.75F)
        btnClear.Location = New Point(349, 454)
        btnClear.Name = "btnClear"
        btnClear.Size = New Size(129, 47)
        btnClear.TabIndex = 24
        btnClear.Text = "Clear"
        btnClear.UseVisualStyleBackColor = False
        ' 
        ' chkConsultation
        ' 
        chkConsultation.BackColor = Color.Transparent
        chkConsultation.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold)
        chkConsultation.Location = New Point(73, 401)
        chkConsultation.Name = "chkConsultation"
        chkConsultation.Size = New Size(235, 27)
        chkConsultation.TabIndex = 23
        chkConsultation.Text = "Medical Consultation"
        chkConsultation.UseVisualStyleBackColor = False
        ' 
        ' chkSugar
        ' 
        chkSugar.BackColor = Color.Transparent
        chkSugar.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold)
        chkSugar.Location = New Point(73, 364)
        chkSugar.Name = "chkSugar"
        chkSugar.Size = New Size(235, 27)
        chkSugar.TabIndex = 22
        chkSugar.Text = "Blood Sugar Test"
        chkSugar.UseVisualStyleBackColor = False
        ' 
        ' txtQuantity
        ' 
        txtQuantity.BackColor = SystemColors.InactiveBorder
        txtQuantity.Font = New Font("Segoe UI", 14.25F)
        txtQuantity.Location = New Point(304, 229)
        txtQuantity.Name = "txtQuantity"
        txtQuantity.Size = New Size(200, 33)
        txtQuantity.TabIndex = 21
        ' 
        ' Label3
        ' 
        Label3.BackColor = Color.Transparent
        Label3.Font = New Font("Segoe UI", 18F, FontStyle.Bold)
        Label3.Location = New Point(44, 230)
        Label3.Name = "Label3"
        Label3.Size = New Size(254, 32)
        Label3.TabIndex = 20
        Label3.Text = "Quantity Purchased:"
        ' 
        ' Label2
        ' 
        Label2.BackColor = Color.Transparent
        Label2.Font = New Font("Segoe UI", 18F, FontStyle.Bold)
        Label2.Location = New Point(164, 187)
        Label2.Name = "Label2"
        Label2.Size = New Size(134, 32)
        Label2.TabIndex = 19
        Label2.Text = "Medicine:"
        ' 
        ' txtCustomerName
        ' 
        txtCustomerName.BackColor = SystemColors.InactiveBorder
        txtCustomerName.Font = New Font("Segoe UI", 14.25F)
        txtCustomerName.Location = New Point(304, 151)
        txtCustomerName.Name = "txtCustomerName"
        txtCustomerName.Size = New Size(200, 33)
        txtCustomerName.TabIndex = 18
        ' 
        ' Label1
        ' 
        Label1.BackColor = Color.Transparent
        Label1.Font = New Font("Segoe UI", 18F, FontStyle.Bold)
        Label1.Location = New Point(91, 151)
        Label1.Name = "Label1"
        Label1.Size = New Size(207, 33)
        Label1.TabIndex = 17
        Label1.Text = "Customer Name:"
        ' 
        ' cmbMedicine
        ' 
        cmbMedicine.BackColor = SystemColors.InactiveBorder
        cmbMedicine.Font = New Font("Segoe UI", 14.25F)
        cmbMedicine.FormattingEnabled = True
        cmbMedicine.Location = New Point(304, 190)
        cmbMedicine.Name = "cmbMedicine"
        cmbMedicine.Size = New Size(221, 33)
        cmbMedicine.TabIndex = 16
        ' 
        ' chkBP
        ' 
        chkBP.BackColor = Color.Transparent
        chkBP.Font = New Font("Segoe UI Semibold", 14.25F, FontStyle.Bold)
        chkBP.Location = New Point(73, 327)
        chkBP.Name = "chkBP"
        chkBP.Size = New Size(235, 27)
        chkBP.TabIndex = 15
        chkBP.Text = "Blood Pressure Test"
        chkBP.UseVisualStyleBackColor = False
        ' 
        ' btnCalculate
        ' 
        btnCalculate.BackColor = Color.Navy
        btnCalculate.Font = New Font("Segoe UI", 15.75F)
        btnCalculate.ForeColor = Color.White
        btnCalculate.Location = New Point(159, 454)
        btnCalculate.Name = "btnCalculate"
        btnCalculate.Size = New Size(129, 47)
        btnCalculate.TabIndex = 14
        btnCalculate.Text = "Calculate"
        btnCalculate.UseVisualStyleBackColor = False
        ' 
        ' PharmacyForm
        ' 
        AutoScaleDimensions = New SizeF(7F, 15F)
        AutoScaleMode = AutoScaleMode.Font
        BackgroundImage = My.Resources.Resources.Pharmacy_Billing_Blue_Wave_Template
        BackgroundImageLayout = ImageLayout.Stretch
        ClientSize = New Size(899, 561)
        Controls.Add(Panel1)
        MinimumSize = New Size(900, 600)
        Name = "PharmacyForm"
        StartPosition = FormStartPosition.CenterScreen
        Text = "  PHARMACY FORM"
        Panel1.ResumeLayout(False)
        Panel1.PerformLayout()
        grpBillSummary.ResumeLayout(False)
        ResumeLayout(False)
    End Sub

    Friend WithEvents Panel1 As Panel
    Friend WithEvents grpBillSummary As GroupBox
    Friend WithEvents lblVAT As Label
    Friend WithEvents lblSubtotal As Label
    Friend WithEvents lblCategory As Label
    Friend WithEvents lblFinalBill As Label
    Friend WithEvents lblServiceCharges As Label
    Friend WithEvents lblMedicineCharges As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents btnBack As Button
    Friend WithEvents btnClear As Button
    Friend WithEvents chkConsultation As CheckBox
    Friend WithEvents chkSugar As CheckBox
    Friend WithEvents txtQuantity As TextBox
    Friend WithEvents Label3 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents txtCustomerName As TextBox
    Friend WithEvents Label1 As Label
    Friend WithEvents cmbMedicine As ComboBox
    Friend WithEvents chkBP As CheckBox
    Friend WithEvents btnCalculate As Button
End Class
