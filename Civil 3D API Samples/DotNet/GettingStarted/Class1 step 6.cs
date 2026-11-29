using System;
using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.ApplicationServices;


namespace GettingStarted
{
    public class Class1 : IExtensionApplication
    {
        #region IExtensionApplication Members
        public void Initialize()
        { // throw new System.Exception("The method or operation is not implemented.");
        }

        public void Terminate()
        { // throw new System.Exception("The method or operation is not implemented.");
        }
        #endregion        

        [CommandMethod("HelloWorld")]
        public void HelloWorld()
        {
            Application.DocumentManager.MdiActiveDocument.Editor.WriteMessage("\nHello World!\n");
        }
    }
}
