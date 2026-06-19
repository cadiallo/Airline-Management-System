<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmAttendantFutureFlights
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
        Me.Label2 = New System.Windows.Forms.Label()
        Me.lblTotalPastMiles = New System.Windows.Forms.Label()
        Me.lstShowResults = New System.Windows.Forms.ListBox()
        Me.SuspendLayout()
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(182, 450)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(110, 31)
        Me.btnExit.TabIndex = 15
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(35, 392)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(174, 20)
        Me.Label2.TabIndex = 14
        Me.Label2.Text = "Total Miles to be Flown:"
        '
        'lblTotalPastMiles
        '
        Me.lblTotalPastMiles.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblTotalPastMiles.Location = New System.Drawing.Point(225, 378)
        Me.lblTotalPastMiles.Name = "lblTotalPastMiles"
        Me.lblTotalPastMiles.Size = New System.Drawing.Size(179, 48)
        Me.lblTotalPastMiles.TabIndex = 13
        '
        'lstShowResults
        '
        Me.lstShowResults.FormattingEnabled = True
        Me.lstShowResults.ItemHeight = 20
        Me.lstShowResults.Location = New System.Drawing.Point(56, 33)
        Me.lstShowResults.Name = "lstShowResults"
        Me.lstShowResults.Size = New System.Drawing.Size(369, 324)
        Me.lstShowResults.TabIndex = 12
        '
        'frmAttendantFutureFlights
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(471, 503)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.lblTotalPastMiles)
        Me.Controls.Add(Me.lstShowResults)
        Me.Name = "frmAttendantFutureFlights"
        Me.Text = "frmAttendantFutureFlights"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents btnExit As Button
    Friend WithEvents Label2 As Label
    Friend WithEvents lblTotalPastMiles As Label
    Friend WithEvents lstShowResults As ListBox
End Class
