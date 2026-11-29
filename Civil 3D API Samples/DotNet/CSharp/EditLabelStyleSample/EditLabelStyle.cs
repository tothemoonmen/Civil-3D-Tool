// Copyright {2025} by Autodesk, Inc.
//
// Permission to use, copy, modify, and distribute this software for
// any purpose and without fee is hereby granted, provided that the
// above copyright notice appears in all copies and  that both that
// copyright notice and the limited warranty and  restricted rights
// notice below appear in all supporting  documentation.
//
// AUTODESK PROVIDES THIS PROGRAM "AS IS" AND WITH ALL FAULTS.
// AUTODESK SPECIFICALLY DISCLAIMS ANY IMPLIED WARRANTY OF
// MERCHANTABILITY OR FITNESS FOR A PARTICULAR USE. AUTODESK, INC.
// DOES NOT WARRANT THAT THE OPERATION OF THE PROGRAM WILL BE
// UNINTERRUPTED OR ERROR FREE.
//
// Use, duplication, or disclosure by the U.S. Government is subject to
// restrictions set forth in FAR 52.227-19 (Commercial Computer
// Software - Restricted Rights) and DFAR 252.227-7013(c)(1)(ii)
// (Rights in Technical Data and Computer Software), as applicable.
//
//


using System;
using System.Collections.Generic;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.Civil;
using Autodesk.Civil.ApplicationServices;
using Autodesk.Civil.DatabaseServices;
using Autodesk.Civil.DatabaseServices.Styles;


[assembly: Autodesk.AutoCAD.Runtime.ExtensionApplication(typeof(EditLabelStyleSample.EditLabelStyleSample))]
[assembly: Autodesk.AutoCAD.Runtime.CommandClass(typeof(EditLabelStyleSample.EditLabelStyleSample))]

namespace EditLabelStyleSample;

public class EditLabelStyleSample : IExtensionApplication
{

    #region Global objects used throughout the application
    private DocumentCollection m_docCol = null;
    private CivilDocument m_doc = null;
    private Transaction m_trans = null;
    private Database m_Database = null;
    private Editor m_Editor = null;
    private string m_StyleName = null;
    private ObjectId m_StyleId = ObjectId.Null;
    #endregion


    #region IExtensionApplication Members

    /// <summary>
    /// Implement Initialize of interface IExtensionApplication
    /// </summary>
    public void Initialize()
    {
    }

    /// <summary>
    /// Implement Terminate of interface IExtensionApplication
    /// </summary>
    public void Terminate()
    {
    }

    #endregion


    /// <summary>
    /// Command method to batch edit a label style.
    /// This command prompts the user to select a source label or label group,
    /// then prompts to select destination label(s), to which it applies the 
    /// style from the sourece label.
    /// </summary>
    [CommandMethod("EditLabelStyle")]
    public void CommandEditLabelStyle()
    {
        // Set up the Civil 3D Land ActiveDocument, Database and Editor
        GetCivilObject();

        try
        {
            DocumentLock loc = m_docCol.MdiActiveDocument.LockDocument();
            using (m_trans = m_Database.TransactionManager.StartTransaction())
            {
                // Select one single alignment label or alignment group label 
                ObjectId LabelId = ObjectId.Null;
                ObjectIdCollection LabelIds = SelectLabel();

                if ((LabelIds != null) && (LabelIds.Count == 1))
                {
                    LabelId = LabelIds[0];
                }
                else
                {
                    throw new System.Exception("\nAPI Sample: Select one source alignment label failed\n");
                }

                // Figure out the label type and get the label style of the selected label
                RXClass labeltype = GetSourceLabelStyle(LabelId);
                if (labeltype == null)
                {
                    throw new System.Exception("\nAPI Sample: Get source alignment label failed\n");
                }

                m_Editor.WriteMessage($"\nAPI Sample: You have select a {labeltype.Name} typeof Alignment label\n");
                m_Editor.WriteMessage($"\nAPI Sample: Selected style name is : {m_StyleName}\n");
                m_Editor.WriteMessage("\n\n");

                if (m_StyleId == ObjectId.Null)
                {
                    throw new System.Exception("\nAPI Sample: Get source label style failed\n");
                }

                // Select batch of destination alignment labels which have the same label type as source label
                ObjectIdCollection desLabelIds = SelectedDestinationLabel(labeltype);

                // Copy the source label style to destination alignment labels
                CopyLabelStyle(desLabelIds);

                m_trans.Commit();

                m_Editor.WriteMessage("\nAPI Sample: Destination Labels' style has been changed to source label's, sample finished \n");
            }
        }
        catch (System.Exception ex)
        {
            m_Editor.WriteMessage($"\nAPI Sample: Error: {ex.Message}\n");
        }
    }


    /// <summary>
    /// Initialize variables
    /// </summary>
    private void GetCivilObject()
    {
        m_docCol = Application.DocumentManager;
        m_Database = m_docCol.MdiActiveDocument.Database;
        m_Editor = m_docCol.MdiActiveDocument.Editor;
        m_doc = Autodesk.Civil.ApplicationServices.CivilApplication.ActiveDocument;
    }


    /// <summary>
    /// Prompt the user to select one single alignment label or alignment group label as source label
    /// </summary>
    /// <returns>Selected label objects' ID </returns>
    private ObjectIdCollection SelectLabel()
    {
        PromptSelectionOptions prSelOption = new PromptSelectionOptions();
        prSelOption.AllowDuplicates = false;
        prSelOption.SingleOnly = true;

        m_Editor.WriteMessage("\nAPI Sample: Select one single alignment label or alignment group label\n");

        string LabelTypeStr = string.Empty;
        List<Type> labelTypes = new List<Type>();
        labelTypes.Add(typeof(AlignmentStationLabelGroup));
        labelTypes.Add(typeof(AlignmentMinorStationLabelGroup));
        labelTypes.Add(typeof(AlignmentStationEquationLabelGroup));
        labelTypes.Add(typeof(AlignmentGeometryPointLabelGroup));
        labelTypes.Add(typeof(AlignmentVerticalGeometryPointLabelGroup));
        labelTypes.Add(typeof(AlignmentDesignSpeedLabelGroup));
        labelTypes.Add(typeof(AlignmentSuperelevationLabelGroup));
        labelTypes.Add(typeof(AlignmentTangentLabel));
        labelTypes.Add(typeof(AlignmentCurveLabel));
        labelTypes.Add(typeof(AlignmentSpiralLabel));
        labelTypes.Add(typeof(AlignmentPILabel));
        labelTypes.Add(typeof(StationOffsetLabel));

        foreach (Type type in labelTypes)
        {
            LabelTypeStr += "," + RXClass.GetClass(type).DxfName;
        }

        TypedValue[] filList = new TypedValue[1];
        filList[0] = new TypedValue((int)DxfCode.Start, LabelTypeStr);

        SelectionFilter filter = new SelectionFilter(filList);

        ObjectIdCollection IdArray = null;
        PromptSelectionResult prSelResult = m_Editor.GetSelection(prSelOption, filter);
        if (prSelResult.Status == PromptStatus.OK)
        {
            SelectionSet SS = prSelResult.Value;
            IdArray = new ObjectIdCollection(SS.GetObjectIds());
        }
        return IdArray;
    }


    /// <summary>
    /// Get the label style of the selected label
    /// </summary>
    /// <param name="labelID">Selected label ID</param>
    /// <returns>Selected label style ID</returns>
    private RXClass GetSourceLabelStyle(ObjectId labelID)
    {
        if (labelID.IsNull)
        {
            return null;
        }

        var obj = m_trans.GetObject(labelID, OpenMode.ForRead);
        switch (obj)
        {
            case FeatureLabel fl:
                m_StyleId = fl.StyleId;
                m_StyleName = fl.StyleName;
                return labelID.ObjectClass;
            case AlignmentLabelGroup lg:
                m_StyleId = lg.StyleId;
                m_StyleName = lg.StyleName;
                return labelID.ObjectClass;
            default:
                return null;
        }
    }


    /// <summary>
    /// Prompt user to select a batch of destination alignment labels with the same label type as the source label
    /// </summary>
    /// <param name="Solabeltyle">The source label type </param>
    /// <returns>Valid selected label objects' ID</returns>
    private ObjectIdCollection SelectedDestinationLabel(RXClass Solabeltyle)
    {
        m_Editor.WriteMessage("\nAPI Sample: Select a batch of destination alignment labels\n");

        TypedValue[] filList = new TypedValue[1];
        filList[0] = new TypedValue((int)DxfCode.Start, Solabeltyle.DxfName);
        SelectionFilter filter = new SelectionFilter(filList);

        PromptSelectionOptions prSelOption = new PromptSelectionOptions();
        prSelOption.AllowDuplicates = true;
        prSelOption.SingleOnly = false;

        ObjectIdCollection IdArray = null;
        PromptSelectionResult prSelResult = m_Editor.GetSelection(prSelOption, filter);
        if (prSelResult.Status == PromptStatus.OK)
        {
            SelectionSet SS = prSelResult.Value;
            IdArray = new ObjectIdCollection(SS.GetObjectIds());
        }
        return IdArray;
    }


    /// <summary>
    /// Copy the source label style to selected destination alignment labels
    /// </summary>
    /// <param name="desLabelIds" >Selected destination alignment labels</param>
    private void CopyLabelStyle(ObjectIdCollection desLabelIds)
    {
        foreach (ObjectId item in desLabelIds)
        {
            LabelBase labeltemp = m_trans.GetObject(item, OpenMode.ForWrite) as LabelBase;
            try
            {
                labeltemp.StyleId = m_StyleId;
            }
            catch (System.Exception)
            {
                m_Editor.WriteMessage($"\nAPI Sample: Failed to copy the source style to label: {labeltemp.Name}\n");
            }
        }
    }

}
