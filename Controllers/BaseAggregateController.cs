using System;
using System.Linq;
using System.Text;
using Microsoft.Reporting.WinForms;
using AshtonPotter.Data.Entities;
using ProLinc.DAL;
using ProLinc.Web.Helpers;
using ProLinc.Web.Models;
using Resources.My.Resources;
using System.Threading.Tasks;
using System.Collections.Generic;
using AshtonPotter.Data;
using Microsoft.AspNetCore.Mvc.ApplicationParts;

namespace ProLinc.Web.Controllers.APManufacturing
{
    public class BaseAggregateController : BaseController
    {
        private const string RPT_CORE_NAME = "InnerPackage";
        private const string RPT_CARTON_NAME = "InnerCarton";
        private const string RPT_PALLET_NAME = "OuterCarton";
        private const string RPT_CONTAINER_NAME = "Pallet";
        private int? m_iLabelTypeId = 0;

        #region Cores To Carton Aggregation

        public BaseAggregateController(ProlincContext db) : base(db)
        {
            m_iLabelTypeId = SessionHelper.GetAPMfgLabelType()?.LabelTypeID;
        }

        protected enum ReportType
        {
            CoreLabel = 1,
            CartonLabel = 2,
            PalletLabel = 3,
            ContainerLabel = 4
        }

        protected void SetReportType(ReportType reportType)
        {
            switch (reportType)
            {
                case ReportType.CoreLabel:
                    ViewBag.ReportType = RPT_CORE_NAME;
                    break;
                case ReportType.CartonLabel:
                    ViewBag.ReportType = RPT_CARTON_NAME;
                    break;
                case ReportType.PalletLabel:
                    ViewBag.ReportType = RPT_PALLET_NAME;
                    break;
                case ReportType.ContainerLabel:
                    ViewBag.ReportType = RPT_CONTAINER_NAME;
                    break;
            };
        }

        protected void ValidateCartonId(CoresToCartonModel p_UserInput, string p_sCode, AshtonPotter.Data.DBContext p_dbContext)
        {
            if (!string.IsNullOrEmpty(p_UserInput.CartonId))
            {
                throw new ApplicationException(Resource.CartonIdAlreadyScannedPleaseScanCore);
            }
            else if (p_dbContext.Aggregates.Where(x => x.aggregate_id == p_sCode && x.AggregateStatusID == Aggregate.AggregateStatus.Scrapped).Any())
            {
                throw new ApplicationException(String.Format(Resource.AlreadyScrapped, p_sCode));
            }
            else if (p_dbContext.Aggregations.Where(x => x.aggregate_id == p_sCode).Any())
            {
                throw new ApplicationException(String.Format(Resource.CartonIdCodeAlreadyAssigned, p_sCode));
            }
            else if ((p_dbContext.Aggregates.Where(x => x.aggregate_id == p_sCode).FirstOrDefault())?.AggregateStatusID != Aggregate.AggregateStatus.SentToZebra)
            {
                throw new ApplicationException(Resource.InvalidCartonId);
            }
        }
        protected void ValidateCartonId(CartonsToPalletModel p_UserInput, string p_sCode, AshtonPotter.Data.DBContext p_dbContext)
        {
            if (!string.IsNullOrEmpty(p_UserInput.CartonIds) && p_UserInput.CartonIds.Split(',').ToList().Contains(p_sCode))
            {
                throw new ApplicationException(Resource.CartonIdAlreadyScanned);
            }
            else if (!p_dbContext.Aggregations.FirstOrDefault(agn => agn.aggregate_id == p_sCode).HierarchyString.StartsWith("/1/2/"))
            {
                throw new ApplicationException(Resource.ThisIsNotAnUnshippedCarton);
            }
            else if (p_dbContext.Aggregation_GetLabelTypeId(p_sCode) != m_iLabelTypeId)
            {
                throw new ApplicationException(Resource.InvalidCartonId);
            }
        }
        protected void ValidateCoreId(CoresToCartonModel p_UserInput, string p_sCode, AshtonPotter.Data.DBContext p_dbContext)
        {

            if (!string.IsNullOrEmpty(p_UserInput.CoreIds) && p_UserInput.CoreIds.Split(',').ToList().Contains(p_sCode))
            {
                throw new ApplicationException(Resource.CoreIdAlreadyScanned);
            }
            else if (!p_dbContext.Codes.Any(C => C.core_id == p_sCode && C.LabelTypeID == m_iLabelTypeId))
            {
                throw new ApplicationException(Resource.InvalidCoreId);
            }
            else if (!p_dbContext.Aggregations.FirstOrDefault(agn => agn.aggregate_id == p_sCode).HierarchyString.StartsWith("/1/1/"))
            {
                throw new ApplicationException(Resource.ThisIsNotAnUnshippedCore);
            }
            else
            {
                int defectCount = p_dbContext.Codes.Where(c => (c.core_id == p_sCode && c.MfgStatusID == 1 && c.defect_code > 1)).ToList().Count;
                if (defectCount > 0)
                {
                    StringBuilder message = new StringBuilder();
                    message.AppendFormat(Resource.CoreIdContainsDefects, p_sCode, defectCount);
                    throw new ApplicationException(message.ToString());
                }
            }
        }

        #endregion

        #region Cartons To Pallet Aggregation
        protected void ValidatePalletId(CartonsToPalletModel p_UserInput, string p_sCode, AshtonPotter.Data.DBContext p_dbContext)
        {
            if (p_sCode != p_UserInput.PalletId)
            {
                if (!string.IsNullOrEmpty(p_UserInput.PalletId))
                {
                    throw new ApplicationException(Resource.PalletIdAlreadyScannedPleaseScanCarton);
                }
                else if (p_dbContext.Aggregations.Where(x => x.aggregate_id == p_sCode).Any())
                {
                    throw new ApplicationException(String.Format(Resource.PalletIdAlreadyAssigned, p_sCode));
                }
                else if ((p_dbContext.Aggregates.Where(x => x.aggregate_id == p_sCode).FirstOrDefault())?.AggregateStatusID != Aggregate.AggregateStatus.SentToZebra)
                {
                    throw new ApplicationException(String.Format(Resource.PalletIdIsInUse, p_sCode));
                }
            }
        }


        #endregion

        #region Pallets To Container Aggregation

        protected void ValidateContainerId(PalletsToContainerModel p_UserInput, string p_sCode, AshtonPotter.Data.DBContext p_dbContext)
        {
            if (!string.IsNullOrEmpty(p_UserInput.ContainerId))
            {
                throw new ApplicationException(Resource.ContainerIdAlreadyScannedPleaseScanPallet);
            }
            else if (p_dbContext.Aggregations.Where(x => x.aggregate_id == p_sCode).Any())
            {
                throw new ApplicationException(String.Format(Resource.ContainerIdAlreadyAssigned, p_sCode));
            }
            else if ((p_dbContext.Aggregates.Where(x => x.aggregate_id == p_sCode).FirstOrDefault())?.AggregateStatusID != Aggregate.AggregateStatus.SentToZebra)
            {
                throw new ApplicationException(String.Format(Resource.ContainerIdCodeIsInUse, p_sCode));
            }
        }

        protected void ValidatePalletId(PalletsToContainerModel p_UserInput, string p_sCode, AshtonPotter.Data.DBContext p_dbContext)
        {

            if (!string.IsNullOrEmpty(p_UserInput.PalletIds) && p_UserInput.PalletIds.Split(',').ToList().Contains(p_sCode))
            {
                throw new ApplicationException(Resource.PalletIdAlreadyScanned);
            }
            else if (!p_dbContext.Aggregations.FirstOrDefault(agn => agn.aggregate_id == p_sCode).HierarchyString.StartsWith("/1/3/"))
            {
                throw new ApplicationException(Resource.ThisIsNotAnUnshippedPallet);
            }
        }

        #endregion

        protected string GetAvailableAggregateId()
        {
            Aggregate l_UnusedAggregate;

            using (AshtonPotter.Data.DBContext l_dbProLinc = new AshtonPotter.Data.DBContext())
            {
                // Find aggregate record with status of not used
                l_UnusedAggregate = (from A in l_dbProLinc.Aggregates where A.AggregateStatusID == Aggregate.AggregateStatus.NotUsed select A).SingleOrDefault();

                if (l_UnusedAggregate == null)
                {
                    // If no available aggregates exist, create one.
                    l_UnusedAggregate = l_dbProLinc.Aggregates.Create();

                    l_UnusedAggregate.aggregate_id = GetNewRndCode();

                    l_UnusedAggregate.created = DateTime.Now;
                    l_UnusedAggregate.rowguidcol_id = Guid.NewGuid();
                    l_dbProLinc.Aggregates.Add(l_UnusedAggregate);
                }
                l_UnusedAggregate.AggregateStatusID = Aggregate.AggregateStatus.SentToZebra;

                l_dbProLinc.SaveChanges();
            }

            return l_UnusedAggregate.aggregate_id;
        }

        private string GetNewRndCode()
        {
            return Guid.NewGuid().ToString().Replace("-", "").Replace("0", "L").Replace("1", "W").Replace("8", "X").Replace("B", "T").Replace("D", "Y").Substring(0, 16).ToUpper();
        }
        protected async System.Threading.Tasks.Task PrintCoreLabel(string p_sCoreId, string p_sSampleCodeId)
        {
            System.Collections.Generic.List<Task> l_colMarkAsReprinted = new List<Task>();
            System.ComponentModel.BindingList<Models.Reports.CoreLabelModel> l_colCores = new System.ComponentModel.BindingList<Models.Reports.CoreLabelModel>();
            Models.Reports.CoreLabelModel l_CoreLabelModel = new Models.Reports.CoreLabelModel();

            using (AshtonPotter.Data.DBContext l_dbProLinc = new DBContext())
            {
                AshtonPotter.Data.Entities.Code l_SampleCode = (from C in l_dbProLinc.Codes where C.code_id == p_sSampleCodeId select C).FirstOrDefault();
                AshtonPotter.Data.Entities.PartNumber l_PartNumber = l_SampleCode.LabelTypes.PartNumbers.FirstOrDefault();

                l_CoreLabelModel.Location = l_SampleCode.LabelTypes.Location.Name;
                l_CoreLabelModel.ProductName = l_PartNumber.ProductName;
                l_CoreLabelModel.HRCode = l_SampleCode.hr_code;
                l_CoreLabelModel.SKU = l_PartNumber.SKU;
                l_CoreLabelModel.CoreId = p_sCoreId;
                l_CoreLabelModel.ShipToContactMessage = l_SampleCode.LabelTypes.Location.ShipToContactMessage;

                l_colCores.Add(l_CoreLabelModel);

                string[] l_sPrinters = PrinterHelper.GetPrintersForReport(RPT_CORE_NAME);

                string coreLabelReport = "/Reporting/Reports/ThermalTaxStampCoreLabel.rdlc";

                if (!string.IsNullOrEmpty(l_PartNumber.RollLabelReport))
                {
                    // Custom carton report
                    coreLabelReport = l_PartNumber.RollLabelReport;
                }

                foreach (string l_sCurrentPrinter in l_sPrinters)
                {
                    l_colMarkAsReprinted.Add(Task.Factory.StartNew(() =>
                    {
                        PrintReport(coreLabelReport, l_sCurrentPrinter, new ReportDataSource[1] { new ReportDataSource("rsCoreInfo", l_colCores) });
                    }));
                }
                await Task.WhenAll(l_colMarkAsReprinted);
            }
        }
        protected async System.Threading.Tasks.Task PrintCartonLabel(CoresToCartonModel p_CartonInfo, bool p_bIsNewLabel) //string p_sCartonId, string[] p_sCoreIds, string p_sCartonLabelReportName)
        {
            int l_iCartonLabelCopies = 1;
            System.Collections.Generic.List<Task> l_colLabelPrintQueue = new List<Task>();
            System.ComponentModel.BindingList<Models.Reports.CartonLabelModel> l_colCartons = new System.ComponentModel.BindingList<Models.Reports.CartonLabelModel>();
            System.ComponentModel.BindingList<Models.Reports.RollInfoModel> l_colRolls = new System.ComponentModel.BindingList<Models.Reports.RollInfoModel>();
            Models.Reports.CartonLabelModel l_CartonLabelModel = new Models.Reports.CartonLabelModel();
            string[] l_sCoreIds = p_CartonInfo.Cores.Select(C => C.Value.CoreId).ToArray();

            using (AshtonPotter.Data.DBContext l_dbProLinc = new DBContext())
            {
                System.Collections.Generic.List<AshtonPotter.Data.Entities.Code> l_Codes = (from C in l_dbProLinc.Codes where l_sCoreIds.Contains(C.core_id) && C.sequence_number == 1 select C).ToList();
                AshtonPotter.Data.Entities.Code l_SampleCode = l_Codes.OrderBy(C => CoreInfo.TranslateHRCode(C.hr_code)).FirstOrDefault();
                AshtonPotter.Data.Entities.PartNumber l_PartNumber = l_SampleCode.LabelTypes.PartNumbers.FirstOrDefault();

                l_CartonLabelModel.Location = l_SampleCode.LabelTypes.Location.Name;
                l_CartonLabelModel.ProductName = l_PartNumber.ProductName;
                l_CartonLabelModel.HRCode = l_SampleCode.hr_code;
                l_CartonLabelModel.SKU = l_PartNumber.SKU;
                l_CartonLabelModel.CartonQty = l_sCoreIds.Count() * l_PartNumber.RollCount; // l_PartNumber.RollsPerCarton.Value
                l_CartonLabelModel.CartonId = p_CartonInfo.CartonId;
                l_CartonLabelModel.ShipToContactMessage = l_SampleCode.LabelTypes.Location.ShipToContactMessage;
                l_CartonLabelModel.CartonIndex = GetCartonIndex(p_CartonInfo.CartonId, l_SampleCode.LabelTypeID, l_dbProLinc);

                // If sequenced
                l_CartonLabelModel.StartingRollNumber = GetStartingRollNumber(p_bIsNewLabel, p_CartonInfo.CartonId, Aggregate.AggregateStatus.Carton, l_Codes.FirstOrDefault().LabelTypeID, l_SampleCode.LabelTypes.FirstSequenceNumber, l_SampleCode.hr_code, l_dbProLinc);
                l_CartonLabelModel.EndingRollNumber = l_Codes.OrderByDescending(C => CoreInfo.TranslateHRCode(C.hr_code)).Select(C => C.hr_code).FirstOrDefault();

                l_colRolls.Add(new Models.Reports.RollInfoModel() { HRCode = string.Join(", ", p_CartonInfo.MissingCores.Select(C => C.FirstHRCode).ToArray()) });

                l_colCartons.Add(l_CartonLabelModel);

                string[] l_sPrinters = PrinterHelper.GetPrintersForReport(RPT_CARTON_NAME);

                if (p_CartonInfo.Cores.FirstOrDefault().Value.CartonReportCopies.HasValue)
                {
                    l_iCartonLabelCopies = p_CartonInfo.Cores.FirstOrDefault().Value.CartonReportCopies.Value;
                }

                string cartonLabelReport = "/Reporting/Reports/ThermalTaxStampCartonLabel.rdlc";

                if (!string.IsNullOrEmpty(p_CartonInfo.Cores.FirstOrDefault().Value.CartonLabelReport))
                {
                    // Custom carton report
                    cartonLabelReport = p_CartonInfo.Cores.FirstOrDefault().Value.CartonLabelReport;
                }

                foreach (string l_sCurrentPrinter in l_sPrinters)
                {
                    for (int l_iCopyIndex = 1; l_iCopyIndex <= l_iCartonLabelCopies; l_iCopyIndex++)
                    {
                        l_colLabelPrintQueue.Add(Task.Factory.StartNew(() =>
                        {
                            PrintReport(cartonLabelReport, l_sCurrentPrinter, new ReportDataSource[2] { new ReportDataSource("rsCartonInfo", l_colCartons), new ReportDataSource("rsRollDetailInfo", l_colRolls) });
                        }));
                    }
                }
                await Task.WhenAll(l_colLabelPrintQueue);
                p_CartonInfo.LabelPrinted = true;
            }
        }
        private int GetCartonIndex(string p_sCartonId, int p_iLabelTypeId, AshtonPotter.Data.DBContext p_dbProLinc)
        {
            int l_iCartonIndex;

            l_iCartonIndex = p_dbProLinc.Aggregations_CartonIndex_Get(p_sCartonId, p_iLabelTypeId);

            return l_iCartonIndex;
        }
        private int GetPalletIndex(string p_sPalletId, int p_iLabelTypeId, AshtonPotter.Data.DBContext p_dbProLinc)
        {
            int l_iPalletIndex;

            l_iPalletIndex = p_dbProLinc.Aggregations_PalletIndex_Get(p_sPalletId, p_iLabelTypeId);

            return l_iPalletIndex;
        }
        protected async Task PrintPalletLabel(string p_sPalletId, string[] p_sCoreIds, int p_iPalletReportCopies, bool p_bIsNewLabel)
        {
            System.Collections.Generic.List<Task> l_colLabelPrintQueue = new List<Task>();
            System.ComponentModel.BindingList<Models.Reports.PalletLabelModel> l_colPallets = new System.ComponentModel.BindingList<Models.Reports.PalletLabelModel>();
            System.ComponentModel.BindingList<Models.Reports.RollInfoModel> l_colRolls = new System.ComponentModel.BindingList<Models.Reports.RollInfoModel>();
            System.Collections.Generic.List<string> l_colMissingCores = new List<string>();
            Models.Reports.PalletLabelModel l_PalletLabelModel = new Models.Reports.PalletLabelModel();
            string l_sPalletLabelReport;

            using (AshtonPotter.Data.DBContext l_dbProLinc = new DBContext())
            {
                System.Collections.Generic.List<AshtonPotter.Data.Entities.Code> l_Codes = (from C in l_dbProLinc.Codes where p_sCoreIds.Contains(C.core_id) && C.sequence_number == 1 select C).ToList();
                AshtonPotter.Data.Entities.Code l_SampleCode = l_Codes.OrderBy(C => CoreInfo.TranslateHRCode(C.hr_code)).FirstOrDefault();
                AshtonPotter.Data.Entities.PartNumber l_PartNumber = l_SampleCode.LabelTypes.PartNumbers.FirstOrDefault();

                l_PalletLabelModel.Location = l_SampleCode.LabelTypes.Location.Name;
                l_PalletLabelModel.ProductName = l_PartNumber.ProductName;
                l_PalletLabelModel.HRCode = l_SampleCode.hr_code;
                l_PalletLabelModel.SKU = l_PartNumber.SKU;
                l_PalletLabelModel.PalletQty = p_sCoreIds.Length * l_PartNumber.RollCount; // ; l_SampleCode.LabelTypes.PartNumber.CartonsPerPallet.Value * l_SampleCode.LabelTypes.PartNumber.RollsPerCarton.Value * l_SampleCode.LabelTypes.PartNumber.RollCount;
                l_PalletLabelModel.PalletId = p_sPalletId;
                l_PalletLabelModel.ShipToContactMessage = l_SampleCode.LabelTypes.Location.ShipToContactMessage;
                l_PalletLabelModel.PalletIndex = GetPalletIndex(p_sPalletId, l_SampleCode.LabelTypeID, l_dbProLinc);

                l_sPalletLabelReport = "/Reporting/Reports/ThermalTaxStampPalletLabel.rdlc";

                if (!string.IsNullOrEmpty(l_PartNumber.PalletLabelReport))
                {
                    l_sPalletLabelReport = l_PartNumber.PalletLabelReport;
                }

                // If sequenced
                l_PalletLabelModel.StartingRollNumber = GetStartingRollNumber(p_bIsNewLabel, p_sPalletId, Aggregate.AggregateStatus.Pallet, l_Codes.FirstOrDefault().LabelTypeID, l_SampleCode.LabelTypes.FirstSequenceNumber, l_SampleCode.hr_code, l_dbProLinc);
                l_PalletLabelModel.EndingRollNumber = l_Codes.OrderByDescending(C => CoreInfo.TranslateHRCode(C.hr_code)).Select(C => C.hr_code).FirstOrDefault();

                // Calculate any missing HR codes
                for (int l_iHRValue = CoreInfo.TranslateHRCode(l_PalletLabelModel.StartingRollNumber); l_iHRValue <= CoreInfo.TranslateHRCode(l_PalletLabelModel.EndingRollNumber); l_iHRValue++)
                {
                    if (l_iHRValue % 10000 != 0)
                    {
                        string l_sHRCode;

                        l_sHRCode = AshtonPotter.DemoBL.QRCodeHelper.CreateHRCode(l_iHRValue, l_SampleCode.LabelTypes.SerializedCodeTypeId.Value, 5); // (l_iHRValue % 10000).ToString("0000") + ((char)(l_iHRValue / 10000));

                        if (!l_Codes.Any(C => C.hr_code == l_sHRCode))
                        {
                            l_colMissingCores.Add(l_sHRCode);
                        }
                    }
                }
                l_colRolls.Add(new Models.Reports.RollInfoModel() { HRCode = string.Join(", ", l_colMissingCores.ToArray()) });
            }
            l_colPallets.Add(l_PalletLabelModel);

            string[] l_sPrinters = PrinterHelper.GetPrintersForReport(RPT_PALLET_NAME);

            foreach (string l_sCurrentPrinter in l_sPrinters)
            {
                for (int l_iCopy = 1; l_iCopy <= p_iPalletReportCopies; l_iCopy++)
                {
                    l_colLabelPrintQueue.Add(Task.Factory.StartNew(() =>
                    {
                        PrintReport(l_sPalletLabelReport, l_sCurrentPrinter, new ReportDataSource[2] { new ReportDataSource("rsPalletInfo", l_colPallets), new ReportDataSource("rsRollDetailInfo", l_colRolls) });
                    }));
                }
            }
            await Task.WhenAll(l_colLabelPrintQueue);
        }
        protected async Task PrintContainerLabel(string p_sContainerId, string[] p_sCoreIds, bool p_bIsNewLabel)
        {
            System.Collections.Generic.List<Task> l_colLabelPrintQueue = new List<Task>();
            System.ComponentModel.BindingList<Models.Reports.ContainerLabelModel> l_colContainers = new System.ComponentModel.BindingList<Models.Reports.ContainerLabelModel>();
            System.ComponentModel.BindingList<Models.Reports.RollInfoModel> l_colRolls = new System.ComponentModel.BindingList<Models.Reports.RollInfoModel>();
            System.Collections.Generic.List<string> l_colMissingCores = new List<string>();
            Models.Reports.ContainerLabelModel l_ContainerLabelModel = new Models.Reports.ContainerLabelModel();
            string l_sContainerLabelReport;

            using (AshtonPotter.Data.DBContext l_dbProLinc = new DBContext())
            {
                System.Collections.Generic.List<AshtonPotter.Data.Entities.Code> l_Codes = (from C in l_dbProLinc.Codes where p_sCoreIds.Contains(C.core_id) && C.sequence_number == 1 select C).ToList();
                AshtonPotter.Data.Entities.Code l_SampleCode = l_Codes.OrderBy(C => CoreInfo.TranslateHRCode(C.hr_code)).FirstOrDefault();
                AshtonPotter.Data.Entities.PartNumber l_PartNumber = l_SampleCode.LabelTypes.PartNumbers.FirstOrDefault();

                l_ContainerLabelModel.Location = l_SampleCode.LabelTypes.Location.Name;
                l_ContainerLabelModel.ProductName = l_PartNumber.ProductName;
                l_ContainerLabelModel.HRCode = l_SampleCode.hr_code;
                l_ContainerLabelModel.SKU = l_PartNumber.SKU;
                l_ContainerLabelModel.ContainerQty = p_sCoreIds.Length * l_PartNumber.RollCount; // ; l_SampleCode.LabelTypes.PartNumber.CartonsPerPallet.Value * l_SampleCode.LabelTypes.PartNumber.RollsPerCarton.Value * l_SampleCode.LabelTypes.PartNumber.RollCount;
                l_ContainerLabelModel.ContainerId = p_sContainerId;
                l_ContainerLabelModel.ShipToContactMessage = l_SampleCode.LabelTypes.Location.ShipToContactMessage;

                l_sContainerLabelReport = l_PartNumber.ContainerLabelReport;

                // If sequenced
                l_ContainerLabelModel.StartingRollNumber = GetStartingRollNumber(p_bIsNewLabel, p_sContainerId, Aggregate.AggregateStatus.Container, l_Codes.FirstOrDefault().LabelTypeID, l_SampleCode.LabelTypes.FirstSequenceNumber, l_SampleCode.hr_code, l_dbProLinc);
                l_ContainerLabelModel.EndingRollNumber = l_Codes.OrderByDescending(C => CoreInfo.TranslateHRCode(C.hr_code)).Select(C => C.hr_code).FirstOrDefault();

                // Calculate any missing HR codes
                for (int l_iHRValue = CoreInfo.TranslateHRCode(l_ContainerLabelModel.StartingRollNumber); l_iHRValue <= CoreInfo.TranslateHRCode(l_ContainerLabelModel.EndingRollNumber); l_iHRValue++)
                {
                    if (l_iHRValue % 10000 != 0)
                    {
                        string l_sHRCode;

                        l_sHRCode = AshtonPotter.DemoBL.QRCodeHelper.CreateHRCode(l_iHRValue, l_SampleCode.LabelTypes.SerializedCodeTypeId.Value, 5); // (l_iHRValue % 10000).ToString("0000") + ((char)(l_iHRValue / 10000));

                        if (!l_Codes.Any(C => C.hr_code == l_sHRCode))
                        {
                            l_colMissingCores.Add(l_sHRCode);
                        }
                    }
                }
                l_colRolls.Add(new Models.Reports.RollInfoModel() { HRCode = string.Join(", ", l_colMissingCores.ToArray()) });
            }
            l_colContainers.Add(l_ContainerLabelModel);

            string[] l_sPrinters = PrinterHelper.GetPrintersForReport(RPT_CONTAINER_NAME);

            foreach (string l_sCurrentPrinter in l_sPrinters)
            {
                l_colLabelPrintQueue.Add(Task.Factory.StartNew(() =>
                {
                    PrintReport(l_sContainerLabelReport, l_sCurrentPrinter, new ReportDataSource[2] { new ReportDataSource("rsContainerInfo", l_colContainers), new ReportDataSource("rsRollDetailInfo", l_colRolls) });
                }));
            }
            await Task.WhenAll(l_colLabelPrintQueue);
        }
        private string GetStartingRollNumber(bool p_bIsNewLabel, string p_sAggregateId, Aggregate.AggregateStatus p_AggregateType, int p_iLabelTypeId, string p_sDefaultStartingSequenceNumber, string p_sFirstHRCode, AshtonPotter.Data.DBContext p_dbProLinc)
        {
            string l_sStartingRollNumber;

            if (p_bIsNewLabel)
            {
                l_sStartingRollNumber = p_dbProLinc.Aggregation_LastHighHRCode(p_AggregateType, p_iLabelTypeId);

                if (CoreInfo.TranslateHRCode(l_sStartingRollNumber) > CoreInfo.TranslateHRCode(p_sFirstHRCode))
                {
                    // Starting roll is past current aggregate id, we are re-aggregating older cores
                    l_sStartingRollNumber = AshtonPotter.DemoBL.QRCodeHelper.CreateHRCode(CoreInfo.TranslateHRCode(p_sFirstHRCode) - 1, SessionHelper.GetAPMfgLabelType().SerializedCodeTypeId.Value, 5);
                }
            }
            else
            {
                l_sStartingRollNumber = p_dbProLinc.Aggregation_PreviousHighHRCode(p_sAggregateId);
            }

            if (string.IsNullOrEmpty(l_sStartingRollNumber))
            {
                // If there isn't a previous aggregation, find starting sequence number for the label type
                l_sStartingRollNumber = p_sDefaultStartingSequenceNumber;
            }
            else
            {
                // Add one to the previous aggregate id
                l_sStartingRollNumber = AshtonPotter.DemoBL.QRCodeHelper.CreateHRCode(CoreInfo.TranslateHRCode(l_sStartingRollNumber) + 1, SessionHelper.GetAPMfgLabelType().SerializedCodeTypeId.Value, 5);
            }
            return l_sStartingRollNumber;
        }

        private void PrintReport(string p_sReportName, string p_sPrinterName, ReportDataSource[] p_DataSources)
        {
            if (p_sReportName.StartsWith("http", StringComparison.CurrentCultureIgnoreCase))
            {
                // SSRS Server side report
                throw new ArgumentOutOfRangeException("SSRS Reports are not handled yet");
            }
            else
            {
                // Local report
                LocalReport l_rptLocalReport = new LocalReport
                {
                    EnableExternalImages = true
                };

                l_rptLocalReport.DataSources.Clear();
                foreach (ReportDataSource l_CurrentDataSource in p_DataSources)
                {
                    l_rptLocalReport.DataSources.Add(l_CurrentDataSource);
                }
                l_rptLocalReport.ReportPath = Server.MapPath(p_sReportName);

                if (l_rptLocalReport.GetParameters().Any(P => P.Name == "QRCodeURL"))
                {
                    // If QR Code URL parameter exists, set the value to the fully qualified URL of the Index action of the QRToImage controller
                    l_rptLocalReport.SetParameters(new ReportParameter("QRCodeURL", Url.Action("Index", "QRToImage", routeValues: null, protocol: Request.Url.Scheme)));
                }

                using (SSRSPrinter.ReportPrinter l_rptReportPrinter = new SSRSPrinter.ReportPrinter())
                {
                    l_rptReportPrinter.Export(l_rptLocalReport, p_sPrinterName);
                }
            }
        }
    }
}