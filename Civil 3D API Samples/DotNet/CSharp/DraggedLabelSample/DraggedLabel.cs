// (C) Copyright 2002-2025 by Autodesk, Inc.
//
// Permission to use, copy, modify, and distribute this software in
// object code form for any purpose and without fee is hereby granted, 
// provided that the above copyright notice appears in all copies and 
// that both that copyright notice and the limited warranty and
// restricted rights notice below appear in all supporting 
// documentation.
//
// AUTODESK PROVIDES THIS PROGRAM "AS IS" AND WITH ALL FAULTS. 
// AUTODESK SPECIFICALLY DISCLAIMS ANY IMPLIED WARRANTY OF
// MERCHANTABILITY OR FITNESS FOR A PARTICULAR USE.  AUTODESK, INC. 
// DOES NOT WARRANT THAT THE OPERATION OF THE PROGRAM WILL BE
// UNINTERRUPTED OR ERROR FREE.
//
// Use, duplication, or disclosure by the U.S. Government is subject to 
// restrictions set forth in FAR 52.227-19 (Commercial Computer
// Software - Restricted Rights) and DFAR 252.227-7013(c)(1)(ii)
// (Rights in Technical Data and Computer Software), as applicable.
//


using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.Geometry;

using Autodesk.Civil.ApplicationServices;
using Autodesk.Civil.DatabaseServices;
using Autodesk.Civil.DatabaseServices.Styles;

[assembly: Autodesk.AutoCAD.Runtime.ExtensionApplication(typeof(Autodesk.Aecc.CivilNetSamples.DraggedlabelApp))]
[assembly: CommandClass(typeof(Autodesk.Aecc.CivilNetSamples.DraggedlabelApp))]

namespace Autodesk.Aecc.CivilNetSamples;

public class DraggedlabelApp : IExtensionApplication
{
    public void Initialize()
    {
    }

    public void Terminate()
    {
    }

    /// <summary>
    /// This sample can add a label to an alignment in dragged state.
    /// It prompts the user to select the alignment entity and point.
    /// <remarks>
    /// This command only applies to Alignment Entity types which are Arc, Line and Spiral
    /// </remarks>
    /// </summary>
    [CommandMethod("AddDraggedLabels", CommandFlags.Modal)]
    public void AddDraggedStateLabel()
    {
        EditorWrite("API Sample: Add a new Alignment Single Label in Dragged state.\nOnly supports alignment entity types of line, curve, and spiral.");

        SelectionSet SelectedObject =
            PromptForLabelledObject("\nAPI Sample: Specify the alignment entity to label: ");

        if (null == SelectedObject)
        {
            EditorWrite("\nAPI Sample: No object selected.\n");
            return;
        }


        Point3d draggedPosition = PromptForAPoint("\nAPI Sample: Specify a point to drag label to: ");
        EditorWrite($"\n<{draggedPosition.X},{draggedPosition.Y},{draggedPosition.Z}>");


        CivilDocument civilActiveDoc = CivilApplication.ActiveDocument;
        Database workingDatabase = HostApplicationServices.WorkingDatabase;
        Autodesk.AutoCAD.DatabaseServices.TransactionManager dbTransMan = workingDatabase.TransactionManager;
        Transaction dbTransaction = null;

        try
        {
            dbTransaction = dbTransMan.StartTransaction();

            ObjectId[] objectIds = SelectedObject.GetObjectIds();
            PickPointSelectedObject pickPointAtEntity = SelectedObject[0] as PickPointSelectedObject;

            Alignment selectedAlignment = dbTransaction.GetObject(objectIds[0], OpenMode.ForWrite) as Alignment;
            if (null == selectedAlignment)
            {
                EditorWrite("\nAPI Sample: An alignment entity should be selected.\n");
                return;
            }

            double station = 0.0;
            double offset = 0.0;

            selectedAlignment.StationOffset(pickPointAtEntity.PickPoint.PointOnLine.X,
                pickPointAtEntity.PickPoint.PointOnLine.Y, ref station, ref offset);

            AlignmentEntity entity = selectedAlignment.Entities.EntityAtStation(station);
            if (null == entity)
            {
                EditorWrite("\nAPI Sample: An alignment entity should be selected.\n");
                return;
            }

            FeatureLabel draggedLable = null;

            AlignmentEntityType type = entity.EntityType;
            switch (type)
            {
                case AlignmentEntityType.Arc:

                    //create Curve Label style
                    ObjectId curveLabelStyleId = ObjectId.Null;
                    try
                    {
                        curveLabelStyleId = civilActiveDoc.Styles.LabelStyles.AlignmentLabelStyles.CurveLabelStyles["Standard"];
                    }
                    catch
                    {
                        curveLabelStyleId =
                        civilActiveDoc.Styles.LabelStyles.AlignmentLabelStyles.CurveLabelStyles.Add("Standard");
                    }

                    //create Arc Lable
                    AlignmentArc entityArc = entity as AlignmentArc;
                    ObjectId curveLabelId = AlignmentCurveLabel.Create(entityArc, curveLabelStyleId);
                    draggedLable = dbTransaction.GetObject(curveLabelId, OpenMode.ForWrite) as FeatureLabel;

                    break;
                case AlignmentEntityType.Line:

                    //create Line Label style
                    ObjectId lineLabelStyleId = ObjectId.Null;
                    try
                    {
                        lineLabelStyleId = civilActiveDoc.Styles.LabelStyles.AlignmentLabelStyles.LineLabelStyles["Standard"];
                    }
                    catch
                    {
                        lineLabelStyleId = civilActiveDoc.Styles.LabelStyles.AlignmentLabelStyles.LineLabelStyles.Add("Standard");
                    }

                    //create Line Lable
                    AlignmentLine entityLine = entity as AlignmentLine;
                    ObjectId lineLabelId = AlignmentTangentLabel.Create(entityLine, lineLabelStyleId);
                    draggedLable = dbTransaction.GetObject(lineLabelId, OpenMode.ForWrite) as FeatureLabel;

                    break;
                case AlignmentEntityType.Spiral:

                    //create Spiral Label style
                    ObjectId sprialLabelStyleId = ObjectId.Null;
                    try
                    {
                        sprialLabelStyleId = civilActiveDoc.Styles.LabelStyles.AlignmentLabelStyles.SpiralLabelStyles["Standard"];
                    }
                    catch
                    {
                        sprialLabelStyleId = civilActiveDoc.Styles.LabelStyles.AlignmentLabelStyles.SpiralLabelStyles.Add("Standard");
                    }

                    //create Spiral Label
                    AlignmentSpiral entitySpiral = entity as AlignmentSpiral;
                    ObjectId spiralLabelId = AlignmentSpiralLabel.Create(entitySpiral, sprialLabelStyleId);
                    draggedLable = dbTransaction.GetObject(spiralLabelId, OpenMode.ForWrite) as FeatureLabel;

                    break;
                default:
                    EditorWrite($"\nAPI Sample: The alignment entity type: {type} is not supported.\n");
                    EditorWrite("\nAPI Sample: This command only applies to alignment entity types: line, curve, and spiral.\n");
                    dbTransaction.Abort();
                    return;
            }

            //change the draggedOffset of label
            Vector3d draggedOffset = new Vector3d(draggedPosition.X - draggedLable.AnchorInfo.Location.X,
                draggedPosition.Y - draggedLable.AnchorInfo.Location.Y,
                draggedPosition.Z - draggedLable.AnchorInfo.Location.Z);

            if (0.0 == draggedOffset.X && 0.0 == draggedOffset.Y && 0.0 == draggedOffset.Z)
            {
                EditorWrite("\nAPI Sample: Dragged offset is 0.\n");
            }


            draggedLable.DraggedOffset = draggedOffset;

            dbTransaction.Commit();
            EditorWrite("\nAPI Sample: Success, we've added a new label in dragged state!");

        }
        catch (System.Exception e)
        {
            dbTransaction.Abort();
            EditorWrite("\nAPI Sample: ");
            EditorWrite(e.Message);
            EditorWrite("\n");
        }
    }

    #region Utilities

    private SelectionSet PromptForLabelledObject(string message)
    {
        SelectionSet selection = null;

        PromptSelectionOptions selectionOptions = new PromptSelectionOptions();
        selectionOptions.AllowDuplicates = false;
        selectionOptions.MessageForAdding = message;
        selectionOptions.SingleOnly = true;

        Editor ed = Application.DocumentManager.MdiActiveDocument.Editor;
        PromptSelectionResult result = ed.GetSelection(selectionOptions);
        if (result.Status == PromptStatus.OK)
        {
            selection = result.Value;
        }

        return selection;
    }

    private Point3d PromptForAPoint(string message)
    {
        PromptPointOptions pointOptions = new PromptPointOptions(message);
        pointOptions.LimitsChecked = true;
        pointOptions.AllowNone = false;

        Editor ed = Application.DocumentManager.MdiActiveDocument.Editor;
        PromptPointResult result = ed.GetPoint(pointOptions);

        if (result.Status == PromptStatus.OK)
        {
            return result.Value;
        }
        else
        {
            return PromptForAPoint(message);
        }
    }

    private static void EditorWrite(string message)
    {
        Document doc = Application.DocumentManager.MdiActiveDocument;
        Editor ed = doc.Editor;
        ed.WriteMessage(message);
    }

    #endregion
}
