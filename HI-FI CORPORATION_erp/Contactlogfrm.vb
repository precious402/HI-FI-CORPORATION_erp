Public Class Contactlogfrm
    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Me.Close()
        Form1.Show()
    End Sub

    Dim FullName As String
    Dim IdNumber As String
    Dim ContactNo As String
    Dim Email As String

    Sub SaveToFile()
        Dim directoryPath As String = "C:\Temp\CRM"
        Dim filePath As String = System.IO.Path.Combine(directoryPath, "ContactLog_data.text")

        'Ensure the directory exists
        If Not System.IO.Directory.Exists(directoryPath) Then
            System.IO.Directory.CreateDirectory(directoryPath)
        End If

        ' Write all relevant variables to the file
        Using writer As New System.IO.StreamWriter(filePath, False) ' False to overwrite
            writer.WriteLine("FullName=" & FullName)
            writer.WriteLine("IdNumber=" & IdNumber)
            writer.WriteLine("ContactNo=" & ContactNo)
            writer.WriteLine("Email=" & Email)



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
                    Case "FullName"
                        FullName = value
                    Case "IdNumber"
                        IdNumber = value
                    Case "ContactNo"
                        ContactNo = value
                    Case "Email"
                        Email = value
                End Select

            Next
        Catch ex As Exception
            MessageBox.Show("Error loading data:" & ex.Message)

        End Try
    End Sub


    Private Sub Contactlogfrm_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button4.Click
        SaveToFile()

        If TextBox1.Text = "" Then
            MessageBox.Show("Please Enter Your Full Name")
        Else
            If TextBox2.Text = "" Then
                MessageBox.Show("Please Enter Your IDnumber")
            Else
                If TextBox3.Text = "" Then
                    MessageBox.Show("Please Enter Your ContactNo")
                Else
                    If TextBox4.Text = "" Then
                        MessageBox.Show("Please Enter A Email")
                    End If
                End If
            End If
        End If

        ' Show success message
        MessageBox.Show("✅ New Lead Added!" & vbCrLf &
                "Full Name: " & FullName & vbCrLf &
                "Email: " & IdNumber & vbCrLf &
                "Phone Number: " & ContactNo & vbCrLf &
                "Lead Source: " & Email,
                "Lead Saved", MessageBoxButtons.OK, MessageBoxIcon.Information)
    End Sub


    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

    End Sub
End Class