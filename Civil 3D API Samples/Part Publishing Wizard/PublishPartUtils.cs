//Copyright 2008 by Autodesk, Inc.
//
//Permission to use, copy, modify, and distribute this software in
//object code form for any purpose and without fee is hereby granted, 
//provided that the above copyright notice appears in all copies and 
//that both that copyright notice and the limited warranty and
//restricted rights notice below appear in all supporting 
//documentation.
//
//AUTODESK PROVIDES THIS PROGRAM "AS IS" AND WITH ALL FAULTS. 
//AUTODESK SPECIFICALLY DISCLAIMS ANY IMPLIED WARRANTY OF
//MERCHANTABILITY OR FITNESS FOR A PARTICULAR USE.  AUTODESK, INC. 
//DOES NOT WARRANT THAT THE OPERATION OF THE PROGRAM WILL BE
//UNINTERRUPTED OR ERROR FREE.
//
//Use, duplication, or disclosure by the U.S. Government is subject to 
//restrictions set forth in FAR 52.227-19 (Commercial Computer
//Software - Restricted Rights) and DFAR 252.227-7013(c)(1)(ii)
//(Rights in Technical Data and Computer Software), as applicable.

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using Microsoft.Win32;

// Autocad
using Autodesk.AutoCAD;
using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;

// 3rd party
using ICSharpCode.SharpZipLib.Zip;



namespace AeccPartPublishingWizard
{
    public enum EndType
    {
        eFlanged,
        ePushOn
    }

    public class PublishPartUtils
    {
        // strSourceFilesDirectory  -> directory that contains the GUID based files to be zipped
        // strFullPathTargetFile    -> fullpath name of the CONTENT file to be created.
        public void ZipIntoContentFile(string strSourceFilesDirectory, string strFullPathTargetFile)
        {
            
            try
            {
                if (File.Exists(strFullPathTargetFile))
                    File.Delete(strFullPathTargetFile);

                ZipFile zipFile = ZipFile.Create(strFullPathTargetFile);
                zipFile.BeginUpdate();

                foreach (string strFile in Directory.GetFiles(strSourceFilesDirectory))
                {
                    if (Path.GetFileNameWithoutExtension(strFile).Length == 36 && Path.GetExtension(strFile) != "CONTENT")
                        zipFile.Add(strFile, Path.GetFileName(strFile));
                }

                zipFile.CommitUpdate();
                zipFile.Close();
            }
            catch (System.Exception exc)
            {
                Editor ed = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.Editor;
                ed.WriteMessage(exc.Message);
            }
        }

        // XDATA Preparation 
        public static void AddRegAppTableRecord(string regAppName)
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            if (doc == null)
            {
                return;
            }
            Editor ed = doc.Editor;
            Database db = doc.Database;
            Transaction tr = doc.TransactionManager.StartTransaction();

            using (tr)
            {
                RegAppTable rat = (RegAppTable)tr.GetObject(db.RegAppTableId, OpenMode.ForRead, false);
                
                if (!rat.Has(regAppName))
                {
                    rat.UpgradeOpen();
                    RegAppTableRecord ratr = new RegAppTableRecord();
                    ratr.Name = regAppName;
                    rat.Add(ratr);
                    tr.AddNewlyCreatedDBObject(ratr, true);
                }
                tr.Commit();

            }
        }

        // XDATA Preparation 
        public static void AddRegAppTableRecord(string regAppName, Database db)
        {
            if (db != null)
            {
                Transaction tr = db.TransactionManager.StartTransaction();
                using (tr)
                {
                    RegAppTable rat = (RegAppTable)tr.GetObject(db.RegAppTableId, OpenMode.ForRead, false);

                    if (!rat.Has(regAppName))
                    {
                        rat.UpgradeOpen();
                        RegAppTableRecord ratr = new RegAppTableRecord();
                        ratr.Name = regAppName;
                        rat.Add(ratr);
                        tr.AddNewlyCreatedDBObject(ratr, true);
                    }
                    tr.Commit();
                }
            }
        }

        public static string CreateTempFolder(Guid guid)
        {
            //Create a temp folder under System temp folder
            guid = Guid.NewGuid();
            string tempFolder = Path.Combine(Path.GetTempPath(), guid.ToString());

            while (Directory.Exists(tempFolder) == true)
            {
                guid = Guid.NewGuid();
                tempFolder = Path.Combine(Path.GetTempPath(), guid.ToString());
            }

            DirectoryInfo tempFolderInfo = Directory.CreateDirectory(tempFolder);

            return tempFolder;
        }

        static public void ZoomToEntity(ObjectId entityObjectId)
        {
            if (!entityObjectId.IsValid)
                return;

            // Extract its extents
            Extents3d ext;
            Transaction tr = entityObjectId.Database.TransactionManager.StartTransaction();

            using (tr)
            {
                Entity ent = (Entity)tr.GetObject(entityObjectId, OpenMode.ForRead);
                ext = ent.GeometricExtents;
                tr.Commit();
            }

            Document doc = Application.DocumentManager.MdiActiveDocument;
            if (doc != null)
            {
                Editor ed = doc.Editor;
                ext.TransformBy(ed.CurrentUserCoordinateSystem.Inverse());

                ZoomWin(ed, ext.MinPoint, ext.MaxPoint);
                IsoView();
            }
        }

        // Helper functions to zoom using different techniques
        // Zoom using a view object
        private static void ZoomWin(Editor ed, Point3d min, Point3d max)
        {
            Point2d min2d = new Point2d(min.X, min.Y);
            Point2d max2d = new Point2d(max.X, max.Y);

            ViewTableRecord view = new ViewTableRecord();

            view.CenterPoint = min2d + ((max2d - min2d) / 2.0);
            view.Height = max2d.Y - min2d.Y;
            view.Width = max2d.X - min2d.X;
            ed.SetCurrentView(view);

        }

        public static void IsoView()
        {
            Document doc = Application.DocumentManager.MdiActiveDocument;
            if (doc == null)
            {
                return;
            }
            Database db = HostApplicationServices.WorkingDatabase;
            if (db.TileMode)
            {
                Transaction tran = db.TransactionManager.StartTransaction();
                ViewportTableRecord vpr = (ViewportTableRecord)tran.GetObject(db.CurrentViewportTableRecordId, OpenMode.ForWrite);
                if (vpr != null)
                {
                    Vector3d v3d = new Vector3d(1.0, -1.0, 1.0);
                    vpr.ViewDirection = v3d;
                }
                tran.Commit();
            }

            doc.Editor.UpdateTiledViewportsFromDatabase();

        }

        public static string PromptUserForUnits()
        {
            string strResult = "";
            if (Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument != null)
            {
                Editor ed = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.Editor;
                PromptKeywordOptions pko = new PromptKeywordOptions("\nSpecify the Measuring Unit ");

                pko.AllowNone = true;
                pko.Keywords.Add("Inches");
                pko.Keywords.Add("Millimeters");
                pko.Keywords.Default = "Inches";
                PromptResult pkr = ed.GetKeywords(pko);

                if (pkr.Status == PromptStatus.None ||
                    pkr.Status == PromptStatus.OK)
                {
                    if (pkr.Status == PromptStatus.None ||
                        pkr.StringResult == "Inches")
                    {
                        strResult = "in";
                    }
                    else
                    {
                        strResult = "mm";
                    }
                }
            }
            return strResult;
        }


        public static string PromptUserForPartType()
        {
            string strResult = "";

            //Specify the Part Type [Cap COupling CRoss Elbow Hydrant Plug PUmp Reducer Tee Valve Wye]:
            if (Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument != null)
            {
                Editor ed = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.Editor;
                PromptKeywordOptions pko = new PromptKeywordOptions("\nSpecify the Part Type ");

                pko.AllowNone = true;
                pko.Keywords.Add("Cap");
                pko.Keywords.Add("COupling");
                pko.Keywords.Add("CRoss");
                pko.Keywords.Add("Elbow");
                pko.Keywords.Add("Hydrant");
                pko.Keywords.Add("Plug");
                pko.Keywords.Add("PUmp");
                pko.Keywords.Add("Reducer");
                pko.Keywords.Add("Tee");
                pko.Keywords.Add("Valve");
                pko.Keywords.Add("Wye");

                pko.Keywords.Default = "Elbow";
                PromptResult pkr = ed.GetKeywords(pko);

                if (pkr.Status == PromptStatus.None ||
                    pkr.Status == PromptStatus.OK)
                {
                    strResult = pkr.StringResult;
                }
            }
            return strResult;
        }
    }


    
}
