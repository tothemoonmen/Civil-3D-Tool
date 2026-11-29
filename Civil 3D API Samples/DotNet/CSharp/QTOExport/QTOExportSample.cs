using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using Autodesk.Civil.ApplicationServices;
using Autodesk.Civil.DatabaseServices;
using System;
using System.Collections.Specialized;
using System.IO;
using DBTransMan = Autodesk.AutoCAD.DatabaseServices.TransactionManager;

namespace QTOExportSample
{
    public class QTOExport : IExtensionApplication
    {
        private Autodesk.AutoCAD.EditorInput.Editor m_editor = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.Editor;

        private CivilDocument doc = CivilApplication.ActiveDocument;
        private Database db = HostApplicationServices.WorkingDatabase;
        private DBTransMan tm;
        private Transaction ts;

        public void Initialize()
        {
        }
        public void Terminate()
        {
        }

        [CommandMethod("CurrentPayItemFilePath")]
        public void GetPayItemFilePath()
        {
            String itemFilePath = QTOUtility.PayItemFilePath;
            m_editor.WriteMessage("The pay item file path is {0}\n", itemFilePath);
            if (!File.Exists(itemFilePath))
            {
                m_editor.WriteMessage("The pay item file is missing\n");
            }
        }

        [CommandMethod("CurrentPayItemFileFormat")]
        public void GetPayItemFileFormat()
        {
            m_editor.WriteMessage(QTOUtility.PayItemFileFormat.ToString());
        }

        [CommandMethod("CurrentPayItemCategorizationPath")]
        public void GetPayItemCategorizationPath()
        {
            String itemCategoryFilePath = QTOUtility.PayItemCategorizationPath;
            m_editor.WriteMessage("The pay item category file path is {0}\n", itemCategoryFilePath);
            if (!File.Exists(itemCategoryFilePath))
            {
                m_editor.WriteMessage("The pay item category file is missing\n");
            }
        }

        [CommandMethod("ListEntityByName")]
        public void ListEntityByName()
        {
            tm = db.TransactionManager;
            ts = tm.StartTransaction();

            // User specifies the entity name
            PromptStringOptions strOpt = new PromptStringOptions("Specify entity name");
            PromptResult strRes = m_editor.GetString(strOpt);
            String entityName = strRes.StringResult;

            var ret = new ObjectIdCollection();
            {
                var bt = ts.GetObject(db.BlockTableId, OpenMode.ForRead) as BlockTable;
                var btr = ts.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForRead) as BlockTableRecord;
                foreach (var id in btr)
                {
                    var entity = ts.GetObject(id, OpenMode.ForRead) as Autodesk.Civil.DatabaseServices.Entity;
                    if(entity != null)
                    {
                        try
                        {
                            if (entity.Name != null && entity.Name == entityName)
                            {
                                entity.List();
                                break;
                            }
                        }
                        catch
                        {

                        }
                    }
                }
            }

            ts.Commit();
        }

        private ObjectId GetEntityByName(String name)
        {
            ObjectId objId = ObjectId.Null;

            var ret = new ObjectIdCollection();
            {
                var bt = ts.GetObject(db.BlockTableId, OpenMode.ForRead) as BlockTable;
                var btr = ts.GetObject(bt[BlockTableRecord.ModelSpace], OpenMode.ForRead) as BlockTableRecord;
                foreach (var id in btr)
                {
                    var entity = ts.GetObject(id, OpenMode.ForRead) as Autodesk.Civil.DatabaseServices.Entity;
                    if (entity != null)
                    {
                        try
                        {
                            if (entity.Name != null && entity.Name == name)
                            {
                                objId = id;
                                break;
                            }
                        }
                        catch
                        {

                        }
                    }
                }
            }

            return objId;
        }

        [CommandMethod("ShowEntityPayItems")]
        public void GetEntityPayItems()
        {
            tm = db.TransactionManager;
            ts = tm.StartTransaction();

            // User specifies the entity name
            PromptStringOptions strOpt = new PromptStringOptions("Specify entity name");
            PromptResult strRes = m_editor.GetString(strOpt);
            String entityName = strRes.StringResult;

            var objId = GetEntityByName(entityName);

            if (objId != ObjectId.Null)
            {
                var payItems = QTOUtility.GetPayItemIds(objId);

                m_editor.WriteMessage(String.Join(", ", payItems));
            }
            else
            {
                m_editor.WriteMessage("The entity does not exist.\n");
            }

            ts.Commit();
        }

        public StringCollection GetEntityPayItems(ObjectId objId)
        {
            StringCollection payItems = new StringCollection();

            tm = db.TransactionManager;
            ts = tm.StartTransaction();

            if (objId != ObjectId.Null)
            {
                payItems = QTOUtility.GetPayItemIds(objId);
            }
            else
            {
                m_editor.WriteMessage("The entity does not exist.\n");
            }

            ts.Commit();

            return payItems;
        }

        [CommandMethod("AddPayItemsToEntity")]
        public void AddPayItemsToEntity()
        {
            tm = db.TransactionManager;
            ts = tm.StartTransaction();

            // User specifies the entity name
            PromptStringOptions strOpt = new PromptStringOptions("Specify entity name");
            PromptResult strRes = m_editor.GetString(strOpt);
            String entityName = strRes.StringResult;

            var objId = GetEntityByName(entityName);

            if (objId != ObjectId.Null)
            {
                // User specifies the pay item IDs
                strOpt = new PromptStringOptions("Specify pay item IDs, seperated by ','");
                strRes = m_editor.GetString(strOpt);
                String payItems = strRes.StringResult;
                String[] ids = payItems.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                foreach(var id in ids)
                {
                    QTOUtility.AddPayItemId(objId, id.Trim());
                }
            }
            else
            {
                m_editor.WriteMessage("The entity does not exist.\n");
            }

            ts.Commit();
        }

        [CommandMethod("DeletePayItemsFromEntity")]
        public void DeletePayItemsFromEntity()
        {
            tm = db.TransactionManager;
            ts = tm.StartTransaction();

            // User specifies the entity name
            PromptStringOptions strOpt = new PromptStringOptions("Specify entity name");
            PromptResult strRes = m_editor.GetString(strOpt);
            String entityName = strRes.StringResult;

            var objId = GetEntityByName(entityName);

            if (objId != ObjectId.Null)
            {
                // User specifies the pay item IDs
                strOpt = new PromptStringOptions("Specify pay item IDs, seperated by ','");
                strRes = m_editor.GetString(strOpt);
                String payItems = strRes.StringResult;
                String[] ids = payItems.Split(new char[] { ',' }, StringSplitOptions.RemoveEmptyEntries);
                StringCollection sc = new StringCollection();
                foreach (var id in ids)
                {
                    sc.Add(id.Trim());
                }

                if (sc.Count > 0)
                    QTOUtility.DeletePayItemIds(objId, sc);

                m_editor.WriteMessage("The pay items have been deleted.\n");
            }
            else
            {
                m_editor.WriteMessage("The entity does not exist.\n");
            }

            ts.Commit();
        }

        [CommandMethod("DeleteAllPayItemsFromEntity")]
        public void DeleteAllPayItemsFromEntity()
        {
            tm = db.TransactionManager;
            ts = tm.StartTransaction();

            // User specifies the entity name
            PromptStringOptions strOpt = new PromptStringOptions("Specify entity name");
            PromptResult strRes = m_editor.GetString(strOpt);
            String entityName = strRes.StringResult;

            var objId = GetEntityByName(entityName);

            if (objId != ObjectId.Null)
            {
                QTOUtility.DeleteAllPayItemsIds(objId);
                m_editor.WriteMessage("The pay items have been deleted.\n");
            }
            else
            {
                m_editor.WriteMessage("The entity does not exist.\n");
            }

            ts.Commit();
        }

        [CommandMethod("ApplyNewPayItemSettings")]
        public void ApplyNewPayItemSettings()
        {
            tm = db.TransactionManager;
            ts = tm.StartTransaction();

            // User specifies the pay item file path
            PromptStringOptions strOpt = new PromptStringOptions("Specify the Pay Item File Path");
            PromptResult strRes = m_editor.GetString(strOpt);
            String payItemFilePath = strRes.StringResult;

            // User specifies the pay item category file path
            strOpt = new PromptStringOptions("Specify the Pay Item Category File Path");
            strRes = m_editor.GetString(strOpt);
            String categoryFilePath = strRes.StringResult;

            bool succeed = QTOUtility.OpenPayItemFile(PayItemFileFormat.TransXml, payItemFilePath, categoryFilePath);
            if (succeed)
            {
                m_editor.WriteMessage("The pay items settings have been updated.\n");
            }
            else
            {
                m_editor.WriteMessage("The pay items settings were not changed.\n");
            }

            ts.Commit();
        }

        [CommandMethod("ExportXMLQTO")]
        public void ExportXMLQTO()
        {
            tm = db.TransactionManager;
            ts = tm.StartTransaction();

            // User specifies the output file name
            PromptStringOptions strOpt = new PromptStringOptions("Specify the QTO Report file name");
            PromptResult strRes = m_editor.GetString(strOpt);
            String outputFileName = strRes.StringResult;

            String payItemFilePath = "";
            String[] generatedPayItemIds = { };
            QTOGenerateDetail reportDetail = new QTOGenerateDetail();
            reportDetail.ReportType = QTOReportType.SummaryReport;
            bool succeed = QTOUtility.GenerateXMLReport(reportDetail, ref payItemFilePath, ref generatedPayItemIds);
            if(succeed)
            {
                if (!File.Exists(outputFileName))
                {
                    File.Copy(payItemFilePath, outputFileName);
                }

                m_editor.WriteMessage("The QTO report was generated successfully.\n");
            }
            else
            {
                m_editor.WriteMessage("The QTO report was not generated.\n");
            }
           
            ts.Commit();
        }

        [CommandMethod("TransformXMLQTO")]
        public void TransformXMLQTO()
        {
            tm = db.TransactionManager;
            ts = tm.StartTransaction();

            // User specifies the report path
            PromptStringOptions strOpt = new PromptStringOptions("Specify the QTO Report file path");
            PromptResult strRes = m_editor.GetString(strOpt);
            String reportFilePath = strRes.StringResult;

            // User specifies the output file name
            strOpt = new PromptStringOptions("Specify the target QTO Report file name");
            strRes = m_editor.GetString(strOpt);
            String outputFileName = strRes.StringResult;

            if (File.Exists(reportFilePath))
            {
                QTOReportFormat format = QTOReportFormat.SummaryTXT;
                FileInfo fi = new FileInfo(outputFileName);
                switch(fi.Extension.ToLower())
                {
                    case ".txt":
                        format = QTOReportFormat.SummaryTXT;
                        break;
                    case ".html":
                        format = QTOReportFormat.SummaryHTML;
                        break;
                    case ".csv":
                        format = QTOReportFormat.SummaryCSV;
                        break;
                    default:
                        break;
                }
                String[] generatedPayItemIds = new String[] { };
                String outputReportPath = "";
                bool succeeded = QTOUtility.TransformXMLReport(format, reportFilePath, generatedPayItemIds, ref outputReportPath);
                if (succeeded)
                {
                    m_editor.WriteMessage("The QTO report was transformed successfully.\n");
                    if(!File.Exists(outputFileName))
                    {
                        File.Copy(outputReportPath, outputFileName);
                    }
                }
                else
                {
                    m_editor.WriteMessage("The QTO report was not transformed.\n");
                }
            }
            else
            {
                m_editor.WriteMessage("The QTO report does not exist.\n");
            }

            ts.Commit();
        }
    }
}
