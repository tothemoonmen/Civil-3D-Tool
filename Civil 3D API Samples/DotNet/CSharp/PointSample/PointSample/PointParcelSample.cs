// (C) Copyright 2025 Autodesk, Inc.  All rights reserved.
//
// Permission to use, copy, modify, and distribute these source code samples is
// hereby granted, provided that (i) you must clearly identify any modified 
// source code files and any resulting binary files as works developed by you,
// and not by Autodesk;  and (ii) you may distribute the resulting binary files
// of the source code samples in works that are commercially distributed 
// software applications only if:  (a) such applications require an Autodesk
// product to operate; and (b) such applications contain, subject to Autodesk's
// sole discretion, significant features and functionality in addition to the 
// source code samples so that the source code samples are not the primary
// source of value.  In any copy of the source code samples, derivative works,
// and resulting binary files, you must include the copyright notices of 
// Autodesk, Inc., the limited warranty and restricted rights notice below, and
// (if modified) the following statement: "This software contains copyrighted 
// code owned by Autodesk but has been modified and is not endorsed by Autodesk
// in its modified form".
//
// AUTODESK PROVIDES THIS SOFTWARE "AS IS" AND WITH ALL FAULTS.  AUTODESK MAKES
// NO WARRANTIES, EXPRESS OR IMPLIED, AS TO NONINFRINGEMENT OF THIRD PARTY
// RIGHTS, MERCHANTABILITY, OR FITNESS FOR ANY PARTICULAR PURPOSE. IN NO EVENT
// WILL AUTODESK BE LIABLE TO YOU FOR ANY CONSEQUENTIAL, INCIDENTAL OR SPECIAL
// DAMAGES, INCLUDING ANY LOST PROFITS OR LOST SAVINGS, EVEN IF AUTODESK HAS
// BEEN ADVISED OF THE POSSIBILITY OF SUCH DAMAGES, OR FOR ANY CLAIM BY ANY
// THIRD PARTY. AUTODESK DOES NOT WARRANT THAT THE OPERATION OF THE SOFTWARE
// WILL BE UNINTERRUPTED OR ERROR FREE.
//
// Use, duplication, or disclosure by the U.S. Government is subject to 
// restrictions set forth in FAR 52.227-19 (Commercial ComputerSoftware -
// Restricted Rights) and DFAR 252.227-7013(c)(1)(ii) (Rights in Technical Data
// and Computer Software), as applicable.
//
// You may not export the source code samples or any derivative works, 
// resulting binaries, or any related technical documentation,  in violation of
// U.S. or other applicable export control laws.
//
using System;

// AutoCAD References
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
// Civil 3D References
using Autodesk.Civil.DatabaseServices;

using Entity = Autodesk.AutoCAD.DatabaseServices.Entity;
using DBObject = Autodesk.AutoCAD.DatabaseServices.DBObject;

using Autodesk.Civil.Samples;

[assembly: CommandClass(typeof(Autodesk.Civil.Samples.PointSample))]

namespace Autodesk.Civil.Samples
{
    public class PointSample : ExampleBase
    {
        /// <summary>
        /// Prompts user to select a parcel, then adds points at all vertices along the boundary,
        /// and adds them to the "Parcel Points" point group.
        /// </summary>
        [CommandMethod("C3DSAMPLES", "AddPointsToParcel", CommandFlags.Modal)]
        public void AddPointsToParcel()
        {
            using (Transaction tr = startTransaction())
            {
                // Ask user to select a parcel
                ObjectId parcelId = promptForEntity("\nSelect a parcel:", typeof(Parcel));
                Parcel parcel = parcelId.GetObject(OpenMode.ForRead) as Parcel;
                Curve parcelBorder = parcel.BaseCurve;

                // Collect points on the component entities
                Point3dCollection pts = new Point3dCollection();

                // Collect the points for each selected entity
                CollectPointsFromParcel(tr, parcelId, ref pts);

                // Adds simple ACAD point objects:
                // AddACADPointsFromCollection(tr, pts);

                // Adds C3D COGO points, and a point group to organize them
                AddCogoPtsFromCollection(tr, pts);

                tr.Commit();
            }
        }


        /// <summary>
        /// Adds points to the vertices of the borders of all parcels in the document.
        /// </summary>
        [CommandMethod("C3DSAMPLES", "AddPointsToAllParcels", CommandFlags.Modal)]
        public void AddPointsToAllParcels()
        {
            Point3dCollection pts = new Point3dCollection();
            using (Transaction tr = startTransaction())
            {
                if (_civildoc.GetSiteIds().Count < 1)
                {
                    _editor.WriteMessage("Command requires sites and parcels.\n");
                    return;
                }
                foreach (ObjectId siteId in _civildoc.GetSiteIds())
                {
                    Site site = siteId.GetObject(OpenMode.ForRead) as Site;
                    foreach (ObjectId parcelId in site.GetParcelIds())
                        CollectPointsFromParcel(tr, parcelId, ref pts);
                }

                // Adds simple ACAD point objects:
                // AddACADPointsFromCollection(tr, pts);

                // Adds C3D COGO points, and a point group to organize them
                AddCogoPtsFromCollection(tr, pts);

                tr.Commit();
            }
        }


        /// <summary>
        /// Collects points for each vertex of the border around a Parcel, adding them
        /// to a Point3DCollection (passed by reference).
        /// </summary>
        /// <param name="tr">A database transaction object.</param>
        /// <param name="parcelId">The ObjectId of a Parcel.</param>
        /// <param name="pts">The reference to a Point3DCollection.</param>
        private void CollectPointsFromParcel(Transaction tr, ObjectId parcelId, ref Point3dCollection pts)
        {
            Parcel parcel = parcelId.GetObject(OpenMode.ForRead) as Parcel;
            Curve parcelBorder = parcel.BaseCurve;
            try
            {
                Polyline polyline = parcelBorder as Polyline;
                if (polyline != null)
                {
                    int vn = polyline.NumberOfVertices;
                    for (int i = 0; i < vn; i++)
                    {
                        // Could also get the 3D point here
                        Point3d pt = polyline.GetPoint3dAt(i);
                        if (!pts.Contains(pt)) pts.Add(pt);
                    }
                }

                // You could also do something like this, to generate a
                // set # of points around the parcel border:
                /*
                int segs = 20;

                double param = parcelBorder.EndParam - parcelBorder.StartParam;
                for (int i = 0; i < segs; i++)
                {
                    Point3d pt = parcelBorder.GetPointAtParameter(parcelBorder.StartParam + (i * param / (segs - 1)));
                    pts.Add(pt);
                }
                 * */
            }
            catch (System.Exception e) { _editor.WriteMessage(e.Message); }
        }


        /// <summary>
        /// Takes a collection of Point3d objects, and creates Civil 3D CogoPoints from
        /// them.  Also creates a point group that uses a standard query to collect the
        /// points.
        /// </summary>
        /// <param name="tr">A database transaction object.</param>
        /// <param name="pts">A collection of points to create CogoPoints from.</param>
        private void AddCogoPtsFromCollection(Transaction tr, Point3dCollection pts)
        {
            // Add a CogotPoint at each Point3d
            if (pts.Count > 0)
            {
                _civildoc.CogoPoints.Add(pts, "PARCEL_PT", true);
            }

            // Create or get the point group for these points
            ObjectId pointGroupId = ObjectId.Null;
            if (_civildoc.PointGroups.Contains("Parcel Pts"))
                pointGroupId = _civildoc.PointGroups["Parcel Pts"];
            else
                pointGroupId = _civildoc.PointGroups.Add("Parcel Pts");

            PointGroup pointGroup = pointGroupId.GetObject(OpenMode.ForWrite) as PointGroup;
            StandardPointGroupQuery standardQuery = new StandardPointGroupQuery();
            standardQuery.IncludeRawDescriptions = "PARCEL*";
            pointGroup.SetQuery(standardQuery);
            pointGroup.Update();
        }


        /// <summary>
        /// Adds AutoCAD database points to a drawing from a Point3dCollection.
        /// </summary>
        /// <param name="tr">A database transaction.</param>
        /// <param name="pts">A collection of Point3d objects.</param>
        private void AddACADPointsFromCollection(Transaction tr, Point3dCollection pts)
        {
            BlockTableRecord btr = (BlockTableRecord)tr.GetObject(_acaddoc.Database.CurrentSpaceId, OpenMode.ForWrite);
            foreach (Point3d pt in pts)
            {
                DBPoint dbp = new DBPoint(pt);
                btr.AppendEntity(dbp);
                tr.AddNewlyCreatedDBObject(dbp, true);
            }
        }


    }
}
