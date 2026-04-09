-- SP_MOM_MeetingVenue_SelectAll
alter PROC SP_MOM_MeetingVenue_SelectAll
    @SearchText VARCHAR(255) = NULL
AS
BEGIN
    SELECT
        [dbo].MOM_MeetingVenue.[MeetingVenueID],
        [dbo].MOM_MeetingVenue.[MeetingVenueName],
        [dbo].MOM_MeetingVenue.[Created],
        [dbo].MOM_MeetingVenue.[Modified]
    FROM MOM_MeetingVenue
    WHERE (@SearchText IS NULL 
           OR MeetingVenueName LIKE '%' + @SearchText + '%')
END


-- SP_MOM_MeetingVenue_Insert "Conference Hall", '2025/01/12', '2025/01/21'
Alter PROC SP_MOM_MeetingVenue_Insert
    @MeetingVenueName NVARCHAR(100)
AS
BEGIN
    INSERT INTO MOM_MeetingVenue
        (MeetingVenueName, Created, Modified)
    VALUES
        (@MeetingVenueName, GETDATE(), GETDATE())
END


-- SP_MOM_MeetingVenue_Delete 1
CREATE PROC SP_MOM_MeetingVenue_Delete
    @MeetingVenueID INT
AS
BEGIN
    DELETE FROM MOM_MeetingVenue
    WHERE MeetingVenueID = @MeetingVenueID
END


-- SP_MOM_MeetingVenue_Update 4 ,  "Board Rooom"
alter PROC SP_MOM_MeetingVenue_Update
    @MeetingVenueID INT,
    @MeetingVenueName NVARCHAR(100)
AS
BEGIN
    UPDATE MOM_MeetingVenue
    SET
        MeetingVenueName = @MeetingVenueName,
        Modified = GETDATE()
    WHERE MeetingVenueID = @MeetingVenueID
END


-- SP_MOM_MeetingVenue_SelectbyID 1
CREATE PROC SP_MOM_MeetingVenue_SelectbyID
    @MeetingVenueID INT
AS
BEGIN
    SELECT
        [dbo].MOM_MeetingVenue.[MeetingVenueID],
        [dbo].MOM_MeetingVenue.[MeetingVenueName],
        [dbo].MOM_MeetingVenue.[Created],
        [dbo].MOM_MeetingVenue.[Modified]
    FROM MOM_MeetingVenue
    WHERE MeetingVenueID = @MeetingVenueID
END


CREATE PROCEDURE [dbo].[PR_MOM_MeetingVenue_DropDown]
AS
BEGIN
    SELECT MeetingVenueID, MeetingVenueName
    FROM MOM_MeetingVenue
    ORDER BY MeetingVenueName
END