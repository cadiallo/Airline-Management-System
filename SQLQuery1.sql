CREATE PROCEDURE uspShowTotalMilesPerAttendant
AS
BEGIN

SELECT SUM(TF.intMilesFlown) as TotalPerAttendant
		,TA.strFirstName
		,TA.strLastName
FROM TAttendants as TA 
	LEFT JOIN TAttendantFlights as TAF
	ON TA.intAttendantID = TAF.intAttendantID
    LEFT JOIN TFlights as TF
    ON TF.intFlightID = TAF.intFlightID
Group By TA.strFirstName, TA.strLastName

END