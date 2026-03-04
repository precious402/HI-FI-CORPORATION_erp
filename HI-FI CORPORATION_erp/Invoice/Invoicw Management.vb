Imports System.IO
Imports System.Data.OleDb

Public Class Invoicw_Management


    '  Dim CreateInvoice As String
    Dim EditInvoice As String
    Dim PrintInvoice As String
    Dim DeleteInvoice As String
    Dim Fliter As String
    Private invoiceFilePath As String = "C:\Temp\Create_Invoice.csv"
    Public Shared dgvInvoices As DataGridView
    Private Sub Label2_Click(sender As Object, e As EventArgs) Handles Label2.Click

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles btnCreateInvoive.Click
        Create_Invoice.ShowDialog()
    End Sub

    Private Sub Panel3_Paint(sender As Object, e As PaintEventArgs) Handles Panel3.Paint

    End Sub

    'Private Sub Button6_Click(sender As Object, e As EventArgs) Handles btnSaveInvoice.Click
    '    ' SaveTofile()
    '    Invoice_Report.ShowDialog()
    'End Sub
    'Sub SaveTofile()
    '    Dim DirectoryPath As String = "C:\Temp\sales"
    '    Dim filePath As String = System.IO.Path.Combine(DirectoryPath, "Invoice_data.txt")
    '    'Ensure the directory exists 
    '    If Not System.IO.Directory.Exists(DirectoryPath) Then
    '        System.IO.Directory.CreateDirectory(DirectoryPath)
    '    End If
    '    'Write all relevent variables to the file 
    '    Using writer As New System.IO.StreamWriter(filePath, False) 'False to overwrite
    '        writer.WriteLine("EditInvoice=" & EditInvoice)
    '        writer.WriteLine("PrintInvoice=" & PrintInvoice)
    '        writer.WriteLine("DeleteInvoice=" & DeleteInvoice)
    '        writer.WriteLine("Fliter=" & Fliter)
    '        '  writer.WriteLine("CreateInvoice" & CreateInvoice)



    '    End Using
    'End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btnNewPayment.Click
        Paymentfrm.ShowDialog()
    End Sub

    Private Sub Invoice_Management_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadInvoices()

        dgvInvoices = Me.DataGridView1
        LoadData()
        UpdateInvoiceStatus()
    End Sub
    Public Sub LoadInvoices()

        '***************************************
        ' 1. Ensure Columns Exist Only Once
        '***************************************
        'If DataGridView1.Columns.Count = 0 Then

        '    DataGridView1.Columns.Add("InvoiceID", "InvoiceID")          ' parts(0)
        '    DataGridView1.Columns.Add("Customer", "Customer")            ' parts(3)
        '    DataGridView1.Columns.Add("InvoiceDate", "Invoice Date")     ' parts(2)
        '    DataGridView1.Columns.Add("DueDate", "Due Date")             ' parts(4)
        '    DataGridView1.Columns.Add("Product", "Product")              ' parts(7)
        '    DataGridView1.Columns.Add("Quantity", "Quantity")            ' parts(8)
        '    DataGridView1.Columns.Add("Unit Price", "Unit Price")        ' parts(9)
        '    DataGridView1.Columns.Add("Tax", "Tax")                      ' parts(12)
        '    DataGridView1.Columns.Add("AmountDue", "Amount Due")         ' parts(14)
        '    DataGridView1.Columns.Add("Status", "Status")                ' parts(5)
        '    DataGridView1.Columns.Add("Terms", "Terms")                ' parts(6)

        'End If

        '***************************************
        ' 2. Clear Old Rows
        '***************************************
        'DataGridView1.Rows.Clear()

        '***************************************
        ' 3. Ensure CSV exists
        '***************************************
        If Not File.Exists(invoiceFilePath) Then
            MessageBox.Show("Invoice file not found: " & invoiceFilePath)
            Exit Sub
        End If

        Dim lines = File.ReadAllLines(invoiceFilePath)

        '***************************************
        ' 4. READ CSV LINES
        '***************************************
        For i As Integer = 1 To lines.Length - 1 ' Skip header row

            Dim parts = lines(i).Split(","c).Select(Function(p) p.Trim(""""c)).ToArray()

            ' Ensure enough fields exist
            If parts.Length >= 15 Then

                DataGridView1.Rows.Add(
                    parts(0),   ' InvoiceID
                    parts(3),   ' Customer
                    parts(2),   ' InvoiceDate
                    parts(1),   ' DueDate
                    parts(7),   ' Product
                    parts(8),   ' Quantity
                    parts(9),'UnitPrice
                    parts(12),   ' Tax
                    parts(14),  ' AmountDue
                    parts(5),    ' Status
                    parts(6) 'Terms
    )

            End If

        Next

        '***************************************
        ' 5. Count rows
        '***************************************
        Label11.Text = (DataGridView1.Rows.Count - 1).ToString()

    End Sub
    Private Sub dgvInvoices_CellClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
        If e.RowIndex >= 0 Then
            If dgvInvoices.SelectedRows.Count = 0 Then
                MessageBox.Show("Please select an invoice.")
                Exit Sub
            End If

            Dim row As DataGridViewRow = dgvInvoices.SelectedRows(0)
            Dim Status As String = row.Cells("Status").Value.ToString()

            If Status = "Paid" Then
                MessageBox.Show("This invoice is already fully paid.")
                Exit Sub
            End If
            Dim Paymentfrm As New Paymentfrm

            Paymentfrm.TextBox2.Text = DataGridView1.Rows(e.RowIndex).Cells("Invoice_ID").Value.ToString()
            Paymentfrm.TextBox1.Text = DataGridView1.Rows(e.RowIndex).Cells("Customer").Value.ToString()
            Paymentfrm.TextBox3.Text = DataGridView1.Rows(e.RowIndex).Cells("Total_Amount").Value.ToString()
            Paymentfrm.TextBox5.Text = DataGridView1.Rows(e.RowIndex).Cells("Status").Value.ToString()

            Paymentfrm.ShowDialog()
        End If
    End Sub
    Public Sub UpdateInvoiceStatus()
        Dim overdueCount As Integer = 0
        Dim paidCount As Integer = 0
        Dim outstandingCount As Integer = 0

        For Each row As DataGridViewRow In DataGridView1.Rows
            If row.IsNewRow Then Continue For

            Dim status As String = row.Cells("status").Value.ToString
            Dim DueDate As Date
            If status = "Paid" Then
                paidCount += 1
                row.DefaultCellStyle.BackColor = Color.LightGreen
            ElseIf Today > DueDate.AddDays(1) Then
                overdueCount += 1
                row.DefaultCellStyle.BackColor = Color.Red
                row.Cells("status").Value = "Overdue"
            Else
                outstandingCount += 1
                row.DefaultCellStyle.BackColor = Color.Yellow
            End If
        Next
        Label9.Text = outstandingCount.ToString
        Label10.Text = paidCount.ToString
        Label11.Text = overdueCount.ToString

    End Sub


    Public Sub LoadData()
        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                Dim sql As String = "Select * FROM[Create_Invoice]"
                Dim adapter As New OleDbDataAdapter(sql, conn)
                Dim table As New DataTable
                adapter.Fill(table)
                DataGridView1.DataSource = table
            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to load data: " & ex.Message)
        End Try
    End Sub

    Private Sub btnPrintInvoice_Click(sender As Object, e As EventArgs) Handles btnPrintInvoice.Click

    End Sub

    Private Sub btnEditInvoice_Click(sender As Object, e As EventArgs) Handles btnEditInvoice.Click
        Bank_Account.ShowDialog()
    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub

    Private Sub btnDeleteInvoice_Click(sender As Object, e As EventArgs) Handles btnDeleteInvoice.Click
        Account_Payables.ShowDialog()
    End Sub
End Class