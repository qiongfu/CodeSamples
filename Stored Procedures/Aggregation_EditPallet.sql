USE [ProLinc]
GO

/****** Object:  StoredProcedure [dbo].[Aggregation_EditPallet]    Script Date: 11/6/2025 2:31:19 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO




/*
    Stored Procedure Name: Aggregation_EditPallet
	Description: Edit Pallet: Add new cartons or remove existing cartons
    History:
    Date       Developer             Comments
    ---------- --------------------- ------------------------------------------------
    05/09/2017 QFU                Created stored procedure
*/
CREATE PROCEDURE [dbo].[Aggregation_EditPallet]
@p_sPalletId AS VARCHAR(16),
@p_sAddCartonIds AS VARCHAR(MAX)=NULL,
@p_sDeleteCartonIds AS VARCHAR(MAX)=NULL,
@p_guUserId AS UNIQUEIDENTIFIER
AS
BEGIN

	DECLARE @l_iAuditId AS INT
	DECLARE @l_biPalletHierarchyIndex bigint 
	DECLARE @l_sPalletHierarchyString NVARCHAR(4000)

	SELECT @l_iAuditId = id FROM _audit_pallet_aggregations WHERE pallet_barcode = @p_sPalletId

	SELECT @l_biPalletHierarchyIndex = HierarchyIndex FROM aggregates WHERE aggregate_id = @p_sPalletId
	SELECT @l_sPalletHierarchyString = h_id.ToString() FROM Aggregations WHERE aggregate_id = @p_sPalletId

	CREATE TABLE #CartonsHidAndHierarchyIndex
	(
		Hid hierarchyid,
		HierarchyIndex bigint
	)

	-- Add new cartons into the pallet
	IF @p_sAddCartonIds IS NOT NULL
	BEGIN
		INSERT INTO #CartonsHidAndHierarchyIndex
		SELECT AGN.h_id, AG.HierarchyIndex 
		FROM Aggregations AGN
		INNER JOIN Aggregates AG ON AGN.aggregate_id = AG.aggregate_id
		WHERE AG.aggregate_id IN ( SELECT * FROM dbo.fncSplitString(',', @p_sAddCartonIds) )

		UPDATE aggregations
		SET h_id= h_id.GetReparentedValue(C.Hid,
											@l_sPalletHierarchyString + CONVERT(VARCHAR(16), C.HierarchyIndex) + '/')
		FROM #CartonsHidAndHierarchyIndex C
		WHERE h_id.IsDescendantOf(C.Hid) = 1
	END

	-- Empty the #CartonsHidAndHierarchyIndex table
	DELETE FROM #CartonsHidAndHierarchyIndex

	-- Remove cartons from the pallet
	IF @p_sDeleteCartonIds IS NOT NULL
	BEGIN
		INSERT INTO #CartonsHidAndHierarchyIndex
		SELECT AGN.h_id, AG.HierarchyIndex 
		FROM Aggregations AGN
		INNER JOIN Aggregates AG ON AGN.aggregate_id = AG.aggregate_id
		WHERE AG.aggregate_id IN ( SELECT * FROM dbo.fncSplitString(',', @p_sDeleteCartonIds) )

		UPDATE aggregations
		SET h_id= h_id.GetReparentedValue(C.Hid,
										 '/1/2/' + CONVERT(VARCHAR(16), C.HierarchyIndex) + '/')
		FROM #CartonsHidAndHierarchyIndex C
		WHERE h_id.IsDescendantOf(C.Hid) = 1
	END

	UPDATE _audit_pallet_aggregations
	SET modified = GETDATE(), finished = GETDATE()
	WHERE id = @l_iAuditId

	DROP TABLE #CartonsHidAndHierarchyIndex
END -- End of Stored Procedure
GO


