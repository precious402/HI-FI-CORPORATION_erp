Imports System.Data.OleDb
Public Class Account_Payables

    Public Property SelectedInvoice_No As Decimal
    Public Property Unit_Cost As Integer
    'Public Property SelectedRows As String
    Private Sub Account_Payables_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
        UpdateInvoiceStatus()
        LoadSuppliers()
    End Sub

    Public Sub LoadData()
        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()
                Dim sql As String = "SELECT * FROM [Order]"
                Dim adapter As New OleDbDataAdapter(sql, conn)
                Dim table As New DataTable
                adapter.Fill(table)
                DataGridView1.DataSource = table
            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to load data:" & ex.Message)
        End Try
    End Sub

    'Private Sub DataGridView1_CellCLICK(Sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellClick
    '    If e.RowIndex < 0 Then Exit Sub

    '    If DataGridView1.SelectedRows.Count = 0 Then
    '        MessageBox.Show("Please select an invoice.")
    '        Exit Sub
    '    End If

    '    Dim row As DataGridViewRow = DataGridView1.SelectedRows(0)
    '    Dim Status As String = row.Cells("Status").Value.ToString()

    '    If Status = "Paid" Then
    '        MessageBox.Show("This invoice is already fully paid")
    '        Exit Sub
    '    End If

    '    Using Paymentfrm As New Paymentfrm()
    '        Paymentfrm.TextBox1.Text = row.Cells("Supplier").Value.ToString()
    '        'Paymentfrm.TextBox2.Text = SelectedRow.Cells("Invouice_ID").Value.ToString()
    '        Paymentfrm.TextBox3.Text = row.Cells("Unit_Cost").Value.ToString()
    '        ' Paymentfrm.TextBox7.Text = SelectedRow.Cells("Total ").Value.ToString()
    '        Paymentfrm.TextBox5.Text = row.Cells("Status").Value.ToString()


    '    End Using
    'End Sub

    Private Sub LoadSuppliers()
        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()
                Dim cmd As New OleDbCommand("SELECT Supplier_Name FROM [Suppliers] ORDER BY Supplier_Name", conn)
                Using reader As OleDbDataReader = cmd.ExecuteReader
                    ComboBox1.Items.Clear()
                    While reader.Read()
                        ComboBox1.Items.Add(reader("Supplier_Name").ToString)
                    End While
                End Using

            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to load supplier:" & ex.Message)
        End Try
    End Sub

    Public Sub UpdateInvoiceStatus()

        Dim PaidCount As Integer = 0
        Dim OutStandingCount As Integer = 0

        For Each row As DataGridViewRow In DataGridView1.Rows
            If Not row.IsNewRow AndAlso row.Cells("Status").Value IsNot Nothing Then

                Dim Status As String = row.Cells("Status").Value.ToString().Trim()

                If Status = "Paid" Then
                    row.DefaultCellStyle.BackColor = Color.LightSkyBlue
                    PaidCount += 1

                ElseIf Status = "Pending" Then
                    row.DefaultCellStyle.BackColor = Color.LightPink

                    OutStandingCount += 1
                    'If row.Cells("Status").Value.ToString() = "Paid" Then
                    '    row.DefaultCellStyle.BackColor = Color.LightBlue

                    'ElseIf row.Cells("Status").Value.ToString() = "Pending" Then

                    '    row.DefaultCellStyle.BackColor = Color.LightPink

                End If
            End If
        Next

        Label9.Text = PaidCount.ToString
        Label8.Text = OutStandingCount.ToString
        Label7.Text = (DataGridView1.Rows.Count - 1).ToString()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select an order to apply Payment.", "No Selection")
            Exit Sub
        End If

        Dim SelectedRow As DataGridViewRow = DataGridView1.SelectedRows(0)
        Dim Status As String = SelectedRow.Cells("Status").Value.ToString
        If Status = "Paid" Then

            MessageBox.Show("This order is alreadypaid. Payment amount cannot be applied adain", "Already Paid")
            Exit Sub
        End If



        Dim Paymentfrm As New Paymentfrm()

        Paymentfrm.Tag = SelectedRow
        Paymentfrm.TextBox1.Text = SelectedRow.Cells("Supplier").Value.ToString()
        Paymentfrm.TextBox2.Text = SelectedRow.Cells("PO_ID").Value.ToString()
        Paymentfrm.TextBox3.Text = SelectedRow.Cells("Unit_Cost").Value.ToString()
        ' Paymentfrm.TextBox7.Text = SelectedRow.Cells("LineTotal ").Value.ToString()
        Paymentfrm.TextBox5.Text = SelectedRow.Cells("Status").Value.ToString()

        Paymentfrm.ShowDialog()

        'If DataGridView1.SelectedRows.Count = 0 Then
        '    MessageBox.Show("Select an invoice.")
        '    Exit Sub
        'End If

        'Dim row As DataGridViewRow = DataGridView1.SelectedRows(0)

        'Dim Pay As New Paymentfrm
        ''Pay.Unit_Cost = 

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Order_form.ShowDialog()
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        If ComboBox1.SelectedIndex = -1 Then Exit Sub
        If ComboBox1.Text = "All" Then
            LoadAllPurchaseOrders()
        Else
            LoadPurchaseOrdersBysuppliers(ComboBox1.Text)
        End If
    End Sub

    Public Sub LoadAllPurchaseOrders()
        Try
            Using conn As New OleDbConnection(connectionString)
                Dim sql As String = ("SELECTED PO_ID, Supplier, PO_Date, Product, Quantity, Unit_Cost, Discount, Total, LineTotal, VAT, Status")
                Dim da As New OleDbDataAdapter(sql, conn)
                Dim dt As New DataTable
                da.Fill(dt)
                DataGridView1.DataSource = dt
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Public Sub LoadPurchaseOrdersBysuppliers(supplierName As String)
        Try
            Using conn As New OleDbConnection(connectionString)
                Dim sql As String = ("SELECTED PO_ID, Supplier, PO_Date, Product, Quantity, Unit_Cost, Discount, Total, LineTotal, VAT, Status")
                Dim da As New OleDbDataAdapter(sql, conn)
                da.SelectCommand.Parameters.AddWithValue("?", supplierName)
                Dim dt As New DataTable
                da.Fill(dt)
                DataGridView1.DataSource = dt
            End Using
        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        BankTransaction.ShowDialog()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()
                Dim sql As String = "INSERT INTO [Payment] (Customer_Name, Invoice_Number, Payment_Date, Payment_Method, Status, Reference_Number, Total_Due, Payment_Amount, OutStanding, Bank_Name, Balance)" & "VALUES (?,?,?,?,?,?,?,?,?,?,?)"

                Using cmd As New OleDbCommand(sql, conn)

                    cmd.Parameters.AddWithValue("?", ComboBox1.Text)
                    cmd.Parameters.AddWithValue("?", Label7.Text)
                    cmd.Parameters.AddWithValue("?", DateTimePicker1.Value.Date)
                    cmd.Parameters.AddWithValue("?", Label8.Text)
                    cmd.Parameters.AddWithValue("?", Label8.Text)

                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Error saving payment:" & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

        End Try

    End Sub
End Class