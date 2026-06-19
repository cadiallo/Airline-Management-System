Public Class frmAdministrationMain
    Private Sub btnExit_Click(sender As Object, e As EventArgs) Handles btnExit.Click

        Close()

    End Sub

    Private Sub btnManagePilot_Click(sender As Object, e As EventArgs) Handles btnManagePilot.Click

        Dim frmManagePilots As New frmManagePilots

        frmManagePilots.ShowDialog()

    End Sub

    Private Sub btnManageAttendant_Click(sender As Object, e As EventArgs) Handles btnManageAttendant.Click

        Dim frmManageAttendants As New frmManageAttendants

        frmManageAttendants.ShowDialog()

    End Sub

    Private Sub btnStatistics_Click(sender As Object, e As EventArgs) Handles btnStatistics.Click

        Dim frmStatistics As New frmStatistics

        frmStatistics.ShowDialog()

    End Sub

    Private Sub btnCreateFutureFlights_Click(sender As Object, e As EventArgs) Handles btnCreateFutureFlights.Click

        Dim frmCreateFlights As New frmCreateFlights

        frmCreateFlights.ShowDialog()

    End Sub
End Class