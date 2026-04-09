-- SP_MOM_MeetingType_SelectAll pt
ALTER PROC SP_MOM_MeetingType_SelectAll
    @SearchText VARCHAR(255) = NULL
as
begin
	select 
     [dbo].MOM_MeetingType.[MeetingTypeID]
    ,[dbo].MOM_MeetingType.[MeetingTypeName]
    ,[dbo].MOM_MeetingType.[Remarks]
    ,[dbo].MOM_MeetingType.[Created]
    ,[dbo].MOM_MeetingType.[Modified]
    from MOM_MeetingType
    WHERE (@SearchText IS NULL 
           OR MeetingTypeName LIKE '%' + @SearchText + '%')
end

-- SP_MOM_MeetingType_Insert "Parlament attack" , nice , '2025/01/12' , '2025/12/21'
alter PROC SP_MOM_MeetingType_Insert
    @MeetingTypeName NVARCHAR(50),
    @Remarks NVARCHAR(50)
AS
BEGIN
    INSERT INTO MOM_MeetingType
        (MeetingTypeName, Remarks, Created, Modified)
    VALUES
        (@MeetingTypeName, @Remarks, GETDATE(), GETDATE());
END;

-- SP_MOM_MeetingType_Delete 1
CREATE PROC SP_MOM_MeetingType_Delete
@MeetingTypeID int
as
begin 
    delete from MOM_MeetingType where MeetingTypeID = @MeetingTypeID
end

-- SP_MOM_MeetingType_Update 2 , "PTM" , 'nice' ,'2025/01/21' , '2025/01/21'
alter PROC SP_MOM_MeetingType_Update
    @MeetingTypeID int,
    @MeetingTypeName NVARCHAR(50),
    @Remarks NVARCHAR(50)
as
begin
    update MOM_MeetingType
    set 
    MeetingTypeName = @MeetingTypeName,
    Remarks = @Remarks,
    Modified = GetDATE()
    where MeetingTypeID = @MeetingTypeID
end


-- SP_MOM_MeetingType_SelectbyID 2
ALTER PROC SP_MOM_MeetingType_SelectbyID
@MeetingTypeID int
as
begin 
    select 
     [dbo].MOM_MeetingType.[MeetingTypeID]
    ,[dbo].MOM_MeetingType.[MeetingTypeName]
    ,[dbo].MOM_MeetingType.[Remarks]
    ,[dbo].MOM_MeetingType.[Created]
    ,[dbo].MOM_MeetingType.[Modified]
    from MOM_MeetingType 
    where MeetingTypeID = @MeetingTypeID
end

CREATE PROCEDURE [dbo].[PR_MOM_MeetingTypeDropDown]
AS
BEGIN
    SELECT MeetingTypeID, MeetingTypeName
    FROM MOM_MeetingType
    ORDER BY MeetingTypeName
END