Imports System.IO
Public Class supplierMgtfrm


    ' Load supplier data from file into DataGridView
    Private Sub LoadFileToDataGridView(filePath As String)
            Dim dt As New DataTable()

            ' Check if file exists
            If Not File.Exists(filePath) Then
                DataGridView1.DataSource = dt
                Return
            End If

            Dim lines() As String = File.ReadAllLines(filePath)

            If lines.Length > 0 Then
                Dim headers() As String = lines(0).Split(","c)
                For Each header As String In headers
                    dt.Columns.Add(header)
                Next

                For i As Integer = 1 To lines.Length - 1
                    Dim data() As String = lines(i).Split(","c)
                    If data.Length < dt.Columns.Count Then
                        Array.Resize(data, dt.Columns.Count)
                    End If
                    ' Replace any Nothing with empty string
                    For j As Integer = 0 To data.Length - 1
                        If data(j) Is Nothing Then data(j) = ""
                    Next
                    dt.Rows.Add(data)
                Next
            End If

            DataGridView1.DataSource = dt
        End Sub

        Private Sub SaveToFile()
            Try
            ' Validate inputs
            If TextBox5.Text.Trim() = "" Or TextBox3.Text.Trim() = "" Or
                   TextBox2.Text.Trim() = "" Or TextBox1.Text.Trim() = "" Then
                MessageBox.Show("Please fill in all supplier details.", "Missing Information")
                Exit Sub
            End If

            ' File setup
            Dim directoryPath As String = "C:\Temp"
                Dim filePath As String = Path.Combine(directoryPath, "Supplier_Details.csv")
                If Not Directory.Exists(directoryPath) Then
                    Directory.CreateDirectory(directoryPath)
                End If

                Dim fileExists As Boolean = File.Exists(filePath)

                Using writer As New StreamWriter(filePath, True)
                    If Not fileExists Then
                        writer.WriteLine("SupplierName,ContactPerson,Phone,Email,Address")
                    End If

                Dim line As String = TextBox5.Text.Trim() & "," &
                                         TextBox3.Text.Trim() & "," &
                TextBox2.Text.Trim() & "," &
                                         TextBox1.Text.Trim()
                writer.WriteLine(line)
                End Using

                MessageBox.Show("Supplier Saved Successfully!", "Saved")
                LoadFileToDataGridView(filePath)
            Catch ex As Exception
                MessageBox.Show("Error Saving Supplier: " & ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)
            Finally
                ClearForm()
            End Try
        End Sub

        Private Sub ClearForm()
        TextBox5.Clear()
        TextBox3.Clear()
        'txtPhone.Clear()
        TextBox2.Clear()
        TextBox1.Clear()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button5.Click
        SaveToFile()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
            If DataGridView1.SelectedRows.Count = 0 Then
                MessageBox.Show("Please select a supplier to edit.", "No Selection")
                Return
            End If

        ' Validate inputs
        If TextBox5.Text.Trim() = "" Or TextBox3.Text.Trim() = "" Or
            TextBox2.Text.Trim() = "" Or TextBox1.Text.Trim() = "" Then
            MessageBox.Show("Please fill in all supplier details.", "Missing Information")
            Exit Sub
        End If

        Dim selectedIndex As Integer = DataGridView1.SelectedRows(0).Index
            Dim filePath As String = "C:\Temp\Supplier_Details.csv"
            Dim lines As List(Of String) = File.ReadAllLines(filePath).ToList()

            If selectedIndex < lines.Count - 1 Then
            Dim updatedLine As String = TextBox5.Text.Trim() & "," &
                                            TextBox3.Text.Trim() & "," &
                                            TextBox2.Text.Trim() & "," &
                                            TextBox1.Text.Trim()

            lines(selectedIndex + 1) = updatedLine
                File.WriteAllLines(filePath, lines)
                LoadFileToDataGridView(filePath)
                MessageBox.Show("Supplier updated successfully.", "Update Complete")

                ' Keep row selected after update
                DataGridView1.ClearSelection()
                DataGridView1.Rows(selectedIndex).Selected = True
            Else
                MessageBox.Show("Unable to update record. Please try again.", "Update Failed")
            End If

            ClearForm()
        End Sub

        Private Sub DataGridView1_SelectionChanged(sender As Object, e As EventArgs) Handles DataGridView1.SelectionChanged
            Try
                If DataGridView1.SelectedRows.Count > 0 Then
                    Dim selectedRow = DataGridView1.SelectedRows(0)

                TextBox5.Text = If(selectedRow.Cells(0).Value Is Nothing, "", selectedRow.Cells(0).Value.ToString())
                TextBox3.Text = If(selectedRow.Cells(1).Value Is Nothing, "", selectedRow.Cells(1).Value.ToString())
                'txtPhone.Text = If(selectedRow.Cells(2).Value Is Nothing, "", selectedRow.Cells(2).Value.ToString())
                TextBox2.Text = If(selectedRow.Cells(3).Value Is Nothing, "", selectedRow.Cells(3).Value.ToString())
                TextBox1.Text = If(selectedRow.Cells(4).Value Is Nothing, "", selectedRow.Cells(4).Value.ToString())
            End If
            Catch ex As Exception
                ' Optional: comment out in production
                MessageBox.Show("Error selecting supplier: " & ex.Message)
            End Try
        End Sub

    End Class



