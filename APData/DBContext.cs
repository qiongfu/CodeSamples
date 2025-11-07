using System;
using System.Data;
using System.Data.Entity;
using System.Data.Entity.Infrastructure;
using System.Linq;

namespace AshtonPotter.Data
{

    public class DBContext : DbContext
    {

        /// <summary>
        /// Override for onModelCreating event for entity framework data model generation. This is the fluent API where tables and entities can be mapped, columns 
        /// and fields can be mapped, and other mappings that would otherwise break the entity framework model can be mapped. The only mappings that need
        /// to be explicitly defined are those that do not follow standard naming schemas that entity framework is expecting.
        /// </summary>
        /// <param name="modelBuilder">System.Data.Entity.DbModelBuilder</param>
        /// <remarks></remarks>

        protected override void OnModelCreating(System.Data.Entity.DbModelBuilder modelBuilder)
        {
            //Entity = class name in the entities folder / table = name of DB Table
            //This will happen implicitly - only here because this is how it would 
            //need to be configured so that Entity Framework understands exceptions
            //included here for illustrative purposes
            modelBuilder.Entity<AshtonPotter.Data.Entities.Aggregate>().ToTable("Aggregates");
            modelBuilder.Entity<AshtonPotter.Data.Entities.Aggregates_ScansNotFound_Log>().ToTable("Aggregate_ScansNotFound_Log");
            modelBuilder.Entity<AshtonPotter.Data.Entities.Aggregation>().ToTable("Aggregations");
            modelBuilder.Entity<AshtonPotter.Data.Entities.AggregationShippingInformation>().ToTable("vwAggregationShippingInformation");
            modelBuilder.Entity<AshtonPotter.Data.Entities.AggregationSummary>();
            modelBuilder.Entity<AshtonPotter.Data.Entities.APIInformationSummary>();
            modelBuilder.Entity<AshtonPotter.Data.Entities.Attribute>().ToTable("Attribute");
            modelBuilder.Entity<AshtonPotter.Data.Entities.AuditBarcodeReworks>().ToTable("_audit_barcode_reworks");
            modelBuilder.Entity<AshtonPotter.Data.Entities.AuditBarcodeReplacement>().ToTable("_audit_barcode_replacement");
            modelBuilder.Entity<AshtonPotter.Data.Entities.AuditCoreAggregation>().ToTable("_audit_core_aggregations");
            modelBuilder.Entity<AshtonPotter.Data.Entities.AuditLabelGenerationExport>().ToTable("_audit_label_generation_exports");
            modelBuilder.Entity<AshtonPotter.Data.Entities.AuditShipping>().ToTable("_audit_shippings");
            modelBuilder.Entity<AshtonPotter.Data.Entities.AuditZebraExport>().ToTable("_audit_zebra_exports");
            modelBuilder.Entity<AshtonPotter.Data.Entities.Category>().ToTable("Category");
            modelBuilder.Entity<AshtonPotter.Data.Entities.ClientIPReportTypeMapping>().ToTable("ClientIPReportTypeMapping");
            modelBuilder.Entity<AshtonPotter.Data.Entities.Code>().ToTable("Codes");
            modelBuilder.Entity<AshtonPotter.Data.Entities.CodeAttribute>().ToTable("Codes_Attribute_xref");
            modelBuilder.Entity<AshtonPotter.Data.Entities.Codes_ScansNotFound_Log>().ToTable("Code_ScansNotFound_Log");
            modelBuilder.Entity<AshtonPotter.Data.Entities.CurrentLocation>().ToTable("vwCurrentLocation");
            modelBuilder.Entity<AshtonPotter.Data.Entities.Customer>().ToTable("Customer");
            modelBuilder.Entity<AshtonPotter.Data.Entities.DataType>().ToTable("DataType");
            modelBuilder.Entity<AshtonPotter.Data.Entities.DemoGroup>().ToTable("DemoGroups");
            modelBuilder.Entity<AshtonPotter.Data.Entities.DominoRow2Type>().ToTable("DominoRow2Type");
            modelBuilder.Entity<AshtonPotter.Data.Entities.Equipment>().ToTable("Equipment");
            modelBuilder.Entity<AshtonPotter.Data.Entities.EquipmentSecurityDeviceXref>().ToTable("Equipment_SecurityDevice_xref");
            modelBuilder.Entity<AshtonPotter.Data.Entities.FinishingType>().ToTable("FinishingType");
            modelBuilder.Entity<AshtonPotter.Data.Entities.LabelGenerationRequest>().ToTable("LabelGenerationRequest");
            modelBuilder.Entity<AshtonPotter.Data.Entities.LabelTypes>().ToTable("LabelType");
            modelBuilder.Entity<AshtonPotter.Data.Entities.Location>().ToTable("Location");
            modelBuilder.Entity<AshtonPotter.Data.Entities.LocationType>().ToTable("LocationType");
            modelBuilder.Entity<AshtonPotter.Data.Entities.Log>().ToTable("Log");
            modelBuilder.Entity<AshtonPotter.Data.Entities.Notification>().ToTable("Notifications");
            modelBuilder.Entity<AshtonPotter.Data.Entities.NotificationDisposition>().ToTable("NotificationDisposition");
            modelBuilder.Entity<AshtonPotter.Data.Entities.NotificationType>().ToTable("NotificationType");
            modelBuilder.Entity<AshtonPotter.Data.Entities.NotificationEmailXRef>().ToTable("NotificationEmailXRef");
            modelBuilder.Entity<AshtonPotter.Data.Entities.PartNumber>().ToTable("PartNumber");
            modelBuilder.Entity<AshtonPotter.Data.Entities.PostMfgAggregation>().ToTable("PostMfgAggregation");
            modelBuilder.Entity<AshtonPotter.Data.Entities.PostMfgAuditTrail>().ToTable("PostMfgAuditTrail");
            modelBuilder.Entity<AshtonPotter.Data.Entities.PostMfgShipment>().ToTable("PostMfgShipment");
            modelBuilder.Entity<AshtonPotter.Data.Entities.PostMfgStatus>().ToTable("PostMfgStatus");
            modelBuilder.Entity<AshtonPotter.Data.Entities.Product>().ToTable("Product");
            modelBuilder.Entity<AshtonPotter.Data.Entities.Region>().ToTable("Region");
            modelBuilder.Entity<AshtonPotter.Data.Entities.Request>().ToTable("Requests");
            modelBuilder.Entity<AshtonPotter.Data.Entities.RequestDetail>().ToTable("RequestsDetails");
            modelBuilder.Entity<AshtonPotter.Data.Entities.SecurityDevice>().ToTable("SecurityDevice");
            modelBuilder.Entity<AshtonPotter.Data.Entities.SecurityUser>().ToTable("SecurityUser");
            //.HasOptional(u => u.PrimaryRoleId)
            modelBuilder.Entity<AshtonPotter.Data.Entities.SecurityUserLocation>().ToTable("SecurityUserLocation_xref");
            modelBuilder.Entity<AshtonPotter.Data.Entities.SecurityUserRole>().ToTable("SecurityUserRoles");
            modelBuilder.Entity<AshtonPotter.Data.Entities.SecurityUserSetting>().ToTable("SecurityUserSetting");
            modelBuilder.Entity<AshtonPotter.Data.Entities.SecurityRole>().ToTable("SecurityRole");
            modelBuilder.Entity<AshtonPotter.Data.Entities.SerializedCodeType>().ToTable("SerializedCodeType");
            modelBuilder.Entity<AshtonPotter.Data.Entities.Setting>().ToTable("Settings");
            modelBuilder.Entity<AshtonPotter.Data.Entities.Shift>().ToTable("Shifts");
            modelBuilder.Entity<AshtonPotter.Data.Entities.ShippingCarrier>().ToTable("ShippingCarrier");
            modelBuilder.Entity<AshtonPotter.Data.Entities.Shippings>().ToTable("shippings");
            modelBuilder.Entity<AshtonPotter.Data.Entities.ProductImport>().ToTable("UPCImport");
            modelBuilder.Entity<AshtonPotter.Data.Entities.ReconciliationSummary>();
            modelBuilder.Entity<AshtonPotter.Data.Entities.AggregationNode>();

            modelBuilder.Entity<AshtonPotter.Data.Entities.Chart>().ToTable("Charts");

            base.OnModelCreating(modelBuilder);
            System.Data.Entity.Database.SetInitializer<DbContext>(null);
        }

        public DbSet<AshtonPotter.Data.Entities.Aggregate> Aggregates { get; set; }
        public DbSet<AshtonPotter.Data.Entities.Aggregates_ScansNotFound_Log> Aggregate_ScansNotFound_Logs { get; set; }
        public DbSet<AshtonPotter.Data.Entities.AggregationNode> AggregationNodes { get; set; }
        public DbSet<AshtonPotter.Data.Entities.Aggregation> Aggregations { get; set; }
        public DbSet<AshtonPotter.Data.Entities.AggregationShippingInformation> AggregationShippingInformation { get; set; }
        public DbSet<AshtonPotter.Data.Entities.AggregationSummary> AggregationSummaries { get; set; }
        public DbSet<AshtonPotter.Data.Entities.AggregationContentSummary> AggregationContentSummaries { get; set; }
        public DbSet<AshtonPotter.Data.Entities.AggregationsShippingSummary> AggregationsShippingSummaries { get; set; }
        public DbSet<AshtonPotter.Data.Entities.LabelRequestExportSummary> InkJetPrinterFileExportSummaries { get; set; }
        public DbSet<AshtonPotter.Data.Entities.APIInformationSummary> APIInformationSummaries { get; set; }
        public DbSet<AshtonPotter.Data.Entities.Attribute> Attributes { get; set; }
        public DbSet<AshtonPotter.Data.Entities.AuditBarcodeReworks> AuditBarcodeReworks { get; set; }
        public DbSet<AshtonPotter.Data.Entities.AuditBarcodeReplacement> AuditBarcodeReplacements { get; set; }
        public DbSet<AshtonPotter.Data.Entities.AuditCoreAggregation> AuditCoreAggregations { get; set; }
        public DbSet<AshtonPotter.Data.Entities.AuditLabelGenerationExport> AuditLabelGenerationExports { get; set; }
        public DbSet<AshtonPotter.Data.Entities.AuditShipping> AuditShippings { get; set; }
        public DbSet<AshtonPotter.Data.Entities.AuditZebraExport> AuditZebraExports { get; set; }
        public DbSet<AshtonPotter.Data.Entities.CartonCoreInfo> CartonCoreInfos { get; set; }
        public DbSet<AshtonPotter.Data.Entities.CartonPackCodeSummary> CartonPackCodeSummary { get; set; }
        public DbSet<AshtonPotter.Data.Entities.Category> Categories { get; set; }
        public DbSet<AshtonPotter.Data.Entities.Chart> Charts { get; set; }
        public DbSet<AshtonPotter.Data.Entities.ClientIPReportTypeMapping> ClientIPReportTypeMappings { get; set; }
        public DbSet<AshtonPotter.Data.Entities.CodeAttribute> CodeAttributes { get; set; }
        public DbSet<AshtonPotter.Data.Entities.Code> Codes { get; set; }
        public DbSet<AshtonPotter.Data.Entities.Codes_ScansNotFound_Log> Code_ScansNotFound_Logs { get; set; }
        public DbSet<AshtonPotter.Data.Entities.CurrentLocation> CurrentLocation { get; set; }
        public DbSet<AshtonPotter.Data.Entities.Customer> Customers { get; set; }
        public DbSet<AshtonPotter.Data.Entities.DataType> DataTypes { get; set; }
        public DbSet<AshtonPotter.Data.Entities.DemoGroup> DemoGroups { get; set; }
        public DbSet<AshtonPotter.Data.Entities.DominoRow2Type> DominoRow2Types { get; set; }
        public DbSet<AshtonPotter.Data.Entities.Equipment> Equipments { get; set; }
        public DbSet<AshtonPotter.Data.Entities.EquipmentSecurityDeviceXref> EquipmentSecurityDeviceXrefs { get; set; }
        public DbSet<AshtonPotter.Data.Entities.FinishingType> FinishingTypes { get; set; }
        public DbSet<AshtonPotter.Data.Entities.LabelGenerationRequest> LabelGenerationRequests { get; set; }
        public DbSet<AshtonPotter.Data.Entities.LabelTypes> LabelTypes { get; set; }
        public DbSet<AshtonPotter.Data.Entities.Location> Locations { get; set; }
        public DbSet<AshtonPotter.Data.Entities.LocationType> LocationTypes { get; set; }
        public DbSet<AshtonPotter.Data.Entities.Log> Logs { get; set; }
        public DbSet<AshtonPotter.Data.Entities.Notification> Notifications { get; set; }
        public DbSet<AshtonPotter.Data.Entities.NotificationDisposition> NotificationDispositions { get; set; }
        public DbSet<AshtonPotter.Data.Entities.NotificationEmailXRef> NotificationEmails { get; set; }
        public DbSet<AshtonPotter.Data.Entities.NotificationType> NotificationTypes { get; set; }
        public DbSet<AshtonPotter.Data.Entities.PartNumber> PartNumbers { get; set; }
        public DbSet<AshtonPotter.Data.Entities.POCartonSummary> POCartonSummaries { get; set; }
        public DbSet<AshtonPotter.Data.Entities.PostMfgAggregation> PostMfgAggregations { get; set; }
        public DbSet<AshtonPotter.Data.Entities.PostMfgAuditTrail> PostMfgAuditTrails { get; set; }
        public DbSet<AshtonPotter.Data.Entities.PostMfgShipment> PostMfgShipment { get; set; }
        public DbSet<AshtonPotter.Data.Entities.PostMfgStatus> PostMfgStatuses { get; set; }
        public DbSet<AshtonPotter.Data.Entities.Product> Products { get; set; }
        public DbSet<AshtonPotter.Data.Entities.ReconciliationSummary> ReconciliationSummary { get; set; }
        public DbSet<AshtonPotter.Data.Entities.Region> Regions { get; set; }
        public DbSet<AshtonPotter.Data.Entities.ReplaceCodesCoreSummary> ReplaceCodesCoreSummaries { get; set; }
        public DbSet<AshtonPotter.Data.Entities.Request> Requests { get; set; }
        public DbSet<AshtonPotter.Data.Entities.RequestDetail> RequestDetails { get; set; }
        public DbSet<AshtonPotter.Data.Entities.SecurityDevice> SecurityDevices { get; set; }
        public DbSet<AshtonPotter.Data.Entities.SecurityRole> SecurityRoles { get; set; }
        public DbSet<AshtonPotter.Data.Entities.SecurityUser> SecurityUsers { get; set; }
        public DbSet<AshtonPotter.Data.Entities.SecurityUserLocation> SecurityUserLocations { get; set; }
        public DbSet<AshtonPotter.Data.Entities.SecurityUserRole> SecurityUserRoles { get; set; }
        public DbSet<AshtonPotter.Data.Entities.SecurityUserSetting> SecurityUserSettings { get; set; }
        public DbSet<AshtonPotter.Data.Entities.SerializedCodeType> SerializedCodeTypes { get; set; }
        public DbSet<AshtonPotter.Data.Entities.Setting> Settings { get; set; }
        public DbSet<AshtonPotter.Data.Entities.Shift> Shifts { get; set; }
        public DbSet<AshtonPotter.Data.Entities.ShippingCarrier> ShippingCarriers { get; set; }
        public DbSet<AshtonPotter.Data.Entities.Shippings> Shippings { get; set; }
        public DbSet<AshtonPotter.Data.Entities.SuperCoilerStatusSummary> SuperCoilerStatusSummaries { get; set; }
        public DbSet<AshtonPotter.Data.Entities.ProductImport> UPCImports { get; set; }
        public DbSet<AshtonPotter.Data.Entities.ZebraPrinterFileExportSummary> ZebraPrinterFileExportSummaries { get; set; }

        /// <summary>
        /// Returns aggregation record
        /// </summary>
        /// <param name="p_sLocationId"></param>
        /// <param name="p_sQRCode"></param>
        /// <returns></returns>
        public System.Data.Entity.Infrastructure.DbSqlQuery<AshtonPotter.Data.Entities.Aggregation> GetAggregation(Guid p_sLocationId, string p_sQRCode)
        {
            return Aggregations.SqlQuery("SELECT h_id.ToString() AS h_id, aggregate_id, LocationID, ShipToDate, ReceivedUserID, ReceivedDate FROM Aggregations WHERE LocationID = @p0 AND aggregate_id = @p1", p_sLocationId, p_sQRCode);
        }

        /// <summary>
        /// Returns parent aggregation record
        /// </summary>
        /// <param name="p_sLocationId"></param>
        /// <param name="p_sQRCode"></param>
        /// <returns></returns>
        public System.Data.Entity.Infrastructure.DbSqlQuery<AshtonPotter.Data.Entities.Aggregate> GetAggregationParent(string p_sAggregateId)
        {
            return Aggregates.SqlQuery("SELECT A.* FROM Aggregates A INNER JOIN aggregations PARENT ON A.aggregate_id = PARENT.aggregate_id INNER JOIN aggregations CHILD ON CHILD.h_id.GetAncestor(1) = PARENT.h_id WHERE CHILD.aggregate_id = @p0", p_sAggregateId);
        }

        /// <summary>
        /// Returns summary of child aggregation records
        /// </summary>
        /// <param name="p_sAggregateId"></param>
        /// <returns></returns>
        public System.Data.Entity.Infrastructure.DbSqlQuery<AshtonPotter.Data.Entities.AggregationSummary> GetAggregationSummary(string p_sAggregateId)
        {
            return AggregationSummaries.SqlQuery("EXEC Aggregations_LoadAggregationSummary @p0", p_sAggregateId);
        }
        /// <summary>
        /// Returns summary of child aggregation records
        /// </summary>
        /// <param name="p_sAggregateId"></param>
        /// <returns></returns>
        public System.Data.Entity.Infrastructure.DbSqlQuery<AshtonPotter.Data.Entities.AggregationSummary> GetAggregationCores(string p_sAggregateId)
        {
            return AggregationSummaries.SqlQuery("EXEC Aggregations_LoadCores @p0", p_sAggregateId);
        }
        public System.Data.Entity.Infrastructure.DbSqlQuery<AshtonPotter.Data.Entities.CartonCoreInfo> GetCartonCoreInfo(string[] p_sAggregateIds)
        {
            return this.CartonCoreInfos.SqlQuery("EXEC Carton_LoadCores @p_rsAggregateIds", CreateAggregateIdParamList("@p_rsAggregateIds", p_sAggregateIds));
        }
        public System.Data.Entity.Infrastructure.DbSqlQuery<AshtonPotter.Data.Entities.AggregationsShippingSummary> GetAggregationsShippingSummary(string[] p_sAggregateIds)
        {
            return this.AggregationsShippingSummaries.SqlQuery("EXEC Aggregations_ShippingSummary @p_rsAggregateIds", CreateAggregateIdParamList("@p_rsAggregateIds", p_sAggregateIds));
        }
        /// <summary>
        /// Returns core summary for rework given coreId
        /// </summary>
        /// <param name="p_sAggregateId"></param>
        /// <returns></returns>
        public System.Data.Entity.Infrastructure.DbSqlQuery<AshtonPotter.Data.Entities.ReplaceCodesCoreSummary> GetReplaceCodesCoreSummary(string p_sAggregateId)
        {
            return ReplaceCodesCoreSummaries.SqlQuery("EXEC ReplaceCodes_CoreSummary @p0", p_sAggregateId);
        }

        /// <summary>
        /// Returns rework history given coreId
        /// </summary>
        /// <param name="p_sAggregateId"></param>
        /// <returns></returns>
        public System.Data.Entity.Infrastructure.DbSqlQuery<AshtonPotter.Data.Entities.AuditBarcodeReplacement> GetAuditBarcodeReplacements(string p_sAggregateId)
        {
            return AuditBarcodeReplacements.SqlQuery("EXEC ReplaceCodes_AuditBarcodeReplacements @p0", p_sAggregateId);
        }

        /// <summary>
        /// Returns content summary for carton, pallet or container
        /// </summary>
        /// <param name="p_sAggregateId"></param>
        /// <returns></returns>
        public System.Data.Entity.Infrastructure.DbSqlQuery<AshtonPotter.Data.Entities.AggregationContentSummary> GetAggregationContentSummary(string p_sAggregateId)
        {
            return AggregationContentSummaries.SqlQuery("EXEC Aggregations_LoadAggregationContentSummary @p0", p_sAggregateId);
        }

        /// <summary>
        /// Returns codes collection given CoreId and defectCodeMask
        /// </summary>
        /// <param name="p_sCoreId"></param>
        /// <param name="p_iDefectCodeMask"></param>
        /// <returns></returns>
        public System.Data.Entity.Infrastructure.DbSqlQuery<AshtonPotter.Data.Entities.Code> GetCodesByCoreIdAndDefectMask(string p_sCoreId, int p_iDefectCodeMask, bool p_bIncludeGood)
        {
            return Codes.SqlQuery("EXEC ReplaceCodes_CoreDetails @p0, @p1, @p2", p_sCoreId, p_iDefectCodeMask, p_bIncludeGood);
        }

        /// <summary>
        /// Returns content summary for ink jet printer file exports
        /// </summary>
        /// <param name="p_iDays"></param>
        /// <returns></returns>
        public System.Data.Entity.Infrastructure.DbSqlQuery<AshtonPotter.Data.Entities.LabelRequestExportSummary> GetLabelRequestExportSummary(int p_iDays, int p_iLabelTypeId)
        {
            return InkJetPrinterFileExportSummaries.SqlQuery("EXEC GetLabelRequestExportSummary @p0, @p1", p_iDays, p_iLabelTypeId);
        }

        /// <summary>
        /// Returns content summary for zebra printer file exports
        /// </summary>
        /// <param name="p_iDays"></param>
        /// <returns></returns>
        public System.Data.Entity.Infrastructure.DbSqlQuery<AshtonPotter.Data.Entities.ZebraPrinterFileExportSummary> GetZebraPrinterFileExportSummary(int p_iDays)
        {
            return ZebraPrinterFileExportSummaries.SqlQuery("EXEC GetZebraPrinterFileExportSummary @p0", p_iDays);
        }

        /// <summary>
        /// Returns content summary for super coiler status
        /// </summary>
        /// <param name="p_iDays"></param>
        /// <returns></returns>
        public System.Data.Entity.Infrastructure.DbSqlQuery<AshtonPotter.Data.Entities.SuperCoilerStatusSummary> GetSuperCoilerStatusSummary(int p_iDays)
        {
            return SuperCoilerStatusSummaries.SqlQuery("EXEC GetSuperCoilerStatusSummary @p0", p_iDays);
        }

        /// <summary>
        /// Returns summary of core record
        /// </summary>
        /// <param name="p_sAggregateId"></param>
        /// <returns></returns>
        public System.Data.Entity.Infrastructure.DbSqlQuery<AshtonPotter.Data.Entities.AggregationSummary> GetCoreSummary(string p_sAggregateId)
        {
            return AggregationSummaries.SqlQuery("EXEC Aggregations_LoadCoreSummary @p0", p_sAggregateId);
        }

        /// <summary>
        /// Marks an aggregate and related codes as received
        /// </summary>
        /// <param name="p_sAggregateId"></param>
        /// <param name="p_sUserId"></param>
        public void ReceiveAggregate(string p_sAggregateId, System.Guid p_sUserId)
        {
            Database.ExecuteSqlCommand("EXEC Aggregation_Receive @p0, @p1", p_sAggregateId, p_sUserId);
        }

        /// <summary>
        /// Ships an aggregation tree to a location
        /// </summary>
        /// <param name="p_sAggregateId"></param>
        /// <param name="p_guLocationId"></param>
        /// <param name="p_sCarrierCode"></param>
        /// <param name="p_dtShippingDate"></param>
        /// <param name="p_sTrackingNumber"></param>
        /// <param name="p_sOrderNumber"></param>
        /// <param name="p_guSecurityUserId"></param>
        public void AggregationShip(string[] p_sAggregateIds, System.Guid p_guLocationId, System.Guid? @p_guRequestDetailId, string p_sCarrierCode, DateTime p_dtShippingDate, string p_sTrackingNumber, string p_sOrderNumber, System.Guid p_guSecurityUserId)
        {
            Database.ExecuteSqlCommand("EXEC Aggregation_Ship @p_rsAggregateIds,@p_guLocationId,@p_guRequestDetailId,@p_sCarrierCode,@p_dtShippingDate,@p_sTrackingNumber,@p_sOrderNumber,@p_guUserId", CreateAggregateIdParamList("@p_rsAggregateIds", p_sAggregateIds), CreateParam("@p_guLocationId", p_guLocationId, SqlDbType.UniqueIdentifier), CreateParam("@p_guRequestDetailId", p_guRequestDetailId, SqlDbType.UniqueIdentifier), CreateParam("@p_sCarrierCode", p_sCarrierCode, SqlDbType.VarChar), CreateParam("@p_dtShippingDate", p_dtShippingDate, SqlDbType.Date), CreateParam("@p_sTrackingNumber", p_sTrackingNumber, SqlDbType.VarChar), CreateParam("@p_sOrderNumber", p_sOrderNumber, SqlDbType.VarChar),CreateParam("@p_guUserId", p_guSecurityUserId, SqlDbType.UniqueIdentifier));
        }

        /// <summary>
        /// Make single good code
        /// </summary>
        /// <param name="p_sCoreId"></param>
        /// <param name="p_sCodeId"></param>
        /// <param name="p_iSequenceNumber"></param>
        /// <param name="p_sUserId"></param>
        /// <param name="p_iOperationId"></param>
        public void MakeGoodCode(string p_sCoreId, string p_sCodeId, int p_iSequenceNumber, string p_sUserId, int p_iOperationId)
        {
            Database.ExecuteSqlCommand("EXEC ReplaceCodes_MakeGoodCode @p0, @p1, @p2, @p3, @p4", p_sCoreId, p_sCodeId, p_iSequenceNumber, p_sUserId, p_iOperationId);
        }

        /// <summary>
        /// Make good codes in batch
        /// </summary>
        /// <param name="p_sCoreId"></param>
        /// <param name="p_sCodeIds"></param>
        /// <param name="p_iSequenceNumbers"></param>
        /// <param name="p_sUserId"></param>
        /// <param name="p_iOperationId"></param>
        public void MakeGoodCodesInBatch(string p_sCoreId, string p_sCodeIds, int p_iSequenceNumbers, string p_sUserId, int p_iOperationId)
        {
            Database.ExecuteSqlCommand("EXEC ReplaceCodes_MakeGoodCodesInBatch @p0, @p1, @p2, @p3, @p4", p_sCoreId, p_sCodeIds, p_iSequenceNumbers, p_sUserId, p_iOperationId);
        }

        /// <summary>
        /// Make codes good
        /// </summary>
        /// <param name="p_sFirstCodeToMakeGood"></param>
        /// <param name="p_sLastCodeToMakeGood"></param>
        /// <param name="p_sUserId"></param>
        /// <param name="p_iOperationId"></param>
        public void MakeCodesGood(string p_sFirstCodeToMakeGood, string p_sLastCodeToMakeGood, string p_sUserId, int p_iOperationId)
        {
            Database.ExecuteSqlCommand("EXEC ReplaceCodes_MakeCodesGood @p0, @p1, @p2, @p3", p_sFirstCodeToMakeGood, p_sLastCodeToMakeGood, p_sUserId, p_iOperationId);
        }

        /// <summary>
        /// Replace single code
        /// </summary>
        /// <param name="p_sCoreId"></param>
        /// <param name="p_sOriginalCodeId"></param>
        /// <param name="p_sReplacementCodeId"></param>
        /// <param name="p_iSequenceNumber"></param>
        /// <param name="p_uUserId"></param>
        /// <param name="p_iOperationId"></param>
        public void ReplaceCode(string p_sCoreId, string p_sOriginalCodeId, string p_sReplacementCodeId, int p_iSequenceNumber, Guid p_uUserId, int p_iOperationId)
        {
            Database.ExecuteSqlCommand("EXEC ReplaceCodes_ReplaceCode @p0, @p1, @p2, @p3, @p4, @p5", p_sCoreId, p_sOriginalCodeId, p_sReplacementCodeId, p_iSequenceNumber, p_uUserId, p_iOperationId);
        }

        /// <summary>
        /// Insert codes
        /// </summary>
        /// <param name="p_sInsertAfterCodeId"></param>
        /// <param name="p_sFirstCodeToInsert"></param>
        /// <param name="p_sLastCodeToInsert"></param>
        /// <param name="p_iInsertCount"></param>
        /// <param name="p_uUserId"></param>
        /// <param name="p_iOperationId"></param>
        /// <param name="p_bInsertAfter"></param>
        public void InsertCodes(string p_sInsertAfterCodeId, string p_sFirstCodeToInsert, string p_sLastCodeToInsert, int p_iInsertCount, Guid p_uUserId, int p_iOperationId, bool p_bInsertAfter)
        {
            Database.ExecuteSqlCommand("EXEC ReplaceCodes_InsertCodes @p0, @p1, @p2, @p3, @p4, @p5, @p6", p_sInsertAfterCodeId, p_sFirstCodeToInsert, p_sLastCodeToInsert, p_iInsertCount, p_uUserId, p_iOperationId, p_bInsertAfter);
        }

        /// <summary>
        /// Replace codes
        /// </summary>
        /// <param name="p_sFirstCodeToReplace"></param>
        /// <param name="p_sLastCodeToReplace"></param>
        /// <param name="p_sNewFirstCodeToReplace"></param>
        /// <param name="p_sNewLastCodeToReplace"></param>
        /// <param name="p_iNewCodesCount"></param>
        /// <param name="p_uUserId"></param>
        /// <param name="p_iOperationId"></param>
        public void ReplaceCodes(string p_sFirstCodeToReplace, string p_sLastCodeToReplace, string p_sNewFirstCodeToReplace, string p_sNewLastCodeToReplace, int p_iNewCodesCount, Guid p_uUserId)
        {
            Database.ExecuteSqlCommand("EXEC ReplaceCodes_ReplaceCodes @p0, @p1, @p2, @p3, @p4, @p5",
                p_sFirstCodeToReplace, p_sLastCodeToReplace, p_sNewFirstCodeToReplace, p_sNewLastCodeToReplace, p_iNewCodesCount, p_uUserId);
        }

        /// <summary>
        /// Delete codes
        /// </summary>
        /// <param name="p_sFirstCodeToDelete"></param>
        /// <param name="p_sLastCodeToDelete"></param>
        /// <param name="p_sUserId"></param>
        /// <param name="p_iOperationId"></param>
        public void DeleteCodes(string p_sFirstCodeToDelete, string p_sLastCodeToDelete, string p_sUserId, int p_iOperationId)
        {
            Database.ExecuteSqlCommand("EXEC ReplaceCodes_DeleteCodes @p0, @p1, @p2, @p3", p_sFirstCodeToDelete, p_sLastCodeToDelete, p_sUserId, p_iOperationId);
        }

        /// <summary>
        /// Delete code
        /// </summary>
        /// <param name="p_sCodeToDelete"></param>
        /// <param name="p_sUserId"></param>
        /// <param name="p_iOperationId"></param>
        public void DeleteCode(string p_sCodeToDelete, string p_sUserId, int p_iOperationId)
        {
            Database.ExecuteSqlCommand("EXEC ReplaceCodes_DeleteCode @p0, @p1, @p2", p_sCodeToDelete, p_sUserId, p_iOperationId);
        }

        /// <summary>
        /// Make core good
        /// </summary>
        /// <param name="p_sCoreId"></param>
        /// <param name="p_iCodesCount"></param>
        /// <param name="p_sUserId"></param>
        /// <param name="p_iOperationId"></param>
        public void MakeCoreGood(string p_sCoreId, int p_iCodesCount, string p_sUserId, int p_iOperationId)
        {
            Database.ExecuteSqlCommand("EXEC ReplaceCodes_MakeCoreGood @p0, @p1, @p2, @p3", p_sCoreId, p_iCodesCount, p_sUserId, p_iOperationId);
        }
        /// <summary>
        /// 
        /// </summary>
        /// <param name="p_sQRCode"></param>
        public void RemoveAggregation(string p_sQRCode)
        {
            Database.ExecuteSqlCommand("EXEC PostMfgAggregation_AQL @p0", p_sQRCode);
        }
        /// <summary>
        /// Scraps code
        /// </summary>
        /// <param name="p_ProductCode"></param>
        /// <param name="p_InsideBoxCode"></param>
        /// <returns>intResponse</returns>
        public int ScrapCodes(string p_ProductCode, string p_InsideBoxCode, System.Guid p_sUserId)
        {
            int intResponse = 0;
            intResponse = Database.ExecuteSqlCommand("EXEC PostMfgAggregation_Scrap @p0, @p1, @p2", p_ProductCode, p_InsideBoxCode, p_sUserId);

            return intResponse;
        }

        public int Aggregations_CartonIndex_Get(string p_sCartonId, int p_iLabelTypeId)
        {
            System.Data.SqlClient.SqlParameter l_ReturnValue = new System.Data.SqlClient.SqlParameter("@p_iCartonIndex", SqlDbType.Int) { Direction = ParameterDirection.Output };
            System.Data.SqlClient.SqlParameter[] l_Parameters = { new System.Data.SqlClient.SqlParameter("@p_sCartonId", SqlDbType.VarChar, 16) { Value = p_sCartonId},
                                                                  new System.Data.SqlClient.SqlParameter("@p_iLabelTypeId", SqlDbType.Int) { Value = p_iLabelTypeId},
                                                                  l_ReturnValue };

            Database.ExecuteSqlCommand("EXEC Aggregations_CartonIndex_Get @p_sCartonId, @p_iLabelTypeId, @p_iCartonIndex OUTPUT", l_Parameters);

            return (int)l_ReturnValue.Value;
        }
        public int Aggregations_PalletIndex_Get(string p_sPalletId, int p_iLabelTypeId)
        {
            System.Data.SqlClient.SqlParameter l_ReturnValue = new System.Data.SqlClient.SqlParameter("@p_iPalletIndex", SqlDbType.Int) { Direction = ParameterDirection.Output };
            System.Data.SqlClient.SqlParameter[] l_Parameters = { new System.Data.SqlClient.SqlParameter("@p_sPalletId", SqlDbType.VarChar, 16) { Value = p_sPalletId},
                                                                  new System.Data.SqlClient.SqlParameter("@p_iLabelTypeId", SqlDbType.Int) { Value = p_iLabelTypeId},
                                                                  l_ReturnValue };

            Database.ExecuteSqlCommand("EXEC Aggregations_PalletIndex_Get @p_sPalletId, @p_iLabelTypeId, @p_iPalletIndex OUTPUT", l_Parameters);

            return (int)l_ReturnValue.Value;
        }
        public string Aggregation_LastHighHRCode(Data.Entities.Aggregate.AggregateStatus p_iAggregateStatusId, int p_iLabelTypeId)
        {
            System.Data.SqlClient.SqlParameter l_ReturnValue = new System.Data.SqlClient.SqlParameter("@p_sPreviousHighHRCode", SqlDbType.VarChar) { Direction = ParameterDirection.Output, Size = 16 };
            System.Data.SqlClient.SqlParameter[] l_Parameters = { new System.Data.SqlClient.SqlParameter("@p_iAggregateStatusId", SqlDbType.Int) { Value = p_iAggregateStatusId},
                                                                  new System.Data.SqlClient.SqlParameter("@p_iLabelTypeId", SqlDbType.Int) { Value = p_iLabelTypeId},
                                                                  l_ReturnValue };

            Database.ExecuteSqlCommand("EXEC Aggregation_LastHighHRCode @p_iAggregateStatusId, @p_iLabelTypeId, @p_sPreviousHighHRCode OUTPUT", l_Parameters);

            return l_ReturnValue.Value.ToString();
        }
        public int Aggregation_GetLabelTypeId(string p_sAggregateId)
        {
            System.Data.SqlClient.SqlParameter l_ReturnValue = new System.Data.SqlClient.SqlParameter("@p_iLabelTypeId", SqlDbType.Int) { Direction = ParameterDirection.Output };
            System.Data.SqlClient.SqlParameter[] l_Parameters = { new System.Data.SqlClient.SqlParameter("@p_sAggregateId", SqlDbType.VarChar) { Value = p_sAggregateId, Size=16},
                                                                  l_ReturnValue };

            Database.ExecuteSqlCommand("EXEC Aggregation_GetLabelTypeId @p_sAggregateId, @p_iLabelTypeId OUTPUT", l_Parameters);

            return (int)(l_ReturnValue.Value);
        }
        public string Aggregation_PreviousHighHRCode(string p_sAggregateId)
        {
            System.Data.SqlClient.SqlParameter l_ReturnValue = new System.Data.SqlClient.SqlParameter("@p_sPreviousHighHRCode", SqlDbType.VarChar) { Direction = ParameterDirection.Output, Size = 16 };
            System.Data.SqlClient.SqlParameter[] l_Parameters = { new System.Data.SqlClient.SqlParameter("@p_sAggregateId", SqlDbType.VarChar) { Value = p_sAggregateId},
                                                                  l_ReturnValue };

            Database.ExecuteSqlCommand("EXEC Aggregation_PreviousHighHRCode @p_sAggregateId, @p_sPreviousHighHRCode OUTPUT", l_Parameters);

            return l_ReturnValue.Value.ToString();
        }

        /// <summary>
        /// Gets UPC summary for all QR codes associated with a Carton.
        /// </summary>
        /// <returns></returns>
        public System.Data.Entity.Infrastructure.DbSqlQuery<AshtonPotter.Data.Entities.CartonPackCodeSummary> GetCartonPackCodeSummary(string p_sCartonQRCode)
        {
            return CartonPackCodeSummary.SqlQuery("EXEC PostMfgAggregation_LoadChildUPCSummary @p0", p_sCartonQRCode);
        }

        public System.Data.Entity.Infrastructure.DbSqlQuery<AshtonPotter.Data.Entities.SecurityRole> GetSecurityUserRoles(System.Guid p_guUserId, string p_sDeviceName)
        {
            return SecurityRoles.SqlQuery("EXEC SecurityUser_GetRoles @p0, @p1", p_guUserId, p_sDeviceName);
        }

        /// <summary>
        /// Returns Label reconciliation summary information
        /// </summary>
        /// <returns></returns>
        public System.Data.Entity.Infrastructure.DbSqlQuery<AshtonPotter.Data.Entities.ReconciliationSummary> GetReconciliationSummary(string p_sBeginningCode, string p_sEndingCode)
        {
            return ReconciliationSummary.SqlQuery("EXEC Reconciliation_GetLabelSummary @p0, @p1", p_sBeginningCode, p_sEndingCode);
        }

        public System.Data.Entity.Infrastructure.DbSqlQuery<AshtonPotter.Data.Entities.AggregationNode> GetAggregationTree(string p_sAggregateId)
        {
            return GetAggregationTree(new string[] { p_sAggregateId });
        }
        public System.Data.Entity.Infrastructure.DbSqlQuery<AshtonPotter.Data.Entities.AggregationNode> GetAggregationTree(string[] p_sAggregateIds)
        {
            return AggregationNodes.SqlQuery("EXEC Aggregations_LoadTree @p_rsAggregateIds", CreateAggregateIdParamList("@p_rsAggregateIds", p_sAggregateIds));
        }

        public Entities.JobWorksheet GetJobWorksheet(Guid jobId)
        {
            Entities.JobWorksheet workSheet = new Entities.JobWorksheet();

            Database.Connection.Open();
            System.Data.Common.DbCommand cmd = Database.Connection.CreateCommand();
            cmd.CommandText = "Job_LoadWorksheet";
            cmd.CommandType = CommandType.StoredProcedure;
            cmd.Parameters.Add(CreateParam("@JobId", jobId, SqlDbType.UniqueIdentifier));

            System.Data.Common.DbDataReader reader = cmd.ExecuteReader();
            
            workSheet.Header = ((IObjectContextAdapter)this).ObjectContext.Translate<Entities.JobWorksheetHeader>(reader).ToList();

            if (reader.NextResult())
            {
                workSheet.Detail = ((IObjectContextAdapter)this).ObjectContext.Translate<Entities.JobWorksheetDetail>(reader).ToList();
            }

            return workSheet;
        }

        /// <summary>
        /// Updates codes based on reconciliation data
        /// </summary>
        public void Reconciliation_UpdateCodes(int? p_iBeginningSeqNo, int? p_iEndingSeqNo, string p_sRollId)
        {
            Database.ExecuteSqlCommand("EXEC Reconciliation_UpdateCodes @p0, @p1, @p2", p_iBeginningSeqNo, p_iEndingSeqNo, p_sRollId);
        }

        /// <summary>
        /// Aggregate codes to the core.
        /// </summary>
        /// <param name="p_sCoreId"></param>
        /// <param name="p_sCodeId"></param>
        /// <param name="p_guUserId"></param>
        public void Aggregation_CodesToCore(string p_sCoreId, string p_sCodeId, System.Guid p_guUserId, string p_sComputerName)
        {
            Database.ExecuteSqlCommand("EXEC Aggregation_CodesToCore @p0, @p1, @p2, @p3", p_sCoreId, p_sCodeId, p_guUserId, p_sComputerName);
        }

        /// <summary>
        /// DeAggregate codes from the core.
        /// </summary>
        /// <param name="p_sCoreId"></param>
        /// <param name="p_guUserId"></param>
        public void Core_DeaggregateCodes(string p_sCoreId, System.Guid p_guUserId)
        {
            Database.ExecuteSqlCommand("EXEC Core_DeaggregateCodes @p0, @p1", p_sCoreId, p_guUserId);
        }

        /// <summary>
        /// Scrap the core
        /// </summary>
        /// <param name="p_sCoreId"></param>
        /// <param name="p_guUserId"></param>
        /// <param name="p_iOperationId"></param>
        public void Aggregation_ScrapCore(string p_sCoreId, System.Guid p_guUserId)
        {
            int SCRAP_CORE = 4;  // Value from the old web form source code ??
            System.Data.SqlClient.SqlParameter[] l_Parameters = { new System.Data.SqlClient.SqlParameter("@p_sCoreId", SqlDbType.VarChar) { Value = p_sCoreId, Size = 16 },
                                                                  new System.Data.SqlClient.SqlParameter("@p_guUserId", SqlDbType.UniqueIdentifier) { Value = p_guUserId},
                                                                  new System.Data.SqlClient.SqlParameter("@p_iOperatorId", SqlDbType.Int) { Value = SCRAP_CORE}};

            Database.ExecuteSqlCommand("EXEC Aggregation_ScrapCore @p_sCoreId, @p_guUserId, @p_iOperatorId", l_Parameters);
        }

        /// <summary>
        /// Aggregate cores to the carton.
        /// </summary>
        /// <param name="p_sCartonId"></param>
        /// <param name="p_sCoreIds"></param>
        /// <param name="p_guUserId"></param>
        public void Aggregation_CoresToCarton(string p_sCartonId, string p_sCoreIds, System.Guid p_guUserId, string p_sComputerName)
        {
            Database.ExecuteSqlCommand("EXEC Aggregation_CoresToCarton @p0, @p1, @p2, @p3", p_sCartonId, p_sCoreIds, p_guUserId, p_sComputerName);
        }

        /// <summary>
        /// Edit Carton: add new core to the carton or remove the existing cores from the carton.
        /// </summary>
        /// <param name="p_sCartonId"></param>
        /// <param name="p_sAddCoreIds"></param>
        /// <param name="p_sDeleteCoreIds"></param> 
        /// <param name="p_guUserId"></param>
        public void Aggregation_EditCarton(string p_sCartonId, string p_sAddCoreIds, string p_sDeleteCoreIds, System.Guid p_guUserId)
        {
            Database.ExecuteSqlCommand("EXEC Aggregation_EditCarton @p0, @p1, @p2, @p3",
                                            p_sCartonId,
                                            string.IsNullOrEmpty(p_sAddCoreIds) ? null : p_sAddCoreIds,
                                            string.IsNullOrEmpty(p_sDeleteCoreIds) ? null : p_sDeleteCoreIds,
                                            p_guUserId);
        }
        /// <summary>
        /// Deaggregate a parent aggregate record's children, and remove itself from its parent aggregation.
        /// </summary>
        /// <param name="p_sAggregateId"></param>
        public void Aggregations_Deaggregate(string p_sAggregateId)
        {
            Database.ExecuteSqlCommand("EXEC Aggregations_Deaggregate @p0",p_sAggregateId);
        }

        /// <summary>
        /// Aggregate cartons to the pallet.
        /// </summary>
        /// <param name="p_sPalletId"></param>
        /// <param name="p_sCartonIds"></param>
        /// <param name="p_guUserId"></param>
        public void Aggregation_CartonsToPallet(string p_sPalletId, string p_sCartonIds, System.Guid p_guUserId, string p_sComputerName)
        {
            Database.ExecuteSqlCommand("EXEC Aggregation_CartonsToPallet @p0, @p1, @p2, @p3", p_sPalletId, p_sCartonIds, p_guUserId, p_sComputerName);
        }

        /// <summary>
        /// Edit Pallet: add new cartons to the pallet or remove the existing cartons from the pallet 
        /// </summary>
        /// <param name="p_sPalletId"></param>
        /// <param name="p_sAddCartonIds"></param>
        /// <param name="p_sDeleteCartonIds"></param> 
        /// <param name="p_guUserId"></param>
        public void Aggregation_EditPallet(string p_sPalletId, string p_sAddCartonIds, string p_sDeleteCartonIds, System.Guid p_guUserId)
        {
            Database.ExecuteSqlCommand("EXEC Aggregation_EditPallet @p0, @p1, @p2, @p3",
                                            p_sPalletId,
                                            string.IsNullOrEmpty(p_sAddCartonIds) ? null : p_sAddCartonIds,
                                            string.IsNullOrEmpty(p_sDeleteCartonIds) ? null : p_sDeleteCartonIds,
                                            p_guUserId);
        }

        /// <summary>
        /// Edit Container: add new pallets to the container or remove the existing pallets from the container
        /// </summary>
        /// <param name="p_sContainerId"></param>
        /// <param name="p_sAddPalletIds"></param>
        /// <param name="p_sDeletePalletIds"></param> 
        /// <param name="p_guUserId"></param>
        public void Aggregation_EditContainer(string p_sContainerId, string p_sAddPalletIds, string p_sDeletePalletIds, System.Guid p_guUserId)
        {
            Database.ExecuteSqlCommand("EXEC Aggregation_EditContainer @p0, @p1, @p2, @p3",
                                            p_sContainerId,
                                            string.IsNullOrEmpty(p_sAddPalletIds) ? null : p_sAddPalletIds,
                                            string.IsNullOrEmpty(p_sDeletePalletIds) ? null : p_sDeletePalletIds,
                                            p_guUserId);
        }

        /// <summary>
        /// Aggregate pallets to the container.
        /// </summary>
        /// <param name="p_sContainerId"></param>
        /// <param name="p_sPalletIds"></param>
        /// <param name="p_guUserId"></param>
        public void Aggregation_PalletsToContainer(string p_sContainerId, string p_sPalletIds, System.Guid p_guUserId, string p_sComputerName)
        {
            Database.ExecuteSqlCommand("EXEC Aggregation_PalletsToContainer @p0, @p1, @p2, @p3", p_sContainerId, p_sPalletIds, p_guUserId, p_sComputerName);
        }

        /// <summary>
        /// Returns the number of codes with a disposition value associated with an aggregate record
        /// </summary>
        /// <param name="p_sAggregateId"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<int> GenerateSequentialCodes(int p_iLabelTypeId, long p_iStartingValue, char p_sPostfixSuffix, int p_iNumberOfCodes, Guid p_guCodeGenerationId, Guid p_guOperatorId)
        {
            System.Data.SqlClient.SqlParameter[] l_Parameters = { CreateParam("@p_iLabelTypeId",p_iLabelTypeId, SqlDbType.Int),
                                                                  CreateParam("@p_iStartingValue", p_iStartingValue, SqlDbType.BigInt),
                                                                  CreateParam("@p_sPostfixSuffix", p_sPostfixSuffix, SqlDbType.Char),
                                                                  CreateParam("@p_iNumberOfCodes", p_iNumberOfCodes, SqlDbType.Int),
                                                                  CreateParam("@p_guCodeGenerationId", p_guCodeGenerationId, SqlDbType.UniqueIdentifier),
                                                                  CreateParam("@p_guOperatorId", p_guOperatorId, SqlDbType.UniqueIdentifier)};
            Database.CommandTimeout = 0;

            return await Database.ExecuteSqlCommandAsync("EXEC Codes_GenerateSequentialCodes @p_iLabelTypeId, @p_iStartingValue, @p_iNumberOfCodes, @p_sPostfixSuffix, @p_guCodeGenerationId, @p_guOperatorId", l_Parameters);
        }

        /// <summary>
        /// Returns the number of codes with a disposition value associated with an aggregate record
        /// </summary>
        /// <param name="p_sAggregateId"></param>
        /// <returns></returns>
        public async System.Threading.Tasks.Task<int> GenerateRandomCodes(int p_iLabelTypeId, System.Guid p_guCodeGenerationId, int p_iNumCodes, Guid p_guOperatorId)
        {
            System.Data.SqlClient.SqlParameter l_ReturnValue = new System.Data.SqlClient.SqlParameter("@p_iReturnValue", SqlDbType.Int) { Direction = ParameterDirection.Output };
            System.Data.SqlClient.SqlParameter[] l_Parameters = { new System.Data.SqlClient.SqlParameter("@p_iLabelTypeId", SqlDbType.Int) { Value = @p_iLabelTypeId},
                                                                  new System.Data.SqlClient.SqlParameter("@p_guCodeGenerationId", SqlDbType.UniqueIdentifier) { Value = @p_guCodeGenerationId},
                                                                  new System.Data.SqlClient.SqlParameter("@p_iNumCodes", SqlDbType.Int) { Value = @p_iNumCodes},
                                                                  new System.Data.SqlClient.SqlParameter("@p_guOperatorId", SqlDbType.UniqueIdentifier) { Value = @p_guOperatorId},
                                                                  l_ReturnValue };
            Database.CommandTimeout = 0;
            await Database.ExecuteSqlCommandAsync("EXEC @p_iReturnValue = Codes_GenerateCodes @p_iLabelTypeId, @p_guCodeGenerationId, @p_iNumCodes, @p_guOperatorId", l_Parameters);

            return int.Parse(l_ReturnValue.Value.ToString());
        }

        public DBContext()
        {
            // Don't initialize the database
            System.Data.Entity.Database.SetInitializer<DBContext>(null);
        }

        /// <summary>
        /// Creates a sql parameter object
        /// </summary>
        /// <param name="p_sParamaterName"></param>
        /// <param name="p_Value"></param>
        /// <param name="p_DataType"></param>
        /// <returns></returns>
        public static System.Data.SqlClient.SqlParameter CreateParam(string p_sParamaterName, object p_Value, System.Data.SqlDbType p_DataType)
        {
            System.Data.SqlClient.SqlParameter l_pNewParameter = new System.Data.SqlClient.SqlParameter();
            l_pNewParameter.ParameterName = p_sParamaterName;
            if (p_Value is null)
            {
                l_pNewParameter.Value = DBNull.Value;
            }
            else
            {
                l_pNewParameter.Value = p_Value;
            }
            l_pNewParameter.SqlDbType = p_DataType;
            return l_pNewParameter;
        }
        private System.Data.SqlClient.SqlParameter CreateAggregateIdParamList(string p_sParameterName, string[] p_sAggregateIds)
        {
            System.Data.SqlClient.SqlParameter l_AggregateList;

            using (System.Data.DataTable l_dtAggregateIds = new DataTable())
            {
                l_dtAggregateIds.Columns.Add("AggregateId", typeof(string));

                foreach (string l_sAggregateId in p_sAggregateIds)
                {
                    System.Data.DataRow l_drCurrentValue = l_dtAggregateIds.NewRow();
                    l_drCurrentValue["AggregateId"] = l_sAggregateId;
                    l_dtAggregateIds.Rows.Add(l_drCurrentValue);
                }

                l_AggregateList = CreateParam(p_sParameterName, l_dtAggregateIds, SqlDbType.Structured);
                l_AggregateList.TypeName = "[dbo].[AggregateList]";
            }

            return l_AggregateList;
        }

    }
}
