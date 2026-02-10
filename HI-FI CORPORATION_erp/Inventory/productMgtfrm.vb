Imports System.IO
Imports System.Data
Imports System.Data.OleDb

Public Class productMgtFrm

    ' === Product fields ===
    Dim SKU As String
    Dim productsName As String
    Dim Category As String
    Dim unitCost As Decimal
    Dim unitPrice As Decimal
    Dim currentStock As String
    Dim reorderLevel As String
    Dim supplier As String
    Dim productID As Integer

    Private ReadOnly filePath As String = "C:\Temp\Product_List.csv"

    Public Function GetProductList() As Dictionary(Of String, Decimal)
        Dim productList As New Dictionary(Of String, Decimal)

        ' Assuming you have a DataGridView named dgvProducts
        ' with columns: "ProductName" and "Price"
        For Each row As DataGridViewRow In DataGridView1.Rows
            If row.IsNewRow Then Continue For

            Dim name As String = Convert.ToString(row.Cells("ProductName").Value)
            Dim price As Decimal = 0D
            Decimal.TryParse(Convert.ToString(row.Cells("Price").Value), price)

            If Not String.IsNullOrWhiteSpace(name) AndAlso Not productList.ContainsKey(name) Then
                productList.Add(name, price)
            End If
        Next

        Return productList
    End Function

    ' === FORM LOAD ===
    Private Sub productMgtFrm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' Populate combo boxes
        ComboBox1.Items.AddRange({"Electronics", "Groceries", "Clothing", "Other"})
        ComboBox2.Items.AddRange({"0", "10", "20", "50", "100"})
        ComboBox3.Items.AddRange({"10", "20", "50", "100"})

        ComboBox1.SelectedIndex = 0
        ComboBox2.SelectedIndex = 0
        ComboBox3.SelectedIndex = 0
        LoadData()
        ' Load CSV into DataGridView if exists
        'If File.Exists(filePath) Then LoadFileToDataGridView(filePath)

    End Sub

    ' === LOAD DATA INTO DATAGRIDVIEW ===
    'Private Sub LoadFileToDataGridView(filePath As String)
    '    Dim dt As New DataTable()
    '    Dim lines() As String = File.ReadAllLines(filePath)

    '    If lines.Length > 0 Then
    '        Dim headers() As String = lines(0).Split(","c)
    '        For Each header As String In headers
    '            dt.Columns.Add(header)
    '        Next

    '        For i As Integer = 1 To lines.Length - 1
    '            Dim data() As String = lines(i).Split(","c)
    '            If data.Length < dt.Columns.Count Then Array.Resize(data, dt.Columns.Count)
    '            dt.Rows.Add(data)
    '        Next
    '    End If

    '    DataGridView1.DataSource = dt
    'End Sub

    Private Sub LoadData()
        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                Dim sql As String = "Select * FROM[ProductManagement]"
                Dim adapter As New OleDbDataAdapter(sql, conn)
                Dim table As New DataTable
                adapter.Fill(table)
                DataGridView1.DataSource = table
            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to load data: " & ex.Message)
        End Try
    End Sub

    ' === SAVE NEW PRODUCT ===
    'Private Sub SaveToFile()
    '    ' Validate required fields
    '    If TextBox2.Text = "" Or ComboBox1.Text = "" Or TextBox3.Text = "" Or TextBox4.Text = "" Or
    '       ComboBox2.Text = "" Or ComboBox3.Text = "" Or TextBox5.Text = "" Then
    '        MessageBox.Show("Please fill in all required fields.", "Missing Information")
    '        Exit Sub
    '    End If

    '    ' Ensure directory exists
    '    Dim directoryPath As String = "C:\Temp"
    '    If Not Directory.Exists(directoryPath) Then Directory.CreateDirectory(directoryPath)

    '    ' Append product
    '    Dim fileExists As Boolean = File.Exists(filePath)
    '    Using writer As New StreamWriter(filePath, True)
    '        If Not fileExists Then
    '            writer.WriteLine("SKU,ProductName,ProductID,Category,UnitCost,UnitPrice,CurrentStock,ReorderLevel,SupplierID")
    '        End If

    '        Dim line As String = TextBox2.Text.Trim() & "," &
    '                             TextBox4.Text.Trim() & "," &
    '                             TextBox3.Text.Trim() & "," &
    '                             ComboBox1.Text.Trim() & "," &
    '                             TextBox5.Text.Trim() & "," &
    '                             TextBox7.Text.Trim() & "," &
    '                             ComboBox2.Text.Trim() & "," &
    '                             ComboBox3.Text.Trim() & "," &
    '                             TextBox8.Text.Trim()

    '        writer.WriteLine(line)
    '    End Using

    '    MessageBox.Show("Product saved successfully.", "Saved")

    '    ' Refresh DataGridView and dashboard
    '    LoadFileToDataGridView(filePath)
    '    RefreshDashboard()
    'End Sub

    ' === EDIT PRODUCT ===
    Private Sub btnEditProduct_Click(sender As Object, e As EventArgs) Handles btnEditProduct.Click
        Try
            If DataGridView1.SelectedRows.Count = 0 Then
                MessageBox.Show("Please select a product to edit.", "No Selection")
                Exit Sub
            End If

            Dim selectedIndex As Integer = DataGridView1.SelectedRows(0).Index
            Dim lines As List(Of String) = File.ReadAllLines(filePath).ToList()

            If selectedIndex < lines.Count - 1 Then
                Dim updatedLine As String = TextBox2.Text.Trim() & "," &
                                 TextBox4.Text.Trim() & "," &
                                 TextBox3.Text.Trim() & "," &
                                 ComboBox1.Text.Trim() & "," &
                                 TextBox5.Text.Trim() & "," &
                                 TextBox7.Text.Trim() & "," &
                                 ComboBox2.Text.Trim() & "," &
                                 ComboBox3.Text.Trim() & "," &
                                 TextBox8.Text.Trim()


                lines(selectedIndex + 1) = updatedLine
                File.WriteAllLines(filePath, lines)

                LoadData()
                RefreshDashboard()

                MessageBox.Show("Product updated successfully.", "Update Complete")
            End If
        Catch ex As Exception
            MessageBox.Show("Unable to edit product: " & ex.Message, "Error")
        End Try
    End Sub

    ' === DELETE PRODUCT ===
    Private Sub btnDeleteProduct_Click(sender As Object, e As EventArgs) Handles btnDeleteProduct.Click
        If DataGridView1.SelectedRows.Count = 0 Then
            MessageBox.Show("Please select a product to delete.", "No Selection")
            Exit Sub
        End If

        Dim confirmResult As DialogResult = MessageBox.Show("Are you sure you want to delete this product?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question)
        If confirmResult = DialogResult.No Then Exit Sub

        Dim lines As List(Of String) = File.ReadAllLines(filePath).ToList()
        Dim selectedIndex As Integer = DataGridView1.SelectedRows(0).Index + 1

        If selectedIndex >= 1 AndAlso selectedIndex < lines.Count Then
            lines.RemoveAt(selectedIndex)
            File.WriteAllLines(filePath, lines)

            LoadData()
            RefreshDashboard()

            MessageBox.Show("Product deleted successfully.", "Delete Complete")
        Else
            MessageBox.Show("Unable to delete selected record.", "Error")
        End If
    End Sub

    ' === REFRESH DASHBOARD ===
    Private Sub RefreshDashboard()
        Dim dash = TryCast(Me.Owner, Inventory_Dashboard_frm)
        If dash IsNot Nothing Then
            'dash.LoadDashboardFromDatabase()
            dash.RefreshLabels()
        End If
        LoadData()
    End Sub


    ' === SAVE BUTTON CLICK ===
    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles btnSave.Click
        Try
            Using Conn As New OleDbConnection(connectionString)
                Conn.Open()

                Using Cmd As New OleDbCommand(
                "INSERT INTO [ProductManagement] ([Category], [SKU], [ProductID], [Product_Name], [Unit_Cost], [Reorder_Level], [Unit_Price], [Supplier_ID], [Current_Stock]) " &
                "VALUES (?,?,?,?,?,?,?,?,?)", Conn)

                    ' Note: OleDb uses positional parameters. The order here must match the ? placeholders.
                    Cmd.Parameters.AddWithValue("@p1", ComboBox1.Text)
                    Cmd.Parameters.AddWithValue("@p2", TextBox2.Text)
                    Cmd.Parameters.AddWithValue("@p3", TextBox3.Text)
                    Cmd.Parameters.AddWithValue("@p4", TextBox4.Text)
                    Cmd.Parameters.AddWithValue("@p5", TextBox5.Text)
                    Cmd.Parameters.AddWithValue("@p6", ComboBox3.Text)
                    Cmd.Parameters.AddWithValue("@p7", TextBox7.Text)
                    Cmd.Parameters.AddWithValue("@p8", TextBox8.Text)
                    Cmd.Parameters.AddWithValue("@p9", ComboBox2.Text)

                    Cmd.ExecuteNonQuery()
                End Using
                Conn.Close()
                'LoadData()
                'Dim dash = TryCast(Me.Owner, Form1)
                'If dash IsNot Nothing Then
                '    dash.LoadTotalsFromFile()
                '    dash.RefreshLabels()
                'End If
            End Using

            MessageBox.Show("Product Saved!")
        Catch ex As Exception
            MessageBox.Show(
                $"Failed To save{Environment.NewLine}{ex}",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)
        End Try

        TextBox2.Text = Module1.GenerateSku()
        TextBox3.Text = Module1.GenerateProductID()
        TextBox8.Text = Module1.GenerateSupplierID()

        'LoadFileToDataGridView()
        'ClearForm()

        'SaveToFile()

    End Sub

    ' === DATAGRIDVIEW SELECTION ===
    Private Sub DataGridView1_SelectionChanged(sender As Object, e As EventArgs) Handles DataGridView1.SelectionChanged
        If DataGridView1.SelectedRows.Count > 0 Then
            Dim row = DataGridView1.SelectedRows(0)
            TextBox2.Text = SafeCellValue(row, "SKU")
            TextBox4.Text = SafeCellValue(row, "ProductName")
            TextBox3.Text = SafeCellValue(row, "ProductID")
            ComboBox1.Text = SafeCellValue(row, "Category")
            TextBox5.Text = SafeCellValue(row, "UnitCost")
            TextBox7.Text = SafeCellValue(row, "UnitPrice")
            ComboBox2.Text = SafeCellValue(row, "CurrentStock")
            ComboBox3.Text = SafeCellValue(row, "ReorderLevel")
            TextBox8.Text = SafeCellValue(row, "SupplierID")
        Else
            ClearFields(excludeSKU:=True)
        End If
    End Sub

    Private Function SafeCellValue(row As DataGridViewRow, colName As String) As String
        Try
            If row.DataGridView.Columns.Contains(colName) AndAlso row.Cells(colName).Value IsNot Nothing Then
                Return row.Cells(colName).Value.ToString()
            End If
        Catch
        End Try
        Return ""
    End Function

    ' === CLEAR FIELDS ===
    Private Sub ClearFields(excludeSKU As Boolean)
        If Not excludeSKU Then TextBox8.Clear()
        TextBox2.Clear()
        TextBox3.Clear()
        TextBox4.Clear()
        TextBox5.Clear()
        ' Reset comboboxes
        ComboBox1.SelectedIndex = 0
        ComboBox2.SelectedIndex = 0
        ComboBox3.SelectedIndex = 0
    End Sub

    ' === RESET BUTTON ===
    Private Sub btnReset_Click(sender As Object, e As EventArgs) Handles Button1.Click
        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is TextBox Then
                CType(ctrl, TextBox).Clear()
            End If
        Next

        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is ComboBox Then
                CType(ctrl, ComboBox).SelectedIndex = -1
            End If
        Next

        For Each ctrl As Control In Me.Controls
            If TypeOf ctrl Is DateTimePicker Then
                CType(ctrl, DateTimePicker).Value = DateTime.Now
            End If
        Next
    End Sub

    ' === FORM CLOSED ===
    Private Sub productMgtFrm_FormClosed(sender As Object, e As FormClosedEventArgs) Handles Me.FormClosed
        RefreshDashboard()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Using ofd As New OpenFileDialog()
            ofd.Title = "Select an image"
            ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp|All Files|*.*"
            ofd.CheckFileExists = True
            ofd.CheckPathExists = True

            If ofd.ShowDialog() = DialogResult.OK Then
                Try
                    ' Load the selected image
                    Dim img As Image = Image.FromFile(ofd.FileName)

                    ' Dispose previous image to avoid memory leaks
                    If PictureBox1.Image IsNot Nothing Then
                        PictureBox1.Image.Dispose()
                        PictureBox1.Image = Nothing
                    End If

                    ' Assign a copy to avoid locking the original file
                    PictureBox1.Image = New Bitmap(img)
                    PictureBox1.SizeMode = PictureBoxSizeMode.Zoom

                    ' Clean up
                    img.Dispose()
                Catch ex As Exception
                    MessageBox.Show($"Unable to load image: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
                End Try
            End If
        End Using

    End Sub

    Private Sub SaveProductImage(productName As String)
        If PictureBox1.Image Is Nothing Then Exit Sub
        Dim imageFolder As String = "C:\Temp\ProductImages"
        If Not Directory.Exists(imageFolder) Then Directory.CreateDirectory(imageFolder)

        ' Save image as PNG using product name
        Dim fileName As String = Path.Combine(imageFolder, productName.Replace(" ", "") & ".png")
        PictureBox1.Image.Save(fileName, Imaging.ImageFormat.Png)
    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs) Handles Label5.Click

    End Sub

    Private Sub PictureBox1_Click(sender As Object, e As EventArgs) Handles PictureBox1.Click

    End Sub
End Class