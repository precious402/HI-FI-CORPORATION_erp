Imports System.IO
Imports System.Text
Imports System.Data.OleDb

Public Class Create_Invoice

    Private ReadOnly DirectoryPath As String = "C:\Temp"
    Private ReadOnly CustomersPath As String = Path.Combine(DirectoryPath, "CustomerInvoice.txt")
    Private ReadOnly InvoiceFilePath As String = Path.Combine(DirectoryPath, "Create_Invoice.csv")
    Private ReadOnly ProductFilePath As String = "C:\Temp\Product_List.csv"

    Private productnames As New List(Of String)()
    Private products As New Dictionary(Of String, Decimal)()
    Public Property SelectedOrderID As String
    Public Property SelectedProduct As String
    Public Property SelectedQuantity As String
    Public Property SelectedUnit_Cost As String
    Public Property SelectedDiscount As String


    '--- Constructor ---
    Public Sub New()
        InitializeComponent()
    End Sub

    '======================
    ' FORM LOAD
    '======================
    Private Sub Create_Invoice_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Ensure directory exists
        If Not Directory.Exists(DirectoryPath) Then Directory.CreateDirectory(DirectoryPath)

        ' Setup ComboBoxes
        ComboBox2.Items.AddRange(New String() {"Pending", "Paid"})
        ComboBox2.SelectedIndex = 0
        ReloadCustomerCombo()

        ' Load products
        GetProducts()
        LoadProductsToComboBox()
        ' Setup grid
        SetupDataGridView()
        ' Load existing invoices
        LoadFileToDataGridView()

        ' Load last transaction number if available
        TextBox1.Text = GetLastTransactionFromSales()

        ' Update totals
        UpdateTotal()
        LoadCompanyInfo()

        'LoadData()

        If Not String.IsNullOrWhiteSpace(SelectedProduct) Then
            Dim r As Integer = DataGridView1.Rows.Add()
            With DataGridView1.Rows(r)
                '.Cells("Invoice_ID").Value = SelectedOrderID
                .Cells("Product").Value = SelectedProduct
                .Cells("Quantity").Value = SelectedQuantity
                .Cells("Unit_Cost").Value = SelectedUnit_Cost
                .Cells("Discount").Value = SelectedDiscount
                '.Cells("Status").Value = "Pending"
            End With
        End If

    End Sub

    '======================
    ' LOAD CUSTOMERS
    '======================

    Public Sub ReloadCustomerCombo()
        Try
            ComboBox1.Items.Clear()
            'cboEmail.Items.Clear()

            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                Dim query As String =
                    "SELECT [CustomerName] FROM [Customer]"

                Using cmd As New OleDbCommand(query, conn)
                    Using reader As OleDbDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            ComboBox1.Items.Add(reader("CustomerName").ToString())
                            'cboEmail.Items.Add(reader("Email_Address").ToString())
                        End While
                    End Using
                End Using
            End Using

        Catch ex As Exception
            MessageBox.Show("Error loading customer : " & ex.Message,
                            "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error)


        End Try
    End Sub

    'Private Sub LoadData()
    '    Try
    '        Using conn As New OleDbConnection(connectionString)
    '            conn.Open()

    '            Dim sql As String = "Select * FROM[Create_Invoice]"
    '            Dim adapter As New OleDbDataAdapter(sql, conn)
    '            Dim table As New DataTable
    '            adapter.Fill(table)
    '            DataGridView1.DataSource = table
    '        End Using
    '    Catch ex As Exception
    '        MessageBox.Show("Failed to load data: " & ex.Message)
    '    End Try
    'End Sub
    '======================
    ' LOAD PRODUCTS
    '======================
    Private Sub LoadProductsToComboBox()

        products.Clear()
        productnames.Clear()

        If Not File.Exists(ProductFilePath) Then Return

        Dim lines = File.ReadAllLines(ProductFilePath)
        For i As Integer = 1 To lines.Length - 1
            Dim parts = lines(i).Split(","c)
            If parts.Length >= 5 Then
                Dim name = parts(1).Trim()
                Dim price As Decimal = 0
                Decimal.TryParse(parts(4), price)
                products(name) = price
                productnames.Add(name)
            End If
        Next
    End Sub
    '======================
    ' SETUP DATAGRIDVIEW
    '======================
    Public Sub SetupDataGridView()

        DataGridView1.Columns.Clear()
        DataGridView1.AutoGenerateColumns = False
        Dim colProduct As New DataGridViewComboBoxColumn()
        colProduct.HeaderText = "Product"
        colProduct.Name = "Product"
        colProduct.DataSource = GetProducts()
        DataGridView1.Columns.Add(colProduct)
        colProduct.ValueMember = "Product_Name"
        colProduct.DisplayMember = "Product_Name"

        ' Other columns

        DataGridView1.Columns.Add("Quantity", "Quantity")
        DataGridView1.Columns.Add("Unit_Cost", "Unit_Cost")
        DataGridView1.Columns.Add("LineTotal", "LineTotal")
        DataGridView1.Columns.Add("Vat", "Vat")
        DataGridView1.Columns.Add("TotalWithVat", "TotalWithVat")
        DataGridView1.Columns.Add("Discount", "Discount")

        DataGridView1.AllowUserToAddRows = False
        DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
        DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect
    End Sub

    Private Function GetProducts()
        Dim dt As New DataTable()
        Using conn As New OleDbConnection(connectionString)
            conn.Open()
            Dim sql As String = "SELECT ProductID, Product_Name, Unit_Cost FROM [ProductManagement] ORDER By Product_Name"
            Using da As New OleDbDataAdapter(sql, conn)
                da.Fill(dt)

            End Using
        End Using
        Return dt
    End Function

    'Private Sub SetupInvoiceGrid()
    '    DataGridView1.Columns.Clear()
    '    DataGridView1.AutoGenerateColumns = False
    '    Dim colProduct As New DataGridViewComboBoxColumn
    '    colProduct.HeaderText = "Product"
    '    colProduct.Name = "Product"
    '    colProduct.DataSource = GetProducts()
    '    colProduct.ValueMember = "Product_Name"
    '    colProduct.DisplayMember = "Product_ID"
    '    DataGridView1.Columns.Add(colProduct)
    '    DataGridView1.Columns.Add("Unit_Cost", "Unit_Cost")
    '    DataGridView1.Columns.Add("Quantity", "Quantity")
    '    DataGridView1.Columns.Add("Discount", "Discount")
    '    DataGridView1.Columns.Add("LineTotal", "Line Total")
    '    DataGridView1.Columns.Add("VAT", "VAT")
    '    DataGridView1.Columns.Add("TotalWithVat", "TotalWithVat")
    '    DataGridView1.Columns.Add("Status", "Status")

    '    'DataGridView1.AllowUserToAddRows = False
    '    'DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    '    'DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect
    'End Sub
    '======================
    ' LOAD FILE TO GRID
    '======================
    Private Sub LoadFileToDataGridView()
        If Not File.Exists(InvoiceFilePath) Then
            File.WriteAllText(InvoiceFilePath, "InvoiceID,InvoiceDate,DueDate,Customer,Transaction,Status,Terms,Product,Quantity,UnitPrice,LineTotal,Subtotal,Tax,Discount,TotalAmount" & Environment.NewLine)
        End If

        DataGridView1.Rows.Clear()
        Dim allLines = File.ReadAllLines(InvoiceFilePath)

        For i As Integer = 1 To allLines.Length - 1
            Dim parts = SplitCsvLine(allLines(i))
            If parts.Count >= 10 Then
                DataGridView1.Rows.Add(parts(7), parts(0), parts(8), parts(9), parts(10), parts(4))
            End If
        Next
    End Sub

    '======================
    ' SAFE CSV SPLITTER
    '======================
    Private Function SplitCsvLine(line As String) As List(Of String)
        Dim result As New List(Of String)()
        Dim sb As New StringBuilder()
        Dim inQuotes As Boolean = False

        For Each ch In line
            If ch = """"c Then
                inQuotes = Not inQuotes
            ElseIf ch = ","c AndAlso Not inQuotes Then
                result.Add(sb.ToString())
                sb.Clear()
            Else
                sb.Append(ch)
            End If
        Next
        result.Add(sb.ToString())
        Return result
    End Function

    '======================
    ' ADD INVOICE LINE
    '======================
    Private Sub btnAddInvoice_Click(sender As Object, e As EventArgs) Handles Button1.Click
        DataGridView1.Rows.Add("", Module1.GenerateInvoiceID(), 1, 0D, 0, Module1.GenerateTransanction())
    End Sub

    '======================
    ' PRODUCT SELECTION CHANGE
    '======================
    'Private Sub dgvInvoiceLines_EditingControlShowing(sender As Object, e As DataGridViewEditingControlShowingEventArgs) Handles DataGridView1.EditingControlShowing
    '    If TypeOf e.Control Is ComboBox Then
    '        Dim combo = DirectCast(e.Control, ComboBox)
    '        RemoveHandler combo.SelectedIndexChanged, AddressOf ProductCombo_SelectedIndexChanged
    '        AddHandler combo.SelectedIndexChanged, AddressOf ProductCombo_SelectedIndexChanged
    '    End If
    'End Sub

    'Private Sub ProductCombo_SelectedIndexChanged(sender As Object, e As EventArgs)
    '    Dim combo = DirectCast(sender, ComboBox)
    '    Dim selectedProduct = combo.Text

    '    If products.ContainsKey(selectedProduct) Then
    '        Dim currentRow = DataGridView1.CurrentRow
    '        If currentRow IsNot Nothing Then
    '            currentRow.Cells("UnitPrice").Value = products(selectedProduct).ToString("F2")
    '            currentRow.Cells("Quantity").Value = 1
    '            currentRow.Cells("LineTotal").Value = products(selectedProduct).ToString("F2")
    '        End If
    '    End If
    '    UpdateTotal()
    'End Sub

    '======================
    ' CELL END EDIT
    '======================
    Private Sub dgvInvoiceLines_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellEndEdit
        If e.RowIndex < 0 Then Exit Sub
        Dim colName = DataGridView1.Columns(e.ColumnIndex).Name
        If colName = "Quantity" OrElse colName = "Unit_Cost" Then
            CalculateRow(DataGridView1.Rows(e.RowIndex))
        End If
    End Sub

    Private Sub DataGridView1_CellValueChanged(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellValueChanged
        If e.RowIndex < 0 Then Exit Sub
        If DataGridView1.Columns(e.ColumnIndex).Name = "Product" Then

            Dim row = DataGridView1.Rows(e.RowIndex)
            Dim ProductName = row.Cells("Product").Value?.ToString()
            If String.IsNullOrEmpty(ProductName) Then Exit Sub


            Using conn As New OleDbConnection(connectionString)
                conn.Open()
                Using cmd As New OleDbCommand("SELECT Unit_Cost FROM [ProductManagement] WHERE Product_Name =?", conn)
                    cmd.Parameters.AddWithValue("@p1", ProductName)
                    Dim Unit_Cost = cmd.ExecuteScalar
                    If Unit_Cost IsNot Nothing Then
                        row.Cells("Unit_Cost").Value = Convert.ToString(Unit_Cost)
                        row.Cells("Quantity").Value = 1
                        row.Cells("LineTotal").Value = 1
                        CalculateRow(row)
                    End If
                End Using
            End Using
        End If
        UpdateTotal()
    End Sub

    Private Sub CalculateRow(row As DataGridViewRow)
        If row Is Nothing OrElse row.IsNewRow Then Exit Sub

        Dim qty As Integer = 0
        Dim Unit_Cost As Decimal = 0D
        Dim DiscountPercent As Decimal = 0D

        Integer.TryParse(row.Cells("Quantity").Value?.ToString(), qty)
        Decimal.TryParse(row.Cells("Unit_Cost").Value?.ToString(), Unit_Cost)
        Decimal.TryParse(row.Cells("Discount").Value?.ToString(), DiscountPercent)

        Dim Gross As Decimal = qty * Unit_Cost
        Dim DiscountAmount As Decimal = Gross * (DiscountPercent / 100D)
        Dim SubTotal As Decimal = Gross - DiscountAmount
        Dim Vat As Decimal = SubTotal * 0.15D
        Dim TotalWithVat As Decimal = SubTotal + Vat

        row.Cells("LineTotal").Value = Math.Round(SubTotal, 2)
        row.Cells("Vat").Value = Math.Round(Vat, 2)
        row.Cells("TotalWithVat").Value = Math.Round(TotalWithVat, 2)
    End Sub

    '======================
    ' UPDATE TOTALS
    '======================
    Private Sub UpdateTotal()
        Dim subtotal As Decimal = 0D
        Dim taxRate As Decimal = 0.15D ' 15% tax
        Dim discount As Decimal = 0D

        For Each row As DataGridViewRow In DataGridView1.Rows
            If row.IsNewRow Then Continue For
            Dim lineTotal As Decimal = 0D
            Decimal.TryParse(Convert.ToString(row.Cells("LineTotal").Value), lineTotal)
            subtotal += lineTotal
        Next

        Decimal.TryParse(TextBox4.Text, discount)
        Dim tax = subtotal * taxRate
        Dim total = subtotal + tax - discount
        If total < 0 Then total = 0D

        TextBox1.Text = subtotal.ToString("F2")
        TextBox2.Text = tax.ToString("F2")
        TextBox4.Text = total.ToString("F2")
    End Sub

    Private Sub TextBox4_TextChanged(sender As Object, e As EventArgs) Handles TextBox3.TextChanged
        UpdateTotal()
    End Sub
    Public Sub LoadCompanyInfo()
        Using conn As New OleDb.OleDbConnection(connectionString)
            conn.Open()

            Dim cmd As New OleDb.OleDbCommand("SELECT TOP 1 * FROM Setting", conn)
            Using dr As OleDb.OleDbDataReader = cmd.ExecuteReader()
                If dr.Read() Then
                    Label5.Text = dr("CompanyName").ToString()
                    Label23.Text = dr("Address").ToString()
                    Label7.Text = dr("Website").ToString()
                    Label8.Text = dr("Email").ToString()
                    'Label6.Text = dr("LogoPath").ToString()

                    Dim LogoPath As String = dr("LogoPath").ToString()
                    If IO.File.Exists(LogoPath) Then
                        PictureBox1.Image = Image.FromFile(LogoPath)

                    End If
                End If
            End Using
        End Using
    End Sub
    '======================
    ' SAVE INVOICE
    '======================
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles Button3.Click
        'Try


        '    If DataGridView1.Rows.Count = 0 Then
        '        MessageBox.Show("No invoice lines to save")
        '        Exit Sub
        '    End If

        '    Dim fileExists = File.Exists(InvoiceFilePath)
        '    Using writer As New StreamWriter(InvoiceFilePath, True)
        '        If Not fileExists Then
        '            writer.WriteLine("InvoiceID,InvoiceDate,DueDate,Customer,TransactionNo,Status,Terms,Product,Quantity,UnitPrice,LineTotal,Subtotal,Tax,Discount,TotalAmount")
        '        End If

        '        For Each row As DataGridViewRow In DataGridView1.Rows
        '            If row.IsNewRow Then Continue For

        '            writer.WriteLine(String.Join(",", New String() {
        '                TextBox8.Text, ' InvoiceID
        '                DateTimePicker1.Value.ToString("yyyy-MM-dd"), ' InvoiceDate
        '                DateTimePicker2.Value.ToString("yyyy-MM-dd"), ' DueDate
        '                ComboBox1.Text, ' Customer
        'TextBox9.Text,  TransactionNo
        '                ComboBox2.Text, ' Status
        '                ComboBox4.Text, ' Terms
        '                Convert.ToString(row.Cells("Product").Value),
        '                Convert.ToString(row.Cells("Quantity").Value),
        '                Convert.ToString(row.Cells("UnitPrice").Value),
        '                Convert.ToString(row.Cells("LineTotal").Value),
        '                TextBox1.Text, ' Subtotal
        '                TextBox2.Text, ' Tax
        '                TextBox3.Text, ' Discount
        '                TextBox4.Text  ' TotalAmount
        '            }))
        '        Next
        '    End Using
        '    If String.IsNullOrWhiteSpace(ComboBox1.Text) Then
        '        MessageBox.Show("Please select a customer")
        '        Exit Sub
        '    End If
        '    MessageBox.Show("Invoice saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information)
        'Catch ex As Exception
        '    MessageBox.Show("Error saving invoice: " & ex.Message)
        'End Try

        Try
            Using Conn As New OleDbConnection(connectionString)
                Conn.Open()

                Using Cmd As New OleDbCommand(
                "INSERT INTO [Create_Invoice] ([Customer], [Sub_Total], [Discount], [Total_Amount], [Invoice_Date], [Due_Date], [Invoice_No], [Invoice_ID], [Status], [Terms], [Transanction], [Product]) " &
                "VALUES (?,?,?,?,?,?,?,?,?,?,?,?)", Conn)

                    ' Note: OleDb uses positional parameters. The order here must match the ? placeholders.
                    Cmd.Parameters.AddWithValue("@p1", ComboBox1.Text)
                    Cmd.Parameters.AddWithValue("@p3", TextBox1.Text)
                    Cmd.Parameters.AddWithValue("@p4", TextBox3.Text)
                    Cmd.Parameters.AddWithValue("@p5", TextBox4.Text)
                    Cmd.Parameters.AddWithValue("@p6", DateTimePicker1.Value.Date)
                    Cmd.Parameters.AddWithValue("@p7", DateTimePicker2.Value.Date)
                    Cmd.Parameters.AddWithValue("@p3", TextBox7.Text)
                    Cmd.Parameters.AddWithValue("@p4", TextBox8.Text)
                    Cmd.Parameters.AddWithValue("@p5", ComboBox2.Text)
                    Cmd.Parameters.AddWithValue("@p6", ComboBox4.Text)
                    Cmd.Parameters.AddWithValue("@p7", TextBox9.Text)
                    Cmd.Parameters.AddWithValue("@p2", TextBox5.Text)
                    Cmd.ExecuteNonQuery()
                End Using
                Conn.Close()
                Invoicw_Management.LoadData()
                'LoadData()
                '    Dim dash = TryCast(Me.Owner, Form1)
                '    If dash IsNot Nothing Then
                '        dash.LoadTotalsFromFile()
                '        dash.RefreshLabels()
                '    End If
            End Using

            MessageBox.Show("Invoice Saved!")

        Catch ex As Exception
            MessageBox.Show(
                $"Failed To save{Environment.NewLine}{ex}",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)
        End Try
        Invoicw_Management.ShowDialog()
    End Sub

    Private Sub DataGridView1_DataError(sender As Object, e As DataGridViewDataErrorEventArgs) Handles DataGridView1.DataError

        e.ThrowException = False
    End Sub

    '======================
    ' GET LAST TRANSACTION
    '======================
    Private Function GetLastTransactionFromSales() As String
        Dim salesFile = "C:\Temp\Sales.csv"
        If File.Exists(salesFile) Then
            Dim lines = File.ReadAllLines(salesFile)
            If lines.Length > 1 Then
                Dim lastLine = lines.Last()
                Dim parts = lastLine.Split(","c)
                Return parts(0) ' TransactionNo assumed first column
            End If
        End If
        Return ""
    End Function

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub PictureBox1_Click_1(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub

    Private Sub ToolStrip1_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles ToolStrip1.ItemClicked

    End Sub
End Class