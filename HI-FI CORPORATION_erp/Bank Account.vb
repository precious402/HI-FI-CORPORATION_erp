
Imports System.Data.OleDb
Public Class Bank_Account

    ' Connection String - Adjust the DataSource to your serve name
    Dim conn As String = "Data Source = Your_Serve;Initial Catalog=Vhuyohanga;Integrated Security=True"
    Private Sub Bank_Account_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        ComboBox1.Items.Add("Capitec")
        ComboBox1.Items.Add("FNB")
        ComboBox1.Items.Add("Standard Bank")
        LoadData()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        ' Validate Input
        If String.IsNullOrWhiteSpace(TextBox1.Text) Or String.IsNullOrWhiteSpace(TextBox3.Text) Then
            MessageBox.Show("Please fill in the required field (ID and Account Number).", "Validate Error")
            Return
        End If



        Try
            Using Conn As New OleDbConnection(connectionString)
                Conn.Open()

                Using Cmd As New OleDbCommand(
                "INSERT INTO [Bank_Account] ([Account_ID], [Account_Name], [Account_Number], [Currency], [Opening_Balance], [Closing_Balance], [IsActive]) " &
                "VALUES (?,?,?,?,?,?,?)", Conn)

                    ' Note: OleDb uses positional parameters. The order here must match the ? placeholders.
                    Cmd.Parameters.AddWithValue("@p1", TextBox1.Text)
                    Cmd.Parameters.AddWithValue("@p2", ComboBox1.Text)
                    Cmd.Parameters.AddWithValue("@p3", TextBox3.Text)
                    Cmd.Parameters.AddWithValue("@p4", TextBox4.Text)
                    Cmd.Parameters.AddWithValue("@p5", TextBox5.Text)
                    Cmd.Parameters.AddWithValue("@p6", TextBox6.Text)
                    Cmd.Parameters.AddWithValue("@p7", TextBox7)

                    Cmd.ExecuteNonQuery()
                End Using
                Conn.Close()
                LoadData()
                Dim dash = TryCast(Me.Owner, Form1)
                If dash IsNot Nothing Then
                    dash.LoadTotalsFromFile()
                    dash.RefreshLabels()
                End If
            End Using

            MessageBox.Show("Bank_Account Saved!")
        Catch ex As Exception
            MessageBox.Show(
                $"Failed To save{Environment.NewLine}{ex}",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)
        End Try

    End Sub


    Private Sub LoadData()
        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                Dim sql As String = "Select * FROM[Bank_Account]"
                Dim adapter As New OleDbDataAdapter(sql, conn)
                Dim table As New DataTable
                adapter.Fill(table)
                DataGridView1.DataSource = table
            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to load data: " & ex.Message)
        End Try
    End Sub
End Class