using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Runtime.InteropServices;


using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.Geometry;
using AcadApp = Autodesk.AutoCAD.ApplicationServices.Application;

namespace AeccPartPublishingWizard
{
    public class CommandHelper
    {
        const Int32 RTREAL = 5001;
        const Int32 RTSTR = 5005;
        const Int32 RT3DPOINT = 5009;
        
        [DllImport("accore.dll", CallingConvention = CallingConvention.Cdecl,
        EntryPoint = "acedCmdS")]
        extern static int acedCmdS(IntPtr pResbuf);
        
        unsafe static int Command(ResultBuffer args)
        {
            if (!AcadApp.DocumentManager.IsApplicationContext)
                return acedCmdS((IntPtr)args.UnmanagedObject.ToPointer());
            else
                return 0;
        }

        public void CommandFromResBuf(ResultBuffer args)
        {
            Command(args);
        }

        public void CommandFromString(string sCommand)
        {
            ResultBuffer args = new ResultBuffer();
            args.Add(new TypedValue(RTSTR, sCommand));
            Command(args);
        }
    }



}



