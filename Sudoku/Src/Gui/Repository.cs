using System;
using System.IO;
using System.Text;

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
                                // ipotizzo l'unicità del separatore
                                // esempio: "a| . . 7 | . . 1 | . . 2 | "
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
                                // per passare alla riga successiva,
                                //  devo essere certo che in line c'era almeno un separatore o un numero
                                if (y > 0)
                                    x++;

                                // 2
                                /*
                                // ipotizzo una riga del tipo: ..7..1..2 oppure **7**1**2
                                // (il separatore può essere diverso anche nella stessa riga)
                                line = line.Replace(" ", string.Empty);
                                for (int y = 0; y < 9; y++)
                                {
                                    Char ch = line[y];
                                    if (Char.IsDigit(ch))
                                        table[x, y] = ushort.Parse(new string(ch, 1));
                                }
                                // riga successiva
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
