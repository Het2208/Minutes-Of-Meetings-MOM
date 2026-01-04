-- SP_MOM_Staff_SelectAll
alter PROC SP_MOM_Staff_SelectAll
AS
BEGIN
    SELECT
        ms.StaffID,
        d.DepartmentName,
        ms.StaffName,
        ms.MobileNo,
        ms.EmailAddress,
        ms.Remarks,
        ms.Created,
        ms.Modified
    FROM MOM_Staff ms
    inner join MOM_Department d
    on ms.DepartmentID = d.DepartmentID
END


-- SP_MOM_Staff_Insert
CREATE PROC SP_MOM_Staff_Insert
    @DepartmentID INT,
    @StaffName NVARCHAR(50),
    @MobileNo NVARCHAR(20),
    @EmailAddress NVARCHAR(50),
    @Remarks NVARCHAR(250),
    @Created DATETIME,
    @Modified DATETIME
AS
BEGIN
    INSERT INTO MOM_Staff
    (
        DepartmentID,
        StaffName,
        MobileNo,
        EmailAddress,
        Remarks,
        Created,
        Modified
    )
    VALUES
    (
        @DepartmentID,
        @StaffName,
        @MobileNo,
        @EmailAddress,
        @Remarks,
        @Created,
        @Modified
    )
END


-- SP_MOM_Staff_Update
CREATE PROC SP_MOM_Staff_Update
    @StaffID INT,
    @DepartmentID INT,
    @StaffName NVARCHAR(50),
    @MobileNo NVARCHAR(20),
    @EmailAddress NVARCHAR(50),
    @Remarks NVARCHAR(250),
    @Created DATETIME,
    @Modified DATETIME
AS
BEGIN
    UPDATE MOM_Staff
    SET
        DepartmentID = @DepartmentID,
        StaffName = @StaffName,
        MobileNo = @MobileNo,
        EmailAddress = @EmailAddress,
        Remarks = @Remarks,
        Created = @Created,
        Modified = @Modified
    WHERE StaffID = @StaffID
END


-- SP_MOM_Staff_Delete
CREATE PROC SP_MOM_Staff_Delete
    @StaffID INT
AS
BEGIN
    DELETE FROM MOM_Staff
    WHERE StaffID = @StaffID
END


-- SP_MOM_Staff_SelectByID
CREATE PROC SP_MOM_Staff_SelectByID
    @StaffID INT
AS
BEGIN
    SELECT
        [dbo].MOM_Staff.[StaffID],
        [dbo].MOM_Staff.[DepartmentID],
        [dbo].MOM_Staff.[StaffName],
        [dbo].MOM_Staff.[MobileNo],
        [dbo].MOM_Staff.[EmailAddress],
        [dbo].MOM_Staff.[Remarks],
        [dbo].MOM_Staff.[Created],
        [dbo].MOM_Staff.[Modified]
    FROM MOM_Staff
    WHERE StaffID = @StaffID
END

