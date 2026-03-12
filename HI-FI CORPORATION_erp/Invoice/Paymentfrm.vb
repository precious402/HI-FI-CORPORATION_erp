
Imports System.IO
Imports System.Data.OleDb
Imports System.Diagnostics
Public Class Paymentfrm
    Public Property SelectedInvoice_No As String
    Dim Customer As String
    'When form load
    Private Sub Paymentfrm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ComboBox1.Items.Add("Cash")
        ComboBox1.Items.Add("Debit Card")
        ComboBox1.Items.Add("Credit Card")
        ComboBox1.Items.Add("EFT")
        ComboBox1.Items.Add("Voucher")
        'LoadBank_Account()



        ComboBox2.Items.Add("Capitec")
        ComboBox2.Items.Add("FNB")
        ComboBox2.Items.Add("Standard Bank")
    End Sub

    'Public Sub LoadBank_Account()

    '    Using conn As New OleDbConnection(connectionString)

    '        conn.Open()

    '        Dim da As New OleDbDataAdapter("SELECT Account_ID, Account_Name FROM Bank_Account WHERE IsActive =Yes", conn)
    '        Dim dt As New DataTable
    '        da.Fill(dt)
    '        ComboBox2.DataSource = dt
    '        ComboBox2.DisplayMember = "Account_Name"
    '        ComboBox2.ValueMember = "Account_ID"
    '        ComboBox2.SelectedIndex = -1
    '    End Using

    'End Sub


    'Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
    '    Try


    '        Using cmd As New OleDbCommand("INSERT INTO [Payment] (Customer_Name, Invoice_Number, Payment_Method, Status, Reference_Number, Amount, Amount_Paid, Change) VALUES (?,?,?,?,?,?,?,?)", conn)

    '            cmd.Parameters.AddWithValue("@PO_Date", TextBox1.Text)
    '            cmd.Parameters.AddWithValue("@Product", TextBox2.Text)
    '            cmd.Parameters.AddWithValue("@Quantity", DateTimePicker1.Value.Date)
    '            cmd.Parameters.AddWithValue("@Unit_Cost", ComboBox1.Text)
    '            cmd.Parameters.AddWithValue("@Discount", TextBox5.Text)
    '            cmd.Parameters.AddWithValue("@LineTotal", TextBox4)
    '            cmd.Parameters.AddWithValue("@VAT", TextBox7.Text)
    '            cmd.Parameters.AddWithValue("@Total", ComboBox2.Text)
    '            cmd.ExecuteNonQuery()
    '        End Using

    '    Catch ex As Exception
    '        MessageBox.Show(ex.Message)
    '    End Try
    'End Sub

    'Calculate Change As User types
    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs) Handles TextBox3.TextChanged

    End Sub

    'Main Payment Process
    Private Sub ProcessPayment()
        'Validate payment method
        If ComboBox1.SelectedIndex = -1 Then
            MessageBox.Show("Please select a payment method.", "Payment Method Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        'Validate amount paid
        If TextBox3.Text.Trim() = "" Then
            MessageBox.Show("Please enter the amount paid.", "Amount Required", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Dim Total As Decimal
        Dim Paid As Decimal

        If Not Decimal.TryParse(TextBox7.Text, Total) Then
            MessageBox.Show("Invalid Amount Paid.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        'Check if enough money is given 
        If Paid < Total Then
            'MessageBox.Show("Amount Paid is less than Total.", "Insufficient Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        'Calculate Change
        TextBox7.Text = (Paid - Total).ToString("0.00")

        'Update invoice sattus immediately

        'UpdateInvoiceAsPaid()

        'Save Payment to CSV
        SavePayment()

        'Success message
        MessageBox.Show("Payment saved successfully and invoice marked as Paid!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        'Close form
        Me.Close()
    End Sub

    ' Update Invoice Management datagrid

    'Private Sub UpdateInvoiceAsPaid()
    '    For Each row As DataGridViewRow In Invoicw_Management.DataGridView1.Rows
    '        'If row.Cells("InvoiceID").Value.ToString() = Invoice_NO Then
    '        row.Cells("Status").Value = "Paid"

    '        'Optional: highlight the row in green
    '        row.DefaultCellStyle.BackColor = Color.LightGreen
    '        Exit For
    '        'End If
    '    Next

    'End Sub

    ' Save Payment To CSV
    Private Sub SavePayment()

    End Sub

    Public Sub ShowStack()
        Dim st As New StackTrace(True)
        MessageBox.Show(st.ToString)
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        ProcessPayment()

        Dim PaymentAmount As Decimal = CDec(TextBox7.Text)
        Dim Invoice_ID As String = TextBox2.Text
        TextBox5.Text = "Paid"
        Using conn As New OleDbConnection(connectionString)
            conn.Open()
            'Get current balance
            Dim trans = conn.BeginTransaction()

            Try
                Dim getcmd As New OleDbCommand("SELECT Total_Amount FROM Create_Invoice WHERE Invoice_ID =?", conn, trans)

                getcmd.Parameters.AddWithValue("@Invoice_ID", Invoice_ID)

                Dim dr = getcmd.ExecuteReader()


                Dim currentPaid As Decimal = 0
                Dim currentBalance As Decimal = 0

                If dr.Read() Then
                    If Not IsDBNull(dr("Total_Amount")) Then
                        currentBalance = Convert.ToDecimal(dr("Total_Amount"))
                    End If
                End If
                dr.Close()

                Dim newPaid As Decimal = currentPaid + PaymentAmount
                Dim NewBalance As Decimal = currentBalance - PaymentAmount

                Dim NewStatus As String

                If NewBalance < 0 Then
                    NewBalance = 0
                    NewStatus = "Paid"
                Else
                    NewStatus = "Partially Paid"
                End If

                TextBox8.Text = NewBalance
                ' Update Invoice
                Dim Updatecmd As New OleDbCommand(
                    "UPDATE Create_Invoice
                    SET Status = ?
                    WHERE Invoice_ID = ?", conn, trans)

                Updatecmd.Parameters.AddWithValue("@Status", NewStatus)
                Updatecmd.Parameters.AddWithValue("@Invoice_ID", Invoice_ID)
                Updatecmd.ExecuteNonQuery()

                trans.Commit()
                Try
                    Dim sql As String = "INSERT INTO [Payment] (Customer_Name, Invoice_Number, Payment_Date, Payment_Method, Status, Reference_Number, Total_Due, Payment_Amount, OutStanding, Bank_Name, Balance)" & "VALUES (?,?,?,?,?,?,?,?,?,?,?)"



                    Using cmd As New OleDbCommand(sql, conn, trans)

                        cmd.Parameters.AddWithValue("?", TextBox1.Text)
                        cmd.Parameters.AddWithValue("?", TextBox2.Text)
                        cmd.Parameters.AddWithValue("?", DateTimePicker1.Value.Date)
                        cmd.Parameters.AddWithValue("?", ComboBox1.Text)
                        cmd.Parameters.AddWithValue("?", TextBox5.Text)
                        cmd.Parameters.AddWithValue("?", TextBox4)
                        cmd.Parameters.AddWithValue("?", TextBox3.Text)
                        cmd.Parameters.AddWithValue("?", TextBox7.Text)
                        cmd.Parameters.AddWithValue("?", ComboBox2.Text)
                        cmd.Parameters.AddWithValue("?", TextBox6.Text)
                        cmd.Parameters.AddWithValue("?", TextBox8.Text)
                        cmd.ExecuteNonQuery()
                    End Using

                    Using cmd As New OleDbCommand("UPDATE Create_Invoice SET Total_Amount =?, Status =? WHERE Invoice_ID =?", conn, trans)
                        cmd.Parameters.AddWithValue("?", NewBalance)
                        cmd.Parameters.AddWithValue("?", NewStatus)
                        cmd.Parameters.AddWithValue("?", GenerateInvoiceID())
                        cmd.ExecuteNonQuery()

                    End Using

                    Dim sqlBank = "UPDATE Bank_Account SET Closing_Balance = Closing_Balance - ? WHERE Account_ID "
                    Using cmdStock As New OleDbCommand(sqlBank, conn, trans)

                        cmdStock.Parameters.AddWithValue("?", PaymentAmount)
                        cmdStock.Parameters.AddWithValue("?", SelectedInvoice_No)
                        cmdStock.ExecuteNonQuery()
                    End Using


                Catch ex As Exception
                    MessageBox.Show(ex.Message)
                End Try

                MessageBox.Show("Payment saved Successfully")

                If Application.OpenForms().OfType(Of Order_form).Any Then
                    Dim Frm As Order_form = Application.OpenForms().OfType(Of Order_form).First

                    Frm.LoadData()
                    Frm.ColorGrid()
                End If
                conn.Close()
            Catch ex As Exception
                trans.Rollback()
                MessageBox.Show("Error saving payment:" & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                MessageBox.Show("Stack Trace:" & ex.StackTrace)

                Debug.WriteLine(ex.ToString)
            End Try

        End Using

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        ProcessPayment()
    End Sub

    Private Sub TextBox6_TextChanged(sender As Object, e As EventArgs) Handles TextBox6.TextChanged
        'Dim Total As Decimal
        'Dim Paid As Decimal

        'Decimal.TryParse(TextBox6.Text, Total)
        'Decimal.TryParse(TextBox3.Text, Paid)

        'If Paid >= Total Then
        '    TextBox7.Text = (Paid - Total).ToString("0.00")
        'Else
        '    TextBox7.Text = "0.00"

        'End If

        'Dim Amount As Decimal
        'Dim newBalance As Decimal
        'Dim AmountPaid As Decimal

        'Decimal.TryParse(TextBox7.Text, Amount)
        'Decimal.TryParse(TextBox8.Text, newBalance)
        'Decimal.TryParse(TextBox7.Text, AmountPaid)

        'If AmountPaid < Amount Then
        '    TextBox8.Text = ""
        'End If
    End Sub

    Private Sub ComboBox2_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged
        If ComboBox2.SelectedIndex >= 0 Then
            ' SelectedInvoice_No = ComboBox2.SelectedValue.ToString
        End If
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        'My.Settings.UserName = 
    End Sub

    Private Sub TextBox8_TextChanged(sender As Object, e As EventArgs) Handles TextBox8.TextChanged

    End Sub

    Private Sub TextBox7_TextChanged(sender As Object, e As EventArgs) Handles TextBox7.TextChanged
        Dim Total As Decimal
        Dim Paid As Decimal

        Decimal.TryParse(TextBox7.Text, Total)
        Decimal.TryParse(TextBox3.Text, Paid)
        If Paid >= Total Then
            TextBox6.Text = (Paid - Total).ToString("0.00")
        Else
            TextBox6.Text = "0.00"
        End If
    End Sub
End Class