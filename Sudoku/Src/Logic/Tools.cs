using System;
using System.Collections.Generic;

namespace Sudoku
{

    public abstract class Board
    {
        #region table

        protected ushort[,] tbl;

        public ushort[,] Table
        {
            get { return this.tbl; }
            set
            {
                // nuova tavola
                ushort[,] table_new = (value != null)
                    ? value.Clone() as ushort[,]
                    : new ushort[9, 9];
                // se è diversa
                if (!Definitions.TableEquals(this.tbl, table_new))
                {
                    // tavola
                    this.tbl = table_new;
                    // caselle piene
                    this.filled.Clear();
                    // caselle vuote
                    this.empties.Clear();
                    this.empties.AddRange(this.GetEmpties(this.tbl));
                    // la tavola è cambiata
                    this.OnTableChanged();
                }
            }
        }

        protected virtual void OnTableChanged()
        { }
        
        #endregion

        #region tools

        protected bool IsSolution(ushort[,] table, Square sq, ushort val)
        {
            return this.IsSolution(table, sq.X, sq.Y, val);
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
            get { return this.empties.Count; }
        }
        
        #endregion

        #region filled squares

        protected List<SquareValued> filled = new List<SquareValued>();

        public SquareValued[] FilledSquares
        {
            get { return this.filled.ToArray(); }
        }

        public virtual void Reset()
        {
            while (this.filled.Count > 0)
            {
                SquareValued square = this.filled[0];
                this.filled.RemoveAt(0);
                this.empties.Add(new Square(square.X, square.Y));
                this.tbl[square.X, square.Y] = 0;
            }
        }
        
        #endregion
    }



    public abstract class Solver : Board
    {
        #region tavola

        protected override void OnTableChanged()
        {
            this.solving_time = TimeSpan.Zero;
            this.n_steps = 0;
            this.history.Clear();
            this.goon = true;
        }

        public override void Reset()
        {
            base.Reset();
            this.solving_time = TimeSpan.Zero;
            this.n_steps = 0;
            this.history.Clear();
            this.goon = true;
        }

        #endregion

        #region soluzione

        private bool goon;

        public bool SolveDone
        {
            get { return !this.goon; }
        }

        public void Solve()
        {
            if (this.goon)
            {
                DateTime t0 = DateTime.Now;
                bool cancel = false; // flag per interrompere la procedura
                while (this.goon)
                {
                    this.goon = this.Step();
                    if (!this.goon)
                        break;

                    this.n_steps++;
                    if (this.with_history)
                        this.history.Add(this.tbl.Clone() as ushort[,]);
                    this.ReportProgress(ref cancel);
                    if (cancel)
                        break;
                }
                this.solving_time += DateTime.Now - t0;
            }
        }

        protected virtual void ReportProgress(ref bool cancel)
        { }

        #endregion

        #region passo di soluzione

        public abstract bool Step();

        #endregion

        #region accessori

        protected TimeSpan solving_time = TimeSpan.Zero;

        public TimeSpan SolvingTime
        {
            get { return this.solving_time; }
        }

        protected uint n_steps = 0;

        public uint N_Steps
        {
            get { return this.n_steps; }
        }

        public int ProgressPercentage
        {
            get
            {
                return (int)(100.0 * this.filled.Count / (this.filled.Count + this.empties.Count));
            }
        }

        #endregion

        #region storia

        private bool with_history = true;

        public bool WithHistory
        {
            get { return this.with_history; }
            set { this.with_history = value; }
        }

        private List<ushort[,]> history = new List<ushort[,]>();

        public ushort[][,] History
        {
            get { return this.history.ToArray(); }
        }

        #endregion
    }



    public class Square : IComparable<Square>, IEquatable<Square>
    {
        #region costruttore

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
            get { return this.x; }
            set { this.x = value; }
        }

        public ushort Y
        {
            get { return this.y; }
            set { this.y = value; }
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
            return map_string[this.y] + (this.x + 1).ToString();
        }

        #endregion

        #region IComparable<Square> Members

        public int CompareTo(Square other)
        {
            if (other == null)
                return 1;
            int c = this.X.CompareTo(other.X);
            if (c != 0)
                return c;
            return this.Y.CompareTo(other.Y);
        }

        #endregion

        #region IEquatable<Square> Members

        public bool Equals(Square other)
        {
            return (other != null) && (this.CompareTo(other) == 0);
        }

        public override bool Equals(object obj)
        {
            return (obj is Square) && (this.CompareTo((Square)obj) == 0);
        }

        public override int GetHashCode()
        {
            return this.ToString().GetHashCode();
        }

        #endregion
    }



    public class SquareValued : Square, IEquatable<SquareValued>
    {
        #region costruttore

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
            get { return this.val; }
            set { this.val = value; }
        } 

        #endregion

        #region ToString

        public override string ToString()
        {
            return base.ToString() + "=" + this.val.ToString();
        } 

        #endregion

        #region IEquatable<SquareValued> Members

        public bool Equals(SquareValued other)
        {
            return base.Equals(other)
                && this.val == other.val;
        }

        #endregion
    }

}
