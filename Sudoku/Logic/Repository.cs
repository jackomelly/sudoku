namespace Sudoku
{

    static class Repository
    {
        public const Char SEPARATOR = '.';

        public static ushort[,] Load(string filename)
        {
            ushort[,] table = new ushort[9, 9];
            if (File.Exists(filename))
            {
                try
                {
                    using (StreamReader r = new StreamReader(filename))
                    {
                        int x = 0;
                        while (x < 9 && r.Peek() != -1)
                        {
                            string line = r.ReadLine();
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

                                // 2
                                /*
                                // assuming a line like: ..7..1..2 or **7**1**2
                                // (the separator can even be different within the same line)
                                line = line.Replace(" ", string.Empty);
                                for (int y = 0; y < 9; y++)
                                {
                                    Char ch = line[y];
                                    if (Char.IsDigit(ch))
                                        table[x, y] = ushort.Parse(new string(ch, 1));
                                }
                                // next line
                                x++;
                                */
                            }
                        }
                    }
                }
                catch
                { }
            }
            return table;
        }

        public static void Save(string filename, ushort[,] table)
        {
            try
            {
                using (StreamWriter w = new StreamWriter(filename))
                {
                    string intermezzo = "+-------+-------+-------+";
                    for (int x = 0; x < 9; x++)
                    {
                        if (x == 0 || x == 3 || x == 6)
                            w.WriteLine(intermezzo);

                        for (int y = 0; y < 9; y++)
                        {
                            if (y == 0 || y == 3 || y == 6)
                                w.Write("| ");

                            ushort val = table[x, y];
                            if (val > 0)
                                w.Write(val.ToString());
                            else
                                w.Write(SEPARATOR);
                            w.Write(" ");

                            if (y == 8)
                                w.Write("|");
                        }
                        w.WriteLine();

                        if (x == 8)
                            w.WriteLine(intermezzo);
                    }
                }
            }
            catch
            { }
        }
    }

}
