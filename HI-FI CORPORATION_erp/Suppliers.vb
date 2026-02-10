
Imports System.Data.OleDb
Public Class Suppliers
    Private Sub TextBox6_TextChanged(sender As Object, e As EventArgs)

    End Sub

    Private Sub Suppliers_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadData()
    End Sub

    Private Sub LoadData()
        Try
            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                Dim sql As String = "Select * FROM[Suppliers]"
                Dim adapter As New OleDbDataAdapter(sql, conn)
                Dim table As New DataTable
                adapter.Fill(table)
                DataGridView1.DataSource = table
            End Using
        Catch ex As Exception
            MessageBox.Show("Failed to load data: " & ex.Message)
        End Try
    End Sub



    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

        Try
            Using Conn As New OleDbConnection(connectionString)
                Conn.Open()

                Using Cmd As New OleDbCommand(
                "INSERT INTO [Suppliers] ([Supplier_Name], [Contact_Person], [Contact_Number], [Email], [Address]) " &
                "VALUES (?,?,?,?,?)", Conn)

                    ' Note: OleDb uses positional parameters. The order here must match the ? placeholders.
                    Cmd.Parameters.AddWithValue("@p1", TextBox1.Text)
                    Cmd.Parameters.AddWithValue("@p2", TextBox2.Text)
                    Cmd.Parameters.AddWithValue("@p3", TextBox3.Text)
                    Cmd.Parameters.AddWithValue("@p4", TextBox4.Text)
                    Cmd.Parameters.AddWithValue("@p5", TextBox5.Text)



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

            MessageBox.Show("Suppliers Saved!")
        Catch ex As Exception
            MessageBox.Show(
                $"Failed To save{Environment.NewLine}{ex}",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)
        End Try

        LoadData()

    End Sub

    Private Sub DataGridView1_SelectionChanged(sender As Object, e As EventArgs) Handles DataGridView1.SelectionChanged
        If DataGridView1.SelectedRows.Count = 0 Then
            'Button1.Enabled = False
            'btnSaveSale.Enabled = True
            Return
        End If

        Try
            Dim selectedRow = DataGridView1.SelectedRows(0)
            TextBox1.Text = If(selectedRow.Cells("Supplier_Name").Value IsNot Nothing, selectedRow.Cells("Supplier_Name").Value.ToString(), "")
            TextBox2.Text = If(selectedRow.Cells("Contact_Person").Value IsNot Nothing, selectedRow.Cells("Contact_Person").Value.ToString(), "")
            TextBox3.Text = If(selectedRow.Cells("Contact_Number").Value IsNot Nothing, selectedRow.Cells("Contact_Number").Value.ToString(), "")
            TextBox4.Text = If(selectedRow.Cells("Email").Value IsNot Nothing, selectedRow.Cells("Email").Value.ToString(), "")
            TextBox5.Text = If(selectedRow.Cells("Address").Value IsNot Nothing, selectedRow.Cells("Address").Value.ToString(), "")
            'TextBox1.Text = If(selectedRow.Cells("Transaction").Value IsNot Nothing, selectedRow.Cells("Transaction").Value.ToString(), "")

            'Dim saleDateText As String = If(selectedRow.Cells("Sale_Date").Value IsNot Nothing, selectedRow.Cells("Sale_Date").Value.ToString(), "")
            'If DateTime.TryParse(saleDateText, Nothing) Then
            '    Try
            '        dtpSaleDate.Value = DateTime.Parse(saleDateText)
            '    Catch
            '        dtpSaleDate.Value = Date.Today
            '    End Try
            'Else
            '    dtpSaleDate.Value = Date.Today
            'End If

            'Button1.Enabled = True
            'btn.Enabled = False
        Catch ex As Exception
            MessageBox.Show("Error selecting row: " & ex.Message)
        End Try
    End Sub




End Class