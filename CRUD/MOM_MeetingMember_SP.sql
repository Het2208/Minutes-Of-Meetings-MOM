-- SP_MOM_MeetingMember_SelectAll p
alter PROC SP_MOM_MeetingMember_SelectAll
    @SearchText VARCHAR(255) = NULL
AS
BEGIN
    SELECT
        mm.MeetingMemberID,
        mt.MeetingTypeName,
        ms.StaffName,
        mm.IsPresent,
        mm.Remarks,
        mm.Created,
        mm.Modified
    FROM MOM_MeetingMember mm
    inner join MOM_Staff ms
    on mm.StaffID = ms.StaffID
    inner join MOM_Meetings mme
    on mm.MeetingID = mme.MeetingID
    inner join MOM_MeetingType mt
    on mt.MeetingTypeID = mme.MeetingTypeID
    WHERE (@SearchText IS NULL 
           OR mt.MeetingTypeName LIKE '%' + @SearchText + '%')
END


-- SP_MOM_MeetingMember_Insert
CREATE PROC SP_MOM_MeetingMember_Insert
    @MeetingID INT,
    @StaffID INT,
    @IsPresent BIT,
    @Remarks NVARCHAR(250),
    @Created DATETIME,
    @Modified DATETIME
AS
BEGIN
    INSERT INTO MOM_MeetingMember
    (
        MeetingID,
        StaffID,
        IsPresent,
        Remarks,
        Created,
        Modified
    )
    VALUES
    (
        @MeetingID,
        @StaffID,
        @IsPresent,
        @Remarks,
        @Created,
        @Modified
    )
END


-- SP_MOM_MeetingMember_Update
CREATE PROC SP_MOM_MeetingMember_Update
    @MeetingMemberID INT,
    @MeetingID INT,
    @StaffID INT,
    @IsPresent BIT,
    @Remarks NVARCHAR(250),
    @Created DATETIME,
    @Modified DATETIME
AS
BEGIN
    UPDATE MOM_MeetingMember
    SET
        MeetingID = @MeetingID,
        StaffID = @StaffID,
        IsPresent = @IsPresent,
        Remarks = @Remarks,
        Created = @Created,
        Modified = @Modified
    WHERE MeetingMemberID = @MeetingMemberID
END


-- SP_MOM_MeetingMember_Delete
CREATE PROC SP_MOM_MeetingMember_Delete
    @MeetingMemberID INT
AS
BEGIN
    DELETE FROM MOM_MeetingMember
    WHERE MeetingMemberID = @MeetingMemberID
END


-- SP_MOM_MeetingMember_SelectByID
CREATE PROC SP_MOM_MeetingMember_SelectByID
    @MeetingMemberID INT
AS
BEGIN
    SELECT
        [dbo].MOM_MeetingMember.[MeetingMemberID],
        [dbo].MOM_MeetingMember.[MeetingID],
        [dbo].MOM_MeetingMember.[StaffID],
        [dbo].MOM_MeetingMember.[IsPresent],
        [dbo].MOM_MeetingMember.[Remarks],
        [dbo].MOM_MeetingMember.[Created],
        [dbo].MOM_MeetingMember.[Modified]
    FROM MOM_MeetingMember
    WHERE MeetingMemberID = @MeetingMemberID
END
