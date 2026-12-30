namespace Sudoku
{

    /// <summary>
    /// A snapshot of a solver's progress: the percentage of squares filled so
    /// far, together with the squares themselves (so a partial solution can
    /// be shown while solving is still in progress).
    /// </summary>
    public class SolverProgressInfo
    {
        public SolverProgressInfo(int percentage, SquareValued[] filledSquares)
        {
            Percentage = percentage;
            FilledSquares = filledSquares;
        }

        public int Percentage { get; }

        public SquareValued[] FilledSquares { get; }
    }



    public abstract class Board
    {
        #region table

        protected ushort[,] tbl;

        protected int BoardSize
        {
            get { return tbl.GetLength(0); }
        }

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
            SolvingTime = TimeSpan.Zero;
            N_Steps = 0;
            history.Clear();
            goon = true;
        }

        public override void Reset()
        {
            base.Reset();
            SolvingTime = TimeSpan.Zero;
            N_Steps = 0;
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
            Solve(null, CancellationToken.None);
        }

        public void Solve(IProgress<SolverProgressInfo> progress, CancellationToken cancellationToken)
        {
            if (goon)
            {
                DateTime t0 = DateTime.Now;
                int counter = 0;
                while (goon)
                {
                    goon = Step();
                    if (!goon)
                        break;

                    N_Steps++;
                    if (WithHistory)
                        history.Add(tbl.Clone() as ushort[,]);

                    /* * *
                     * NB: progress is reported only every so many calculation steps.
                     *  this avoids overloading the GUI thread, since every report
                     *   crosses over to it
                     */
                    if (progress != null && (ProgressPercentage == 100 || counter >= ReportPeriod))
                    {
                        counter = 0;
                        progress.Report(new SolverProgressInfo(ProgressPercentage, FilledSquares));
                    }
                    counter++;

                    if (cancellationToken.IsCancellationRequested)
                        break;
                }
                SolvingTime += DateTime.Now - t0;
            }
        }

        /// <summary>
        /// Runs <see cref="Solve(IProgress{SolverProgressInfo}, CancellationToken)"/>
        /// on a background thread. Cancellation is cooperative: the task always
        /// completes normally once Solve() returns, it never faults or is
        /// cancelled itself, however far solving got.
        /// </summary>
        public Task SolveAsync(IProgress<SolverProgressInfo> progress, CancellationToken cancellationToken)
        {
            return Task.Run(() => Solve(progress, cancellationToken));
        }

        /// <summary>
        /// How many solving steps to perform between progress reports.
        /// Override to adjust: a cheap step (Elementar) can report often,
        /// an expensive one (BruteForce) should report rarely.
        /// </summary>
        protected virtual int ReportPeriod
        {
            get { return 100; }
        }

        #endregion

        #region solving step

        public abstract bool Step();

        #endregion

        #region accessors

        public TimeSpan SolvingTime { get; private set; } = TimeSpan.Zero;

        public uint N_Steps { get; private set; }

        public int ProgressPercentage
        {
            get
            {
                return (int)(100.0 * filled.Count / (filled.Count + empties.Count));
            }
        }

        #endregion

        #region history

        public bool WithHistory { get; set; } = true;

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
            X = x;
            Y = y;
        }

        #endregion

        #region property

        public ushort X { get; set; }

        public ushort Y { get; set; }

        #endregion

        #region ToString

        public override string ToString()
        {
            return "(" + (X + 1) + "," + (Y + 1) + ")";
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
            Value = val;
        }
        
        #endregion

        #region property

        public ushort Value { get; set; }

        #endregion

        #region ToString

        public override string ToString()
        {
            return base.ToString() + "=" + Value.ToString();
        } 

        #endregion

        #region IEquatable<SquareValued> Members

        public bool Equals(SquareValued other)
        {
            return base.Equals(other)
                && Value == other.Value;
        }

        #endregion
    }

}
