namespace Sudoku
{

    static class Repository
    {
        public const Char SEPARATOR = '.';
        private const Char SEPARATOR_MD = '|';

        public static ushort[,] Load(string filename)
        {
            ushort[,] table = null;
            if (File.Exists(filename))
            {
                try
                {
                    string[] lines = File.ReadAllLines(filename);
                    table = TryLoadMarkdown(lines);
                    if (table == null)
                        table = LoadLegacy(lines);
                }
                catch
                { }
            }
            return table;
        }

        #region markdown format

        private static ushort[,] TryLoadMarkdown(string[] lines)
        {
            // keep only table rows ('|...|'), skip the '|---|---|...' separator row
            List<string> rows = new List<string>();
            foreach (string raw in lines)
            {
                string line = raw.Trim();
                if (!line.StartsWith("|"))
                    continue;
                string stripped = line.Replace("|", string.Empty).Replace("-", string.Empty).Replace(":", string.Empty).Trim();
                bool isSeparatorRow = line.Contains('-') && stripped.Length == 0;
                if (isSeparatorRow)
                    continue; // separator row (e.g. '|---|---|...|')
                rows.Add(line);
            }
            // 1 header row + N data rows are expected
            if (rows.Count < 2)
                return null;
            rows.RemoveAt(0); // header
            int size = rows.Count;
            // the board must be a square of some rank (size = rank^2)
            int rank = (int)Math.Round(Math.Sqrt(size));
            if (rank < 2 || rank * rank != size)
                return null;
            //
            ushort[,] table = new ushort[size, size];
            for (int x = 0; x < size; x++)
            {
                List<string> cells = new List<string>(rows[x].Split(SEPARATOR_MD));
                if (cells.Count > 0 && cells[0].Trim().Length == 0)
                    cells.RemoveAt(0);
                if (cells.Count > 0 && cells[cells.Count - 1].Trim().Length == 0)
                    cells.RemoveAt(cells.Count - 1);
                // 'size' values are expected
                if (cells.Count != size)
                    return null;
                //
                for (int y = 0; y < size; y++)
                {
                    string v = cells[y].Trim();
                    if (ushort.TryParse(v, out ushort parsed) && parsed >= 1 && parsed <= size)
                        table[x, y] = parsed;
                    else
                        table[x, y] = 0;
                }
            }
            return table;
        }

        public static void Save(string filename, ushort[,] table)
        {
            try
            {
                int size = table.GetLength(0);
                using (StreamWriter w = new StreamWriter(filename))
                {
                    // header (empty, only for markdown table syntax)
                    w.Write("|");
                    for (int i = 0; i < size; i++)
                        w.Write("   |");
                    w.WriteLine();
                    // separator
                    w.Write("|");
                    for (int i = 0; i < size; i++)
                        w.Write("---|");
                    w.WriteLine();
                    // rows
                    for (int x = 0; x < size; x++)
                    {
                        w.Write("|");
                        for (int y = 0; y < size; y++)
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

        #region legacy format (plain text, rank 3 only, as saved before the markdown format was introduced)

        private static ushort[,] LoadLegacy(string[] lines)
        {
            ushort[,] table = new ushort[9, 9];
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
            return table;
        }

        #endregion
    }

}
