Imports System.IO
Imports System.Text
Imports System.Data.OleDb

Public Class Salesfrm


    ' Fields (you can remove unused ones)
    Dim Customer As String
    Dim Quantity As Integer
    Dim Product As String
    Dim unitPrice As Decimal
    Dim saleDate As Date
    Dim Stage As String
    Dim currentUnitPrice As Decimal = 0D
    ' Constants
    Private ReadOnly DirectoryPath As String = "C:\Temp"
    'Private ReadOnly SalesFilePath As String = Path.Combine(DirectoryPath, "Customer_Details.csv")
    Private ReadOnly ProductListPath As String = Path.Combine(DirectoryPath, "Product_List.csv")
    Private ReadOnly CustomersPath As String = Path.Combine(DirectoryPath, "Customer.txt")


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

    Public ReadOnly Property CurrentTransactionNo As String
        Get
            Return TextBox1.Text
        End Get
    End Property


    ' --------------------------
    ' Form load
    ' --------------------------
    Private Sub salesFrm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ReloadCustomerCombo()
        Try
            ' Ensure folder exists
            If Not Directory.Exists(DirectoryPath) Then Directory.CreateDirectory(DirectoryPath)

            ' Setup stage options
            ComboBox2.Items.Clear()
            ComboBox2.Items.AddRange(New Object() {"New", "Qualified", "Proposition", "Won"})
            If ComboBox2.Items.Count > 0 Then ComboBox2.SelectedIndex = 0

            ' Load customers into combo


            ' Default date
            dtpSaleDate.Value = Date.Today


            'If File.Exists(SalesFilePath) Then
            '    LoadFileToDataGridView(SalesFilePath)
            'End If

            ' Load products
            LoadProductsToComboBox()

            ' initial control state
            Button1.Enabled = False
            btnSaveSale.Enabled = True

            ' If you want to pre-populate controls with values from fields:
            ' PopulateFromControls()
        Catch ex As Exception
            MessageBox.Show("Error on load: " & ex.Message)
        End Try

        LoadData()

    End Sub

    ' --------------------------
    ' Reload customers
    ' --------------------------
    'Public Sub ReloadCustomersCombo()

    '    ComboBox1.Items.Clear()
    '    If File.Exists(CustomersPath) Then
    '        Dim lines = File.ReadAllLines(CustomersPath)
    '        For Each line In lines
    '            Dim name As String = line.Trim()
    '            If name <> "" Then ComboBox1.Items.Add(name)
    '        Next
    '    End If
    '    If ComboBox1.Items.Count > 0 AndAlso ComboBox1.SelectedIndex = -1 Then
    '        ComboBox1.SelectedIndex = 0
    '    End If
    'End Sub

    Private Sub LoadData()
        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                Dim sql As String = "Select * FROM[Sales]"
                Dim adapter As New OleDbDataAdapter(sql, conn)
                Dim table As New DataTable
                adapter.Fill(table)
                DataGridView1.DataSource = table
            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to load data: " & ex.Message)
        End Try
    End Sub

    'Private Sub LoadCustomerintoList()
    '    Try

    '    Catch ex As Exception

    '    End Try
    'End Sub

    ' --------------------------
    ' Save sale (append)
    ' --------------------------
    'Private Sub SaveToFile()
    '    ' 1) Basic validation
    '    If String.IsNullOrWhiteSpace(ComboBox1.Text) OrElse
    '       String.IsNullOrWhiteSpace(ComboBox3.Text) OrElse
    '       String.IsNullOrWhiteSpace(TextBox2.Text) OrElse
    '       String.IsNullOrWhiteSpace(TextBox3.Text) Then
    '        MessageBox.Show("Please fill in Customer, Product, Quantity and Unit Price", "Missing Information")
    '        Exit Sub
    '    End If

    '    Dim parsedUnitPrice As Decimal
    '    If Not Decimal.TryParse(TextBox3.Text, parsedUnitPrice) Then
    '        MessageBox.Show("Unit Price must be a number.", "Missing Information")
    '        Exit Sub
    '    End If
    '    If parsedUnitPrice <= 0D Then
    '        MessageBox.Show("Unit Price must be greater than 0.", "Invalid Unit Price")
    '        Exit Sub
    '    End If

    '    Dim parsedQuantity As Integer
    '    If Not Integer.TryParse(TextBox2.Text, parsedQuantity) OrElse parsedQuantity < 0 Then
    '        MessageBox.Show("Quantity must be a non-negative integer.", "Invalid Quantity")
    '        Exit Sub
    '    End If

    '    ' 2) Normalize/validate Stage
    '    Dim stageInput As String = ComboBox2.Text.Trim()
    '    Dim stage As String
    '    Select Case stageInput.ToLower()
    '        Case "new" : stage = "New"
    '        Case "qualified" : stage = "Qualified"
    '        Case "proposition" : stage = "Proposition"
    '        Case "won" : stage = "Won"
    '        Case Else : stage = "Unknown"
    '    End Select

    '    ' 3) Ensure directory and header
    '    If Not Directory.Exists(DirectoryPath) Then Directory.CreateDirectory(DirectoryPath)
    '    Dim fileExists As Boolean = File.Exists(SalesFilePath)

    '    ' 4) Append to CSV using proper escaping
    '    Using writer As New StreamWriter(SalesFilePath, True, Encoding.UTF8)
    '        If Not fileExists Then
    '            writer.WriteLine("Customer,Product,Quantity,UnitPrice,Stage,Transaction,SaleDate")
    '        End If

    '        Dim transactionId As String = If(String.IsNullOrWhiteSpace(TextBox1.Text), Module1.GenerateTransanction(), TextBox1.Text.Trim())

    '        Dim fields As New List(Of String) From {
    '            EscapeCsv(ComboBox1.Text.Trim()),
    '            EscapeCsv(ComboBox3.Text.Trim()),
    '            parsedQuantity.ToString(),
    '            parsedUnitPrice.ToString(""),
    '            EscapeCsv(stage),
    '            EscapeCsv(transactionId),
    '            dtpSaleDate.Value.ToString("yyyy-MM-dd")
    '        }
    '        writer.WriteLine(String.Join(",", fields))
    '    End Using

    '    MessageBox.Show("Sale saved to: " & SalesFilePath, "Saved")
    'End Sub

    Private Sub LoadSalesOrderIntoGrid()

    End Sub

    Private Sub PromptInvoiceAfterWonStage(transactionNumber As String)
        If ComboBox2.Text.Trim().ToLower = "won" Then
            Dim Results As DialogResult = MessageBox.Show($"Sale has been successfully saved under stage: Won." & vbCrLf & $"Do you want to create an sale Order for transaction no:{transactionNumber}?", "Create Order?", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
            If Results = DialogResult.Yes Then

                Dim Sales_Order As New Sales_Order()
                Sales_Order.ComboBox1.Text = ComboBox3.Text
                Sales_Order.TextBox3.Text = TextBox2.Text
                Sales_Order.TextBox2.Text = TextBox3.Text
                Sales_Order.ComboBox2.Text = ComboBox1.Text
                Sales_Order.ShowDialog()

            End If
        End If
    End Sub


    ' --------------------------
    ' Save button click
    ' --------------------------
    Private Sub btnSaveSale_Click(sender As Object, e As EventArgs) Handles btnSaveSale.Click

        'Try
        '    SaveToFile()
        'If File.Exists(SalesFilePath) Then
        '    LoadFileToDataGridView(SalesFilePath)
        'End If

        TextBox1.Text = Module1.GenerateTransanction()
        'clearform()

        'Catch ex As Exception
        '    MessageBox.Show("Error saving sale: " & ex.Message)
        'End Try



        Try
            Using Conn As New OleDbConnection(connectionString)
                Conn.Open()

                Using Cmd As New OleDbCommand(
                "INSERT INTO [Sales] ([Customer], [Product], [Quantity], [Unit_Price], [Stage], [Transaction], [Sale_Date]) " &
                "VALUES (?,?,?,?,?,?,?)", Conn)

                    ' Note: OleDb uses positional parameters. The order here must match the ? placeholders.
                    Cmd.Parameters.AddWithValue("@p1", ComboBox1.Text)
                    Cmd.Parameters.AddWithValue("@p2", ComboBox3.Text)
                    Cmd.Parameters.AddWithValue("@p3", TextBox2.Text)
                    Cmd.Parameters.AddWithValue("@p4", TextBox3.Text)
                    Cmd.Parameters.AddWithValue("@p5", ComboBox2.Text)
                    Cmd.Parameters.AddWithValue("@p6", TextBox1.Text)
                    Cmd.Parameters.AddWithValue("@p7", dtpSaleDate.Value.Date)

                    Cmd.ExecuteNonQuery()
                End Using

                Conn.Close()
                LoadData()
                Dim dash = TryCast(Me.Owner, Form1)
                If dash IsNot Nothing Then
                    dash.LoadTotalsFromFile()
                    dash.RefreshLabels()
                End If
            End Using


            MessageBox.Show("Sales Saved!")
        Catch ex As Exception
            MessageBox.Show(
                $"Failed To save{Environment.NewLine}{ex}",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)
        End Try

        LoadData()
    End Sub


    ' --------------------------
    ' Clear form
    ' --------------------------
    Private Sub clearform()
        ComboBox3.Text = ""
        TextBox3.Clear()
        TextBox2.Clear()
        ' Keep customer if needed, or clear ComboBox1.Text = ""
    End Sub


    ' --------------------------
    ' Load arbitrary CSV into DataGridView using robust CSV parsing
    ' --------------------------
    Private Sub LoadFileToDataGridView(filePath As String)
        Try
            If Not File.Exists(filePath) Then
                MessageBox.Show("File not found: " & filePath)
                Return
            End If

            Dim lines() As String = File.ReadAllLines(filePath)
            If lines.Length = 0 Then
                DataGridView1.DataSource = Nothing
                Return
            End If

            ' Parse header
            Dim headers As List(Of String) = SplitCsvLine(lines(0))
            Dim dt As New DataTable()
            For Each h In headers
                Dim safeName As String = If(String.IsNullOrWhiteSpace(h), "Column", h.Trim())
                If Not dt.Columns.Contains(safeName) Then dt.Columns.Add(safeName)
            Next

            ' Parse data rows
            For i As Integer = 1 To lines.Length - 1
                Dim rowParts As List(Of String) = SplitCsvLine(lines(i))
                ' Ensure correct length
                While rowParts.Count < dt.Columns.Count
                    rowParts.Add(String.Empty)
                End While
                If rowParts.Count > dt.Columns.Count Then
                    ' Trim extra
                    rowParts = rowParts.GetRange(0, dt.Columns.Count)
                End If
                dt.Rows.Add(rowParts.ToArray())
            Next

            DataGridView1.DataSource = dt
        Catch ex As Exception
            MessageBox.Show("Error loading grid: " & ex.Message)
        End Try
    End Sub

    ' --------------------------
    ' Robust CSV splitter (handles quoted fields and escaped quotes)
    ' --------------------------
    Private Function SplitCsvLine(line As String) As List(Of String)
        Dim result As New List(Of String)()
        Dim current As New StringBuilder()
        Dim inQuotes As Boolean = False
        Dim i As Integer = 0

        While i < line.Length
            Dim ch As Char = line(i)
            If ch = """"c Then
                If Not inQuotes Then
                    inQuotes = True
                Else
                    ' if next char is also quote -> escaped quote
                    If i + 1 < line.Length AndAlso line(i + 1) = """"c Then
                        current.Append(""""c)
                        i += 1 ' skip next
                    Else
                        inQuotes = False
                    End If
                End If
            ElseIf ch = ","c AndAlso Not inQuotes Then
                result.Add(current.ToString())
                current.Clear()
            Else
                current.Append(ch)
            End If
            i += 1
        End While

        result.Add(current.ToString())
        Return result
    End Function

    ' --------------------------
    ' Escape CSV field when writing
    ' - If field contains comma or quote or newline, wrap in quotes and double-up quotes inside.
    ' --------------------------
    Private Function EscapeCsv(field As String) As String
        If field Is Nothing Then Return ""
        If field.Contains("""") Then
            field = field.Replace("""", """""")
        End If
        If field.Contains(",") OrElse field.Contains("""") OrElse field.Contains(vbCr) OrElse field.Contains(vbLf) Then
            Return $"""{field}"""
        End If
        Return field
    End Function

    ' --------------------------
    ' Load sales data (legacy function removed) - use LoadFileToDataGridView
    ' --------------------------
    ' --------------------------
    ' Edit / Update selected record (Button1_Click_1)
    ' --------------------------
    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click



        Try
            If DataGridView1.SelectedRows.Count = 0 Then
                MessageBox.Show("Please select a sale to edit")
                Exit Sub
            End If
            Dim transactionNumber As String = DataGridView1.SelectedRows(0).Cells("Transaction").Value.ToString

            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                Dim sql As String = "UPDATE [Sales] SET [Stage]=? WHERE [Transaction]=?"
                Using cmd As New OleDbCommand(sql, conn)
                    cmd.Parameters.Add("@p1", OleDbType.VarWChar).Value = ComboBox2.Text
                    cmd.Parameters.Add("@p2", OleDbType.VarWChar).Value = transactionNumber
                    cmd.ExecuteNonQuery()
                End Using
                conn.Close()
            End Using
            LoadData()
            Dim dash = TryCast(Me.Owner, Form1)
            If dash IsNot Nothing Then
                dash.LoadTotalsFromFile()
                dash.RefreshLabels()
            End If
            Dim Stage As String = ComboBox2.Text.Trim()
            Stage = Stage.Substring(0, 1).ToUpper() & Stage.Substring(1).ToLower
            Stage = Stage
            MessageBox.Show("Sale Updated Successfully")
        Catch ex As Exception
            MessageBox.Show("Update Failed:" & ex.Message)
        End Try

        PromptInvoiceAfterWonStage(TextBox1.Text.Trim())
    End Sub
    ' -------------------------------
    ' LOAD PRODUCTS FROM DATABASE
    ' -------------------------------
    Private Sub LoadProductsToComboBox()
        ComboBox3.Items.Clear()
        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()
                Dim sql As String = "SELECT [Product_Name], [Unit_Cost] FROM [ProductManagement] ORDER BY [Product_Name]"
                Using cmd As New OleDbCommand(sql, conn)
                    Using reader As OleDbDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            ComboBox3.Items.Add(reader("Product_Name").ToString())
                        End While
                    End Using
                End Using
                conn.Close()
            End Using

            If ComboBox3.Items.Count > 0 AndAlso ComboBox3.SelectedIndex = -1 Then
                ComboBox3.SelectedIndex = 0
            End If

        Catch ex As Exception
            MessageBox.Show("Error loading products: " & ex.Message)
        End Try
    End Sub
    ' -------------------------------
    ' PRODUCT SELECTION CHANGED
    ' -------------------------------
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        Dim selectedProduct As String = ComboBox1.Text.Trim()
        If selectedProduct = "" Then Exit Sub

        ' Fetch unit price from database
        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()
                Dim sql As String = "SELECT Unit_Cost FROM ProductManagement WHERE Product_Name = ?"
                Using cmd As New OleDbCommand(sql, conn)
                    cmd.Parameters.AddWithValue("@p1", selectedProduct)
                    Dim result = cmd.ExecuteScalar()
                    If result IsNot Nothing Then
                        currentUnitPrice = CDec(result)
                        CalculateAmount()
                    End If
                End Using
                conn.Close()
            End Using
        Catch ex As Exception
            MessageBox.Show("Error fetching product price: " & ex.Message)
        End Try
    End Sub
    ' --------------------------
    ' Load products to combo (uses robust CSV splitter)
    ' --------------------------
    'Private Sub LoadProductsToComboBox()
    '    If Not File.Exists(ProductListPath) Then
    '        ' no product list
    '        Return
    '    End If

    '    ComboBox3.Items.Clear()

    '    Dim lines() As String = File.ReadAllLines(ProductListPath)
    '    If lines.Length = 0 Then Return

    '    ' assume header at 0 and product name at column 1 (if exists)
    '    For i As Integer = 1 To lines.Length - 1
    '        Dim parts As List(Of String) = SplitCsvLine(lines(i))
    '        If parts.Count > 1 Then
    '            ComboBox3.Items.Add(parts(1))
    '        ElseIf parts.Count = 1 Then
    '            ComboBox3.Items.Add(parts(0))
    '        End If
    '    Next
    'End Sub

    ' --------------------------
    ' When grid selection changes, populate controls safely
    ' --------------------------
    Private Sub DataGridView1_SelectionChanged(sender As Object, e As EventArgs) Handles DataGridView1.SelectionChanged
        If DataGridView1.SelectedRows.Count = 0 Then
            Button1.Enabled = False
            btnSaveSale.Enabled = True
            Return
        End If

        Try
            Dim selectedRow = DataGridView1.SelectedRows(0)
            ComboBox1.Text = If(selectedRow.Cells("Customer").Value IsNot Nothing, selectedRow.Cells("Customer").Value.ToString(), "")
            ComboBox3.Text = If(selectedRow.Cells("Product").Value IsNot Nothing, selectedRow.Cells("Product").Value.ToString(), "")
            TextBox2.Text = If(selectedRow.Cells("Quantity").Value IsNot Nothing, selectedRow.Cells("Quantity").Value.ToString(), "")
            TextBox3.Text = If(selectedRow.Cells("Unit_Price").Value IsNot Nothing, selectedRow.Cells("Unit_Price").Value.ToString(), "")
            ComboBox2.Text = If(selectedRow.Cells("Stage").Value IsNot Nothing, selectedRow.Cells("Stage").Value.ToString(), "")
            TextBox1.Text = If(selectedRow.Cells("Transaction").Value IsNot Nothing, selectedRow.Cells("Transaction").Value.ToString(), "")

            Dim saleDateText As String = If(selectedRow.Cells("Sale_Date").Value IsNot Nothing, selectedRow.Cells("Sale_Date").Value.ToString(), "")
            If DateTime.TryParse(saleDateText, Nothing) Then
                Try
                    dtpSaleDate.Value = DateTime.Parse(saleDateText)
                Catch
                    dtpSaleDate.Value = Date.Today
                End Try
            Else
                dtpSaleDate.Value = Date.Today
            End If

            Button1.Enabled = True
            btnSaveSale.Enabled = False
        Catch ex As Exception
            MessageBox.Show("Error selecting row: " & ex.Message)
        End Try
    End Sub

    ' --------------------------
    ' Reset/Clear button (Button4)
    ' --------------------------
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click

        Try
            If DataGridView1.SelectedRows.Count = 0 Then
                MessageBox.Show("Please select a row to delete")
                Exit Sub
            End If
            Dim transactionID As String = DataGridView1.SelectedRows(0).Cells("Transaction").Value.ToString
            Dim confirm As DialogResult = MessageBox.Show("Are you sure you want to delete this sale?", "Confirm delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning)
            If confirm = DialogResult.No Then
                Exit Sub
            End If
            Using conn As New OleDbConnection(connectionString)
                conn.Open()
                Dim sql As String = "DELETE FROM [Sales] WHERE [Transaction]=?"

                Using cmd As New OleDbCommand(sql, conn)
                    cmd.Parameters.Add("@p1", OleDbType.VarWChar).Value = transactionID
                    cmd.ExecuteNonQuery()

                End Using
                conn.Close()
            End Using

            Dim dash = TryCast(Me.Owner, Form1)
            If dash IsNot Nothing Then
                dash.LoadTotalsFromFile()
                dash.RefreshLabels()
            End If

            MessageBox.Show("sale deleted successfully")
            LoadData()
        Catch ex As Exception
            MessageBox.Show("delete failed: " & ex.Message)
        End Try
        Button1.Enabled = False
        btnSaveSale.Enabled = True

    End Sub


    Private Function AdjustProductStock(ProductName As String, quantityDiff As Integer) As Boolean
        Dim parseCsvLine
        Dim productFile As String = "C:\Temp\products\products.csv"
        If Not File.Exists(productFile) Then
            MessageBox.Show("Product file Not found.")
            Return False
        End If

        Dim lines = File.ReadAllLines(productFile).ToList()
        If lines.Count <= 1 Then
            MessageBox.Show("Not Product found Integer product file.")
            Return False
        End If
        Dim Updated As Boolean = False
        For i As Integer = 1 To lines.Count - 1
            Dim parts = parseCsvLine(lines(i))
            If parts.Length >= 8 Then
                Dim Curentname = parts(2).Trim(""""c)
                If String.Equals(Curentname, ProductName, StringComparison.OrdinalIgnoreCase) Then
                    Dim stockStr = parts(6).Trim(""""c)
                    Dim currentstock As Integer = 0
                    Integer.TryParse(stockStr, currentstock)

                    Dim newstock = currentstock - quantityDiff
                    If quantityDiff > 0 AndAlso newstock Then
                        MessageBox.Show($"Insufficient stock for {ProductName}.Only {currentstock} available")
                        Return False
                    End If
                    parts(6) = newstock.ToString()
                    'lines(i) = String.Join(",", parts.Select(Function(p) $""""{p.Trim(""""c)}""""))
                    Updated = True
                    Exit For
                End If
            End If


        Next

        If Updated Then
            File.WriteAllLines(productFile, lines)
            Return True
        Else
            MessageBox.Show($"Product '{ProductName}' not found.")
            Return False
        End If
    End Function

    ' --------------------------
    ' Unused event placeholders (kept so form doesn't break)
    ' --------------------------
    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick
    End Sub

    Private Sub ToolStrip1_ItemClicked(sender As Object, e As ToolStripItemClickedEventArgs) Handles ToolStrip1.ItemClicked
    End Sub

    Private Sub BtnSalesDashboard_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
    End Sub

    Private Sub ComboBox3_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox3.SelectedIndexChanged

        Dim selectedProduct As String = ComboBox3.Text.Trim()
        If selectedProduct = "" Then Exit Sub

        ' Load product image
        Dim imageFolder As String = "C:\Temp\ProductImages"
        Dim imagePath As String = Path.Combine(imageFolder, selectedProduct.Replace(" ", "") & ".png")
        If File.Exists(imagePath) Then
            PictureBox1.Image = Image.FromFile(imagePath)
        Else
            PictureBox1.Image = Nothing
        End If

        ' Load unit price from CSV (existing code)
        Dim filePath As String = "C:\Temp\Product_List.csv"
        If File.Exists(filePath) Then
            Dim lines() As String = File.ReadAllLines(filePath)
            For i As Integer = 1 To lines.Length - 1
                Dim cols() As String = lines(i).Split(","c)
                If cols.Length >= 5 AndAlso cols(1).Trim().ToLower() = selectedProduct.ToLower() Then
                    TextBox3.Text = cols(4).Trim() ' Unit Price

                    'Assuming column 1 = product name, column 4 = UnitPrice
                    If Decimal.TryParse(cols(4).Trim(), unitPrice) Then
                        'Set the unitprice iniially to just the unitprice
                        TextBox3.Text = currentUnitPrice.ToString("F2")

                        'Auto update total if quantity already entered

                        Dim qty As Integer
                        If Integer.TryParse(TextBox2.Text, qty) AndAlso qty > 0 Then
                            Dim total As Decimal = qty * currentUnitPrice
                            TextBox3.Text = total.ToString("F2")
                        End If
                    End If
                    Exit For
                End If
            Next
        Else
            MessageBox.Show("Product list not found at:" & filePath, "File Missing")
        End If
    End Sub



    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click


    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged

    End Sub

    Private Sub CalculateAmount()
        Dim qty As Integer

        If Integer.TryParse(TextBox2.Text, qty) AndAlso unitPrice > 0 Then
            Dim total As Decimal = qty * unitPrice
            TextBox3.Text = total.ToString("F2")
        Else
            TextBox3.Text = "0,00"
        End If
    End Sub

    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs) Handles TextBox3.TextChanged

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

    End Sub
End Class