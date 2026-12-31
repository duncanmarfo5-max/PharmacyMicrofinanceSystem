
Public Class PharmacyForm

    ' FORM LOAD
    Private Sub PharmacyForm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        cmbMedicine.Items.Clear()

        cmbMedicine.Items.Add("Basic Medicines")
        cmbMedicine.Items.Add("Antibiotics")
        cmbMedicine.Items.Add("Specialized Medicines")

        cmbMedicine.SelectedIndex = -1

    End Sub

    ' CALCULATE PHARMACY BILL
    Private Sub btnCalculate_Click(sender As Object, e As EventArgs) Handles btnCalculate.Click

        Dim medicinePrice As Double = 0
        Dim quantity As Integer
        Dim medicineCharges As Double
        Dim serviceCharges As Double = 0
        Dim subtotal As Double
        Dim vat As Double
        Dim finalBill As Double

        ' Validate customer name
        If txtCustomerName.Text.Trim() = "" Then
            MessageBox.Show("Please enter the customer name.")
            txtCustomerName.Focus()
            Exit Sub
        End If

        ' Validate medicine selection
        If cmbMedicine.SelectedIndex = -1 Then
            MessageBox.Show("Please select a medicine category.")
            cmbMedicine.Focus()
            Exit Sub
        End If

        ' Validate quantity
        If Not Integer.TryParse(txtQuantity.Text, quantity) OrElse quantity <= 0 Then
            MessageBox.Show("Please enter a valid quantity.")
            txtQuantity.Focus()
            Exit Sub
        End If

        ' Determine medicine price
        Select Case cmbMedicine.Text

            Case "Basic Medicines"
                medicinePrice = 120

            Case "Antibiotics"
                medicinePrice = 250

            Case "Specialized Medicines"
                medicinePrice = 400

        End Select

        ' Calculate medicine charges
        medicineCharges = medicinePrice * quantity

        ' Calculate additional services
        If chkBP.Checked Then
            serviceCharges += 40
        End If

        If chkSugar.Checked Then
            serviceCharges += 60
        End If

        If chkConsultation.Checked Then
            serviceCharges += 100
        End If

        ' Calculate subtotal, VAT and final bill
        subtotal = medicineCharges + serviceCharges

        vat = subtotal * 0.15

        finalBill = subtotal + vat

        ' Display results
        lblMedicineCharges.Text = "Medicine Charges: GHS " & medicineCharges.ToString("N2")

        lblServiceCharges.Text = "Service Charges: GHS " & serviceCharges.ToString("N2")

        lblSubtotal.Text = "Subtotal: GHS " & subtotal.ToString("N2")

        lblVAT.Text = "VAT (15%): GHS " & vat.ToString("N2")

        lblFinalBill.Text = "Final Bill: GHS " & finalBill.ToString("N2")

        ' Check transaction category
        If finalBill > 3000 Then

            lblCategory.Text = "High-Value Pharmacy Transaction"
            lblCategory.ForeColor = Color.Red

        Else

            lblCategory.Text = "Normal Pharmacy Transaction"
            lblCategory.ForeColor = Color.Green

        End If

    End Sub

    ' CLEAR BUTTON
    Private Sub btnClear_Click(sender As Object, e As EventArgs) Handles btnClear.Click

        txtCustomerName.Clear()
        txtQuantity.Clear()

        cmbMedicine.SelectedIndex = -1

        chkBP.Checked = False
        chkSugar.Checked = False
        chkConsultation.Checked = False

        lblMedicineCharges.Text = ""
        lblServiceCharges.Text = ""
        lblSubtotal.Text = ""
        lblVAT.Text = ""
        lblFinalBill.Text = ""
        lblCategory.Text = ""

        txtCustomerName.Focus()

    End Sub

    ' BACK BUTTON
    Private Sub btnBack_Click(sender As Object, e As EventArgs) Handles btnBack.Click

        DashboardForm.Show()
        Me.Hide()

    End Sub

End Class
