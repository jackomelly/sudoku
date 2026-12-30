namespace Sudoku
{
    
    public class BruteForceSolver : Solver
    {
        #region constructor

        public BruteForceSolver(ushort[,] table)
        {
            Table = table;
            WithHistory = false; // important for RAM!!!
        }

        public BruteForceSolver()
            : this(null)
        { }

        #endregion

        #region update

        protected override int ReportPeriod
        {
            get { return 1000; }
        }

        #endregion

        #region solving step

        public override bool Step()
        {
            // if the board is legal
            if (Definitions.TableIsLegal(tbl))
            {
                // if all squares have been filled
                if (empties.Count == 0)
                    return false;
                // next empty square
                Square sq = empties[0];
                empties.RemoveAt(0);
                // set and remember
                SquareValued sv = new SquareValued(sq.X, sq.Y, 1);
                tbl[sv.X, sv.Y] = sv.Value;
                filled.Add(sv);
            }
            else  // the board is NOT legal
            {
                // the last attempt was wrong
                while (filled.Count > 0)
                {
                    int pos = filled.Count - 1;
                    SquareValued last = filled[pos];
                    if (last.Value == BoardSize)
                    {
                        filled.RemoveAt(pos);
                        empties.Insert(0, new Square(last.X, last.Y));
                        tbl[last.X, last.Y] = 0;
                    }
                    else
                    {
                        // another attempt
                        last.Value++;
                        tbl[last.X, last.Y] = last.Value;
                        // exit the loop
                        break;
                    }
                }
                // no more attempts left
                if (filled.Count == 0)
                    return false;
            }
            // ok
            return true;
        }

        #endregion
    }
}
