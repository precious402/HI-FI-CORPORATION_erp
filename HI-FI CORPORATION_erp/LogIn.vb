
Imports System.Data.OleDb
Imports System.IO
Public Class LogIn

    Private Sub LogIn_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        'If TextBox1.Text = "" Or TextBox2.Text = "" Then
        '    MessageBox.Show("Please enter username and passwod", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error)

        'End If
        'If TextBox1.Text = "Ano" Or TextBox2.Text = "2020" Then
        '    MessageBox.Show("successfully logged in")
        '    'Open Sales Form


        'Else

        'End If

        Dim User_Name As String = TextBox1.Text
        Dim Password As String = TextBox2.Text


        'Hide LogIn Form
        'Me.Hide()


        If String.IsNullOrWhiteSpace(User_Name) OrElse String.IsNullOrWhiteSpace(Password) Then
            MessageBox.Show("Please enter both User_Name and Password.", "LogIn", MessageBoxButtons.OK, MessageBoxIcon.Warning)
            Return
        End If

        Try
            Using Conn As New OleDbConnection(connectionString)
                Conn.Open()
                Dim sql As String = "SELECT COUNT(*)FROM LogIN WHERE User_Name = ? AND Password=?"

                Using cmd As New OleDbCommand(sql, Conn)
                    cmd.Parameters.AddWithValue("@P1", User_Name)
                    cmd.Parameters.AddWithValue("@P2", Password)
                    Dim count As Integer = Convert.ToInt32(cmd.ExecuteScalar())

                    If count > 0 Then

                        MessageBox.Show("LogIn successful!", "LogIN", MessageBoxButtons.OK, MessageBoxIcon.None)
                        Dim sales As New Form1()
                        sales.Show()

                    Else
                        MessageBox.Show("invalid credintials")
                        TextBox1.Clear()
                        TextBox2.Clear()

                    End If
                End Using
            End Using
        Catch ex As Exception
            'MessageBox.Show($"Error during LogIn:{Environment.NewLine}{ex.Message}", "LogIN", MessageBoxButtons.OK, MessageBoxIcon.Error)
        End Try

    End Sub


    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Register.ShowDialog()
    End Sub
End Class