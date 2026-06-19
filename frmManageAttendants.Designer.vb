<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmManageAttendants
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
        Me.btnExit = New System.Windows.Forms.Button()
        Me.btnAddAttendantstoFlights = New System.Windows.Forms.Button()
        Me.btnDeleteAttendants = New System.Windows.Forms.Button()
        Me.btnAddAttendants = New System.Windows.Forms.Button()
        Me.btnUpdateAttendant = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(100, 315)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(88, 31)
        Me.btnExit.TabIndex = 7
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'btnAddAttendantstoFlights
        '
        Me.btnAddAttendantstoFlights.Location = New System.Drawing.Point(52, 226)
        Me.btnAddAttendantstoFlights.Name = "btnAddAttendantstoFlights"
        Me.btnAddAttendantstoFlights.Size = New System.Drawing.Size(194, 54)
        Me.btnAddAttendantstoFlights.TabIndex = 6
        Me.btnAddAttendantstoFlights.Text = "Add Attendants to Future Flights"
        Me.btnAddAttendantstoFlights.UseVisualStyleBackColor = True
        '
        'btnDeleteAttendants
        '
        Me.btnDeleteAttendants.Location = New System.Drawing.Point(52, 109)
        Me.btnDeleteAttendants.Name = "btnDeleteAttendants"
        Me.btnDeleteAttendants.Size = New System.Drawing.Size(194, 35)
        Me.btnDeleteAttendants.TabIndex = 5
        Me.btnDeleteAttendants.Text = "Delete Attendants"
        Me.btnDeleteAttendants.UseVisualStyleBackColor = True
        '
        'btnAddAttendants
        '
        Me.btnAddAttendants.Location = New System.Drawing.Point(52, 41)
        Me.btnAddAttendants.Name = "btnAddAttendants"
        Me.btnAddAttendants.Size = New System.Drawing.Size(194, 35)
        Me.btnAddAttendants.TabIndex = 4
        Me.btnAddAttendants.Text = "Add Attendants"
        Me.btnAddAttendants.UseVisualStyleBackColor = True
        '
        'btnUpdateAttendant
        '
        Me.btnUpdateAttendant.Location = New System.Drawing.Point(49, 168)
        Me.btnUpdateAttendant.Name = "btnUpdateAttendant"
        Me.btnUpdateAttendant.Size = New System.Drawing.Size(194, 35)
        Me.btnUpdateAttendant.TabIndex = 8
        Me.btnUpdateAttendant.Text = "Update Attendants"
        Me.btnUpdateAttendant.UseVisualStyleBackColor = True
        '
        'frmManageAttendants
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(292, 371)
        Me.Controls.Add(Me.btnUpdateAttendant)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnAddAttendantstoFlights)
        Me.Controls.Add(Me.btnDeleteAttendants)
        Me.Controls.Add(Me.btnAddAttendants)
        Me.Name = "frmManageAttendants"
        Me.Text = "Manage Attendants"
        Me.ResumeLayout(False)

    End Sub

    Friend WithEvents btnExit As Button
    Friend WithEvents btnAddAttendantstoFlights As Button
    Friend WithEvents btnDeleteAttendants As Button
    Friend WithEvents btnAddAttendants As Button
    Friend WithEvents btnUpdateAttendant As Button
End Class
