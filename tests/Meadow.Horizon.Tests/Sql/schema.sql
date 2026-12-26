-- Nachbau der Tabellen, die Meadow.Horizon liest: nur die benutzten Spalten, mit den Typen
-- der echten Datenbank. Die DEFAULTs gibt es dort nicht, sie halten nur seed.sql kurz.
-- VwRptCowReproduction und vwsickincidences sind in Horizon Sichten.
-- Damit laufen die Abfragen im Test gegen einen echten SQL Server.
CREATE USER BenchmarkReadOnly WITHOUT LOGIN;
ALTER ROLE db_datareader ADD MEMBER BenchmarkReadOnly;

CREATE TABLE dbo.SytLocation (
    LocId smallint NOT NULL PRIMARY KEY,
    LocName nvarchar(50) NULL,
    LocDescription nvarchar(255) NULL,
    LocActive bit NOT NULL DEFAULT 0,
    LocBarnId int NULL,
    LocIsDeleted bit NOT NULL DEFAULT 0
);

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
    AalRuminationMinutes int NULL,
    AalMilkInterval decimal(10,2) NULL,
    AalAttentionInterval decimal(10,3) NULL,
    AalAttTooLowProduction decimal(4,1) NULL,
    AalAttTooLowProductionMAvg decimal(4,1) NULL,
    AalActivityMeasurementTime datetime NULL,
    AalActivity smallint NULL,
    AalActivityHeatProbability smallint NULL,
    AalActivityPeriodAverage decimal(7,1) NULL,
    AalActivityDeviation decimal(7,1) NULL,
    AalFirstHeatAtt bit NULL,
    AalExpectedFirstHeatDate datetime NULL,
    AalActivityMaxHeatProb smallint NULL,
    AalActivityMaxCellTime datetime NULL,
    AalRestingReference decimal(9,4) NULL,
    AalRuminationReference decimal(9,4) NULL,
    AalEatingReference decimal(9,4) NULL,
    AalRestingMinutes int NULL,
    AalEatingMinutes int NULL,
    AalInactiveMinutes int NULL
);

CREATE TABLE dbo.CurAnimalHealthReport (
    AhrId int NOT NULL PRIMARY KEY,
    AhrAniId int NOT NULL,
    AhrSickChance smallint NULL,
    AhrAcuteAttention bit NULL,
    AhrHealthChance smallint NULL,
    AhrAttentionFieldToolTipName nvarchar(2000) NULL,
    AhrAttentionFieldToolTipValue nvarchar(2000) NULL,
    AhrAttentionFieldToolTipLine nvarchar(2000) NULL,
    AhrAttentionFieldToolTipUnit nvarchar(2000) NULL,
    AhrAcuteInactiveDuration int NULL
);

CREATE TABLE dbo.DemAstronaut (
    AstDevId smallint NOT NULL PRIMARY KEY,
    AstLastLinerChange datetime NOT NULL,
    AstLastBrushChange datetime NULL,
    AstLastSleeveChange datetime NULL,
    AstLastPumpChange datetime NULL,
    AstSppId tinyint NOT NULL DEFAULT 0,
    AstMilkoMeter int NULL,
    AstMilkoMeterUpdateTime datetime NULL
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
    DevVersion nvarchar(50) NULL,
    DevAddress int NOT NULL DEFAULT 0,
    DevLastMessageCode smallint NOT NULL DEFAULT 0,
    DevUrl nvarchar(1000) NULL,
    DevApiKey nvarchar(250) NULL,
    DevModelNumber varchar(64) NULL,
    DevConfigs nvarchar(max) NULL
);

CREATE TABLE dbo.DemDeviceIndication (
    DinId int NOT NULL PRIMARY KEY,
    DinDevId smallint NOT NULL,
    DinCreationTime datetime NULL,
    DinResetTime datetime NULL,
    DinEndTime datetime NULL,
    DinIndicationId int NULL,
    DinParam1 int NULL,
    DinParam2 int NULL,
    DinParam3 int NULL,
    DinParam4 int NULL
);

CREATE TABLE dbo.DemDeviceStatus (
    DstId tinyint NOT NULL PRIMARY KEY,
    DstMessage nvarchar(50) NOT NULL
);

CREATE TABLE dbo.DemDeviceType (
    DtyId smallint NOT NULL PRIMARY KEY,
    DtyName nvarchar(50) NOT NULL,
    DtyDtcId tinyint NOT NULL,
    DtyDtfId smallint NOT NULL DEFAULT 0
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
    AniRowTimeStamp datetime NOT NULL,
    AniLabId int NULL,
    AniHcoId smallint NULL,
    AniResponderNumber nvarchar(32) NULL,
    AniKeep bit NOT NULL DEFAULT 0,
    AniUserAsSire bit NOT NULL DEFAULT 0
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
    DiaTplId smallint NULL,
    DiaConId smallint NULL,
    DiaPrescriptionNr nvarchar(50) NULL
);

CREATE TABLE dbo.HemGroup (
    GroId int NOT NULL PRIMARY KEY,
    GroName nvarchar(50) NOT NULL,
    GroDescription nvarchar(255) NULL,
    GroActive bit NOT NULL,
    GroNumber int NOT NULL,
    GroDeleted bit NOT NULL,
    GroAutomatic bit NOT NULL DEFAULT 0,
    GroPriority smallint NOT NULL DEFAULT 0,
    GroDefault bit NOT NULL DEFAULT 0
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
    MusAppliedTeat nvarchar(2) NULL,
    MusCommited bit NOT NULL DEFAULT 0,
    MusExpirationDate datetime NULL
);

CREATE TABLE dbo.HemTransfer (
    TraId bigint NOT NULL PRIMARY KEY,
    TraTrtId smallint NOT NULL,
    TraAniId int NOT NULL,
    TraDate datetime NOT NULL,
    TraRemarks nvarchar(255) NULL,
    TraTreId smallint NULL,
    TraConId smallint NULL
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
    DisName nvarchar(200) NULL,
    DisCurePeriod smallint NULL,
    DisOfficialCode nvarchar(50) NULL,
    DisDescription nvarchar(255) NULL,
    DisActive bit NOT NULL DEFAULT 0
);

CREATE TABLE dbo.LimDiseaseCategory (
    DcaId int NOT NULL PRIMARY KEY,
    DcaName nvarchar(50) NOT NULL
);

CREATE TABLE dbo.LimFeed (
    FeeId smallint NOT NULL PRIMARY KEY,
    FeeName nvarchar(50) NOT NULL,
    FeeFtyId tinyint NOT NULL DEFAULT 0,
    FeeDescription nvarchar(255) NULL,
    FeeOrganicContent decimal(7,1) NULL,
    FeeOrganicContentUniId smallint NULL,
    FeeStructure smallint NULL,
    FeeProteinContent decimal(7,1) NULL,
    FeeProteinContentUniId smallint NULL,
    FeeEnergyContent decimal(7,1) NULL,
    FeeEnergyContentUniId smallint NULL,
    FeeDryMatter decimal(7,2) NULL,
    FeeDryMatterContentUniId smallint NULL,
    FeeActive bit NOT NULL DEFAULT 0,
    FeeDeleted bit NOT NULL DEFAULT 0,
    FeeAttentionLevel int NULL,
    FeeLastFillDate datetime NULL,
    FeeTotalContent int NULL,
    FeePrice decimal(9,6) NULL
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
    MedName nvarchar(100) NOT NULL,
    MedMcaId smallint NOT NULL DEFAULT 0,
    MedRegistrationCode varchar(50) NULL,
    MedBrandName nvarchar(50) NULL,
    MedMeatWithhold decimal(5,0) NOT NULL DEFAULT 0,
    MedMeatWithholdUniId smallint NOT NULL DEFAULT 0,
    MedMilkWithhold decimal(5,0) NOT NULL DEFAULT 0,
    MedMilkWithholdUniId smallint NOT NULL DEFAULT 0,
    MedStorageDays smallint NULL,
    MedActive bit NOT NULL DEFAULT 0,
    MedAdviseTreatmentDosage decimal(6,2) NULL,
    MedAdviseTreatmentDosageUnit smallint NULL,
    MedNrOfTreatments tinyint NULL,
    MedInterval smallint NULL,
    MedIntervalUnitId smallint NULL,
    MedMrtId tinyint NULL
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
    SirCode nvarchar(50) NULL,
    SirAniId int NULL,
    SirNumber bigint NULL,
    SirInFarm bit NOT NULL DEFAULT 0,
    SirDescription nvarchar(255) NULL,
    SirActive bit NOT NULL DEFAULT 0,
    SirDeleted bit NOT NULL DEFAULT 0,
    SirSexedGenderTypeId int NULL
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
    TplName nvarchar(50) NOT NULL,
    TplDisId smallint NULL,
    TplAdvice nvarchar(255) NULL,
    TplRemark nvarchar(255) NULL,
    TplContinuation nvarchar(255) NULL,
    TplActive bit NOT NULL DEFAULT 0,
    TplIsDeleted bit NOT NULL DEFAULT 0,
    TplTptId tinyint NULL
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
    AscHealthIndex100 int NULL,
    AscAttentionValue int NULL,
    AscRuminationChange100 smallint NULL,
    AscRuminationMinutesAvg smallint NULL,
    AscRuminationMinutesSd smallint NULL,
    AscRuminationSumEightHours smallint NULL,
    AscRuminationSumEightHoursAvg smallint NULL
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
    DviDrtId smallint NULL,
    DviAccustomize bit NULL,
    DviIntervalTime int NULL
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
    FadPrice decimal(18,2) NULL,
    FadLeftOver int NULL,
    FadTakeOver int NULL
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
    MdpLactosePercentage decimal(4,2) NULL,
    MdpISK decimal(4,1) NULL,
    MdpMilkingsMAvg decimal(4,2) NULL,
    MdpRefusalsMAvg decimal(5,2) NULL,
    MdpFailuresMAvg decimal(5,2) NULL,
    MdpSmoothedWeight decimal(6,2) NULL,
    MdpSmoothedWeightChange decimal(6,2) NULL,
    MdpAccumulatedWeightLoss decimal(6,2) NULL,
    MdpDprId smallint NULL
);

CREATE TABLE dbo.PrmMilkLactationProduction (
    MlpLacId int NOT NULL PRIMARY KEY,
    MlpMilkProduction int NULL,
    MlpMilkProductionAvg decimal(18,1) NULL,
    MlpFatPercentage decimal(4,2) NULL,
    MlpProteinPercentage decimal(4,2) NULL,
    Mlp305DayRealizedProduction decimal(18,2) NULL,
    Mlp305DayEstimatedProduction decimal(18,2) NULL,
    MlpSeparatedMilk int NULL,
    MlpFatAbs decimal(6,2) NULL,
    MlpProteinAbs decimal(6,2) NULL,
    MlpLactationValue tinyint NULL,
    MlpMilkingsAvg decimal(18,2) NULL,
    MlpRefusalsAvg decimal(18,2) NULL,
    MlpFailuresAvg decimal(18,2) NULL,
    MlpMilkSpeedAvg decimal(18,2) NULL,
    MlpTotalFailures int NULL,
    MlpTotalAmounFeed int NULL,
    MlpRestFeed int NULL,
    MlpTotalAmountFeedAvg decimal(10,1) NULL,
    MlpLactosePercentage decimal(4,2) NULL,
    MlpLactoseAbs decimal(6,2) NULL,
    MlpDryOffEstimatedProduction decimal(18,2) NULL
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
    MviCellCountUdder int NULL,
    MviAttachments tinyint NULL,
    MviMilkYieldMAvg decimal(4,1) NULL,
    MviBottleNumber int NULL,
    MviWeightMAvg smallint NULL,
    MviWeightMAvgDev smallint NULL,
    MviVacuumLevel decimal(3,1) NULL,
    MviMilkDestReason tinyint NULL,
    MviConsecFailes tinyint NULL,
    MviPreTreatmentTime int NULL,
    MviConnectTime int NULL,
    MviPostTreatmentTime int NULL,
    MviMilkTime int NULL,
    MviLFDeadMilkTime int NULL,
    MviLFDeadMilkTimeMAvg int NULL,
    MviLFMilkTime int NULL,
    MviLFXPosition smallint NULL,
    MviLFYPosition smallint NULL,
    MviLFZPosition smallint NULL,
    MviLFAttachments tinyint NULL,
    MviLFTeatWidth tinyint NULL,
    MviLFTeatLength tinyint NULL,
    MviLFRedReflection smallint NULL,
    MviLFGreenReflection smallint NULL,
    MviLFiBlueReflection smallint NULL,
    MviLFConductivityMAvg tinyint NULL,
    MviLFFailedMilkYield decimal(4,1) NULL,
    MviLFAttachmentTime int NULL,
    MviLFSCCCatSumLast3 tinyint NULL,
    MviLFSCCCatSumLast6 tinyint NULL,
    MviLFMilkTemperatureAttention bit NULL,
    MviLFWateryMilk tinyint NULL,
    MviLRDeadMilkTime int NULL,
    MviLRDeadMilkTimeMAvg int NULL,
    MviLRMilkTime int NULL,
    MviLRXPosition smallint NULL,
    MviLRYPosition smallint NULL,
    MviLRZPosition smallint NULL,
    MviLRAttachments tinyint NULL,
    MviLRTeatWidth tinyint NULL,
    MviLRTeatLength tinyint NULL,
    MviLRRedReflection smallint NULL,
    MviLRGreenReflection smallint NULL,
    MviLRiBlueReflection smallint NULL,
    MviLRConductivityMAvg tinyint NULL,
    MviLRFailedMilkYield decimal(4,1) NULL,
    MviLRAttachmentTime int NULL,
    MviLRSCCCatSumLast3 tinyint NULL,
    MviLRSCCCatSumLast6 tinyint NULL,
    MviLRMilkTemperatureAttention bit NULL,
    MviLRWateryMilk tinyint NULL,
    MviRFDeadMilkTime int NULL,
    MviRFDeadMilkTimeMAvg int NULL,
    MviRFMilkTime int NULL,
    MviRFXPosition smallint NULL,
    MviRFYPosition smallint NULL,
    MviRFZPosition smallint NULL,
    MviRFAttachments tinyint NULL,
    MviRFTeatWidth tinyint NULL,
    MviRFTeatLength tinyint NULL,
    MviRFRedReflection smallint NULL,
    MviRFGreenReflection smallint NULL,
    MviRFiBlueReflection smallint NULL,
    MviRFConductivityMAvg tinyint NULL,
    MviRFFailedMilkYield decimal(4,1) NULL,
    MviRFAttachmentTime int NULL,
    MviRFSCCCatSumLast3 tinyint NULL,
    MviRFSCCCatSumLast6 tinyint NULL,
    MviRFMilkTemperatureAttention bit NULL,
    MviRFWateryMilk tinyint NULL,
    MviRRDeadMilkTime int NULL,
    MviRRMilkTime int NULL,
    MviRRDeadMilkTimeMAvg int NULL,
    MviRRXPosition smallint NULL,
    MviRRYPosition smallint NULL,
    MviRRZPosition smallint NULL,
    MviRRAttachments tinyint NULL,
    MviRRTeatWidth tinyint NULL,
    MviRRTeatLength tinyint NULL,
    MviRRRedReflection smallint NULL,
    MviRRGreenReflection smallint NULL,
    MviRRiBlueReflection smallint NULL,
    MviRRConductivityMAvg tinyint NULL,
    MviRRFailedMilkYield decimal(4,1) NULL,
    MviRRAttachmentTime int NULL,
    MviRRSCCCatSumLast3 tinyint NULL,
    MviRRSCCCatSumLast6 tinyint NULL,
    MviRRMilkTemperatureAttention bit NULL,
    MviRRWateryMilk tinyint NULL,
    MviLFColourCodeName nvarchar(50) NULL,
    MviLRColourCodeName nvarchar(50) NULL,
    MviRFColourCodeName nvarchar(50) NULL,
    MviRRColourCodeName nvarchar(50) NULL,
    MviIsMilkAttention bit NULL,
    MviLFColourAlert bit NULL,
    MviLFECAlert bit NULL,
    MviLFDMTAlert bit NULL,
    MviLFYieldPercAlert bit NULL,
    MviLRColourAlert bit NULL,
    MviLRECAlert bit NULL,
    MviLRDMTAlert bit NULL,
    MviLRYieldPercAlert bit NULL,
    MviRFColourAlert bit NULL,
    MviRFECAlert bit NULL,
    MviRFDMTAlert bit NULL,
    MviRFYieldPercAlert bit NULL,
    MviRRColourAlert bit NULL,
    MviRRECAlert bit NULL,
    MviRRDMTAlert bit NULL,
    MviRRYieldPercAlert bit NULL,
    MviIsTempAttention bit NULL,
    MviLFSccAtt bit NULL,
    MviLRSccAtt bit NULL,
    MviRFSccAtt bit NULL,
    MviRRSccAtt bit NULL,
    MviBigMilkDropAtt bit NULL,
    MviLFAttSCCChr bit NULL,
    MviLRAttSCCChr bit NULL,
    MviRFAttSCCChr bit NULL,
    MviRRAttSCCChr bit NULL,
    MviCellCountUdderGeoMean int NULL,
    MviCellCountUdderChrPercentage decimal(5,2) NULL,
    MviCellCountUdderChrAtt bit NULL,
    MviCellCountUdderHerdImpact decimal(18,2) NULL,
    MviLRCupTakeOffReason int NULL,
    MviRRCupTakeOffReason int NULL,
    MviRFCupTakeOffReason int NULL,
    MviLFCupTakeOffReason int NULL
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
    RpeConnectTime int NULL,
    RpeTotalMilkAvg decimal(18,1) NULL,
    RpeMilkDeviation decimal(18,1) NULL,
    RpeMaxMilkSpeed decimal(18,1) NULL,
    RpeTimeMilking int NULL,
    RpeTimeFree int NULL,
    RpeDeadMilkTimeAvgLF decimal(18,2) NULL,
    RpeDeadMilkTimeAvgRF decimal(18,2) NULL,
    RpeDeadMilkTimeAvgLR decimal(18,2) NULL,
    RpeDeadMilkTimeAvgRR decimal(18,2) NULL,
    RpeMilkTimeAvgLF decimal(18,2) NULL,
    RpeMilkTimeAvgRF decimal(18,2) NULL,
    RpeMilkTimeAvgLR decimal(18,2) NULL,
    RpeMilkTimeAvgRR decimal(18,2) NULL,
    RpeConductivityAvgLF tinyint NULL,
    RpeConductivityAvgRF tinyint NULL,
    RpeConductivityAvgLR tinyint NULL,
    RpeConductivityAvgRR tinyint NULL,
    RpeFrontScansNr decimal(18,1) NULL,
    RpeMilkDuration int NULL,
    RpeMilkYieldPerBoxTime decimal(18,1) NULL,
    RpeUdderScansNr decimal(18,1) NULL,
    RpePostTreatmenTime int NULL,
    RpePreTreatmentTime int NULL,
    RpeRearScansNr decimal(18,1) NULL,
    RpeTreatmentTime int NULL,
    RpeNumberOfCowsFeed int NULL,
    RpeNumberOfFeedVisits int NULL,
    RpeFeed1Fed decimal(18,1) NULL,
    RpeFeed2Fed decimal(18,1) NULL,
    RpeFeed3Fed decimal(18,1) NULL,
    RpeFeed4Fed decimal(18,1) NULL,
    RpeFeed5Fed decimal(18,1) NULL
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
    HeaDeleted bit NOT NULL,
    HeaExpirationDate datetime NULL,
    HeaCommencementDate datetime NULL,
    HeaConfirmationDate datetime NULL
);

CREATE TABLE dbo.RemInsemination (
    InsId int NOT NULL PRIMARY KEY,
    InsNumber int NOT NULL,
    InsDate datetime NOT NULL,
    InsItyId tinyint NOT NULL,
    InsSirId int NULL,
    InsChargeNumber nvarchar(50) NULL,
    InsLacId int NULL,
    InsRemarks nvarchar(255) NULL,
    InsSequenceNumber smallint NOT NULL DEFAULT 0,
    InsConId smallint NULL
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
    LacRemarks nvarchar(255) NULL,
    LacDryOffConId smallint NULL,
    LacCalfRemarks nvarchar(255) NULL
);

CREATE TABLE dbo.RemPregnancy (
    PreId int NOT NULL PRIMARY KEY,
    PreLacId int NOT NULL,
    PreDate datetime NOT NULL,
    PrePtyId tinyint NOT NULL,
    PreInsId int NULL,
    PreRemark nvarchar(255) NULL,
    PreMultipleBirth bit NOT NULL,
    PreConId smallint NULL
);

CREATE TABLE dbo.CurAnimalAttention (
    AatAniId int NOT NULL DEFAULT 0,
    AatHeatDate datetime NULL,
    AatHeat int NULL,
    AatHeatInseminationWindow int NULL,
    AatHealthIndexDate datetime NULL,
    AatHealthIndex decimal(9,2) NULL,
    AatDistressType tinyint NULL,
    AatDistress int NULL,
    AatDistressStartDate datetime NULL,
    AatTagMaintenanceId nvarchar(100) NULL,
    AatTagMaintenanceRecommendedActionId nvarchar(100) NULL,
    AatSuspectedForAbortion tinyint NULL,
    AatTagSoftwareVersion nvarchar(50) NULL,
    AatTagLastUpdated datetime NULL,
    AatTagType nvarchar(100) NULL
);

CREATE TABLE dbo.CurAnimalAttUdderHealth (
    AuhAniId int NULL,
    AuhDviendTime datetime NULL,
    AuhIsLastMilking bit NULL,
    AuhisLFConductivity bit NULL,
    AuhisLRConductivity bit NULL,
    AuhisRFConductivity bit NULL,
    AuhisRRConductivity bit NULL,
    AuhisLFColorCode bit NULL,
    AuhisLRColorCode bit NULL,
    AuhisRFColorCode bit NULL,
    AuhisRRColorCode bit NULL,
    AuhisLFSCC bit NULL,
    AuhisLRSCC bit NULL,
    AuhisRFSCC bit NULL,
    AuhisRRSCC bit NULL,
    AuhiAttCount int NULL,
    AuhUdderHealthAtt bit NULL,
    AuhisCellCountUdder bit NULL,
    AuhMilkDrop bit NULL,
    AuhIsNewAttention bit NULL
);

CREATE TABLE dbo.CurAnimalFeedCalculationResult (
    AfcAniId int NOT NULL DEFAULT 0,
    AfcFeeId smallint NOT NULL DEFAULT 0,
    AfcAmountBeforeCorrection decimal(18,2) NOT NULL DEFAULT 0,
    AfcLastUpdated datetime NOT NULL DEFAULT '19000101'
);

CREATE TABLE dbo.CurAnimalLastVisit (
    AlvAniId int NOT NULL DEFAULT 0,
    AlvDviId bigint NULL,
    AlvSuccessMilkDviId bigint NULL,
    AlvFeedDviId bigint NULL,
    AlvMdpId int NULL,
    AlvRefusalsSinceSuccess smallint NULL,
    AlvFailuresSinceSuccess smallint NULL,
    AlvFailureMilkYieldSinceSuccess decimal(4,1) NULL,
    AlvNVisits decimal(3,1) NULL,
    AlvMilkInterval int NULL,
    AlvAttentionInterval int NULL,
    AlvGrazingInterval int NULL
);

CREATE TABLE dbo.DemDeviceSensorChanged (
    DscId int NOT NULL DEFAULT 0,
    DscDevId smallint NOT NULL DEFAULT 0,
    DscDate datetime NOT NULL DEFAULT '19000101',
    DscTeat char(2) NOT NULL DEFAULT '',
    DscSensorId int NOT NULL DEFAULT 0
);

CREATE TABLE dbo.DemDeviceTypeFamily (
    DtfId smallint NOT NULL DEFAULT 0,
    DtfName nvarchar(50) NOT NULL DEFAULT ''
);

CREATE TABLE dbo.DemIndicationIndex (
    IniIndId int NOT NULL DEFAULT 0,
    IniLdiItemId bigint NOT NULL DEFAULT 0
);

CREATE TABLE dbo.DlmAdvice (
    AdvAniId int NOT NULL DEFAULT 0,
    AdvDate smalldatetime NOT NULL DEFAULT '19000101',
    AdvMilkPrice decimal(19,4) NULL,
    AdvCOpt decimal(9,4) NULL,
    AdvIOpt decimal(9,4) NULL,
    AdvCPractical decimal(9,4) NULL,
    AdvIPractical decimal(9,4) NULL
);

CREATE TABLE dbo.DPR_BenDeviceInfo (
    BenDeviceInfoId int NOT NULL DEFAULT 0,
    BenDevId int NOT NULL DEFAULT 0,
    BenDate datetime NOT NULL DEFAULT '19000101',
    BenDifSerialNumber varchar(max) NOT NULL DEFAULT '',
    BenRunningHours int NULL,
    BenRunningHoursPerMilk int NULL,
    BenCompressorStarts int NULL
);

CREATE TABLE dbo.DPR_BenDownTime (
    DwtId int NOT NULL DEFAULT 0,
    DwtDevId int NOT NULL DEFAULT 0,
    DwtCreationTime datetime NOT NULL DEFAULT '19000101',
    DwtReason smallint NOT NULL DEFAULT 0,
    DwtFailureIndicationId smallint NOT NULL DEFAULT 0,
    DwtDuration int NOT NULL DEFAULT 0
);

CREATE TABLE dbo.FeedAdditionalTable (
    AftId int NOT NULL DEFAULT 0,
    AftName nvarchar(50) NULL,
    AftAniId int NULL,
    AftGroId int NULL
);

CREATE TABLE dbo.FeedAdditionalTableDetail (
    AfdId int NOT NULL DEFAULT 0,
    AfdAfdId int NULL,
    AfdAftId int NULL,
    AfdDtyId tinyint NULL,
    AfdDay smallint NULL,
    AfdMilkyield decimal(18,3) NULL,
    AfdHiddenRecord bit NOT NULL DEFAULT 0
);

CREATE TABLE dbo.FeedAdditionalTableSetting (
    AfsId int NOT NULL DEFAULT 0,
    AfsFeeId smallint NOT NULL DEFAULT 0
);

CREATE TABLE dbo.FeedAdditionalTableSettingIndex (
    AfiAfdId int NOT NULL DEFAULT 0,
    AfiAfsId int NOT NULL DEFAULT 0,
    AfiValue decimal(18,3) NOT NULL DEFAULT 0
);

CREATE TABLE dbo.HemAnimalLocationHistory (
    AlhId int NOT NULL DEFAULT 0,
    AlhAniId int NOT NULL DEFAULT 0,
    AlhAniLocId smallint NOT NULL DEFAULT 0,
    AlhStartDate datetime NOT NULL DEFAULT '19000101',
    AlhEndDate datetime NOT NULL DEFAULT '19000101'
);

CREATE TABLE dbo.HemBreed (
    BreId smallint NOT NULL DEFAULT 0,
    BreBcoId smallint NOT NULL DEFAULT 0,
    BreAniId int NOT NULL DEFAULT 0,
    BrePercentage float NOT NULL DEFAULT 0
);

CREATE TABLE dbo.HemDiagnosesAction (
    DacId int NOT NULL DEFAULT 0,
    DacDiaId int NOT NULL DEFAULT 0,
    DacTypeId tinyint NOT NULL DEFAULT 0,
    DacDate datetime NOT NULL DEFAULT '19000101',
    DacCompleted bit NOT NULL DEFAULT 0,
    DacConId smallint NULL,
    DacAppliedDate datetime NULL
);

CREATE TABLE dbo.HemHerd (
    HerId int NOT NULL DEFAULT 0,
    HerName nvarchar(50) NOT NULL DEFAULT '',
    HerDeleted bit NOT NULL DEFAULT 0
);

CREATE TABLE dbo.HemScore (
    ScoId int NOT NULL DEFAULT 0,
    ScoAniId int NOT NULL DEFAULT 0,
    ScoClaw smallint NULL,
    ScoBody decimal(18,2) NULL,
    ScoBreast decimal(18,2) NULL,
    ScoDatetime datetime NOT NULL DEFAULT '19000101',
    ScoConId smallint NULL,
    ScoWeight decimal(7,3) NULL,
    ScoTemperature decimal(9,1) NULL,
    ScoBHB decimal(9,1) NULL
);

CREATE TABLE dbo.LimArea (
    AreId smallint NOT NULL DEFAULT 0,
    AreName nvarchar(50) NOT NULL DEFAULT ''
);

CREATE TABLE dbo.LimBreedCountry (
    BcoId smallint NOT NULL DEFAULT 0,
    BcoName nvarchar(50) NOT NULL DEFAULT ''
);

CREATE TABLE dbo.LimContact (
    ConId smallint NOT NULL DEFAULT 0,
    ConName nvarchar(50) NOT NULL DEFAULT ''
);

CREATE TABLE dbo.LimDataProvider (
    DprId smallint NOT NULL DEFAULT 0,
    DprName nvarchar(50) NULL
);

CREATE TABLE dbo.LimDayType (
    DtyId tinyint NOT NULL DEFAULT 0,
    DtyName nvarchar(50) NULL
);

CREATE TABLE dbo.LimFeedDetailHistory (
    FdhId int NOT NULL DEFAULT 0,
    FdhFeeId smallint NOT NULL DEFAULT 0,
    FdhInserted datetime NOT NULL DEFAULT '19000101',
    FdhPrice decimal(9,6) NULL,
    FdhDryMatter decimal(7,2) NULL
);

CREATE TABLE dbo.LimFeedType (
    FtyId tinyint NOT NULL DEFAULT 0,
    FtyName nvarchar(50) NOT NULL DEFAULT ''
);

CREATE TABLE dbo.LimHairColor (
    HcoId smallint NOT NULL DEFAULT 0,
    HcoName nvarchar(50) NOT NULL DEFAULT ''
);

CREATE TABLE dbo.LimLabel (
    LabId int NOT NULL DEFAULT 0,
    LabName nvarchar(50) NOT NULL DEFAULT ''
);

CREATE TABLE dbo.LimMedicineCategory (
    McaId smallint NOT NULL DEFAULT 0,
    McaName nvarchar(50) NOT NULL DEFAULT ''
);

CREATE TABLE dbo.LimMilkDestinationReasonType (
    MdsId tinyint NOT NULL DEFAULT 0,
    MdsName nvarchar(50) NOT NULL DEFAULT ''
);

CREATE TABLE dbo.LimReminder (
    RemId bigint NOT NULL DEFAULT 0,
    RemAniId int NOT NULL DEFAULT 0,
    RemDays datetime NOT NULL DEFAULT '19000101',
    RemBeforeDays int NULL,
    RemComment nvarchar(max) NOT NULL DEFAULT '',
    RemEndNow bit NULL,
    RemRcaId smallint NULL
);

CREATE TABLE dbo.LimReminderCategory (
    RcaId smallint NOT NULL DEFAULT 0,
    RcaName nvarchar(max) NOT NULL DEFAULT ''
);

CREATE TABLE dbo.LimRoutingTrigger (
    RrtId smallint NOT NULL DEFAULT 0,
    RrtName nvarchar(50) NOT NULL DEFAULT ''
);

CREATE TABLE dbo.LimSeparationType (
    StyId smallint NOT NULL DEFAULT 0,
    StyName nvarchar(50) NULL
);

CREATE TABLE dbo.LimSettingEnum (
    SenId smallint NOT NULL DEFAULT 0,
    SenName nvarchar(50) NOT NULL DEFAULT ''
);

CREATE TABLE dbo.LimSpareParts (
    SppId tinyint NOT NULL DEFAULT 0,
    SppName nvarchar(50) NOT NULL DEFAULT '',
    SppMaxNumOfMilkings int NOT NULL DEFAULT 0
);

CREATE TABLE dbo.LimTreatmentPlanActionType (
    TpaId tinyint NOT NULL DEFAULT 0,
    TpaName nvarchar(50) NOT NULL DEFAULT ''
);

CREATE TABLE dbo.LimTreatmentPlanType (
    TptId tinyint NOT NULL DEFAULT 0,
    TptName nvarchar(50) NOT NULL DEFAULT ''
);

CREATE TABLE dbo.LimTreatPlanMedicine (
    TpmId smallint NOT NULL DEFAULT 0,
    TpmMedId smallint NULL,
    TpmTplId smallint NOT NULL DEFAULT 0,
    TpmDosage decimal(6,2) NULL,
    TpmDosageUniId smallint NULL,
    TpmInterval smallint NULL,
    TpmIntervalTimeUniId smallint NULL,
    TpmAmountofTimes smallint NULL,
    TpmTpaId tinyint NULL,
    TpmDay int NULL,
    TpmMrtId tinyint NULL,
    TpmHour int NULL
);

CREATE TABLE dbo.PrmAFeedTable (
    AftId int NOT NULL DEFAULT 0,
    AftName nvarchar(50) NULL,
    AftAniId int NULL,
    AftGroId int NULL
);

CREATE TABLE dbo.PrmAFeedTableDetail (
    AfdId int NOT NULL DEFAULT 0,
    AfdAfdId int NULL,
    AfdAftId int NULL,
    AfdDtyId tinyint NULL,
    AfdDay int NULL,
    AfdMilkyield decimal(18,3) NULL,
    AfdHiddenRecord bit NOT NULL DEFAULT 0
);

CREATE TABLE dbo.PrmAFeedTableFeedSetting (
    AfsId int NOT NULL DEFAULT 0,
    AfsFeeId smallint NOT NULL DEFAULT 0
);

CREATE TABLE dbo.PrmAFeedTableFeedSettingIndex (
    AfiAfdId int NOT NULL DEFAULT 0,
    AfiAfsId int NOT NULL DEFAULT 0,
    AfiValue decimal(18,3) NOT NULL DEFAULT 0
);

CREATE TABLE dbo.PrmAstronautDailyData (
    AddDevId smallint NOT NULL DEFAULT 0,
    AddDate datetime NOT NULL DEFAULT '19000101',
    AddTimeRefusing int NULL,
    AddTimeAccustomizing int NULL,
    AddTimeCleaning int NULL
);

CREATE TABLE dbo.PrmCalibrationConstants (
    CcoId int NOT NULL DEFAULT 0,
    CcoDevId smallint NOT NULL DEFAULT 0,
    CcoDate datetime NOT NULL DEFAULT '19000101',
    CcoTeat char(2) NOT NULL DEFAULT '',
    CcokRed decimal(18,9) NOT NULL DEFAULT 0,
    CcokGreen decimal(18,9) NOT NULL DEFAULT 0,
    CcokBlue decimal(18,9) NOT NULL DEFAULT 0,
    CcokInfrared decimal(18,9) NOT NULL DEFAULT 0,
    CcokConductivitiy decimal(18,9) NOT NULL DEFAULT 0,
    CcokFat decimal(9,4) NOT NULL DEFAULT 0,
    CcokProtein decimal(9,4) NOT NULL DEFAULT 0,
    CcokLactose decimal(9,4) NOT NULL DEFAULT 0,
    CcoNrOfSamples int NOT NULL DEFAULT 0,
    CcoType smallint NOT NULL DEFAULT 0
);

CREATE TABLE dbo.PrmDailyRuminationData (
    DrdAniId int NOT NULL DEFAULT 0,
    DrdDate datetime NOT NULL DEFAULT '19000101',
    DrdAverageTimeBetweenBolus int NULL,
    DrdAverageTimeBetweenChews int NULL,
    DrdMaxRuminationSessionDuration int NULL
);

CREATE TABLE dbo.PrmFeedFeedTypeSettingFlat (
    FfsAniId int NOT NULL DEFAULT 0,
    FfsMinVisitAmount decimal(18,2) NOT NULL DEFAULT 0,
    FfsFeedSpeed int NOT NULL DEFAULT 0,
    FfsMaxVisitAmount decimal(18,2) NOT NULL DEFAULT 0,
    FfsMaxIncreasePerDay decimal(18,2) NOT NULL DEFAULT 0,
    FfsMaxDecreasePerDay decimal(18,2) NOT NULL DEFAULT 0,
    FfsFeeId smallint NOT NULL DEFAULT 0
);

CREATE TABLE dbo.PrmFeedFixedSetting (
    FesId int NOT NULL DEFAULT 0,
    FesAniId int NOT NULL DEFAULT 0,
    FesFeeId smallint NOT NULL DEFAULT 0,
    FesFeedAmount decimal(18,5) NOT NULL DEFAULT 0,
    FesUntilDate datetime NULL
);

CREATE TABLE dbo.PrmFeedVisit (
    FviDviId bigint NOT NULL DEFAULT 0,
    FviFeeId smallint NOT NULL DEFAULT 0,
    FviCredit int NULL,
    FviIntake smallint NULL
);

CREATE TABLE dbo.PrmIndividualFeedingDailyData (
    IfdId int NOT NULL DEFAULT 0,
    IfdDate datetime NULL,
    IfdLocId smallint NULL,
    IfdFeeId smallint NULL,
    IfdFeedAmount bigint NULL,
    IfdFeedDryMatter bigint NULL,
    IfdNrOfCows int NULL,
    IfdFeedCost decimal(9,4) NULL
);

CREATE TABLE dbo.PrmLocationDailyData (
    LdaId int NOT NULL DEFAULT 0,
    LdaLocId smallint NOT NULL DEFAULT 0,
    LdaDate datetime NOT NULL DEFAULT '19000101',
    LdaTotalMilkProduced bigint NULL,
    LdaAvgRuminationMinutes int NULL,
    LdaFeedDMConcentrate int NULL,
    LdaAvgLactationDays int NULL,
    LdaNrOfCows int NULL,
    LdaFeedCostConcentrate decimal(9,2) NULL,
    LdaFeedCostMineral decimal(9,2) NULL,
    LdaFeedCostRoughage decimal(9,2) NULL,
    LdaAvgWeight decimal(5,1) NULL,
    LdaTotalFPCM bigint NULL,
    LdaFeedMineral int NULL,
    LdaFeedRoughage int NULL,
    LdaFeedConcentrate int NULL,
    LdaFeedDMMineral int NULL,
    LdaFeedDMRoughage int NULL,
    LdaAge int NULL,
    LdaFeedWater int NULL
);

CREATE TABLE dbo.PrmMilkAccessSettingFlat (
    MasAniId int NOT NULL DEFAULT 0,
    MasLactationBorder1 smallint NOT NULL DEFAULT 0,
    MasLactationBorder2 smallint NOT NULL DEFAULT 0,
    MasMinMilkings_0 decimal(18,1) NOT NULL DEFAULT 0,
    MasMaxMilkings_0 decimal(18,1) NOT NULL DEFAULT 0,
    MasMinExpectedYield_0 decimal(18,1) NOT NULL DEFAULT 0,
    MasMinMilkings_1 decimal(18,1) NOT NULL DEFAULT 0,
    MasMaxMilkings_1 decimal(18,1) NOT NULL DEFAULT 0,
    MasMinExpectedYield_1 decimal(18,1) NOT NULL DEFAULT 0,
    MasMinMilkings_2 decimal(18,1) NULL,
    MasMaxMilkings_2 decimal(18,1) NOT NULL DEFAULT 0,
    MasMinExpectedYield_2 decimal(18,1) NOT NULL DEFAULT 0
);

CREATE TABLE dbo.PrmMilkDuringSettingFlat (
    MdsId int NOT NULL DEFAULT 0,
    MdsAniId int NOT NULL DEFAULT 0,
    MdrVacuumLevel decimal(18,1) NOT NULL DEFAULT 0,
    MdsPulsationRateLF int NOT NULL DEFAULT 0,
    MdsPulsationRateRF int NOT NULL DEFAULT 0,
    MdsPulsationRateLR int NOT NULL DEFAULT 0,
    MdsPulsationRateRR int NOT NULL DEFAULT 0,
    MdsTakeOff smallint NOT NULL DEFAULT 0
);

CREATE TABLE dbo.PrmMilkGeneralSettingFlat (
    MgsAniId int NOT NULL DEFAULT 0,
    MgsColostrum int NOT NULL DEFAULT 0,
    MgsMilkDestination smallint NOT NULL DEFAULT 0,
    MgsMilkTeatLF bit NOT NULL DEFAULT 0,
    MgsMilkTeatRF bit NOT NULL DEFAULT 0,
    MgsMilkTeatLR bit NOT NULL DEFAULT 0,
    MgsMilkTeatRR bit NOT NULL DEFAULT 0,
    MgsTrainingPeriod bit NOT NULL DEFAULT 0,
    MgsMilkUnderSupervision bit NOT NULL DEFAULT 0,
    MgsMilkNow bit NOT NULL DEFAULT 0
);

CREATE TABLE dbo.PrmMilkPostSettingFlat (
    MpoAniId int NOT NULL DEFAULT 0,
    MpoSampling bit NOT NULL DEFAULT 0,
    MpoPriorityFeeding bit NOT NULL DEFAULT 0
);

CREATE TABLE dbo.PrmMilkPreSettingFlat (
    MprAniId int NOT NULL DEFAULT 0,
    MprMaxConnectionTime int NOT NULL DEFAULT 0,
    MprMaxConnectionIterations int NOT NULL DEFAULT 0
);

CREATE TABLE dbo.PrmMilkSeparation (
    MseId int NOT NULL DEFAULT 0,
    MseStartDate datetime NOT NULL DEFAULT '19000101',
    MseEndDate datetime NOT NULL DEFAULT '19000101',
    MseStyId smallint NOT NULL DEFAULT 0,
    MseAniId int NOT NULL DEFAULT 0,
    MseSenId smallint NOT NULL DEFAULT 0,
    MseEndNow bit NOT NULL DEFAULT 0,
    MseEndNowDate datetime NULL,
    MseCurrent bit NOT NULL DEFAULT 0,
    MseHotRinse bit NULL
);

CREATE TABLE dbo.PrmMilkVisitTakeOffResult (
    MtoId tinyint NOT NULL DEFAULT 0,
    MtoName nvarchar(50) NOT NULL DEFAULT ''
);

CREATE TABLE dbo.PrmRoutingAutomaticSettingFlat (
    RasAniId int NOT NULL DEFAULT 0,
    RasGrazingEnabled bit NOT NULL DEFAULT 0
);

CREATE TABLE dbo.PrmRoutingTask (
    RtaId int NOT NULL DEFAULT 0,
    RtaGroId int NULL,
    RtaAniId int NULL,
    RtaAreId smallint NOT NULL DEFAULT 0,
    RtaRtrId smallint NOT NULL DEFAULT 0,
    RtaName nvarchar(50) NOT NULL DEFAULT '',
    RtaPriority tinyint NULL,
    RtaFromDate datetime NULL,
    RtaTillDate datetime NULL,
    RtaWholeDay bit NOT NULL DEFAULT 0,
    RtaActiveFrom char(10) NULL,
    RtaActiveTill char(10) NULL,
    RtaDeleted bit NULL,
    RtaEndNowDate datetime NULL,
    RtaPerformTimes smallint NULL,
    RtaIsActive bit NOT NULL DEFAULT 0,
    RtaRouteAfterMilking bit NULL,
    RtaRemarks nvarchar(200) NULL
);

CREATE TABLE dbo.PrmRoutingVisit (
    RviDviId bigint NOT NULL DEFAULT 0,
    RviFinalCowDest int NOT NULL DEFAULT 0
);

CREATE TABLE dbo.PrmTagRolling (
    PtrAniId int NOT NULL DEFAULT 0,
    PtrDate datetime NOT NULL DEFAULT '19000101',
    PtrType tinyint NOT NULL DEFAULT 0,
    PtrRumination int NULL,
    PtrEating int NULL,
    PtrResting int NULL,
    PtrOther int NULL,
    PtrActivityTrend int NULL
);

CREATE TABLE dbo.PrmUnknownResponder (
    UreDevId smallint NOT NULL DEFAULT 0,
    UreResponderNumber nvarchar(32) NOT NULL DEFAULT '',
    UreLastVisitTime datetime NOT NULL DEFAULT '19000101',
    UreVisitCount bigint NOT NULL DEFAULT 0
);

CREATE TABLE dbo.RemLactationSettingFlat (
    LseAniId int NOT NULL DEFAULT 0,
    LsePregnancyCheck smallint NOT NULL DEFAULT 0,
    LseExpectedDryOff smallint NOT NULL DEFAULT 0,
    LseExpectedCalving smallint NOT NULL DEFAULT 0,
    LseHeatCycle smallint NOT NULL DEFAULT 0,
    LseAgeFirstInsemination smallint NOT NULL DEFAULT 0,
    LseVoluntaryWaitingPeriod1 smallint NULL,
    LseVoluntaryWaitingPeriod2 smallint NULL
);

CREATE TABLE dbo.RpmDailyOverall (
    DovAniId int NOT NULL DEFAULT 0,
    DovDate datetime NOT NULL DEFAULT '19000101',
    DovIntervalCalvingFirstSystemHeat int NULL,
    DovIntervalCalvingFirstAi int NULL,
    DovIntervalCalvingConceptionDaysOpen int NULL,
    DovFirstHeatDate datetime NULL,
    DovFirstInseminationDate datetime NULL
);

CREATE TABLE dbo.RpmHeatPeriod (
    HpeId int NOT NULL DEFAULT 0,
    HpeNumOfPeriod smallint NOT NULL DEFAULT 0,
    HpeStartDate datetime NOT NULL DEFAULT '19000101',
    HpeEndDate datetime NOT NULL DEFAULT '19000101'
);

CREATE TABLE dbo.RpmHeatPeriodAnimal (
    HpaHpeId int NOT NULL DEFAULT 0,
    HpaEligible bit NOT NULL DEFAULT 0,
    HpaInseminated bit NOT NULL DEFAULT 0,
    HpaPregnant bit NOT NULL DEFAULT 0,
    HpaKnownOutcome bit NOT NULL DEFAULT 0
);

CREATE TABLE dbo.RptHerdOverviewData (
    HerId int NOT NULL DEFAULT 0,
    HerName nvarchar(255) NOT NULL DEFAULT '',
    MdpOfficial bit NOT NULL DEFAULT 0,
    IsGroup int NOT NULL DEFAULT 0,
    ProductionDate datetime NOT NULL DEFAULT '19000101',
    LacAvgDays int NULL,
    NumberOfCows int NULL,
    MilkTotalAmount decimal(38,1) NULL,
    DayProduction decimal(38,6) NULL,
    NumberOfMilkings decimal(18,1) NULL,
    NumberOfRefusals decimal(18,1) NULL,
    NumberOfFailures decimal(18,1) NULL,
    SeparationMilk decimal(38,1) NULL,
    FatPercentage decimal(38,6) NULL,
    ProteinPercentage decimal(38,6) NULL,
    LactosePercentage decimal(38,6) NULL,
    AverageCellCountUdder decimal(9,0) NULL,
    HerdAvgChewsPerBolus decimal(38,18) NULL,
    Ruminationminute int NULL,
    MdpAverageWeight decimal(38,6) NULL,
    Concentrate_costs decimal(9,0) NULL,
    Concentrate_Price decimal(9,2) NULL,
    MilkPrice decimal(9,2) NULL,
    Balance decimal(9,0) NULL,
    Milk_return decimal(9,0) NULL,
    ConcentratesAverage decimal(18,1) NULL,
    RestFeedAverage decimal(18,1) NULL,
    TotalRestFeed decimal(9,0) NULL,
    FeedTotalIntake decimal(9,0) NULL,
    TotalFeed decimal(9,0) NULL,
    ISKAverage decimal(18,1) NULL,
    KgConcentrates_KgMilk decimal(18,2) NULL,
    ExpectedDailyYield decimal(18,1) NULL,
    FatProteinRatio decimal(38,6) NULL,
    MilkingCows int NULL,
    PercentageInPasture int NULL
);

CREATE TABLE dbo.RptKPI (
    KpiId tinyint NOT NULL DEFAULT 0,
    KpiName nvarchar(50) NOT NULL DEFAULT '',
    KpiUniId smallint NULL
);

CREATE TABLE dbo.RptKpiAllDataHistory (
    KdhId int NOT NULL DEFAULT 0,
    KdhKpiId tinyint NOT NULL DEFAULT 0,
    KdhKpiEntity smallint NOT NULL DEFAULT 0,
    KdhKpiEntityId int NOT NULL DEFAULT 0,
    KdhKpiValue decimal(18,3) NOT NULL DEFAULT 0,
    KdhKpiAvg decimal(18,3) NOT NULL DEFAULT 0,
    KdhKpiIsAttention bit NOT NULL DEFAULT 0,
    KdhLastUpdateDateTime datetime NOT NULL DEFAULT '19000101'
);

CREATE TABLE dbo.SytAnimalSexedGenderType (
    GtyId int NOT NULL DEFAULT 0,
    GtyName nvarchar(50) NOT NULL DEFAULT ''
);

CREATE TABLE dbo.SytBackup (
    BacDatetime datetime NOT NULL DEFAULT '19000101',
    BacIsBackup bit NULL
);

CREATE TABLE dbo.SytBarn (
    BarnId int NOT NULL DEFAULT 0,
    BarnName nvarchar(50) NOT NULL DEFAULT ''
);

CREATE TABLE dbo.SytCheckDB (
    ScdDateTime datetime NOT NULL DEFAULT '19000101',
    ScdIsSuccess bit NOT NULL DEFAULT 0
);

CREATE TABLE dbo.SytFarm (
    FarId tinyint NOT NULL DEFAULT 0,
    FarName nvarchar(50) NOT NULL DEFAULT '',
    FarLanId tinyint NOT NULL DEFAULT 0
);

CREATE TABLE dbo.SytLanguageDetailIndication (
    LdiLanId tinyint NOT NULL DEFAULT 0,
    LdiItemId bigint NOT NULL DEFAULT 0,
    LdiName nvarchar(255) NULL
);

CREATE TABLE dbo.SytNoteWidget (
    NwiId int NOT NULL DEFAULT 0,
    NwiContent nvarchar(1200) NULL,
    NwiAniId int NULL,
    NwiCreationDate datetime NOT NULL DEFAULT '19000101',
    NwiDeleted bit NOT NULL DEFAULT 0
);

CREATE TABLE dbo.SytVersionSystem (
    VsyId int NOT NULL DEFAULT 0,
    VsyDate datetime NOT NULL DEFAULT '19000101',
    VsyVersion nvarchar(max) NOT NULL DEFAULT ''
);

CREATE TABLE dbo.TamTask (
    TasId int NOT NULL DEFAULT 0,
    TasName nvarchar(150) NOT NULL DEFAULT '',
    TasTtyId int NOT NULL DEFAULT 0,
    TasIntervalDay int NULL,
    TasIsActive bit NOT NULL DEFAULT 0,
    TasPriority smallint NULL
);

CREATE TABLE dbo.TamTaskLog (
    TloTshId int NOT NULL DEFAULT 0,
    TloCompleteDateTime datetime NULL
);

CREATE TABLE dbo.TamTaskShift (
    TshId int NOT NULL DEFAULT 0,
    TshTasId int NOT NULL DEFAULT 0
);

CREATE TABLE dbo.TamTaskType (
    TtyId int NOT NULL DEFAULT 0,
    TtyName nvarchar(50) NOT NULL DEFAULT ''
);

CREATE TABLE dbo.VwRptCowReproduction (
    AniId int NOT NULL DEFAULT 0,
    LastHeat datetime NULL,
    DaysSinceHeat int NULL,
    NumberofInseminations int NULL,
    InsDate datetime NULL,
    InseminationControlPerson nvarchar(50) NULL,
    SirNameIns nvarchar(200) NULL,
    InseminationDays int NULL,
    PrePtyId tinyint NULL,
    PreDate datetime NULL,
    PregnancyDays int NULL,
    LacNumber smallint NULL,
    LacDays int NULL,
    LacDryOffDate datetime NULL,
    LacDryOffDays int NULL,
    ExpectedDryOffDate datetime NULL,
    DaysToDryOff int NULL,
    ExpectedCalvingDate datetime NULL,
    ExpectedCalvingInterval int NULL,
    DaysToCalving int NULL,
    CalvingInterval int NULL,
    LacPrevCalvingDate datetime NULL,
    LacCalvingDate datetime NULL
);

CREATE TABLE dbo.vwsickincidences (
    dcaid int NOT NULL DEFAULT 0,
    CategoryName nvarchar(50) NOT NULL DEFAULT '',
    CurrentToLast90Days int NULL,
    Reference int NULL
);
