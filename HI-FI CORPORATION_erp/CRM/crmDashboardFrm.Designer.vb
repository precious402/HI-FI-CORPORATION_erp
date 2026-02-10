<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class crmDashboardFrm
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
        Me.pnlCRMOverview = New System.Windows.Forms.Panel()
        Me.lblActiveLeads = New System.Windows.Forms.Label()
        Me.lblInteractionsThisMonth = New System.Windows.Forms.Label()
        Me.lblOpenOpportunities = New System.Windows.Forms.Label()
        Me.lblLeadConversionRate = New System.Windows.Forms.Label()
        Me.lblTopLeadSource = New System.Windows.Forms.Label()
        Me.Panel1 = New System.Windows.Forms.Panel()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.Button2 = New System.Windows.Forms.Button()
        Me.Button3 = New System.Windows.Forms.Button()
        Me.Button4 = New System.Windows.Forms.Button()
        Me.Button5 = New System.Windows.Forms.Button()
        Me.Button6 = New System.Windows.Forms.Button()
        Me.Button7 = New System.Windows.Forms.Button()
        Me.Button8 = New System.Windows.Forms.Button()
        Me.Button9 = New System.Windows.Forms.Button()
        Me.Splitter1 = New System.Windows.Forms.Splitter()
        Me.Splitter2 = New System.Windows.Forms.Splitter()
        Me.Panel2 = New System.Windows.Forms.Panel()
        Me.pnlActionButtons = New System.Windows.Forms.Panel()
        Me.btnNewLead = New System.Windows.Forms.Button()
        Me.btnContactLog = New System.Windows.Forms.Button()
        Me.btnAnalytics = New System.Windows.Forms.Button()
        Me.btnSettings = New System.Windows.Forms.Button()
        Me.ProgressBar1 = New System.Windows.Forms.ProgressBar()
        Me.ProgressBar2 = New System.Windows.Forms.ProgressBar()
        Me.pnlCRMOverview.SuspendLayout()
        Me.Panel1.SuspendLayout()
        Me.pnlActionButtons.SuspendLayout()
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
        Me.pnlCRMOverview.Size = New System.Drawing.Size(659, 77)
        Me.pnlCRMOverview.TabIndex = 0
        '
        'lblActiveLeads
        '
        Me.lblActiveLeads.AutoSize = True
        Me.lblActiveLeads.BackColor = System.Drawing.Color.Transparent
        Me.lblActiveLeads.Location = New System.Drawing.Point(3, 28)
        Me.lblActiveLeads.Name = "lblActiveLeads"
        Me.lblActiveLeads.Size = New System.Drawing.Size(73, 15)
        Me.lblActiveLeads.TabIndex = 0
        Me.lblActiveLeads.Text = "ActiveLeads"
        '
        'lblInteractionsThisMonth
        '
        Me.lblInteractionsThisMonth.AutoSize = True
        Me.lblInteractionsThisMonth.BackColor = System.Drawing.Color.WhiteSmoke
        Me.lblInteractionsThisMonth.Location = New System.Drawing.Point(108, 28)
        Me.lblInteractionsThisMonth.Name = "lblInteractionsThisMonth"
        Me.lblInteractionsThisMonth.Size = New System.Drawing.Size(133, 15)
        Me.lblInteractionsThisMonth.TabIndex = 1
        Me.lblInteractionsThisMonth.Text = "InteractionsThisMonth"
        '
        'lblOpenOpportunities
        '
        Me.lblOpenOpportunities.AutoSize = True
        Me.lblOpenOpportunities.BackColor = System.Drawing.Color.WhiteSmoke
        Me.lblOpenOpportunities.Location = New System.Drawing.Point(245, 28)
        Me.lblOpenOpportunities.Name = "lblOpenOpportunities"
        Me.lblOpenOpportunities.Size = New System.Drawing.Size(114, 15)
        Me.lblOpenOpportunities.TabIndex = 2
        Me.lblOpenOpportunities.Text = "OpenOpportunities"
        '
        'lblLeadConversionRate
        '
        Me.lblLeadConversionRate.AutoSize = True
        Me.lblLeadConversionRate.BackColor = System.Drawing.Color.WhiteSmoke
        Me.lblLeadConversionRate.Location = New System.Drawing.Point(390, 28)
        Me.lblLeadConversionRate.Name = "lblLeadConversionRate"
        Me.lblLeadConversionRate.Size = New System.Drawing.Size(120, 15)
        Me.lblLeadConversionRate.TabIndex = 3
        Me.lblLeadConversionRate.Text = "LeadConversionRate"
        '
        'lblTopLeadSource
        '
        Me.lblTopLeadSource.AutoSize = True
        Me.lblTopLeadSource.BackColor = System.Drawing.Color.WhiteSmoke
        Me.lblTopLeadSource.Location = New System.Drawing.Point(551, 28)
        Me.lblTopLeadSource.Name = "lblTopLeadSource"
        Me.lblTopLeadSource.Size = New System.Drawing.Size(92, 15)
        Me.lblTopLeadSource.TabIndex = 4
        Me.lblTopLeadSource.Text = "TopLeadSource"
        '
        'Panel1
        '
        Me.Panel1.Controls.Add(Me.ProgressBar1)
        Me.Panel1.Controls.Add(Me.ProgressBar2)
        Me.Panel1.Controls.Add(Me.Panel2)
        Me.Panel1.Controls.Add(Me.Splitter2)
        Me.Panel1.Controls.Add(Me.Splitter1)
        Me.Panel1.Controls.Add(Me.Button9)
        Me.Panel1.Controls.Add(Me.Button8)
        Me.Panel1.Controls.Add(Me.Button7)
        Me.Panel1.Controls.Add(Me.Button6)
        Me.Panel1.Controls.Add(Me.Button5)
        Me.Panel1.Controls.Add(Me.Button4)
        Me.Panel1.Controls.Add(Me.Button3)
        Me.Panel1.Controls.Add(Me.Button2)
        Me.Panel1.Controls.Add(Me.Button1)
        Me.Panel1.Font = New System.Drawing.Font("Candara", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Panel1.Location = New System.Drawing.Point(0, 83)
        Me.Panel1.Name = "Panel1"
        Me.Panel1.Size = New System.Drawing.Size(805, 262)
        Me.Panel1.TabIndex = 5
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Button1.Location = New System.Drawing.Point(0, 0)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(135, 23)
        Me.Button1.TabIndex = 0
        Me.Button1.Text = "Lead Generation"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'Button2
        '
        Me.Button2.BackColor = System.Drawing.Color.Yellow
        Me.Button2.Location = New System.Drawing.Point(141, 0)
        Me.Button2.Name = "Button2"
        Me.Button2.Size = New System.Drawing.Size(130, 23)
        Me.Button2.TabIndex = 1
        Me.Button2.Text = "Lead Qualification"
        Me.Button2.UseVisualStyleBackColor = False
        '
        'Button3
        '
        Me.Button3.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Button3.Location = New System.Drawing.Point(277, 0)
        Me.Button3.Name = "Button3"
        Me.Button3.Size = New System.Drawing.Size(135, 23)
        Me.Button3.TabIndex = 2
        Me.Button3.Text = "Lead Assignment"
        Me.Button3.UseVisualStyleBackColor = False
        '
        'Button4
        '
        Me.Button4.BackColor = System.Drawing.Color.Aqua
        Me.Button4.Location = New System.Drawing.Point(418, 0)
        Me.Button4.Name = "Button4"
        Me.Button4.Size = New System.Drawing.Size(132, 23)
        Me.Button4.TabIndex = 3
        Me.Button4.Text = "Initial Contact"
        Me.Button4.UseVisualStyleBackColor = False
        '
        'Button5
        '
        Me.Button5.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Button5.Location = New System.Drawing.Point(556, 0)
        Me.Button5.Name = "Button5"
        Me.Button5.Size = New System.Drawing.Size(128, 23)
        Me.Button5.TabIndex = 4
        Me.Button5.Text = "Needs Analysis"
        Me.Button5.UseVisualStyleBackColor = False
        '
        'Button6
        '
        Me.Button6.BackColor = System.Drawing.Color.Olive
        Me.Button6.Location = New System.Drawing.Point(12, 45)
        Me.Button6.Name = "Button6"
        Me.Button6.Size = New System.Drawing.Size(111, 23)
        Me.Button6.TabIndex = 5
        Me.Button6.Text = "Proposal"
        Me.Button6.UseVisualStyleBackColor = False
        '
        'Button7
        '
        Me.Button7.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Button7.Location = New System.Drawing.Point(129, 45)
        Me.Button7.Name = "Button7"
        Me.Button7.Size = New System.Drawing.Size(130, 23)
        Me.Button7.TabIndex = 6
        Me.Button7.Text = "Deal Closure"
        Me.Button7.UseVisualStyleBackColor = False
        '
        'Button8
        '
        Me.Button8.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.Button8.Location = New System.Drawing.Point(265, 45)
        Me.Button8.Name = "Button8"
        Me.Button8.Size = New System.Drawing.Size(122, 23)
        Me.Button8.TabIndex = 7
        Me.Button8.Text = "Past Sale Support"
        Me.Button8.UseVisualStyleBackColor = False
        '
        'Button9
        '
        Me.Button9.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Button9.Location = New System.Drawing.Point(393, 45)
        Me.Button9.Name = "Button9"
        Me.Button9.Size = New System.Drawing.Size(138, 23)
        Me.Button9.TabIndex = 8
        Me.Button9.Text = "Responding"
        Me.Button9.UseVisualStyleBackColor = False
        '
        'Splitter1
        '
        Me.Splitter1.Location = New System.Drawing.Point(0, 0)
        Me.Splitter1.Name = "Splitter1"
        Me.Splitter1.Size = New System.Drawing.Size(3, 262)
        Me.Splitter1.TabIndex = 9
        Me.Splitter1.TabStop = False
        '
        'Splitter2
        '
        Me.Splitter2.Location = New System.Drawing.Point(3, 0)
        Me.Splitter2.Name = "Splitter2"
        Me.Splitter2.Size = New System.Drawing.Size(3, 262)
        Me.Splitter2.TabIndex = 10
        Me.Splitter2.TabStop = False
        '
        'Panel2
        '
        Me.Panel2.Location = New System.Drawing.Point(542, 45)
        Me.Panel2.Name = "Panel2"
        Me.Panel2.Size = New System.Drawing.Size(229, 148)
        Me.Panel2.TabIndex = 11
        '
        'pnlActionButtons
        '
        Me.pnlActionButtons.Controls.Add(Me.btnSettings)
        Me.pnlActionButtons.Controls.Add(Me.btnAnalytics)
        Me.pnlActionButtons.Controls.Add(Me.btnContactLog)
        Me.pnlActionButtons.Controls.Add(Me.btnNewLead)
        Me.pnlActionButtons.Font = New System.Drawing.Font("Candara", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnlActionButtons.Location = New System.Drawing.Point(0, 351)
        Me.pnlActionButtons.Name = "pnlActionButtons"
        Me.pnlActionButtons.Size = New System.Drawing.Size(611, 100)
        Me.pnlActionButtons.TabIndex = 12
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
        'btnContactLog
        '
        Me.btnContactLog.BackColor = System.Drawing.Color.Blue
        Me.btnContactLog.Location = New System.Drawing.Point(125, 3)
        Me.btnContactLog.Name = "btnContactLog"
        Me.btnContactLog.Size = New System.Drawing.Size(142, 23)
        Me.btnContactLog.TabIndex = 1
        Me.btnContactLog.Text = "ContactLog"
        Me.btnContactLog.UseVisualStyleBackColor = False
        '
        'btnAnalytics
        '
        Me.btnAnalytics.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnAnalytics.Location = New System.Drawing.Point(282, 3)
        Me.btnAnalytics.Name = "btnAnalytics"
        Me.btnAnalytics.Size = New System.Drawing.Size(147, 23)
        Me.btnAnalytics.TabIndex = 2
        Me.btnAnalytics.Text = "Analytics"
        Me.btnAnalytics.UseVisualStyleBackColor = False
        '
        'btnSettings
        '
        Me.btnSettings.BackColor = System.Drawing.Color.Gray
        Me.btnSettings.Location = New System.Drawing.Point(454, 3)
        Me.btnSettings.Name = "btnSettings"
        Me.btnSettings.Size = New System.Drawing.Size(133, 23)
        Me.btnSettings.TabIndex = 3
        Me.btnSettings.Text = "Settings"
        Me.btnSettings.UseVisualStyleBackColor = False
        '
        'ProgressBar1
        '
        Me.ProgressBar1.Location = New System.Drawing.Point(556, 228)
        Me.ProgressBar1.Name = "ProgressBar1"
        Me.ProgressBar1.Size = New System.Drawing.Size(199, 23)
        Me.ProgressBar1.TabIndex = 0
        '
        'ProgressBar2
        '
        Me.ProgressBar2.Location = New System.Drawing.Point(556, 199)
        Me.ProgressBar2.Name = "ProgressBar2"
        Me.ProgressBar2.Size = New System.Drawing.Size(199, 23)
        Me.ProgressBar2.TabIndex = 1
        '
        'crmDashboardFrm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(795, 544)
        Me.Controls.Add(Me.pnlActionButtons)
        Me.Controls.Add(Me.Panel1)
        Me.Controls.Add(Me.pnlCRMOverview)
        Me.Name = "crmDashboardFrm"
        Me.Text = "CRM DASHBOARD"
        Me.pnlCRMOverview.ResumeLayout(False)
        Me.pnlCRMOverview.PerformLayout()
        Me.Panel1.ResumeLayout(False)
        Me.pnlActionButtons.ResumeLayout(False)
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlCRMOverview As Panel
    Friend WithEvents lblTopLeadSource As Label
    Friend WithEvents lblLeadConversionRate As Label
    Friend WithEvents lblOpenOpportunities As Label
    Friend WithEvents lblInteractionsThisMonth As Label
    Friend WithEvents lblActiveLeads As Label
    Friend WithEvents Panel1 As Panel
    Friend WithEvents Button9 As Button
    Friend WithEvents Button8 As Button
    Friend WithEvents Button7 As Button
    Friend WithEvents Button6 As Button
    Friend WithEvents Button5 As Button
    Friend WithEvents Button4 As Button
    Friend WithEvents Button3 As Button
    Friend WithEvents Button2 As Button
    Friend WithEvents Button1 As Button
    Friend WithEvents Splitter2 As Splitter
    Friend WithEvents Splitter1 As Splitter
    Friend WithEvents Panel2 As Panel
    Friend WithEvents pnlActionButtons As Panel
    Friend WithEvents btnSettings As Button
    Friend WithEvents btnAnalytics As Button
    Friend WithEvents btnContactLog As Button
    Friend WithEvents btnNewLead As Button
    Friend WithEvents ProgressBar1 As ProgressBar
    Friend WithEvents ProgressBar2 As ProgressBar
End Class
