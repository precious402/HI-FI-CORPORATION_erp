Public Class reportfrm
    Dim StartDate As String
    Dim EndDate As String
    Dim SaleReport As String

    Sub SaveToFile()
        'Dim directoryPath As String = "c:\Temp"
        'Dim filePath As String = System.IO.Path.Combine(directoryPath, "SaleReport_data.txt")

        ''Ensure the directory exists
        'If Not System.IO.Directory.Exists(directoryPath) Then
        '    System.IO.Directory.CreateDirectory(directoryPath)
        'End If

        '' Write all relevant variables to the file
        'Using writer As New System.IO.StreamWriter(filePath, False) ' False to overwrite
        '    writer.WriteLine("StartDate=" & StartDate)
        '    writer.WriteLine("EndDate=" & EndDate)
        '    writer.WriteLine("SaleReport=" & SaleReport)
        'End Using
    End Sub
    Private Sub LoadFromFile()
        'If Not System.IO.File.Exists("C:\Temp\Sales") Then
        '    Return
        'End If
        'Try
        '    For Each line As String In System.IO.File.ReadLines("C:/Temp")
        '        If String.IsNullOrWhiteSpace(line) Then Continue For

        '        Dim idx As Integer = line.IndexOf("=")
        '        If idx <= 0 Then Continue For

        '        Dim Key As String = line.Substring(0, idx).Trim()
        '        Dim value As String = line.Substring(idx + 1).Trim()

        '        Select Case Key
        '            Case "StartDate"
        '                StartDate = value
        '            Case "EndDate"
        '                EndDate = value
        '            Case "SaleReport"
        '                SaleReport = value
        '        End Select

        '    Next
        'Catch ex As Exception
        '    MessageBox.Show("Error loading data:" & ex.Message)

        'End Try
    End Sub




    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        'SaveToFile()


    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
        Form1.Show()
    End Sub

    Private Sub reportfrm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        'Dim StartDate As Date
        'Dim Duedate As Date

    End Sub
End Class