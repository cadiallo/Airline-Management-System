CREATE PROCEDURE uspListPilotPastFlights(
	@intCurrentPilot_ID AS INTEGER,
	@Date AS DATE
)
AS
BEGIN

SELECT TF.strFlightNumber
		,TF.dtmFlightDate
        ,TF.dtmTimeofDeparture
		,TF.dtmTimeOfLanding
        ,TF.intMilesFlown
FROM TPilotFlights TPF
JOIN TFlights TF 
	ON TPF.intFlightID = TF.intFlightID
WHERE TPF.intPilotID = @intCurrentPilot_ID
	AND TF.dtmFlightDate < @Date
ORDER BY TF.dtmFlightDate DESC

END