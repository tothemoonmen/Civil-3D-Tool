using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.AutoCAD.EditorInput;
using Autodesk.AutoCAD.Runtime;
using Autodesk.Civil.ApplicationServices;
using Autodesk.Civil.DatabaseServices;
using System;
using System.Collections.Generic;
using System.IO;

[assembly: CommandClass(typeof(RoadwaySample.SubassemblyCommands))]

namespace RoadwaySample;

public class SubassemblyCommands : IExtensionApplication
{

    [CommandMethod("C3DSAMPLES", "DumpSubassemblies", CommandFlags.Modal)]
    public void DumpSubassemblies()
    {
        var db = HostApplicationServices.WorkingDatabase;
        using (var trans = db.TransactionManager.StartTransaction())
        {
            var civilDoc = CivilDocument.GetCivilDocument(db);

            var subassemblies = civilDoc.SubassemblyCollection;

            CmdUtils.PrintMessage($"There are {subassemblies.Count} subassemblies in the drawing.\r\n");
            CmdUtils.PrintMessage("Name\tFile\tClass\tVersion\tStatus\r\n");

            foreach (var subassemblyId in subassemblies)
            {
                var subassembly = subassemblyId.GetObject(OpenMode.ForRead) as Subassembly;
                var generator = subassembly.GeometryGenerator;
                var version = subassembly.Version;
                if (string.IsNullOrWhiteSpace(version))
                {
                    version = "NonVersioned";
                }
                var status = CmdUtils.SubassemblyStatusToString(subassembly.Status);
                CmdUtils.PrintMessage($"{subassembly.Name}\t{generator.ProjectOrAssemblyName}\t{generator.MacroOrClassName}\t{version}\t{status}\r\n");
            }
        }
    }

    [CommandMethod("C3DSAMPLES", "PackageDrawingWithSA", CommandFlags.Modal)]
    public void PackageDrawing()
    {
        var db = HostApplicationServices.WorkingDatabase;

        if (string.IsNullOrWhiteSpace(db.Filename))
        {
            CmdUtils.PrintMessage("Please open an existing file.\r\n");
            return;
        }

        var prResult = CmdUtils.GetEditor().GetFileNameForSave(new PromptSaveFileOptions("Select the location to save the zip file")
        {
            Filter = "Zip File (*.zip)|*.zip",
            InitialDirectory = Path.GetDirectoryName(db.Filename),
            InitialFileName = Path.GetFileNameWithoutExtension(db.Filename) + ".zip"
        });
        if (prResult.Status != PromptStatus.OK)
        {
            return;
        }

        var targetZipFile = prResult.StringResult;

        var tempTargetFolder = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N"));

        try
        {
            using (var trans = db.TransactionManager.StartTransaction())
            {
                var civilDoc = CivilDocument.GetCivilDocument(db);
                var subassemblies = civilDoc.SubassemblyCollection;

                var handledFiles = new Dictionary<string, string>();

                // create target temp folder.
                if (Directory.Exists(tempTargetFolder))
                {
                    Directory.Delete(tempTargetFolder, true);
                }
                Directory.CreateDirectory(tempTargetFolder);

                // copy each subassembly's file to the temp target folder.
                foreach (var subassemblyId in subassemblies)
                {
                    var subassembly = subassemblyId.GetObject(OpenMode.ForWrite) as Subassembly;
                    if (subassembly.Status == SubassemblyStatus.FileNotFound)
                    {
                        CmdUtils.PrintMessage($"{subassembly.Name} is skipped due to its callback file is missing.\r\n");
                        continue;
                    }
                    if (subassembly.Status == SubassemblyStatus.OutOfDate)
                    {
                        CmdUtils.PrintMessage($"{subassembly.Name} is packaged, but its callback file is not up to date.\r\n");
                    }

                    var srcFile = subassembly.GeometryGenerator.ProjectOrAssemblyName;
                    var srcFileLower = srcFile.ToLower();

                    var targetFile = "";

                    if (handledFiles.ContainsKey(srcFileLower))
                    {
                        targetFile = handledFiles[srcFileLower];
                    }
                    else
                    {
                        // for simplicity, we are assuming there is no subassemblies pointing to the same file within different folders.
                        // so we don't worry about file/folder name conflicts.
                        //
                        // we need to handle SAC unzipped format, as we will have to copy the whole folder.
                        bool handledAsPKT = false;
                        if (srcFile.EndsWith(".dll", StringComparison.InvariantCultureIgnoreCase) ||
                            srcFile.EndsWith(".xaml", StringComparison.InvariantCultureIgnoreCase))
                        {
                            var xamlFile = srcFile.Replace(".dll", ".xaml");
                            if (File.Exists(xamlFile))
                            {
                                string srcFolder = Path.GetDirectoryName(srcFile);

                                foreach (var file in Directory.GetFiles(srcFolder))
                                {
                                    File.Copy(file, Path.Combine(tempTargetFolder, Path.GetFileName(file)), true);
                                }

                                targetFile = Path.Combine(tempTargetFolder, Path.GetFileName(srcFile));
                                handledAsPKT = true;
                            }
                        }

                        if (!handledAsPKT)
                        {
                            targetFile = Path.Combine(tempTargetFolder, Path.GetFileName(srcFile));
                            File.Copy(srcFile, targetFile, true);
                        }

                        handledFiles.Add(srcFileLower, targetFile);
                    }

                    var generator = subassembly.GeometryGenerator;
                    generator.ProjectOrAssemblyName = targetFile;
                    subassembly.GeometryGenerator = generator;
                }

                // save the drawing to the temp target folder.
                db.SaveAs(Path.Combine(tempTargetFolder, Path.GetFileName(db.Filename)), DwgVersion.Current);

                // zip them together.
                if (File.Exists(targetZipFile))
                {
                    File.Delete(targetZipFile);
                }
                CmdUtils.ZipFiles(targetZipFile, Directory.GetFiles(tempTargetFolder));
            }
        }
        finally
        {
            try
            {
                Directory.Delete(tempTargetFolder, true);
            }
            catch
            {
            }
        }
    }

    [CommandMethod("C3DSAMPLES", "UpdateAllSubassemblies", CommandFlags.Modal)]
    public void UpdateAllSubassemblies()
    {
        var db = HostApplicationServices.WorkingDatabase;
        using (var trans = db.TransactionManager.StartTransaction())
        {
            var civilDoc = CivilDocument.GetCivilDocument(db);

            int count = 0;
            foreach (var subassemblyId in civilDoc.SubassemblyCollection)
            {
                var subassembly = subassemblyId.GetObject(OpenMode.ForWrite) as Subassembly;
                if (subassembly.GeometryGenerator.GeometryGenerateMode != SubassemblyGeometryGenerateMode.UseDotNet)
                {
                    continue;
                }
                if (subassembly.Status == SubassemblyStatus.FileNotFound)
                {
                    CmdUtils.PrintMessage($"{subassembly.Name} is skipped due to its callback file is missing.\r\n");
                    continue;
                }
                if (subassembly.Status == SubassemblyStatus.OutOfDate)
                {
                    subassembly.Run();
                    count++;
                    CmdUtils.PrintMessage($"{subassembly.Name} | {subassembly.GeometryGenerator.MacroOrClassName} is updated.\r\n");
                }
            }
            CmdUtils.PrintMessage($"Total {count} subassemblies are updated.\r\n");
            trans.Commit();
        }
    }

    public void Initialize()
    {
    }
    public void Terminate()
    {
    }
}
