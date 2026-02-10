Imports System.IO

Public Class StockMovementsFrm

        'Form-level variables
        Dim filePath As String = "C:\Temp\StockMovements.csv"

        Private Sub StockMovementsFrm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            'Ensure folder exists
            If Not Directory.Exists("C:\Temp") Then Directory.CreateDirectory("C:\Temp")

            'Setup dropdowns and grid
            SetupComboBoxes()
            SetupDataGridView()

            'Load existing data if file exists
            If File.Exists(filePath) Then
                LoadFileToDataGridView(filePath)
            End If

            'Deactivate edit button initially
            'Button1.Enabled = False
        End Sub

        Private Sub SetupComboBoxes()
        ''ComboBox1 → Warehouse
        'ComboBox1.Items.Clear()
        'ComboBox1.Items.AddRange({"Main Warehouse", "Secondary Storage", "Outlet"})
        'ComboBox1.SelectedIndex = 0

        ''ComboBox2 → Supplier/Customer
        'ComboBox2.Items.Clear()
        'ComboBox2.Items.AddRange({"Supplier A", "Supplier B", "Customer X"})
        'ComboBox2.SelectedIndex = 0

        ''cmbProduct
        'cmbProduct.Items.Clear()
        'cmbProduct.Items.AddRange({"Product A", "Product B", "Product C"})
        'cmbProduct.SelectedIndex = 0

        ''cmbMovementType
        'cmbMovementType.Items.Clear()
        'cmbMovementType.Items.AddRange({"Incoming", "Outgoing", "Adjustment"})
        'cmbMovementType.SelectedIndex = 0
    End Sub

        Private Sub SetupDataGridView()
            DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect
            DataGridView1.ReadOnly = True
            DataGridView1.AllowUserToAddRows = False
            DataGridView1.MultiSelect = False
            DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
            DataGridView1.DataSource = Nothing
        End Sub

    Private Sub btnAddMovement_Click(sender As Object, e As EventArgs) Handles Button3.Click
        'Validate input
        If txtQuantity.Text.Trim() = "" Or txtUnitCost.Text.Trim() = "" Or cmbProduct.Text.Trim() = "" Or cmbMovementType.Text.Trim() = "" Then
            MessageBox.Show("Please fill all required fields.", "Missing Information")
            Exit Sub
        End If

        Dim qty, cost As Decimal
        If Not Decimal.TryParse(txtQuantity.Text, qty) Or Not Decimal.TryParse(txtUnitCost.Text, cost) Then
            MessageBox.Show("Quantity and Unit Cost must be valid numbers.", "Invalid Input")
            Exit Sub
        End If

        'Write to file
        Dim fileExists As Boolean = File.Exists(filePath)
        Using writer As New StreamWriter(filePath, True)
            If Not fileExists Then
                writer.WriteLine("Warehouse,DateFrom,DateTo,Partner,Product,MovementType,Quantity,UnitCost,RelatedDocuments,Notes,RecordedOn")
            End If

            Dim line As String = String.Join(",", {
                    ComboBox1.Text.Trim(),
                    DateTimePicker1.Value.ToString("yyyy-MM-dd"),
                    DateTimePicker2.Value.ToString("yyyy-MM-dd"),
                    cmbProduct.Text.Trim(),
                    cmbMovementType.Text.Trim(),
                    qty,
                    cost,
                    txtRelatedDocument.Text.Trim().Replace(",", " "),
                    txtNotes.Text.Trim().Replace(",", " "),
                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                })

            writer.WriteLine(line)
        End Using

        MessageBox.Show("Stock movement recorded successfully.", "Saved")
        LoadFileToDataGridView(filePath)
        ClearForm()
    End Sub

    Private Sub LoadFileToDataGridView(filePath As String)
            Dim dt As New DataTable()
            DataGridView1.DataSource = Nothing

            If Not File.Exists(filePath) Then Exit Sub

            Dim lines() As String = File.ReadAllLines(filePath)
            If lines.Length = 0 Then Exit Sub

            'Headers
            Dim headers() As String = lines(0).Split(","c)
            For Each header As String In headers
                dt.Columns.Add(header.Trim())
            Next

            'Data rows
            For i As Integer = 1 To lines.Length - 1
                Dim data() As String = lines(i).Split(","c)
                If data.Length < dt.Columns.Count Then
                    Array.Resize(data, dt.Columns.Count)
                End If
                For j As Integer = 0 To data.Length - 1
                'data(j) = data(j).Trim()
            Next
                dt.Rows.Add(data)
            Next

            DataGridView1.DataSource = dt
        End Sub

        Private Function GetCellTextSafe(row As DataGridViewRow, colName As String) As String
            Try
                If row Is Nothing Then Return String.Empty
                If row.DataGridView.Columns.Contains(colName) Then
                    Dim val = row.Cells(colName).Value
                    If val Is Nothing OrElse IsDBNull(val) Then Return String.Empty
                    Return val.ToString().Trim()
                Else
                    For Each c As DataGridViewColumn In row.DataGridView.Columns
                        If String.Equals(c.Name.Trim(), colName.Trim(), StringComparison.OrdinalIgnoreCase) OrElse
                           String.Equals(c.HeaderText.Trim(), colName.Trim(), StringComparison.OrdinalIgnoreCase) Then
                            Dim v = row.Cells(c.Index).Value
                            If v Is Nothing OrElse IsDBNull(v) Then Return String.Empty
                            Return v.ToString().Trim()
                        End If
                    Next
                End If
            Catch ex As Exception
                Return String.Empty
            End Try
            Return String.Empty
        End Function

        Private Sub DataGridView1_SelectionChanged(sender As Object, e As EventArgs) Handles DataGridView1.SelectionChanged
            If DataGridView1.SelectedRows.Count = 0 Then
                'Button1.Enabled = False
                'btnAddMovement.Enabled = True
                Return
            End If

            Dim row = DataGridView1.SelectedRows(0)
            ComboBox1.Text = GetCellTextSafe(row, "Warehouse")

            Dim fromText As String = GetCellTextSafe(row, "DateFrom")
            Dim toText As String = GetCellTextSafe(row, "DateTo")
            Dim dtVal As Date
            DateTimePicker1.Value = If(Date.TryParse(fromText, dtVal), dtVal, Date.Today)
            DateTimePicker2.Value = If(Date.TryParse(toText, dtVal), dtVal, Date.Today)

        'ComboBox2.Text = GetCellTextSafe(row, "Partner")
        cmbProduct.Text = GetCellTextSafe(row, "Product")
            cmbMovementType.Text = GetCellTextSafe(row, "MovementType")
            txtQuantity.Text = GetCellTextSafe(row, "Quantity")
            txtUnitCost.Text = GetCellTextSafe(row, "UnitCost")
        txtRelatedDocument.Text = GetCellTextSafe(row, "RelatedDocument")
        txtNotes.Text = GetCellTextSafe(row, "Notes")

            'Button1.Enabled = True
            'btnAddMovement.Enabled = False
        End Sub

        Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
            'Edit selected record
            Try
                If DataGridView1.SelectedRows.Count = 0 Then
                    MessageBox.Show("Please select a record to edit.", "No Selection")
                    Exit Sub
                End If

                Dim selectedIndex As Integer = DataGridView1.SelectedRows(0).Index
                Dim lines As List(Of String) = File.ReadAllLines(filePath).ToList()

                If selectedIndex >= lines.Count - 1 Then
                    MessageBox.Show("Record not found.", "Error")
                    Exit Sub
                End If

            Dim updatedLine As String = String.Join(",", {
                    ComboBox1.Text.Trim(),
                    DateTimePicker1.Value.ToString("yyyy-MM-dd"),
                    DateTimePicker2.Value.ToString("yyyy-MM-dd"),
                    txtUnitCost.Text.Trim(),
            cmbProduct.Text.Trim(),
                    cmbMovementType.Text.Trim(),
                    txtQuantity.Text.Trim(),
                    txtUnitCost.Text.Trim(),
                    txtRelatedDocument.Text.Trim().Replace(",", " "),
            txtNotes.Text.Trim().Replace(",", " "),
            DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                })

            lines(selectedIndex + 1) = updatedLine
                File.WriteAllLines(filePath, lines)

                LoadFileToDataGridView(filePath)
                MessageBox.Show("Stock movement updated successfully.", "Update Complete")
                ClearForm()
            Catch ex As Exception
                MessageBox.Show("Error editing record: " & ex.Message, "Error")
            End Try
        End Sub

        Private Sub ClearForm()
            txtQuantity.Clear()
            txtUnitCost.Clear()
        txtRelatedDocument.Clear()
        txtNotes.Clear()
            'btnAddMovement.Enabled = True
            'Button1.Enabled = False
        End Sub

    End Class


