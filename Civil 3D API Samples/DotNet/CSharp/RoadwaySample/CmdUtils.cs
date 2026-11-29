using Autodesk.AutoCAD.ApplicationServices.Core;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.Civil.DatabaseServices;
using System;
using System.IO;
using System.IO.Packaging;

namespace RoadwaySample;

internal static class CmdUtils
{
    public static Editor GetEditor()
    {
        return Application.DocumentManager.MdiActiveDocument.Editor;
    }

    public static void PrintMessage(string msg)
    {
        GetEditor().WriteMessage(msg);
    }

    public static string SubassemblyStatusToString(SubassemblyStatus status)
    {
        switch (status)
        {
            case SubassemblyStatus.UpToDate:
                {
                    return "Up To Date";
                }
            case SubassemblyStatus.OutOfDate:
                {
                    return "Out Of Date";
                }
            case SubassemblyStatus.FileNotFound:
                {
                    return "File Not Found";
                }
            default:
                {
                    return string.Empty;
                }
        }
    }

    private static void CopyStream(Stream srcStream, Stream targetStream)
    {
        int bytesRead = 0;
        var buffer = new byte[4096];

        while ((bytesRead = srcStream.Read(buffer, 0, buffer.Length)) > 0)
        {
            targetStream.Write(buffer, 0, bytesRead);
        }
    }

    public static void ZipFiles(string zipFileName, params string[] fileNames)
    {
        using (var zip = Package.Open(zipFileName, FileMode.OpenOrCreate))
        {
            foreach (var fileName in fileNames)
            {
                var uri = PackUriHelper.CreatePartUri(new Uri($".\\{Path.GetFileName(fileName)}", UriKind.Relative));
                if (zip.PartExists(uri))
                {
                    zip.DeletePart(uri);
                }

                var part = zip.CreatePart(uri, "", CompressionOption.Normal);
                using (var srcStream = new FileStream(fileName, FileMode.Open, FileAccess.Read))
                {
                    using (var targetStream = part.GetStream())
                    {
                        CopyStream(srcStream, targetStream);
                    }
                }
            }
        }
    }
}
