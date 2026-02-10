<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class crmdashboard
    Inherits System.Windows.Forms.Form

    'Form overrides dispose to clean up the component list.
    <System.Diagnostics.DebuggerNonUserCode()> _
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
    <System.Diagnostics.DebuggerStepThrough()> _
    Private Sub InitializeComponent()
        Dim ChartArea4 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend4 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series4 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Me.lblActiveLeads = New System.Windows.Forms.Label()
        Me.lblInteractionThisMonth = New System.Windows.Forms.Label()
        Me.lblOpenOppotunities = New System.Windows.Forms.Label()
        Me.lblTopLeadSource = New System.Windows.Forms.Label()
        Me.pnlCRMOverview = New System.Windows.Forms.Panel()
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblLeadConversionRate = New System.Windows.Forms.Label()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Button9 = New System.Windows.Forms.Button()
        Me.Button8 = New System.Windows.Forms.Button()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.Button6 = New System.Windows.Forms.Button()
        Me.Button7 = New System.Windows.Forms.Button()
        Me.Chart1 = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.pnlActionButtons = New System.Windows.Forms.Panel()
        Me.btnSettings = New System.Windows.Forms.Button()
        Me.btnContactLog = New System.Windows.Forms.Button()
        Me.btnNewLead = New System.Windows.Forms.Button()
        Me.btnAnalytics = New System.Windows.Forms.Button()
        Me.Panel4 = New System.Windows.Forms.Panel()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.ProgressBar1 = New System.Windows.Forms.ProgressBar()
        Me.ProgressBar2 = New System.Windows.Forms.ProgressBar()
        Me.pnlCRMOverview.SuspendLayout()
        Me.Panel2.SuspendLayout()
        CType(Me.Chart1, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.pnlActionButtons.SuspendLayout()
        Me.Panel4.SuspendLayout()
        Me.SuspendLayout()
        '
        'lblActiveLeads
        '
        Me.lblActiveLeads.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lblActiveLeads.Location = New System.Drawing.Point(7, 24)
        Me.lblActiveLeads.Name = "lblActiveLeads"
        Me.lblActiveLeads.Size = New System.Drawing.Size(76, 64)
        Me.lblActiveLeads.TabIndex = 0
        Me.lblActiveLeads.Text = "Active Leads"
        '
        'lblInteractionThisMonth
        '
        Me.lblInteractionThisMonth.BackColor = System.Drawing.Color.Yellow
        Me.lblInteractionThisMonth.Location = New System.Drawing.Point(98, 28)
        Me.lblInteractionThisMonth.Name = "lblInteractionThisMonth"
        Me.lblInteractionThisMonth.Size = New System.Drawing.Size(134, 63)
        Me.lblInteractionThisMonth.TabIndex = 1
        Me.lblInteractionThisMonth.Text = "Interaction This Month"
        '
        'lblOpenOppotunities
        '
        Me.lblOpenOppotunities.BackColor = System.Drawing.Color.Lime
        Me.lblOpenOppotunities.Font = New System.Drawing.Font("Arial Narrow", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOpenOppotunities.Location = New System.Drawing.Point(252, 25)
        Me.lblOpenOppotunities.Name = "lblOpenOppotunities"
        Me.lblOpenOppotunities.Size = New System.Drawing.Size(112, 63)
        Me.lblOpenOppotunities.TabIndex = 3
        Me.lblOpenOppotunities.Text = "Open Oppotunities"
        '
        'lblTopLeadSource
        '
        Me.lblTopLeadSource.BackColor = System.Drawing.Color.Aqua
        Me.lblTopLeadSource.Location = New System.Drawing.Point(527, 28)
        Me.lblTopLeadSource.Name = "lblTopLeadSource"
        Me.lblTopLeadSource.Size = New System.Drawing.Size(98, 60)
        Me.lblTopLeadSource.TabIndex = 4
        Me.lblTopLeadSource.Text = "Top Lead Source"
        '
        'pnlCRMOverview
        '
        Me.pnlCRMOverview.BackColor = System.Drawing.Color.White
        Me.pnlCRMOverview.Controls.Add(Me.Label9)
        Me.pnlCRMOverview.Controls.Add(Me.Label8)
        Me.pnlCRMOverview.Controls.Add(Me.Label7)
        Me.pnlCRMOverview.Controls.Add(Me.Label1)
        Me.pnlCRMOverview.Controls.Add(Me.lblLeadConversionRate)
        Me.pnlCRMOverview.Controls.Add(Me.Label6)
        Me.pnlCRMOverview.Controls.Add(Me.Label5)
        Me.pnlCRMOverview.Controls.Add(Me.lblActiveLeads)
        Me.pnlCRMOverview.Controls.Add(Me.lblTopLeadSource)
        Me.pnlCRMOverview.Controls.Add(Me.lblInteractionThisMonth)
        Me.pnlCRMOverview.Controls.Add(Me.lblOpenOppotunities)
        Me.pnlCRMOverview.Font = New System.Drawing.Font("Arial Narrow", 12.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnlCRMOverview.Location = New System.Drawing.Point(5, 2)
        Me.pnlCRMOverview.Name = "pnlCRMOverview"
        Me.pnlCRMOverview.Size = New System.Drawing.Size(641, 94)
        Me.pnlCRMOverview.TabIndex = 5
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Font = New System.Drawing.Font("Candara", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label1.Location = New System.Drawing.Point(3, 7)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(103, 18)
        Me.Label1.TabIndex = 14
        Me.Label1.Text = "CRM Overview"
        '
        'lblLeadConversionRate
        '
        Me.lblLeadConversionRate.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.lblLeadConversionRate.Location = New System.Drawing.Point(384, 25)
        Me.lblLeadConversionRate.Name = "lblLeadConversionRate"
        Me.lblLeadConversionRate.Size = New System.Drawing.Size(126, 63)
        Me.lblLeadConversionRate.TabIndex = 13
        Me.lblLeadConversionRate.Text = "Lead Conversion Rate"
        '
        'Panel2
        '
        Me.Panel2.BackColor = System.Drawing.Color.White
        Me.Panel2.Controls.Add(Me.Label2)
        Me.Panel2.Controls.Add(Me.Button9)
        Me.Panel2.Controls.Add(Me.Button8)
        Me.Panel2.Controls.Add(Me.Button1)
        Me.Panel2.Controls.Add(Me.Button2)
        Me.Panel2.Controls.Add(Me.Button3)
        Me.Panel2.Controls.Add(Me.Button4)
        Me.Panel2.Controls.Add(Me.Button5)
        Me.Panel2.Controls.Add(Me.Button6)
        Me.Panel2.Controls.Add(Me.Button7)
        Me.Panel2.Font = New System.Drawing.Font("Arial Narrow", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel2.Location = New System.Drawing.Point(5, 102)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(416, 199)
        Me.Panel2.TabIndex = 5
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Font = New System.Drawing.Font("Candara", 11.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label2.Location = New System.Drawing.Point(13, 17)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(96, 18)
        Me.Label2.TabIndex = 9
        Me.Label2.Text = "Sales Pipeline"
        '
        'Button9
        '
        Me.Button9.BackColor = System.Drawing.Color.Transparent
        Me.Button9.Location = New System.Drawing.Point(271, 134)
        Me.Button9.Name = "Button9"
        Me.Button9.Size = New System.Drawing.Size(129, 39)
        Me.Button9.TabIndex = 8
        Me.Button9.Text = "Reporting"
        Me.Button9.UseVisualStyleBackColor = False
        '
        'Button8
        '
        Me.Button8.BackColor = System.Drawing.Color.Transparent
        Me.Button8.Location = New System.Drawing.Point(271, 85)
        Me.Button8.Name = "Button8"
        Me.Button8.Size = New System.Drawing.Size(129, 43)
        Me.Button8.TabIndex = 7
        Me.Button8.Text = "Proposal"
        Me.Button8.UseVisualStyleBackColor = False
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.Transparent
        Me.Button1.Location = New System.Drawing.Point(16, 38)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(122, 40)
        Me.Button1.TabIndex = 0
        Me.Button1.Text = "Lead Generation"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.Color.Transparent
        Me.Button2.Location = New System.Drawing.Point(16, 84)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(122, 43)
        Me.Button2.TabIndex = 1
        Me.Button2.Text = "Initial Contact"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'Button3
        '
        Me.Button3.BackColor = System.Drawing.Color.Transparent
        Me.Button3.Location = New System.Drawing.Point(16, 134)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(122, 39)
        Me.Button3.TabIndex = 2
        Me.Button3.Text = "Deal Closer"
        Me.Button3.UseVisualStyleBackColor = False
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.Transparent
        Me.Button4.Location = New System.Drawing.Point(144, 38)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(121, 40)
        Me.Button4.TabIndex = 3
        Me.Button4.Text = "Lead Qualification"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'Button5
        '
        Me.Button5.BackColor = System.Drawing.Color.Transparent
        Me.Button5.Location = New System.Drawing.Point(144, 85)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(121, 42)
        Me.Button5.TabIndex = 4
        Me.Button5.Text = "Needs Analysis"
        Me.Button5.UseVisualStyleBackColor = False
        '
        'Button6
        '
        Me.Button6.BackColor = System.Drawing.Color.Transparent
        Me.Button6.Location = New System.Drawing.Point(144, 133)
        Me.Button6.Name = "Button6"
        Me.Button6.Size = New System.Drawing.Size(121, 39)
        Me.Button6.TabIndex = 5
        Me.Button6.Text = "Past Sales Support"
        Me.Button6.UseVisualStyleBackColor = False
        '
        'Button7
        '
        Me.Button7.BackColor = System.Drawing.Color.Transparent
        Me.Button7.Location = New System.Drawing.Point(271, 38)
        Me.Button7.Name = "Button7"
        Me.Button7.Size = New System.Drawing.Size(129, 40)
        Me.Button7.TabIndex = 6
        Me.Button7.Text = "Lead assignment"
        Me.Button7.UseVisualStyleBackColor = False
        '
        'Chart1
        '
        ChartArea4.Name = "ChartArea1"
        Me.Chart1.ChartAreas.Add(ChartArea4)
        Legend4.Name = "Legend1"
        Me.Chart1.Legends.Add(Legend4)
        Me.Chart1.Location = New System.Drawing.Point(3, 6)
        Me.Chart1.Name = "Chart1"
        Series4.ChartArea = "ChartArea1"
        Series4.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie
        Series4.Legend = "Legend1"
        Series4.Name = "Series1"
        Me.Chart1.Series.Add(Series4)
        Me.Chart1.Size = New System.Drawing.Size(213, 170)
        Me.Chart1.TabIndex = 11
        Me.Chart1.Text = "Chart1"
        '
        'pnlActionButtons
        '
        Me.pnlActionButtons.BackColor = System.Drawing.Color.White
        Me.pnlActionButtons.Controls.Add(Me.btnSettings)
        Me.pnlActionButtons.Controls.Add(Me.btnContactLog)
        Me.pnlActionButtons.Controls.Add(Me.btnNewLead)
        Me.pnlActionButtons.Controls.Add(Me.btnAnalytics)
        Me.pnlActionButtons.Font = New System.Drawing.Font("Arial Narrow", 9.75!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnlActionButtons.Location = New System.Drawing.Point(5, 307)
        Me.pnlActionButtons.Name = "pnlActionButtons"
        Me.pnlActionButtons.Size = New System.Drawing.Size(416, 79)
        Me.pnlActionButtons.TabIndex = 0
        '
        'btnSettings
        '
        Me.btnSettings.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnSettings.Location = New System.Drawing.Point(304, 27)
        Me.btnSettings.Name = "btnSettings"
        Me.btnSettings.Size = New System.Drawing.Size(96, 42)
        Me.btnSettings.TabIndex = 11
        Me.btnSettings.Text = "Settings"
        Me.btnSettings.UseVisualStyleBackColor = False
        '
        'btnContactLog
        '
        Me.btnContactLog.BackColor = System.Drawing.Color.Yellow
        Me.btnContactLog.Location = New System.Drawing.Point(92, 27)
        Me.btnContactLog.Name = "btnContactLog"
        Me.btnContactLog.Size = New System.Drawing.Size(96, 42)
        Me.btnContactLog.TabIndex = 9
        Me.btnContactLog.Text = "Contact Log"
        Me.btnContactLog.UseVisualStyleBackColor = False
        '
        'btnNewLead
        '
        Me.btnNewLead.BackColor = System.Drawing.Color.Lime
        Me.btnNewLead.Location = New System.Drawing.Point(0, 27)
        Me.btnNewLead.Name = "btnNewLead"
        Me.btnNewLead.Size = New System.Drawing.Size(86, 42)
        Me.btnNewLead.TabIndex = 10
        Me.btnNewLead.Text = "New Lead"
        Me.btnNewLead.UseVisualStyleBackColor = False
        '
        'btnAnalytics
        '
        Me.btnAnalytics.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnAnalytics.Location = New System.Drawing.Point(194, 27)
        Me.btnAnalytics.Name = "btnAnalytics"
        Me.btnAnalytics.Size = New System.Drawing.Size(104, 42)
        Me.btnAnalytics.TabIndex = 9
        Me.btnAnalytics.Text = "Analytics"
        Me.btnAnalytics.UseVisualStyleBackColor = False
        '
        'Panel4
        '
        Me.Panel4.Controls.Add(Me.Chart1)
        Me.Panel4.Location = New System.Drawing.Point(427, 102)
        Me.Panel4.Name = "Panel4"
        Me.Panel4.Size = New System.Drawing.Size(219, 176)
        Me.Panel4.TabIndex = 12
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(428, 285)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(87, 13)
        Me.Label3.TabIndex = 10
        Me.Label3.Text = "Lead Conversion"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(427, 327)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(88, 13)
        Me.Label4.TabIndex = 11
        Me.Label4.Text = "Pipeline Progress"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Label5.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(13, 64)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(28, 15)
        Me.Label5.TabIndex = 15
        Me.Label5.Text = "140"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label6.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(167, 64)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(21, 15)
        Me.Label6.TabIndex = 16
        Me.Label6.Text = "50"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label7.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label7.Location = New System.Drawing.Point(283, 64)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(21, 15)
        Me.Label7.TabIndex = 17
        Me.Label7.Text = "13"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Label8.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label8.Location = New System.Drawing.Point(425, 64)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(32, 15)
        Me.Label8.TabIndex = 18
        Me.Label8.Text = "30%"
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer))
        Me.Label9.Font = New System.Drawing.Font("Microsoft Sans Serif", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(551, 64)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(21, 15)
        Me.Label9.TabIndex = 19
        Me.Label9.Text = "40"
        '
        'ProgressBar1
        '
        Me.ProgressBar1.BackColor = System.Drawing.Color.White
        Me.ProgressBar1.Location = New System.Drawing.Point(427, 301)
        Me.ProgressBar1.Name = "ProgressBar1"
        Me.ProgressBar1.Size = New System.Drawing.Size(219, 23)
        Me.ProgressBar1.Style = System.Windows.Forms.ProgressBarStyle.Marquee
        Me.ProgressBar1.TabIndex = 13
        '
        'ProgressBar2
        '
        Me.ProgressBar2.Location = New System.Drawing.Point(427, 343)
        Me.ProgressBar2.Name = "ProgressBar2"
        Me.ProgressBar2.Size = New System.Drawing.Size(216, 23)
        Me.ProgressBar2.Style = System.Windows.Forms.ProgressBarStyle.Marquee
        Me.ProgressBar2.TabIndex = 14
        '
        'crmdashboard
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.Color.LightGray
        Me.ClientSize = New System.Drawing.Size(684, 402)
        Me.Controls.Add(Me.ProgressBar2)
        Me.Controls.Add(Me.ProgressBar1)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Panel4)
        Me.Controls.Add(Me.pnlActionButtons)
        Me.Controls.Add(Me.Panel2)
        Me.Controls.Add(Me.pnlCRMOverview)
        Me.Name = "crmdashboard"
        Me.Text = "Crm Dashboard"
        Me.pnlCRMOverview.ResumeLayout(False)
        Me.pnlCRMOverview.PerformLayout()
        Me.Panel2.ResumeLayout(False)
        Me.Panel2.PerformLayout()
        CType(Me.Chart1, System.ComponentModel.ISupportInitialize).EndInit()
        Me.pnlActionButtons.ResumeLayout(False)
        Me.Panel4.ResumeLayout(False)
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lblActiveLeads As Label
    Friend WithEvents lblInteractionThisMonth As Label
    Friend WithEvents lblOpenOppotunities As Label
    Friend WithEvents lblTopLeadSource As Label
    Friend WithEvents pnlCRMOverview As Panel
    Friend WithEvents Panel2 As Panel
    Friend WithEvents Chart1 As DataVisualization.Charting.Chart
    Friend WithEvents Button9 As Button
    Friend WithEvents Button8 As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents Button6 As Button
    Friend WithEvents Button7 As Button
    Friend WithEvents pnlActionButtons As Panel
    Friend WithEvents btnContactLog As Button
    Friend WithEvents btnNewLead As Button
    Friend WithEvents btnAnalytics As Button
    Friend WithEvents btnSettings As Button
    Friend WithEvents Panel4 As Panel
    Friend WithEvents lblLeadConversionRate As Label
    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents ProgressBar1 As ProgressBar
    Friend WithEvents ProgressBar2 As ProgressBar
End Class
