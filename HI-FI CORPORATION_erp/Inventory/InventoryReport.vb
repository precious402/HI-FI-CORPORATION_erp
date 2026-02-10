Imports System.IO
Public Class InventoryReport


    'Form-level variables
    Dim ReportType As String
    Dim ReportDateFrom As Date
    Dim ReportDateTo As Date
    Dim ex As Object

    Private Sub InventoryReportFrm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Setup report type combo box
        ComboBox1.Items.Clear()
        ComboBox1.Items.AddRange(New Object() {"Stock Level", "Incoming", "Outgoing"})
        If ComboBox1.Items.Count > 0 Then ComboBox1.SelectedIndex = 0

        'Default dates
        DateTimePicker1.Value = Date.Today.AddDays(-30)
        DateTimePicker2.Value = Date.Today

        'Setup DataGridView
        'SetupDataGridView()

        'Load existing inventory reports
        Dim filePath As String = "C:\Temp\InventoryReport.csv"
        If File.Exists(filePath) Then
            LoadFileToDataGridView(filePath)
        End If

        'Deactivate edit button initially
        'Button2.Enabled = False
    End Sub

    'Private Sub SetupDataGridView()
    '    dgvReport.Columns.Clear()
    '    dgvReport.Columns.Add("ReportType", "Report Type")
    '    dgvReport.Columns.Add("DateFrom", "Date From")
    '    dgvReport.Columns.Add("DateTo", "Date To")
    '    dgvReport.Columns.Add("GeneratedOn", "Generated On")
    '    dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect
    '    dgvReport.ReadOnly = True
    '    dgvReport.AllowUserToAddRows = False
    '    dgvReport.MultiSelect = False
    '    dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill
    'End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button2.Click
        'Save new report entry
        If cboReportType.Text = "" Then
            MessageBox.Show("Please select a Report Type.", "Missing Information")
            Exit Sub
        End If

        Dim directoryPath As String = "C:\Temp"
        Dim filePath As String = Path.Combine(directoryPath, "InventoryReport.csv")
        If Not Directory.Exists(directoryPath) Then Directory.CreateDirectory(directoryPath)

        Dim fileExists As Boolean = File.Exists(filePath)
        Using writer As New StreamWriter(filePath, True)
            If Not fileExists Then
                writer.WriteLine("ReportType,DateFrom,DateTo,GeneratedOn")
            End If
            Dim line As String = cboReportType.Text.Trim() & "," &
                                     DateTimePicker1.Value.ToString("yyyy-MM-dd") & "," &
                                     DateTimePicker2.Value.ToString("yyyy-MM-dd") & "," &
                                     DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
            writer.WriteLine(line)
        End Using

        MessageBox.Show("Inventory report entry saved.", "Saved")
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
        ComboBox1.SelectedIndex = 0
        DateTimePicker1.Value = Date.Today.AddDays(-30)
        DateTimePicker2.Value = Date.Today
        'Button1.Enabled = True
        'Button2.Enabled = False
    End Sub

    Private Sub dgv_SelectionChanged(sender As Object, e As EventArgs) Handles DataGridView1.SelectionChanged
        If DataGridView1.SelectedRows.Count > 0 Then
            Dim selectedRow = DataGridView1.SelectedRows(0)

            ' Safe access with null checks
            Dim reportCell = selectedRow.Cells("ReportType")
            If reportCell IsNot Nothing AndAlso reportCell.Value IsNot Nothing Then
                cboReportType.Text = reportCell.Value.ToString()
            Else
                cboReportType.Text = "" ' default if empty
            End If

            ' Similarly, handle other cells safely...
        End If
    End Sub


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button3.Click
        'Edit selected report entry
        Try
            If DataGridView1.SelectedRows.Count > 0 Then
                Dim selectedIndex As Integer = DataGridView1.SelectedRows(0).Index
                Dim filePath As String = "C:\Temp\InventoryReport.csv"
                Dim lines As List(Of String) = File.ReadAllLines(filePath).ToList()

                If selectedIndex < lines.Count - 1 Then
                    Dim updatedLine As String = cboReportType.Text.Trim() & "," &
                                                    DateTimePicker1.Value.ToString("yyyy-MM-dd") & "," &
                                                    DateTimePicker2.Value.ToString("yyyy-MM-dd") & "," &
                                                    DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
                    lines(selectedIndex + 1) = updatedLine
                    File.WriteAllLines(filePath, lines)
                    LoadFileToDataGridView(filePath)
                    MessageBox.Show("Report entry updated successfully.", "Update Complete")
                Else
                    MessageBox.Show("Could not update the entry. Please try again.", "Update Failed")
                End If
            Else
                MessageBox.Show("Please select a report to edit.", "No Selection")
            End If
        Catch ex As Exception
            MessageBox.Show("Unable to Edit: " & ex.Message, "Error")
        End Try
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

    End Sub

    Private Sub Button1_Click_1(sender As Object, e As EventArgs) Handles Button1.Click

    End Sub
End Class
