Imports System.Data.OleDb
Public Class BankTransaction
    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                'For Each row As DataGridViewRow In DataGridView1.Rows
                'If row.IsNewRow Then Continue For

                Using cmd As New OleDbCommand("INSERT INTO [Bank_Transaction] (Transaction_ID, Account_ID, Transaction_Date, Amount, Type, Reference_Type, Reference_ID, Note) VALUES (?,?,?,?,?,?,?,?)", conn)

                    cmd.Parameters.AddWithValue("@PO_Date", TextBox1.Text)
                    cmd.Parameters.AddWithValue("@Product", TextBox2.Text)
                    cmd.Parameters.AddWithValue("@Quantity", DateTimePicker1.Value.Date)
                    cmd.Parameters.AddWithValue("@Unit_Cost", TextBox4.Text)
                    cmd.Parameters.AddWithValue("@Discount", TextBox5.Text)
                    cmd.Parameters.AddWithValue("@LineTotal", TextBox6)
                    cmd.Parameters.AddWithValue("@VAT", TextBox7.Text)
                    cmd.Parameters.AddWithValue("@Total", TextBox8.Text)
                    cmd.ExecuteNonQuery()
                End Using


                conn.Close()
            End Using

            MessageBox.Show("Bank Transaction saved successfully!")
            'DataGridView1.Rows.Clear()
            'ComboBox2.SelectedIndex = -1

        Catch ex As Exception
            MessageBox.Show("Failed to save: " & ex.Message)
        End Try

    End Sub
End Class