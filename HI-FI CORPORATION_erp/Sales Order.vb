Imports System.Data.OleDb

Public Class Sales_Order

    ' =========================
    ' CONFIG
    ' =========================
    'Private ReadOnly connectionString As String =
    '    "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=|DataDirectory|\Inventory.accdb;"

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

        If ComboBox1.SelectedIndex = -1 Then Exit Sub

        Using conn As New OleDbConnection(connectionString)
            conn.Open()

            Using cmd As New OleDbCommand(
                "SELECT Unit_Cost FROM ProductManagement WHERE Product_Name = ?", conn)

                cmd.Parameters.AddWithValue("?", ComboBox1.Text)

                Using dr = cmd.ExecuteReader()
                    If dr.Read() Then
                        ProductPrice = CDec(dr("Unit_Cost"))
                        TextBox2.Text = ProductPrice.ToString("0.00")
                    End If
                End Using
            End Using
        End Using

        CalculateTotal()
    End Sub

    ' =========================
    ' CALCULATE TOTAL
    ' =========================
    Private Sub CalculateTotal()
        Dim qty As Decimal
        Dim discount As Decimal

        Decimal.TryParse(TextBox3.Text, qty)
        Decimal.TryParse(TextBox5.Text, discount)

        Dim subTotal As Decimal = qty * ProductPrice
        subTotal -= subTotal * (discount / 100D)

        Dim vat As Decimal = subTotal * 0.15D
        Dim total As Decimal = subTotal + vat

        TextBox6.Text = total.ToString("0.00")   ' Total
        TextBox7.Text = vat.ToString("0.00")     ' VAT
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

                    cmd.ExecuteNonQuery()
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

                'invform.SetupInvoiceGrid()

                'Pre-Fill customer
                invform.ComboBox1.Text = ComboBox1.Text

                For Each row As DataGridViewRow In DataGridView1.Rows
                    If row.IsNewRow Then Continue For

                    Dim newRow = invform.DataGridView1.Rows(invform.DataGridView1.Rows.Add)
                    newRow.Cells("Product").Value = row.Cells("Product").Value
                    newRow.Cells("Quantity").Value = row.Cells("Quantity").Value
                    newRow.Cells("Unit_Cost").Value = row.Cells("Unit_Cost").Value
                    newRow.Cells("Discount").Value = 0
                Next

                invform.Update()

                invform.Show()
            End If

            LoadData()
            ComboBox2.SelectedIndex = -1
        Catch ex As Exception
            MessageBox.Show("Save failed: " & ex.Message)
        End Try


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
    Private Sub SetupDataGridView()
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
End Class
