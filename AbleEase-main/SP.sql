-- ================================== 1 ==========================================
IF OBJECT_ID('dbo.GetDisabilities') IS NOT NULL 
    DROP PROCEDURE dbo.GetDisabilities;
GO

-- Stored Procedure to retrieve disability details
CREATE PROCEDURE [dbo].[GetDisabilities]
    @SSN UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
		D.SSN ,
        D.name,              
        D.type,              
        D.description        
    FROM
        Disabilities D
	WHERE D.SSN = SSN
END
GO

-- ================================= 2 ===================================
IF OBJECT_ID('dbo.GetAssessmentByIds') IS NOT NULL 
    DROP PROCEDURE dbo.GetAssessmentByIds;
GO

-- Stored Procedure to retrieve a specific assessment record based on its composite key 
-- (Organization SSN, Program ID, and Assessment ID).
CREATE PROCEDURE [dbo].[GetAssessmentByIds]
    @OrgSSN UNIQUEIDENTIFIER,
    @ProgramId INT,
    @AssessmentId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT
        A.ProgramOrganizationSSN,
        A.ProgramId,             
        A.Id,                    
        A.Title                  
    FROM
        Assessments A
    WHERE
        A.ProgramOrganizationSSN = @OrgSSN
        AND A.ProgramId = @ProgramId
        AND A.Id = @AssessmentId;
END
GO
-- ============================ 3 ===================================
IF OBJECT_ID('dbo.GetCaregiversByOrganization') IS NOT NULL
    DROP PROCEDURE dbo.GetCaregiversByOrganization;
GO

CREATE PROCEDURE [dbo].[GetCaregiversByOrganization]
    @OrganizationSSN UNIQUEIDENTIFIER
AS
BEGIN
    SET NOCOUNT ON;

    WITH CaregiverPatientCounts AS (
        SELECT 
            P.CaregiverSSN,
            COUNT(P.SSN) AS TotalPatients
        FROM 
            Patients P 
        GROUP BY 
            P.CaregiverSSN
    ),
    CaregiverReportCounts AS (
        SELECT 
            R.CaregiverSSN,
            COUNT(R.Id) AS TotalReports
        FROM 
            Reports R
        GROUP BY 
            R.CaregiverSSN
    )
    
    SELECT
        C.SSN, 
        U.Name,             
        U.Address,         
        U.ContactInfo,      
        C.Gender,             
        C.BirthDate,
        C.OrganizationSSN,    
        OU.Name AS OrganizationName, 
		C.ImageUrl,
		C.Experience,
        ISNULL(CPC.TotalPatients, 0) AS TotalPatients,
        ISNULL(CRC.TotalReports, 0) AS TotalReports     
    FROM
        Caregivers C 
    INNER JOIN 
        Users U ON C.SSN = U.SSN 
    INNER JOIN
        Users OU ON C.OrganizationSSN = OU.SSN
    LEFT JOIN
        CaregiverPatientCounts CPC ON C.SSN = CPC.CaregiverSSN
    LEFT JOIN
        CaregiverReportCounts CRC ON C.SSN = CRC.CaregiverSSN
    WHERE
        C.OrganizationSSN = @OrganizationSSN;
END
GO
-- ====================================================================
-- 4. COMPLEX STORED PROCEDURE: GetPatientPaymentHistory (3-Table Join)
-- Description: Retrieves detailed payment history for a patient, linking Payment, Patient, and Financial Aid records.
-- Input: @PatientSSN (UNIQUEIDENTIFIER)
-- ====================================================================
IF OBJECT_ID('dbo.GetPatientPaymentHistory') IS NOT NULL DROP PROCEDURE dbo.GetPatientPaymentHistory;
GO
CREATE PROCEDURE [dbo].[GetPatientPaymentHistory]
    @PatientSSN UNIQUEIDENTIFIER
AS
BEGIN
    SELECT
        PY.Id AS Id,
        PY.date AS date,
        PY.amount AS amount,
        PY.approvalStatus AS approvalStatus,
		U.SSN AS PatientSSN,          
		FA.Id AS FinancialId,
        U.Name AS PatientName
    FROM
        Users U 
    INNER JOIN
        Patients P ON U.SSN = P.SSN 
    INNER JOIN
        Payments PY ON U.SSN = PY.PatientSSN 
    LEFT JOIN
        FinancialAids FA ON PY.FinancialId = FA.Id 
    WHERE
        U.SSN = @PatientSSN
    ORDER BY
        PY.date DESC;
END
GO

-- ====================================================================
-- 5. COMPLEX STORED PROCEDURE: GetComprehensivePatientSummary (3-Table Join & Aggregation)
-- Description: Provides a summary of patient demographics, latest assessment, and aggregated payment data.
-- Joins: Patients (P), Assessments (A), Payments (PY).
-- ====================================================================
IF OBJECT_ID('dbo.GetComprehensivePatientSummary') IS NOT NULL DROP PROCEDURE dbo.GetComprehensivePatientSummary;
GO
CREATE PROCEDURE [dbo].[GetComprehensivePatientSummary]
AS
BEGIN
    -- CTE 1: Find the latest assessment date per patient
    WITH LatestAssessment AS (
        SELECT 
            PatientSSN, 
            MAX(AssessmentDate) AS LatestDate
        FROM 
            AssessmentPatients 
        GROUP BY 
            PatientSSN
    ),
    PaymentSummary AS (
        SELECT
            PatientSSN,
            COUNT(Id) AS TotalPaymentsCount,
            SUM(amount) AS TotalPaymentsAmount,
            MAX(PY.date) AS MostRecentPaymentDate
        FROM
            Payments PY
        GROUP BY
            PatientSSN
    )
    
    SELECT
        U.SSN AS PatientSSN,
        U.Name AS PatientName,
        P.BirthDate AS PatientDateOfBirth, 
        A.Title AS LatestAssessmentType,
        ISNULL(PS.TotalPaymentsCount, 0) AS TotalPaymentsCount,
        ISNULL(PS.TotalPaymentsAmount, 0.0) AS TotalPaymentsAmount
    FROM
        Users U
    INNER JOIN
        Patients P ON U.SSN = P.SSN 
    LEFT JOIN
        LatestAssessment LA ON U.SSN = LA.PatientSSN
    LEFT JOIN 
        AssessmentPatients AP ON LA.PatientSSN = AP.PatientSSN AND LA.LatestDate = AP.AssessmentDate
    LEFT JOIN
        Assessments A ON AP.AssessmentProgramOrganizationSSN = A.ProgramOrganizationSSN
                    AND AP.AssessmentProgramId = A.ProgramId
                    AND AP.AssessmentId = A.Id
    LEFT JOIN
        PaymentSummary PS ON U.SSN = PS.PatientSSN
    
    ORDER BY
        U.Name;

END
GO