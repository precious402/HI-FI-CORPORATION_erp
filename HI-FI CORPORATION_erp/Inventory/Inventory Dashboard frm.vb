Imports System.IO
Imports System.Globalization
Imports System.Data.OleDb

Public Class Inventory_Dashboard_frm

    Public Sub RefreshLabels()
        Label10.Refresh()
        Label11.Refresh()
        Label12.Refresh()
        Label13.Refresh()
    End Sub
        Public Sub LoadDashboardFromDatabase()

            Dim totalSKU As Integer = 0
            Dim totalStockValue As Decimal = 0D
            Dim lowStockCount As Integer = 0

            Dim connString As String =
        "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=C:\Temp\inventory Dashboard.accdb"

            Using conn As New OleDbConnection(connectionString)
                conn.Open()

                ' TOTAL SKUs
                Using cmd As New OleDbCommand("SELECT COUNT(*) FROM Product", conn)
                    totalSKU = CInt(cmd.ExecuteScalar())
                End Using

                ' TOTAL STOCK VALUE
                Using cmd As New OleDbCommand(
            "SELECT SUM([TotalPrice]) FROM Product", conn)
                    If Not IsDBNull(cmd.ExecuteScalar()) Then
                        totalStockValue = CDec(cmd.ExecuteScalar())
                    End If
                End Using

                ' LOW STOCK COUNT
                Using cmd As New OleDbCommand(
            "SELECT COUNT(*) FROM Product WHERE [Current_Stock] < [Unit_Stock]", conn)
                    lowStockCount = CInt(cmd.ExecuteScalar())
                End Using
            End Using

            Dim culture As CultureInfo = CultureInfo.CreateSpecificCulture("en-ZA")

        Label10.Text = totalSKU.ToString()
        Label11.Text = totalStockValue.ToString("C", culture)
        Label12.Text = lowStockCount.ToString()
        Label13.Text = "0"

    End Sub
        Private Sub inventoryDashboard_Load(sender As Object, e As EventArgs) Handles MyBase.Load
            LoadTotalsFromDatabase()
            RefreshLabels()


        End Sub

        Public Sub LoadTotalsFromDatabase()
            Using conn As New OleDbConnection(connectionString)
                conn.Open()
            Dim cmd1 As New OleDbCommand("SELECT COUNT(*)FROM ProductManagement", conn)
            Label10.Text = cmd1.ExecuteScalar().ToString()
            Dim cmd2 As New OleDbCommand("SELECT SUM(Unit_Cost) FROM ProductManagement", conn)
            '  Dim Unit_Cost = If(IsDBNull(cmd2.ExecuteScalar()), 0D, cmd2.ExecuteScalar())
            Label11.Text = cmd2.ExecuteScalar().ToString()
            Dim cmd3 As New OleDbCommand("SELECT COUNT(*) FROM ProductManagement WHERE(UNIT_Cost-Current_Stock)>=30", conn)
            Label12.Text = cmd3.ExecuteScalar().ToString()
            Dim cmd4 As New OleDbCommand("SELECT COUNT(*) FROM ProductManagement", conn)
            Label13.Text = cmd4.ExecuteScalar().ToString()
        End Using
        End Sub
    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles btnManageProductNav.Click
        productMgtFrm.ShowDialog()
    End Sub

    Private Sub Label5_Click(sender As Object, e As EventArgs)

        End Sub

    'Private Sub Label8_Click(sender As Object, e As EventArgs) Handles Label8.Click

    'End Sub

    Private Sub Button17_Click(sender As Object, e As EventArgs) Handles btnOverview.Click
        purchaseOrderfrm.ShowDialog()
    End Sub

    Private Sub Button11_Click(sender As Object, e As EventArgs) Handles btnSuppliers.Click
        Suppliers.ShowDialog()
    End Sub

    Private Sub btnOverviewNav_Click(sender As Object, e As EventArgs) Handles btnOverviewNav.Click
        Order_form.ShowDialog()
    End Sub

    Private Sub btnStockMovementsNav_Click(sender As Object, e As EventArgs) Handles btnStockMovementsNav.Click
        Payable.ShowDialog()
    End Sub

    Private Sub btnAdjustStockNav_Click(sender As Object, e As EventArgs) Handles btnAdjustStockNav.Click
        BankTransaction.ShowDialog
    End Sub
End Class