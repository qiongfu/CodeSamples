USE [ProLinc]
GO

/****** Object:  StoredProcedure [dbo].[Aggregation_EditCarton]    Script Date: 11/6/2025 2:30:04 PM ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO




/*
    Stored Procedure Name: Aggregation_EditCarton
	Description: Add new core to the carton or remove cores from the carton
    History:
    Date       Developer             Comments
    ---------- --------------------- ------------------------------------------------
    5/8/2017   QFU					 Created stored procedure
*/
CREATE PROCEDURE [dbo].[Aggregation_EditCarton]
@p_sCartonId AS VARCHAR(16),
@p_sAddCoreIds AS VARCHAR(MAX)=NULL,
@p_sDeleteCoreIds AS VARCHAR(MAX)=NULL,
@p_guUserId AS UNIQUEIDENTIFIER
AS
BEGIN

	DECLARE @l_iAuditId AS INT
	DECLARE @l_iAffectedRows AS INT
	DECLARE @l_biCartonHierarchyIndex bigint 
	DECLARE @l_sCartonHierarchyString NVARCHAR(4000)

	SELECT @l_iAuditId = id FROM _audit_carton_aggregations WHERE carton_barcode = @p_sCartonId

	SELECT @l_biCartonHierarchyIndex = HierarchyIndex FROM aggregates WHERE aggregate_id = @p_sCartonId
	SELECT @l_sCartonHierarchyString = h_id.ToString() FROM Aggregations WHERE aggregate_id = @p_sCartonId

	IF @p_sAddCoreIds IS NOT NULL
		UPDATE aggregations
		SET h_id= h_id.GetReparentedValue('/1/1/' + CONVERT(VARCHAR(16), AG.HierarchyIndex) + '/',
										 @l_sCartonHierarchyString + CONVERT(VARCHAR(16), AG.HierarchyIndex) + '/')
		FROM Aggregations AGN
		INNER JOIN Aggregates AG ON AGN.aggregate_id = AG.aggregate_id 
		WHERE AGN.h_id.IsDescendantOf('/1/1/' + CONVERT(VARCHAR(16), AG.HierarchyIndex) + '/' ) = 1
			  AND AG.aggregate_id IN ( SELECT * FROM dbo.fncSplitString(',', @p_sAddCoreIds) )

	IF @p_sDeleteCoreIds IS NOT NULL
		UPDATE aggregations
		SET h_id= h_id.GetReparentedValue(@l_sCartonHierarchyString + CONVERT(VARCHAR(16), AG.HierarchyIndex) + '/',
										  '/1/1/' + CONVERT(VARCHAR(16), AG.HierarchyIndex) + '/')		 
		FROM Aggregations AGN
		INNER JOIN Aggregates AG ON AGN.aggregate_id = AG.aggregate_id 
		WHERE AGN.h_id.IsDescendantOf(@l_sCartonHierarchyString + CONVERT(VARCHAR(16), AG.HierarchyIndex) + '/' ) = 1
			  AND AG.aggregate_id IN ( SELECT * FROM dbo.fncSplitString(',', @p_sDeleteCoreIds) )

    IF ((@p_sAddCoreIds IS NOT NULL) OR (@p_sDeleteCoreIds IS NOT NULL))
		UPDATE _audit_carton_aggregations
		SET modified = GETDATE(), finished = GETDATE()
		WHERE id = @l_iAuditId

END -- End of Stored Procedure
GO


