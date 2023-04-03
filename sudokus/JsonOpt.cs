using System.Text.Json;

namespace sudokus
{
    public static class JsonOpt
    {
        static JsonSerializerOptions options;
        static JsonOpt()
        {
            JsonSerializerOptions p = new(JsonSerializerDefaults.General);
            p.AllowTrailingCommas = true;
            p.IgnoreReadOnlyFields = false;
            p.ReadCommentHandling = JsonCommentHandling.Skip;
            p.NumberHandling = System.Text.Json.Serialization.JsonNumberHandling.Strict;
            p.IncludeFields = true;
            p.WriteIndented = true;
            options = p;
        }

        public static IEnumerable<IEnumerable<T>> GetNumbers<T>(string filenaam) where T : Enum
        {
            if (!System.IO.File.Exists(filenaam))
            {
                throw new System.IO.FileNotFoundException();
            }
            var e = JsonSerializer.Deserialize<IEnumerable<IEnumerable<T>>>(filenaam);
            return e is null ? throw new ArgumentNullException() : e;
        }

        public static List<(int, int, sudokus.Numbers)> translate(string filenaam)
        {
            string[] lines = File.ReadAllLines(filenaam);
            foreach (var line in lines)
            {
                string[] g = line.Split(',');
                foreach (var lettre in g)
                {
                    var temp = lettre.Trim();
                    int.TryParse(temp, out int result);
                }
            }
            int[] q = JsonSerializer.Deserialize<int[]>(filenaam, options);
            List<(int, int, Numbers)> answer = new();
            for (int i = 0; i < 81; i++)
            {
                int row = (i / 9) % 9;
                int col = i % 9;
                int current = q[i];
                Numbers answer1 = (current) switch
                {
                    0 => Numbers.Zero,
                    (> 9) or (< 0) => Numbers.Zero,
                    _ => (Numbers)current,
                };
                if (answer1 != Numbers.Zero)
                {
                    answer.Add((row, col, answer1));
                }
            }
            return answer;
        }
        public static void PrintOut(int[] vals)
        {
            string? q = JsonSerializer.Serialize<int[]>(vals);
            System.Diagnostics.Debug.WriteLine(q);
        }
    }
}