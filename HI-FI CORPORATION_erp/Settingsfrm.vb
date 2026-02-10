Public Class Settingsfrm
    Dim Theme As String
    Dim EnableNotification
    Sub SaveToFile()
        Dim directoryPath As String = "C:\Temp\CRM"
        Dim filePath As String = System.IO.Path.Combine(directoryPath, "Settings_data.text")

        'Ensure the directory exists
        If Not System.IO.Directory.Exists(directoryPath) Then
            System.IO.Directory.CreateDirectory(directoryPath)
        End If

        ' Write all relevant variables to the file
        Using writer As New System.IO.StreamWriter(filePath, False) ' False to overwrite
            writer.WriteLine("Theme=" & Theme)
            writer.WriteLine("EnableNotification=" & EnableNotification)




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
                    Case "Theme"
                        Theme = value
                    Case "EnableNotification"
                        EnableNotification = value

                End Select

            Next
        Catch ex As Exception
            MessageBox.Show("Error loading data:" & ex.Message)

        End Try
    End Sub
    Private Sub Settingsfrm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
        Form1.Show()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'SaveToFile()
    End Sub
End Class