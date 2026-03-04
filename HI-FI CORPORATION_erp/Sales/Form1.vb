Imports System.IO
Imports System.Globalization
Imports System.Drawing.Drawing2D
Imports System.Data.OleDb

Public Class Form1

    '--- Totals for stages ---
    Private amtNew As Decimal = 0D
    Private amtQualified As Decimal = 0D
    Private amtProposition As Decimal = 0D
    Private amtWon As Decimal = 0D
    Private totalCount As Integer = 0

    '--- Culture for currency ---
    Private ReadOnly zarCulture As CultureInfo = New CultureInfo("en-ZA")

    '======================
    '   FORM LOAD
    '======================
    Private Sub DashboardFrm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        LoadTotalsFromFile()
        RefreshLabels()
        'LoadTotalsFromFile()
    End Sub

    '======================
    '   BUTTON HANDLERS
    '======================
    Private Sub btnAddSale_Click(sender As Object, e As EventArgs) Handles btnAddSales.Click
        ' Open sales form with this dashboard as owner
        Dim f As New Salesfrm()
        f.Owner = Me
        f.ShowDialog()
    End Sub

    Private Sub btnSalesReport_Click(sender As Object, e As EventArgs) Handles btnSalesReport.Click
        reportfrm.ShowDialog()
    End Sub

    Private Sub btnCustomerMgmt_Click(sender As Object, e As EventArgs) Handles btnCustomerMgmt.Click
        customermanagement.ShowDialog()
    End Sub

    Private Sub btnProductMgmt_Click(sender As Object, e As EventArgs) Handles btnProductMgmt.Click
        Productfrm.ShowDialog()
    End Sub

    Private Sub Button1_Click(sender As Object, e As EventArgs) Handles Button1.Click
        Invoicw_Management.ShowDialog()
    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles btnSalesReport.Click
        reportfrm.ShowDialog()
    End Sub

    Private Sub Button3_Click(sender As Object, e As EventArgs) Handles btnCRM.Click
        crmdashboard.ShowDialog()
    End Sub

    Private Sub Button4_Click(sender As Object, e As EventArgs) Handles Button3.Click
        Dim f As New Customer()
        f.Owner = Me
        f.ShowDialog(Me)
        ' After closing, optionally reload customer list
        ' f.ReloadCustomersCombo()
    End Sub

    '======================
    '   APPLY SALE (called from salesFrm)
    '======================
    Public Sub ApplySale(stage As String, amount As Decimal)
        Select Case stage.Trim().ToLower()
            Case "new" : amtNew += amount
            Case "qualified" : amtQualified += amount
            Case "proposition" : amtProposition += amount
            Case "won" : amtWon += amount
        End Select

        totalCount += 1
        RefreshLabels()
    End Sub

    '======================
    '   REFRESH LABELS
    '======================
    Public Sub RefreshLabels()
        Label1.Text = amtNew.ToString("C", zarCulture)
        Label2.Text = amtQualified.ToString("C", zarCulture)
        Label3.Text = amtProposition.ToString("C", zarCulture)
        Label4.Text = amtWon.ToString("C", zarCulture)
        lblOpp.Text = totalCount.ToString()
    End Sub

    '======================
    '   LOAD TOTALS FROM CSV
    '======================
    Public Sub LoadTotalsFromFile()

        'Results Totals
        amtNew = 0D
        amtQualified = 0D
        amtProposition = 0D
        amtWon = 0D
        totalCount = 0

        Using conn As New OleDbConnection(connectionString)
            conn.Open

            Dim sql As String = "Select Stage,SUM(Unit_Price) AS TotalAmt, COUNT(*) AS Cnt FROM [Sales]GROUP BY STAGE"

            Using cmd As New OleDbCommand(sql, conn)
                Using rdr = cmd.ExecuteReader()
                    While rdr.Read()
                        Dim Stage As String = rdr("Stage").ToString().ToLower()
                        Dim total As Decimal = If(IsDBNull(rdr("TotalAmt")), 0D, CDec(rdr("TotalAmt")))
                        Dim cnt As Integer = CInt(rdr("Cnt"))

                        Select Case Stage
                            Case "new" : amtNew += total
                            Case "qualified" : amtQualified += total
                            Case "proposition" : amtProposition += total
                            Case "won" : amtWon += total
                        End Select
                        totalCount += cnt
                    End While
                End Using
            End Using
        End Using

    End Sub

    '======================
    '   SIMPLE CSV SPLITTER
    '======================
    Private Function SplitCsvLine(line As String) As List(Of String)
        Dim result As New List(Of String)()
        Dim current As New System.Text.StringBuilder()
        Dim inQuotes As Boolean = False

        For i As Integer = 0 To line.Length - 1
            Dim ch As Char = line(i)

            If ch = """"c Then
                If inQuotes Then
                    ' Check for escaped quote
                    Dim isEscaped As Boolean = (i + 1 < line.Length AndAlso line(i + 1) = """"c)
                    If isEscaped Then
                        current.Append(""""c)
                        i += 1
                    Else
                        inQuotes = False
                    End If
                Else
                    inQuotes = True
                End If
            ElseIf ch = ","c AndAlso Not inQuotes Then
                result.Add(current.ToString())
                current.Clear()
            Else
                current.Append(ch)
            End If
        Next

        result.Add(current.ToString())
        Return result
    End Function

    '======================
    '   FUNNEL PANEL PAINT
    '======================
    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs) Handles Panel1.Paint
        Dim g As Graphics = e.Graphics
        g.SmoothingMode = SmoothingMode.AntiAlias

        Dim brushColors() As Brush = {Brushes.LightCoral, Brushes.Orange, Brushes.Gold, Brushes.LightGreen}

        Dim width As Integer = Panel1.Width
        Dim height As Integer = Panel1.Height
        Dim funnelSections As Integer = 4
        Dim sectionHeight As Integer = height \ funnelSections

        For i As Integer = 0 To funnelSections - 1
            Dim topWidth As Integer = width - (i * width \ funnelSections)
            Dim bottomWidth As Integer = width - ((i + 1) * width \ funnelSections)

            Dim topX As Integer = (width - topWidth) \ 2
            Dim bottomX As Integer = (width - bottomWidth) \ 2

            Dim points() As Point = {
                New Point(topX, i * sectionHeight),
                New Point(topX + topWidth, i * sectionHeight),
                New Point(bottomX + bottomWidth, (i + 1) * sectionHeight),
                New Point(bottomX, (i + 1) * sectionHeight)
            }

            g.FillPolygon(brushColors(i), points)
            g.DrawPolygon(Pens.Black, points)

            ' Stage text
            Dim font As New Font("Arial", 10, FontStyle.Bold)
            Dim text As String = $"Stage {i + 1}"
            Dim textSize = g.MeasureString(text, font)
            Dim textX = width \ 2 - textSize.Width \ 2
            Dim textY = i * sectionHeight + sectionHeight \ 2 - textSize.Height \ 2
            g.DrawString(text, font, Brushes.Black, textX, textY)
        Next
    End Sub

    Private Sub Button2_Click_1(sender As Object, e As EventArgs) Handles Button2.Click
        Inventory_Dashboard_frm.ShowDialog()
    End Sub

    Private Sub SalesOverview_Paint(sender As Object, e As PaintEventArgs) Handles SalesOverview.Paint

    End Sub

    Private Sub Button4_Click_1(sender As Object, e As EventArgs) Handles Button4.Click
        Settings.ShowDialog()
    End Sub

    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click
        Sales_Order.ShowDialog()
    End Sub

    Private Sub Button6_Click(sender As Object, e As EventArgs)
        Suppliers.ShowDialog()
    End Sub

    Private Sub Button6_Click_1(sender As Object, e As EventArgs) Handles Button6.Click
        Bank_Dashboard.ShowDialog()
    End Sub
End Class