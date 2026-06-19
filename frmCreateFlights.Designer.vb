<Global.Microsoft.VisualBasic.CompilerServices.DesignerGenerated()> _
Partial Class frmCreateFlights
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
        Me.Label2 = New System.Windows.Forms.Label()
        Me.Label3 = New System.Windows.Forms.Label()
        Me.Label4 = New System.Windows.Forms.Label()
        Me.Label5 = New System.Windows.Forms.Label()
        Me.Label6 = New System.Windows.Forms.Label()
        Me.Label7 = New System.Windows.Forms.Label()
        Me.Label8 = New System.Windows.Forms.Label()
        Me.btnSubmit = New System.Windows.Forms.Button()
        Me.btnExit = New System.Windows.Forms.Button()
        Me.txtFlightNumber = New System.Windows.Forms.TextBox()
        Me.dtmFlightDate = New System.Windows.Forms.DateTimePicker()
        Me.dtmDeparture = New System.Windows.Forms.DateTimePicker()
        Me.dtmArrival = New System.Windows.Forms.DateTimePicker()
        Me.cboFrom = New System.Windows.Forms.ComboBox()
        Me.cboTo = New System.Windows.Forms.ComboBox()
        Me.txtMiles = New System.Windows.Forms.TextBox()
        Me.cboPlane = New System.Windows.Forms.ComboBox()
        Me.SuspendLayout()
        '
        'Label1
        '
        Me.Label1.AutoSize = True
        Me.Label1.Location = New System.Drawing.Point(30, 33)
        Me.Label1.Name = "Label1"
        Me.Label1.Size = New System.Drawing.Size(112, 20)
        Me.Label1.TabIndex = 0
        Me.Label1.Text = "Flight Number:"
        '
        'Label2
        '
        Me.Label2.AutoSize = True
        Me.Label2.Location = New System.Drawing.Point(30, 84)
        Me.Label2.Name = "Label2"
        Me.Label2.Size = New System.Drawing.Size(91, 20)
        Me.Label2.TabIndex = 1
        Me.Label2.Text = "Flight Date:"
        '
        'Label3
        '
        Me.Label3.AutoSize = True
        Me.Label3.Location = New System.Drawing.Point(30, 135)
        Me.Label3.Name = "Label3"
        Me.Label3.Size = New System.Drawing.Size(141, 20)
        Me.Label3.TabIndex = 2
        Me.Label3.Text = "Time of Departure:"
        '
        'Label4
        '
        Me.Label4.AutoSize = True
        Me.Label4.Location = New System.Drawing.Point(30, 186)
        Me.Label4.Name = "Label4"
        Me.Label4.Size = New System.Drawing.Size(112, 20)
        Me.Label4.TabIndex = 3
        Me.Label4.Text = "Time of Arrival:"
        '
        'Label5
        '
        Me.Label5.AutoSize = True
        Me.Label5.Location = New System.Drawing.Point(30, 237)
        Me.Label5.Name = "Label5"
        Me.Label5.Size = New System.Drawing.Size(50, 20)
        Me.Label5.TabIndex = 4
        Me.Label5.Text = "From:"
        '
        'Label6
        '
        Me.Label6.AutoSize = True
        Me.Label6.Location = New System.Drawing.Point(30, 288)
        Me.Label6.Name = "Label6"
        Me.Label6.Size = New System.Drawing.Size(31, 20)
        Me.Label6.TabIndex = 5
        Me.Label6.Text = "To:"
        '
        'Label7
        '
        Me.Label7.AutoSize = True
        Me.Label7.Location = New System.Drawing.Point(30, 339)
        Me.Label7.Name = "Label7"
        Me.Label7.Size = New System.Drawing.Size(49, 20)
        Me.Label7.TabIndex = 6
        Me.Label7.Text = "Miles:"
        '
        'Label8
        '
        Me.Label8.AutoSize = True
        Me.Label8.Location = New System.Drawing.Point(30, 390)
        Me.Label8.Name = "Label8"
        Me.Label8.Size = New System.Drawing.Size(74, 20)
        Me.Label8.TabIndex = 7
        Me.Label8.Text = "Plane ID:"
        '
        'btnSubmit
        '
        Me.btnSubmit.Location = New System.Drawing.Point(67, 457)
        Me.btnSubmit.Name = "btnSubmit"
        Me.btnSubmit.Size = New System.Drawing.Size(116, 40)
        Me.btnSubmit.TabIndex = 8
        Me.btnSubmit.Text = "Submit"
        Me.btnSubmit.UseVisualStyleBackColor = True
        '
        'btnExit
        '
        Me.btnExit.Location = New System.Drawing.Point(239, 457)
        Me.btnExit.Name = "btnExit"
        Me.btnExit.Size = New System.Drawing.Size(116, 40)
        Me.btnExit.TabIndex = 9
        Me.btnExit.Text = "Exit"
        Me.btnExit.UseVisualStyleBackColor = True
        '
        'txtFlightNumber
        '
        Me.txtFlightNumber.Location = New System.Drawing.Point(217, 33)
        Me.txtFlightNumber.Name = "txtFlightNumber"
        Me.txtFlightNumber.Size = New System.Drawing.Size(178, 26)
        Me.txtFlightNumber.TabIndex = 10
        '
        'dtmFlightDate
        '
        Me.dtmFlightDate.Format = System.Windows.Forms.DateTimePickerFormat.[Short]
        Me.dtmFlightDate.Location = New System.Drawing.Point(217, 83)
        Me.dtmFlightDate.Name = "dtmFlightDate"
        Me.dtmFlightDate.Size = New System.Drawing.Size(178, 26)
        Me.dtmFlightDate.TabIndex = 11
        '
        'dtmDeparture
        '
        Me.dtmDeparture.CustomFormat = "HH:mm:ss"
        Me.dtmDeparture.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtmDeparture.Location = New System.Drawing.Point(217, 133)
        Me.dtmDeparture.Name = "dtmDeparture"
        Me.dtmDeparture.ShowUpDown = True
        Me.dtmDeparture.Size = New System.Drawing.Size(178, 26)
        Me.dtmDeparture.TabIndex = 12
        '
        'dtmArrival
        '
        Me.dtmArrival.CustomFormat = "HH:mm:ss"
        Me.dtmArrival.Format = System.Windows.Forms.DateTimePickerFormat.Custom
        Me.dtmArrival.Location = New System.Drawing.Point(217, 183)
        Me.dtmArrival.Name = "dtmArrival"
        Me.dtmArrival.ShowUpDown = True
        Me.dtmArrival.Size = New System.Drawing.Size(178, 26)
        Me.dtmArrival.TabIndex = 13
        '
        'cboFrom
        '
        Me.cboFrom.FormattingEnabled = True
        Me.cboFrom.Location = New System.Drawing.Point(217, 233)
        Me.cboFrom.Name = "cboFrom"
        Me.cboFrom.Size = New System.Drawing.Size(178, 28)
        Me.cboFrom.TabIndex = 14
        '
        'cboTo
        '
        Me.cboTo.FormattingEnabled = True
        Me.cboTo.Location = New System.Drawing.Point(217, 285)
        Me.cboTo.Name = "cboTo"
        Me.cboTo.Size = New System.Drawing.Size(178, 28)
        Me.cboTo.TabIndex = 15
        '
        'txtMiles
        '
        Me.txtMiles.Location = New System.Drawing.Point(217, 337)
        Me.txtMiles.Name = "txtMiles"
        Me.txtMiles.Size = New System.Drawing.Size(178, 26)
        Me.txtMiles.TabIndex = 16
        '
        'cboPlane
        '
        Me.cboPlane.FormattingEnabled = True
        Me.cboPlane.Location = New System.Drawing.Point(217, 387)
        Me.cboPlane.Name = "cboPlane"
        Me.cboPlane.Size = New System.Drawing.Size(178, 28)
        Me.cboPlane.TabIndex = 17
        '
        'frmCreateFlights
        '
        Me.AutoScaleDimensions = New System.Drawing.SizeF(9.0!, 20.0!)
        Me.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font
        Me.ClientSize = New System.Drawing.Size(416, 523)
        Me.Controls.Add(Me.cboPlane)
        Me.Controls.Add(Me.txtMiles)
        Me.Controls.Add(Me.cboTo)
        Me.Controls.Add(Me.cboFrom)
        Me.Controls.Add(Me.dtmArrival)
        Me.Controls.Add(Me.dtmDeparture)
        Me.Controls.Add(Me.dtmFlightDate)
        Me.Controls.Add(Me.txtFlightNumber)
        Me.Controls.Add(Me.btnExit)
        Me.Controls.Add(Me.btnSubmit)
        Me.Controls.Add(Me.Label8)
        Me.Controls.Add(Me.Label7)
        Me.Controls.Add(Me.Label6)
        Me.Controls.Add(Me.Label5)
        Me.Controls.Add(Me.Label4)
        Me.Controls.Add(Me.Label3)
        Me.Controls.Add(Me.Label2)
        Me.Controls.Add(Me.Label1)
        Me.Name = "frmCreateFlights"
        Me.Text = "Create Flights"
        Me.ResumeLayout(False)
        Me.PerformLayout()

    End Sub

    Friend WithEvents Label1 As Label
    Friend WithEvents Label2 As Label
    Friend WithEvents Label3 As Label
    Friend WithEvents Label4 As Label
    Friend WithEvents Label5 As Label
    Friend WithEvents Label6 As Label
    Friend WithEvents Label7 As Label
    Friend WithEvents Label8 As Label
    Friend WithEvents btnSubmit As Button
    Friend WithEvents btnExit As Button
    Friend WithEvents txtFlightNumber As TextBox
    Friend WithEvents dtmFlightDate As DateTimePicker
    Friend WithEvents dtmDeparture As DateTimePicker
    Friend WithEvents dtmArrival As DateTimePicker
    Friend WithEvents cboFrom As ComboBox
    Friend WithEvents cboTo As ComboBox
    Friend WithEvents txtMiles As TextBox
    Friend WithEvents cboPlane As ComboBox
End Class
