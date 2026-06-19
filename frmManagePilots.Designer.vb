<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmManagePilots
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
        Me.btnAddPilots = New System.Windows.Forms.Button()
        Me.btnDeletePilots = New System.Windows.Forms.Button()
        Me.btnAddPilotstoFlights = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.btnUpdatePilot = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btnAddPilots
        '
        Me.btnAddPilots.Location = New System.Drawing.Point(63, 43)
        Me.btnAddPilots.Name = "btnAddPilots"
        Me.btnAddPilots.Size = New System.Drawing.Size(194, 35)
        Me.btnAddPilots.TabIndex = 0
        Me.btnAddPilots.Text = "Add Pilots"
        Me.btnAddPilots.UseVisualStyleBackColor = True
        '
        'btnDeletePilots
        '
        Me.btnDeletePilots.Location = New System.Drawing.Point(63, 105)
        Me.btnDeletePilots.Name = "btnDeletePilots"
        Me.btnDeletePilots.Size = New System.Drawing.Size(194, 35)
        Me.btnDeletePilots.TabIndex = 1
        Me.btnDeletePilots.Text = "Delete Pilots"
        Me.btnDeletePilots.UseVisualStyleBackColor = True
        '
        'btnAddPilotstoFlights
        '
        Me.btnAddPilotstoFlights.Location = New System.Drawing.Point(63, 229)
        Me.btnAddPilotstoFlights.Name = "btnAddPilotstoFlights"
        Me.btnAddPilotstoFlights.Size = New System.Drawing.Size(194, 54)
        Me.btnAddPilotstoFlights.TabIndex = 2
        Me.btnAddPilotstoFlights.Text = "Add Pilots to Future Flights"
        Me.btnAddPilotstoFlights.UseVisualStyleBackColor = True
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(122, 316)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(88, 31)
        Me.btnExit.TabIndex = 3
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'btnUpdatePilot
        '
        Me.btnUpdatePilot.Location = New System.Drawing.Point(63, 167)
        Me.btnUpdatePilot.Name = "btnUpdatePilot"
        Me.btnUpdatePilot.Size = New System.Drawing.Size(194, 35)
        Me.btnUpdatePilot.TabIndex = 4
        Me.btnUpdatePilot.Text = "Update Pilots"
        Me.btnUpdatePilot.UseVisualStyleBackColor = True
        '
        'frmManagePilots
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(320, 362)
        Me.Controls.Add(Me.btnUpdatePilot)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnAddPilotstoFlights)
        Me.Controls.Add(Me.btnDeletePilots)
        Me.Controls.Add(Me.btnAddPilots)
        Me.Name = "frmManagePilots"
        Me.Text = "Manage Pilots"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnAddPilots As Button
    Friend WithEvents btnDeletePilots As Button
    Friend WithEvents btnAddPilotstoFlights As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents btnUpdatePilot As Button
End Class
