<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class crmDashboardFrm
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()>
    Protected Overrides Sub Dispose(ByVal disposing As Boolean)
        Try
            If disposing AndAlso components IsNot Nothing Then
                components.Dispose()
            End If
        Finally
            MyBase.Dispose(disposing)
        End Try
    End Sub

    'Required by the Windows Form Designer
    Private components As System.ComponentModel.IContainer

    'NOTE: The following procedure is required by the Windows Form Designer
    'It can be modified using the Windows Form Designer.  
    'Do not modify it using the code editor.
    <System.Diagnostics.DebuggerStepThrough()>
    Private Sub InitializeComponent()
        Dim ChartArea2 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend2 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series2 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Me.pnlCRMOverview = New System.Windows.Forms.Panel()
        Me.lblTopLeadSource = New System.Windows.Forms.Label()
        Me.lblLeadConversionRate = New System.Windows.Forms.Label()
        Me.lblOpenOpportunities = New System.Windows.Forms.Label()
        Me.lblInteractionsThisMonth = New System.Windows.Forms.Label()
        Me.lblActiveLeads = New System.Windows.Forms.Label()
        Me.pnlActionButtons = New System.Windows.Forms.Panel()
        Me.btnSettings = New System.Windows.Forms.Button()
        Me.btnAnalytics = New System.Windows.Forms.Button()
        Me.btnContactLog = New System.Windows.Forms.Button()
        Me.btnNewLead = New System.Windows.Forms.Button()
        Me.pnlsalespipeline = New System.Windows.Forms.Panel()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Button7 = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.Button8 = New System.Windows.Forms.Button()
        Me.Button9 = New System.Windows.Forms.Button()
        Me.Button6 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Chart1 = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.ProgressBar1 = New System.Windows.Forms.ProgressBar()
        Me.ProgressBar2 = New System.Windows.Forms.ProgressBar()
        Me.pnlCRMOverview.SuspendLayout()
        Me.pnlActionButtons.SuspendLayout()
        Me.pnlsalespipeline.SuspendLayout()
        Me.Panel1.SuspendLayout()
        CType(Me.Chart1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlCRMOverview
        '
        Me.pnlCRMOverview.Controls.Add(Me.lblTopLeadSource)
        Me.pnlCRMOverview.Controls.Add(Me.lblLeadConversionRate)
        Me.pnlCRMOverview.Controls.Add(Me.lblOpenOpportunities)
        Me.pnlCRMOverview.Controls.Add(Me.lblInteractionsThisMonth)
        Me.pnlCRMOverview.Controls.Add(Me.lblActiveLeads)
        Me.pnlCRMOverview.Font = New System.Drawing.Font("Candara", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnlCRMOverview.Location = New System.Drawing.Point(0, 0)
        Me.pnlCRMOverview.Name = "pnlCRMOverview"
        Me.pnlCRMOverview.Size = New System.Drawing.Size(783, 77)
        Me.pnlCRMOverview.TabIndex = 0
        '
        'lblTopLeadSource
        '
        Me.lblTopLeadSource.AutoSize = True
        Me.lblTopLeadSource.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lblTopLeadSource.Location = New System.Drawing.Point(614, 9)
        Me.lblTopLeadSource.Name = "lblTopLeadSource"
        Me.lblTopLeadSource.Size = New System.Drawing.Size(92, 15)
        Me.lblTopLeadSource.TabIndex = 4
        Me.lblTopLeadSource.Text = "TopLeadSource"
        '
        'lblLeadConversionRate
        '
        Me.lblLeadConversionRate.AutoSize = True
        Me.lblLeadConversionRate.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lblLeadConversionRate.Location = New System.Drawing.Point(461, 9)
        Me.lblLeadConversionRate.Name = "lblLeadConversionRate"
        Me.lblLeadConversionRate.Size = New System.Drawing.Size(120, 15)
        Me.lblLeadConversionRate.TabIndex = 3
        Me.lblLeadConversionRate.Text = "LeadConversionRate"
        '
        'lblOpenOpportunities
        '
        Me.lblOpenOpportunities.AutoSize = True
        Me.lblOpenOpportunities.BackColor = System.Drawing.Color.Yellow
        Me.lblOpenOpportunities.Location = New System.Drawing.Point(325, 9)
        Me.lblOpenOpportunities.Name = "lblOpenOpportunities"
        Me.lblOpenOpportunities.Size = New System.Drawing.Size(114, 15)
        Me.lblOpenOpportunities.TabIndex = 2
        Me.lblOpenOpportunities.Text = "OpenOpportunities"
        '
        'lblInteractionsThisMonth
        '
        Me.lblInteractionsThisMonth.AutoSize = True
        Me.lblInteractionsThisMonth.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lblInteractionsThisMonth.Location = New System.Drawing.Point(138, 9)
        Me.lblInteractionsThisMonth.Name = "lblInteractionsThisMonth"
        Me.lblInteractionsThisMonth.Size = New System.Drawing.Size(133, 15)
        Me.lblInteractionsThisMonth.TabIndex = 1
        Me.lblInteractionsThisMonth.Text = "InteractionsThisMonth"
        '
        'lblActiveLeads
        '
        Me.lblActiveLeads.AutoSize = True
        Me.lblActiveLeads.BackColor = System.Drawing.Color.Lime
        Me.lblActiveLeads.Location = New System.Drawing.Point(6, 9)
        Me.lblActiveLeads.Name = "lblActiveLeads"
        Me.lblActiveLeads.Size = New System.Drawing.Size(73, 15)
        Me.lblActiveLeads.TabIndex = 0
        Me.lblActiveLeads.Text = "ActiveLeads"
        '
        'pnlActionButtons
        '
        Me.pnlActionButtons.Controls.Add(Me.btnSettings)
        Me.pnlActionButtons.Controls.Add(Me.btnAnalytics)
        Me.pnlActionButtons.Controls.Add(Me.btnContactLog)
        Me.pnlActionButtons.Controls.Add(Me.btnNewLead)
        Me.pnlActionButtons.Font = New System.Drawing.Font("Candara", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnlActionButtons.Location = New System.Drawing.Point(3, 364)
        Me.pnlActionButtons.Name = "pnlActionButtons"
        Me.pnlActionButtons.Size = New System.Drawing.Size(771, 46)
        Me.pnlActionButtons.TabIndex = 12
        '
        'btnSettings
        '
        Me.btnSettings.BackColor = System.Drawing.Color.Gray
        Me.btnSettings.Location = New System.Drawing.Point(561, 0)
        Me.btnSettings.Name = "btnSettings"
        Me.btnSettings.Size = New System.Drawing.Size(133, 23)
        Me.btnSettings.TabIndex = 3
        Me.btnSettings.Text = "Settings"
        Me.btnSettings.UseVisualStyleBackColor = False
        '
        'btnAnalytics
        '
        Me.btnAnalytics.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnAnalytics.Location = New System.Drawing.Point(333, 3)
        Me.btnAnalytics.Name = "btnAnalytics"
        Me.btnAnalytics.Size = New System.Drawing.Size(147, 23)
        Me.btnAnalytics.TabIndex = 2
        Me.btnAnalytics.Text = "Analytics"
        Me.btnAnalytics.UseVisualStyleBackColor = False
        '
        'btnContactLog
        '
        Me.btnContactLog.BackColor = System.Drawing.Color.Blue
        Me.btnContactLog.Location = New System.Drawing.Point(149, 3)
        Me.btnContactLog.Name = "btnContactLog"
        Me.btnContactLog.Size = New System.Drawing.Size(142, 23)
        Me.btnContactLog.TabIndex = 1
        Me.btnContactLog.Text = "ContactLog"
        Me.btnContactLog.UseVisualStyleBackColor = False
        '
        'btnNewLead
        '
        Me.btnNewLead.BackColor = System.Drawing.Color.Aqua
        Me.btnNewLead.Location = New System.Drawing.Point(0, 3)
        Me.btnNewLead.Name = "btnNewLead"
        Me.btnNewLead.Size = New System.Drawing.Size(119, 23)
        Me.btnNewLead.TabIndex = 0
        Me.btnNewLead.Text = "NewLead"
        Me.btnNewLead.UseVisualStyleBackColor = False
        '
        'pnlsalespipeline
        '
        Me.pnlsalespipeline.Controls.Add(Me.Button1)
        Me.pnlsalespipeline.Controls.Add(Me.Button2)
        Me.pnlsalespipeline.Controls.Add(Me.Button3)
        Me.pnlsalespipeline.Controls.Add(Me.Button6)
        Me.pnlsalespipeline.Controls.Add(Me.Button9)
        Me.pnlsalespipeline.Controls.Add(Me.Button8)
        Me.pnlsalespipeline.Controls.Add(Me.Button5)
        Me.pnlsalespipeline.Controls.Add(Me.Button7)
        Me.pnlsalespipeline.Controls.Add(Me.Button4)
        Me.pnlsalespipeline.Location = New System.Drawing.Point(0, 97)
        Me.pnlsalespipeline.Name = "pnlsalespipeline"
        Me.pnlsalespipeline.Size = New System.Drawing.Size(480, 231)
        Me.pnlsalespipeline.TabIndex = 14
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.Aqua
        Me.Button4.Location = New System.Drawing.Point(314, 48)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(132, 23)
        Me.Button4.TabIndex = 3
        Me.Button4.Text = "Initial Contact"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'Button7
        '
        Me.Button7.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Button7.Location = New System.Drawing.Point(0, 103)
        Me.Button7.Name = "Button7"
        Me.Button7.Size = New System.Drawing.Size(130, 23)
        Me.Button7.TabIndex = 6
        Me.Button7.Text = "Deal Closure"
        Me.Button7.UseVisualStyleBackColor = False
        '
        'Button5
        '
        Me.Button5.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Button5.Location = New System.Drawing.Point(161, 48)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(128, 23)
        Me.Button5.TabIndex = 4
        Me.Button5.Text = "Needs Analysis"
        Me.Button5.UseVisualStyleBackColor = False
        '
        'Button8
        '
        Me.Button8.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Button8.Location = New System.Drawing.Point(161, 103)
        Me.Button8.Name = "Button8"
        Me.Button8.Size = New System.Drawing.Size(122, 23)
        Me.Button8.TabIndex = 7
        Me.Button8.Text = "Past Sale Support"
        Me.Button8.UseVisualStyleBackColor = False
        '
        'Button9
        '
        Me.Button9.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Button9.Location = New System.Drawing.Point(314, 103)
        Me.Button9.Name = "Button9"
        Me.Button9.Size = New System.Drawing.Size(138, 23)
        Me.Button9.TabIndex = 8
        Me.Button9.Text = "Responding"
        Me.Button9.UseVisualStyleBackColor = False
        '
        'Button6
        '
        Me.Button6.BackColor = System.Drawing.Color.Olive
        Me.Button6.Location = New System.Drawing.Point(3, 48)
        Me.Button6.Name = "Button6"
        Me.Button6.Size = New System.Drawing.Size(138, 23)
        Me.Button6.TabIndex = 5
        Me.Button6.Text = "Proposal"
        Me.Button6.UseVisualStyleBackColor = False
        '
        'Button3
        '
        Me.Button3.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Button3.Location = New System.Drawing.Point(314, 3)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(143, 23)
        Me.Button3.TabIndex = 2
        Me.Button3.Text = "Lead Assignment"
        Me.Button3.UseVisualStyleBackColor = False
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.Color.Yellow
        Me.Button2.Location = New System.Drawing.Point(161, 3)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(130, 23)
        Me.Button2.TabIndex = 1
        Me.Button2.Text = "Lead Qualification"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Button1.Location = New System.Drawing.Point(3, 3)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(135, 23)
        Me.Button1.TabIndex = 0
        Me.Button1.Text = "Lead Generation"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.Chart1)
        Me.Panel1.Location = New System.Drawing.Point(494, 100)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(277, 191)
        Me.Panel1.TabIndex = 15
        '
        'Chart1
        '
        ChartArea2.Name = "ChartArea1"
        Me.Chart1.ChartAreas.Add(ChartArea2)
        Legend2.Name = "Legend1"
        Me.Chart1.Legends.Add(Legend2)
        Me.Chart1.Location = New System.Drawing.Point(3, 15)
        Me.Chart1.Name = "Chart1"
        Series2.ChartArea = "ChartArea1"
        Series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie
        Series2.Legend = "Legend1"
        Series2.Name = "Series1"
        Me.Chart1.Series.Add(Series2)
        Me.Chart1.Size = New System.Drawing.Size(255, 164)
        Me.Chart1.TabIndex = 0
        Me.Chart1.Text = "Chart1"
        '
        'ProgressBar1
        '
        Me.ProgressBar1.Location = New System.Drawing.Point(517, 297)
        Me.ProgressBar1.Name = "ProgressBar1"
        Me.ProgressBar1.Size = New System.Drawing.Size(235, 23)
        Me.ProgressBar1.TabIndex = 1
        '
        'ProgressBar2
        '
        Me.ProgressBar2.Location = New System.Drawing.Point(517, 335)
        Me.ProgressBar2.Name = "ProgressBar2"
        Me.ProgressBar2.Size = New System.Drawing.Size(235, 23)
        Me.ProgressBar2.TabIndex = 2
        '
        'crmDashboardFrm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(795, 432)
        Me.Controls.Add(Me.ProgressBar1)
        Me.Controls.Add(Me.ProgressBar2)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.pnlsalespipeline)
        Me.Controls.Add(Me.pnlActionButtons)
        Me.Controls.Add(Me.pnlCRMOverview)
        Me.Name = "crmDashboardFrm"
        Me.Text = "CRM DASHBOARD"
        Me.pnlCRMOverview.ResumeLayout(False)
        Me.pnlCRMOverview.PerformLayout()
        Me.pnlActionButtons.ResumeLayout(False)
        Me.pnlsalespipeline.ResumeLayout(False)
        Me.Panel1.ResumeLayout(False)
        CType(Me.Chart1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlCRMOverview As Panel
    Friend WithEvents lblTopLeadSource As Label
    Friend WithEvents lblLeadConversionRate As Label
    Friend WithEvents lblOpenOpportunities As Label
    Friend WithEvents lblInteractionsThisMonth As Label
    Friend WithEvents lblActiveLeads As Label
    Friend WithEvents pnlActionButtons As Panel
    Friend WithEvents btnSettings As Button
    Friend WithEvents btnAnalytics As Button
    Friend WithEvents btnContactLog As Button
    Friend WithEvents btnNewLead As Button
    Friend WithEvents pnlsalespipeline As Panel
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button6 As Button
    Friend WithEvents Button9 As Button
    Friend WithEvents Button8 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents Button7 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Chart1 As DataVisualization.Charting.Chart
    Friend WithEvents ProgressBar1 As ProgressBar
    Friend WithEvents ProgressBar2 As ProgressBar
End Class
