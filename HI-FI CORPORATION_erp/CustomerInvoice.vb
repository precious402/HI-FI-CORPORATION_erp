Imports System.IO
Imports System.Data.OleDb
Public Class CustomerInvoice

    Private ReadOnly directoryPath As String = "C:\Temp"
    Private ReadOnly filePath As String = Path.Combine("C:\Temp", "CustomerInvoice.txt")
    Private Sub CustomerInvoice_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        EnsureFolder()
        LoadCustomerIntoList()
    End Sub

    Private Sub EnsureFolder()
        If Not Directory.Exists(directoryPath) Then
            Directory.CreateDirectory(directoryPath)
        End If

    End Sub

    Private Sub LoadCustomerIntoList()
        ListBox1.Items.Clear()
        If File.Exists(filePath) Then
            Dim lines = File.ReadAllLines(filePath)
            For Each line In lines
                Dim name As String = line.Trim()
                If name <> "" Then
                    ListBox1.Items.Add(name)
                End If
            Next
        End If
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click

        Try
            Using Conn As New OleDbConnection(connectionString)
                Conn.Open()

                Using Cmd As New OleDbCommand(
                "INSERT INTO [CustomerInvoice] ([Customername]) " &
                "VALUES (?)", Conn)

                    ' Note: OleDb uses positional parameters. The order here must match the ? placeholders.
                    Cmd.Parameters.AddWithValue("@p1", TextBox1.Text)
                    'Cmd.Parameters.AddWithValue("@p2", TextBox2.Text)
                    ' Cmd.Parameters.AddWithValue("@p3", TextBox3.Text)
                    'Cmd.Parameters.AddWithValue("@p4", TextBox3.Text)
                    'Cmd.Parameters.AddWithValue("@p5", ComboBox2.Text)
                    'Cmd.Parameters.AddWithValue("@p6", TextBox1.Text)
                    'Cmd.Parameters.AddWithValue("@p7", dtpSaleDate.Value.Date)

                    Cmd.ExecuteNonQuery()
                End Using
                Conn.Close()
                ' LoadData()
                'Dim dash = TryCast(Me.Owner, Form1)
                'If dash IsNot Nothing Then
                '    dash.LoadTotalsFromFile()
                '    dash.RefreshLabels()
                'End If
            End Using

            MessageBox.Show("Customer Saved!")
        Catch ex As Exception
            MessageBox.Show(
                $"Failed To save{Environment.NewLine}{ex}",
                "Error",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error)
        End Try




    End Sub




    Sub SaveToFile()

        'Prepare file path and ensure folder exists
        Dim directorypath As String = "C:\Temp"
        Dim filepath As String = System.IO.Path.Combine(directorypath, "CustomerInvoice.txt")
        If Not System.IO.Directory.Exists(directorypath) Then
            System.IO.Directory.CreateDirectory(directorypath)
        End If

        'Append to txt (write header the first time)
        Dim fileExists As Boolean = System.IO.File.Exists(fileExists)
        Using writer As New System.IO.StreamWriter(filepath, True) 'True = append
            If Not fileExists Then

            End If

            'Note for beginners: Avoid commas in inputs for now (Customer/Product),
            'or we'll add quoting in the next part when we improve the file format.
            Dim line As String = TextBox1.Text.Trim()
            'TextBox2.Text.Trim() & "," &
            'TextBox3.Text.Trim()

            writer.WriteLine(line)
        End Using
        MessageBox.Show("Customer saved to:" & filepath, "Saved")


        Dim dash = TryCast(Me.Owner, Form1)
        If dash IsNot Nothing Then

        End If


    End Sub



    Private Sub btnAddCustomer_Click(sender As Object, e As EventArgs) Handles Button2.Click
        Dim name As String = TextBox1.Text.Trim()

        'Basic validation
        If name = "" Then
            MessageBox.Show("Please enter a customer name.", "Missing")
            Exit Sub
        End If

        'Simple duplicate check (case-insensive)

        For Each item As Object In ListBox1.Items
            If String.Equals(CStr(item), name, StringComparison.OrdinalIgnoreCase) Then
                MessageBox.Show("Customer already exists.", "Duplicate")
                Exit Sub
            End If
        Next

        'Append to file
        AppendCustomerToFile(name)

        'Update UI
        ListBox1.Items.Add(name)
        TextBox1.Clear()
        TextBox1.Focus()

        'Optional: notify owner (e.g, salesfrm) to refresh its ustomer combo

        Dim s = TryCast(Me.Owner, Salesfrm)
        If s IsNot Nothing Then
            's.ReloadCustomerCombo()
        End If


        Dim c = TryCast(Me.Owner, Create_Invoice)
        If c IsNot Nothing Then
            'c.ReloadCustomerCombo()
        End If
        MessageBox.Show("Customer added.", "Success")
    End Sub

    Private Sub AppendCustomerToFile(name As String)
        'Use quoting only if you expect commas; keeping it basic here: one name per line
        Using writer As New StreamWriter(filePath, True)
            writer.WriteLine(name)

        End Using
    End Sub
End Class
