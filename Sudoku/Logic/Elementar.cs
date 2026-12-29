using System.Text;

namespace Sudoku
{

    public class ElementarSolver : Solver
    {
        #region 'ctor

        public ElementarSolver(ushort[,] table)
        {
            Table = table;
        }

        public ElementarSolver()
            : this(null)
        { }

        #endregion

        #region table

        protected override void OnTableChanged()
        {
            base.OnTableChanged();
            comments.Clear();
            attempts.Clear();
            n_backtrack = 0;
        }

        public override void Reset()
        {
            base.Reset();
            comments.Clear();
            attempts.Clear();
            n_backtrack = 0;
        }

        #endregion

        #region solving step

        public override bool Step()
        {
            if (N_EmptySquares == 0 || LastComment.EndsWith(IMPOSSIBLE))
                return false;
            //
            // find solutions
            SquareValued[] solutions = new SquareValued[0];
            string solutions_comment = string.Empty;
            EStepType type = 0;
            int k = 0;
            while (solutions.Length == 0 && k < StepTypes.Length)
            {
                type = StepTypes[k]; // save type!
                solutions = MyStep(type, out solutions_comment);
                k++;
            }
            // manage solutions
            foreach (SquareValued sol in solutions)
            {
                empties.Remove(sol);
                filled.Add(sol);
                tbl[sol.X, sol.Y] = sol.Value;
            }
            // comment
            AddComment(solutions, solutions_comment);
            // ok
            return true;
        }

        /// <summary>
        /// Step type.
        /// </summary>
        /// <remarks>
        /// The easier is the type, the lower is the corresponding number.
        /// The most difficult type is 'Try', so it must be at end. 
        /// </remarks>
        private enum EStepType
        {
            OneNumber,
            OneSquare,
            PairInspection,
            Try
        }

        /// <summary>
        /// Sorted array of step types.
        /// NB: let 'Try' at end!
        /// </summary>
        private readonly EStepType[] StepTypes =
            (EStepType[])Enum.GetValues(typeof(EStepType));


        private SquareValued[] MyStep(EStepType type, out string comment)
        {
            SquareValued[] array = new SquareValued[0];
            comment = string.Empty;
            switch (type)
            {
                case EStepType.OneNumber:
                    comment = "only possible number";
                    array = StepOneNumber(tbl);
                    break;

                case EStepType.OneSquare:
                    comment = "forced squares";
                    array = StepOneSquare(tbl);
                    break;

                case EStepType.PairInspection:
                    array = PairInspection(tbl, out comment);
                    break;

                case EStepType.Try:
                    comment = "trial";
                    SquareValued candidate = TryNext(0);
                    while (candidate == null && attempts.Count > 0)
                    {
                        // back-track
                        SquareValued last_try = Backtrack(attempts[0]);
                        attempts.RemoveAt(0);
                        if (last_try.Value < 9)
                            candidate = TryNext(last_try.Value);
                    }
                    if (candidate != null)
                    {
                        array = new SquareValued[] { candidate };
                        attempts.Insert(0, filled.Count);
                    }
                    break;
            }
            return array;
        }

        #endregion

        #region comments

        private const string IMPOSSIBLE = "cannot continue";

        private List<string> comments = new List<string>();

        public string[] Comments
        {
            get { return comments.ToArray(); }
        }

        public string LastComment
        {
            get
            {
                if (comments.Count == 0)
                    return string.Empty;
                return comments[comments.Count - 1];
            }
        }

        private void AddComment(SquareValued[] squares, string message)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(comments.Count + 1);
            sb.Append(". ");
            if (squares.Length == 0)
                sb.Append(IMPOSSIBLE);
            else
            {
                foreach (SquareValued sq in squares)
                    sb.Append(sq).Append(" ");
                sb.Append(message);
            }
            comments.Add(sb.ToString());
        }

        #endregion

        #region tools for solving

        private class Fork : Square, IComparable<Fork>, IEquatable<Fork>
        {
            #region constructor

            public Fork(ushort x, ushort y)
                : base(x, y)
            { }

            #endregion

            #region possibilities

            List<ushort> values = new List<ushort>();

            public ushort[] Values
            {
                get { return values.ToArray(); }
            }

            public int N_Values
            {
                get { return values.Count; }
            }

            public void Add(ushort val)
            {
                if (!values.Contains(val))
                    values.Add(val);
            }

            #endregion

            #region IComparable<Fork> Members

            public int CompareTo(Fork other)
            {
                if (other == null)
                    return 1;
                int count = values.Count;
                int c = count.CompareTo(other.values.Count);
                if (c != 0)
                    return c;
                c = base.CompareTo(other);
                if (c != 0)
                    return c;
                for (int i = 0; i < count; i++)
                {
                    c = values[i].CompareTo(other.values[i]);
                    if (c != 0)
                        return c;
                }
                return c;
            }

            #endregion

            #region Equals, GetHashCode

            public bool Equals(Fork other)
            {
                return other != null && CompareTo(other) == 0;
            }

            public override bool Equals(object obj)
            {
                return obj is Fork && CompareTo((Fork)obj) == 0;
            }

            public override int GetHashCode()
            {
                return ToString().GetHashCode();
            }
            
            #endregion

            #region ToString

            public override string ToString()
            {
                StringBuilder sb = new StringBuilder();
                foreach (ushort val in values)
                {
                    if (sb.Length > 0)
                        sb.Append(",");
                    sb.Append(val);
                }
                return base.ToString() + " (" + sb.ToString() + ")";
            }

            #endregion
        }

        private Fork GetForkFrom(ushort[,] table, ushort x, short y)
        {
            Fork fk = null;
            foreach (Square sq in GetEmpties(table))
            {
                if (sq.X >= x && sq.Y >= y)
                {
                    fk = new Fork(sq.X, sq.Y);
                    break;
                }
            }
            if (fk != null)
            {
                for (ushort i = 1; i <= 9; i++)
                {
                    if (IsSolution(table, fk, i))
                        fk.Add(i);
                }
            }
            return fk;
        }

        private IList<Fork> GetForks(ushort[,] table, int max_rank)
        {
            List<Fork> forks = new List<Fork>();
            foreach (Square sq in GetEmpties(table))
            {
                Fork fk = new Fork(sq.X, sq.Y);
                for (ushort i = 1; i <= 9; i++)
                {
                    if (IsSolution(table, sq, i))
                        fk.Add(i);
                }
                if (fk.N_Values > 0 && fk.N_Values <= max_rank)
                    forks.Add(fk);
            }
            forks.Sort();
            return forks;
        }

        private IList<Fork> GetForks(ushort[,] table)
        {
            return GetForks(table, int.MaxValue);
        }

        #endregion

        #region 1. attempts

        private List<int> attempts = new List<int>();

        public int N_Attempts
        {
            get { return attempts.Count; }
        }

        private SquareValued TryNext(ushort min)
        {
            IList<Fork> forks = GetForks(tbl);
            if (forks.Count > 0)
            {
                ushort sol_val = 0;
                foreach (ushort fk_val in forks[0].Values)
                    if (fk_val > min)
                    {
                        sol_val = fk_val;
                        break;
                    }
                if (sol_val > 0)
                {
                    return new SquareValued(forks[0].X, forks[0].Y, sol_val);
                }
            }
            return null;
        }

        private int n_backtrack = 0;

        public int N_Backtracks
        {
            get { return n_backtrack; }
        }

        private SquareValued Backtrack(int pos)
        {
            SquareValued last = null;
            while (filled.Count > pos)
            {
                last = filled[filled.Count - 1];
                filled.RemoveAt(filled.Count - 1);
                empties.Insert(0, new Square(last.X, last.Y));
                tbl[last.X, last.Y] = 0;
            }
            if (last != null)
                n_backtrack++;
            return last;
        }

        #endregion

        #region 2. the number is the one for that square

        private SquareValued[] StepOneNumber(ushort[,] table)
        {
            List<SquareValued> solutions = new List<SquareValued>();
            foreach (Square sq in GetEmpties(table))
            {
                List<ushort> list = new List<ushort>();
                for (ushort i = 1; i <= 9; i++)
                {
                    if (IsSolution(table, sq, i))
                        list.Add(i);
                }
                if (list.Count == 1)
                {
                    solutions.Add(new SquareValued(sq.X, sq.Y, list[0]));
                    // step done
                    break;
                }
            }
            return solutions.ToArray();
        }

        #endregion

        #region 3. the square is the only possible for that number

        private SquareValued[] StepOneSquare(ushort[,] table)
        {
            List<SquareValued> solution = new List<SquareValued>();
            // possibilities
            Possibility[] poss = new Possibility[9];
            for (ushort n = 0; n < 9; n++)
                poss[n] = new Possibility((ushort)(n + 1));
            // loop
            uint n_added = 0;
            foreach (Possibility p in poss)
            {
                // look for possible values
                foreach (Square sq in GetEmpties(table))
                {
                    if (IsSolution(table, sq, p.Value))
                        p.Add(sq.X, sq.Y);
                }
                // solutions found
                foreach (Square sq1 in p.GetFilledSquares())
                {
                    solution.Add(new SquareValued(sq1.X, sq1.Y, p.Value));
                    n_added++;
                }
                // step done
                if (n_added > 0)
                    break;
            }
            // ok
            return solution.ToArray();
        }

        class Possibility
        {
            #region constructor

            public Possibility(ushort val)
            {
                Value = val;
            }

            #endregion

            #region value

            private ushort val;

            public ushort Value
            {
                get { return val; }
                private set { val = value; }
            }

            #endregion

            #region positions

            private Dictionary<int, List<Square>>
                lines = new Dictionary<int, List<Square>>(),
                columns = new Dictionary<int, List<Square>>(),
                sq33s = new Dictionary<int, List<Square>>();

            public void Add(ushort x, ushort y)
            {
                Square sq = new Square(x, y);
                AddToLines(sq);
                AddToColumns(sq);
                AddToSquare3s(sq);
            }

            private void AddToLines(Square sq)
            {
                if (!lines.ContainsKey(sq.X))
                    lines[sq.X] = new List<Square>();
                lines[sq.X].Add(sq);
            }

            private void AddToColumns(Square sq)
            {
                if (!columns.ContainsKey(sq.Y))
                    columns[sq.Y] = new List<Square>();
                columns[sq.Y].Add(sq);
            }

            private void AddToSquare3s(Square sq)
            {
                for (int i = 0; i < 9; i++)
                    if (Square3x3.GetElement(i).Contains(sq))
                    {
                        if (!sq33s.ContainsKey(i))
                            sq33s[i] = new List<Square>();
                        sq33s[i].Add(sq);
                        //
                        break;
                    }
            }

            private List<Square> filled = new List<Square>();

            public Square[] GetFilledSquares()
            {
                Reduction();
                return filled.ToArray();
            }

            private void Reduction()
            {
                int n_reductions, i_s;
                List<Square> del = new List<Square>();
                do
                {
                    n_reductions = 0;
                    // 1. by rows
                    foreach (List<Square> l_sqs in lines.Values)
                        if (l_sqs.Count == 1)
                        {
                            // solution
                            Square l_solution = l_sqs[0];
                            filled.Add(l_solution);
                            n_reductions++;
                            // remove squares
                            del.AddRange(columns[l_solution.Y]);
                            i_s = Square3x3.GetIndex(l_solution);
                            if (sq33s.ContainsKey(i_s))
                                foreach (Square sq1 in sq33s[i_s])
                                    if (!del.Contains(sq1))
                                        del.Add(sq1);
                            RemoveArray(del.ToArray());
                            del.Clear();
                        }
                    RemoveEmpty();
                    // 2. by columns
                    foreach (List<Square> c_sqs in columns.Values)
                        if (c_sqs.Count == 1)
                        {
                            // solution
                            Square c_solution = c_sqs[0];
                            filled.Add(c_solution);
                            n_reductions++;
                            // remove squares
                            del.AddRange(lines[c_solution.X]);
                            i_s = Square3x3.GetIndex(c_solution);
                            if (sq33s.ContainsKey(i_s))
                                foreach (Square sq2 in sq33s[i_s])
                                    if (!del.Contains(sq2))
                                        del.Add(sq2);
                            RemoveArray(del.ToArray());
                            del.Clear();
                        }
                    RemoveEmpty();
                    // 3. by boxes
                    foreach (List<Square> s_sqs in sq33s.Values)
                        if (s_sqs.Count == 1)
                        {
                            // solution
                            Square s_solution = s_sqs[0];
                            filled.Add(s_solution);
                            n_reductions++;
                            // remove squares
                            del.AddRange(lines[s_solution.X]);
                            foreach (Square sq3 in columns[s_solution.Y])
                                if (!del.Contains(sq3))
                                    del.Add(sq3);
                            RemoveArray(del.ToArray());
                            del.Clear();
                        }
                    RemoveEmpty();
                }
                while (n_reductions > 0);
            }

            private void RemoveArray(Square[] del)
            {
                RemoveArray(del, lines);
                RemoveArray(del, columns);
                RemoveArray(del, sq33s);
            }

            private static void RemoveArray(Square[] del, Dictionary<int, List<Square>> map)
            {
                foreach (List<Square> list in map.Values)
                    foreach (Square d in del)
                        list.Remove(d);
            }

            private void RemoveEmpty()
            {
                RemoveEmpty(lines);
                RemoveEmpty(columns);
                RemoveEmpty(sq33s);
            }

            private static void RemoveEmpty(Dictionary<int, List<Square>> map)
            {
                int[] ks = new int[map.Count];
                map.Keys.CopyTo(ks, 0);
                foreach (int k in ks)
                    if (map[k].Count == 0)
                        map.Remove(k);
            }

            #endregion
        }
        
        #endregion

        #region 4. apply simpler methods to 2 quasi-similar tables 

        private SquareValued[] PairInspection(ushort[,] table, out string comment)
        {
            // forks with 2 possibilities
            IList<Fork> forks = GetForks(table);
            int i2val = 0;
            while (true)
            {
                // look for fk1 'with only 2 possible values' (arbitrary choice!)
                Fork fk1 = null;
                while (i2val < forks.Count)
                {
                    if (forks[i2val].N_Values == 2)
                        fk1 = forks[i2val];
                    i2val++;
                    if (fk1 != null)
                        break;
                }
                if (fk1 == null) // failed
                    break;
                //
                // look for fk2
                // the only square in the same 3x3 with can assume both fk1 values
                // if another square can assume one of fk1 values, fk2 <== null
                Dictionary<Fork, int> fks2 = new Dictionary<Fork,int>();
                Square3x3 s33s = Square3x3.GetElement(Square3x3.GetIndex(fk1));
                foreach (Fork f in forks)
                {
                    if ((!fk1.Equals(f)) && (s33s.Contains(f)))
                    {
                        fks2[f] = 0;
                        if (Array.IndexOf(f.Values, fk1.Values[0]) != -1)
                            fks2[f]++;
                        if (Array.IndexOf(f.Values, fk1.Values[1]) != -1)
                            fks2[f]++;
                    }
                }
                int count_match = 0;
                Fork fk2 = null;
                foreach (KeyValuePair<Fork, int> pair in fks2)
                {
                    if (pair.Value > 0)
                        count_match++;
                    if (pair.Value == 2)
                        fk2 = pair.Key;
                }
                if (count_match == 1) // fk2 must be unique!!!
                {
                    // can look for solutions
                    List<SquareValued> solutions_candidate = new List<SquareValued>();
                    // 1.
                    // try with first value
                    ushort[,] t1 = (ushort[,])table.Clone();
                    t1[fk1.X, fk1.Y] = fk1.Values[0];
                    t1[fk2.X, fk2.Y] = fk1.Values[1];
                    solutions_candidate.AddRange(StepOneSquare(t1));
                    // 2.
                    // try with second value
                    t1[fk1.X, fk1.Y] = fk1.Values[1];
                    t1[fk2.X, fk2.Y] = fk1.Values[0];
                    solutions_candidate.AddRange(StepOneSquare(t1));
                    //
                    List<SquareValued> solutions = new List<SquareValued>();
                    foreach (SquareValued sqv in solutions_candidate)
                    {
                        // only solutions internal to 3x3 are valid
                        if (s33s.Contains(sqv) && !solutions.Contains(sqv))
                        {
                            solutions.Add(sqv);
                        }
                    }
                    if (solutions.Count > 0)
                    {
                        StringBuilder sb = new StringBuilder();
                        sb.Append("being '");
                        sb.Append(new Square(fk1.X, fk1.Y));
                        sb.Append(" and ");
                        sb.Append(new Square(fk2.X, fk2.Y));
                        sb.Append("' = '");
                        sb.Append(fk1.Values[0]);
                        sb.Append(" or ");
                        sb.Append(fk1.Values[1]);
                        sb.Append("'");
                        comment = sb.ToString();
                        //
                        return solutions.ToArray();
                    }
                }
            }
            comment = string.Empty;
            return new SquareValued[0];
        }
        
        #endregion
    }


}