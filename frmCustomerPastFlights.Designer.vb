<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCustomerPastFlights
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
        Me.lstShowResults = New System.Windows.Forms.ListBox()
        Me.lblTotalPastMiles = New System.Windows.Forms.Label()
        Me.Label2 = New System.Windows.Forms.Label()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.SuspendLayout()
        '
        'lstShowResults
        '
        Me.lstShowResults.FormattingEnabled = True
        Me.lstShowResults.ItemHeight = 20
        Me.lstShowResults.Location = New System.Drawing.Point(31, 13)
        Me.lstShowResults.Name = "lstShowResults"
        Me.lstShowResults.Size = New System.Drawing.Size(369, 324)
        Me.lstShowResults.TabIndex = 0
        '
        'lblTotalPastMiles
        '
        Me.lblTotalPastMiles.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D
        Me.lblTotalPastMiles.Location = New System.Drawing.Point(182, 356)
        Me.lblTotalPastMiles.Name = "lblTotalPastMiles"
        Me.lblTotalPastMiles.Size = New System.Drawing.Size(179, 48)
        Me.lblTotalPastMiles.TabIndex = 1
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(31, 363)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(134, 20)
        Me.Label2.TabIndex = 2
        Me.Label2.Text = "Total Miles Flown:"
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(157, 430)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(110, 31)
        Me.btnExit.TabIndex = 3
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'frmCustomerPastFlights
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(435, 479)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.lblTotalPastMiles)
        Me.Controls.Add(Me.lstShowResults)
        Me.Name = "frmCustomerPastFlights"
        Me.Text = "Show Past Flights"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents lstShowResults As ListBox
    Friend WithEvents lblTotalPastMiles As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents btnExit As Button
End Class
