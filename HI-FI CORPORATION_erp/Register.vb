Imports System.Data.OleDb
Imports System.IO
Public Class Register

    Private ReadOnly DBFile As String = "C:\Users\Precious\Documents\Visual Studio 2015\Projects\HI-FI CORPORATION_erp\Vhuyohanga Community Creche.accdb"
    Private ReadOnly ConnectionString As String = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=""{DBFile}"";Persist Security Info=False;"
    Public Sub New()
    InitializeComponent()
End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Dim User_Name As String = TextBox1.Text.Trim()
        Try
            Using Conn As New OleDbConnection(ConnectionString)
                Conn.Open()

                ' 1) Check if the username already exists
                Using checkCmd As New OleDbCommand("SELECT COUNT(*) FROM [LogIN] WHERE [User_Name] = ?", Conn)
                    checkCmd.Parameters.AddWithValue("@User_Name", User_Name)
                    Dim userExists As Integer = Convert.ToInt32(checkCmd.ExecuteScalar())

                    If userExists > 0 Then
                        MessageBox.Show("User_Name is already taken. Please choose a different user_Name.")
                        Return
                    End If
                End Using

                ' 2) Validate password match before inserting
                If TextBox2.Text <> TextBox8.Text Then
                    MessageBox.Show("Password does not match")
                    Return
                End If


                Using Cmd As New OleDbCommand(
                "INSERT INTO [LogIn] ([User_Name], [Password], [First_Name], [Surname],  [ID_Number], [CellPhoneNumber], [Address], [Confirm]) " &
                "VALUES (?,?,?,?,?,?,?,?)", Conn)

                    ' Note: OleDb uses positional parameters. The order here must match the ? placeholders.
                    Cmd.Parameters.AddWithValue("@p1", TextBox1.Text)              ' User_Name
                    Cmd.Parameters.AddWithValue("@p2", TextBox2.Text)              ' Password
                    Cmd.Parameters.AddWithValue("@p3", TextBox3.Text)             ' First_Name
                    Cmd.Parameters.AddWithValue("@p4", TextBox4.Text)              ' Surname
                    Cmd.Parameters.AddWithValue("@p5", TextBox5.Text)              ' ID_Number
                    Cmd.Parameters.AddWithValue("@p6", TextBox6.Text)              ' CellphoneNumber
                    Cmd.Parameters.AddWithValue("@p7", TextBox7.Text)  ' Address
                    Cmd.Parameters.AddWithValue("@p8", TextBox8.Text)        'Confirm

                    Cmd.ExecuteNonQuery()
                End Using
            End Using



            MessageBox.Show("Register Saved!")
        Catch ex As Exception
            MessageBox.Show(
            $"Failed to save:{Environment.NewLine}{ex}",
            "Error",
            MessageBoxButtons.OK,
            MessageBoxIcon.Error)


        End Try



    End Sub



    'Private Function ValidateInputs()
    '    'Check for empty field
    '    If String.IsNullOrWhiteSpace(TextBox1.Text) OrElse
    '            String.IsNullOrWhiteSpace(TextBox2.Text) OrElse
    '            String.IsNullOrWhiteSpace(TextBox3.Text) OrElse
    '            String.IsNullOrWhiteSpace(TextBox4.Text) OrElse
    '            String.IsNullOrWhiteSpace(TextBox5.Text) OrElse
    '            String.IsNullOrWhiteSpace(TextBox6.Text) OrElse
    '            String.IsNullOrWhiteSpace(TextBox7.Text) Then

    '        MessageBox.Show("All fields are required.", "MessageBoxButtons.OK,MessageBoxIcon.Warning")
    '        Return False
    '    End If

    '    If TextBox2.Text.Length < 6 Then
    '        MessageBox.Show("Password must be at leasr 6 characters long.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '        TextBox2.Focus()
    '        Return False
    '    End If

    '    If Not IsNumeric(TextBox5.Text) OrElse TextBox5.Text.Length <> 13 Then
    '        MessageBox.Show("Cell phone number must be exactly 10 digits.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning)
    '        TextBox6.Focus()
    '        Return False
    '    End If
    '    Return True ' All validations passed

    'End Function

    Private Sub Register_Load(sender As Object, e As EventArgs) Handles MyBase.Load

    End Sub
End Class

