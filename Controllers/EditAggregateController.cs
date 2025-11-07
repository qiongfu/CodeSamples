using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;
using AshtonPotter.Data.Entities;
using Microsoft.Ajax.Utilities;
using ProLinc.DAL;
using ProLinc.Web.Helpers;
using ProLinc.Web.Models;
using Resources.My.Resources;

namespace ProLinc.Web.Controllers.APManufacturing
{
    public class EditAggregateController : BaseAggregateController
    {
        private int? m_iLabelTypeId = 0;

        // GET: EditCarton
        public EditAggregateController(ProlincContext db) : base(db)
        {
            m_iLabelTypeId = SessionHelper.GetAPMfgLabelType()?.LabelTypeID;
        }

        public ActionResult EditCarton(CoresToCartonModel p_UserInput)
        {
            CoresToCartonModel l_inputModel = p_UserInput ?? new CoresToCartonModel();

            if (!string.IsNullOrEmpty(p_UserInput?.SuccessMessage))
            {
                l_inputModel.SuccessMessage = p_UserInput.SuccessMessage;
            }
            else
                l_inputModel.SuccessMessage = string.Empty;

            ModelState.Clear();

            SetReportType(ReportType.CartonLabel);

            return View(l_inputModel);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> DeaggregateCarton(CoresToCartonModel p_UserInput)
        {
            try
            {
                using (AshtonPotter.Data.DBContext dbContext = new AshtonPotter.Data.DBContext())
                {
                    dbContext.Aggregations_Deaggregate(p_UserInput.CartonId);
                    return RedirectToAction("EditCarton", "EditAggregate");
                }
            }
            catch (Exception ex)
            {
                p_UserInput.ParseError(ex);
                return View("EditCarton",p_UserInput);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> _EditCartonDetails(CoresToCartonModel p_UserInput)
        {
            bool deleteCoreId = bool.Parse(Request["deleteCoreId"]);
            bool scanCartonId = bool.Parse(Request["scanCartonId"]);
            bool printLabelId = bool.Parse(Request["printLabelId"]);

            p_UserInput.Modified = bool.Parse(Request["dirtyFlag"]);

            // Need to clear out model state, so hidden fields can bind to most recent model values
            ModelState.Clear();

            try
            {
                using (AshtonPotter.Data.DBContext l_dbContext = new AshtonPotter.Data.DBContext())
                {
                    if (printLabelId)
                    {
                        p_UserInput.ReBuildCoresFromCoreIds(l_dbContext, p_UserInput.CartonId);

                        // Reprint Carton Label
                        await PrintCartonLabel(p_UserInput, false); // .CartonId, p_UserInput.Cores.Select(C => C.CoreId).ToArray(), p_UserInput.Cores.FirstOrDefault().PartNumber.CartonLabelReport);
                    }
                    else
                    {
                        string l_sCode = AshtonPotter.DemoBL.QRCodeHelper.ParseQRCode(p_UserInput.ScanCode);

                        if (scanCartonId)
                        {
                            // The scan code is a carton ID
                            if (l_dbContext.Aggregates.Where(x => (x.aggregate_id == l_sCode && x.AggregateStatusID == Aggregate.AggregateStatus.Carton)).Any())
                            {
                                CartonInfo cartonInfo = CartonInfo.GetCartonInfoFromCartonId(l_sCode);
                                p_UserInput.CoreIds = string.Join(",", cartonInfo.Cores.Select(c => c.Value.CoreId).ToArray());
                                p_UserInput.CartonId = l_sCode;
                                //p_UserInput.IsValidInput = true;
                            }
                            else
                            {
                                // This is not a valid carton ID
                                throw new ApplicationException(Resource.InvalidCartonId);
                            }
                            p_UserInput.ReBuildCoresFromCoreIds(l_dbContext, p_UserInput.CartonId);
                        }
                        else
                        {
                            if (!deleteCoreId)
                            {
                                if (l_dbContext.Aggregates.Where(x => (x.aggregate_id == l_sCode && x.AggregateStatusID == Aggregate.AggregateStatus.Core)).Any())
                                {
                                    List<string> originalCoreList = l_dbContext.GetAggregationSummary(p_UserInput.CartonId).Select(s => s.aggregate_id).ToList();

                                    // Aggregate is Core, skip the validation if the core is removed and added back to the carton during the Editing session
                                    // Or the user try to add a core which is already aggregated to the carton
                                    if (originalCoreList.Contains(l_sCode))
                                    {
                                        if (!string.IsNullOrEmpty(p_UserInput.CoreIds) && p_UserInput.CoreIds.Split(',').ToList().Contains(l_sCode))
                                        {
                                            throw new ApplicationException(Resource.CoreIdAlreadyScanned);
                                        }
                                    }
                                    else // Add a new core to the carton
                                    {
                                        ValidateCoreId(p_UserInput, l_sCode, l_dbContext);
                                    }

                                    p_UserInput.AddNewCoreID(l_sCode);

                                    p_UserInput.ReBuildCoresFromCoreIds(l_dbContext, p_UserInput.CartonId);

                                    int l_iTranslatedHRCode = p_UserInput.Cores.Where(C => C.Value.CoreId == l_sCode).Select(C => C.Value.TranslatedHRCode).SingleOrDefault();

                                    if (p_UserInput.MissingCores.Where(A => A.AggregateStatusId == Aggregate.AggregateStatus.Core && A.TranslatedHRCode < l_iTranslatedHRCode).Any())
                                    {
                                        p_UserInput.RemoveCoreID(l_sCode);
                                        throw new ApplicationException($"Missing roll number(s): {string.Join(",", p_UserInput.MissingCores.Where(A => A.AggregateStatusId == Aggregate.AggregateStatus.Core).Select(A => A.FirstHRCode).ToArray())}");
                                    }

                                    p_UserInput.Modified = true;
                                }
                                else
                                {
                                    // Unknown scan
                                    throw new ApplicationException(Resource.InvalidScanCode);
                                }
                            }
                            else
                            {
                                p_UserInput.ReBuildCoresFromCoreIds(l_dbContext, p_UserInput.CartonId);
                            }
                        }
                    }
                }
            }
            catch (ApplicationException ex)
            {
                using (AshtonPotter.Data.DBContext l_dbContext = new AshtonPotter.Data.DBContext())
                {
                    p_UserInput.ReBuildCoresFromCoreIds(l_dbContext, p_UserInput.CartonId);
                }
                p_UserInput.ParseError(ex);
            }
            catch (Exception ex)
            {
                p_UserInput.ParseError(ex);
            }

            return PartialView(p_UserInput);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveChangesToCarton(CoresToCartonModel p_UserInput)
        {
            try
            {
                using (AshtonPotter.Data.DBContext l_dbContext = new AshtonPotter.Data.DBContext())
                {
                    p_UserInput.ReBuildCoresFromCoreIds(l_dbContext, p_UserInput.CartonId);
                    List<string> originalCoreList = l_dbContext.GetAggregationSummary(p_UserInput.CartonId).Select(s => s.aggregate_id).ToList();
                    List<string> newCoreList = string.IsNullOrEmpty(p_UserInput.CoreIds) ? new List<string>() : p_UserInput.CoreIds.Split(',').ToList();
                    List<string> deleteCoreIds = new List<string>();
                    List<string> addCoreIds = new List<string>();
                    originalCoreList.ForEach(coreId => { if (!newCoreList.Contains(coreId)) deleteCoreIds.Add(coreId); });
                    newCoreList.ForEach(coreId => { if (!originalCoreList.Contains(coreId)) addCoreIds.Add(coreId); });
                    using (System.Data.Entity.DbContextTransaction l_trnTransaction = l_dbContext.Database.BeginTransaction())
                    {
                        try
                        {
                            l_dbContext.Aggregation_EditCarton(p_UserInput.CartonId, string.Join(",", addCoreIds.ToArray()), string.Join(",", deleteCoreIds.ToArray()), SessionHelper.GetCurrentUserId());
                            l_trnTransaction.Commit();
                        }
                        catch (Exception)
                        {
                            l_trnTransaction.Rollback();
                            throw;
                        }
                    }
                }

                p_UserInput.SuccessMessage = Resource.SavedTheCartonSuccessfully;
                p_UserInput.Modified = false;
                //p_UserInput.IsValidInput = true;
            }
            catch (Exception ex)
            {
                p_UserInput.ParseError(ex);

                ModelState.Clear();
            }

            return PartialView("_EditCartonDetails", p_UserInput);
        }

        [HttpGet]
        public ActionResult EditPallet(CartonsToPalletModel p_UserInput)
        {
            CartonsToPalletModel l_inputModel = p_UserInput ?? new CartonsToPalletModel();

            if (!string.IsNullOrEmpty(p_UserInput?.SuccessMessage))
            {
                l_inputModel.SuccessMessage = p_UserInput.SuccessMessage;
            }

            ModelState.Clear();

            SetReportType(ReportType.PalletLabel);

            return View(l_inputModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> _EditPalletDetails(CartonsToPalletModel p_UserInput)
        {
            bool deleteCartonId = bool.Parse(Request["deleteCartonId"]);
            bool scanPalletId = bool.Parse(Request["scanPalletId"]);
            bool printLabelId = bool.Parse(Request["printLabelId"]);

            p_UserInput.Modified = bool.Parse(Request["dirtyFlag"]);

            // Need to clear out model state, so hidden fields can bind to most recent model values
            ModelState.Clear();

            try
            {
                using (AshtonPotter.Data.DBContext l_dbContext = new AshtonPotter.Data.DBContext())
                {
                    if (printLabelId)
                    {
                        p_UserInput.ReBuildCartonsFromCartonIds();

                        // Reprint Carton Label
                        await PrintPalletLabel(p_UserInput.PalletId, p_UserInput.Cartons.Values.SelectMany(C => C.Cores).Select(C => C.Value.CoreId).ToArray(), 1, false);
                    }
                    else
                    {
                        string l_sCode = AshtonPotter.DemoBL.QRCodeHelper.ParseQRCode(p_UserInput.ScanCode);

                        if (scanPalletId)
                        {
                            // The scan code is a pallet ID
                            if (l_dbContext.Aggregates.Where(x => (x.aggregate_id == l_sCode && x.AggregateStatusID == Aggregate.AggregateStatus.Pallet)).Any())
                            {
                                PalletInfo palletInfo = PalletInfo.GetPalletInfoFromPalletId(l_sCode);
                                p_UserInput.Cartons = palletInfo.Cartons;
                                p_UserInput.CartonIds = string.Join(",", palletInfo.Cartons.Select(c => c.Value.CartonId).ToArray());
                                p_UserInput.PalletId = l_sCode;
                                p_UserInput.IsValidInput = true;
                            }
                            else
                            {
                                // This is not a valid pallet ID
                                throw new ApplicationException(Resource.InvalidPalletId);
                            }
                        }
                        else
                        {
                            //Rebuild the p_UserInput.Cartons collection from the p_UserInput.CartonIds string
                            p_UserInput.ReBuildCartonsFromCartonIds();

                            if (!deleteCartonId)
                            {
                                if (l_dbContext.Aggregates.Where(x => (x.aggregate_id == l_sCode && x.AggregateStatusID == Aggregate.AggregateStatus.Carton)).Any())
                                {
                                    List<string> originalCartonList = l_dbContext.GetAggregationSummary(p_UserInput.PalletId).Select(s => s.aggregate_id).ToList();

                                    // Aggregate is carton, skip the validation if the carton is removed and added back to the pallet during the Editing session
                                    // Or the user try to add a carton which is already aggregated to the pallet
                                    if (originalCartonList.Contains(l_sCode))
                                    {
                                        if (!string.IsNullOrEmpty(p_UserInput.CartonIds) && p_UserInput.CartonIds.Split(',').ToList().Contains(l_sCode))
                                        {
                                            throw new ApplicationException(Resource.CartonIdAlreadyScanned);
                                        }
                                    }
                                    else // Add a new carton to the pallet
                                        ValidateCartonId(p_UserInput, l_sCode, l_dbContext);
                                    CartonInfo l_CurrentCarton = CartonInfo.GetCartonInfoFromCartonId(l_sCode);

                                    p_UserInput.Cartons.Add(l_CurrentCarton.Cores.FirstOrDefault().Key, l_CurrentCarton);
                                    p_UserInput.CartonIds = string.Join(",", p_UserInput.Cartons.Select(c => c.Value.CartonId).ToArray());
                                    p_UserInput.Modified = true;
                                }
                                else if (l_dbContext.Aggregates.Where(x => x.aggregate_id == l_sCode).Any())
                                {
                                    // Validate Pallet Id
                                    ValidatePalletId(p_UserInput, l_sCode, l_dbContext);
                                    p_UserInput.PalletId = l_sCode;
                                }
                                else
                                {
                                    // Unknown
                                    throw new ApplicationException(Resource.InvalidScanCode);
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                p_UserInput.ParseError(ex);
            }
            finally
            {
                p_UserInput.IsValidInput = !string.IsNullOrEmpty(p_UserInput.PalletId);
            }

            return PartialView(p_UserInput);
        }



        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveChangesToPallet(CartonsToPalletModel p_UserInput)
        {
            try
            {
                using (AshtonPotter.Data.DBContext l_dbContext = new AshtonPotter.Data.DBContext())
                {
                    p_UserInput.ReBuildCartonsFromCartonIds();

                    List<string> orginalCartonList = l_dbContext.GetAggregationSummary(p_UserInput.PalletId).Select(s => s.aggregate_id).ToList();
                    List<string> newCartonList = string.IsNullOrEmpty(p_UserInput.CartonIds) ? new List<string>() : p_UserInput.CartonIds.Split(',').ToList();
                    List<string> deleteCartonIds = new List<string>();
                    List<string> addCartonIds = new List<string>();
                    orginalCartonList.ForEach(cartonId => { if (!newCartonList.Contains(cartonId)) deleteCartonIds.Add(cartonId); });
                    newCartonList.ForEach(cartonId => { if (!orginalCartonList.Contains(cartonId)) addCartonIds.Add(cartonId); });

                    using (System.Data.Entity.DbContextTransaction l_trnTransaction = l_dbContext.Database.BeginTransaction())
                    {
                        try
                        {
                            l_dbContext.Aggregation_EditPallet(p_UserInput.PalletId, string.Join(",", addCartonIds.ToArray()), string.Join(",", deleteCartonIds.ToArray()), SessionHelper.GetCurrentUserId());
                            l_trnTransaction.Commit();
                        }
                        catch (Exception)
                        {
                            l_trnTransaction.Rollback();
                            throw;
                        }
                    }
                }

                p_UserInput.SuccessMessage = Resource.SavedChangesToPalletSuccessfully;
                p_UserInput.Modified = false;
                p_UserInput.IsValidInput = !string.IsNullOrEmpty(p_UserInput.PalletId);
            }
            catch (Exception ex)
            {
                p_UserInput.ParseError(ex);

                ModelState.Clear();

                //Rebuild the p_UserInput.Cartons collection from the p_UserInput.CartonIds string
                p_UserInput.ReBuildCartonsFromCartonIds();
                p_UserInput.IsValidInput = !string.IsNullOrEmpty(p_UserInput.PalletId);
            }

            return PartialView("_EditPalletDetails", p_UserInput);
        }

        [HttpGet]
        public ActionResult EditContainer(PalletsToContainerModel p_UserInput)
        {
            PalletsToContainerModel l_inputModel = p_UserInput ?? new PalletsToContainerModel();

            if (!string.IsNullOrEmpty(p_UserInput?.SuccessMessage))
            {
                l_inputModel.SuccessMessage = p_UserInput.SuccessMessage;
            }

            ModelState.Clear();

            SetReportType(ReportType.ContainerLabel);

            return View(l_inputModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> _EditContainerDetails(PalletsToContainerModel p_UserInput)
        {
            bool deletePalletId = bool.Parse(Request["deletePalletId"]);
            bool scanContainerId = bool.Parse(Request["scanContainerId"]);
            bool printLabelId = bool.Parse(Request["printLabelId"]);

            p_UserInput.Modified = bool.Parse(Request["dirtyFlag"]);

            // Need to clear out model state, so hidden fields can bind to most recent model values
            ModelState.Clear();

            try
            {
                using (AshtonPotter.Data.DBContext l_dbContext = new AshtonPotter.Data.DBContext())
                {
                    if (printLabelId)
                    {
                        p_UserInput.ReBuildPalletsFromPalletIds();

                        // Reprint Container Label
                        await PrintContainerLabel(p_UserInput.ContainerId, p_UserInput.Pallets.SelectMany(P => P.Value.Cartons).SelectMany(C => C.Value.Cores).Select(C => C.Value.CoreId).ToArray(), false);
                    }
                    else
                    {
                        string l_sCode = AshtonPotter.DemoBL.QRCodeHelper.ParseQRCode(p_UserInput.ScanCode);

                        if (scanContainerId)
                        {
                            // The scan code is a container ID
                            if (l_dbContext.Aggregates.Where(x => (x.aggregate_id == l_sCode && x.AggregateStatusID == Aggregate.AggregateStatus.Container)).Any())
                            {
                                p_UserInput.ContainerId = l_sCode;
                                List<string> palletIDList = l_dbContext.GetAggregationSummary(l_sCode).Select(s => s.aggregate_id).ToList();
                                p_UserInput.PalletIds = string.Join(",", palletIDList.ToArray());
                                p_UserInput.ReBuildPalletsFromPalletIds();
                                p_UserInput.IsValidInput = true;
                            }
                            else
                            {
                                // This is not a valid container ID
                                throw new ApplicationException(Resource.InvalidContainerId);
                            }
                        }
                        else
                        {    //Rebuild the p_UserInput.Pallets collection from the p_UserInput.PalletIds string
                            p_UserInput.ReBuildPalletsFromPalletIds();

                            if (!deletePalletId)
                            {
                                var l_Pallet = l_dbContext.Aggregates.Where(x => (x.aggregate_id == l_sCode && x.AggregateStatusID == Aggregate.AggregateStatus.Pallet)).SingleOrDefault();

                                if (l_Pallet != null)
                                {
                                    List<string> originalPalletList = l_dbContext.GetAggregationSummary(p_UserInput.ContainerId).Select(s => s.aggregate_id).ToList();

                                    // Aggregate is pallet, skip the validation if the pallet is removed and added back to the container during the Editing session
                                    // Or the user try to add a pallet which is already aggregated to the container
                                    if (originalPalletList.Contains(l_sCode))
                                    {
                                        if (!string.IsNullOrEmpty(p_UserInput.PalletIds) && p_UserInput.PalletIds.Split(',').ToList().Contains(l_sCode))
                                        {
                                            throw new ApplicationException(Resource.PalletIdAlreadyAssigned);
                                        }
                                    }
                                    else // Add a new pallet to the container
                                        ValidatePalletId(p_UserInput, l_sCode, l_dbContext);

                                    p_UserInput.Pallets.Add(l_Pallet.HierarchyIndex, PalletInfo.GetPalletInfoFromPalletId(l_sCode));
                                    p_UserInput.PalletIds = string.Join(",", p_UserInput.Pallets.Select(p => p.Value.PalletId).ToArray());
                                    p_UserInput.Modified = true;
                                }
                                else
                                {
                                    // Unknown
                                    throw new ApplicationException(Resource.InvalidScanCode);
                                }
                            }
                            // p_UserInput.IsValidInput = !string.IsNullOrEmpty(p_UserInput.ContainerId);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                p_UserInput.ParseError(ex);
            }
            finally
            {
                p_UserInput.IsValidInput = !string.IsNullOrEmpty(p_UserInput.ContainerId);
            }

            return PartialView(p_UserInput);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SaveChangesToContainer(PalletsToContainerModel p_UserInput)
        {
            try
            {
                using (AshtonPotter.Data.DBContext l_dbContext = new AshtonPotter.Data.DBContext())
                {
                    p_UserInput.ReBuildPalletsFromPalletIds();

                    List<string> orginalPalletList = l_dbContext.GetAggregationSummary(p_UserInput.ContainerId).Select(s => s.aggregate_id).ToList();
                    List<string> newPalletList = string.IsNullOrEmpty(p_UserInput.PalletIds) ? new List<string>() : p_UserInput.PalletIds.Split(',').ToList();
                    List<string> deletePalletIds = new List<string>();
                    List<string> addPalletIds = new List<string>();
                    orginalPalletList.ForEach(palletId => { if (!newPalletList.Contains(palletId)) deletePalletIds.Add(palletId); });
                    newPalletList.ForEach(palletId => { if (!orginalPalletList.Contains(palletId)) addPalletIds.Add(palletId); });

                    using (System.Data.Entity.DbContextTransaction l_trnTransaction = l_dbContext.Database.BeginTransaction())
                    {
                        try
                        {
                            l_dbContext.Aggregation_EditContainer(p_UserInput.ContainerId, string.Join(",", addPalletIds.ToArray()), string.Join(",", deletePalletIds.ToArray()), SessionHelper.GetCurrentUserId());
                            l_trnTransaction.Commit();
                        }
                        catch (Exception)
                        {
                            l_trnTransaction.Rollback();
                            throw;
                        }
                    }
                }

                p_UserInput.SuccessMessage = Resource.SavedChangesToTheContainerSuccessfully;
                p_UserInput.Modified = false;
                //p_UserInput.ContainerId = null;
                //p_UserInput.PalletIds = null;
                //p_UserInput.Pallets.Clear();
                p_UserInput.IsValidInput = !string.IsNullOrEmpty(p_UserInput.ContainerId);
                return PartialView("_EditContainerDetails", p_UserInput);
            }
            catch (Exception ex)
            {
                p_UserInput.ParseError(ex);

                ModelState.Clear();

                p_UserInput.ReBuildPalletsFromPalletIds();
                p_UserInput.IsValidInput = !string.IsNullOrEmpty(p_UserInput.ContainerId);

                return PartialView("_EditContainerDetails", p_UserInput);
            }
        }

        [HttpGet]
        public ActionResult DeAggregateCore(CodesToCoreModel p_UserInput)
        {
            CodesToCoreModel l_inputModel = p_UserInput ?? new CodesToCoreModel();

            if (!string.IsNullOrEmpty(p_UserInput?.SuccessMessage))
            {
                l_inputModel.SuccessMessage = p_UserInput.SuccessMessage;
            }

            ModelState.Clear();

            SetReportType(ReportType.CoreLabel);

            return View(l_inputModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DeAggregateCodesFromCore(CodesToCoreModel p_UserInput)
        {
            try
            {
                using (AshtonPotter.Data.DBContext l_dbContext = new AshtonPotter.Data.DBContext())
                {
                    using (System.Data.Entity.DbContextTransaction l_trnTransaction = l_dbContext.Database.BeginTransaction())
                    {
                        try
                        {
                            l_dbContext.Core_DeaggregateCodes(p_UserInput.AggregateId, SessionHelper.GetCurrentUserId());
                            l_trnTransaction.Commit();
                        }
                        catch (Exception)
                        {
                            l_trnTransaction.Rollback();
                            throw;
                        }
                    }
                }

                p_UserInput.AggregateId = null;
                p_UserInput.CodeId = null;
                p_UserInput.NumberOfCodes = 0;
                p_UserInput.APPartNumber = null;
                p_UserInput.LabelType = null;
                p_UserInput.DefectsCount = 0;
                p_UserInput.DateProduced = null;
                p_UserInput.StartingCodeId = null;
                p_UserInput.EndingCodeId = null;
                p_UserInput.CoreAvailableForScrap = false;
                p_UserInput.SuccessMessage = Resource.DeAggregatedCodesFromCoreSuccessfully;
                return PartialView("_DeAggregateCoreDetails", p_UserInput);
            }
            catch (Exception ex)
            {
                p_UserInput.ParseError(ex);

                ModelState.Clear();

                return View("CodesToCore", p_UserInput);
            }
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<ActionResult> _DeAggregateCoreDetails(CodesToCoreModel p_UserInput)
        {
            bool printLabelId = bool.Parse(Request["printLabelId"]);

            // Need to clear out model state, so hidden fields can bind to most recent model values
            ModelState.Clear();

            try
            {
                using (AshtonPotter.Data.DBContext l_dbContext = new AshtonPotter.Data.DBContext())
                {
                    string l_sCode = AshtonPotter.DemoBL.QRCodeHelper.ParseQRCode(p_UserInput.ScanCode);

                    if (printLabelId)
                    {
                        // Reprint Carton Label
                        await PrintCoreLabel(p_UserInput.AggregateId, p_UserInput.StartingCodeId);
                    }
                    else
                    {
                        if (l_dbContext.Aggregates.Where(x => x.aggregate_id == l_sCode && x.AggregateStatusID == Aggregate.AggregateStatus.Core && x.Codes.FirstOrDefault().LabelTypeID == m_iLabelTypeId).Any())
                        {
                            // If the core is inside a carton, it is not eligible for deaggregation
                            if (!l_dbContext.Aggregations.FirstOrDefault(agn => agn.aggregate_id == l_sCode).HierarchyString.StartsWith("/1/1/"))
                            {
                                p_UserInput.IsValidInput = false;
                                throw new ApplicationException(Resource.TheCoreInsideCartonCantBeDeaggregated);
                            }

                            p_UserInput.AggregateId = l_sCode;
                            List<Code> codesAggregatedToCore = l_dbContext.Codes.Where(c => c.core_id == l_sCode).OrderBy(c => c.sequence_number).ToList();
                            p_UserInput.NumberOfCodes = codesAggregatedToCore.Count();
                            Code startingCode = p_UserInput.NumberOfCodes > 0 ? codesAggregatedToCore[0] : null;
                            p_UserInput.StartingCodeId = startingCode?.code_id;
                            p_UserInput.EndingCodeId = p_UserInput.NumberOfCodes > 0 ? codesAggregatedToCore[p_UserInput.NumberOfCodes - 1].code_id : null;
                            p_UserInput.APPartNumber = startingCode?.ap_part_number;
                            p_UserInput.LabelType = startingCode?.LabelTypeValue.ToDescription();
                            p_UserInput.DefectsCount = l_dbContext.Codes.Where(c => (c.core_id == l_sCode && c.defect_code > 0)).Count();
                            p_UserInput.DateProduced = startingCode?.produced != null ? startingCode.produced.Value.ToShortDateString() : string.Empty;
                        }
                        else
                        {
                            // Unknown
                            throw new ApplicationException(Resource.ScannedCodeIsNotACoreID);
                        }
                    }

                    p_UserInput.IsValidInput = (!string.IsNullOrEmpty(p_UserInput.StartingCodeId) && !string.IsNullOrEmpty(p_UserInput.EndingCodeId) && !string.IsNullOrEmpty(p_UserInput.AggregateId));
                }
            }
            catch (Exception ex)
            {
                p_UserInput.ParseError(ex);
            }

            return PartialView(p_UserInput);
        }

    }
}