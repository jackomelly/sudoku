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
            for (int x = 0; x < 9; x++)
                for (int y = 0; y < 9; y++)
                    if (t1[x, y] != t2[x, y])
                        return false;
            return true;
        }

        public static bool TableIsLegal(ushort[,] table)
        { 
            // rows
            for (int i = 0; i < 9; i++)
                if (!LineIsLegal(table, i))
                    return false;
            // columns
            for (int i = 0; i < 9; i++)
                if (!ColumnIsLegal(table, i))
                    return false;
            // boxes
            for (int i = 0; i < 9; i++)
                if (!Square3IsLegal(ClipSquare3(table, i)))
                    return false;
            // ok
            return true;
        }

        public static bool LineIsLegal(ushort[,] table, int x)
        {
            BitArray bits = new BitArray(9);
            for (ushort y = 0; y < 9; y++)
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
            BitArray bits = new BitArray(9);
            for (ushort x = 0; x < 9; x++)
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

        public static ushort[,] ClipSquare3(ushort[,] table, int index)
        {
            ushort x_offset = 0;
            switch (index)
            {
                case 0:
                case 1:
                case 2:
                    x_offset = 0;
                    break;
                case 3:
                case 4:
                case 5:
                    x_offset = 3;
                    break;
                case 6:
                case 7:
                case 8:
                    x_offset = 6;
                    break;
            }

            ushort y_offset = 0;
            switch (index)
            {
                case 0:
                case 3:
                case 6:
                    y_offset = 0;
                    break;
                case 1:
                case 4:
                case 7:
                    y_offset = 3;
                    break;
                case 2:
                case 5:
                case 8:
                    y_offset = 6;
                    break;
            }

            ushort[,] sq = new ushort[3, 3];
            for (int x = 0; x < 3; x++)
                for (int y = 0; y < 3; y++)
                    sq[x, y] = table[x + x_offset, y + y_offset];
            return sq;
        }

        public static bool Square3IsLegal(ushort[,] square)
        {
            BitArray bits = new BitArray(9);
            for (ushort x = 0; x < 3; x++)
                for (int y = 0; y < 3; y++)
                {
                    ushort val = square[x, y];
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



    public enum ESquare3x3
    { 
        TopLeft = 0, TopCenter = 1, TopRight = 2,
        MiddleLeft = 3, MiddleCenter = 4, MiddleRight = 5,
        BottomLeft = 6, BottomCenter = 7, BottomRight = 8
    }


    public class Square3x3
    {
        #region all 3x3 boxes

        private static Dictionary<int, Square3x3> map = new Dictionary<int, Square3x3>();

        public static Square3x3 GetElement(ESquare3x3 name)
        {
            return GetElement((int)name);
        }
        
        public static Square3x3 GetElement(int index)
        {
            if (index > 8)
                index = 8;
            else if (index < 0)
                index = 0;

            if (!map.ContainsKey(index))
                map[index] = new Square3x3(index);

            return map[index];
        }

        public static int GetIndex(Square square)
        {
            int i = -1;
            foreach (KeyValuePair<int, Square3x3> pair in map)
                if (pair.Value.Contains(square))
                {
                    i = pair.Key;
                    break;
                }
            return i;
        }

        #endregion

        #region instance construction

        private Square3x3(ESquare3x3 name)
            : this((int)name)
        { }

        private Square3x3(int index)
        {
            Index = index;
        }
        
        #endregion

        #region property

        private int index;

        public int Index
        {
            get { return index; }
            private set
            {
                if (value < 0)
                    index = 0;
                else if (value > 8)
                    index = 8;
                else
                    index = value;

                switch (index)
                {
                    case 0:
                        x_min = 0; x_max = 2;
                        y_min = 0; y_max = 2;
                        break;
                    case 1:
                        x_min = 0; x_max = 2;
                        y_min = 3; y_max = 5;
                        break;
                    case 2:
                        x_min = 0; x_max = 2;
                        y_min = 6; y_max = 8;
                        break;
                    case 3:
                        x_min = 3; x_max = 5;
                        y_min = 0; y_max = 2;
                        break;
                    case 4:
                        x_min = 3; x_max = 5;
                        y_min = 3; y_max = 5;
                        break;
                    case 5:
                        x_min = 3; x_max = 5;
                        y_min = 6; y_max = 8;
                        break;
                    case 6:
                        x_min = 6; x_max = 8;
                        y_min = 0; y_max = 2;
                        break;
                    case 7:
                        x_min = 6; x_max = 8;
                        y_min = 3; y_max = 5;
                        break;
                    case 8:
                        x_min = 6; x_max = 8;
                        y_min = 6; y_max = 8;
                        break;
                }
            }
        }

        public ESquare3x3 Name
        {
            get { return (ESquare3x3)index; }
        }


        private ushort x_min, x_max;

        public ushort X_Min
        {
            get { return x_min; }
        }

        public ushort X_Max
        {
            get { return x_max; }
        }


        private ushort y_min, y_max;

        public ushort Y_Min
        {
            get { return y_min; }
        }

        public ushort Y_Max
        {
            get { return y_max; }
        }


        public Square[] Squares
        {
            get
            {
                Square[] sqs = new Square[9]; // (this.x_max - this.x_min + 1) * (this.y_max - this.y_min + 1)
                int i=0;
                for (ushort x = x_min; x <= x_max; x++)
                    for (ushort y = y_min; y <= y_max; y++)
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
            return (square.X >= x_min && square.X <= x_max)
                && (square.Y >= y_min && square.Y <= y_max);
        }

        #endregion
    }

}
