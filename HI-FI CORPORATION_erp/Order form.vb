Imports System.Data.OleDb
Public Class Order_form
    Dim ProductPrice As Decimal = 0D

    Private Sub SetupDataGridView()
        DataGridView1.Columns.Clear()
        DataGridView1.AutoGenerateColumns = False

        ' Product ComboBox column
        Dim colProduct As New DataGridViewComboBoxColumn With {
            .Name = "Product",
            .HeaderText = "Product",
            .DisplayStyle = DataGridViewComboBoxDisplayStyle.ComboBox
        }

        DataGridView1.Columns.Add(colProduct)

        ' Other columns
        DataGridView1.Columns.Add("Quantity", "Quantity")
        DataGridView1.Columns.Add("Unit_Cost", "Unit_Cost")
        DataGridView1.Columns.Add("Discount", "Discount (%)")
        DataGridView1.Columns.Add("LineTotal", "Subtotal")
        DataGridView1.Columns.Add("VAT", "VAT (15%)")
        DataGridView1.Columns.Add("Total", "Total")
    End Sub

    ' Load products from Product Management table into the ComboBox column
    Private Sub LoadProductsToComboBox()

        ComboBox1.Items.Clear()
        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()
                Dim sql As String = "SELECT [Product_Name], [Unit_Cost] FROM [ProductManagement] ORDER BY [Product_Name]"
                Using cmd As New OleDbCommand(sql, conn)
                    Using reader As OleDbDataReader = cmd.ExecuteReader()
                        While reader.Read()
                            ComboBox1.Items.Add(reader("Product_Name").ToString())
                            'ProductPrice = CDec(reader("Unit_Cost").ToString)
                            'TextBox8.Text = ProductPrice
                        End While
                    End Using
                End Using
                conn.Close()
            End Using

            If ComboBox1.Items.Count > 0 AndAlso ComboBox1.SelectedIndex = -1 Then
                ComboBox1.SelectedIndex = 0
            End If

        Catch ex As Exception
            MessageBox.Show("Error loading products: " & ex.Message)
        End Try

    End Sub

    ' Recalculate totals when quantity, unit price, or discount changes
    Private Sub DataGridView1_CellEndEdit(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellEndEdit
        If e.RowIndex < 0 Then Exit Sub

        Dim row As DataGridViewRow = DataGridView1.Rows(e.RowIndex)

        ' If the Product column was changed, auto-fill UnitPrice
        If e.ColumnIndex = DataGridView1.Columns("Product").Index Then
            Dim productName As String = row.Cells("Product").Value?.ToString()
            If String.IsNullOrEmpty(productName) Then Exit Sub

            Dim dtProducts As DataTable = TryCast(DataGridView1.Tag, DataTable)
            If dtProducts IsNot Nothing Then
                Dim found() As DataRow = dtProducts.Select("Product_Name='" & productName.Replace("'", "''") & "'")
                If found.Length > 0 Then
                    row.Cells("Unit_Cost").Value = Convert.ToDecimal(found(0)("Unit_Cost"))
                End If
            End If
        End If

        ' Calculate totals for the row
        Dim qty As Decimal = 0, unitPrice As Decimal = 0, discount As Decimal = 0
        Decimal.TryParse(row.Cells("Quantity").Value?.ToString(), qty)
        Decimal.TryParse(row.Cells("Unit_Cost").Value?.ToString(), unitPrice)
        Decimal.TryParse(row.Cells("Discount").Value?.ToString(), discount)

        Dim lineTotal As Decimal = qty * unitPrice
        Dim discountAmount As Decimal = lineTotal * (discount / 100D)
        Dim subTotal As Decimal = lineTotal - discountAmount
        Dim vat As Decimal = subTotal * 0.15D
        Dim total As Decimal = subTotal + vat

        row.Cells("LineTotal").Value = Math.Round(subTotal, 2)
        row.Cells("VAT").Value = Math.Round(vat, 2)
        row.Cells("Total").Value = Math.Round(total, 2)
    End Sub

    Public Sub LoadData()
        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                Dim sql As String = "Select * FROM  [Order]"
                Dim adapter As New OleDbDataAdapter(sql, conn)
                Dim table As New DataTable
                adapter.Fill(table)
                DataGridView1.DataSource = table
            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to load data: " & ex.Message)
        End Try
    End Sub

    ' Load suppliers (ComboBox)
    Private Sub LoadSuppliers()
        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()
                Dim cmd As New OleDbCommand("SELECT Supplier_Name FROM Suppliers ORDER BY Supplier_Name", conn)
                Using reader As OleDbDataReader = cmd.ExecuteReader()
                    ComboBox2.Items.Clear()
                    While reader.Read()
                        ComboBox2.Items.Add(reader("Supplier_Name").ToString())
                    End While
                End Using
            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to load suppliers: " & ex.Message)
        End Try
    End Sub

    ' Save all rows to PurchaseOrders table
    Private Sub ButtonSave_Click(sender As Object, e As EventArgs) Handles Button4.Click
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
                    "INSERT INTO [Order] " &
                    "(PO_ID, Supplier, PO_Date, Product, Quantity, Unit_Cost, Discount, VAT, Total, Status ) " &
                    "VALUES (?,?,?,?,?,?,?,?,?,?)", conn)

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
                    cmd.Parameters.AddWithValue("?", TextBox8.Text)

                    cmd.ExecuteNonQuery()
                End Using


                conn.Close()
            End Using

            MessageBox.Show("Purchase order saved successfully!")
            'DataGridView1.Rows.Clear()
            ComboBox2.SelectedIndex = -1

        Catch ex As Exception
            MessageBox.Show("Failed to save: " & ex.Message)
        End Try
        LoadData()
        Payable.ShowDialog()
        ' LoadCartData()

    End Sub

    Private Function GetRow(table As String, field As String, value As String) As OleDbDataReader
        Dim conn As New OleDbConnection(connectionString)
        Dim cmd As New OleDbCommand($"SELECT * FROM {table} WHERE {field}=?", conn)
        cmd.Parameters.Add("?", OleDbType.VarChar).Value = value
        conn.Open()
        Return cmd.ExecuteReader(CommandBehavior.CloseConnection)

    End Function

    Private Sub ComboBox2_SelectedIndexChanged_1(sender As Object, e As EventArgs) Handles ComboBox2.SelectedIndexChanged
        If ComboBox2.SelectedIndex = -1 Then
            Exit Sub
        End If
        Using conn As New OleDbConnection(connectionString)
            conn.Open()
            Dim cmd As New OleDbCommand("SELECT Contact_Person, Contact_Number, Email, Address From [Suppliers] Where Supplier_Name=?", conn)
            cmd.Parameters.AddWithValue("?", ComboBox2.Text)
            Using dr As OleDbDataReader = cmd.ExecuteReader()
                If dr.Read() Then
                    TextBox9.Text = dr("Contact_Person").ToString
                    TextBox1.Text = dr("Contact_Number").ToString
                    TextBox4.Text = dr("Email").ToString
                    TextBox10.Text = dr("Address").ToString
                End If
            End Using

        End Using
    End Sub

    Private Sub CalculateTotal()
        Dim qty, TotalTax, discount As Decimal

        Decimal.TryParse(TextBox3.Text, qty)
        Decimal.TryParse(TextBox7.Text, TotalTax)
        Decimal.TryParse(TextBox5.Text, discount)

        Dim total = qty * ProductPrice

        total -= total * (discount / 100D)
        TotalTax = total * 0.15D
        TextBox6.Text = total.ToString("0.00")
        TextBox7.Text = TotalTax.ToString("0.00")

    End Sub

    Private Sub LoadCompanyInfo()
        Using conn As New OleDb.OleDbConnection(connectionString)
            conn.Open()

            Dim cmd As New OleDb.OleDbCommand("SELECT TOP 1 * FROM Setting", conn)
            Using dr As OleDb.OleDbDataReader = cmd.ExecuteReader()
                If dr.Read() Then
                    Label2.Text = dr("CompanyName").ToString()
                    Label4.Text = dr("Address").ToString()
                    Label5.Text = dr("Website").ToString()
                    Label6.Text = dr("Email").ToString()
                    Label10.Text = dr("LogoPath").ToString()

                    Dim LogoPath As String = dr("LogoPath").ToString()
                    If IO.File.Exists(LogoPath) Then
                        PictureBox1.Image = Image.FromFile(LogoPath)

                    End If
                End If
            End Using
        End Using
    End Sub

    Private Sub Order_form_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()

        LoadSuppliers()
        LoadProductsToComboBox()
        LoadCompanyInfo()
        CalculateTotal()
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
    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged


        Using r = GetRow("[ProductManagement]", "[Product_Name] ", ComboBox1.Text)
            If r.Read() Then
                ProductPrice = CDec(r("Unit_Cost").ToString)
                TextBox2.Text = ProductPrice
            End If
        End Using
        CalculateTotal()
    End Sub

    Private Sub TextBox5_TextChanged(sender As Object, e As EventArgs) Handles TextBox5.TextChanged
        CalculateTotal()
    End Sub

    Public Sub ColorGrid()
        For Each row As DataGridViewRow In DataGridView1.Rows

            If row.IsNewRow Then Continue For
            If row.Cells("Status").Value IsNot Nothing Then
                Dim StatusValue As String = row.Cells("Status").Value.ToString()
                If StatusValue = "Paid" Then
                    row.DefaultCellStyle.BackColor = Color.LightBlue
                ElseIf StatusValue = "Pending" Then
                    row.DefaultCellStyle.BackColor = Color.LightPink
                End If
            End If
        Next
    End Sub

    Private Sub Label21_Click(sender As Object, e As EventArgs)

    End Sub

    Private Sub Label20_Click(sender As Object, e As EventArgs) Handles Label20.Click

    End Sub

    Private Sub Label9_Click(sender As Object, e As EventArgs) Handles Label9.Click

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub

    Private Sub TextBox2_TextChanged(sender As Object, e As EventArgs) Handles TextBox2.TextChanged

    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellDoubleClick
        If e.RowIndex < 0 Then Exit Sub
        Dim Pay As New Payable()
        Pay.SelectedSupplierID = DataGridView1.Rows(e.RowIndex).Cells("PO_ID").Value.ToString()
        ' Pay.SelectedAccount.ID = DataGridView1.Rows(e.RowIndex).Cells("PO_ID").Value.ToString()
        Pay.SelectedCustomer = DataGridView1.Rows(e.RowIndex).Cells("Supplier").Value.ToString
        'Pay.Selected = DataGridView1.Rows(e.RowIndex).Cells("Supplier_ID").Value.ToString()
        Pay.SelectedTax = DataGridView1.Rows(e.RowIndex).Cells("VAT").Value.ToString()
        Pay.SelectedQty = DataGridView1.Rows(e.RowIndex).Cells("Quantity").Value.ToString
        'Pay.SelectedDate = DataGridView1.Rows(e.RowIndex).Cells("PO_Date").Value.ToString()
        'Pay.SelectedDue = DataGridView1.Rows(e.RowIndex).Cells("DueDate").Value.ToString()
        Pay.InvoiceAmount = DataGridView1.Rows(e.RowIndex).Cells("Total").Value.ToString
        Pay.ShowDialog()
    End Sub
End Class