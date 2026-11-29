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
using Entity = Autodesk.AutoCAD.DatabaseServices.Entity;
using DBObject = Autodesk.AutoCAD.DatabaseServices.DBObject;

// Civil 3D References
using Autodesk.Civil.DatabaseServices;
using Autodesk.Civil.Samples;

// Microsoft Excel References
using Excel = Microsoft.Office.Interop.Excel;
using System.Reflection;


[assembly: CommandClass(typeof(Autodesk.Civil.Samples.ImportExportPointSample))]

namespace Autodesk.Civil.Samples
{
    public class ImportExportPointSample : ExampleBase
    {
        private string m_workbookName = string.Empty;

        /// <summary>
        /// Exports all points in a document to an excel file.
        /// 
        /// </summary>
        [CommandMethod("C3DSAMPLES", "ExportPointsToExcel", CommandFlags.Modal)]
        public void ExportPointsToExcel()
        {
            // Get the Excel object
            Excel.Application excel = null;
            try
            {
                excel = (Excel.Application)System.Runtime.InteropServices.Marshal.BindToMoniker("Excel.Application");
            }
            catch(System.Runtime.InteropServices.COMException)
            {
                excel = new Excel.Application();
            }
            excel.Visible = true;

            // New workbook
            Excel.Workbook workbook = excel.Workbooks.Add(Missing.Value);
            Excel.Worksheet worksheet = workbook.ActiveSheet;

            // headings
            worksheet.Cells[1, 1] = "Point #";
            worksheet.Cells[1, 2] = "Northing";
            worksheet.Cells[1, 3] = "Easting";
            worksheet.Cells[1, 4] = "Elevation";
            worksheet.Cells[1, 5] = "Raw Desc";
            worksheet.Cells[1, 6] = "Full Desc";

            using (Transaction tr = startTransaction())
            {
                int row = 2;
                foreach (ObjectId pointId in _civildoc.CogoPoints)
                {
                    CogoPoint cogoPoint = pointId.GetObject(OpenMode.ForRead) as CogoPoint;
                    worksheet.Cells[row, 1] = cogoPoint.PointNumber;
                    worksheet.Cells[row, 2] = cogoPoint.Northing;
                    worksheet.Cells[row, 3] = cogoPoint.Easting;
                    worksheet.Cells[row, 4] = cogoPoint.Elevation;
                    worksheet.Cells[row, 5] = cogoPoint.RawDescription;
                    worksheet.Cells[row, 6] = cogoPoint.FullDescription;

                    row++;
                }
            }
            m_workbookName = workbook.FullName;
        }

        /// <summary>
        /// Imports points from the same excel file created by the "ExportPointsToExcel" command.
        /// </summary>
        [CommandMethod("C3DSAMPLES", "ImportPointsFromExcel", CommandFlags.Modal)]
        public void ImportPointsFromExcel()
        {
            Excel.Workbook myExcelWorkbook = null;
            try
            {
                myExcelWorkbook = System.Runtime.InteropServices.Marshal.BindToMoniker(m_workbookName) as Excel.Workbook;
            }
            catch (System.Runtime.InteropServices.COMException)
            { }

            if(myExcelWorkbook != null)
            {
                // New workbook
                Excel.Worksheet worksheet = myExcelWorkbook.Sheets[1];
                Excel.Range usedRange = worksheet.UsedRange;
                int rowCount = usedRange.Rows.Count;

                using (Transaction tr = startTransaction())
                {
                    int updatedPoints = 0;
                    for (int i = 2; i <= rowCount; i++)
                    {
                        uint pointNumber = (uint)usedRange.Cells[i, 1].Value2;
                        double northing = (double)usedRange.Cells[i, 2].Value2;
                        double easting = (double)usedRange.Cells[i, 3].Value2;
                        double elevation = (double)usedRange.Cells[i, 4].Value2;
                        string rawDescription = string.Empty; 
                        if(usedRange.Cells[i, 5].Value2 != null)
                            rawDescription = usedRange.Cells[i, 5].Value2.ToString();
                        string fullDescription = string.Empty;
                        if(usedRange.Cells[i, 6].Value2 != null)
                            fullDescription = usedRange.Cells[i, 6].Value2.ToString();

                        if (_civildoc.CogoPoints.Contains(pointNumber))
                        {
                            ObjectId pointId = _civildoc.CogoPoints.GetPointByPointNumber(pointNumber);
                            CogoPoint cogoPoint = pointId.GetObject(OpenMode.ForWrite) as CogoPoint;
                            if (cogoPoint.RawDescription != rawDescription)
                            {
                                cogoPoint.RawDescription = rawDescription;
                                updatedPoints++;
                            }
                        }
                    }

                    tr.Commit();
                    _editor.WriteMessage("Import succeeded.  Updated {0} points", updatedPoints);
                }
            }
            
        }
    }
}
