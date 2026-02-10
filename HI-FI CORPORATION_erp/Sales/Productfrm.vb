Public Class Productfrm
    Dim AddProduct As String
    Dim EditProduct As String
    Dim DeleteProduct As String

    Sub SaveToFile()
        Dim directoryPath As String = "c:\Temp\Sales"
        Dim filePath As String = System.IO.Path.Combine(directoryPath, "ProductManagement_data.txt")

        'Ensure the directory exists
        If Not System.IO.Directory.Exists(directoryPath) Then
            System.IO.Directory.CreateDirectory(directoryPath)
        End If

        ' Write all relevant variables to the file
        Using writer As New System.IO.StreamWriter(filePath, False) ' False to overwrite
            writer.WriteLine("AddProduct=" & AddProduct)
            writer.WriteLine("EditProduct=" & EditProduct)
            writer.WriteLine("DeleteProduct=" & DeleteProduct)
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
                    Case "AddProduct"
                        AddProduct = value
                    Case "EditProduct"
                        EditProduct = value
                    Case "DeleteProduct"
                        DeleteProduct = value

                End Select

            Next
        Catch ex As Exception
            MessageBox.Show("Error loading data:" & ex.Message)

        End Try
    End Sub


    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        SaveToFile()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Me.Close()
        Form1.Show()
    End Sub

    Private Sub Productfrm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub DataGridView1_CellContentClick(sender As Object, e As DataGridViewCellEventArgs) Handles DataGridView1.CellContentClick

    End Sub
End Class