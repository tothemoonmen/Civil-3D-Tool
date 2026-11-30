using System;
using System.Collections.Generic;
using System.Reflection;

using Autodesk.AutoCAD.Runtime;
using Autodesk.AutoCAD.ApplicationServices;
using Autodesk.AutoCAD.DatabaseServices;
using Autodesk.Civil.ApplicationServices;
using Autodesk.Civil.DatabaseServices;

using System.IO;
using System.Linq;
using System.Text.Json;

namespace Civil3DReader
{

    //Creates a framework(? Nor sure this is the correct noun)
    public sealed class PipeInfo
    {
        public ObjectId ObjectId { get; init; }
        public Dictionary<string, string?> Properties { get; } = new();
    }

    public class PipeReader : IExtensionApplication
    {
        public static IReadOnlyList<PipeInfo> Pipes { get; private set; } = Array.Empty<PipeInfo>();

        #region IExtensionApplication Members

        public void Initialize()
        {
            //Code that runs when you load this program in Civil3D
            Application.DocumentManager.MdiActiveDocument.Editor.WriteMessage("Program Working");
            //throw new System.Exception("The method or operation is not implemented.");
        }

        public void Terminate()
        {
            //Code that runs when you close Civil3D
        }

        //Typing Helloworld in the Civil3D console triggers this method. It then outputs Hello WOrld on the command console
        [CommandMethod("HelloWorld")]
        public void HelloWorld()
        {
            Application.DocumentManager.MdiActiveDocument.Editor.WriteMessage("\nHello World!\n");
            CivilDocument doc = Autodesk.Civil.ApplicationServices.CivilApplication.ActiveDocument;
            String docInfo = String.Format("\nHello World!\n");
            Application.DocumentManager.MdiActiveDocument.Editor.WriteMessage(docInfo);
        }


        //Typing GetPipeInfo in the Civil3D console triggers this method. It then outputs all the pipe information on the command console and puts it in a JSON file in the same place as the drawing file.w
        [CommandMethod("GetPipeInfo")]
        public void GetPipeInfo()
        {
            Document document = Application.DocumentManager.MdiActiveDocument;
            CivilDocument civilDocument = CivilApplication.ActiveDocument;
            List<PipeInfo> pipeInfo = new();

            using (Transaction transaction =
                   document.Database.TransactionManager.StartTransaction())
            {
                foreach (ObjectId networkId in civilDocument.GetPipeNetworkIds())
                {
                    Network? network =
                        transaction.GetObject(networkId, OpenMode.ForRead) as Network;

                    if (network is null)
                    {
                        continue;
                    }

                    foreach (ObjectId pipeId in network.GetPipeIds())
                    {
                        Pipe? pipe = transaction.GetObject(pipeId, OpenMode.ForRead) as Pipe;

                        if (pipe is null)
                        {
                            continue;
                        }

                        PipeInfo info = new() { ObjectId = pipeId };

                        foreach (PropertyInfo property in pipe.GetType()
                                     .GetProperties(BindingFlags.Instance | BindingFlags.Public))
                        {
                            if (property.GetIndexParameters().Length != 0 ||
                                !property.CanRead)
                            {
                                continue;
                            }

                            try
                            {
                                object? value = property.GetValue(pipe);
                                info.Properties[property.Name] = value?.ToString();
                            }
                            catch
                            {
                                info.Properties[property.Name] = null;
                            }
                        }

                        pipeInfo.Add(info);
                    }
                }

                transaction.Commit();
            }

            Pipes = pipeInfo;

            string outputDirectory = Path.GetDirectoryName(document.Name)?? Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

            string drawingName = Path.GetFileNameWithoutExtension(document.Name);

            if (string.IsNullOrWhiteSpace(drawingName))
            {
                drawingName = "Civil3D-Drawing";
            }

            string jsonFilePath = Path.Combine(outputDirectory,$"{drawingName}.pipes.json");

            var jsonPipeInfo = pipeInfo.Select(info => new
            {
                // Store ObjectId as text because ObjectId is only meaningful
                // inside the current AutoCAD/Civil 3D database.
                ObjectId = info.ObjectId.ToString(),
                info.Properties
            });

            JsonSerializerOptions jsonOptions = new()
            {
                WriteIndented = true
            };

            string json = JsonSerializer.Serialize(jsonPipeInfo, jsonOptions);

            File.WriteAllText(jsonFilePath, json);

            document.Editor.WriteMessage(
                $"\nPipe information written to:\n{jsonFilePath}\n");

            document.Editor.WriteMessage(
                $"\nFound {Pipes.Count} pipe(s).\n");

            foreach (PipeInfo info in Pipes)
            {
                document.Editor.WriteMessage(
                    $"\n--- Pipe: {info.ObjectId} ---\n");

                foreach (KeyValuePair<string, string?> property in info.Properties)
                {
                    document.Editor.WriteMessage(
                        $"  {property.Key}: {property.Value ?? "<null>"}\n");
                }
            }

            document.Editor.WriteMessage("\nPipe information complete.\n");
        }
        #endregion
    }
}