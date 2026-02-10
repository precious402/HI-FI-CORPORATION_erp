<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()>
Partial Class Inventory_Dashboard_frm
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
        Dim ChartArea1 As System.Windows.Forms.DataVisualization.Charting.ChartArea = New System.Windows.Forms.DataVisualization.Charting.ChartArea()
        Dim Legend1 As System.Windows.Forms.DataVisualization.Charting.Legend = New System.Windows.Forms.DataVisualization.Charting.Legend()
        Dim Series1 As System.Windows.Forms.DataVisualization.Charting.Series = New System.Windows.Forms.DataVisualization.Charting.Series()
        Me.pnlKPIs = New System.Windows.Forms.Panel()
        Me.Label10 = New System.Windows.Forms.Label()
        Me.Label11 = New System.Windows.Forms.Label()
        Me.Label12 = New System.Windows.Forms.Label()
        Me.Label13 = New System.Windows.Forms.Label()
        Me.lblPendingReceipts = New System.Windows.Forms.Label()
        Me.lblTotalSKUs = New System.Windows.Forms.Label()
        Me.lblLowStockItems = New System.Windows.Forms.Label()
        Me.lblTotalStockValue = New System.Windows.Forms.Label()
        Me.pnlActions = New System.Windows.Forms.Panel()
        Me.Label9 = New System.Windows.Forms.Label()
        Me.btnOverview = New System.Windows.Forms.Button()
        Me.btnProducts = New System.Windows.Forms.Button()
        Me.btnStockMovements = New System.Windows.Forms.Button()
        Me.btnSuppliers = New System.Windows.Forms.Button()
        Me.btnAdjustStock = New System.Windows.Forms.Button()
        Me.pnlNavButtons = New System.Windows.Forms.Panel()
        Me.Button1 = New System.Windows.Forms.Button()
        Me.btnAdjustStockNav = New System.Windows.Forms.Button()
        Me.btnSuppliersNav = New System.Windows.Forms.Button()
        Me.btnStockMovementsNav = New System.Windows.Forms.Button()
        Me.btnManageProductNav = New System.Windows.Forms.Button()
        Me.btnOverviewNav = New System.Windows.Forms.Button()
        Me.pnlCharts = New System.Windows.Forms.Panel()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.lblOnHandValue = New System.Windows.Forms.Label()
        Me.lblAvgDaysToStock = New System.Windows.Forms.Label()
        Me.chartStockDistribution = New System.Windows.Forms.DataVisualization.Charting.Chart()
        Me.pnlKPIs.SuspendLayout()
        Me.pnlActions.SuspendLayout()
        Me.pnlNavButtons.SuspendLayout()
        Me.pnlCharts.SuspendLayout()
        CType(Me.chartStockDistribution, System.ComponentModel.ISupportInitialize).BeginInit()
        Me.SuspendLayout()
        '
        'pnlKPIs
        '
        Me.pnlKPIs.BackColor = System.Drawing.Color.White
        Me.pnlKPIs.Controls.Add(Me.Label10)
        Me.pnlKPIs.Controls.Add(Me.Label11)
        Me.pnlKPIs.Controls.Add(Me.Label12)
        Me.pnlKPIs.Controls.Add(Me.Label13)
        Me.pnlKPIs.Controls.Add(Me.lblPendingReceipts)
        Me.pnlKPIs.Controls.Add(Me.lblTotalSKUs)
        Me.pnlKPIs.Controls.Add(Me.lblLowStockItems)
        Me.pnlKPIs.Controls.Add(Me.lblTotalStockValue)
        Me.pnlKPIs.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnlKPIs.Location = New System.Drawing.Point(6, 12)
        Me.pnlKPIs.Name = "pnlKPIs"
        Me.pnlKPIs.Size = New System.Drawing.Size(536, 116)
        Me.pnlKPIs.TabIndex = 0
        '
        'Label10
        '
        Me.Label10.BackColor = System.Drawing.Color.FromArgb(CType(CType(0, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Label10.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label10.Location = New System.Drawing.Point(22, 53)
        Me.Label10.Name = "Label10"
        Me.Label10.Size = New System.Drawing.Size(50, 26)
        Me.Label10.TabIndex = 11
        '
        'Label11
        '
        Me.Label11.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.Label11.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label11.Location = New System.Drawing.Point(124, 53)
        Me.Label11.Name = "Label11"
        Me.Label11.Size = New System.Drawing.Size(48, 28)
        Me.Label11.TabIndex = 12
        '
        'Label12
        '
        Me.Label12.BackColor = System.Drawing.Color.LightCoral
        Me.Label12.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label12.Location = New System.Drawing.Point(241, 53)
        Me.Label12.Name = "Label12"
        Me.Label12.Size = New System.Drawing.Size(50, 26)
        Me.Label12.TabIndex = 13
        '
        'Label13
        '
        Me.Label13.BackColor = System.Drawing.Color.Wheat
        Me.Label13.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.Label13.Location = New System.Drawing.Point(357, 53)
        Me.Label13.Name = "Label13"
        Me.Label13.Size = New System.Drawing.Size(50, 28)
        Me.Label13.TabIndex = 14
        '
        'lblPendingReceipts
        '
        Me.lblPendingReceipts.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(224, Byte), Integer), CType(CType(192, Byte), Integer))
        Me.lblPendingReceipts.Location = New System.Drawing.Point(342, 16)
        Me.lblPendingReceipts.Name = "lblPendingReceipts"
        Me.lblPendingReceipts.Size = New System.Drawing.Size(85, 77)
        Me.lblPendingReceipts.TabIndex = 3
        Me.lblPendingReceipts.Text = "Pending Receipts"
        '
        'lblTotalSKUs
        '
        Me.lblTotalSKUs.BackColor = System.Drawing.Color.Lime
        Me.lblTotalSKUs.Location = New System.Drawing.Point(9, 11)
        Me.lblTotalSKUs.Name = "lblTotalSKUs"
        Me.lblTotalSKUs.Size = New System.Drawing.Size(82, 77)
        Me.lblTotalSKUs.TabIndex = 0
        Me.lblTotalSKUs.Text = "Total SKUs"
        '
        'lblLowStockItems
        '
        Me.lblLowStockItems.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.lblLowStockItems.Location = New System.Drawing.Point(223, 14)
        Me.lblLowStockItems.Name = "lblLowStockItems"
        Me.lblLowStockItems.Size = New System.Drawing.Size(97, 77)
        Me.lblLowStockItems.TabIndex = 2
        Me.lblLowStockItems.Text = "Low Stock Items"
        '
        'lblTotalStockValue
        '
        Me.lblTotalStockValue.BackColor = System.Drawing.Color.Yellow
        Me.lblTotalStockValue.Location = New System.Drawing.Point(111, 14)
        Me.lblTotalStockValue.Name = "lblTotalStockValue"
        Me.lblTotalStockValue.Size = New System.Drawing.Size(91, 79)
        Me.lblTotalStockValue.TabIndex = 1
        Me.lblTotalStockValue.Text = "Total Stock Value"
        '
        'pnlActions
        '
        Me.pnlActions.BackColor = System.Drawing.Color.White
        Me.pnlActions.Controls.Add(Me.Label9)
        Me.pnlActions.Controls.Add(Me.btnOverview)
        Me.pnlActions.Controls.Add(Me.btnProducts)
        Me.pnlActions.Controls.Add(Me.btnStockMovements)
        Me.pnlActions.Controls.Add(Me.btnSuppliers)
        Me.pnlActions.Controls.Add(Me.btnAdjustStock)
        Me.pnlActions.Font = New System.Drawing.Font("Arial Narrow", 11.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnlActions.Location = New System.Drawing.Point(6, 134)
        Me.pnlActions.Name = "pnlActions"
        Me.pnlActions.Size = New System.Drawing.Size(536, 207)
        Me.pnlActions.TabIndex = 5
        '
        'Label9
        '
        Me.Label9.AutoSize = True
        Me.Label9.Font = New System.Drawing.Font("Arial", 9.75!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label9.Location = New System.Drawing.Point(6, 13)
        Me.Label9.Name = "Label9"
        Me.Label9.Size = New System.Drawing.Size(117, 16)
        Me.Label9.TabIndex = 10
        Me.Label9.Text = "Inventory Actions"
        '
        'btnOverview
        '
        Me.btnOverview.Location = New System.Drawing.Point(94, 32)
        Me.btnOverview.Name = "btnOverview"
        Me.btnOverview.Size = New System.Drawing.Size(273, 27)
        Me.btnOverview.TabIndex = 5
        Me.btnOverview.Text = "      Overview         "
        Me.btnOverview.UseVisualStyleBackColor = True
        '
        'btnProducts
        '
        Me.btnProducts.Location = New System.Drawing.Point(94, 65)
        Me.btnProducts.Name = "btnProducts"
        Me.btnProducts.Size = New System.Drawing.Size(273, 30)
        Me.btnProducts.TabIndex = 6
        Me.btnProducts.Text = "Products"
        Me.btnProducts.UseVisualStyleBackColor = True
        '
        'btnStockMovements
        '
        Me.btnStockMovements.Location = New System.Drawing.Point(94, 101)
        Me.btnStockMovements.Name = "btnStockMovements"
        Me.btnStockMovements.Size = New System.Drawing.Size(273, 27)
        Me.btnStockMovements.TabIndex = 7
        Me.btnStockMovements.Text = "Stock Movements"
        Me.btnStockMovements.UseVisualStyleBackColor = True
        '
        'btnSuppliers
        '
        Me.btnSuppliers.Location = New System.Drawing.Point(94, 134)
        Me.btnSuppliers.Name = "btnSuppliers"
        Me.btnSuppliers.Size = New System.Drawing.Size(273, 26)
        Me.btnSuppliers.TabIndex = 8
        Me.btnSuppliers.Text = "Suppliers"
        Me.btnSuppliers.UseVisualStyleBackColor = True
        '
        'btnAdjustStock
        '
        Me.btnAdjustStock.Location = New System.Drawing.Point(94, 166)
        Me.btnAdjustStock.Name = "btnAdjustStock"
        Me.btnAdjustStock.Size = New System.Drawing.Size(273, 26)
        Me.btnAdjustStock.TabIndex = 9
        Me.btnAdjustStock.Text = "Adjust Stock"
        Me.btnAdjustStock.UseVisualStyleBackColor = True
        '
        'pnlNavButtons
        '
        Me.pnlNavButtons.BackColor = System.Drawing.Color.White
        Me.pnlNavButtons.Controls.Add(Me.Button1)
        Me.pnlNavButtons.Controls.Add(Me.btnAdjustStockNav)
        Me.pnlNavButtons.Controls.Add(Me.btnSuppliersNav)
        Me.pnlNavButtons.Controls.Add(Me.btnStockMovementsNav)
        Me.pnlNavButtons.Controls.Add(Me.btnManageProductNav)
        Me.pnlNavButtons.Controls.Add(Me.btnOverviewNav)
        Me.pnlNavButtons.Font = New System.Drawing.Font("Arial Narrow", 9.0!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnlNavButtons.Location = New System.Drawing.Point(6, 347)
        Me.pnlNavButtons.Name = "pnlNavButtons"
        Me.pnlNavButtons.Size = New System.Drawing.Size(774, 69)
        Me.pnlNavButtons.TabIndex = 5
        '
        'Button1
        '
        Me.Button1.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.Button1.Location = New System.Drawing.Point(660, 8)
        Me.Button1.Name = "Button1"
        Me.Button1.Size = New System.Drawing.Size(102, 41)
        Me.Button1.TabIndex = 5
        Me.Button1.Text = "Inventory Report"
        Me.Button1.UseVisualStyleBackColor = False
        '
        'btnAdjustStockNav
        '
        Me.btnAdjustStockNav.BackColor = System.Drawing.Color.FromArgb(CType(CType(128, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnAdjustStockNav.Location = New System.Drawing.Point(532, 8)
        Me.btnAdjustStockNav.Name = "btnAdjustStockNav"
        Me.btnAdjustStockNav.Size = New System.Drawing.Size(122, 41)
        Me.btnAdjustStockNav.TabIndex = 4
        Me.btnAdjustStockNav.Text = "Adjust Stock"
        Me.btnAdjustStockNav.UseVisualStyleBackColor = False
        '
        'btnSuppliersNav
        '
        Me.btnSuppliersNav.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(255, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnSuppliersNav.Location = New System.Drawing.Point(400, 8)
        Me.btnSuppliersNav.Name = "btnSuppliersNav"
        Me.btnSuppliersNav.Size = New System.Drawing.Size(126, 41)
        Me.btnSuppliersNav.TabIndex = 3
        Me.btnSuppliersNav.Text = "Suppliers"
        Me.btnSuppliersNav.UseVisualStyleBackColor = False
        '
        'btnStockMovementsNav
        '
        Me.btnStockMovementsNav.BackColor = System.Drawing.Color.FromArgb(CType(CType(255, Byte), Integer), CType(CType(192, Byte), Integer), CType(CType(128, Byte), Integer))
        Me.btnStockMovementsNav.Location = New System.Drawing.Point(268, 8)
        Me.btnStockMovementsNav.Name = "btnStockMovementsNav"
        Me.btnStockMovementsNav.Size = New System.Drawing.Size(126, 41)
        Me.btnStockMovementsNav.TabIndex = 2
        Me.btnStockMovementsNav.Text = "Stock Movements"
        Me.btnStockMovementsNav.UseVisualStyleBackColor = False
        '
        'btnManageProductNav
        '
        Me.btnManageProductNav.BackColor = System.Drawing.Color.FromArgb(CType(CType(192, Byte), Integer), CType(CType(64, Byte), Integer), CType(CType(0, Byte), Integer))
        Me.btnManageProductNav.Location = New System.Drawing.Point(137, 8)
        Me.btnManageProductNav.Name = "btnManageProductNav"
        Me.btnManageProductNav.Size = New System.Drawing.Size(125, 41)
        Me.btnManageProductNav.TabIndex = 1
        Me.btnManageProductNav.Text = "Manage product"
        Me.btnManageProductNav.UseVisualStyleBackColor = False
        '
        'btnOverviewNav
        '
        Me.btnOverviewNav.BackColor = System.Drawing.Color.Olive
        Me.btnOverviewNav.Location = New System.Drawing.Point(6, 8)
        Me.btnOverviewNav.Name = "btnOverviewNav"
        Me.btnOverviewNav.Size = New System.Drawing.Size(125, 41)
        Me.btnOverviewNav.TabIndex = 0
        Me.btnOverviewNav.Text = "Overview"
        Me.btnOverviewNav.UseVisualStyleBackColor = False
        '
        'pnlCharts
        '
        Me.pnlCharts.BackColor = System.Drawing.Color.White
        Me.pnlCharts.Controls.Add(Me.Label5)
        Me.pnlCharts.Controls.Add(Me.Label6)
        Me.pnlCharts.Controls.Add(Me.lblOnHandValue)
        Me.pnlCharts.Controls.Add(Me.lblAvgDaysToStock)
        Me.pnlCharts.Controls.Add(Me.chartStockDistribution)
        Me.pnlCharts.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.pnlCharts.Location = New System.Drawing.Point(548, 12)
        Me.pnlCharts.Name = "pnlCharts"
        Me.pnlCharts.Size = New System.Drawing.Size(232, 329)
        Me.pnlCharts.TabIndex = 6
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label5.Location = New System.Drawing.Point(11, 11)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(176, 22)
        Me.Label5.TabIndex = 7
        Me.Label5.Text = "Stock Distribution"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.Label6.Location = New System.Drawing.Point(11, 228)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(116, 22)
        Me.Label6.TabIndex = 8
        Me.Label6.Text = "Quick Stats"
        '
        'lblOnHandValue
        '
        Me.lblOnHandValue.AutoSize = True
        Me.lblOnHandValue.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblOnHandValue.Location = New System.Drawing.Point(11, 260)
        Me.lblOnHandValue.Name = "lblOnHandValue"
        Me.lblOnHandValue.Size = New System.Drawing.Size(136, 22)
        Me.lblOnHandValue.TabIndex = 9
        Me.lblOnHandValue.Text = "On Hand Value"
        '
        'lblAvgDaysToStock
        '
        Me.lblAvgDaysToStock.AutoSize = True
        Me.lblAvgDaysToStock.Font = New System.Drawing.Font("Arial", 14.25!, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, CType(0, Byte))
        Me.lblAvgDaysToStock.Location = New System.Drawing.Point(11, 289)
        Me.lblAvgDaysToStock.Name = "lblAvgDaysToStock"
        Me.lblAvgDaysToStock.Size = New System.Drawing.Size(170, 22)
        Me.lblAvgDaysToStock.TabIndex = 10
        Me.lblAvgDaysToStock.Text = "Avg Days To Stock"
        '
        'chartStockDistribution
        '
        ChartArea1.Name = "ChartArea1"
        Me.chartStockDistribution.ChartAreas.Add(ChartArea1)
        Legend1.Name = "Legend1"
        Me.chartStockDistribution.Legends.Add(Legend1)
        Me.chartStockDistribution.Location = New System.Drawing.Point(14, 36)
        Me.chartStockDistribution.Name = "chartStockDistribution"
        Series1.ChartArea = "ChartArea1"
        Series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie
        Series1.Legend = "Legend1"
        Series1.Name = "Series1"
        Me.chartStockDistribution.Series.Add(Series1)
        Me.chartStockDistribution.Size = New System.Drawing.Size(206, 189)
        Me.chartStockDistribution.TabIndex = 7
        Me.chartStockDistribution.Text = "Chart1"
        '
        'Inventory_Dashboard_frm
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(6.0!, 13.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.BackColor = System.Drawing.SystemColors.ScrollBar
        Me.ClientSize = New System.Drawing.Size(795, 425)
        Me.Controls.Add(Me.pnlCharts)
        Me.Controls.Add(Me.pnlNavButtons)
        Me.Controls.Add(Me.pnlActions)
        Me.Controls.Add(Me.pnlKPIs)
        Me.Name = "Inventory_Dashboard_frm"
        Me.Text = "Inventory Dashboard"
        Me.WindowState = System.Windows.Forms.FormWindowState.Maximized
        Me.pnlKPIs.ResumeLayout(False)
        Me.pnlActions.ResumeLayout(False)
        Me.pnlActions.PerformLayout()
        Me.pnlNavButtons.ResumeLayout(False)
        Me.pnlCharts.ResumeLayout(False)
        Me.pnlCharts.PerformLayout()
        CType(Me.chartStockDistribution, System.ComponentModel.ISupportInitialize).EndInit()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents pnlKPIs As Panel
    Friend WithEvents lblPendingReceipts As Label
    Friend WithEvents lblLowStockItems As Label
    Friend WithEvents lblTotalStockValue As Label
    Friend WithEvents lblTotalSKUs As Label
    Friend WithEvents pnlActions As Panel
    Friend WithEvents btnOverview As Button
    Friend WithEvents btnProducts As Button
    Friend WithEvents btnStockMovements As Button
    Friend WithEvents btnSuppliers As Button
    Friend WithEvents btnAdjustStock As Button
    Friend WithEvents pnlNavButtons As Panel
    Friend WithEvents btnAdjustStockNav As Button
    Friend WithEvents btnSuppliersNav As Button
    Friend WithEvents btnStockMovementsNav As Button
    Friend WithEvents btnManageProductNav As Button
    Friend WithEvents btnOverviewNav As Button
    Friend WithEvents pnlCharts As Panel
    Friend WithEvents chartStockDistribution As DataVisualization.Charting.Chart
    Friend WithEvents lblOnHandValue As Label
    Friend WithEvents lblAvgDaysToStock As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label10 As Label
    Friend WithEvents Label11 As Label
    Friend WithEvents Label12 As Label
    Friend WithEvents Label13 As Label
    Friend WithEvents Label9 As Label
    Friend WithEvents Button1 As Button
End Class
