
Public Class frmBookFlight

    Private decReservedSeatCost As Decimal = 0
    Private decCheckInSeatCost As Decimal = 0
    Private intSelectedFlightID As Integer = 0

    Private Sub frmBookFlight_Load(sender As Object, e As EventArgs) Handles MyBase.Load
        Dim cmdSelect As OleDb.OleDbCommand
        Dim drSourceTable As OleDb.OleDbDataReader
        Dim dt As DataTable = New DataTable
        Dim strSelect As String

        ' Hide radio buttons and cost labels initially
        radReservedSeat.Visible = False
        radDesignatedSeat.Visible = False
        lblReservedCost.Visible = False
        lblDesignatedCost.Visible = False

        Try
            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show(Me, "Database connection error." & vbNewLine &
                                "The application will now close.",
                                Me.Text + " Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
                Return
            End If

            ' Get future flights with flight number and date
            strSelect = "SELECT intFlightID, " &
                       "strFlightNumber + ' - ' + CONVERT(VARCHAR, dtmFlightDate, 101) AS FlightDisplay " &
                       "FROM TFlights " &
                       "WHERE dtmFlightDate > GETDATE() " &
                       "ORDER BY dtmFlightDate"

            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader
            dt.Load(drSourceTable)
            drSourceTable.Close()

            ' Bind to combobox
            cboSelectFlights.ValueMember = "intFlightID"
            cboSelectFlights.DisplayMember = "FlightDisplay"
            cboSelectFlights.DataSource = dt
            cboSelectFlights.SelectedIndex = -1

            CloseDatabaseConnection()

        Catch excError As Exception
            MessageBox.Show(excError.Message)
        End Try

    End Sub

    Private Sub cboSelectFlights_SelectedIndexChanged(sender As Object, e As EventArgs) Handles cboSelectFlights.SelectedIndexChanged
        If cboSelectFlights.SelectedIndex = -1 Then
            ' Hide options if no flight selected
            radReservedSeat.Visible = False
            radDesignatedSeat.Visible = False
            lblReservedCost.Visible = False
            lblDesignatedCost.Visible = False
            Return

        End If

        ' Get selected flight ID
        intSelectedFlightID = CInt(cboSelectFlights.SelectedValue)

        ' Calculate costs for both options
        decReservedSeatCost = CalculateFlightCost(intSelectedFlightID, True)
        decCheckInSeatCost = CalculateFlightCost(intSelectedFlightID, False)

        ' Show radio buttons and costs
        radReservedSeat.Visible = True
        radDesignatedSeat.Visible = True
        lblReservedCost.Visible = True
        lblDesignatedCost.Visible = True

        ' Display costs
        lblReservedCost.Text = "Reserved Seat: $" & decReservedSeatCost.ToString("F2")
        lblDesignatedCost.Text = "Check-In Seat: $" & decCheckInSeatCost.ToString("F2")

        ' Clear previous selection
        radReservedSeat.Checked = False
        radDesignatedSeat.Checked = False

    End Sub

    Private Function CalculateFlightCost(intFlightID As Integer, blnReservedSeat As Boolean) As Decimal
        Dim decBaseCost As Decimal = 250.0
        Dim decFinalCost As Decimal = decBaseCost
        Dim intMiles As Integer = 0
        Dim intReservedSeatsCount As Integer = 0
        Dim strPlaneType As String = ""
        Dim strLandingAirport As String = ""
        Dim dteDateofBirth As Date
        Dim intPreviousFlights As Integer = 0
        Dim decDiscount As Decimal = 0.0
        Dim intAge As Integer

        Dim cmdSelect As OleDb.OleDbCommand
        Dim drSourceTable As OleDb.OleDbDataReader
        Dim strSelect As String

        Try
            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show("Database connection error")
                Return 0
            End If

            ' Get flight details (miles, plane type, landing airport)
            strSelect = "SELECT F.intMilesFlown, PT.strPlaneType, A.strAirportCode " &
                       "FROM TFlights as F " &
                       "INNER JOIN TPlanes as P ON F.intPlaneID = P.intPlaneID " &
                       "INNER JOIN TPlaneTypes as PT ON P.intPlaneTypeID = PT.intPlaneTypeID " &
                       "INNER JOIN TAirports as A ON F.intToAirportID = A.intAirportID " &
                       "WHERE F.intFlightID = " & intFlightID

            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader()

            If drSourceTable.Read() Then
                intMiles = CInt(drSourceTable("intMilesFlown"))
                strPlaneType = drSourceTable("strPlaneType").ToString()
                strLandingAirport = drSourceTable("strAirportCode").ToString()
            End If
            drSourceTable.Close()

            ' Get count of reserved seats already booked for this flight
            strSelect = "SELECT COUNT(*) AS ReservedCount " &
                       "FROM TFlightPassengers " &
                       "WHERE intFlightID = " & intFlightID

            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader()

            If drSourceTable.Read() Then
                intReservedSeatsCount = CInt(drSourceTable("ReservedCount"))
            End If
            drSourceTable.Close()

            ' Get passenger date of birth
            strSelect = "SELECT dtmDateOfBirth " &
                       "FROM TPassengers " &
                       "WHERE intPassengerID = " & intCurrentCustomerID

            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader()

            If drSourceTable.Read() Then
                dteDateofBirth = CDate(drSourceTable("dtmDateOfBirth"))
            End If
            drSourceTable.Close()

            ' Calculate age
            intAge = DateTime.Now.Year - dteDateofBirth.Year
            If DateTime.Now.Month < dteDateofBirth.Month Or
               (DateTime.Now.Month = dteDateofBirth.Month And DateTime.Now.Day < dteDateofBirth.Day) Then
                intAge = intAge - 1
            End If

            ' Get previous flights count (flights before today)
            strSelect = "SELECT COUNT(*) AS PreviousFlights " &
                       "FROM TFlightPassengers as FP " &
                       "INNER JOIN TFlights as F ON FP.intFlightID = F.intFlightID " &
                       "WHERE FP.intPassengerID = " & intCurrentCustomerID & " " &
                       "AND F.dtmFlightDate < CAST(GETDATE() AS DATE)"

            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader()

            If drSourceTable.Read() Then
                intPreviousFlights = CInt(drSourceTable("PreviousFlights"))
            End If
            drSourceTable.Close()

            CloseDatabaseConnection()

            'Cost Calculations

            ' Start with base cost
            decFinalCost = decBaseCost

            ' 1. Distance adjustment
            If intMiles > 750 Then
                decFinalCost = decFinalCost + 50
            End If

            ' 2. Reserved seats count - more than 8
            If intReservedSeatsCount > 8 Then
                decFinalCost = decFinalCost + 100
            End If

            ' 3. Reserved seats count - fewer than 4
            If intReservedSeatsCount < 4 Then
                decFinalCost = decFinalCost - 50
            End If

            ' 4. Plane type - Airbus A350
            If strPlaneType = "Airbus A350" Then
                decFinalCost = decFinalCost + 35
            End If

            ' 5. Plane type - Boeing 747-8
            If strPlaneType = "Boeing 747-8" Then
                decFinalCost = decFinalCost - 25
            End If

            ' 6. Destination - MIA
            If strLandingAirport = "MIA" Then
                decFinalCost = decFinalCost + 15
            End If

            ' 7. Seat type selection - Reserved Seat
            If blnReservedSeat = True Then
                decFinalCost = decFinalCost + 125
            End If

            ' 8. Age-based discount - 65 or older
            If intAge >= 65 Then
                decDiscount = 0.2  ' 20% discount
            End If

            ' 9. Age-based discount - 5 or younger
            If intAge <= 5 Then
                decDiscount = 0.65  ' 65% discount (overrides senior discount)
            End If

            ' 10. Frequent flyer discounts
            If intPreviousFlights > 10 Then
                ' 20% discount - use whichever is higher
                If decDiscount < 0.2 Then
                    decDiscount = 0.2
                End If
            ElseIf intPreviousFlights > 5 Then
                ' 10% discount - use whichever is higher
                If decDiscount < 0.1 Then
                    decDiscount = 0.1
                End If
            End If

            ' Apply discount if any
            If decDiscount > 0 Then
                decFinalCost = decFinalCost * (1 - decDiscount)
            End If

            ' Ensure cost doesn't go below 0
            If decFinalCost < 0 Then
                decFinalCost = 0
            End If

            Return decFinalCost

        Catch ex As Exception
            MessageBox.Show("Error calculating cost: " & ex.Message)
            Return 0
        End Try
    End Function

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click

        If cboSelectFlights.SelectedIndex = -1 Then
            MessageBox.Show("Please select a flight")
            Return
        End If

        ' Check if seat type is selected
        If Not radReservedSeat.Checked And Not radDesignatedSeat.Checked Then
            MessageBox.Show("Please select a seat type (Reserved or Designated at check-in)")
            Return
        End If

        ' Confirm booking
        Dim result As DialogResult = MessageBox.Show("Are you sure you want to book this flight?",
                                                     "Confirm Booking",
                                                     MessageBoxButtons.YesNo,
                                                     MessageBoxIcon.Question)
        If result = DialogResult.No Then
            Return
        End If

        Try
            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show("Database connection error")
                Return
            End If

            ' Get next primary key
            Dim strSelect As String = "SELECT MAX(intFlightPassengerID) + 1 AS NextID FROM TFlightPassengers"
            Dim cmdSelect As New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            Dim drSourceTable As OleDb.OleDbDataReader = cmdSelect.ExecuteReader()
            drSourceTable.Read()

            Dim intNextID As Integer
            If drSourceTable.IsDBNull(0) Then
                intNextID = 1
            Else
                intNextID = CInt(drSourceTable("NextID"))
            End If
            drSourceTable.Close()

            ' Determine final cost and seat assignment
            Dim decFinalCost As Decimal
            Dim strSeat As String

            If radReservedSeat.Checked Then
                decFinalCost = decReservedSeatCost
                strSeat = "Reserved-" & intNextID  ' Placeholder seat assignment
            Else
                decFinalCost = decCheckInSeatCost
                strSeat = "CheckIn"  ' Seat assigned at check-in
            End If

            ' Insert booking with cost
            Dim strInsert As String = "INSERT INTO TFlightPassengers (intFlightPassengerID, intPassengerID, intFlightID, strSeat, monFlightCost) " &
                                     "VALUES (" & intNextID & ", " & intCurrentCustomerID & ", " &
                                     intSelectedFlightID & ", '" & strSeat & "', " & decFinalCost.ToString().Replace(",", ".") & ")"

            Dim cmdInsert As New OleDb.OleDbCommand(strInsert, m_conAdministrator)
            Dim intRowsAffected As Integer = cmdInsert.ExecuteNonQuery()

            If intRowsAffected > 0 Then
                MessageBox.Show("Flight booked successfully!" & vbNewLine &
                              "Total Cost: $" & decFinalCost.ToString("F2"))
            End If

            CloseDatabaseConnection()
            Close()

            Dim frmMenu As New frmCustomerMainMenu()
            frmMenu.Show()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        Close()

    End Sub

End Class