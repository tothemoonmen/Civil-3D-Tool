using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;

namespace AeccPartPublishingWizard
{
    public class PartConnection
    {
        public Point3d location;
        public Vector3d direction;
        public double engagementLength;
        public double outerDiameter;
        public double nominalDiameter;
        public EndType endType;
        public double deflection;
        public double thickness;

        public string EndName()
        {
            switch (endType)
            {
                case EndType.eFlanged:
                    return "flanged";

                case EndType.ePushOn:
                    return "push on";
                default:
                    return "";
            }
        }
    }
}
