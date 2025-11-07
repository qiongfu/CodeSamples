USE [ProLinc]
GO

/****** Object:  StoredProcedure [dbo].[Aggregation_EditContainer]    Script Date: 11/6/2025 11:59:41 AM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO





/*
    Stored Procedure Name: Aggregation_EditContainer
	Description: Edit Container: Add new pallets or remove existing pallets
    History:
    Date       Developer             Comments
    ---------- --------------------- ------------------------------------------------
    05/17/2017 QFU                Created stored procedure
*/
CREATE PROCEDURE [dbo].[Aggregation_EditContainer]
@p_sContainerId AS VARCHAR(16),
@p_sAddPalletIds AS VARCHAR(MAX)=NULL,
@p_sDeletePalletIds AS VARCHAR(MAX)=NULL,
@p_guUserId AS UNIQUEIDENTIFIER
AS
BEGIN

	DECLARE @l_iAuditId AS INT
	DECLARE @l_biContainerHierarchyIndex bigint 
	DECLARE @l_sContainerHierarchyString NVARCHAR(4000)

	SELECT @l_iAuditId = id FROM _audit_container_aggregations WHERE container_barcode = @p_sContainerId

	SELECT @l_biContainerHierarchyIndex = HierarchyIndex FROM aggregates WHERE aggregate_id = @p_sContainerId
	SELECT @l_sContainerHierarchyString = h_id.ToString() FROM Aggregations WHERE aggregate_id = @p_sContainerId

	CREATE TABLE #PalletsHidAndHierarchyIndex
	(
		Hid hierarchyid,
		HierarchyIndex bigint
	)

	-- Add new pallets into the container
	IF @p_sAddPalletIds IS NOT NULL
	BEGIN
		INSERT INTO #PalletsHidAndHierarchyIndex
		SELECT AGN.h_id, AG.HierarchyIndex 
		FROM Aggregations AGN
		INNER JOIN Aggregates AG ON AGN.aggregate_id = AG.aggregate_id
		WHERE AG.aggregate_id IN ( SELECT * FROM dbo.fncSplitString(',', @p_sAddPalletIds) )

		UPDATE aggregations
		SET h_id= h_id.GetReparentedValue(P.Hid,
											@l_sContainerHierarchyString + CONVERT(VARCHAR(16), P.HierarchyIndex) + '/')
		FROM #PalletsHidAndHierarchyIndex P
		WHERE h_id.IsDescendantOf(P.Hid) = 1
	END

	-- Empty the #PalletsHidAndHierarchyIndex table
	DELETE FROM #PalletsHidAndHierarchyIndex

	-- Remove pallets from the container
	IF @p_sDeletePalletIds IS NOT NULL
	BEGIN
		INSERT INTO #PalletsHidAndHierarchyIndex
		SELECT AGN.h_id, AG.HierarchyIndex 
		FROM Aggregations AGN
		INNER JOIN Aggregates AG ON AGN.aggregate_id = AG.aggregate_id
		WHERE AG.aggregate_id IN ( SELECT * FROM dbo.fncSplitString(',', @p_sDeletePalletIds) )

		UPDATE aggregations
		SET h_id= h_id.GetReparentedValue(P.Hid,
										 '/1/3/' + CONVERT(VARCHAR(16), P.HierarchyIndex) + '/')
		FROM #PalletsHidAndHierarchyIndex P
		WHERE h_id.IsDescendantOf(P.Hid) = 1
	END

	IF ((@p_sAddPalletIds IS NOT NULL) OR (@p_sDeletePalletIds IS NOT NULL))
		UPDATE _audit_container_aggregations
		SET modified = GETDATE(), finished = GETDATE()
		WHERE id = @l_iAuditId

	DROP TABLE #PalletsHidAndHierarchyIndex
END -- End of Stored Procedure
GO


