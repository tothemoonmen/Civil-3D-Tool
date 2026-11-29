using System;

using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.IO.Packaging;
using System.Runtime;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Geometry;
using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.GraphicsSystem;
using Autodesk.AutoCAD.Interop;
using System.Drawing;
using AeccPipeBuilder;


namespace AeccPartPublishingWizard
{
  public class PublishPart
  {
    private string m_sContentFolder;

    public PublishPart()
    {
      m_sContentFolder = "";
    } 

    
    public PublishPart(string sContentFolder)
    {
      m_sContentFolder = sContentFolder;
    } 

    public void CreateContentFile(PartInformation partInfo, PartConnection[] pcs, string pngFullPathFile)
    {
      Document doc = Application.DocumentManager.MdiActiveDocument;
      if (doc == null)
      {
          return;
      }
      string sTemp_png = pngFullPathFile;   // Temp to Trim
      string sGuid_png = m_sContentFolder + "\\" + partInfo.PartGuid.ToString() + ".png";   // Final PNG
      string sGuid_xml = m_sContentFolder + "\\" + partInfo.PartGuid.ToString() + ".xml";   // Final XML

      Editor ed = doc.Editor;
      
      try
      {
          
          // Write out xml file for Catalog Editor .CONTENT import.
          WriteXML(sGuid_xml, partInfo, pcs);

          // Cut down image and delete temp png
          ImageTools its = new ImageTools();
          its.Resize(partInfo, sTemp_png, sGuid_png);
          
          //Create CONTENT file:
          {
              //Prompt User where it should go
              PromptSaveFileOptions opts = new PromptSaveFileOptions("Select location to save CONTENT file");
              opts.Filter = "CONTENT (*.CONTENT)|*.CONTENT";
              PromptFileNameResult pr = ed.GetFileNameForSave(opts);

              if (pr.Status == PromptStatus.OK)
              {
                  // Delete the file, if it exists
                  if (File.Exists(pr.StringResult))
                      File.Delete(pr.StringResult);

                  PublishPartUtils publishUtils = new PublishPartUtils();
                  publishUtils.ZipIntoContentFile(m_sContentFolder, pr.StringResult);

                  // Now that the files are copy/zipped up, delete them.

                  if (Path.GetDirectoryName(pr.StringResult) != m_sContentFolder)
                      Directory.Delete(m_sContentFolder, true);
              }
          }

      }
      catch (System.Exception exc)
      {
          ed.WriteMessage(exc.Message);
      }
    }


    // Tim Note: We should change this to real XML objects.  I'm reusing this to be exact with Pete's tool but after ship we should clean this up.
    static void WriteXML(string sFileName, PartInformation partInfo, PartConnection[] pcs)
    {

      StreamWriter sw = new StreamWriter(sFileName);
      sw.WriteLine("<?xml version=\"1.0\" encoding=\"utf-8\" ?> ");
      sw.WriteLine("<RootDocument xmlns:xsd=\"http://www.w3.org/2001/XMLSchema\" xmlns:xsi=\"http://www.w3.org/2001/XMLSchema-instance\">");
      sw.WriteLine("<Vendor>Inventor Fusion 2012</Vendor> ");
      sw.WriteLine("<Parts>");
      sw.WriteLine("<Part>");

      sw.WriteLine(string.Format("<PartSizeID>{0}</PartSizeID>", partInfo.BlockGuid.ToString()));
      sw.WriteLine("<UnitType>{0}</UnitType> ", partInfo.Units);
      sw.WriteLine("<Industry>WA</Industry>");
      sw.WriteLine("<PartType>{0}</PartType>", partInfo.PartType);
      sw.WriteLine("<ModelProperties>");
      sw.WriteLine("<Property Name=\"ANGLE\" Value=\"{0}\" />", partInfo.Angle);
      sw.WriteLine("<Property Name=\"BRANCH_ANGLE_1\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"BRANCH_ANGLE_2\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"COMPATIBLE_STANDARD\" Value=\"{0}\" />", partInfo.Standard);
      sw.WriteLine("<Property Name=\"CONNECTION_POINT_COUNT\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"CURVE_RADIUS\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"CUT_LENGTH\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"CUTBACK_ANGLE\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"DESCRIPTION\" Value=\"{0}\" />", partInfo.Description);
      sw.WriteLine("<Property Name=\"DIAMETER_INSIDE\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"DIAMETER_NOMINAL\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"DIAMETER_OUTSIDE\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"FID_MANUFACTURER\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"ID_COATING_INSIDE\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"ID_COATING_OUTSIDE\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"ID_COOLING_METHOD\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"ID_MATERIAL\" Value=\"{0}\" />", partInfo.Material);
      sw.WriteLine("<Property Name=\"ID_POWER_REQUIREMENT\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"ID_PRIMING_METHOD\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"ID_SIZE\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"ID_TYPE\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"ID_VALVE_ACTUATOR\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"MIN_FLEX_RADIUS\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"MODEL_NAME\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"OUTCON1DIA\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"OUTCON2DIA\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"OUTCON3DIA\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"PART_FAMILY_ID\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"PART_FAMILY_NAME\" Value=\"{0}\" />", partInfo.FamilyName);
      sw.WriteLine("<Property Name=\"PID\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"PRESSURE_CLASS\" Value=\"{0}\" />", partInfo.PressureClass);
      sw.WriteLine("<Property Name=\"PRESSURE_MAX\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"PRIMING_REQUIRED\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"SCHEDULE\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"SDR\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"SERIES\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"STRENGTH_CLASS\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"THICKNESS\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"THICKNESS_CLASS\" Value=\"\" />");
      sw.WriteLine("<Property Name=\"VERSION\" Value=\"\" />");
      sw.WriteLine("</ModelProperties>");



      sw.WriteLine("<ConnectionPoints>");

      for (int i = 0; i < pcs.Length; i++)
      {
        WriteConnection(sw, i + 1, pcs[i]);
      }

      sw.WriteLine("</ConnectionPoints>");
      sw.WriteLine("</Part>");
      sw.WriteLine("</Parts>");
      sw.WriteLine("</RootDocument>");
      sw.Close();
    }


    static void WriteConnection(StreamWriter sw, int i, Point3d pt, Vector3d vec, double dNom, double dOuter, double dEngage, double dDeflect, double dThickness)
    {
      sw.WriteLine(string.Format("<ConnectionPoint Name=\"S{0}\">", i));
      sw.WriteLine(string.Format("<Location x=\"{0}\" y=\"{1}\" z=\"{2}\" /> ", pt.X.ToString("F20"), pt.Y.ToString("F20"), pt.Z.ToString("F20")));
      sw.WriteLine(string.Format("<Direction x=\"{0}\" y=\"{1}\" z=\"{2}\" /> ", vec.X.ToString("F20"), vec.Y.ToString("F20"), vec.Z.ToString("F20")));
      sw.WriteLine("<Properties>");
      sw.WriteLine(string.Format("<Property Name=\"Description\" Value=\"Port{0}\" /> ", i));
      sw.WriteLine(string.Format("<Property Name=\"NOMINAL_DIAMETER\" Value=\"{0}\" /> ", dNom.ToString("F5")));
      sw.WriteLine(string.Format("<Property Name=\"OUTER_DIAMETER\" Value=\"{0}\" /> ", dOuter.ToString("F5")));
      sw.WriteLine("<Property Name=\"ID_JOINT_END_TYPE\" Value=\"push on\" /> ");
      sw.WriteLine(string.Format("<Property Name=\"ENGAGEMENT_LENGTH\" Value=\"{0}\" /> ", dEngage.ToString("F5")));
      sw.WriteLine(string.Format("<Property Name=\"DEFLECTION\" Value=\"{0}\" /> ", dDeflect.ToString("F5")));
      sw.WriteLine(string.Format("<Property Name=\"WALL_THICKNESS\" Value=\"{0}\" />", dThickness.ToString("F5")));
      sw.WriteLine("</Properties>");
      sw.WriteLine("</ConnectionPoint>");
    }

    static void WriteConnection(StreamWriter sw, int i, PartConnection pc)
    {
      sw.WriteLine(string.Format("<ConnectionPoint Name=\"S{0}\">", i));
      sw.WriteLine(string.Format("<Location x=\"{0}\" y=\"{1}\" z=\"{2}\" /> ", pc.location.X.ToString("F20"), pc.location.Y.ToString("F20"), pc.location.Z.ToString("F20")));
      sw.WriteLine(string.Format("<Direction x=\"{0}\" y=\"{1}\" z=\"{2}\" /> ", pc.direction.X.ToString("F20"), pc.direction.Y.ToString("F20"), pc.direction.Z.ToString("F20")));
      sw.WriteLine("<Properties>");
      sw.WriteLine(string.Format("<Property Name=\"Description\" Value=\"Port{0}\" /> ", i));
      sw.WriteLine(string.Format("<Property Name=\"NOMINAL_DIAMETER\" Value=\"{0}\" /> ", pc.nominalDiameter.ToString("F5")));
      sw.WriteLine(string.Format("<Property Name=\"OUTER_DIAMETER\" Value=\"{0}\" /> ", pc.outerDiameter.ToString("F5")));
      sw.WriteLine("<Property Name=\"ID_JOINT_END_TYPE\" Value=\"{0}\" /> ", pc.EndName());
      sw.WriteLine(string.Format("<Property Name=\"ENGAGEMENT_LENGTH\" Value=\"{0}\" /> ", pc.engagementLength.ToString("F5")));
      sw.WriteLine(string.Format("<Property Name=\"DEFLECTION\" Value=\"{0}\" /> ", pc.deflection.ToString("F5")));
      sw.WriteLine(string.Format("<Property Name=\"WALL_THICKNESS\" Value=\"{0}\" />", pc.thickness.ToString("F5")));
      sw.WriteLine("</Properties>");
      sw.WriteLine("</ConnectionPoint>");
    }

    static public void CreatePNGFile(string filename, string zoomCenterTo)
    {
      AcadApplication app = (AcadApplication)Application.AcadApplication;
      app.ZoomExtents();
      
      // Turn off dialog invoking then reset once we're done
      object filedia = Application.GetSystemVariable("filedia");
      Application.SetSystemVariable("filedia", 0);        
      const Int32 RTSTR = 5005;
      
      CommandHelper ch = new CommandHelper();

      // Zoom Extents
      ResultBuffer zoomArgs = new ResultBuffer();
      zoomArgs.Add(new TypedValue(RTSTR, "_zoom"));
      zoomArgs.Add(new TypedValue(RTSTR, "e"));
      ch.CommandFromResBuf(zoomArgs);

      // Zoom Center to our Object
      ResultBuffer zoomCenterArgs = new ResultBuffer();
      zoomArgs.Add(new TypedValue(RTSTR, "_zoom"));
      zoomArgs.Add(new TypedValue(RTSTR, "c"));
      zoomArgs.Add(new TypedValue(RTSTR, zoomCenterTo));
      ch.CommandFromResBuf(zoomCenterArgs);

      // Create Image
      ResultBuffer args = new ResultBuffer();
      args.Add(new TypedValue(RTSTR, "_pngout"));
      args.Add(new TypedValue(RTSTR, filename));
      args.Add(new TypedValue(RTSTR, "_ALL"));
      args.Add(new TypedValue(RTSTR, ""));
      ch.CommandFromResBuf(args);

      Application.SetSystemVariable("filedia", filedia);
      
    }
  }
}



