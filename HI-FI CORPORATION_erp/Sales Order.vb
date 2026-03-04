Imports System.Data.OleDb

Public Class Sales_Order
    'Public Property Product As String
    'Public Property Quantity As Integer
    'Public Property Unit_Price As Decimal

    Private ProductPrice As Decimal = 0D




    ' =========================
    ' FORM LOAD
    ' =========================
    Private Sub Sales_Order_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        SetupDataGridView()
        LoadProductsToComboBox()
        ReloadCustomerCombo()
        LoadCompanyInfo()
        LoadData()
        LoadSalesOrderIntoGrid()

        CalculateTotal()

    End Sub

    ' =========================
    ' LOAD CUSTOMERS
    ' =========================
    Public Sub ReloadCustomerCombo()
        ComboBox2.Items.Clear()

        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                Using cmd As New OleDbCommand("SELECT CustomerName FROM Customer", conn)
                    Using dr = cmd.ExecuteReader()
                        While dr.Read()
                            ComboBox2.Items.Add(dr("CustomerName").ToString())
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to load Customers: " & ex.Message)
        End Try
    End Sub

    ' =========================
    ' LOAD PRODUCTS
    ' =========================
    Private Sub LoadProductsToComboBox()
        ComboBox1.Items.Clear()

        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                Using cmd As New OleDbCommand(
                    "SELECT Product_Name FROM ProductManagement ORDER BY Product_Name", conn)
                    Using dr = cmd.ExecuteReader()
                        While dr.Read()
                            ComboBox1.Items.Add(dr("Product_Name").ToString())
                        End While
                    End Using
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to load products: " & ex.Message)
        End Try
    End Sub

    ' =========================
    ' PRODUCT SELECTED
    ' =========================
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) _
        Handles ComboBox1.SelectedIndexChanged

        Using r = GetRow("[ProductManagement]", "[Product_Name]", ComboBox1.Text)
            If r.Read() Then
                ProductPrice = CDec(r("Unit_Cost").ToString)
                TextBox2.Text = ProductPrice
            End If
        End Using
        CalculateTotal()
    End Sub

    Private Function GetRow(table As String, Field As String, Value As String) As OleDbDataReader
        Dim Conn As New OleDbConnection(connectionString)
        Dim cmd As New OleDbCommand($"SELECT * FROM {table} WHERE {Field} = ?", Conn)
        cmd.Parameters.Add("?", OleDbType.VarChar).Value = Value
        Conn.Open()
        Return cmd.ExecuteReader(CommandBehavior.CloseConnection)
    End Function

    ' =========================
    ' CALCULATE TOTAL
    ' =========================
    Private Sub CalculateTotal()
        Dim Price As Decimal = 0D
        Dim qty As Integer = 1
        Dim Discount As Decimal = 0D
        Dim SubTotal As Decimal = 0D
        Dim Vat As Decimal = 0D
        Dim Total As Decimal = 0D

        If Not Decimal.TryParse(TextBox2.Text, Price) Then
            'MessageBox.Show("Enter a valid Price")
            Exit Sub
        End If

        If Not Integer.TryParse(TextBox3.Text, qty) Then
            qty = 1
        End If

        If Not Decimal.TryParse(TextBox5.Text, Discount) Then
            Discount = 0D
        End If

        'Decimal.TryParse(TextBox2.Text, Price)
        'Integer.TryParse(TextBox3.Text, qty)
        'Decimal.TryParse(TextBox5.Text, Discount)

        SubTotal = Price * qty

        SubTotal = SubTotal - Discount
        If SubTotal < 0 Then SubTotal = 0
        Vat = SubTotal * 0.15

        Total = SubTotal + Vat

        'If TextBox3.Text = "" Then
        '    TextBox3.Text = 1
        'End If


    
        TextBox6.Text = SubTotal.ToString("F2")
        TextBox7.Text = Vat.ToString("F2")
        TextBox10.Text = Total.ToString


    End Sub

    Private Sub TextBox3_TextChanged(sender As Object, e As EventArgs) _
        Handles TextBox3.TextChanged, TextBox5.TextChanged
        CalculateTotal()
    End Sub



    Private Sub LoadSalesOrderIntoGrid()

    End Sub

    Public Sub SetupInvoiceGrid()

    End Sub


    ' =========================
    ' SAVE SALES ORDER
    ' =========================
    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        If ComboBox2.SelectedIndex < 0 Or ComboBox1.SelectedIndex < 0 Then
            MessageBox.Show("Select Customer and product first.")
            Exit Sub
        End If
        Dim supplier As String = ComboBox2.Text
        Dim poDate As Date = DateTimePicker1.Value
        Dim poID As String = "PO" & DateTime.Now.ToString("yyyyMMddHHmmss")

        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                Using cmd As New OleDbCommand(
                    "INSERT INTO [Sales_Order] " &
                    "(PO_ID, Supplier, PO_Date, Product, Quantity, Unit_Cost, Discount, VAT, Total) " &
                    "VALUES (?,?,?,?,?,?,?,?,?)", conn)

                    cmd.Parameters.AddWithValue("@PO_ID", poID)
                    cmd.Parameters.AddWithValue("@Supplier", supplier)
                    cmd.Parameters.AddWithValue("@PO_Date", poDate)
                    'cmd.Parameters.AddWithValue("?", ComboBox2.Text)
                    cmd.Parameters.AddWithValue("?", ComboBox1.Text)
                    cmd.Parameters.AddWithValue("?", TextBox3.Text)
                    cmd.Parameters.AddWithValue("?", ProductPrice)
                    cmd.Parameters.AddWithValue("?", TextBox5.Text)
                    cmd.Parameters.AddWithValue("?", TextBox7.Text)
                    cmd.Parameters.AddWithValue("?", TextBox6.Text)
                    'cmd.Parameters.AddWithValue("?", TextBox8.Text)

                    cmd.ExecuteNonQuery()
                End Using
                ' Update product stock
                Using cmdStock As New OleDbCommand(
                    "UPDATE ProductManagement
                    SET Current_Stock = IIf(Current_Stock Is Null, 0, Current_Stock) - ? 
                    WHERE ProductID = ?", conn)

                    cmdStock.Parameters.Add("?", OleDbType.Integer).Value = TextBox5.Text
                    cmdStock.Parameters.Add("?", OleDbType.VarChar).Value = TextBox3.Text
                    cmdStock.ExecuteNonQuery()
                End Using
            End Using
            LoadSalesOrderIntoGrid()

            MessageBox.Show("Sales order saved successfully!", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information)
            'Ask user if they want to create an invoice
            Dim goToInvoice As DialogResult = MessageBox.Show("Do you want to create an invoice for this Sales_Order now?", "Create Invoice", MessageBoxButtons.YesNo, MessageBoxIcon.Question)

            If goToInvoice = DialogResult.Yes Then
                ' Open CreateInvoice pre-filled with this Sales_Order
                Dim invform As New Create_Invoice

                'Ensure DataGridView columns exist before adding rows

                invform.SetupDataGridView()

                'Pre-Fill customer
                invform.ComboBox2.Text = ComboBox2.Text

                For Each row As DataGridViewRow In DataGridView1.Rows
                    If row.IsNewRow Then Continue For

                    Dim inv As New Create_Invoice()
                    inv.SelectedProduct = row.Cells("Product").Value.ToString()
                    inv.SelectedDiscount = row.Cells("Quantity").Value.ToString()
                    inv.SelectedUnit_Cost = row.Cells("Unit_Cost").Value.ToString()
                    inv.SelectedDiscount = 0D

                    inv.ShowDialog()
                Next

                invform.Update()


            End If

            LoadData()
            ComboBox2.SelectedIndex = -1
        Catch ex As Exception
            MessageBox.Show("Save failed: " & ex.Message)
        End Try

    End Sub

    Private Sub PromptInvoice(transactionNumber As String)
        'If ComboBox2.Text.Trim().ToLower = "won" Then
        '    Dim Results As DialogResult = MessageBox.Show($"Sale has been successfully saved under stage: Won." & vbCrLf & $"Do you want to create an sale Order for transaction no:{transactionNumber}?", "Create Order?", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        '    If Results = DialogResult.Yes Then

        Dim Create_Invoice As New Create_Invoice()
        ' Create_Invoice.colProduct.Text = ComboBox1.Text
        ' Sales_Order.TextBox3.Text = TextBox2.Text
        Create_Invoice.TextBox1.Text = TextBox2.Text
        Create_Invoice.ComboBox1.Text = ComboBox2.Text
        Create_Invoice.ShowDialog()

        '    End If
        'End If
    End Sub


    ' =========================
    ' LOAD GRID DATA
    ' =========================
    Private Sub LoadData()
        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                Dim dt As New DataTable
                Using da As New OleDbDataAdapter("SELECT * FROM Sales_Order", conn)
                    da.Fill(dt)
                End Using

                DataGridView1.DataSource = dt
            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to load data: " & ex.Message)
        End Try
    End Sub

    'Private Sub LoadOrdersByCustomer(customer As String)
    '    Using conn As New OleDbConnection(connectionString)
    '        Dim dt As New DataTable
    '        Dim cmd As New OleDbCommand("select Customer, Product, Quantity, Unit_ost, Discount")
    '    End Using
    'End Sub

    Private Sub ComboBox2_SelectedIndexChanged_1(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged
        If ComboBox2.SelectedIndex = -1 Then
            Exit Sub
        End If
        Using conn As New OleDbConnection(connectionString)
            conn.Open()
            Dim cmd As New OleDbCommand("SELECT PhoneNumber, Email, Address From [Customer] Where CustomerName=?", conn)
            cmd.Parameters.AddWithValue("?", ComboBox2.Text)
            Using dr As OleDbDataReader = cmd.ExecuteReader()
                If dr.Read() Then
                    'TextBox9.Text = dr("Contact_Person").ToString
                    TextBox1.Text = dr("PhoneNumber").ToString
                    TextBox4.Text = dr("Email").ToString
                    TextBox9.Text = dr("Address").ToString
                End If
            End Using

        End Using
    End Sub

    ' =========================
    ' SETUP GRID
    ' =========================
    Public Sub SetupDataGridView()
        DataGridView1.AutoGenerateColumns = True
        DataGridView1.AllowUserToAddRows = False
        DataGridView1.ReadOnly = True
    End Sub

    Private Sub DataGridView1_SelectionChanged(sender As Object, e As EventArgs) Handles DataGridView1.SelectionChanged
        If DataGridView1.SelectedRows.Count = 0 Then
            'Button1.Enabled = False
            'btnSaveSale.Enabled = True
            Return
        End If

        Try
            Dim selectedRow = DataGridView1.SelectedRows(0)
            ComboBox2.Text = If(selectedRow.Cells("Supplier").Value IsNot Nothing, selectedRow.Cells("Supplier").Value.ToString(), "")
            ComboBox1.Text = If(selectedRow.Cells("Product").Value IsNot Nothing, selectedRow.Cells("Product").Value.ToString(), "")
            TextBox7.Text = If(selectedRow.Cells("VAT").Value IsNot Nothing, selectedRow.Cells("VAT").Value.ToString(), "")
            TextBox6.Text = If(selectedRow.Cells("LineTotal").Value IsNot Nothing, selectedRow.Cells("LineTotal").Value.ToString(), "")
            TextBox2.Text = If(selectedRow.Cells("Unit_Cost").Value IsNot Nothing, selectedRow.Cells("Unit_Cost").Value.ToString(), "")
            TextBox3.Text = If(selectedRow.Cells("Quantity").Value IsNot Nothing, selectedRow.Cells("Quantity").Value.ToString(), "")
            TextBox5.Text = If(selectedRow.Cells("Discount").Value IsNot Nothing, selectedRow.Cells("Discount").Value.ToString(), "")

        Catch ex As Exception
            MessageBox.Show("Error selecting row: " & ex.Message)
        End Try
    End Sub



    Private Sub DataGridView1_CellBeginEdit(sender As Object, e As DataGridViewCellCancelEventArgs) _
Handles DataGridView1.CellBeginEdit

        Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)

        If row.Cells("IsInvoiced").Value?.ToString() = "Yes" Then
            MessageBox.Show("This sales order has already been invoiced and cannot be edited.",
                        "Editing Locked",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning)
            e.Cancel = True
        End If
    End Sub



    ' =========================
    ' LOAD COMPANY INFO
    ' =========================
    Private Sub LoadCompanyInfo()
        Using conn As New OleDbConnection(connectionString)
            conn.Open()

            Using cmd As New OleDbCommand("SELECT TOP 1 * FROM Setting", conn)
                Using dr = cmd.ExecuteReader()
                    If dr.Read() Then
                        Label2.Text = dr("CompanyName").ToString()
                        Label4.Text = dr("Address").ToString()
                        Label5.Text = dr("Website").ToString()
                        Label6.Text = dr("Email").ToString()

                        Dim logoPath As String = dr("LogoPath").ToString()
                        If IO.File.Exists(logoPath) Then
                            PictureBox1.Image = Image.FromFile(logoPath)
                        End If
                    End If
                End Using
            End Using
        End Using
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click


    End Sub

    Private Sub TextBox6_TextChanged(sender As Object, e As EventArgs) Handles TextBox6.TextChanged

    End Sub

    Private Sub Label8_Click(sender As Object, e As EventArgs) Handles Label8.Click

    End Sub
End Class
