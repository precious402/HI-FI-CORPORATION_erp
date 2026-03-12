Imports System.Data.OleDb
Public Class BankTransaction


    Private Sub BankTransaction_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadAccounts()

        ComboBox2.Items.Clear()
        ComboBox2.Items.Add("Income")
        ComboBox2.Items.Add("Expense")
        ComboBox2.SelectedIndex = 0

        DateTimePicker1.Value = Date.Now


    End Sub

    Private Sub LoadAccounts()

        Using conn As New OleDbConnection(connectionString)
            conn.Open()

            Dim sql As String = "SELECT Account_ID, Account_Name FROM Bank_Account WHERE IsActive = True"

            Using da As New OleDbDataAdapter(sql, conn)
                Dim dt As New DataTable
                da.Fill(dt)

                ComboBox1.DataSource = dt
                ComboBox1.DisplayMember = "Account_Name"
                ComboBox1.ValueMember = "Account_ID"
            End Using
        End Using
    End Sub

    Private Sub btnSave_Click(sender As Object, e As EventArgs) Handles Button2.Click

        If ComboBox1.SelectedValue Is Nothing Then
            MessageBox.Show("Select Account.")
            Exit Sub
        End If

        If TextBox1.Text = "" Then
            MessageBox.Show("Enter amount.")
            Exit Sub
        End If

        Dim Account_ID As Integer = CInt(ComboBox1.SelectedIndex)
        Dim Amount As Decimal

        If Not Decimal.TryParse(TextBox1.Text, Amount) Then
            MessageBox.Show("Invalid Amount.")
            Exit Sub
        End If

        Dim Type As String = ComboBox2.Text
        Dim Descripition As String = TextBox2.Text
        Dim transDate As Date = DateTimePicker1.Value

        If Type = "Expense" Then
            Amount = -Math.Abs(Amount)
        Else
            Amount = Math.Abs(Amount)
        End If

        Using conn As New OleDbConnection(connectionString)

            conn.Open()

            Dim dbTrans As OleDbTransaction = conn.BeginTransaction

            Try

                Dim insertsql As String = "INSERT INTO Bank_Transaction (Account_ID, Transaction_Date, Amount, Transaction_Type, Description) VALUES(?,?,?,?,?)"
                Using cmd As New OleDbCommand(insertsql, conn, dbTrans)


                    cmd.Parameters.AddWithValue("?", ComboBox1.Text)
                    cmd.Parameters.AddWithValue("?", DateTimePicker1.Value)
                    cmd.Parameters.AddWithValue("?", TextBox1.Text)
                    cmd.Parameters.AddWithValue("?", ComboBox2.Text)
                    cmd.Parameters.AddWithValue("?", TextBox2.Text)
                    'cmd.Parameters.AddWithValue("?", TextBox6.Text)
                    cmd.ExecuteNonQuery()

                End Using

                Dim Updatesql As String = "UPDATE Bank_Account SET Closing_Balance = Closing_Balance + ? WHERE Account_ID = ?"
                Using cmdUpdate As New OleDbCommand(Updatesql, conn, dbTrans)
                    cmdUpdate.Parameters.AddWithValue("?", Amount)
                    cmdUpdate.Parameters.AddWithValue("?", Account_ID)
                    cmdUpdate.ExecuteNonQuery()
                End Using

                dbTrans.Commit()

                MessageBox.Show("Transaction saved successfully.")

                LoadTransactions(Account_ID)
                TextBox1.Clear()
                TextBox2.Clear()

            Catch ex As Exception

                dbTrans.Rollback()

                MessageBox.Show("Error:" & ex.Message)

            End Try
        End Using

    End Sub

    Private Sub btnCancel_Click(sender As Object, e As EventArgs)

        Me.Close()
    End Sub


    Private Sub ClearFields()

        'TextBox2.Clear()
        'TextBox4.Clear()
        'txt.Clear()
        '    txtReferenceType.Clear()
        '    txtReferenceID.Clear()
        '    txtNote.Clear()

    End Sub

    Private Sub LoadTransactions(Account_ID As Integer)
        Using conn As New OleDbConnection(connectionString)

            conn.Open()

            Dim sql As String = "SELECT Transaction_Date, Transaction_Type, Amount, Description FROM Bank_Transaction WHERE Account_ID = ? ORDER BY Transaction_Date DESC"

            Using da As New OleDbDataAdapter(sql, conn)

                da.SelectCommand.Parameters.AddWithValue("?", Account_ID)

                Dim dt As New DataTable
                da.Fill(dt)

                DataGridView1.DataSource = dt
            End Using
        End Using
    End Sub

    Private Sub ComboBox1_SelectedIndexChanged(sender As Object, e As EventArgs) Handles ComboBox1.SelectedIndexChanged
        If ComboBox1.SelectedValue IsNot Nothing Then

            LoadTransactions(CInt(ComboBox1.SelectedIndex))
        End If
    End Sub
End Class
