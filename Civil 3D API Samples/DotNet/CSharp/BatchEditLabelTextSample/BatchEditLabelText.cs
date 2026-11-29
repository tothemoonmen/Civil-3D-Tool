using System;
using System.Collections.Generic;
using System.Linq;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using Autodesk.Civil.DatabaseServices;
using Autodesk.Civil.DatabaseServices.Styles;

[assembly: Autodesk.AutoCAD.Runtime.ExtensionApplication(typeof(Autodesk.Aecc.CivilNetSamples.BatchEditLabelText))]
[assembly: Autodesk.AutoCAD.Runtime.CommandClass(typeof(Autodesk.Aecc.CivilNetSamples.BatchEditLabelText))]

namespace Autodesk.Aecc.CivilNetSamples;

public class BatchEditLabelText : IExtensionApplication
{
    public void Initialize()
    {
    }
    public void Terminate()
    {
    }

    [CommandMethod("BatchEditLabelText")]
    public void LabelTextBatchEdit()
    {
        Document doc = Application.DocumentManager.MdiActiveDocument;
        Editor editor = doc.Editor;

        using Transaction tran = doc.TransactionManager.StartTransaction();

        // 1. Batch select labels

        // 1.1 Adding custom rules for the select filter
        string entityTypeCombinedStr = string.Empty;
        List<Type> labelTypes = new();

        #region Add Custom rules for filtering label entity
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
            entityTypeCombinedStr += "," + RXClass.GetClass(type).DxfName;
        }
        #endregion

        TypedValue[] tVs = new TypedValue[] { new TypedValue((int)DxfCode.Start, entityTypeCombinedStr) };
        SelectionFilter filter = new SelectionFilter(tVs);
        PromptSelectionResult entityResults = editor.GetSelection(filter);

        // 2. Input text
        editor.WriteMessage("API Sample: Please input new label text format: \n");
        PromptStringOptions strOpt = new PromptStringOptions("Input Here");
        strOpt.AllowSpaces = true;
        PromptResult textResult = editor.GetString(strOpt);

        // 3. Processing
        if (entityResults.Status == PromptStatus.OK && textResult.Status == PromptStatus.OK)
        {
            // for every selected object (alignment labels) we change its first text component's text
            // Because the "Table Tag"'s text is not editable, the below action will ignore this type of text component.
            foreach (SelectedObject sobj in entityResults.Value)
            {
                LabelBase label = sobj.ObjectId.GetObject(OpenMode.ForWrite) as LabelBase;
                SetLabelTextOverride(label, textResult.StringResult);
            }
        }
        else
        {
            editor.WriteMessage("API Sample: Error occurs while selecting labels or inputing text. Please make sure you select "
                + "valid alignment labels.\n");
        }
        tran.Commit();
    }

    private void SetLabelTextOverride(LabelBase baseLabel, string newText)
    {
        switch (baseLabel.GetRXClass().DxfName)
        {
            #region single label processing branch
            // below 5 types are all single label and can be treated the same
            case "AECC_ALIGNMENT_TANGENT_LABEL":
            case "AECC_ALIGNMENT_CURVE_LABEL":
            case "AECC_STATION_OFFSET_LABEL":
            case "AECC_ALIGNMENT_SPIRAL_LABEL":
            case "AECC_ALIGNMENT_PI_LABEL":
                Label label = (Label)baseLabel;
                ObjectIdCollection textComponentIds = label.GetTextComponentIds();
                if (textComponentIds.Count > 0)
                {
                    // Get the 1st non-TableTag text component
                    var nonTableTagIds = from ObjectId id in textComponentIds
                                          where (id.GetObject(OpenMode.ForWrite) as LabelStyleTextComponent).Name != "Table Tag"
                                          select id;
                    label.SetTextComponentOverride(nonTableTagIds.First(), newText);
                }
                else
                {
                    Application.DocumentManager.MdiActiveDocument.Editor.WriteMessage(
                        $"Label: {label.GetRXClass().DxfName} doesn't have any text component to override! This label will be ignored for the current action.\n");
                }
                break;
            #endregion

            #region group label processing branch
            // below 7 types are all label groups and can be treated the same
            case "AECC_ALIGNMENT_STAEQU_LABEL_GROUP":
            case "AECC_ALIGNMENT_SUPERELEVATION_LABEL_GROUP":
            case "AECC_ALIGNMENT_DESIGNSPEED_LABEL_GROUP":
            case "AECC_ALIGNMENT_MINOR_STATION_LABEL_GROUP":
            case "AECC_ALIGNMENT_STATION_LABEL_GROUP":
            case "AECC_ALIGNMENT_GEOMPOINT_LABEL_GROUP":
            case "AECC_ALIGNMENT_VAGEOMPOINT_LABEL_GROUP":
                LabelGroup group = (LabelGroup)baseLabel;
                foreach (LabelGroupSubEntity subEntity in group.SubEntities)
                {
                    textComponentIds = subEntity.GetTextComponentIds();
                    if (textComponentIds.Count > 0)
                    {
                        // Get the 1st non-TableTag text component
                        var nonTableTagIds = from ObjectId id in textComponentIds
                                              where (id.GetObject(OpenMode.ForWrite) as LabelStyleTextComponent).Name != "Table Tag"
                                              select id;
                        subEntity.SetTextComponentOverride(nonTableTagIds.First(), newText);
                    }
                    else
                    {
                        Application.DocumentManager.MdiActiveDocument.Editor.WriteMessage(
                            $"Label: {subEntity.Parent.GetRXClass().DxfName} doesn't have any text component to override! This label will be ignored for the current action.\n");
                        break;
                    }
                }
                break;
            #endregion

            default:
                Application.DocumentManager.MdiActiveDocument.Editor.WriteMessage(
                    $"Info: Label type '{baseLabel.GetRXClass().DxfName}' is not handled by this sample.\n");
                break;
        }
    }
}

