using System;
using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.Civil.ApplicationServices;

namespace GettingStarted
{
    public class Class1 : IExtensionApplication
    {
        #region IExtensionApplication Members

        public void Initialize()
        {
            //throw new System.Exception("The method or operation is not implemented.");
        }

        public void Terminate()
        {
            //throw new System.Exception("The method or operation is not implemented.");
        }

        [CommandMethod("HelloWorld")]
        public void HelloWorld()
        {
            Application.DocumentManager.MdiActiveDocument.Editor.WriteMessage("\nHello World!\n");
            CivilDocument doc = Autodesk.Civil.ApplicationServices.CivilApplication.ActiveDocument;
            ObjectIdCollection alignments = doc.GetAlignmentIds();
            ObjectIdCollection sites = doc.GetSiteIds();
            String docInfo = String.Format("\nHello World!\nThis document has {0} alignments and {1} sites.\n", alignments.Count, sites.Count);
            Application.DocumentManager.MdiActiveDocument.Editor.WriteMessage(docInfo);
        }
        #endregion
    }
}