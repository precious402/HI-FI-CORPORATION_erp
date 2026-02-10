Imports System.IO
Public Class StockAdjust

    'Form-level variables
    Dim Product As String
    Dim OldStock As Integer
    Dim NewStock As Integer
    Dim Reason As String

    Private Sub StockAdjustmentFrm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Load products into ComboBox
        ReloadProductsCombo()

        'Setup DataGridView
        'SetupDataGridView()

        'Load existing stock adjustments
        Dim filePath As String = "C:\Temp\StockAdjustments.csv"
        If File.Exists(filePath) Then
            LoadFileToDataGridView(filePath)
        End If

        'Deactivate edit button initially
        Button1.Enabled = False
    End Sub

    Private Sub ReloadProductsCombo()
        Dim directoryPath As String = "C:\Temp"
        Dim filePath As String = Path.Combine(directoryPath, "products.txt")
        ComboBox1.Items.Clear()

        If File.Exists(filePath) Then
            Dim lines = File.ReadAllLines(filePath)
            For Each line In lines
                Dim name As String = line.Trim()
                If name <> "" Then ComboBox1.Items.Add(name)
            Next
        End If

        If ComboBox1.Items.Count > 0 AndAlso ComboBox1.SelectedIndex = -1 Then
            ComboBox1.SelectedIndex = 0
        End If
    End Sub

    'Private Sub SetupDataGridView()
    '    DataGridView1.Columns.Clear()
    '    DataGridView1.Columns.Add("Product", "Product")
    '    DataGridView1.Columns.Add("OldStock", "Old Stock")
    '    DataGridView1.Columns.Add("NewStock", "New Stock")
    '    DataGridView1.Columns.Add("Reason", "Reason")
    '    DataGridView1.Columns.Add("AdjustedOn", "Adjusted On")
    '    DataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect
    '    DataGridView1.ReadOnly = True
    '    DataGridView1.AllowUserToAddRows = False
    '    DataGridView1.MultiSelect = False
    '    DataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    'End Sub

    Private Sub btnApply_Click(sender As Object, e As EventArgs) Handles Button3.Click
        'Validate input
        If ComboBox1.Text = "" Or TextBox1.Text = "" Or ComboBox2.Text = "" Or TextBox2.Text = "" Then
            MessageBox.Show("Please fill all fields.", "Missing Information")
            Exit Sub
        End If

        Dim oldVal, newVal As Integer
        If Not Integer.TryParse(TextBox1.Text, oldVal) Or Not Integer.TryParse(ComboBox2.Text, newVal) Then
            MessageBox.Show("Old Stock and New Stock must be numbers.", "Invalid Input")
            Exit Sub
        End If

        'Save to CSV
        Dim directoryPath As String = "C:\Temp"
        Dim filePath As String = Path.Combine(directoryPath, "StockAdjustments.csv")
        If Not Directory.Exists(directoryPath) Then Directory.CreateDirectory(directoryPath)

        Dim fileExists As Boolean = File.Exists(filePath)
        Using writer As New StreamWriter(filePath, True)
            If Not fileExists Then
                writer.WriteLine("Product,OldStock,NewStock,Reason,AdjustedOn")
            End If
            Dim line As String = ComboBox1.Text.Trim() & "," &
                                 oldVal & "," &
                                 newVal & "," &
                                 TextBox2.Text.Trim() & "," &
                                 DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            writer.WriteLine(line)
        End Using

        MessageBox.Show("Stock adjustment saved.", "Saved")
        LoadFileToDataGridView(filePath)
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
        'ComboBox1.SelectedIndex = 0
        'TextBox1.Clear()
        ''ComboBox2.Clear()
        'TextBox2.Clear()
        Button1.Enabled = True
        Button1.Enabled = False
    End Sub

    Private Sub DataGridView1_SelectionChanged(sender As Object, e As EventArgs) Handles DataGridView1.SelectionChanged
        If DataGridView1.SelectedRows.Count > 0 Then
            Dim selectedRow As DataGridViewRow = DataGridView1.SelectedRows(0)

            If selectedRow.Cells("Product") IsNot Nothing AndAlso selectedRow.Cells("Product").Value IsNot Nothing Then
                ComboBox1.Text = selectedRow.Cells("Product").Value.ToString()
            Else
                ComboBox1.Text = ""
            End If

            If selectedRow.Cells("OldStock") IsNot Nothing AndAlso selectedRow.Cells("OldStock").Value IsNot Nothing Then
                TextBox2.Text = selectedRow.Cells("OldStock").Value.ToString()
            Else
                TextBox2.Text = ""
            End If

            If selectedRow.Cells("NewStock") IsNot Nothing AndAlso selectedRow.Cells("NewStock").Value IsNot Nothing Then
                ComboBox2.Text = selectedRow.Cells("NewStock").Value.ToString()
            Else
                ComboBox2.Text = ""
            End If

            If selectedRow.Cells("Reason") IsNot Nothing AndAlso selectedRow.Cells("Reason").Value IsNot Nothing Then
                TextBox2.Text = selectedRow.Cells("Reason").Value.ToString()
            Else
                TextBox2.Text = ""
            End If

            Button1.Enabled = True
            Button1.Enabled = False
        End If
    End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'Edit selected stock adjustment
        Try
            If DataGridView1.SelectedRows.Count > 0 Then
                Dim selectedIndex As Integer = DataGridView1.SelectedRows(0).Index
                Dim filePath As String = "C:\Temp\StockAdjustments.csv"
                Dim lines As List(Of String) = File.ReadAllLines(filePath).ToList()

                If selectedIndex < lines.Count - 1 Then
                    Dim updatedLine As String = ComboBox1.Text.Trim() & "," &
                                                TextBox1.Text.Trim() & "," &
                                                ComboBox2.Text.Trim() & "," &
                                                TextBox2.Text.Trim() & "," &
                                                DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                    lines(selectedIndex + 1) = updatedLine
                    File.WriteAllLines(filePath, lines)
                    LoadFileToDataGridView(filePath)
                    MessageBox.Show("Stock adjustment updated successfully.", "Update Complete")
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

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

    End Sub
End Class



