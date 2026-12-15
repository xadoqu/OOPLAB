using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;

namespace RGR
{
    public class TableData
    {
        public List<string> Headers { get; private set; } = new List<string>();
        public List<List<string>> OriginalRows { get; private set; } = new List<List<string>>();
        public List<List<string>> CurrentRows { get; set; } = new List<List<string>>();

        public void LoadFromFile(string filePath)
        {
            Headers.Clear();
            OriginalRows.Clear();
            CurrentRows.Clear();

            string[] lines = File.ReadAllLines(filePath, Encoding.UTF8);
            if (lines.Length == 0) return;

            Headers = lines[0].Split('\t').ToList();

            for (int i = 1; i < lines.Length; i++)
            {
                if (string.IsNullOrWhiteSpace(lines[i])) continue;

                string[] cells = lines[i].Split('\t');
                List<string> row = new List<string> { i.ToString() };

                for (int j = 0; j < Headers.Count; j++)
                {
                    row.Add(j < cells.Length ? cells[j] : string.Empty);
                }

                OriginalRows.Add(new List<string>(row));
                CurrentRows.Add(new List<string>(row));
            }
        }

        public void SaveToFile(string filePath)
        {
            List<string> lines = new List<string>();
            lines.Add(string.Join("\t", Headers));

            foreach (var row in CurrentRows)
            {
                lines.Add(string.Join("\t", row.Skip(1)));
            }

            File.WriteAllLines(filePath, lines, Encoding.UTF8);
        }

        public void ResetSort()
        {
            CurrentRows = OriginalRows.Select(r => new List<string>(r)).ToList();
        }
    }
}