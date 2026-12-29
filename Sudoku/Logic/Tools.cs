namespace Sudoku
{

    public abstract class Board
    {
        #region table

        protected ushort[,] tbl;

        public ushort[,] Table
        {
            get { return tbl; }
            set
            {
                // new board
                ushort[,] table_new = (value != null)
                    ? value.Clone() as ushort[,]
                    : new ushort[9, 9];
                // if it's different
                if (!Definitions.TableEquals(tbl, table_new))
                {
                    // board
                    tbl = table_new;
                    // filled squares
                    filled.Clear();
                    // empty squares
                    empties.Clear();
                    empties.AddRange(GetEmpties(tbl));
                    // the board has changed
                    OnTableChanged();
                }
            }
        }

        protected virtual void OnTableChanged()
        { }
        
        #endregion

        #region tools

        protected bool IsSolution(ushort[,] table, Square sq, ushort val)
        {
            return IsSolution(table, sq.X, sq.Y, val);
        }

        protected bool IsSolution(ushort[,] table, ushort x, ushort y, ushort val)
        {
            // save current value
            ushort current = table[x, y];
            // insert requested value
            table[x, y] = val;
            // test legality
            bool res = (Definitions.TableIsLegal(table));
            // restore old value
            table[x, y] = current;
            //
            return res;
        }
        
        #endregion

        #region empty squares

        protected List<Square> empties = new List<Square>();

        protected IList<Square> GetEmpties(ushort[,] table)
        {
            List<Square> list = new List<Square>();
            int x_len = table.GetLength(0),
                y_len = table.GetLength(1);
            for (ushort x = 0; x < x_len; x++)
                for (ushort y = 0; y < y_len; y++)
                    if (table[x, y] == 0)
                        list.Add(new Square(x, y));
            return list;
        }

        public int N_EmptySquares
        {
            get { return empties.Count; }
        }
        
        #endregion

        #region filled squares

        protected List<SquareValued> filled = new List<SquareValued>();

        public SquareValued[] FilledSquares
        {
            get { return filled.ToArray(); }
        }

        public virtual void Reset()
        {
            while (filled.Count > 0)
            {
                SquareValued square = filled[0];
                filled.RemoveAt(0);
                empties.Add(new Square(square.X, square.Y));
                tbl[square.X, square.Y] = 0;
            }
        }
        
        #endregion
    }



    public abstract class Solver : Board
    {
        #region board

        protected override void OnTableChanged()
        {
            solving_time = TimeSpan.Zero;
            n_steps = 0;
            history.Clear();
            goon = true;
        }

        public override void Reset()
        {
            base.Reset();
            solving_time = TimeSpan.Zero;
            n_steps = 0;
            history.Clear();
            goon = true;
        }

        #endregion

        #region solving

        private bool goon;

        public bool SolveDone
        {
            get { return !goon; }
        }

        public void Solve()
        {
            if (goon)
            {
                DateTime t0 = DateTime.Now;
                bool cancel = false; // flag to stop the procedure
                while (goon)
                {
                    goon = Step();
                    if (!goon)
                        break;

                    n_steps++;
                    if (with_history)
                        history.Add(tbl.Clone() as ushort[,]);
                    ReportProgress(ref cancel);
                    if (cancel)
                        break;
                }
                solving_time += DateTime.Now - t0;
            }
        }

        protected virtual void ReportProgress(ref bool cancel)
        { }

        #endregion

        #region solving step

        public abstract bool Step();

        #endregion

        #region accessors

        protected TimeSpan solving_time = TimeSpan.Zero;

        public TimeSpan SolvingTime
        {
            get { return solving_time; }
        }

        protected uint n_steps = 0;

        public uint N_Steps
        {
            get { return n_steps; }
        }

        public int ProgressPercentage
        {
            get
            {
                return (int)(100.0 * filled.Count / (filled.Count + empties.Count));
            }
        }

        #endregion

        #region history

        private bool with_history = true;

        public bool WithHistory
        {
            get { return with_history; }
            set { with_history = value; }
        }

        private List<ushort[,]> history = new List<ushort[,]>();

        public ushort[][,] History
        {
            get { return history.ToArray(); }
        }

        #endregion
    }



    public class Square : IComparable<Square>, IEquatable<Square>
    {
        #region constructor

        public Square()
        { }

        public Square(ushort x, ushort y)
        {
            this.x = x;
            this.y = y;
        }

        #endregion

        #region property

        private ushort x, y;

        public ushort X
        {
            get { return x; }
            set { x = value; }
        }

        public ushort Y
        {
            get { return y; }
            set { y = value; }
        }

        #endregion

        #region ToString

        static Dictionary<int, string> map_string = new Dictionary<int, string>();

        static Square()
        {
            map_string[0] = "a";
            map_string[1] = "b";
            map_string[2] = "c";
            map_string[3] = "d";
            map_string[4] = "e";
            map_string[5] = "f";
            map_string[6] = "g";
            map_string[7] = "h";
            map_string[8] = "i";
        }

        public override string ToString()
        {
            return map_string[y] + map_string[x];
        }

        #endregion

        #region IComparable<Square> Members

        public int CompareTo(Square other)
        {
            if (other == null)
                return 1;
            int c = X.CompareTo(other.X);
            if (c != 0)
                return c;
            return Y.CompareTo(other.Y);
        }

        #endregion

        #region IEquatable<Square> Members

        public bool Equals(Square other)
        {
            return (other != null) && (CompareTo(other) == 0);
        }

        public override bool Equals(object obj)
        {
            return (obj is Square) && (CompareTo((Square)obj) == 0);
        }

        public override int GetHashCode()
        {
            return ToString().GetHashCode();
        }

        #endregion
    }



    public class SquareValued : Square, IEquatable<SquareValued>
    {
        #region constructor

        public SquareValued(ushort x, ushort y, ushort val)
            : base(x, y)
        {
            this.val = val;
        }
        
        #endregion

        #region property

        private ushort val;

        public ushort Value
        {
            get { return val; }
            set { val = value; }
        } 

        #endregion

        #region ToString

        public override string ToString()
        {
            return base.ToString() + "=" + val.ToString();
        } 

        #endregion

        #region IEquatable<SquareValued> Members

        public bool Equals(SquareValued other)
        {
            return base.Equals(other)
                && val == other.val;
        }

        #endregion
    }

}
