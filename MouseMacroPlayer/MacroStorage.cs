using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Xml.Serialization;

namespace MouseMacroPlayer
{
    public class MacroStorage
    {
        public static void SaveToFile(List<MacroEvent> events, string filePath)
        {
            try
            {
                XmlSerializer serializer = new XmlSerializer(typeof(List<MacroEvent>));
                using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
                {
                    serializer.Serialize(writer, events);
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"매크로 저장 실패: {ex.Message}", ex);
            }
        }

        public static List<MacroEvent> LoadFromFile(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    throw new FileNotFoundException("파일을 찾을 수 없습니다.", filePath);
                }

                XmlSerializer serializer = new XmlSerializer(typeof(List<MacroEvent>));
                using (StreamReader reader = new StreamReader(filePath, Encoding.UTF8))
                {
                    List<MacroEvent> events = (List<MacroEvent>)serializer.Deserialize(reader);

                    if (events == null || events.Count == 0)
                    {
                        throw new Exception("파일에 유효한 매크로 데이터가 없습니다.");
                    }

                    return events;
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"매크로 불러오기 실패: {ex.Message}", ex);
            }
        }
    }
}
