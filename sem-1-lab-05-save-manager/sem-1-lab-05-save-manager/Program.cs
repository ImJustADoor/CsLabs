using Newtonsoft.Json;

namespace sem_1_lab_05_save_manager
{
    public class SaveEntry
    { 
        public string Name { get; set; }
        public string File { get; set; }
        public string UpdatedAt { get; set; }
    }

    public class Position
    { 
        public int X { get; set; }
        public int Y { get; set; }
    }

    public class SaveData
    {
        public string Character { get; set; }
        public string Map { get; set; }
        public Position Position { get; set; }
        public int Health { get; set; }
        public List<string> Inventory { get; set; }
    }

    internal class Program
    {
        public static List<(string, string, string)> LoadIndex(string indexPath)
        {
            if (File.Exists(indexPath))
            {
                List<(string, string, string)> result = new List<(string, string, string)> { };

                string json = File.ReadAllText(indexPath);
                foreach (string j in json.Split("},"))
                {
                    string name = "";
                    string file = "";
                    string updatedat = "";

                    foreach (string j2 in j.Split('\n'))
                    {
                        if (j2.Contains("\"name\":"))
                        {
                            name = j2.Substring(13, j2.IndexOf(',') - 14);
                        }
                        if (j2.Contains("\"file\":"))
                        {
                            file = j2.Substring(13, j2.IndexOf(',') - 14);
                        }
                        if (j2.Contains("\"updatedAt\":"))
                        {
                            updatedat = j2.Substring(17, 19);
                        }
                    }

                    if (name != "" && file != "" && updatedat != "")
                    {
                        result.Add((name, file, updatedat));
                    }
                    name = "";
                    file = "";
                    updatedat = "";
                }

                return result;
            }
            
            Console.WriteLine("Отсутвует файл или файл некорректен.");
            Environment.Exit(0);
            return new List<(string, string, string)>();
        }

        static void Main(string[] args)
        {
            Console.Write(LoadIndex("../../../index.json")[0]);
        }
    }
}
