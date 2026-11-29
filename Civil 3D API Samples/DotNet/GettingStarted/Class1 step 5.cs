using System;
using Autodesk.AutoCAD.Runtime;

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

        [CommandMethod("Hello")]
        public void Hello()
        {

        }
    }
}
