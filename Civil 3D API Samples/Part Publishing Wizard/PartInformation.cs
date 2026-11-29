using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace AeccPartPublishingWizard
{
    public class PartInformation
    {
        public string FileName;
        public Guid PartGuid = Guid.NewGuid();
        public Guid BlockGuid = Guid.NewGuid();
        public string FamilyName;
        public string Material;
        public string Units;
        public string PartType;
        public string Description;
        public string PressureClass;
        public string Standard;
        public string Angle;
        public string BranchAngle1;
        public string BranchAngle2;
    }
}
