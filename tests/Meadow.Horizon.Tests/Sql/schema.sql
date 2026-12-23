-- Nachbau der Tabellen, die Meadow.Horizon liest: nur die benutzten Spalten, mit den Typen
-- der echten Datenbank. Damit laufen die Abfragen im Test gegen einen echten SQL Server.
CREATE USER BenchmarkReadOnly WITHOUT LOGIN;
ALTER ROLE db_datareader ADD MEMBER BenchmarkReadOnly;

CREATE TABLE dbo.SytLocation (LocId smallint NOT NULL PRIMARY KEY, LocName nvarchar(50) NULL);

CREATE TABLE dbo.CurAnimalAttentionList (
    AalId int NOT NULL PRIMARY KEY,
    AalAniId int NOT NULL,
    AalAttTooLate bit NULL,
    AalAttTooLow bit NULL,
    AalAttColor bit NULL,
    AalFailedMilkingAtt bit NULL,
    AalExpectedCalvingAtt bit NULL,
    AalExpectedDryOffAtt bit NULL,
    AalInHeatAtt bit NULL,
    AalInseminateAtt bit NULL,
    AalInseminateVirginAtt bit NULL,
    AalNoHeatAtt bit NULL,
    AalPregnancyCheckAtt bit NULL,
    AalAttConductivity bit NULL,
    AalAttSCC bit NULL,
    AalAttSCCChr bit NULL,
    AalRuminationMinutes int NULL
);

CREATE TABLE dbo.CurAnimalHealthReport (
    AhrId int NOT NULL PRIMARY KEY,
    AhrAniId int NOT NULL,
    AhrSickChance smallint NULL,
    AhrAcuteAttention bit NULL
);

CREATE TABLE dbo.DemAstronaut (
    AstDevId smallint NOT NULL PRIMARY KEY,
    AstLastLinerChange datetime NOT NULL,
    AstLastBrushChange datetime NULL,
    AstLastSleeveChange datetime NULL,
    AstLastPumpChange datetime NULL
);

CREATE TABLE dbo.DemDevice (
    DevId smallint NOT NULL PRIMARY KEY,
    DevLocId smallint NOT NULL,
    DevDstId tinyint NOT NULL,
    DevName nvarchar(50) NOT NULL,
    DevDescription nvarchar(255) NULL,
    DevSerialNumber nvarchar(50) NULL,
    DevActive bit NOT NULL,
    DevDtyId smallint NOT NULL,
    DevDeleted bit NOT NULL,
    DevVersion nvarchar(50) NULL
);

CREATE TABLE dbo.DemDeviceIndication (
    DinId int NOT NULL PRIMARY KEY,
    DinDevId smallint NOT NULL,
    DinCreationTime datetime NULL,
    DinResetTime datetime NULL,
    DinEndTime datetime NULL,
    DinIndicationId int NULL
);

CREATE TABLE dbo.DemDeviceStatus (
    DstId tinyint NOT NULL PRIMARY KEY,
    DstMessage nvarchar(50) NOT NULL
);

CREATE TABLE dbo.DemDeviceType (
    DtyId smallint NOT NULL PRIMARY KEY,
    DtyName nvarchar(50) NOT NULL,
    DtyDtcId tinyint NOT NULL
);

CREATE TABLE dbo.DemDeviceTypeCategory (
    DtcId tinyint NOT NULL PRIMARY KEY,
    DtcDeviceTypeCategory nvarchar(50) NOT NULL
);

CREATE TABLE dbo.DemIndication (
    IndId int NOT NULL PRIMARY KEY,
    IndItyId tinyint NULL,
    IndDescription nvarchar(500) NULL
);

CREATE TABLE dbo.DemIndicationType (
    ItyId tinyint NOT NULL PRIMARY KEY,
    ItyName nvarchar(50) NOT NULL
);

CREATE TABLE dbo.HeatConfirmation (
    HcoId tinyint NOT NULL PRIMARY KEY,
    HcoName nvarchar(50) NOT NULL
);

CREATE TABLE dbo.HeatDetectionMethod (
    HdmId tinyint NOT NULL PRIMARY KEY,
    HdmName nvarchar(50) NOT NULL
);

CREATE TABLE dbo.HemAnimal (
    AniId int NOT NULL PRIMARY KEY,
    AniLocId smallint NOT NULL,
    AniGenId tinyint NOT NULL,
    AniGroId int NOT NULL,
    AniMotherId int NULL,
    AnSirId int NULL,
    AniRstId tinyint NULL,
    AniPstId tinyint NULL,
    AniName nvarchar(50) NULL,
    AniDescription nvarchar(255) NULL,
    AniUserNumber bigint NULL,
    AniLifeNumber nvarchar(15) NULL,
    AniBirthday datetime NULL,
    AniActive bit NOT NULL,
    AniMotherLifeNumber nvarchar(15) NULL,
    AniFatherLifeNumber nvarchar(15) NULL,
    AniDeleted bit NOT NULL,
    AniRowTimeStamp datetime NOT NULL
);

CREATE TABLE dbo.HemDiagnoses (
    DiaId int NOT NULL PRIMARY KEY,
    DiaAniId int NOT NULL,
    DiaDisId smallint NOT NULL,
    DiaDate datetime NOT NULL,
    DiaLocationLF bit NOT NULL,
    DiaLocationRF bit NOT NULL,
    DiaLocationLR bit NOT NULL,
    DiaLocationRR bit NOT NULL,
    DiaRemarks nvarchar(255) NULL,
    DiaWithMilk datetime NULL,
    DiaWithMeat datetime NULL,
    DiaTplId smallint NULL
);

CREATE TABLE dbo.HemGroup (
    GroId int NOT NULL PRIMARY KEY,
    GroName nvarchar(50) NOT NULL,
    GroDescription nvarchar(255) NULL,
    GroActive bit NOT NULL,
    GroNumber int NOT NULL,
    GroDeleted bit NOT NULL
);

CREATE TABLE dbo.HemMedicationUsed (
    MusId int NOT NULL PRIMARY KEY,
    MusDiaId int NOT NULL,
    MusMedId smallint NOT NULL,
    MusDosage numeric(10,2) NOT NULL,
    MusInterval smallint NOT NULL,
    MusIntervalTimeUniId smallint NOT NULL,
    MusAmountofTimes smallint NOT NULL,
    MusDosageUniId smallint NOT NULL,
    MusStartTreatmentDate datetime NOT NULL,
    TotalMedicineUsed numeric(16,2) NULL,
    MusBatchNumber nvarchar(50) NULL,
    MusMrtId tinyint NULL,
    MusAppliedTeat nvarchar(2) NULL
);

CREATE TABLE dbo.HemTransfer (
    TraId bigint NOT NULL PRIMARY KEY,
    TraTrtId smallint NOT NULL,
    TraAniId int NOT NULL,
    TraDate datetime NOT NULL,
    TraRemarks nvarchar(255) NULL,
    TraTreId smallint NULL
);

CREATE TABLE dbo.LimBirthRemark (
    BreId smallint NOT NULL PRIMARY KEY,
    BreDescription nvarchar(255) NULL
);

CREATE TABLE dbo.LimDeviceVisitRefusalType (
    DrtId smallint NOT NULL PRIMARY KEY,
    DrttExplanation nvarchar(50) NOT NULL
);

CREATE TABLE dbo.LimDisease (
    DisId smallint NOT NULL PRIMARY KEY,
    DisDcaId int NOT NULL,
    DisName nvarchar(200) NULL
);

CREATE TABLE dbo.LimDiseaseCategory (
    DcaId int NOT NULL PRIMARY KEY,
    DcaName nvarchar(50) NOT NULL
);

CREATE TABLE dbo.LimFeed (
    FeeId smallint NOT NULL PRIMARY KEY,
    FeeName nvarchar(50) NOT NULL
);

CREATE TABLE dbo.LimGender (
    GenId tinyint NOT NULL PRIMARY KEY,
    GenName nvarchar(50) NULL
);

CREATE TABLE dbo.LimInseminationType (
    ItyId tinyint NOT NULL PRIMARY KEY,
    ItyName nvarchar(50) NULL
);

CREATE TABLE dbo.LimMedicine (
    MedId smallint NOT NULL PRIMARY KEY,
    MedName nvarchar(100) NOT NULL
);

CREATE TABLE dbo.LimMedicineRouteType (
    MrtId tinyint NOT NULL PRIMARY KEY,
    MrtName nvarchar(50) NOT NULL
);

CREATE TABLE dbo.LimMilkDestination (
    MdeId tinyint NOT NULL PRIMARY KEY,
    MdeName nvarchar(50) NOT NULL
);

CREATE TABLE dbo.LimMilkVisitResultType (
    MrtId smallint NOT NULL PRIMARY KEY,
    MrtExplanation nvarchar(50) NOT NULL
);

CREATE TABLE dbo.LimPregnancyType (
    PtyId tinyint NOT NULL PRIMARY KEY,
    PtyName nvarchar(50) NULL
);

CREATE TABLE dbo.LimProductionStatusType (
    PstId tinyint NOT NULL PRIMARY KEY,
    PstName nvarchar(50) NOT NULL
);

CREATE TABLE dbo.LimReproductionStatusType (
    RstId tinyint NOT NULL PRIMARY KEY,
    RstName nvarchar(50) NOT NULL
);

CREATE TABLE dbo.LimSire (
    SirId int NOT NULL PRIMARY KEY,
    SirName nvarchar(200) NULL,
    SirLifeNumber nvarchar(15) NULL,
    SirCode nvarchar(50) NULL
);

CREATE TABLE dbo.LimTransferReason (
    TreId smallint NOT NULL PRIMARY KEY,
    TreDescription nvarchar(255) NULL,
    TreName nvarchar(50) NULL
);

CREATE TABLE dbo.LimTransferReasonType (
    TrtId smallint NOT NULL PRIMARY KEY,
    TrtName nvarchar(50) NOT NULL
);

CREATE TABLE dbo.LimTreatmentPlan (
    TplId smallint NOT NULL PRIMARY KEY,
    TplName nvarchar(50) NOT NULL
);

CREATE TABLE dbo.LimUnit (
    UniId smallint NOT NULL PRIMARY KEY,
    UniName nvarchar(50) NOT NULL
);

CREATE TABLE dbo.PrmActivityScr (
    AscId bigint NOT NULL PRIMARY KEY,
    AscAniId int NOT NULL,
    AscCellTime datetime NOT NULL,
    AscActivity smallint NULL,
    AscHeatSickChange100 smallint NULL,
    AscActivityChange smallint NULL,
    AscRuminationMinutes smallint NULL,
    AscCalvingDistressAlertProbability int NULL,
    AscHealthIndex100 int NULL
);

CREATE TABLE dbo.PrmBulkTank (
    BtaId int NOT NULL PRIMARY KEY,
    BtaTankCollection datetime NULL,
    BtaFat decimal(9,4) NOT NULL,
    BtaProtein decimal(9,4) NOT NULL,
    BtaLactose decimal(9,4) NULL,
    BtaSCC int NULL,
    BtaFFA decimal(9,2) NULL
);

CREATE TABLE dbo.PrmCowHealth (
    PchId int NOT NULL PRIMARY KEY,
    PchAniId int NOT NULL,
    PchCalculationDate datetime NOT NULL,
    PchSickChance int NOT NULL
);

CREATE TABLE dbo.PrmDeviceVisit (
    DviId bigint NOT NULL PRIMARY KEY,
    DviDevId smallint NOT NULL,
    DviAniId int NOT NULL,
    DviStartTime datetime NOT NULL,
    DviEndTime datetime NOT NULL,
    DviMilkVisit bit NOT NULL,
    DviFeedVisit bit NOT NULL,
    DviRoutingVisit bit NOT NULL,
    DviRefusal bit NOT NULL,
    DviFailure bit NOT NULL,
    DviDrtId smallint NULL
);

CREATE TABLE dbo.PrmFeedAppliedDaily (
    FadId bigint NOT NULL PRIMARY KEY,
    FadAniId int NULL,
    FadDate datetime NULL,
    FadFeeId smallint NULL,
    FadCalculatedAmount decimal(18,2) NULL,
    FadTotalAmount decimal(18,2) NULL,
    FadTotalItake int NULL,
    FadRestFeed int NULL,
    FadPrice decimal(18,2) NULL
);

CREATE TABLE dbo.PrmMilkDayProduction (
    MdpId int NOT NULL PRIMARY KEY,
    MdpAniId int NOT NULL,
    MdpProductionDate datetime NOT NULL,
    MdpDayProduction decimal(4,1) NULL,
    MdpDayProductionMAvg decimal(4,1) NULL,
    MdpMilkings int NULL,
    MdpRefusals int NULL,
    MdpFailures int NULL,
    MdpFatPercentage decimal(4,2) NULL,
    MdpProteinPercentage decimal(4,2) NULL,
    MdpSCC int NULL,
    MdpAverageWeight decimal(7,2) NULL,
    MdpOfficial bit NOT NULL,
    MdpLactosePercentage decimal(4,2) NULL
);

CREATE TABLE dbo.PrmMilkLactationProduction (
    MlpLacId int NOT NULL PRIMARY KEY,
    MlpMilkProduction int NULL,
    MlpMilkProductionAvg decimal(18,1) NULL,
    MlpFatPercentage decimal(4,2) NULL,
    MlpProteinPercentage decimal(4,2) NULL,
    Mlp305DayRealizedProduction decimal(18,2) NULL,
    Mlp305DayEstimatedProduction decimal(18,2) NULL
);

CREATE TABLE dbo.PrmMilkVisit (
    MviId int NOT NULL PRIMARY KEY,
    MviDviId bigint NULL,
    MviMilkYield decimal(4,1) NULL,
    MviMilkYieldExp decimal(4,1) NULL,
    MviMilkDuration int NULL,
    MviMilkSpeedMax decimal(3,1) NULL,
    MviWeight smallint NULL,
    MviMilkTemperature decimal(4,1) NULL,
    MviMrtId smallint NULL,
    MviMilkDestination tinyint NULL,
    MviLFMilkYield decimal(4,1) NULL,
    MviLFConductivity tinyint NULL,
    MviLFSCC smallint NULL,
    MviLRMilkYield decimal(4,1) NULL,
    MviLRConductivity tinyint NULL,
    MviLRSCC smallint NULL,
    MviRFMilkYield decimal(4,1) NULL,
    MviRFConductivity tinyint NULL,
    MviRFSCC smallint NULL,
    MviRRMilkYield decimal(4,1) NULL,
    MviRRConductivity tinyint NULL,
    MviRRSCC smallint NULL,
    MviMilkFat decimal(6,4) NULL,
    MviMilkProtein decimal(6,4) NULL,
    MviLFMastitisAtt bit NULL,
    MviLRMastitisAtt bit NULL,
    MviRFMastitisAtt bit NULL,
    MviRRMastitisAtt bit NULL,
    MviMilkLactose decimal(6,4) NULL,
    MviCellCountUdder int NULL
);

CREATE TABLE dbo.PrmRobotPerformance (
    RpeId bigint NOT NULL PRIMARY KEY,
    RpeDevId smallint NULL,
    RpeDate datetime NULL,
    RpeNumberOfCows int NULL,
    RpeMilkingsPerCow decimal(18,1) NULL,
    RpeTotalMilkWithFailed decimal(18,1) NULL,
    RpeTotalMilkSeparated decimal(18,1) NULL,
    RpeMilkPerCow decimal(18,1) NULL,
    RpeMilkPerMilking decimal(18,1) NULL,
    RpeMilkSpeed decimal(18,1) NULL,
    RpeNumberOfMilkings int NULL,
    RpeNumberOfFailures int NULL,
    RpeNumberOfRefusals int NULL,
    RpePercMilking decimal(18,2) NULL,
    RpePercFree decimal(18,2) NULL,
    RpeBoxTime int NULL,
    RpeConnectTime int NULL
);

CREATE TABLE dbo.PrmTagDaily (
    PtdId int NOT NULL PRIMARY KEY,
    PtdAniId int NOT NULL,
    PtdDate datetime NOT NULL,
    PtdRumination int NULL,
    PtdEating int NULL,
    PtdResting int NULL,
    PtdOther int NULL,
    PtdActivityTrend int NULL
);

CREATE TABLE dbo.RemHeat (
    HeaId int NOT NULL,
    HeaLacId int NOT NULL,
    HeaDate datetime NOT NULL,
    HeaRemarks nvarchar(500) NULL,
    HeaDetectionMethod tinyint NULL,
    HeaConfirmationId tinyint NULL,
    HeaProbability tinyint NULL,
    HeaDeleted bit NOT NULL
);

CREATE TABLE dbo.RemInsemination (
    InsId int NOT NULL PRIMARY KEY,
    InsNumber int NOT NULL,
    InsDate datetime NOT NULL,
    InsItyId tinyint NOT NULL,
    InsSirId int NULL,
    InsChargeNumber nvarchar(50) NULL,
    InsLacId int NULL,
    InsRemarks nvarchar(255) NULL
);

CREATE TABLE dbo.RemLactation (
    LacId int NOT NULL PRIMARY KEY,
    LacAniId int NOT NULL,
    LacNumber smallint NOT NULL,
    LacDryOffDate datetime NULL,
    LacCalvingDate datetime NOT NULL,
    LacBreId smallint NULL,
    LacNoOfCalves smallint NOT NULL,
    LacColostrumDate datetime NULL,
    LacCalf1 int NULL,
    LacCalf2 int NULL,
    LacCalf3 int NULL,
    LacRemarks nvarchar(255) NULL
);

CREATE TABLE dbo.RemPregnancy (
    PreId int NOT NULL PRIMARY KEY,
    PreLacId int NOT NULL,
    PreDate datetime NOT NULL,
    PrePtyId tinyint NOT NULL,
    PreInsId int NULL,
    PreRemark nvarchar(255) NULL,
    PreMultipleBirth bit NOT NULL
);
