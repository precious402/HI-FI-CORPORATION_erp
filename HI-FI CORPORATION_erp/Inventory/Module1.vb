Imports System.IO

Module Module1
#Region "SKU"

    Private _skuCounter As Integer = 0
    Private ReadOnly _skuPrefix As String = "SKU"
    Private ReadOnly _counterFile As String = Path.Combine(Application.StartupPath, "sku_counter.txt")

    Public Function GenerateSku() As String
        _skuCounter += 1
        Dim datePart As String = DateTime.Today.ToString("yyMMdd")
        Dim seqPart As String = _skuCounter.ToString("D4")
        Return String.Format("{0}{1}-{2}", _skuPrefix, datePart, seqPart)
    End Function

    Private Function LoadCounter() As Integer
        If File.Exists(_counterFile) Then
            Dim text = File.ReadAllText(_counterFile)
            If Integer.TryParse(text, Nothing) Then
                Return Math.Max(0, CInt(text))
            End If
        End If
        Return 0
    End Function

    Private Sub SaveCounter(value As Integer)
        File.WriteAllText(_counterFile, value.ToString())
    End Sub

#End Region

#Region "ProductID"
    Private _ProductIDCounter As Integer = 0
    Private ReadOnly _ProductIDPrefix As String = "ProductID"

    Public Function GenerateProductID() As String
        _ProductIDCounter += 1
        Dim datePart As String = DateTime.Today.ToString("yyMMdd")
        Dim seqPart As String = _ProductIDCounter.ToString("D4")
        Return String.Format("{0}{1}-{2}", _ProductIDPrefix, datePart, seqPart)
    End Function
#End Region

#Region "SupplierID"
    Private _SupplierIDCounter As Integer = 0
    Private ReadOnly _SupplierIDPrefix As String = "SupplierID"

    Public Function GenerateSupplierID() As String
        _SupplierIDCounter += 1
        Dim datePart As String = DateTime.Today.ToString("yyMMdd")
        Dim seqPart As String = _SupplierIDCounter.ToString("D4")
        Return String.Format("{0}{1}-{2}", _SupplierIDPrefix, datePart, seqPart)
    End Function

#End Region
#Region "Transction"
    Private _TransactionCounter As Integer = 0
    Private ReadOnly _TransactionPrefix As String = "Tranaction"

    Public Function GenerateTransanction() As String
        _TransactionCounter += 1
        Dim datePart As String = DateTime.Today.ToString("yyMMdd")
        Dim seqPart As String = _TransactionCounter.ToString("D4")
        Return String.Format("{0}{1}-{2}", _TransactionPrefix, datePart, seqPart)
    End Function

#End Region

#Region "InvoiceID"
    Private _InvoiceIDCounter As Integer = 0
    Private ReadOnly _InvoiceIDPrefix As String = ""

    Public Function GenerateInvoiceID() As String
        _InvoiceIDCounter += 1
        Dim datePart As String = DateTime.Today.ToString("yyMMdd")
        Dim seqPart As String = _InvoiceIDCounter.ToString("D4")
        Return String.Format("{0}{1}-{2}", _InvoiceIDPrefix, datePart, seqPart)
    End Function
#End Region

#Region "InvoiceNo"
    Private _InvoiceNOCounter As Integer = 0
    Private ReadOnly _InvoiceNOPrefix As String = "INV NO"

    Public Function GenerateInvoiceNO() As String
        _InvoiceNOCounter += 1
        Dim datePart As String = DateTime.Today.ToString("yyMMdd")
        Dim seqPart As String = _InvoiceNOCounter.ToString("D4")
        Return String.Format("{0}{1}-{2}", _InvoiceNOPrefix, datePart, seqPart)
    End Function

#End Region
    'Dim conn As New OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=""|DataDirectory|\Vhuyohanga Community Creche.accdb")
    Public ReadOnly dbFile As String = "C:\Users\Precious\Documents\Visual Studio 2015\Projects\HI-FI CORPORATION_erp\Vhuyohanga Community Creche.accdb"
    Public ReadOnly connectionString As String =
       $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=""{dbFile}"";Persist Security Info=False;"

    'Private ReadOnly DBFile As String = "C:\Users\Precious\Documents\Visual Studio 2015\Projects\HI-FI CORPORATION_erp\Vhuyohanga Community Creche.accdb"
    'Private ReadOnly ConnectionString As String = $"Provider=Microsoft.ACE.OLEDB.12.0;Data Source=""{dbFile}"";Persist Security
End Module
