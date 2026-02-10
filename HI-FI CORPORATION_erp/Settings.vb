Public Class Settings
    Private Sub Settings_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadCompanyInfo()
    End Sub



    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles Button3.Click

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Using conn As New OleDb.OleDbConnection(connectionString)
            conn.Open()

            'Clear old settings (ONLY ONE ROW allowed)
            Dim clearCmd As New OleDb.OleDbCommand("Delete FROM Setting", conn)
            clearCmd.ExecuteNonQuery()

            'Insert new settings
            Dim cmd As New OleDb.OleDbCommand("INSERT INTO [Setting] ([CompanyName], [Address], [Website], [Email], [LogoPath])" & "Values(?,?,?,?,?)", conn)

            cmd.Parameters.AddWithValue("?", TextBox1.Text)
            cmd.Parameters.AddWithValue("?", TextBox2.Text)
            cmd.Parameters.AddWithValue("?", TextBox3.Text)
            cmd.Parameters.AddWithValue("?", TextBox4.Text)
            cmd.Parameters.AddWithValue("?", TextBox5.Text)

            cmd.ExecuteNonQuery()
        End Using
        MessageBox.Show("Company details saved successfully")
    End Sub
    Private Sub LoadCompanyInfo()
        Using conn As New OleDb.OleDbConnection(connectionString)
            conn.Open()

            Dim cmd As New OleDb.OleDbCommand("SELECT TOP 1 * FROM Setting", conn)
            Using dr As OleDb.OleDbDataReader = cmd.ExecuteReader()
                If dr.Read() Then
                    TextBox1.Text = dr("CompanyName").ToString()
                    TextBox2.Text = dr("Address").ToString()
                    TextBox3.Text = dr("Website").ToString()
                    TextBox4.Text = dr("Email").ToString()
                    TextBox5.Text = dr("LogoPath").ToString()

                    Dim LogoPath As String = dr("LogoPath").ToString()
                    If IO.File.Exists(LogoPath) Then
                        PictureBox1.Image = Image.FromFile(LogoPath)

                    End If
                End If
            End Using
        End Using
    End Sub
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Using ofd As New OpenFileDialog
            ofd.Filter = "Image Files| *.png;.jpg;.jpeg"
            If ofd.ShowDialog = DialogResult.OK Then
                TextBox5.Text = ofd.FileName
                PictureBox1.Image = Image.FromFile(ofd.FileName)
            End If
        End Using
    End Sub

    Private Sub TabPage1_Click(sender As Object, e As EventArgs) Handles TabPage1.Click

    End Sub
End Class