-- Eine kleine erfundene Herde. "Heute" ist im Test der 15.03.2026.
INSERT dbo.SytBarn (BarnId, BarnName) VALUES (1, N'Boxenlaufstall');
INSERT dbo.SytLocation (LocId, LocName, LocActive, LocBarnId) VALUES (1, N'Hauptstall', 1, 1), (2, N'Außenstall', 0, NULL);
INSERT dbo.LimGender (GenId, GenName) VALUES (1, N'Weiblich'), (2, N'Männlich');
INSERT dbo.LimReproductionStatusType (RstId, RstName) VALUES (1, N'Tragend');
INSERT dbo.LimProductionStatusType (PstId, PstName) VALUES (1, N'Laktierend');
INSERT dbo.LimSire (SirId, SirName, SirLifeNumber, SirCode) VALUES (7, N'Testbulle', N'DE 77', N'TB7');
INSERT dbo.HemGroup (GroId, GroNumber, GroName, GroDescription, GroActive, GroDeleted)
VALUES (10, 1, N'Melkende', NULL, 1, 0), (11, 2, N'Färsen', NULL, 1, 0), (12, 3, N'Gelöscht', NULL, 0, 1);

INSERT dbo.HemAnimal (AniId, AniLocId, AniGenId, AniGroId, AniMotherId, AnSirId, AniRstId, AniPstId, AniName, AniDescription,
                      AniUserNumber, AniLifeNumber, AniBirthday, AniActive, AniMotherLifeNumber, AniFatherLifeNumber, AniDeleted, AniRowTimeStamp)
VALUES (1, 1, 1, 10, 3, 7, 1, 1, N'Berta', N'ruhig', 123, N'DE 09 11111111', '20200501', 1, N'DE 09 33333333', NULL, 0, '20260314 08:00'),
       (2, 2, 1, 11, NULL, NULL, NULL, NULL, N'100%ig', NULL, NULL, N'DE 09 22222222', NULL, 1, NULL, NULL, 0, '20260314 08:00'),
       (3, 1, 1, 10, NULL, NULL, NULL, NULL, NULL, NULL, 124, N'DE 09 33333333', '20150101', 0, NULL, NULL, 0, '20250101 08:00'),
       (4, 1, 1, 10, NULL, NULL, NULL, NULL, N'Versehen', NULL, 125, N'DE 09 44444444', NULL, 1, NULL, NULL, 1, '20250101 08:00');

INSERT dbo.LimTransferReasonType (TrtId, TrtName) VALUES (1, N'Abgang');
INSERT dbo.LimTransferReason (TreId, TreName, TreDescription) VALUES (5, NULL, N'Schlachtung');
INSERT dbo.HemTransfer (TraId, TraTrtId, TraAniId, TraDate, TraRemarks, TraTreId) VALUES (1, 1, 3, '20250101', NULL, 5);

INSERT dbo.DemDeviceTypeCategory (DtcId, DtcDeviceTypeCategory) VALUES (1, N'Milking');
INSERT dbo.DemDeviceType (DtyId, DtyName, DtyDtcId) VALUES (1, N'Astronaut', 1);
INSERT dbo.DemDeviceStatus (DstId, DstMessage) VALUES (1, N'OK');
INSERT dbo.DemDevice (DevId, DevLocId, DevDstId, DevName, DevActive, DevDtyId, DevDeleted, DevVersion)
VALUES (101, 1, 1, N'Roboter 1', 1, 1, 0, N'1.0'), (102, 1, 1, N'Alt', 0, 1, 1, NULL);
INSERT dbo.DemAstronaut (AstDevId, AstLastLinerChange) VALUES (101, '20260301');

INSERT dbo.PrmMilkDayProduction (MdpId, MdpAniId, MdpProductionDate, MdpDayProduction, MdpMilkings, MdpFatPercentage, MdpSCC, MdpAverageWeight, MdpOfficial)
VALUES (1, 1, '20260315', 12.5, 1, 4.05, 90, 650.25, 0), (2, 1, '20260314', 31.2, 3, 4.10, 100, 651, 0),
       (3, 1, '20260313', 30.1, 3, NULL, NULL, NULL, 0), (4, 1, '20260313', 29.0, 3, NULL, NULL, NULL, 1),
       (5, 1, '20260101', 28.0, 3, NULL, NULL, NULL, 0);

INSERT dbo.LimMilkDestination (MdeId, MdeName) VALUES (1, N'Tank');
INSERT dbo.LimMilkVisitResultType (MrtId, MrtExplanation) VALUES (1, N'Erfolgreich');
INSERT dbo.LimDeviceVisitRefusalType (DrtId, DrttExplanation) VALUES (1, N'Zu früh');
INSERT dbo.PrmDeviceVisit (DviId, DviDevId, DviAniId, DviStartTime, DviEndTime, DviMilkVisit, DviFeedVisit, DviRoutingVisit, DviRefusal, DviFailure, DviDrtId)
VALUES (1, 101, 1, '20260314 05:00', '20260314 05:07', 1, 0, 0, 0, 0, NULL),
       (2, 101, 1, '20260314 08:00', '20260314 08:01', 0, 0, 0, 1, 0, 1),
       (3, 101, 1, '20260315 23:50', '20260315 23:58', 1, 0, 0, 0, 0, NULL);
INSERT dbo.PrmMilkVisit (MviId, MviDviId, MviMilkYield, MviMilkDuration, MviWeight, MviMrtId, MviMilkDestination,
                         MviLFMilkYield, MviLFConductivity, MviLFSCC, MviLFMastitisAtt, MviMilkFat, MviCellCountUdder)
VALUES (1, 1, 10.4, 380, 652, 1, 1, 2.6, 70, 55, 1, 4.1234, 95), (2, 3, 11.0, 400, 650, 1, 1, NULL, NULL, NULL, NULL, NULL, NULL);

INSERT dbo.LimBirthRemark (BreId, BreDescription) VALUES (1, N'Leicht');
INSERT dbo.RemLactation (LacId, LacAniId, LacNumber, LacDryOffDate, LacCalvingDate, LacBreId, LacNoOfCalves, LacColostrumDate, LacCalf1)
VALUES (20, 1, 1, '20241201', '20240201', 1, 1, '20240206', NULL), (21, 1, 2, NULL, '20260101', 1, 1, '20260106', 2),
       (22, 3, 1, NULL, '20200101', NULL, 1, NULL, 1);
INSERT dbo.PrmMilkLactationProduction (MlpLacId, MlpMilkProduction, MlpMilkProductionAvg) VALUES (21, 2100, 30.5);
INSERT dbo.LimInseminationType (ItyId, ItyName) VALUES (1, N'KB');
INSERT dbo.RemInsemination (InsId, InsNumber, InsDate, InsItyId, InsSirId, InsLacId) VALUES (1, 1, '20260310', 1, 7, 21);
INSERT dbo.LimPregnancyType (PtyId, PtyName) VALUES (1, N'Tragend');
INSERT dbo.RemPregnancy (PreId, PreLacId, PreDate, PrePtyId, PreInsId, PreMultipleBirth) VALUES (1, 21, '20260312', 1, 1, 0);
INSERT dbo.HeatDetectionMethod (HdmId, HdmName) VALUES (1, N'Aktivität');
INSERT dbo.HeatConfirmation (HcoId, HcoName) VALUES (1, N'Bestätigt');
INSERT dbo.RemHeat (HeaId, HeaLacId, HeaDate, HeaDetectionMethod, HeaConfirmationId, HeaProbability, HeaDeleted)
VALUES (1, 21, '20260309', 1, 1, 88, 0), (2, 21, '20260308', 1, 1, 10, 1);

INSERT dbo.PrmActivityScr (AscId, AscAniId, AscCellTime, AscActivity, AscRuminationMinutes)
VALUES (1, 1, '20260315 06:00', 40, 55), (2, 1, '20260315 04:00', 35, 60), (3, 2, '20260315 04:00', 1, 1);
INSERT dbo.PrmTagDaily (PtdId, PtdAniId, PtdDate, PtdRumination, PtdEating) VALUES (1, 1, '20260314', 480, 300);
INSERT dbo.PrmCowHealth (PchId, PchAniId, PchCalculationDate, PchSickChance)
VALUES (1, 1, '20260314 01:00', 99), (300000, 1, '20260314 05:00', 12), (300001, 2, '20260314 05:00', 3);
INSERT dbo.CurAnimalHealthReport (AhrId, AhrAniId, AhrSickChance, AhrAcuteAttention) VALUES (1, 1, 5, 1), (2, 1, 12, 0);
INSERT dbo.CurAnimalAttentionList (AalId, AalAniId, AalInHeatAtt, AalRuminationMinutes) VALUES (1, 1, 1, 470), (2, 2, 0, NULL), (3, 3, 1, NULL);

INSERT dbo.LimDiseaseCategory (DcaId, DcaName) VALUES (1, N'Euter');
INSERT dbo.LimDisease (DisId, DisDcaId, DisName) VALUES (1, 1, N'Mastitis');
INSERT dbo.LimTreatmentPlan (TplId, TplName) VALUES (1, N'Standard');
INSERT dbo.HemDiagnoses (DiaId, DiaAniId, DiaDisId, DiaDate, DiaLocationLF, DiaLocationRF, DiaLocationLR, DiaLocationRR, DiaWithMilk, DiaTplId)
VALUES (1, 1, 1, '20260201', 1, 0, 0, 0, '20260206', 1);
INSERT dbo.LimUnit (UniId, UniName) VALUES (1, N'ml'), (2, N'Stunde');
INSERT dbo.LimMedicine (MedId, MedName) VALUES (1, N'Testmittel');
INSERT dbo.LimMedicineRouteType (MrtId, MrtName) VALUES (1, N'intramammär');
INSERT dbo.HemMedicationUsed (MusId, MusDiaId, MusMedId, MusDosage, MusInterval, MusIntervalTimeUniId, MusAmountofTimes, MusDosageUniId,
                              MusStartTreatmentDate, TotalMedicineUsed, MusMrtId, MusAppliedTeat)
VALUES (1, 1, 1, 10.5, 12, 2, 3, 1, '20260201 07:00', 31.5, 1, N'LF');

INSERT dbo.LimFeed (FeeId, FeeName) VALUES (1, N'Kraftfutter');
INSERT dbo.PrmFeedAppliedDaily (FadId, FadAniId, FadDate, FadFeeId, FadCalculatedAmount, FadTotalAmount, FadTotalItake, FadRestFeed, FadPrice)
VALUES (1, 1, '20260314', 1, 5000.5, 5000, 4800, 200, 1.25);
INSERT dbo.PrmRobotPerformance (RpeId, RpeDevId, RpeDate, RpeNumberOfCows, RpeNumberOfMilkings, RpeMilkingsPerCow, RpeTotalMilkWithFailed, RpePercFree)
VALUES (1, 101, '20260314', 60, 160, 2.7, 1850.5, 12.34);
INSERT dbo.DemIndicationType (ItyId, ItyName) VALUES (1, N'Alarm');
INSERT dbo.DemIndication (IndId, IndItyId, IndDescription) VALUES (500, 1, N'Reinigung nötig');
INSERT dbo.DemDeviceIndication (DinId, DinDevId, DinCreationTime, DinIndicationId) VALUES (1, 101, '20260314 10:00', 500), (2, 101, '20260314 11:00', 999);
INSERT dbo.PrmBulkTank (BtaId, BtaTankCollection, BtaFat, BtaProtein, BtaSCC) VALUES (1, '20260301', 4.1, 3.4, 150);

-- Herde: Stand jetzt, Verlauf, Notizen, Kennzahlen.
INSERT dbo.LimContact (ConId, ConName) VALUES (1, N'Tierärztin');
INSERT dbo.LimBreedCountry (BcoId, BcoName) VALUES (1, N'Holstein'), (2, N'Jersey');
INSERT dbo.HemBreed (BreId, BreAniId, BreBcoId, BrePercentage) VALUES (1, 1, 1, 75), (2, 1, 2, 25);
INSERT dbo.CurAnimalLastVisit (AlvAniId, AlvDviId, AlvSuccessMilkDviId, AlvMdpId, AlvRefusalsSinceSuccess) VALUES (1, 2, 1, 1, 1);
INSERT dbo.HemAnimalLocationHistory (AlhId, AlhAniId, AlhAniLocId, AlhStartDate, AlhEndDate)
VALUES (1, 1, 2, '20250101', '20250601'), (2, 1, 1, '20250601', '20790101');
INSERT dbo.HemScore (ScoId, ScoAniId, ScoDatetime, ScoBody, ScoBHB, ScoConId) VALUES (1, 1, '20260310 09:00', 3.25, 1.1, 1);
INSERT dbo.LimReminderCategory (RcaId, RcaName) VALUES (1, N'Klauen');
INSERT dbo.LimReminder (RemId, RemAniId, RemDays, RemComment, RemEndNow, RemRcaId)
VALUES (1, 1, '20260320', N'Klaue ansehen', 0, 1), (2, 1, '20260301', N'Erledigt', 1, NULL);
INSERT dbo.SytNoteWidget (NwiId, NwiAniId, NwiContent, NwiCreationDate, NwiDeleted)
VALUES (1, 1, N'Schlägt beim Melken', '20260301', 0), (2, NULL, N'Privater Zettel', '20260302', 0), (3, 1, N'Gelöscht', '20260303', 1);
INSERT dbo.PrmMilkGeneralSettingFlat (MgsAniId, MgsMilkTeatLF, MgsMilkTeatLR, MgsMilkTeatRF, MgsMilkTeatRR, MgsMilkDestination)
VALUES (1, 1, 1, 1, 0, 1);
INSERT dbo.RptHerdOverviewData (HerId, HerName, IsGroup, ProductionDate, MdpOfficial, NumberOfCows, MilkTotalAmount)
VALUES (1, N'Herde', 0, '20260314', 0, 60, 1850.5), (10, N'Melkende', 1, '20260314', 0, 55, 1700), (1, N'Herde', 0, '20260314', 1, 60, 1);
INSERT dbo.PrmLocationDailyData (LdaId, LdaLocId, LdaDate, LdaNrOfCows) VALUES (1, 1, '20260314', 60);
INSERT dbo.RptKPI (KpiId, KpiName) VALUES (1, N'Melkungen je Kuh');
INSERT dbo.RptKpiAllDataHistory (KdhId, KdhKpiId, KdhKpiValue, KdhLastUpdateDateTime) VALUES (1, 1, 2.7, '20260314 06:00');
INSERT dbo.TamTask (TasId, TasName, TasIntervalDay, TasIsActive) VALUES (1, N'Laser putzen', 1, 1);
INSERT dbo.TamTaskShift (TshId, TshTasId) VALUES (1, 1);
INSERT dbo.TamTaskLog (TloTshId, TloCompleteDateTime) VALUES (1, '20260313 07:00'), (1, '20260314 07:00');
INSERT dbo.SytFarm (FarId, FarName, FarLanId) VALUES (1, N'Testhof', 3);
INSERT dbo.SytVersionSystem (VsyId, VsyVersion, VsyDate) VALUES (1, N'1.0', '20250101'), (2, N'2.0', '20260101');
INSERT dbo.SytBackup (BacDatetime, BacIsBackup) VALUES ('20260314 02:00', 1), ('20260314 03:00', 0);
INSERT dbo.SytCheckDB (ScdDateTime, ScdIsSuccess) VALUES ('20260313', 0), ('20260314', 1);

-- Milch und Futter.
UPDATE dbo.PrmMilkVisit SET MviLFCupTakeOffReason = 1, MviRRMilkYield = 2.2, MviRRColourCodeName = N'Blut' WHERE MviId = 1;
INSERT dbo.PrmMilkVisitTakeOffResult (MtoId, MtoName) VALUES (1, N'Fertig gemolken');
INSERT dbo.PrmMilkSeparation (MseId, MseAniId, MseStartDate, MseEndDate, MseStyId, MseCurrent) VALUES (1, 1, '20260313', '20260318', 1, 1);
INSERT dbo.LimSeparationType (StyId, StyName) VALUES (1, N'Behandlung');
INSERT dbo.PrmFeedVisit (FviDviId, FviFeeId, FviCredit, FviIntake) VALUES (1, 1, 1500, 1400), (3, 1, 1200, 1200);
INSERT dbo.LimFeedDetailHistory (FdhId, FdhFeeId, FdhInserted, FdhPrice) VALUES (1, 1, '20250101', 0.31), (2, 1, '20260101', 0.29);
INSERT dbo.PrmAFeedTable (AftId, AftName, AftGroId) VALUES (1, N'Melkende', 10);
INSERT dbo.PrmAFeedTableDetail (AfdId, AfdAftId, AfdDay) VALUES (1, 1, 0), (2, 1, 100);
INSERT dbo.PrmAFeedTableFeedSetting (AfsId, AfsFeeId) VALUES (1, 1);
INSERT dbo.PrmAFeedTableFeedSettingIndex (AfiAfdId, AfiAfsId, AfiValue) VALUES (1, 1, 2.5), (2, 1, 6);
INSERT dbo.FeedAdditionalTable (AftId, AftName) VALUES (1, N'Zusatz');
INSERT dbo.FeedAdditionalTableDetail (AfdId, AfdAftId) VALUES (1, 1);
INSERT dbo.CurAnimalFeedCalculationResult (AfcAniId, AfcFeeId, AfcAmountBeforeCorrection) VALUES (1, 1, 5.5);
INSERT dbo.PrmFeedFixedSetting (FesId, FesAniId, FesFeeId, FesFeedAmount) VALUES (1, 1, 1, 4), (2, 1, 1, 6);
INSERT dbo.PrmIndividualFeedingDailyData (IfdId, IfdDate, IfdLocId, IfdFeeId, IfdFeedAmount) VALUES (1, '20260314', 1, 1, 250000);
INSERT dbo.DlmAdvice (AdvAniId, AdvDate, AdvCOpt) VALUES (1, '20260314', 6.5);

-- Reproduktion und Gesundheit.
INSERT dbo.VwRptCowReproduction (AniId, LacNumber, LacDays, PrePtyId, ExpectedCalvingDate, DaysToCalving) VALUES (1, 2, 73, 1, '20261215', 275);
INSERT dbo.RpmDailyOverall (DovAniId, DovDate, DovIntervalCalvingFirstAi) VALUES (1, '20260313', 1), (1, '20260314', 68);
INSERT dbo.RpmHeatPeriod (HpeId, HpeNumOfPeriod, HpeStartDate, HpeEndDate) VALUES (1, 1, '20260201', '20260221');
INSERT dbo.RpmHeatPeriodAnimal (HpaHpeId, HpaEligible, HpaInseminated, HpaPregnant) VALUES (1, 1, 1, 1), (1, 1, 1, 0), (1, 1, 0, 0), (1, 0, 0, 0);
INSERT dbo.CurAnimalAttUdderHealth (AuhAniId, AuhUdderHealthAtt, AuhiAttCount) VALUES (1, 1, 2), (2, 0, 0), (3, 1, 5);
INSERT dbo.PrmDailyRuminationData (DrdAniId, DrdDate, DrdAverageTimeBetweenBolus) VALUES (1, '20260314', 55);
INSERT dbo.PrmTagRolling (PtrAniId, PtrDate, PtrType, PtrRumination) VALUES (1, '20260314 12:00', 1, 500);
INSERT dbo.LimTreatmentPlanActionType (TpaId, TpaName) VALUES (1, N'Medikament');
INSERT dbo.HemDiagnosesAction (DacId, DacDiaId, DacTypeId, DacDate, DacCompleted) VALUES (1, 1, 1, '20260202', 1);
INSERT dbo.LimTreatPlanMedicine (TpmId, TpmTplId, TpmMedId, TpmDosage, TpmDosageUniId, TpmDay) VALUES (1, 1, 1, 10, 1, 1);
INSERT dbo.vwsickincidences (dcaid, CategoryName, CurrentToLast90Days, Reference) VALUES (1, N'Euter', 12, 10);

-- Roboter.
INSERT dbo.PrmAstronautDailyData (AddDevId, AddDate, AddTimeCleaning) VALUES (101, '20260314', 3600);
INSERT dbo.PrmRoutingVisit (RviDviId, RviFinalCowDest) VALUES (1, 2);
INSERT dbo.LimArea (AreId, AreName) VALUES (1, N'Selektion');
INSERT dbo.PrmRoutingTask (RtaId, RtaName, RtaAniId, RtaAreId, RtaFromDate, RtaActiveFrom, RtaIsActive, RtaDeleted)
VALUES (1, N'Klauenpflege', 1, 1, '20260316', '08:00', 1, 0), (2, N'Gelöscht', 1, 1, NULL, NULL, 0, 1);
INSERT dbo.DPR_BenDownTime (DwtId, DwtDevId, DwtCreationTime, DwtDuration, DwtFailureIndicationId) VALUES (1, 101, '20260314 10:00', 25, 500);
INSERT dbo.DPR_BenDeviceInfo (BenDeviceInfoId, BenDevId, BenDate, BenRunningHours) VALUES (1, 101, '20260314', 21000);
INSERT dbo.DemDeviceSensorChanged (DscId, DscDevId, DscDate, DscTeat) VALUES (1, 101, '20260201', 'LF');
INSERT dbo.PrmCalibrationConstants (CcoId, CcoDevId, CcoDate, CcoTeat, CcokFat) VALUES (1, 101, '20260201', 'LF', 1.02);
INSERT dbo.PrmUnknownResponder (UreDevId, UreResponderNumber, UreVisitCount) VALUES (101, N'999888', 4);
INSERT dbo.DemIndicationIndex (IniIndId, IniLdiItemId) VALUES (500, 77);
INSERT dbo.SytLanguageDetailIndication (LdiLanId, LdiItemId, LdiName) VALUES (3, 77, N'Reinigung erforderlich'), (1, 77, N'Cleaning required');
