CREATE TABLE MOM_MeetingType (
    MeetingTypeID INT PRIMARY KEY,
    MeetingTypeName NVARCHAR(100) NOT NULL,
    Remarks NVARCHAR(100) NOT NULL,
    Created DATETIME DEFAULT GETDATE(),
    Modified DATETIME NOT NULL
);

INSERT INTO MOM_MeetingType
(MeetingTypeName, Remarks, Created, Modified)
VALUES
('Faculty Meeting', 'Discussion among teaching staff', '2024-06-01 10:00:00', '2024-06-01 10:30:00'),
('Department Meeting', 'Department-level academic planning', '2024-06-05 11:00:00', '2024-06-05 11:45:00'),
('Student Council Meeting', 'Student representatives discussion', '2024-06-10 14:00:00', '2024-06-10 14:40:00'),
('Exam Committee Meeting', 'Exam schedule and evaluation planning', '2024-06-15 09:30:00', '2024-06-15 10:15:00'),
('Admission Committee Meeting', 'Admission process discussion', '2024-06-20 12:00:00', '2024-06-20 12:30:00'),
('Placement Cell Meeting', 'Campus placement planning', '2024-06-25 15:00:00', '2024-06-25 15:45:00'),
('Parent-Teacher Meeting', 'Interaction with parents', '2024-07-01 10:00:00', '2024-07-01 11:00:00');

select * from MOM_MeetingType

CREATE TABLE MOM_Department (
    DepartmentID INT PRIMARY KEY,
    DepartmentName NVARCHAR(100) NOT NULL,
    Created DATETIME DEFAULT GETDATE(),
    Modified DATETIME NOT NULL
);

INSERT INTO MOM_Department (DepartmentName, Created, Modified)
VALUES
('Computer Science', '2024-06-01 09:00:00', '2024-06-01 09:30:00'),
('Information Technology', '2024-06-02 09:00:00', '2024-06-02 09:30:00'),
('Mechanical Engineering', '2024-06-03 09:00:00', '2024-06-03 09:30:00'),
('Electrical Engineering', '2024-06-04 09:00:00', '2024-06-04 09:30:00'),
('Civil Engineering', '2024-06-05 09:00:00', '2024-06-05 09:30:00'),
('Management Studies', '2024-06-06 09:00:00', '2024-06-06 09:30:00'),
('Science & Humanities', '2024-06-07 09:00:00', '2024-06-07 09:30:00');

select * from MOM_Department

CREATE TABLE MOM_MeetingVenue (
    MeetingVenueID INT PRIMARY KEY,
    MeetingVenueName NVARCHAR(100) NOT NULL,
    Created DATETIME DEFAULT GETDATE(),
    Modified DATETIME NOT NULL
);

INSERT INTO MOM_MeetingVenue (MeetingVenueName, Created, Modified)
VALUES
('Conference Hall', '2024-06-01 10:00:00', '2024-06-01 10:30:00'),
('Seminar Hall', '2024-06-02 11:00:00', '2024-06-02 11:30:00'),
('Board Room', '2024-06-03 12:00:00', '2024-06-03 12:30:00'),
('Auditorium', '2024-06-04 14:00:00', '2024-06-04 14:45:00'),
('Classroom A-101', '2024-06-05 09:00:00', '2024-06-05 09:30:00'),
('Placement Cell', '2024-06-06 15:00:00', '2024-06-06 15:30:00'),
('Online (Google Meet)', '2024-06-07 16:00:00', '2024-06-07 16:30:00');

select * from MOM_MeetingVenue  

CREATE TABLE MOM_Meetings (
    MeetingID INT PRIMARY KEY,
    MeetingDate DATETIME NOT NULL,
    MeetingVenueID INT NOT NULL,
    MeetingTypeID INT NOT NULL,
    DepartmentID INT NOT NULL,
    MeetingDescription NVARCHAR(250) NULL,
    DocumentPath NVARCHAR(250) NULL,
    Created DATETIME DEFAULT GETDATE(),
    Modified DATETIME NOT NULL,
    IsCancelled BIT NULL,
    CancellationDateTime DATETIME NULL,
    CancellationReason NVARCHAR(250) NULL,

    CONSTRAINT FK_Meetings_Venue
        FOREIGN KEY (MeetingVenueID)
        REFERENCES MOM_MeetingVenue(MeetingVenueID),

    CONSTRAINT FK_Meetings_Type
        FOREIGN KEY (MeetingTypeID)
        REFERENCES MOM_MeetingType(MeetingTypeID),

    CONSTRAINT FK_Meetings_Department
        FOREIGN KEY (DepartmentID)
        REFERENCES MOM_Department(DepartmentID)
);

INSERT INTO MOM_Meetings
(MeetingDate, MeetingVenueID, MeetingTypeID, DepartmentID,
 MeetingDescription, DocumentPath, Modified, IsCancelled,
 CancellationDateTime, CancellationReason)
VALUES
('2024-06-01 10:00:00', 2, 2, 2,
 'Faculty meeting on academic planning',
 'docs/faculty_meeting.pdf',
 GETDATE(), 0, NULL, NULL),

-- 2
('2024-06-05 11:00:00', 3, 3, 3,
 'Department meeting for semester schedule',
 'docs/department_schedule.pdf',
 GETDATE(), 0, NULL, NULL),

('2024-06-10 14:00:00', 4, 4, 4,
 'Student council discussion on events',
 'docs/student_council.pdf',
 GETDATE(), 0, NULL, NULL),

('2024-06-15 09:30:00', 5, 5, 5,
 'Exam committee meeting',
 'docs/exam_committee.pdf',
 GETDATE(), 0, NULL, NULL),

('2024-06-20 12:00:00', 6, 6, 6,
 'Admission committee discussion',
 NULL,
 GETDATE(), 1,
 '2024-06-20 10:30:00',
 'Key members unavailable'),

('2024-06-25 15:00:00', 7, 7, 7,
 'Placement cell strategy meeting',
 'docs/placement_plan.pdf',
 GETDATE(), 0, NULL, NULL),

('2024-07-01 10:00:00', 8, 8, 8,
 'Parent-teacher interaction meeting',
 'docs/ptm_minutes.pdf',
 GETDATE(), 0, NULL, NULL);

 select * from MOM_Meetings

CREATE TABLE MOM_Staff (
    StaffID INT PRIMARY KEY,
    DepartmentID INT NOT NULL,
    StaffName NVARCHAR(50) NOT NULL,
    MobileNo NVARCHAR(20) NOT NULL,
    EmailAddress NVARCHAR(50) NOT NULL,
    Remarks NVARCHAR(250) NULL,
    Created DATETIME DEFAULT GETDATE(),
    Modified DATETIME NOT NULL,

    CONSTRAINT FK_Staff_Department
        FOREIGN KEY (DepartmentID)
        REFERENCES MOM_Department(DepartmentID)
);

INSERT INTO MOM_Staff
(DepartmentID, StaffName, MobileNo, EmailAddress, Remarks, Created, Modified)
VALUES
(2, 'Dr. Amit Sharma', '9876543210', 'amit.sharma@college.edu',
 'Head of Department', '2024-06-01 09:00:00', '2024-06-01 09:30:00'),

(3, 'Prof. Neha Patel', '9876543211', 'neha.patel@college.edu',
 'Senior Faculty', '2024-06-02 09:00:00', '2024-06-02 09:30:00'),

(4, 'Mr. Rahul Mehta', '9876543212', 'rahul.mehta@college.edu',
 'Lab Coordinator', '2024-06-03 09:00:00', '2024-06-03 09:30:00'),

(5, 'Ms. Priya Desai', '9876543213', 'priya.desai@college.edu',
 'Assistant Professor', '2024-06-04 09:00:00', '2024-06-04 09:30:00'),

(6, 'Dr. Sanjay Verma', '9876543214', 'sanjay.verma@college.edu',
 'Exam Committee Member', '2024-06-05 09:00:00', '2024-06-05 09:30:00'),

(7, 'Mrs. Kavita Joshi', '9876543215', 'kavita.joshi@college.edu',
 'Placement Cell Coordinator', '2024-06-06 09:00:00', '2024-06-06 09:30:00'),

(8, 'Mr. Ankit Shah', '9876543216', 'ankit.shah@college.edu',
 'Administrative Staff', '2024-06-07 09:00:00', '2024-06-07 09:30:00');

 select * from MOM_Staff

CREATE TABLE MOM_MeetingMember (
    MeetingMemberID INT PRIMARY KEY,
    MeetingID INT NOT NULL,
    StaffID INT NOT NULL,
    IsPresent BIT NOT NULL,
    Remarks NVARCHAR(250) NULL,
    Created DATETIME DEFAULT GETDATE(),
    Modified DATETIME NOT NULL,

    CONSTRAINT FK_MeetingMember_Meeting
        FOREIGN KEY (MeetingID)
        REFERENCES MOM_Meetings(MeetingID),

    CONSTRAINT FK_MeetingMember_Staff
        FOREIGN KEY (StaffID)
        REFERENCES MOM_Staff(StaffID)
);

INSERT INTO MOM_MeetingMember
(MeetingID, StaffID, IsPresent, Remarks, Created, Modified)
VALUES
(1, 1, 1, 'Attended full meeting', '2024-06-01 10:00:00', '2024-06-01 12:00:00'),

(2, 2, 1, 'Active participation', '2024-06-01 10:00:00', '2024-06-01 12:00:00'),

(3, 3, 0, 'On leave', '2024-06-01 10:00:00', '2024-06-01 12:00:00'),

(4, 4, 1, 'Presented department report', '2024-06-05 11:00:00', '2024-06-05 13:00:00'),

(5, 5, 1, 'Meeting coordinator', '2024-06-05 11:00:00', '2024-06-05 13:00:00'),

(6, 6, 1, 'Student activity discussion', '2024-06-10 14:00:00', '2024-06-10 16:00:00'),

(7, 7, 0, 'Out of station', '2024-06-10 14:00:00', '2024-06-10 16:00:00');

select * from MOM_MeetingMember