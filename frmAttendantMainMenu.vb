Public Class frmAttendantMainMenu
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        Close()

    End Sub

    Private Sub btnUpdateProfile_Click(sender As Object, e As EventArgs) Handles btnUpdateProfile.Click

        Dim frmUpdateAttendant As New frmUpdateAttendant

        frmUpdateAttendant.ShowDialog()

    End Sub

    Private Sub btnPastFlights_Click(sender As Object, e As EventArgs) Handles btnPastFlights.Click

        Dim frmAttendantPastFlights As New frmAttendantPastFlights

        frmAttendantPastFlights.ShowDialog()

    End Sub

    Private Sub btnFutureFlights_Click(sender As Object, e As EventArgs) Handles btnFutureFlights.Click

        Dim frmAttendantFutureFlights As New frmAttendantFutureFlights

        frmAttendantFutureFlights.ShowDialog()

    End Sub
End Class