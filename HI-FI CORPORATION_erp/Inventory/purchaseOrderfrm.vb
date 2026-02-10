Imports System.IO
Public Class purchaseOrderfrm

    Dim Supplier As String
    Dim OrderDate As Date
    Dim ExpectedDate As Date
    Dim Status As String
    Dim ex As Object

    '--- Reload suppliers into ComboBox ---
    Public Sub ReloadSuppliersCombo()
        Dim directoryPath As String = "C:\Temp"
        Dim filePath As String = Path.Combine(directoryPath, "suppliers.txt")
        ComboBox1.Items.Clear()

        If File.Exists(filePath) Then
            Dim lines = File.ReadAllLines(filePath)
            For Each line In lines
                Dim name As String = line.Trim()
                If name <> "" Then
                    ComboBox1.Items.Add(name)
                End If
            Next
        End If

        If ComboBox1.Items.Count > 0 AndAlso ComboBox1.SelectedIndex = -1 Then
            ComboBox1.SelectedIndex = 0
        End If
    End Sub

    Private Sub Form1_Load(sender As System.Object, e As System.EventArgs) Handles MyBase.Load
        'Load suppliers
        ReloadSuppliersCombo()

        'Default dates
        DateTimePicker1.Value = Date.Today
        DateTimePicker2.Value = Date.Today.AddDays(7) 'default expected date

        'Deactivate edit button initially
        'Button1.Enabled = False

        'Setup DataGridView
        'SetupDataGridView()

        'Load existing purchase orders
        Dim filePath As String = "C:\Temp\PurchaseOrders.csv"
        If File.Exists(filePath) Then
            LoadFileToDataGridView(filePath)
        End If
    End Sub

    'Private Sub SetupDataGridView()
    '    DataGridView1.Columns.Clear()
    '    DataGridView1.Columns.Add("Supplier", "Supplier")
    '    DataGridView1.Columns.Add("OrderDate", "Order Date")
    '    DataGridView1.Columns.Add("ExpectedDate", "Expected Date")
    '    DataGridView1.Columns.Add("Status", "Status")
    '    DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect
    '    DataGridView1.ReadOnly = True
    '    DataGridView1.AllowUserToAddRows = False
    '    DataGridView1.MultiSelect = False
    '    DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    'End Sub

    Private Sub btnAddLine_Click(sender As Object, e As EventArgs) Handles Button2.Click
        'Validate input
        If ComboBox1.Text = "" Or TextBox1.Text = "" Then
            MessageBox.Show("Please fill in Supplier and Status", "Missing Information")
            Exit Sub
        End If

        Dim directoryPath As String = "C:\Temp"
        Dim filePath As String = Path.Combine(directoryPath, "PurchaseOrders.csv")
        If Not Directory.Exists(directoryPath) Then Directory.CreateDirectory(directoryPath)

        Dim fileExists As Boolean = File.Exists(filePath)
        Using writer As New StreamWriter(filePath, True)
            If Not fileExists Then
                writer.WriteLine("Supplier,OrderDate,ExpectedDate,Status")
            End If
            Dim line As String = ComboBox1.Text.Trim() & "," &
                                 DateTimePicker1.Value.ToString("yyyy-MM-dd") & "," &
                                 DateTimePicker2.Value.ToString("yyyy-MM-dd") & "," &
                                 TextBox1.Text.Trim()
            writer.WriteLine(line)
        End Using

        MessageBox.Show("Purchase Order Saved.", "Saved")
        LoadFileToDataGridView(filePath)

        'Reset form
        ClearForm()
    End Sub

    Private Sub LoadFileToDataGridView(filePath As String)
        Dim dt As New DataTable()
        Dim lines() As String = File.ReadAllLines(filePath)

        If lines.Length > 0 Then
            Dim headers() As String = lines(0).Split(","c)
            For Each header As String In headers
                dt.Columns.Add(header)
            Next

            For i As Integer = 1 To lines.Length - 1
                Dim data() As String = lines(i).Split(","c)
                If data.Length > dt.Columns.Count Then ReDim Preserve data(dt.Columns.Count - 1)
                If data.Length < dt.Columns.Count Then Array.Resize(data, dt.Columns.Count)
                dt.Rows.Add(data)
            Next
        End If

        DataGridView1.DataSource = dt
    End Sub

    Private Sub ClearForm()
        ComboBox1.SelectedIndex = -1
        TextBox1.Clear()
        DateTimePicker1.Value = Date.Today
        DateTimePicker2.Value = Date.Today.AddDays(7)
        'btnAddLine.Enabled = True
        'Button1.Enabled = False
    End Sub

    Private Sub DataGridView1_SelectionChanged(sender As Object, e As EventArgs) Handles DataGridView1.SelectionChanged
        If DataGridView1.SelectedRows.Count > 0 Then
            Dim selectedRow = DataGridView1.SelectedRows(0)

            ' Use column index instead of name for safety
            Try
                ComboBox1.Text = If(selectedRow.Cells(0).Value IsNot Nothing, selectedRow.Cells(0).Value.ToString(), "")
                DateTimePicker1.Value = If(selectedRow.Cells(1).Value IsNot Nothing, DateTime.Parse(selectedRow.Cells(1).Value.ToString()), Date.Today)
                DateTimePicker2.Value = If(selectedRow.Cells(2).Value IsNot Nothing, DateTime.Parse(selectedRow.Cells(2).Value.ToString()), Date.Today.AddDays(7))
                TextBox1.Text = If(selectedRow.Cells(3).Value IsNot Nothing, selectedRow.Cells(3).Value.ToString(), "")
            Catch ex As Exception
                MessageBox.Show("Error loading selection: " & ex.Message)
            End Try

            'Button1.Enabled = True
            'btnAddLine.Enabled = False
        End If
    End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Try
            If DataGridView1.SelectedRows.Count > 0 Then
                Dim selectedIndex As Integer = DataGridView1.SelectedRows(0).Index
                Dim filePath As String = "C:\Temp\PurchaseOrders.csv"
                Dim lines As List(Of String) = File.ReadAllLines(filePath).ToList()

                If selectedIndex < lines.Count - 1 Then
                    Dim updatedLine As String = ComboBox1.Text.Trim() & "," &
                                                DateTimePicker1.Value.ToString("yyyy-MM-dd") & "," &
                                                DateTimePicker2.Value.ToString("yyyy-MM-dd") & "," &
                                                TextBox1.Text.Trim()
                    lines(selectedIndex + 1) = updatedLine
                    File.WriteAllLines(filePath, lines)
                    LoadFileToDataGridView(filePath)
                    MessageBox.Show("Record updated successfully.", "Update Complete")
                Else
                    MessageBox.Show("Could not update the record. Please try again.", "Update Failed")
                End If
            Else
                MessageBox.Show("Please select a record to edit.", "No Selection")
            End If
        Catch ex As Exception
            MessageBox.Show("Unable to Edit: " & ex.Message, "Error")
        End Try
    End Sub

End Class

