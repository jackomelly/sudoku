using System.Collections;

namespace Sudoku
{

    public class Definitions
    {
        public static bool TableEquals(ushort[,] t1, ushort[,] t2)
        {
            if (t1 == null)
                return t2 == null;
            if (t2 == null)
                return false;
            int size = t1.GetLength(0);
            if (size != t2.GetLength(0))
                return false;
            for (int x = 0; x < size; x++)
                for (int y = 0; y < size; y++)
                    if (t1[x, y] != t2[x, y])
                        return false;
            return true;
        }

        public static bool TableIsLegal(ushort[,] table)
        {
            int size = table.GetLength(0);
            int rank = Rank(table);
            // rows
            for (int i = 0; i < size; i++)
                if (!LineIsLegal(table, i))
                    return false;
            // columns
            for (int i = 0; i < size; i++)
                if (!ColumnIsLegal(table, i))
                    return false;
            // boxes
            for (int i = 0; i < size; i++)
                if (!BoxIsLegal(table, rank, i))
                    return false;
            // ok
            return true;
        }

        public static bool LineIsLegal(ushort[,] table, int x)
        {
            int size = table.GetLength(0);
            BitArray bits = new BitArray(size);
            for (ushort y = 0; y < size; y++)
            {
                ushort val = table[x, y];
                if (val > 0)
                {
                    if (bits[val - 1])
                        return false;
                    else
                        bits[val - 1] = true;
                }
            }
            return true;
        }

        public static bool ColumnIsLegal(ushort[,] table, int y)
        {
            int size = table.GetLength(0);
            BitArray bits = new BitArray(size);
            for (ushort x = 0; x < size; x++)
            {
                ushort val = table[x, y];
                if (val > 0)
                {
                    if (bits[val - 1])
                        return false;
                    else
                        bits[val - 1] = true;
                }
            }
            return true;
        }

        /// <summary>
        /// The rank of a board: the side of each square box, so that the
        /// board is Rank^2 x Rank^2 cells, divided into Rank x Rank boxes.
        /// </summary>
        public static int Rank(ushort[,] table)
        {
            return (int)Math.Round(Math.Sqrt(table.GetLength(0)));
        }

        public static bool BoxIsLegal(ushort[,] table, int rank, int index)
        {
            int size = rank * rank;
            BitArray bits = new BitArray(size);
            SquareBox box = SquareBox.GetElement(rank, index);
            for (ushort x = box.X_Min; x <= box.X_Max; x++)
                for (ushort y = box.Y_Min; y <= box.Y_Max; y++)
                {
                    ushort val = table[x, y];
                    if (val > 0)
                    {
                        if (bits[val - 1])
                            return false;
                        else
                            bits[val - 1] = true;
                    }
                }
            return true;
        }
    }



    /// <summary>
    /// One of the Rank x Rank square boxes of a board of the given rank
    /// (so there are Rank^2 of them, indexed 0..Rank^2-1, row-major:
    /// block row = index / Rank, block column = index % Rank).
    /// </summary>
    public class SquareBox
    {
        #region all boxes of a given rank

        private static readonly Dictionary<(int rank, int index), SquareBox> map = new Dictionary<(int, int), SquareBox>();

        public static SquareBox GetElement(int rank, int index)
        {
            int size = rank * rank;
            if (index < 0)
                index = 0;
            else if (index >= size)
                index = size - 1;
            (int, int) key = (rank, index);
            if (!map.TryGetValue(key, out SquareBox box))
            {
                box = new SquareBox(rank, index);
                map[key] = box;
            }
            return box;
        }

        public static int GetIndex(int rank, Square square)
        {
            int block_row = square.X / rank;
            int block_col = square.Y / rank;
            return block_row * rank + block_col;
        }

        #endregion

        #region instance construction

        private SquareBox(int rank, int index)
        {
            Rank = rank;
            Index = index;
        }

        #endregion

        #region property

        public int Rank { get; }

        private int index;

        public int Index
        {
            get { return index; }
            private set
            {
                int size = Rank * Rank;
                if (value < 0)
                    index = 0;
                else if (value >= size)
                    index = size - 1;
                else
                    index = value;
                //
                int block_row = index / Rank;
                int block_col = index % Rank;
                X_Min = (ushort)(block_row * Rank);
                X_Max = (ushort)(X_Min + Rank - 1);
                Y_Min = (ushort)(block_col * Rank);
                Y_Max = (ushort)(Y_Min + Rank - 1);
            }
        }


        public ushort X_Min { get; private set; }

        public ushort X_Max { get; private set; }


        public ushort Y_Min { get; private set; }

        public ushort Y_Max { get; private set; }


        public Square[] Squares
        {
            get
            {
                Square[] sqs = new Square[Rank * Rank];
                int i = 0;
                for (ushort x = X_Min; x <= X_Max; x++)
                    for (ushort y = Y_Min; y <= Y_Max; y++)
                    {
                        sqs[i] = new Square(x, y);
                        i++;
                    }
                return sqs;
            }
        }

        #endregion

        #region methods

        public bool Contains(Square square)
        {
            return (square.X >= X_Min && square.X <= X_Max)
                && (square.Y >= Y_Min && square.Y <= Y_Max);
        }

        #endregion
    }

}
