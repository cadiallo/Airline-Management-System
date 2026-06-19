
Public Class frmCreateFlights

    Private Sub frmCreateFlights_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Dim strSelect As String = ""
        Dim cmdSelect As OleDb.OleDbCommand
        Dim drSourceTable As OleDb.OleDbDataReader
        Dim dtPlanes As DataTable = New DataTable
        Dim dtFromAirports As DataTable = New DataTable
        Dim dtToAirports As DataTable = New DataTable

        Try
            ' Open the database
            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show(Me, "Database connection error." & vbNewLine &
                                "The application will now close.",
                                Me.Text + " Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
                Return
            End If

            ' Load Planes into combobox
            strSelect = "SELECT intPlaneID, strPlaneNumber FROM TPlanes ORDER BY strPlaneNumber"
            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader
            dtPlanes.Load(drSourceTable)
            drSourceTable.Close()

            cboPlane.ValueMember = "intPlaneID"
            cboPlane.DisplayMember = "strPlaneNumber"
            cboPlane.DataSource = dtPlanes
            cboPlane.SelectedIndex = -1

            ' Load From Airports into combobox
            strSelect = "SELECT intAirportID, strAirportCity + ' (' + strAirportCode + ')' AS AirportDisplay FROM TAirports ORDER BY strAirportCity"
            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader
            dtFromAirports.Load(drSourceTable)
            drSourceTable.Close()

            cboFrom.ValueMember = "intAirportID"
            cboFrom.DisplayMember = "AirportDisplay"
            cboFrom.DataSource = dtFromAirports
            cboFrom.SelectedIndex = -1

            ' Load To Airports into combobox (need separate DataTable)
            strSelect = "SELECT intAirportID, strAirportCity + ' (' + strAirportCode + ')' AS AirportDisplay FROM TAirports ORDER BY strAirportCity"
            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader
            dtToAirports.Load(drSourceTable)
            drSourceTable.Close()

            cboTo.ValueMember = "intAirportID"
            cboTo.DisplayMember = "AirportDisplay"
            cboTo.DataSource = dtToAirports
            cboTo.SelectedIndex = -1

            ' Set DateTimePicker to tomorrow by default
            dtmFlightDate.MinDate = Date.Now.AddDays(1)
            dtmFlightDate.Value = Date.Now.AddDays(1)

            ' Close the database connection
            CloseDatabaseConnection()

        Catch ex As Exception
            MessageBox.Show("Error loading form: " & ex.Message)
        End Try
    End Sub

    Private Sub btnSubmit_Click(sender As Object, e As EventArgs) Handles btnSubmit.Click
        Dim strFlightNumber As String
        Dim dteFlightDate As Date
        Dim dtmDepartureTime As Date
        Dim dtmLandingTime As Date
        Dim intFromAirportID As Integer
        Dim intToAirportID As Integer
        Dim intMilesFlown As Integer
        Dim intPlaneID As Integer

        Dim cmdSelect As OleDb.OleDbCommand
        Dim cmdInsert As OleDb.OleDbCommand
        Dim drSourceTable As OleDb.OleDbDataReader
        Dim intNextFlightID As Integer
        Dim intRowsAffected As Integer
        Dim strSelect As String
        Dim strInsert As String

        Try

            ' Validate Flight Number
            If txtFlightNumber.Text.Trim() = "" Then
                MessageBox.Show("Please enter a flight number")
                txtFlightNumber.Focus()
                Return
            End If

            ' Validate Plane Selection
            If cboPlane.SelectedIndex = -1 Then
                MessageBox.Show("Please select a plane")
                cboPlane.Focus()
                Return
            End If

            ' Validate From Airport
            If cboFrom.SelectedIndex = -1 Then
                MessageBox.Show("Please select a departure airport")
                cboFrom.Focus()
                Return
            End If

            ' Validate To Airport
            If cboTo.SelectedIndex = -1 Then
                MessageBox.Show("Please select a destination airport")
                cboTo.Focus()
                Return
            End If

            ' Validate From and To are different
            If cboFrom.SelectedValue.ToString() = cboTo.SelectedValue.ToString() Then
                MessageBox.Show("Departure and destination airports must be different")
                cboTo.Focus()
                Return
            End If

            ' Validate Flight Date is in the future
            If dtmFlightDate.Value.Date <= Date.Now.Date Then
                MessageBox.Show("Flight date must be in the future (after today)")
                dtmFlightDate.Focus()
                Return
            End If

            ' Validate Miles
            If Not IsNumeric(txtMiles.Text) Or CInt(txtMiles.Text) <= 0 Then
                MessageBox.Show("Please enter a valid number of miles (greater than 0)")
                txtMiles.Focus()
                Return
            End If

            ' Validate Departure Time
            If dtmDeparture.Value.TimeOfDay = TimeSpan.Zero Then
                MessageBox.Show("Please select a departure time")
                dtmDeparture.Focus()
                Return
            End If

            ' Validate Landing Time
            If dtmDeparture.Value.TimeOfDay = TimeSpan.Zero Then
                MessageBox.Show("Please select a landing time")
                dtmDeparture.Focus()
                Return
            End If

            ' Validate Landing Time is after Departure Time
            If dtmArrival.Value.TimeOfDay <= dtmDeparture.Value.TimeOfDay Then
                MessageBox.Show("Landing time must be after departure time")
                dtmArrival.Focus()
                Return
            End If


            strFlightNumber = txtFlightNumber.Text.Trim()
            dteFlightDate = dtmFlightDate.Value.Date
            dtmDepartureTime = dtmDeparture.Value
            dtmLandingTime = dtmArrival.Value
            intFromAirportID = CInt(cboFrom.SelectedValue)
            intToAirportID = CInt(cboTo.SelectedValue)
            intMilesFlown = CInt(txtMiles.Text)
            intPlaneID = CInt(cboPlane.SelectedValue)


            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show(Me, "Database connection error." & vbNewLine &
                                "The application will now close.",
                                Me.Text + " Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
                Return
            End If

            ' Get next Flight ID
            strSelect = "SELECT MAX(intFlightID) + 1 AS intNextFlightID FROM TFlights"
            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader()
            drSourceTable.Read()

            If drSourceTable.IsDBNull(0) Then
                intNextFlightID = 1
            Else
                intNextFlightID = CInt(drSourceTable("intNextFlightID"))
            End If
            drSourceTable.Close()

            ' Build insert statement
            strInsert = "INSERT INTO TFlights (intFlightID, strFlightNumber, dtmFlightDate, dtmTimeofDeparture, dtmTimeOfLanding, intFromAirportID, intToAirportID, intMilesFlown, intPlaneID) " &
                       "VALUES (" & intNextFlightID & ", '" & strFlightNumber & "', '" & dteFlightDate & "', '" &
                       dtmDepartureTime.ToString("HH:mm:ss") & "', '" & dtmLandingTime.ToString("HH:mm:ss") & "', " &
                       intFromAirportID & ", " & intToAirportID & ", " & intMilesFlown & ", " & intPlaneID & ")"

            ' Execute insert
            cmdInsert = New OleDb.OleDbCommand(strInsert, m_conAdministrator)
            intRowsAffected = cmdInsert.ExecuteNonQuery()

            If intRowsAffected > 0 Then
                MessageBox.Show("Flight " & strFlightNumber & " has been created successfully!" & vbNewLine &
                              "Flight ID: " & intNextFlightID & vbNewLine &
                              "Date: " & dteFlightDate.ToShortDateString() & vbNewLine &
                              "From: " & cboFrom.Text & vbNewLine &
                              "To: " & cboTo.Text,
                              "Flight Created",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Information)

                ' Clear form for next entry
                ClearForm()
            End If

            CloseDatabaseConnection()

        Catch ex As Exception
            MessageBox.Show("Error creating flight: " & ex.Message)
        End Try
    End Sub

    Private Sub ClearForm()
        ' Clear all inputs
        txtFlightNumber.Clear()
        txtMiles.Clear()
        cboPlane.SelectedIndex = -1
        cboFrom.SelectedIndex = -1
        cboTo.SelectedIndex = -1
        dtmFlightDate.Value = Date.Now.AddDays(1)
        dtmDeparture.Value = Date.Now
        dtmArrival.Value = Date.Now
        txtFlightNumber.Focus()
    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        Close()

    End Sub

End Class