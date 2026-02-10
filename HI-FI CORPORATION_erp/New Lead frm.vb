Public Class New_Lead_frm
    Dim FullName As String
    Dim FullNameprompt As String = "Enter your FullName"
    Dim EmailAddress As String
    Dim EmailAddresprompt As String = "Enter your EmailAddress"
    Dim PhoneNumber As String
    Dim phoneNumberprompt As String = " Enter your phonenumber"
    Dim LeadSource As String
    Dim LeadSourceprompt As String = "Enter your leadsource"

    Sub SaveToFile()
        Dim directoryPath As String = "C:\Temp\CRM"
        Dim filePath As String = System.IO.Path.Combine(directoryPath, "NewLead_data.text")

        'Ensure the directory exists
        If Not System.IO.Directory.Exists(directoryPath) Then
            System.IO.Directory.CreateDirectory(directoryPath)
        End If

        ' Write all relevant variables to the file
        Using writer As New System.IO.StreamWriter(filePath, False) ' False to overwrite
            writer.WriteLine("FullName=" & TextBox1.Text)
            writer.WriteLine("EmailAddress=" & TextBox2.Text)
            writer.WriteLine("PhoneNumber=" & TextBox3.Text)
            writer.WriteLine("LeadSource=" & ComboBox1.Text)



        End Using
    End Sub

    Private Sub New_Lead_frm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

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
                    Case "FullName"
                        FullName = value
                    Case "EmailAddres"
                        EmailAddress = value
                    Case "PhoneNumber"
                        PhoneNumber = value
                    Case "LeadSource"
                        LeadSource = value
                End Select

            Next
        Catch ex As Exception
            MessageBox.Show("Error loading data:" & ex.Message)

        End Try
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        SaveToFile()

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        SaveToFile()
        FullName = InputBox(FullNameprompt)
        TextBox1.Text = FullName
        EmailAddress = InputBox(EmailAddresprompt)
        TextBox2.Text = EmailAddress
        PhoneNumber = InputBox(phoneNumberprompt)
        TextBox3.Text = Text
        LeadSource = InputBox(LeadSourceprompt)
        ComboBox1.Text = LeadSource

    End Sub
End Class


