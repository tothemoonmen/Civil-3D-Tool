using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.Civil.DatabaseServices;
using Autodesk.Civil;
using Autodesk.AutoCAD.DatabaseServices;

namespace OffsetAlignmentDemo;

public class OffsetDemo : IExtensionApplication
{

    [CommandMethod("CreateOffsets")]
    public void CreateOffsets()
    {
        var doc = Autodesk.Civil.ApplicationServices.CivilApplication.ActiveDocument;
        Editor ed = Application.DocumentManager.MdiActiveDocument.Editor;
        using Transaction ts = Application.DocumentManager.MdiActiveDocument.Database.TransactionManager.StartTransaction();

        // Ask the user to select alignment
        // This could be modified to allow multiple alignments
        PromptEntityOptions opt = new PromptEntityOptions("\nSelect Alignment to Offset:");
        opt.SetRejectMessage("\nObject must be an Alignment:\n");
        opt.AddAllowedClass(typeof(Alignment), false);

        PromptEntityResult ent = ed.GetEntity(opt);
        var alignId = ent.ObjectId;
        var styleId = doc.Styles.AlignmentStyles["Offsets"];

        OffsetDialog od = new OffsetDialog();

        if (od.Display() == OffsetDialog.status.OK)
        {
            foreach (double d in od.offsets)
            {
                if (d > 0)
                {
                    Alignment oAlignment = ts.GetObject(alignId, OpenMode.ForRead) as Alignment;
                    Alignment.CreateOffsetAlignment(String.Format("Offset {0} Right", d), alignId, d, styleId);
                    Alignment.CreateOffsetAlignment(String.Format("Offset {0} Left", d), alignId, -d, styleId);

                }
            }
        }
        ts.Commit();
    }

    #region IExtensionApplication Members
    public void Initialize() { }
    public void Terminate() { }
    #endregion

}
