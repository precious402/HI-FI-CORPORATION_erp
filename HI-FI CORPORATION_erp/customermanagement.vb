Public Class customermanagement
    Dim Add As String
    Dim Edit As String
    Dim Delete As String


    Sub SaveToFile()
        Dim directoryPath As String = "C:\Temp\Sales"
        Dim filePath As String = System.IO.Path.Combine(directoryPath, "Customermanagement_data.text")

        'Ensure the directory exists
        If Not System.IO.Directory.Exists(directoryPath) Then
            System.IO.Directory.CreateDirectory(directoryPath)
        End If

        ' Write all relevant variables to the file
        Using writer As New System.IO.StreamWriter(filePath, False) ' False to overwrite
            writer.WriteLine("Add=" & Add)
            writer.WriteLine("EmailAddress=" & Edit)
            writer.WriteLine("LeadSource=" & Delete)




        End Using
    End Sub
    Private Sub LoadFromFile()
        If Not System.IO.File.Exists("C:Temp") Then
            Return
        End If
        Try
            For Each line As String In System.IO.File.ReadLines("C:/Temp")
                If String.IsNullOrWhiteSpace(line) Then Continue For

                Dim idx As Integer = line.IndexOf("=")
                If idx <= 0 Then Continue For

                Dim Key As String = line.Substring(0, idx).Trim()
                Dim value As String = line.Substring(idx + 1).Trim()

                Select Case Key
                    Case "Add"
                        Add = value
                    Case "Edit"
                        Edit = value
                    Case "Delete"
                        Delete = value

                End Select

            Next
        Catch ex As Exception
            MessageBox.Show("Error loading data:" & ex.Message)

        End Try
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        SaveToFile()
    End Sub
End Class