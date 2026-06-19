CREATE PROCEDURE uspAverageMile(
	@Date AS DATE
)
AS
BEGIN

SELECT AVG(TF.intMilesFlown) as AverageMilesFlown
FROM TFlights as TF 
where TF.dtmFlightDate < @Date

END
