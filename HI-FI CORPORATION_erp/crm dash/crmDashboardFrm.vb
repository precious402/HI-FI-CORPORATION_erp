Public Class crmDashboardFrm
    Private Sub Button5_Click(sender As Object, e As EventArgs) Handles Button5.Click

    End Sub

    Private Sub Button7_Click(sender As Object, e As EventArgs) Handles Button7.Click

    End Sub

    Private Sub lblTopLeadSource_Click(sender As Object, e As EventArgs) Handles lblTopLeadSource.Click

    End Sub

    Private Sub Button13_Click(sender As Object, e As EventArgs) Handles btnSettings.Click

    End Sub

    Private Sub Button2_Click(sender As Object, e As EventArgs) Handles Button2.Click

    End Sub

    Private Sub crmDashboardFrm_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        ' === Setup Large Chart in Panel1 ===
        Chart1.Parent = Panel1
        Chart1.Dock = DockStyle.Fill
        Chart1.Series.Clear()
        Chart1.ChartAreas.Clear()

        Dim chartArea As New DataVisualization.Charting.ChartArea("MainArea")
        Chart1.ChartAreas.Add(chartArea)

        Dim series As New DataVisualization.Charting.Series("CRM Funnel")
        series.ChartType = DataVisualization.Charting.SeriesChartType.Pie
        series.IsValueShownAsLabel = True
        series("PieLabelStyle") = "Inside"
        series.Font = New Font("Segoe UI", 10, FontStyle.Bold)
        series.LabelForeColor = Color.White
        series.BorderColor = Color.Black
        series.BorderWidth = 1

        ' === CRM Funnel Data (9 Stages, % Total = 100) ===
        series.Points.AddXY("Lead Generation", 20)
        series.Points.AddXY("Lead Qualification", 15)
        series.Points.AddXY("Lead Assignment", 12)
        series.Points.AddXY("Initial Contact", 10)
        series.Points.AddXY("Needs Analysis", 10)
        series.Points.AddXY("Proposal", 10)
        series.Points.AddXY("Deal Closure", 8)
        series.Points.AddXY("Post Sale Support", 8)
        series.Points.AddXY("Reporting", 7)

        Chart1.Series.Add(series)

    End Sub

    Private Sub Button9_Click(sender As Object, e As EventArgs) Handles Button9.Click

    End Sub

    Private Sub Panel1_Paint(sender As Object, e As PaintEventArgs)

    End Sub

    Private Sub btnContactLog_Click(sender As Object, e As EventArgs) Handles btnContactLog.Click

    End Sub
End Class