Public Class frmCustomerFutureFlights
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        Close()

    End Sub

    Private Sub frmCustomerFutureFlights_Load(sender As Object, e As EventArgs) Handles MyBase.Load

        Try
            Dim strSelect As String = ""
            Dim cmdSelect As OleDb.OleDbCommand
            Dim drSourceTable As OleDb.OleDbDataReader

            If OpenDatabaseConnectionSQLServer() = False Then
                MessageBox.Show(Me, "Database connection error." & vbNewLine &
                                    "The application will now close.",
                                    Me.Text + " Error",
                                    MessageBoxButtons.OK, MessageBoxIcon.Error)
                Me.Close()
                Return
            End If

            ' Get past flights with specific columns
            strSelect = "SELECT TF.strFlightNumber, TF.dtmFlightDate, " &
                       "TF.dtmTimeofDeparture, TF.dtmTimeOfLanding, " &
                       "TF.intMilesFlown, TFP.strSeat " &
                       "FROM TFlightPassengers TFP " &
                       "JOIN TFlights TF ON TFP.intFlightID = TF.intFlightID " &
                       "WHERE TFP.intPassengerID = " & intCurrentCustomerID &
                       " AND TF.dtmFlightDate > '11/17/2025' " &
                       "ORDER BY TF.dtmFlightDate DESC"

            cmdSelect = New OleDb.OleDbCommand(strSelect, m_conAdministrator)
            drSourceTable = cmdSelect.ExecuteReader

            lstShowResults.Items.Clear()
            lstShowResults.Items.Add("Customer's Future Flights")
            lstShowResults.Items.Add("  ")
            lstShowResults.Items.Add("=======================================")

            Dim intTotalMiles As Integer = 0

            While drSourceTable.Read()
                lstShowResults.Items.Add("  ")
                lstShowResults.Items.Add("Flight Number: " & vbTab & drSourceTable("strFlightNumber"))
                lstShowResults.Items.Add("Flight Date: " & vbTab & drSourceTable("dtmFlightDate"))
                lstShowResults.Items.Add("Departure: " & vbTab & drSourceTable("dtmTimeofDeparture"))
                lstShowResults.Items.Add("Arrival: " & vbTab & vbTab & drSourceTable("dtmTimeOfLanding"))
                lstShowResults.Items.Add("Miles: " & vbTab & vbTab & drSourceTable("intMilesFlown"))
                lstShowResults.Items.Add("Seat: " & vbTab & vbTab & drSourceTable("strSeat"))
                lstShowResults.Items.Add("  ")
                lstShowResults.Items.Add("=======================================")

                intTotalMiles += CInt(drSourceTable("intMilesFlown"))
            End While

            ' Display total miles in a label
            lblTotalPastMiles.Text = "Total Miles to be Flown: " & intTotalMiles.ToString()

            drSourceTable.Close()
            CloseDatabaseConnection()

        Catch ex As Exception
            MessageBox.Show(ex.Message)
        End Try

    End Sub
End Class