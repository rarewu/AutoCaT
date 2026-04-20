using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;

namespace AutoCaT.Process
{
    [Serializable]
    public class ProcessDefinitionDocument
    {
        public List<ProcessProfile> Definitions { get; set; } = new List<ProcessProfile>();
    }

    public class ProcessDefinitionStore
    {
        public string FilePath { get; }

        public ProcessDefinitionStore(string filePath = null)
        {
            FilePath = string.IsNullOrWhiteSpace(filePath)
                ? Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "ProcessDefinitions.xml")
                : filePath;
        }

        public IReadOnlyList<ProcessProfile> LoadCustomDefinitions()
        {
            if (!File.Exists(FilePath))
            {
                return Array.Empty<ProcessProfile>();
            }

            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(ProcessDefinitionDocument));
                using (StreamReader reader = new StreamReader(FilePath))
                {
                    ProcessDefinitionDocument document = serializer.Deserialize(reader) as ProcessDefinitionDocument;
                    if (document?.Definitions == null)
                    {
                        return Array.Empty<ProcessProfile>();
                    }

                    return document.Definitions
                        .Where(d => d != null)
                        .ToList();
                }
            }
            catch
            {
                return Array.Empty<ProcessProfile>();
            }
        }

        public void SaveCustomDefinitions(IEnumerable<ProcessProfile> definitions)
        {
            try
            {
                ProcessDefinitionDocument document = new ProcessDefinitionDocument
                {
                    Definitions = (definitions ?? Array.Empty<ProcessProfile>())
                        .Where(d => d != null)
                        .ToList()
                };
                XmlSerializer serializer = new XmlSerializer(typeof(ProcessDefinitionDocument));
                using (StreamWriter writer = new StreamWriter(FilePath))
                {
                    serializer.Serialize(writer, document);
                }
            }
            catch
            {
                // ignore IO failures to avoid blocking UI.
            }
        }
    }
}
