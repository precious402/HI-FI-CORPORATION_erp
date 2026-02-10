Public Class Customer_Management
    Dim Add As String
    Dim Edit As String
    Dim Delete As String

    Sub SaveToFile()
        Dim directoryPath As String = "c:\Temp"
        Dim filePath As String = System.IO.Path.Combine(directoryPath, "CreateInvoice_data.txt")

        'Ensure the directory exists
        If Not System.IO.Directory.Exists(directoryPath) Then
            System.IO.Directory.CreateDirectory(directoryPath)
        End If

        ' Write all relevant variables to the file
        Using writer As New System.IO.StreamWriter(filePath, False) ' False to overwrite
            writer.WriteLine("Add=" & Add)
            writer.WriteLine("Edit=" & Edit)
            writer.WriteLine("Delete=" & Delete)

        End Using
    End Sub
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        SaveToFile()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Me.Close()
        Form1.Show()
    End Sub

    Private Sub Customer_Management_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim AddCustomer As Customer_Management
        Dim EditCustomer As Customer_Management
        Dim DeleteCustomer As Customer_Management
    End Sub
End Class