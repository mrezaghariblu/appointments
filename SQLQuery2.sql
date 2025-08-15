

-- Table 4: Appointments (Main Table)
CREATE TABLE Appointments (
    AppointmentID INT IDENTITY(1,1) PRIMARY KEY,
    AppointmentType NVARCHAR(20) NOT NULL,
    ParticipantType NVARCHAR(15) NOT NULL,
    IndividualNationalCode NVARCHAR(10),
    OrganizationID INT,
    IsGroupMeeting BIT DEFAULT 0,
    GroupSize INT DEFAULT 1,
    GroupDescription NVARCHAR(200),
    AppointmentDate DATE NOT NULL,
    AppointmentDateShamsi NVARCHAR(10) NOT NULL,
    ScheduledStartTime DATETIME NOT NULL,
    ScheduledEndTime DATETIME,
    ActualStartTime DATETIME,
    ActualEndTime DATETIME,
    LocationID INT NOT NULL,
    Subject NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX),
    MeetingType NVARCHAR(20),
    AppointmentStatus NVARCHAR(20) DEFAULT 'تایید شده',
    Priority NVARCHAR(10) DEFAULT 'عادی',
    TransportType NVARCHAR(20),
    AccompanyingPersons NVARCHAR(200),
    SecurityLevel NVARCHAR(15),
    RefreshmentNeeded BIT DEFAULT 0,
    EquipmentNeeded NVARCHAR(200),
    Notes NVARCHAR(MAX),
    CreateDate DATETIME DEFAULT GETDATE(),
    ModifyDate DATETIME,
    CreatedBy NVARCHAR(50),
    ReminderSent BIT DEFAULT 0,
    FOREIGN KEY (IndividualNationalCode) REFERENCES Individuals(NationalCode),
    FOREIGN KEY (OrganizationID) REFERENCES Organizations(OrganizationID),
    FOREIGN KEY (LocationID) REFERENCES Locations(LocationID)
);

