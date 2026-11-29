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
using System.Reflection;
using Microsoft.Win32;
using System.Windows.Forms;

// Autocad
using Autodesk.AutoCAD;
using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.Interop;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.LayerManager;
using Autodesk.AutoCAD.GraphicsInterface;
using Autodesk.AutoCAD.GraphicsSystem;
using Autodesk.AutoCAD.Windows;
using System.Drawing;


using AeccPipeBuilder;




namespace AeccPartPublishingWizard
{

    public class PartPublishingWizard
    {
        public static string BlockConnectorName = /*NOXLATE*/"ADSK_CONNECTION_POINT";
        private ObjectId _objNewLayer;


        ///Defines a command which prompt a message on the AutoCAD command line
        [CommandMethod("PublishPartContent")]
        public void PublishPartContent()
        {
            try
            {
                // Create temporary hidden layer to hide the SLG and connection points for .PNG file creation
                // as well as hiding the 3d solid while picking the Single Line Graphic entity.

                Editor ed = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.Editor;
                Database db = HostApplicationServices.WorkingDatabase;

                // Add Map to the environment to pick up the Zip library.
                AppDomain.CurrentDomain.AssemblyResolve += PartPublishingWizard.AssemblyResolve;


                string tempLayerName = "HideConnectorsLayer";
                _objNewLayer = ObjectId.Null;
                ObjectId objOriginalLayer = ObjectId.Null;
                Transaction trLayer = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.TransactionManager.StartTransaction();
                using (trLayer)
                {
                    // Create new hidden layer

                    LayerTable lt = (LayerTable)trLayer.GetObject(db.LayerTableId, OpenMode.ForWrite);

                    if (!lt.Has(tempLayerName))
                    {
                        LayerTableRecord ltr = new LayerTableRecord();
                        ltr.Name = tempLayerName;
                        ltr.IsFrozen = true;   // HIDE
                        _objNewLayer = lt.Add(ltr);
                        trLayer.AddNewlyCreatedDBObject(ltr, true);
                    }
                    else
                    {
                        _objNewLayer = lt[tempLayerName];
                    }

                    trLayer.Commit();
                }


                #region Get User To Select a 3D Solid (part) in Current Drawing.

                // Ask the user to select a solid for publish.

                ObjectId entId = ObjectId.Null;
                PromptEntityOptions opt = new PromptEntityOptions("Select a solid for publishing" + "\n");
                opt.SetRejectMessage("\nMust be an AutoCAD 3D Solid");
                opt.AddAllowedClass(typeof(Solid3d), true);
                PromptEntityResult per = ed.GetEntity(opt);
                if (per.Status != PromptStatus.OK)
                {
                    CleanUp();
                    return;
                }

                // get the ObjectId of the selection to be published.

                entId = per.ObjectId;

                #endregion

                #region Get User To Select a Single Line Graphic (required for Pressure Pipes) as a Centerline Representation

                // FIRST - Hide Solid so the SLG entity is easier to find.
                // Before we create an image, lets hide the connection points and Centerline entity.

                Transaction trHideSolid = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.TransactionManager.StartTransaction();
                using (trHideSolid)
                {
                    Entity ent = trHideSolid.GetObject(entId, OpenMode.ForWrite) as Entity;
                    if (ent != null)
                    {
                        objOriginalLayer = ent.LayerId;
                        ent.SetLayerId(_objNewLayer, true);
                    }

                    trHideSolid.Commit();
                }


                // Have user select a Single Line Graphic

                PromptEntityOptions optSlg = new PromptEntityOptions("\n" + "Select a centerline ENTITY that represents the previously selected solid." + "\n");
                optSlg.SetRejectMessage("\nMust be an AutoCAD Entity");
                optSlg.AddAllowedClass(typeof(Entity), false);
                PromptEntityResult perSLG = ed.GetEntity(optSlg);
                if (perSLG.Status != PromptStatus.OK)
                {
                    CleanUp();
                    return;
                }


                ObjectId entSLG = perSLG.ObjectId;

                // Make Solid Visible Again
                Transaction trShowSolid = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.TransactionManager.StartTransaction();
                using (trShowSolid)
                {
                    Entity ent = trShowSolid.GetObject(entId, OpenMode.ForWrite) as Entity;
                    if (ent != null)
                    {
                        ent.SetLayerId(objOriginalLayer, true);
                    }

                    trShowSolid.Commit();
                }

                #endregion


                #region Get Units & Part Type For The Part

                string sUnits = PublishPartUtils.PromptUserForUnits();
                string strPartType = PublishPartUtils.PromptUserForPartType();

                #endregion

                // Okay we now have the part to publish.  Lets see if it has any connection points.  
                // Connection points keep HANDLE references to what entity it belongs to.
                // If we find that no connection points have HANDLE refs to the selected
                // object, we will error out and inform the user.

                #region Read in Autodesk Connection Points

                List<ConnectionPoint> connPointCollection = new List<ConnectionPoint>();
                Transaction trBlockTable = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.TransactionManager.StartTransaction();
                ObjectIdCollection blockIds = new ObjectIdCollection();
                using (trBlockTable)
                {
                    BlockTable bt = (BlockTable)trBlockTable.GetObject(db.BlockTableId, OpenMode.ForRead, false);
                    foreach (ObjectId btrId in bt)
                    {
                        // See if we have an Autodesk Connection Point
                        BlockTableRecord btrACP = (BlockTableRecord)trBlockTable.GetObject(btrId, OpenMode.ForRead, false);

                        if (btrACP.Name == PartPublishingWizard.BlockConnectorName)
                            blockIds = btrACP.GetBlockReferenceIds(true, true);
                    }

                    int iPointName = 0;
                    foreach (ObjectId id in blockIds)
                    {
                        DBObject obj = trBlockTable.GetObject(id, OpenMode.ForRead);
                        if (!(obj is BlockReference))
                        {
                            trBlockTable.Abort();
                            CleanUp();
                            return;
                        }

                        BlockReference br = obj as BlockReference;
                        if (!(br.Name.Contains(PartPublishingWizard.BlockConnectorName)))
                        {
                            trBlockTable.Abort();
                            CleanUp();
                            return;
                        }

                        // get the ObjectHandle xdata so we highlight the object it is connected 
                        ConnectionPointReferenceUtil cp = new ConnectionPointReferenceUtil(br);

                        // Only add the connector blocks that are associated with the users selected part.
                        if (cp.IsValid)
                        {
                            string strGUID = cp.Guid.ToString();

                            if (entId.Handle == cp.AttachedTo || entSLG.Handle == cp.AttachedTo)
                            {
                                Dictionary<string, string> properties = cp.GetProperties();

                                ConnectionPoint connPoint = new ConnectionPoint();
                                // Collect XDATA 
                                connPoint.Name = "S" + iPointName.ToString();
                                connPoint.Direction = cp.Direction;
                                connPoint.Location = cp.Position;
                                connPoint.OwnerPartGuid = cp.Guid;

                                // Collect properties
                                foreach (var pair in properties)
                                {
                                    connPoint.Properties.Add(new Property(pair.Key, pair.Value));
                                }

                                connPointCollection.Add(connPoint);
                                iPointName++;
                            }
                        }
                    }

                    trBlockTable.Commit();
                }

                // If we have no connectors, then notify the user that they need to add connection points.
                if (connPointCollection.Count < 1)
                {
                    ed.WriteMessage("\n" + "Neither 3D Solid nor Entity contain connection points. Please run the AutodeskConnectionPoint command to Insert at least one connection point on either." + "\r\n");
                    CleanUp();
                    return;
                }

                #endregion  // ADSK connection point reading

                // Create Unique Folder for storing created dwg, xml and png files.
                Guid guidFileName = Guid.NewGuid();
                string tempFolder = PublishPartUtils.CreateTempFolder(guidFileName);

                #region Create PNG image file of 3D Solid

                // Create PNG File of our Solid3D part
                string sTemp_png = tempFolder + "\\" + "tempfile.png";
                string centerPoint = "";
                Transaction trPng = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.TransactionManager.StartTransaction();
                using (trPng)
                {
                    Solid3d solidPart = (Solid3d)trPng.GetObject(entId, OpenMode.ForRead);
                    Extents3d extents3d = solidPart.GeometricExtents;
                    centerPoint = ((extents3d.MinPoint.X + extents3d.MaxPoint.X) / 2.0).ToString() + "," + ((extents3d.MinPoint.Y + extents3d.MaxPoint.Y) / 2.0).ToString();
                    trPng.Commit();
                }


                // Before we create an image, lets hide the connection points and Centerline entity.

                Transaction trLayerFrozen = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.TransactionManager.StartTransaction();
                using (trLayerFrozen)
                {
                    Entity ent = trLayerFrozen.GetObject(entSLG, OpenMode.ForWrite) as Entity;
                    if (ent != null)
                    {
                        objOriginalLayer = ent.LayerId;
                        ent.SetLayerId(_objNewLayer, true);
                    }

                    foreach (ObjectId obj in blockIds)
                    {
                        BlockReference br = trLayerFrozen.GetObject(obj, OpenMode.ForWrite) as BlockReference;
                        if (br != null)
                        {
                            br.SetLayerId(_objNewLayer, true);
                        }
                    }

                    trLayerFrozen.Commit();
                }

                // Cache the original visual style

                ObjectId oidOriginalStyle = ObjectId.Null;
                Transaction trVS = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.TransactionManager.StartTransaction();
                using (trVS)
                {
                    try
                    {
                        ViewportTable vt = (ViewportTable)trVS.GetObject(db.ViewportTableId, OpenMode.ForRead);
                        ViewportTableRecord vtr = (ViewportTableRecord)trVS.GetObject(vt["*Active"], OpenMode.ForWrite);
                        oidOriginalStyle = vtr.VisualStyleId;
                    }
                    catch (System.Exception exc)
                    {
                        ed.WriteMessage("Error creating Shades of Gray visual Style: " + exc.Message);
                    }

                    trVS.Commit();
                }


                Autodesk.AutoCAD.ApplicationServices.Application.SetSystemVariable("NOMUTT", 1);

                // Set the Visual Style to Shades of Gray but remember what to set it back to originally

                CommandHelper ch = new CommandHelper();
                ResultBuffer zoomArgs = new ResultBuffer();
                zoomArgs.Add(new TypedValue(5005, "_VSCURRENT"));
                zoomArgs.Add(new TypedValue(5005, "_G"));
                ch.CommandFromResBuf(zoomArgs);

                // Create Image

                PublishPart.CreatePNGFile(sTemp_png, centerPoint);

                // Turn back on command window
                Autodesk.AutoCAD.ApplicationServices.Application.SetSystemVariable("NOMUTT", 0);

                // Bring the objects back to their original unfrozen layer

                Transaction trLayerShow = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.TransactionManager.StartTransaction();
                using (trLayerShow)
                {
                    // Set original layer for centerline & connectors

                    Entity entBack = trLayerShow.GetObject(entSLG, OpenMode.ForWrite) as Entity;
                    if (entBack != null)
                    {
                        entBack.LayerId = objOriginalLayer;
                    }

                    foreach (ObjectId obj in blockIds)
                    {
                        BlockReference br = trLayerShow.GetObject(obj, OpenMode.ForWrite) as BlockReference;
                        if (br != null)
                        {
                            br.LayerId = objOriginalLayer;
                        }
                    }

                    // Delete the temporary layer we created earlier for hiding objects

                    LayerTable lt = (LayerTable)trLayerShow.GetObject(db.LayerTableId, OpenMode.ForWrite);
                    if (lt.Has(tempLayerName))
                    {
                        LayerTableRecord ltrec = (LayerTableRecord)trLayerShow.GetObject(lt[tempLayerName], OpenMode.ForRead);
                        if (ltrec != null)
                        {
                            ltrec.UpgradeOpen();
                            ltrec.Erase();
                        }
                    }

                    trLayerShow.Commit();
                }

                // Set back to the original visual style
                Transaction trVSOriginal = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.TransactionManager.StartTransaction();
                using (trVSOriginal)
                {
                    try
                    {
                        if (oidOriginalStyle.IsValid)
                        {
                            // vtr.VisualStyleId = oidOriginalStyle;  // NO LONGER SUPPORTED
                            //vtr.SceneStyleId = oidOriginalStyle;  // Will result in Error
                        }
                    }
                    catch (System.Exception exc)
                    {
                        ed.WriteMessage("Error re-assigning original visual Style: " + exc.Message);
                    }

                    trVSOriginal.Commit();
                }


                #endregion

                #region Clone Wars: Copy Solid & Entity to a new Content DWG file and change containment from model space to custom Block Record

                // BTR Name Setup - Unique ID
                Guid guidBlock = Guid.NewGuid();
                string PartSizeID = guidBlock.ToString();

                Document doc = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument;
                Database database = doc.Database;

                BlockTableRecord btr = new BlockTableRecord();
                BlockTableRecord btrSLG = new BlockTableRecord();

                btr.Name = PartSizeID;
                btrSLG.Name = PartSizeID + "_3";

                // Part Solid & SLG objects

                ObjectIdCollection oidSolidColl = new ObjectIdCollection();
                oidSolidColl.Add(entId);
                oidSolidColl.Add(entSLG);

                // Get the modelspace block ID from our active drawing

                Transaction trModelSpaceCopy = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.TransactionManager.StartTransaction();
                ObjectIdCollection collection = new ObjectIdCollection();
                using (trModelSpaceCopy)
                {
                    BlockTable blockTable = (BlockTable)trModelSpaceCopy.GetObject(db.BlockTableId, OpenMode.ForRead);
                    collection.Add(blockTable[BlockTableRecord.ModelSpace]);
                    trModelSpaceCopy.Commit();
                }


                // Copy model space from active dwg to new drawing.

                Database dbContent = new Database(true, false);
                Document sourceDoc = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument;
                Database sourceDb = sourceDoc.Database;
                IdMapping idmap = new IdMapping();
                using (DocumentLock docLock = sourceDoc.LockDocument())
                {
                    using (Transaction tran = sourceDoc.TransactionManager.StartTransaction())
                    {
                        Transaction targetDwgTrans = dbContent.TransactionManager.StartTransaction();
                        ObjectId idModelTarget;
                        using (targetDwgTrans)
                        {
                            BlockTable newBlockTable = (BlockTable)targetDwgTrans.GetObject(dbContent.BlockTableId, OpenMode.ForRead);
                            idModelTarget = newBlockTable[BlockTableRecord.ModelSpace];
                            targetDwgTrans.Commit();
                        }

                        sourceDb.WblockCloneObjects(oidSolidColl, idModelTarget, idmap, DuplicateRecordCloning.MangleName, false);
                        tran.Commit();
                    }
                }

                // Add our new BlockTableRecord container objects.

                Transaction newDwgTrans = dbContent.TransactionManager.StartTransaction();
                ObjectId btrObjectId, btrSlgObjectId;
                using (newDwgTrans)
                {
                    BlockTable newBlockTable = (BlockTable)newDwgTrans.GetObject(dbContent.BlockTableId, OpenMode.ForWrite);

                    btrObjectId = newBlockTable.Add(btr);
                    btrSlgObjectId = newBlockTable.Add(btrSLG);

                    newDwgTrans.AddNewlyCreatedDBObject(btr, true);
                    newDwgTrans.AddNewlyCreatedDBObject(btrSLG, true);
                    newDwgTrans.Commit();
                }

                // Have the solid and slg now be owned by our new BlockTableRecord container objects.

                string strDwgContent = tempFolder + @"\" + guidFileName.ToString() + ".DWG";
                Transaction BtrTrans = dbContent.TransactionManager.StartTransaction();
                using (BtrTrans)
                {
                    IdPair partKeyObject = idmap.Lookup(entId);
                    IdPair slgKeyObject = idmap.Lookup(entSLG);

                    if (partKeyObject.Value.IsValid)
                    {
                        BlockTableRecord partbtr = (BlockTableRecord)BtrTrans.GetObject(btr.ObjectId, OpenMode.ForWrite);
                        ObjectIdCollection partCol = new ObjectIdCollection();
                        partCol.Add(partKeyObject.Value);
                        partbtr.AssumeOwnershipOf(partCol);

                    }

                    if (slgKeyObject.Value.IsValid)
                    {
                        BlockTableRecord slgbtr = (BlockTableRecord)BtrTrans.GetObject(btrSLG.ObjectId, OpenMode.ForWrite);
                        ObjectIdCollection slgCol = new ObjectIdCollection();
                        slgCol.Add(slgKeyObject.Value);
                        slgbtr.AssumeOwnershipOf(slgCol);
                    }

                    BtrTrans.Commit();
                }

                #endregion

                #region Add XDATA to our Block Table Record (3D Solid Container)

                PublishPartUtils.AddRegAppTableRecord("AcPp3D", dbContent);
                ResultBuffer rb = null;

                // Create header XDATA info
                rb = new ResultBuffer(
                        new TypedValue(1001, "AcPp3D"),
                        new TypedValue(1070, 1),
                        new TypedValue(1070, 101),
                        new TypedValue(1002, "{"));

                // Add connection point data
                // Using i for PortName.

                for (int i = 0; i < connPointCollection.Count(); i++)
                {
                    Vector3d ptVector = connPointCollection[i].Direction;

                    // For XData we need to store as a 3d Point
                    Point3d pt3d = new Point3d(ptVector.X, ptVector.Y, ptVector.Z);

                    TypedValue xdataConPtName = new TypedValue(1000, "S" + (i + 1).ToString());
                    TypedValue xdataLocation = new TypedValue(1010, connPointCollection[i].Location);
                    TypedValue xdataDirection = new TypedValue(1013, pt3d);   // Make Point3d
                    TypedValue xdataEngagementLength = new TypedValue(1040, 0);

                    rb.Add(xdataConPtName);
                    rb.Add(xdataLocation);
                    rb.Add(xdataDirection);
                    rb.Add(xdataEngagementLength);
                }

                // Close off the XDATA

                rb.Add(new TypedValue(1002, "}"));

                // Save our new content DWG and close the database

                Transaction transXdata = dbContent.TransactionManager.StartTransaction();
                using (transXdata)
                {
                    BlockTableRecord btrXdata = (BlockTableRecord)transXdata.GetObject(btrObjectId, OpenMode.ForWrite);
                    btrXdata.XData = rb;
                    dbContent.SaveAs(strDwgContent, DwgVersion.Current);
                    transXdata.Commit();
                }

                dbContent.Dispose();
                rb.Dispose();

                #endregion

                #region Setup and Create XML file and .CONTENT file

                // Default properties that will be defined upon Catalog Editor Import.  
                // Just assigning some placeholders for now.

                string strTemp = "enter new value";
                PartInformation partInfo = new PartInformation();
                partInfo.BlockGuid = guidBlock;
                partInfo.PartGuid = guidFileName;
                partInfo.FamilyName = "Enter Part Family Name Here";
                partInfo.FileName = guidFileName.ToString();
                partInfo.Material = strTemp;
                partInfo.PartType = strPartType;  // Check if we can leave this blank for single import.
                partInfo.Units = sUnits;
                partInfo.Description = "";
                partInfo.PressureClass = "";
                partInfo.Standard = "";

                PartConnection[] pcs = new PartConnection[connPointCollection.Count];
                int x = 0;
                foreach (ConnectionPoint connPoint in connPointCollection)
                {
                    PartConnection pc = new PartConnection();
                    pc.direction = connPoint.Direction;
                    pc.location = connPoint.Location;

                    // Defaults
                    pc.nominalDiameter = 1;  //?
                    pc.deflection = 0;
                    pc.engagementLength = 0;
                    pc.thickness = 1; //?
                    pc.outerDiameter = 2; //?
                    pc.endType = EndType.ePushOn;

                    // These are Autodesk Connection Point properties that we fetch from the ACP XDATA.  Normally you may only see
                    // The 

                    foreach (Property prop in connPoint.Properties)
                    {
                        // Don't bother if its blank.
                        if (prop.Value.Length < 1)
                            continue;

                        //---->>>>Part Info contains Units vs the rest which are pc stored.
                        if (prop.Name == "Pipe Units")
                            partInfo.Units = prop.Value.ToString();

                        if (prop.Name == "Pipe Size")
                        {
                            pc.nominalDiameter = Convert.ToDouble(prop.Value);

                            // Ensuring the outer diameter is bigger than the nominal
                            pc.outerDiameter = pc.nominalDiameter + 1;
                        }

                        if (prop.Name == "Deflection")
                            pc.deflection = Convert.ToDouble(prop.Value);

                        // Default to push on
                        if (prop.Name == "End Type")
                            if (prop.Value == "flanged")
                                pc.endType = EndType.eFlanged;


                        /////////////THESE ARE NOT PART OF THE DEFAULT ADSK CONNECTION POINT PROPERTIES///////////////////////

                        // Not in the connection Point properties but here in case someone edits the add connection point XML
                        if (prop.Name == "Engagement Length")
                            pc.engagementLength = Convert.ToDouble(prop.Value);

                        // Not in the connection Point properties but here in case someone edits the add connection point XML
                        if (prop.Name == "Wall Thickness")
                            pc.thickness = Convert.ToDouble(prop.Value);

                        // Not in the connection Point properties but here in case someone edits the add connection point XML
                        if (prop.Name == "Outer Diameter")
                            pc.outerDiameter = Convert.ToDouble(prop.Value);
                    }

                    pcs[x] = pc;
                    x++;
                }

                PublishPart pp = new PublishPart(tempFolder);
                pp.CreateContentFile(partInfo, pcs, sTemp_png);
                CleanUp();

                #endregion


            }
            catch (System.Exception Exc)
            {
                Editor ed = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.Editor;
                ed.WriteMessage("\nError during Publish: " + Exc.Message);
            }

            finally
            {
                // Just in case the catch block is called and NOMUTT was not returned to off.
                Autodesk.AutoCAD.ApplicationServices.Application.SetSystemVariable("NOMUTT", 0);

            }
        }

        // Event handler called when resolving an assembly for the app domain fails.
        private static Assembly AssemblyResolve(object sender, ResolveEventArgs args)
        {
            // try the parent ACAD folder
            DirectoryInfo dirInfo = PartPublishingWizard.GetRelativeDirectory("..\\.."); //NOXLATE
            Assembly assembly = PartPublishingWizard.ProbeDirectory(args, dirInfo);
            if (assembly != null)
            {
                return assembly;
            }

            // also try the parallel Map folder...
            dirInfo = PartPublishingWizard.GetRelativeDirectory("..\\..\\Map"); //NOXLATE
            assembly = PartPublishingWizard.ProbeDirectory(args, dirInfo);
            if (assembly != null)
            {
                return assembly;
            }

            // and the Map\bin folder...
            dirInfo = PartPublishingWizard.GetRelativeDirectory("..\\..\\Map\\bin"); //NOXLATE
            assembly = PartPublishingWizard.ProbeDirectory(args, dirInfo);
            if (assembly != null)
            {
                return assembly;
            }

            // and the Map\bin\Fdo folder...
            dirInfo = PartPublishingWizard.GetRelativeDirectory("..\\..\\Map\\bin\\Fdo"); //NOXLATE
            assembly = PartPublishingWizard.ProbeDirectory(args, dirInfo);
            if (assembly != null)
            {
                return assembly;
            }

            // and the Map\bin\GisPlatform folder...
            dirInfo = PartPublishingWizard.GetRelativeDirectory("..\\..\\Map\\bin\\GisPlatform"); //NOXLATE
            assembly = PartPublishingWizard.ProbeDirectory(args, dirInfo);
            if (assembly != null)
            {
                return assembly;
            }

            return null;
        }

        // Probes the specified directory for the assembly.
        private static Assembly ProbeDirectory(ResolveEventArgs args, DirectoryInfo directoryInfo)
        {
            if (!Object.ReferenceEquals(null, directoryInfo))
            {
                int index = args.Name.IndexOf(',');
                if (index > 0)
                {
                    string dllName = args.Name.Substring(0, index) + ".dll";
                    string path = Path.Combine(directoryInfo.FullName, dllName);
                    if (File.Exists(path))
                    {
                        Assembly assembly = Assembly.LoadFrom(path);
                        if (!Object.ReferenceEquals(null, assembly))
                        {
                            return assembly;
                        }
                    }
                }
            }
            return null;
        }


        // Gets the full path of the specified sub-directory relative to
        // the location of the main executable.
        private static DirectoryInfo GetRelativeDirectory(string subDirectory)
        {
            Assembly assembly = typeof(PartPublishingWizard).Assembly;
            Uri assemblyFile = new Uri(assembly.Location);
            if (assemblyFile.IsFile)
            {
                DirectoryInfo directory = new FileInfo(assemblyFile.LocalPath).Directory;
                string path = Path.Combine(directory.FullName, subDirectory);
                return new DirectoryInfo(path);
            }
            return null;
        }


        public void CleanUp()
        {
            // Remove the temporary object.
            if (_objNewLayer.IsValid && !_objNewLayer.IsErased)
            {
                Transaction trRemoveLayer = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.TransactionManager.StartTransaction();
                using (trRemoveLayer)
                {
                    DBObject tempLayer = (DBObject)trRemoveLayer.GetObject(_objNewLayer, OpenMode.ForWrite);
                    if (tempLayer != null)
                    {
                        tempLayer.Erase();
                    }
                    trRemoveLayer.Commit();
                }
            }
        }
    }



}
