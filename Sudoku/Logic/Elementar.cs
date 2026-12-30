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

        #region update

        protected override int ReportPeriod
        {
            get { return 25; }
        }

        #endregion

        #region table

        protected override void OnTableChanged()
        {
            base.OnTableChanged();
            comments.Clear();
            attempts.Clear();
            N_Backtracks = 0;
            trial_counts.Clear();
        }

        public override void Reset()
        {
            base.Reset();
            comments.Clear();
            attempts.Clear();
            N_Backtracks = 0;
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
            NakedSubset,
            HiddenSubset,
            BoxLineReduction,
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

                case EStepType.NakedSubset:
                    array = NakedSubset(tbl, out comment);
                    break;

                case EStepType.HiddenSubset:
                    array = HiddenSubset(tbl, out comment);
                    break;

                case EStepType.BoxLineReduction:
                    array = BoxLineReduction(tbl, out comment);
                    break;

                case EStepType.Try:
                    SquareValued candidate = TryNext(0);
                    while (candidate == null && attempts.Count > 0)
                    {
                        // back-track
                        SquareValued last_try = Backtrack(attempts[0]);
                        attempts.RemoveAt(0);
                        if (last_try.Value < BoardSize)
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

        private IList<Fork> GetForks(ushort[,] table, int max_rank)
        {
            int size = table.GetLength(0);
            List<Fork> forks = new List<Fork>();
            foreach (Square sq in GetEmpties(table))
            {
                Fork fk = new Fork(sq.X, sq.Y);
                for (ushort i = 1; i <= size; i++)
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

        public int N_Backtracks { get; private set; }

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
                N_Backtracks++;
            return last;
        }

        #endregion

        #region 2. the number is the one for that square

        private SquareValued[] StepOneNumber(ushort[,] table)
        {
            int size = table.GetLength(0);
            List<SquareValued> solutions = new List<SquareValued>();
            foreach (Square sq in GetEmpties(table))
            {
                List<ushort> list = new List<ushort>();
                for (ushort i = 1; i <= size; i++)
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
            int size = table.GetLength(0);
            int rank = Definitions.Rank(table);
            List<SquareValued> solution = new List<SquareValued>();
            // possibilities
            Possibility[] poss = new Possibility[size];
            for (ushort n = 0; n < size; n++)
                poss[n] = new Possibility((ushort)(n + 1), rank);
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

            public Possibility(ushort val, int rank)
            {
                Value = val;
                this.rank = rank;
            }

            #endregion

            #region value

            public ushort Value { get; private set; }

            private readonly int rank;

            #endregion

            #region positions

            private Dictionary<int, List<Square>>
                lines = new Dictionary<int, List<Square>>(),
                columns = new Dictionary<int, List<Square>>(),
                boxes = new Dictionary<int, List<Square>>();

            public void Add(ushort x, ushort y)
            {
                Square sq = new Square(x, y);
                AddToLines(sq);
                AddToColumns(sq);
                AddToBoxes(sq);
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

            private void AddToBoxes(Square sq)
            {
                int i = SquareBox.GetIndex(rank, sq);
                if (!boxes.ContainsKey(i))
                    boxes[i] = new List<Square>();
                boxes[i].Add(sq);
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
                            i_s = SquareBox.GetIndex(rank, l_solution);
                            if (boxes.ContainsKey(i_s))
                                foreach (Square sq1 in boxes[i_s])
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
                            i_s = SquareBox.GetIndex(rank, c_solution);
                            if (boxes.ContainsKey(i_s))
                                foreach (Square sq2 in boxes[i_s])
                                    if (!del.Contains(sq2))
                                        del.Add(sq2);
                            RemoveArray(del.ToArray());
                            del.Clear();
                        }
                    RemoveEmpty();
                    // 3. by boxes
                    foreach (List<Square> s_sqs in boxes.Values)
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
                RemoveArray(del, boxes);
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
                RemoveEmpty(boxes);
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

        #region 4. naked subset

        /// <summary>
        /// The largest subset size looked for by <see cref="NakedSubset"/> and
        /// <see cref="HiddenSubset"/>: pairs, triples and quads are the
        /// standard human techniques; larger subsets are rare and expensive
        /// to search for, so they are not attempted.
        /// </summary>
        private const int MAX_SUBSET_SIZE = 4;

        /// <summary>
        /// Looks for a naked subset: N cells in the same group (row, column or box)
        /// whose candidates, put together, are only N distinct values.
        /// Those N values can then be excluded from every other cell of the group;
        /// if that leaves some other cell with a single remaining candidate,
        /// that cell is the solution found by this step.
        /// (N=2 is the classic 'naked pair'; this handles any N up to <see cref="MAX_SUBSET_SIZE"/>.)
        /// </summary>
        private SquareValued[] NakedSubset(ushort[,] table, out string comment)
        {
            comment = string.Empty;
            int size = table.GetLength(0);
            int rank = Definitions.Rank(table);
            int max_n = Math.Min(MAX_SUBSET_SIZE, size - 1);
            foreach (IList<Square> group in AllGroups(size, rank))
            {
                // candidates of every empty square in the group
                List<Fork> group_forks = new List<Fork>();
                foreach (Square sq in group)
                    if (table[sq.X, sq.Y] == 0)
                        group_forks.Add(GetFork(table, sq, size));
                //
                for (int n = 2; n <= max_n; n++)
                {
                    // only cells with between 2 and n candidates can belong to an n-subset
                    List<Fork> candidates = group_forks.FindAll(f => f.N_Values >= 2 && f.N_Values <= n);
                    if (candidates.Count < n)
                        continue;
                    SquareValued[] found = FindNakedSubset(candidates, group_forks, n, out comment);
                    if (found.Length > 0)
                        return found;
                }
            }
            return new SquareValued[0];
        }

        private SquareValued[] FindNakedSubset(List<Fork> candidates, List<Fork> group_forks, int n, out string comment)
        {
            comment = string.Empty;
            int[] idx = new int[n];
            for (int i = 0; i < n; i++)
                idx[i] = i;
            do
            {
                HashSet<ushort> union = new HashSet<ushort>();
                for (int i = 0; i < n; i++)
                    foreach (ushort v in candidates[idx[i]].Values)
                        union.Add(v);
                if (union.Count == n)
                {
                    List<Fork> subset = new List<Fork>();
                    for (int i = 0; i < n; i++)
                        subset.Add(candidates[idx[i]]);
                    foreach (Fork other in group_forks)
                    {
                        if (subset.Contains(other))
                            continue;
                        List<ushort> remaining = new List<ushort>(other.Values);
                        remaining.RemoveAll(v => union.Contains(v));
                        if (remaining.Count == 1)
                        {
                            comment = "being " + string.Join(", ", subset.ConvertAll(s => new Square(s.X, s.Y).ToString()))
                                + " a locked set for '" + string.Join(" or ", union) + "'";
                            return new SquareValued[] { new SquareValued(other.X, other.Y, remaining[0]) };
                        }
                    }
                }
            }
            while (NextCombination(idx, candidates.Count));
            return new SquareValued[0];
        }

        /// <summary>
        /// Full candidate set of a single (empty) square.
        /// </summary>
        private Fork GetFork(ushort[,] table, Square sq, int size)
        {
            Fork fk = new Fork(sq.X, sq.Y);
            for (ushort v = 1; v <= size; v++)
                if (IsSolution(table, sq, v))
                    fk.Add(v);
            return fk;
        }

        /// <summary>
        /// Advances idx (indices 0..n-1, strictly increasing) to the next
        /// combination in lexicographic order; returns false once exhausted.
        /// </summary>
        private static bool NextCombination(int[] idx, int n)
        {
            int k = idx.Length;
            int i = k - 1;
            while (i >= 0 && idx[i] == n - k + i)
                i--;
            if (i < 0)
                return false;
            idx[i]++;
            for (int j = i + 1; j < k; j++)
                idx[j] = idx[j - 1] + 1;
            return true;
        }

        /// <summary>
        /// Every group of the board: its rows, its columns and its square boxes.
        /// </summary>
        private static IEnumerable<IList<Square>> AllGroups(int size, int rank)
        {
            for (ushort x = 0; x < size; x++)
                yield return RowSquares(x, size);
            for (ushort y = 0; y < size; y++)
                yield return ColumnSquares(y, size);
            for (int i = 0; i < size; i++)
                yield return SquareBox.GetElement(rank, i).Squares;
        }

        private static IList<Square> RowSquares(ushort x, int size)
        {
            List<Square> row = new List<Square>();
            for (ushort y = 0; y < size; y++)
                row.Add(new Square(x, y));
            return row;
        }

        private static IList<Square> ColumnSquares(ushort y, int size)
        {
            List<Square> column = new List<Square>();
            for (ushort x = 0; x < size; x++)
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
            int size = table.GetLength(0);
            int rank = Definitions.Rank(table);
            for (int b = 0; b < size; b++)
            {
                SquareBox box = SquareBox.GetElement(rank, b);
                for (ushort v = 1; v <= size; v++)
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
                    IList<Square> line = same_row ? RowSquares(cells[0].X, size) : ColumnSquares(cells[0].Y, size);
                    foreach (Square sq in line)
                    {
                        if (table[sq.X, sq.Y] != 0 || box.Contains(sq) || !IsSolution(table, sq, v))
                            continue;
                        List<ushort> remaining = new List<ushort>();
                        for (ushort w = 1; w <= size; w++)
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
        /// Looks at a band of Rank boxes sharing the same Rank rows (or the same
        /// Rank columns). Within the band, a candidate value must occupy exactly
        /// one of those rows/columns in each box, each on a different one (since
        /// together the boxes of the band cover those rows/columns in full).
        /// If the other boxes of the band are confined (by placed values or by
        /// their own candidates) to only Rank-1 of the Rank rows/columns between
        /// them, the remaining box is forced onto the one left over; if that
        /// leaves a single candidate cell in that box on that row/column, that
        /// cell is the solution found by this step.
        /// </summary>
        private SquareValued[] BlockInteraction(ushort[,] table, out string comment)
        {
            comment = string.Empty;
            int size = table.GetLength(0);
            int rank = Definitions.Rank(table);
            for (int by_row = 0; by_row < 2; by_row++)
            {
                bool byRow = by_row == 0;
                for (int band = 0; band < rank; band++)
                {
                    int[] box_indexes = new int[rank];
                    for (int k = 0; k < rank; k++)
                        box_indexes[k] = byRow ? (band * rank + k) : (band + k * rank);
                    for (ushort v = 1; v <= size; v++)
                    {
                        SquareValued[] found = BlockInteractionForValue(table, byRow, band, rank, box_indexes, v, out comment);
                        if (found.Length > 0)
                            return found;
                    }
                }
            }
            return new SquareValued[0];
        }

        private SquareValued[] BlockInteractionForValue(ushort[,] table, bool byRow, int band, int rank, int[] box_indexes, ushort v, out string comment)
        {
            comment = string.Empty;
            List<int>[] box_lines = new List<int>[rank];
            bool[] already_placed = new bool[rank];
            for (int bi = 0; bi < rank; bi++)
            {
                SquareBox box = SquareBox.GetElement(rank, box_indexes[bi]);
                List<int> lines = new List<int>();
                foreach (Square sq in box.Squares)
                {
                    int line_local = byRow ? (sq.X - band * rank) : (sq.Y - band * rank);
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
                        int line_local = byRow ? (sq.X - band * rank) : (sq.Y - band * rank);
                        if (!lines.Contains(line_local))
                            lines.Add(line_local);
                    }
                    if (lines.Count == 0)
                        return new SquareValued[0]; // inconsistent for this digit, nothing to deduce here
                }
                box_lines[bi] = lines;
            }
            for (int target = 0; target < rank; target++)
            {
                if (already_placed[target])
                    continue;
                HashSet<int> used_lines = new HashSet<int>();
                for (int other = 0; other < rank; other++)
                    if (other != target)
                        used_lines.UnionWith(box_lines[other]);
                if (used_lines.Count != rank - 1)
                    continue; // need exactly rank-1 of the rank lines used by the other boxes
                int remaining_line = -1;
                for (int l = 0; l < rank; l++)
                    if (!used_lines.Contains(l))
                    {
                        remaining_line = l;
                        break;
                    }
                if (remaining_line == -1 || !box_lines[target].Contains(remaining_line))
                    continue;
                // v is forced onto 'remaining_line' within the target box:
                // look for a resulting single candidate cell there.
                SquareBox target_box = SquareBox.GetElement(rank, box_indexes[target]);
                List<Square> cand_cells = new List<Square>();
                foreach (Square sq in target_box.Squares)
                {
                    if (table[sq.X, sq.Y] != 0)
                        continue;
                    int line_local = byRow ? (sq.X - band * rank) : (sq.Y - band * rank);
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

        #region 7. hidden subset

        /// <summary>
        /// Looks for a hidden subset: N values that, within the same group (row,
        /// column or box), only have candidate cells among the very same N cells.
        /// Those N cells can then have every other candidate excluded from them;
        /// if that leaves one of them with a single remaining candidate,
        /// that cell is the solution found by this step.
        /// (N=2 is the classic 'hidden pair'; this handles any N up to <see cref="MAX_SUBSET_SIZE"/>.)
        /// </summary>
        private SquareValued[] HiddenSubset(ushort[,] table, out string comment)
        {
            comment = string.Empty;
            int size = table.GetLength(0);
            int rank = Definitions.Rank(table);
            int max_n = Math.Min(MAX_SUBSET_SIZE, size - 1);
            foreach (IList<Square> group in AllGroups(size, rank))
            {
                // for every candidate value, the empty cells of the group where it can go
                Dictionary<ushort, List<Square>> value_cells = new Dictionary<ushort, List<Square>>();
                foreach (Square sq in group)
                {
                    if (table[sq.X, sq.Y] != 0)
                        continue;
                    for (ushort v = 1; v <= size; v++)
                        if (IsSolution(table, sq, v))
                        {
                            if (!value_cells.TryGetValue(v, out List<Square> list))
                                value_cells[v] = list = new List<Square>();
                            list.Add(sq);
                        }
                }
                for (int n = 2; n <= max_n; n++)
                {
                    // only values confined to between 1 and n cells can belong to an n-subset
                    List<ushort> values = new List<ushort>();
                    foreach (var kv in value_cells)
                        if (kv.Value.Count >= 1 && kv.Value.Count <= n)
                            values.Add(kv.Key);
                    if (values.Count < n)
                        continue;
                    SquareValued[] found = FindHiddenSubset(table, values, value_cells, n, size, out comment);
                    if (found.Length > 0)
                        return found;
                }
            }
            return new SquareValued[0];
        }

        private SquareValued[] FindHiddenSubset(ushort[,] table, List<ushort> values, Dictionary<ushort, List<Square>> value_cells, int n, int size, out string comment)
        {
            comment = string.Empty;
            int[] idx = new int[n];
            for (int i = 0; i < n; i++)
                idx[i] = i;
            do
            {
                HashSet<ushort> chosen = new HashSet<ushort>();
                List<Square> cells = new List<Square>();
                for (int i = 0; i < n; i++)
                {
                    chosen.Add(values[idx[i]]);
                    foreach (Square sq in value_cells[values[idx[i]]])
                        if (!cells.Contains(sq))
                            cells.Add(sq);
                }
                if (cells.Count == n)
                {
                    foreach (Square sq in cells)
                    {
                        Fork fk = GetFork(table, sq, size);
                        List<ushort> narrowed = new List<ushort>(fk.Values);
                        narrowed.RemoveAll(v => !chosen.Contains(v));
                        if (narrowed.Count == 1)
                        {
                            comment = "being '" + string.Join(" or ", chosen) + "' confined to "
                                + string.Join(", ", cells.ConvertAll(c => new Square(c.X, c.Y).ToString())) + " of the group";
                            return new SquareValued[] { new SquareValued(sq.X, sq.Y, narrowed[0]) };
                        }
                    }
                }
            }
            while (NextCombination(idx, values.Count));
            return new SquareValued[0];
        }

        #endregion

        #region 8. box line reduction

        /// <summary>
        /// Looks for a box/line reduction: a row or column where a candidate value
        /// can only go in cells that all belong to the same box.
        /// That value can then be excluded from the rest of the box, outside the row/column;
        /// if that leaves some cell with a single remaining candidate,
        /// that cell is the solution found by this step.
        /// (This is the converse of pointing pairs/triples: there the box constrains
        /// the line, here the line constrains the box.)
        /// </summary>
        private SquareValued[] BoxLineReduction(ushort[,] table, out string comment)
        {
            comment = string.Empty;
            int size = table.GetLength(0);
            int rank = Definitions.Rank(table);
            for (ushort x = 0; x < size; x++)
            {
                SquareValued[] found = BoxLineReductionForLine(table, RowSquares(x, size), true, x, rank, out comment);
                if (found.Length > 0)
                    return found;
            }
            for (ushort y = 0; y < size; y++)
            {
                SquareValued[] found = BoxLineReductionForLine(table, ColumnSquares(y, size), false, y, rank, out comment);
                if (found.Length > 0)
                    return found;
            }
            return new SquareValued[0];
        }

        private SquareValued[] BoxLineReductionForLine(ushort[,] table, IList<Square> line, bool byRow, ushort lineIndex, int rank, out string comment)
        {
            comment = string.Empty;
            int size = table.GetLength(0);
            for (ushort v = 1; v <= size; v++)
            {
                List<Square> cells = new List<Square>();
                foreach (Square sq in line)
                    if (table[sq.X, sq.Y] == 0 && IsSolution(table, sq, v))
                        cells.Add(sq);
                // at least 2 cells are needed: a single one is a hidden single, handled elsewhere
                if (cells.Count < 2)
                    continue;
                int box_index = SquareBox.GetIndex(rank, cells[0]);
                bool same_box = true;
                foreach (Square sq in cells)
                    if (SquareBox.GetIndex(rank, sq) != box_index)
                    {
                        same_box = false;
                        break;
                    }
                if (!same_box)
                    continue;
                // v is confined to this box within the line: it can be excluded
                //  from the rest of the box, outside the line.
                SquareBox box = SquareBox.GetElement(rank, box_index);
                foreach (Square sq in box.Squares)
                {
                    if (table[sq.X, sq.Y] != 0 || !IsSolution(table, sq, v))
                        continue;
                    bool in_line = byRow ? sq.X == lineIndex : sq.Y == lineIndex;
                    if (in_line)
                        continue;
                    List<ushort> remaining = new List<ushort>();
                    for (ushort w = 1; w <= size; w++)
                        if (w != v && IsSolution(table, sq, w))
                            remaining.Add(w);
                    if (remaining.Count == 1)
                    {
                        comment = "being '" + v + "' confined to " + (byRow ? "row " : "column ") + (lineIndex + 1)
                            + " within block " + (box_index + 1) + ", excluded elsewhere in the block";
                        return new SquareValued[] { new SquareValued(sq.X, sq.Y, remaining[0]) };
                    }
                }
            }
            return new SquareValued[0];
        }

        #endregion
    }


}
