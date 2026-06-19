CREATE PROCEDURE uspSelectPilots(
	@intCurrentPilot_ID AS INTEGER
)

AS
BEGIN

SELECT strFirstName
		,strLastName
		,intEmployeeID
		,dtmDateofHire
		,dtmDateofTermination
		,dtmDateofLicense
		,intPilotRoleID
FROM TPilots 
Where intPilotID = @intCurrentPilot_ID

END