namespace Sudoku
{

    static class Repository
    {
        public const Char SEPARATOR = '.';
        private const Char SEPARATOR_MD = '|';

        public static ushort[,] Load(string filename)
        {
            ushort[,] table = new ushort[9, 9];
            if (File.Exists(filename))
            {
                try
                {
                    string[] lines = File.ReadAllLines(filename);
                    if (!TryLoadMarkdown(lines, table))
                        LoadLegacy(lines, table);
                }
                catch
                { }
            }
            return table;
        }

        #region markdown format

        private static bool TryLoadMarkdown(string[] lines, ushort[,] table)
        {
            // keep only table rows ('|...|'), skip the '|---|---|...' separator row
            List<string> rows = new List<string>();
            foreach (string raw in lines)
            {
                string line = raw.Trim();
                if (!line.StartsWith("|"))
                    continue;
                string stripped = line.Replace("|", string.Empty).Replace("-", string.Empty).Replace(":", string.Empty).Trim();
                if (stripped.Length == 0)
                    continue; // separator row
                rows.Add(line);
            }
            // 1 header row + 9 data rows are expected
            if (rows.Count != 10)
                return false;
            rows.RemoveAt(0); // header
            //
            for (int x = 0; x < 9; x++)
            {
                List<string> cells = new List<string>(rows[x].Split(SEPARATOR_MD));
                if (cells.Count > 0 && cells[0].Trim().Length == 0)
                    cells.RemoveAt(0);
                if (cells.Count > 0 && cells[cells.Count - 1].Trim().Length == 0)
                    cells.RemoveAt(cells.Count - 1);
                // 9 values are expected
                if (cells.Count != 9)
                    return false;
                //
                for (int y = 0; y < 9; y++)
                {
                    string v = cells[y].Trim();
                    if (v.Length == 1 && Char.IsDigit(v[0]))
                        table[x, y] = ushort.Parse(v);
                    else
                        table[x, y] = 0;
                }
            }
            return true;
        }

        public static void Save(string filename, ushort[,] table)
        {
            try
            {
                using (StreamWriter w = new StreamWriter(filename))
                {
                    // header (empty, only for markdown table syntax)
                    w.Write("|");
                    for (int i = 0; i < 9; i++)
                        w.Write("   |");
                    w.WriteLine();
                    // separator
                    w.Write("|");
                    for (int i = 0; i < 9; i++)
                        w.Write("---|");
                    w.WriteLine();
                    // rows
                    for (int x = 0; x < 9; x++)
                    {
                        w.Write("|");
                        for (int y = 0; y < 9; y++)
                        {
                            ushort val = table[x, y];
                            w.Write(" " + ((val > 0) ? val.ToString() : SEPARATOR.ToString()) + " |");
                        }
                        w.WriteLine();
                    }
                }
            }
            catch
            { }
        }

        #endregion

        #region legacy format (plain text, as saved before the markdown format was introduced)

        private static void LoadLegacy(string[] lines, ushort[,] table)
        {
            int x = 0, li = 0;
            while (x < 9 && li < lines.Length)
            {
                string line = lines[li++];
                if (line != null && line != string.Empty)
                {
                    // 1
                    // assuming the separator is unique
                    // example: "a| . . 7 | . . 1 | . . 2 | "
                    int y = 0, i = 0;
                    while (y < 9 && i < line.Length)
                    {
                        Char ch = line[i++];

                        if (ch == SEPARATOR)
                            y++;
                        else if (Char.IsDigit(ch))
                        {
                            table[x, y] = ushort.Parse(new string(ch, 1));
                            y++;
                        }
                    }
                    // to move on to the next line,
                    //  I must be sure that this line had at least one separator or one digit
                    if (y > 0)
                        x++;
                }
            }
        }

        #endregion
    }

}
