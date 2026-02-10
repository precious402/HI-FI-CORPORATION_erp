Imports System.Data.OleDb
Public Class BankAccount
    Private Sub BankAccount_Load(sender As Object, e As EventArgs) Handles MyBase.Load


    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'Validation
        'If TextBox2.Text = "" Or TextBox3.Text Then
        '    MessageBox.Show("Please fill all required fields", "Validation", MessageBoxButtons.OK, MessageBoxIcon.Warning)
        'End If

        Try
            Using Conn As New OleDbConnection(connectionString)
                Conn.Open()

                Using Cmd As New OleDbCommand(
                "INSERT INTO [BankAccount] ([Account_ID], [First_Name], [Account_Number], [Currency], [Opening_Balance], [IsDefault], [IsActive]) " &
                "VALUES (?,?,?,?,?,?,?)", Conn)

                    ' Note: OleDb uses positional parameters. The order here must match the ? placeholders.
                    Cmd.Parameters.AddWithValue("@p1", TextBox1.Text)
                    Cmd.Parameters.AddWithValue("@p2", TextBox2.Text)
                    Cmd.Parameters.AddWithValue("@p3", TextBox3.Text)
                    Cmd.Parameters.AddWithValue("@p4", TextBox4.Text)
                    Cmd.Parameters.AddWithValue("@p5", TextBox5.Text)
                    Cmd.Parameters.AddWithValue("@p6", TextBox6.Text)
                    Cmd.Parameters.AddWithValue("@p7", TextBox7.Text)

                    Cmd.ExecuteNonQuery()
                End Using
                Conn.Close()
                'LoadData()
                'Dim dash = TryCast(Me.Owner, Form1)
                'If dash IsNot Nothing Then
                '    dash.LoadTotalsFromFile()
                '    dash.RefreshLabels()
                'End If
            End Using

            MessageBox.Show("Bank Account Saved!")
        Catch ex As Exception
            MessageBox.Show(
                $"Failed To save{Environment.NewLine}{ex}",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)
        End Try
    End Sub
End Class