<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAdministrationMain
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
        Me.btnManagePilot = New System.Windows.Forms.Button()
        Me.btnManageAttendant = New System.Windows.Forms.Button()
        Me.btnStatistics = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.btnCreateFutureFlights = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btnManagePilot
        '
        Me.btnManagePilot.Location = New System.Drawing.Point(72, 51)
        Me.btnManagePilot.Name = "btnManagePilot"
        Me.btnManagePilot.Size = New System.Drawing.Size(206, 36)
        Me.btnManagePilot.TabIndex = 0
        Me.btnManagePilot.Text = "Manage Pilot"
        Me.btnManagePilot.UseVisualStyleBackColor = True
        '
        'btnManageAttendant
        '
        Me.btnManageAttendant.Location = New System.Drawing.Point(72, 127)
        Me.btnManageAttendant.Name = "btnManageAttendant"
        Me.btnManageAttendant.Size = New System.Drawing.Size(206, 36)
        Me.btnManageAttendant.TabIndex = 1
        Me.btnManageAttendant.Text = "Manage Attendant"
        Me.btnManageAttendant.UseVisualStyleBackColor = True
        '
        'btnStatistics
        '
        Me.btnStatistics.Location = New System.Drawing.Point(55, 283)
        Me.btnStatistics.Name = "btnStatistics"
        Me.btnStatistics.Size = New System.Drawing.Size(253, 36)
        Me.btnStatistics.TabIndex = 2
        Me.btnStatistics.Text = "FlyMe2TheMoon Statistics"
        Me.btnStatistics.UseVisualStyleBackColor = True
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(128, 378)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(90, 31)
        Me.btnExit.TabIndex = 3
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'btnCreateFutureFlights
        '
        Me.btnCreateFutureFlights.Location = New System.Drawing.Point(72, 203)
        Me.btnCreateFutureFlights.Name = "btnCreateFutureFlights"
        Me.btnCreateFutureFlights.Size = New System.Drawing.Size(206, 40)
        Me.btnCreateFutureFlights.TabIndex = 4
        Me.btnCreateFutureFlights.Text = "Create Future Flights"
        Me.btnCreateFutureFlights.UseVisualStyleBackColor = True
        '
        'frmAdministrationMain
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(358, 421)
        Me.Controls.Add(Me.btnCreateFutureFlights)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnStatistics)
        Me.Controls.Add(Me.btnManageAttendant)
        Me.Controls.Add(Me.btnManagePilot)
        Me.Name = "frmAdministrationMain"
        Me.Text = "Admin Main"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnManagePilot As Button
    Friend WithEvents btnManageAttendant As Button
    Friend WithEvents btnStatistics As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents btnCreateFutureFlights As Button
End Class
