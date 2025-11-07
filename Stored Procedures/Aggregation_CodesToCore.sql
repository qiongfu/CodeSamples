USE [ProLinc]
GO

/****** Object:  StoredProcedure [dbo].[Aggregation_CodesToCore]    Script Date: 11/6/2025 2:32:12 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO


/*
    Stored Procedure Name: Aggregation_CodesToCore
	Description: Aggregate the collection of codes to the core
    History:
    Date       Developer             Comments
    ---------- --------------------- ------------------------------------------------
    03/30/2017 QFU                   Created stored procedure
*/
CREATE PROCEDURE [dbo].[Aggregation_CodesToCore]
@p_sCoreId AS VARCHAR(16),
@p_sCodeId AS VARCHAR(16),
@p_guUserId AS UNIQUEIDENTIFIER,
@p_sComputerName AS VARCHAR(64) = NULL
AS
BEGIN

	DECLARE @l_iAuditId AS INT
	DECLARE @l_iAffectedRows AS INT
	DECLARE @l_sTempCoreId AS VARCHAR(16)
	DECLARE @l_iNumDefects AS INT

	SELECT @l_sTempCoreId = core_id FROM Codes WHERE code_id = @p_sCodeId

	INSERT INTO _audit_core_aggregations (created, modified, user_guid, sample_barcode, core_barcode, computer_name)
	VALUES (GETDATE(), GETDATE(), @p_guUserId, @p_sCodeId, @p_sCoreId, @p_sComputerName);

	SELECT  @l_iAuditId = CAST(SCOPE_IDENTITY() AS INT)

	-- Update Codes with core_id equals @tmp_core_id and MfgStatusID is 'APPLIED_TO_GOOD_STAMP'
	UPDATE Codes
	SET core_id = @p_sCoreId, core_assigner_guid = @p_guUserId, core_assigned = GETDATE(), modified = GETDATE(), tmp_core_id = @l_sTempCoreId
	WHERE core_id = @l_sTempCoreId AND MfgStatusID = 1

	SET @l_iAffectedRows = @@ROWCOUNT

	-- Update AggregateStatusID to CORE_ID 
	UPDATE Aggregates
	SET AggregateStatusID = 1
	WHERE aggregate_id = @p_sCoreId

	INSERT INTO aggregations (h_id, aggregate_id, operator_guid, created)
	SELECT '/1/1/' + CONVERT(VARCHAR(16), HierarchyIndex) + '/', @p_sCoreId, @p_guUserId, GETDATE()
	FROM Aggregates WHERE aggregate_id = @p_sCoreId


	SELECT @l_iNumDefects = COUNT(*) FROM Codes WHERE core_id = @p_sCoreId AND defect_code > 1

	UPDATE _audit_core_aggregations SET modified = GETDATE(), finished = GETDATE(), affected_rows = @l_iNumDefects WHERE id = @l_iAuditId

END -- End of Stored Procedure
GO


