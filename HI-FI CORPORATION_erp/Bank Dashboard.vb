Imports System.Data.OleDb
Imports System.Windows.Forms.DataVisualization.Charting
Public Class Bank_Dashboard
    Private Sub Bank_Dashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadBankDadhboard()
        LoadBankChart()
    End Sub

    Public Sub LoadBankDadhboard()
        Using conn As New OleDbConnection(connectionString)
            conn.Open()


            Dim sql As String = "SELECT * FROM [Bank_Account]"
            Dim filters As New List(Of String)

            If CheckBox1.Checked Then
                filters.Add("IsActive = True")
            End If

            If ComboBox1.Text <> "" Then
                filters.Add("Currency = ?")

            End If
            If filters.Count > 0 Then
                sql &= "WHERE" & String.Join("And", filters)
            End If

            Dim dt As New DataTable
            Using cmd As New OleDbCommand(sql, conn)
                If ComboBox1.Text <> "" Then
                    cmd.Parameters.AddWithValue("?", ComboBox1.Text)
                End If
                Using da As New OleDbDataAdapter(cmd)
                    da.Fill(dt)
                End Using
            End Using
            DataGridView1.DataSource = dt

            Label10.Text = "R" & dt.AsEnumerable().Sum(Function(r) If(IsDBNull(r("Opening_Balance")), 0D, Convert.ToDecimal(r("Closing_Balance"))))
            Label11.Text = dt.DefaultView.ToTable(True, "Currency").Rows.Count.ToString
            'Label8.Text = dt.AsEnumerable().Count(Function(r) r.Field(Of Boolean)("IsActive")).ToString()

        End Using
    End Sub

    Public Sub LoadBankChart()
        Using Conn As New OleDbConnection(connectionString)
            Try
                Conn.Open()
                Dim dt As New DataTable()
                Dim sql As String = "SELECT Account_Name, Closing_Balance FROM [Bank_Account] ORDER BY Closing_Balance DESC"

                Using da As New OleDbDataAdapter(sql, Conn)
                    da.Fill(dt)

                End Using
                Chart1.Series.Clear()
                Chart1.ChartAreas.Clear()
                Chart1.ChartAreas.Add(New ChartArea("PieArea"))

                Dim pieSeries As New Series("Balance")
                pieSeries.ChartType = SeriesChartType.pie
                pieSeries.IsValueShownAsLabel = True
                pieSeries.LabelFormat = "N2"
                pieSeries("pieLabelStyle") = "Outside"

                For Each r As DataRow In dt.Rows
                    Dim name As String = r("Account_Name").ToString
                    Dim bal As Decimal = If(IsDBNull(r("Closing_Balance")), 0D, Convert.ToDecimal(r("Closing_Balance")))
                    pieSeries.Points.AddXY(name, bal)
                Next

                Chart1.Series.Add(pieSeries)

                Chart2.Series.Clear()
                Chart2.ChartAreas.Clear()
                Chart2.ChartAreas.Add(New ChartArea("BarArea"))

                Dim barSeries As New Series("Closing_Balance")
                barSeries.ChartType = SeriesChartType.Column
                barSeries.IsValueShownAsLabel = True
                barSeries.LabelFormat = "N2"

                For Each r As DataRow In dt.Rows
                    Dim name As String = r("Account_Name").ToString
                    Dim bal As Decimal = If(IsDBNull(r("Closing_Balance")), 0D, Convert.ToDecimal(r("Closing_Balance")))
                    barSeries.Points.AddXY(name, bal)
                Next

                Chart2.Series.Add(barSeries)
                Chart2.ChartAreas("BarArea").AxisX.Interval = 1

            Catch ex As Exception
                MessageBox.Show("Error loading bank charts:" & ex.Message)
            End Try
        End Using
    End Sub

    Public Sub LoadCurrencies()
        Using Conn As New OleDbConnection(connectionString)
            Conn.Open()
            Dim cmd As New OleDbCommand("SELECT DISTINCT Currency FROM [Bank_Account]", Conn)
            Dim reader = cmd.ExecuteReader()
            ComboBox1.Items.Clear()
            ComboBox1.Items.Add("")

            While reader.Read()
                ComboBox1.Items.Add(reader("Currency").ToString())
            End While
        End Using
    End Sub
End Class