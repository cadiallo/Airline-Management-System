<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmStatistics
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
        Me.Label1 = New System.Windows.Forms.Label()
        Me.lblTotalFlights = New System.Windows.Forms.Label()
        Me.lblAverageMiles = New System.Windows.Forms.Label()
        Me.lstPilotStats = New System.Windows.Forms.ListBox()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.lblTotalCustomers = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.lstAttendantStats = New System.Windows.Forms.ListBox()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.GroupBox1 = New System.Windows.Forms.GroupBox()
        Me.GroupBox1.SuspendLayout()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(39, 44)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(125, 20)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Total Customers"
        '
        'lblTotalFlights
        '
        Me.lblTotalFlights.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblTotalFlights.Location = New System.Drawing.Point(228, 86)
        Me.lblTotalFlights.Name = "lblTotalFlights"
        Me.lblTotalFlights.Size = New System.Drawing.Size(350, 35)
        Me.lblTotalFlights.TabIndex = 1
        '
        'lblAverageMiles
        '
        Me.lblAverageMiles.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblAverageMiles.Location = New System.Drawing.Point(228, 128)
        Me.lblAverageMiles.Name = "lblAverageMiles"
        Me.lblAverageMiles.Size = New System.Drawing.Size(350, 35)
        Me.lblAverageMiles.TabIndex = 2
        '
        'lstPilotStats
        '
        Me.lstPilotStats.FormattingEnabled = True
        Me.lstPilotStats.ItemHeight = 20
        Me.lstPilotStats.Location = New System.Drawing.Point(47, 222)
        Me.lstPilotStats.Name = "lstPilotStats"
        Me.lstPilotStats.Size = New System.Drawing.Size(286, 324)
        Me.lstPilotStats.TabIndex = 3
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(39, 88)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(95, 20)
        Me.Label5.TabIndex = 5
        Me.Label5.Text = "Total Flights"
        '
        'lblTotalCustomers
        '
        Me.lblTotalCustomers.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblTotalCustomers.Location = New System.Drawing.Point(228, 44)
        Me.lblTotalCustomers.Name = "lblTotalCustomers"
        Me.lblTotalCustomers.Size = New System.Drawing.Size(350, 35)
        Me.lblTotalCustomers.TabIndex = 6
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(39, 132)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(108, 20)
        Me.Label7.TabIndex = 7
        Me.Label7.Text = "Average Miles"
        '
        'lstAttendantStats
        '
        Me.lstAttendantStats.FormattingEnabled = True
        Me.lstAttendantStats.ItemHeight = 20
        Me.lstAttendantStats.Location = New System.Drawing.Point(362, 222)
        Me.lstAttendantStats.Name = "lstAttendantStats"
        Me.lstAttendantStats.Size = New System.Drawing.Size(286, 324)
        Me.lstAttendantStats.TabIndex = 8
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(260, 583)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(149, 36)
        Me.btnExit.TabIndex = 9
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'GroupBox1
        '
        Me.GroupBox1.Controls.Add(Me.lblTotalFlights)
        Me.GroupBox1.Controls.Add(Me.lblTotalCustomers)
        Me.GroupBox1.Controls.Add(Me.Label5)
        Me.GroupBox1.Controls.Add(Me.Label1)
        Me.GroupBox1.Controls.Add(Me.Label7)
        Me.GroupBox1.Controls.Add(Me.lblAverageMiles)
        Me.GroupBox1.Location = New System.Drawing.Point(47, 27)
        Me.GroupBox1.Name = "GroupBox1"
        Me.GroupBox1.Size = New System.Drawing.Size(601, 169)
        Me.GroupBox1.TabIndex = 10
        Me.GroupBox1.TabStop = False
        Me.GroupBox1.Text = "Customer Statistics"
        '
        'frmStatistics
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(673, 641)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.lstAttendantStats)
        Me.Controls.Add(Me.lstPilotStats)
        Me.Controls.Add(Me.GroupBox1)
        Me.Name = "frmStatistics"
        Me.Text = "FlyMe2TheMoon Statistics"
        Me.GroupBox1.ResumeLayout(False)
        Me.GroupBox1.PerformLayout()
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents lblTotalFlights As Label
    Friend WithEvents lblAverageMiles As Label
    Friend WithEvents lstPilotStats As ListBox
    Friend WithEvents Label5 As Label
    Friend WithEvents lblTotalCustomers As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents lstAttendantStats As ListBox
    Friend WithEvents btnExit As Button
    Friend WithEvents GroupBox1 As GroupBox
End Class
