
Imports System.IO
Public Class Paymentfrm

    'When form load
    Private Sub Paymentfrm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ComboBox1.Items.AddRange(New String() {"Cash", "Card", "EFT"})
    End Sub


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        ProcessPayment()
    End Sub

    'Calculate Change As User types
    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs) Handles TextBox3.TextChanged
        Dim Total As Decimal
        Dim Paid As Decimal

        Decimal.TryParse(TextBox6.Text, Total)
        Decimal.TryParse(TextBox3.Text, Paid)

        If Paid >= Total Then
            TextBox7.Text = (Paid - Total).ToString("0.00")
        Else
            TextBox7.Text = "0.00"
        End If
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

        If Not Decimal.TryParse(TextBox6.Text, Total) Then
            MessageBox.Show("Invalid Amount Paid.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Return
        End If

        'Check if enough money is given 
        If Paid < Total Then
            MessageBox.Show("Amount Paid is less than Total.", "Insufficient Amount", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        'Calculate Change
        TextBox7.Text = (Paid - Total).ToString("0.00")

        'Update invoice sattus immediately

        UpdateInvoiceAsPaid(TextBox2.Text)

        'Save Payment to CSV
        SavePayment()

        'Success message
        MessageBox.Show("Payment saved successfully and invoice marked as Paid!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)

        'Close form
        Me.Close()
    End Sub

    'Update Invoice Management datagrid

    Private Sub UpdateInvoiceAsPaid(InvoiceNo As String)
        For Each row As DataGridViewRow In Invoicw_Management.DataGridView1.Rows
            If row.Cells("InvoiceID").Value.ToString() = InvoiceNo Then
                row.Cells("Status").Value = "Paid"

                'Optional: highlight the row in green
                row.DefaultCellStyle.BackColor = Color.LightGreen
                Exit For
            End If
        Next

    End Sub

    'Save Payment to CSV
    Private Sub SavePayment()
        Try
            Dim filePath As String = "C:\Temp\Payments.csv"

            'Ensure folder exists
            If Not Directory.Exists("C:\Temp") Then
                Directory.CreateDirectory("C:\Temp")
            End If

            'Create file with headers if missing

            If Not File.Exists(filePath) Then
                Using writer As New StreamWriter(filePath, False)
                    writer.WriteLine("InovoiceNo,Customer,PaymentMethod,TotalAmount,Amount,Change,PaymentDate")

                End Using
            End If

            'Append payment entry
            Using writer As New StreamWriter(filePath, True)
                writer.WriteLine(TextBox2.Text & "," &
                                 TextBox1.Text & "," &
                                 ComboBox1.Text & "," &
                                 TextBox6.Text & "," &
                                 TextBox3.Text & "," &
                                 TextBox7.Text & "," &
                                 DateTime.Now.ToString("YYYY-MM-DD-HH:mm:ss"))
            End Using
        Catch ex As Exception
            MessageBox.Show("Error saving payment:" & ex.Message)
        End Try
    End Sub
End Class