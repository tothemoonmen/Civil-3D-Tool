using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using AeccPartPublishingWizard;
using Autodesk.AutoCAD.EditorInput;

namespace AeccPipeBuilder
{
  public class ImageTools
  {
 
    public void Resize(PartInformation partInfo, string sSrcFile, string sDestFile)
    {
        if (File.Exists(sSrcFile))
        {
            System.Drawing.Image fullSizeImg = System.Drawing.Image.FromFile(sSrcFile);
            Size newSize = new Size(200, 200);
            fullSizeImg = resizeImage(fullSizeImg, newSize);
            fullSizeImg.Save(sDestFile, System.Drawing.Imaging.ImageFormat.Png);
            fullSizeImg.Dispose();
        }
    }

    private static Image resizeImage(Image imgToResize, Size size)
    {
        Bitmap b = null;

        try
        {
            int sourceWidth = imgToResize.Width;
            int sourceHeight = imgToResize.Height;

            float nPercent = 0;
            float nPercentW = 0;
            float nPercentH = 0;

            nPercentW = ((float)size.Width / (float)sourceWidth);
            nPercentH = ((float)size.Height / (float)sourceHeight);

            if (nPercentH < nPercentW)
                nPercent = nPercentH;
            else
                nPercent = nPercentW;

            int destWidth = (int)(sourceWidth * nPercent);
            int destHeight = (int)(sourceHeight * nPercent);

            b = new Bitmap(destWidth, destHeight);
            Graphics g = Graphics.FromImage((Image)b);

            g.InterpolationMode = InterpolationMode.HighQualityBicubic;

            g.DrawImage(imgToResize, 0, 0, destWidth, destHeight);
            g.Dispose();
        }
        catch (System.Exception exc)
        {
            Editor ed = Autodesk.AutoCAD.ApplicationServices.Application.DocumentManager.MdiActiveDocument.Editor;
            ed.WriteMessage("\nError during resizing image: " + exc.Message);
        }

      return (Image)b;
    }
  }
}
