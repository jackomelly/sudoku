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
            trial_counts.Clear();
        }

        public override void Reset()
        {
            base.Reset();
            comments.Clear();
            attempts.Clear();
            n_backtrack = 0;
            trial_counts.Clear();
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
            PointingPairs,
            BlockInteraction,
            NakedPairs,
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

                case EStepType.PointingPairs:
                    array = PointingPairs(tbl, out comment);
                    break;

                case EStepType.BlockInteraction:
                    array = BlockInteraction(tbl, out comment);
                    break;

                case EStepType.NakedPairs:
                    array = NakedPairs(tbl, out comment);
                    break;

                case EStepType.Try:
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
                        comment = "trial [" + IncrementTrialCount(candidate) + "]";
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

        // how many trial guesses have been made so far on each square
        private Dictionary<(ushort x, ushort y), int> trial_counts = new Dictionary<(ushort x, ushort y), int>();

        private int IncrementTrialCount(Square sq)
        {
            // NB: use the square's coordinates only, not the full ToString(),
            //  which for a SquareValued also includes the guessed value
            (ushort, ushort) key = (sq.X, sq.Y);
            int count = (trial_counts.TryGetValue(key, out int n) ? n : 0) + 1;
            trial_counts[key] = count;
            return count;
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

        #region 4. naked pairs

        /// <summary>
        /// Looks for a naked pair: two cells in the same group (row, column or box)
        /// whose only candidates are the very same two values.
        /// Those two values can then be excluded from every other cell of the group;
        /// if that leaves some other cell with a single remaining candidate,
        /// that cell is the solution found by this step.
        /// </summary>
        private SquareValued[] NakedPairs(ushort[,] table, out string comment)
        {
            comment = string.Empty;
            foreach (IList<Square> group in AllGroups())
            {
                // candidates of every empty square in the group
                List<Fork> group_forks = new List<Fork>();
                foreach (Square sq in group)
                {
                    if (table[sq.X, sq.Y] != 0)
                        continue;
                    Fork fk = new Fork(sq.X, sq.Y);
                    for (ushort i = 1; i <= 9; i++)
                        if (IsSolution(table, sq, i))
                            fk.Add(i);
                    group_forks.Add(fk);
                }
                // look for two cells sharing exactly the same pair of candidates
                for (int i = 0; i < group_forks.Count; i++)
                {
                    Fork fk1 = group_forks[i];
                    if (fk1.N_Values != 2)
                        continue;
                    for (int j = i + 1; j < group_forks.Count; j++)
                    {
                        Fork fk2 = group_forks[j];
                        if (fk2.N_Values != 2 || !SameValues(fk1, fk2))
                            continue;
                        // naked pair found: fk1 and fk2 are the locked pair.
                        // their two values can be excluded from the other cells of the group.
                        ushort v0 = fk1.Values[0], v1 = fk1.Values[1];
                        foreach (Fork other in group_forks)
                        {
                            if (other == fk1 || other == fk2)
                                continue;
                            List<ushort> remaining = new List<ushort>(other.Values);
                            remaining.Remove(v0);
                            remaining.Remove(v1);
                            if (remaining.Count == 1)
                            {
                                comment = "being '" + new Square(fk1.X, fk1.Y) + " and " + new Square(fk2.X, fk2.Y)
                                    + "' a locked pair for '" + v0 + " or " + v1 + "'";
                                return new SquareValued[] { new SquareValued(other.X, other.Y, remaining[0]) };
                            }
                        }
                    }
                }
            }
            return new SquareValued[0];
        }

        private static bool SameValues(Fork a, Fork b)
        {
            ushort[] va = a.Values, vb = b.Values;
            if (va.Length != vb.Length)
                return false;
            foreach (ushort v in va)
                if (Array.IndexOf(vb, v) == -1)
                    return false;
            return true;
        }

        /// <summary>
        /// Every group of the board: the 9 rows, the 9 columns and the 9 3x3 boxes.
        /// </summary>
        private static IEnumerable<IList<Square>> AllGroups()
        {
            for (ushort x = 0; x < 9; x++)
                yield return RowSquares(x);
            for (ushort y = 0; y < 9; y++)
                yield return ColumnSquares(y);
            for (int i = 0; i < 9; i++)
                yield return Square3x3.GetElement(i).Squares;
        }

        private static IList<Square> RowSquares(ushort x)
        {
            List<Square> row = new List<Square>();
            for (ushort y = 0; y < 9; y++)
                row.Add(new Square(x, y));
            return row;
        }

        private static IList<Square> ColumnSquares(ushort y)
        {
            List<Square> column = new List<Square>();
            for (ushort x = 0; x < 9; x++)
                column.Add(new Square(x, y));
            return column;
        }

        #endregion

        #region 5. pointing pairs/triples

        /// <summary>
        /// Looks for a pointing pair/triple: a box where a candidate value can only
        /// go in cells that all share the same row or the same column.
        /// That value can then be excluded from the rest of that row/column, outside the box;
        /// if that leaves some cell with a single remaining candidate,
        /// that cell is the solution found by this step.
        /// </summary>
        private SquareValued[] PointingPairs(ushort[,] table, out string comment)
        {
            comment = string.Empty;
            for (int b = 0; b < 9; b++)
            {
                Square3x3 box = Square3x3.GetElement(b);
                for (ushort v = 1; v <= 9; v++)
                {
                    // cells of the box where v is a candidate
                    List<Square> cells = new List<Square>();
                    foreach (Square sq in box.Squares)
                        if (table[sq.X, sq.Y] == 0 && IsSolution(table, sq, v))
                            cells.Add(sq);
                    // at least 2 cells are needed to 'point': a single one is a hidden single
                    if (cells.Count < 2)
                        continue;
                    bool same_row = true, same_column = true;
                    foreach (Square sq in cells)
                    {
                        if (sq.X != cells[0].X)
                            same_row = false;
                        if (sq.Y != cells[0].Y)
                            same_column = false;
                    }
                    if (!same_row && !same_column)
                        continue;
                    // v is confined to this row/column within the box:
                    // it can be excluded from the rest of the row/column, outside the box.
                    IList<Square> line = same_row ? RowSquares(cells[0].X) : ColumnSquares(cells[0].Y);
                    foreach (Square sq in line)
                    {
                        if (table[sq.X, sq.Y] != 0 || box.Contains(sq) || !IsSolution(table, sq, v))
                            continue;
                        List<ushort> remaining = new List<ushort>();
                        for (ushort w = 1; w <= 9; w++)
                            if (w != v && IsSolution(table, sq, w))
                                remaining.Add(w);
                        if (remaining.Count == 1)
                        {
                            comment = "being '" + v + "' confined to " + (same_row ? "a row" : "a column")
                                + " of block " + (b + 1) + ", excluded elsewhere";
                            return new SquareValued[] { new SquareValued(sq.X, sq.Y, remaining[0]) };
                        }
                    }
                }
            }
            return new SquareValued[0];
        }

        #endregion

        #region 6. block/block interaction

        /// <summary>
        /// Looks at a band of 3 boxes sharing the same 3 rows (or the same 3 columns).
        /// Within the band, a candidate value must occupy exactly one of those 3
        /// rows/columns in each box, each on a different one (since together the
        /// 3 boxes cover the 3 full rows/columns).
        /// If two of the three boxes are confined (by placed values or by their own
        /// candidates) to only 2 of the 3 rows/columns between them, the third box
        /// is forced onto the remaining one; if that leaves a single candidate cell
        /// in that box on that row/column, that cell is the solution found by this step.
        /// </summary>
        private SquareValued[] BlockInteraction(ushort[,] table, out string comment)
        {
            comment = string.Empty;
            for (int by_row = 0; by_row < 2; by_row++)
            {
                bool byRow = by_row == 0;
                for (int band = 0; band < 3; band++)
                {
                    int[] box_indexes = byRow
                        ? new int[] { band * 3, band * 3 + 1, band * 3 + 2 }
                        : new int[] { band, band + 3, band + 6 };
                    for (ushort v = 1; v <= 9; v++)
                    {
                        SquareValued[] found = BlockInteractionForValue(table, byRow, band, box_indexes, v, out comment);
                        if (found.Length > 0)
                            return found;
                    }
                }
            }
            return new SquareValued[0];
        }

        private SquareValued[] BlockInteractionForValue(ushort[,] table, bool byRow, int band, int[] box_indexes, ushort v, out string comment)
        {
            comment = string.Empty;
            List<int>[] box_lines = new List<int>[3];
            bool[] already_placed = new bool[3];
            for (int bi = 0; bi < 3; bi++)
            {
                Square3x3 box = Square3x3.GetElement(box_indexes[bi]);
                List<int> lines = new List<int>();
                foreach (Square sq in box.Squares)
                {
                    int line_local = byRow ? (sq.X - band * 3) : (sq.Y - band * 3);
                    if (table[sq.X, sq.Y] == v)
                    {
                        already_placed[bi] = true;
                        lines.Clear();
                        lines.Add(line_local);
                        break;
                    }
                }
                if (!already_placed[bi])
                {
                    foreach (Square sq in box.Squares)
                    {
                        if (table[sq.X, sq.Y] != 0 || !IsSolution(table, sq, v))
                            continue;
                        int line_local = byRow ? (sq.X - band * 3) : (sq.Y - band * 3);
                        if (!lines.Contains(line_local))
                            lines.Add(line_local);
                    }
                    if (lines.Count == 0)
                        return new SquareValued[0]; // inconsistent for this digit, nothing to deduce here
                }
                box_lines[bi] = lines;
            }
            for (int target = 0; target < 3; target++)
            {
                if (already_placed[target])
                    continue;
                int other1 = (target + 1) % 3, other2 = (target + 2) % 3;
                HashSet<int> used_lines = new HashSet<int>(box_lines[other1]);
                used_lines.UnionWith(box_lines[other2]);
                if (used_lines.Count != 2)
                    continue; // need exactly 2 of the 3 lines used by the other two boxes
                int remaining_line = -1;
                for (int l = 0; l < 3; l++)
                    if (!used_lines.Contains(l))
                    {
                        remaining_line = l;
                        break;
                    }
                if (remaining_line == -1 || !box_lines[target].Contains(remaining_line))
                    continue;
                // v is forced onto 'remaining_line' within the target box:
                // look for a resulting single candidate cell there.
                Square3x3 target_box = Square3x3.GetElement(box_indexes[target]);
                List<Square> cand_cells = new List<Square>();
                foreach (Square sq in target_box.Squares)
                {
                    if (table[sq.X, sq.Y] != 0)
                        continue;
                    int line_local = byRow ? (sq.X - band * 3) : (sq.Y - band * 3);
                    if (line_local != remaining_line || !IsSolution(table, sq, v))
                        continue;
                    cand_cells.Add(sq);
                }
                if (cand_cells.Count == 1)
                {
                    comment = "being '" + v + "' confined to " + (byRow ? "a row" : "a column")
                        + " by the other blocks in the same band, forced in block " + (box_indexes[target] + 1);
                    return new SquareValued[] { new SquareValued(cand_cells[0].X, cand_cells[0].Y, v) };
                }
            }
            return new SquareValued[0];
        }

        #endregion
    }


}