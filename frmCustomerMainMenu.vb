Public Class frmCustomerMainMenu
    Private Sub btnUpdateProfile_Click(sender As Object, e As EventArgs) Handles btnUpdateProfile.Click

        Dim frmUpdateCustomer As New frmUpdateCustomer

        frmUpdateCustomer.ShowDialog()

    End Sub

    Private Sub btnAddFlights_Click(sender As Object, e As EventArgs) Handles btnAddFlights.Click

        Dim frmBookFlight As New frmBookFlight

        frmBookFlight.ShowDialog()

    End Sub

    Private Sub btnPastFlights_Click(sender As Object, e As EventArgs) Handles btnPastFlights.Click

        Dim frmCustomerPastFlights As New frmCustomerPastFlights

        frmCustomerPastFlights.ShowDialog()

    End Sub

    Private Sub btnFutureFlights_Click(sender As Object, e As EventArgs) Handles btnFutureFlights.Click

        Dim frmCustomerFutureFlights As New frmCustomerFutureFlights

        frmCustomerFutureFlights.ShowDialog()

    End Sub

    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        Close()

    End Sub
End Class