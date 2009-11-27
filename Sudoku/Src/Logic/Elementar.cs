using System;
using System.Text;
using System.Collections;
using System.Collections.Generic;

namespace Sudoku
{

    public class ElementarSolver : Solver
    {
        #region costruttore

        public ElementarSolver(ushort[,] table)
        {
            this.Table = table;
        }

        public ElementarSolver()
            : this(null)
        { }

        #endregion

        #region tavola

        protected override void OnTableChanged()
        {
            base.OnTableChanged();
            this.comments.Clear();
            this.attempts.Clear();
            this.n_backtrack = 0;
        }

        public override void Reset()
        {
            base.Reset();
            this.comments.Clear();
            this.attempts.Clear();
            this.n_backtrack = 0;
        }

        #endregion

        #region passo di soluzione

        public override bool Step()
        {
            if (this.N_EmptySquares == 0 || this.LastComment.EndsWith(IMPOSSIBLE))
                return false;

            // find solutions
            SquareValued[] solutions = new SquareValued[0];
            EStepType type = 0;
            int k = 0;
            while (solutions.Length == 0 && k < this.StepTypes.Length)
            {
                type = this.StepTypes[k]; // save type!
                solutions = this.MyStep(type);
                k++;
            }
            // manage solutions
            foreach (SquareValued sol in solutions)
            {
                this.empties.Remove(sol);
                this.filled.Add(sol);
                this.tbl[sol.X, sol.Y] = sol.Value;
            }
            // comment
            this.AddComment(solutions, type);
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
            Try
        }

        /// <summary>
        /// Sorted array of step types.
        /// NB: let 'Try' at end!
        /// </summary>
        private readonly EStepType[] StepTypes =
            (EStepType[])Enum.GetValues(typeof(EStepType));


        private SquareValued[] MyStep(EStepType type)
        {
            SquareValued[] array = new SquareValued[0];
            switch (type)
            {
                case EStepType.OneNumber:
                    array = this.StepOneNumber();
                    break;

                case EStepType.OneSquare:
                    array = this.StepOneSquare();
                    break;

                case EStepType.Try:
                    SquareValued candidate = this.TryNext(0);
                    while (candidate == null && this.attempts.Count > 0)
                    {
                        // back-track
                        SquareValued last_try = this.Backtrack(this.attempts[0]);
                        this.attempts.RemoveAt(0);
                        if (last_try.Value < 9)
                            candidate = this.TryNext(last_try.Value);
                    }
                    if (candidate != null)
                    {
                        array = new SquareValued[] { candidate };
                        this.attempts.Insert(0, this.filled.Count);
                    }
                    break;
            }
            return array;
        }

        #endregion

        #region commenti

        private const string IMPOSSIBLE = "impossibile continuare";

        private List<string> comments = new List<string>();

        public string[] Comments
        {
            get { return this.comments.ToArray(); }
        }

        public string LastComment
        {
            get
            {
                if (this.comments.Count == 0)
                    return string.Empty;
                return this.comments[this.comments.Count - 1];
            }
        }

        private void AddComment(SquareValued[] squares, EStepType type)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(this.comments.Count + 1);
            sb.Append(". ");
            if (squares.Length == 0)
                sb.Append(IMPOSSIBLE);
            else
            {
                foreach (SquareValued sq in squares)
                    sb.Append(sq).Append(" ");
                switch (type)
                {
                    case EStepType.OneNumber: sb.Append("unico numero");
                        break;
                    case EStepType.OneSquare: sb.Append("caselle forzate");
                        break;
                    case EStepType.Try: sb.Append("tentativo");
                        break;
                }
            }
            this.comments.Add(sb.ToString());
        }

        #endregion

        #region 1. tentativi

        private class Fork : Square, IComparable<Fork>
        {
            #region costruttore

            public Fork(ushort x, ushort y)
                : base(x, y)
            { }

            #endregion

            #region possibilità

            List<ushort> values = new List<ushort>();

            public ushort[] Values
            {
                get { return this.values.ToArray(); }
            }

            public int N_Values
            {
                get { return this.values.Count; }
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
                int c = this.values.Count.CompareTo(other.values.Count);
                if (c != 0)
                    return c;
                c = this.X.CompareTo(other.X);
                if (c != 0)
                    return c;
                return this.Y.CompareTo(other.Y);
            }

            #endregion

            #region ToString

            public override string ToString()
            {
                StringBuilder sb = new StringBuilder(base.ToString());
                foreach (ushort val in values)
                {
                    sb.Append(" ").Append(val);
                }
                return sb.ToString();
            }
            
            #endregion
        }

        [Obsolete("Don't use: this.empties is not sorted!", true)]
        private Fork GetForkFrom(ushort x, short y)
        {
            Fork fk = null;
            foreach (Square sq in this.empties)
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
                    this.tbl[fk.X, fk.Y] = i;
                    if (Definitions.TableIsLegal(this.tbl))
                        fk.Add(i);
                    this.tbl[fk.X, fk.Y] = 0;
                }
            }
            return fk;
        }

        private Fork[] GetForks()
        {
            List<Fork> forks = new List<Fork>();
            foreach (Square sq in this.empties)
            {
                Fork fk = new Fork(sq.X, sq.Y);
                for (ushort i = 1; i <= 9; i++)
                {
                    this.tbl[sq.X, sq.Y] = i;
                    if (Definitions.TableIsLegal(this.tbl))
                        fk.Add(i);
                    this.tbl[sq.X, sq.Y] = 0;
                }
                if (fk.N_Values > 0)
                    forks.Add(fk);
            }
            forks.Sort();
            return forks.ToArray();
        }

        private List<int> attempts = new List<int>();

        public int N_Attempts
        {
            get { return this.attempts.Count; }
        }

        private SquareValued TryNext(ushort min)
        {
            Fork[] forks = this.GetForks();
            if (forks.Length > 0)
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
            get { return this.n_backtrack; }
        }

        private SquareValued Backtrack(int pos)
        {
            SquareValued last = null;
            while (this.filled.Count > pos)
            {
                last = this.filled[this.filled.Count - 1];
                this.filled.RemoveAt(this.filled.Count - 1);
                this.empties.Insert(0, new Square(last.X, last.Y));
                this.tbl[last.X, last.Y] = 0;
            }
            if (last != null)
                this.n_backtrack++;
            return last;
        }

        #endregion

        #region 2. numero unico in una certa casella

        private SquareValued[] StepOneNumber()
        {
            List<SquareValued> solutions = new List<SquareValued>();
            foreach (Square sq in this.empties)
            {
                List<ushort> list = new List<ushort>();
                for (ushort i = 1; i <= 9; i++)
                {
                    this.tbl[sq.X, sq.Y] = i;
                    if (Definitions.TableIsLegal(this.tbl))
                        list.Add(i);
                    this.tbl[sq.X, sq.Y] = 0;
                }
                if (list.Count == 1)
                {
                    solutions.Add(new SquareValued(sq.X, sq.Y, list[0]));
                    // fatto un passo
                    break;
                }
            }
            return solutions.ToArray();
        }

        #endregion

        #region 3. casella obbligata per un certo numero

        private SquareValued[] StepOneSquare()
        {
            List<SquareValued> solution = new List<SquareValued>();
            // possibilità
            Possibility[] poss = new Possibility[9];
            for (ushort n = 0; n < 9; n++)
                poss[n] = new Possibility((ushort)(n + 1));
            // ciclo
            uint n_added = 0;
            foreach (Possibility p in poss)
            {
                // cerco i valori possibili
                foreach (Square sq in this.empties)
                {
                    this.tbl[sq.X, sq.Y] = p.Value;
                    if (Definitions.TableIsLegal(this.tbl))
                        p.Add(sq.X, sq.Y);
                    this.tbl[sq.X, sq.Y] = 0;
                }
                // ho le soluzioni
                foreach (Square sq1 in p.GetFilledSquares())
                {
                    solution.Add(new SquareValued(sq1.X, sq1.Y, p.Value));
                    n_added++;
                }
                // fatto un passo
                if (n_added > 0)
                    break;
            }
            // ok
            return solution.ToArray();
        }

        class Possibility
        {
            #region costruttore

            public Possibility(ushort val)
            {
                this.Value = val;
            }

            #endregion

            #region valore

            private ushort val;

            public ushort Value
            {
                get { return this.val; }
                private set { this.val = value; }
            }

            #endregion

            #region posizioni

            private Dictionary<int, List<Square>>
                lines = new Dictionary<int, List<Square>>(),
                columns = new Dictionary<int, List<Square>>(),
                sq33s = new Dictionary<int, List<Square>>();

            public void Add(ushort x, ushort y)
            {
                Square sq = new Square(x, y);
                this.AddToLines(sq);
                this.AddToColumns(sq);
                this.AddToSquare3s(sq);
            }

            private void AddToLines(Square sq)
            {
                if (!this.lines.ContainsKey(sq.X))
                    this.lines[sq.X] = new List<Square>();
                this.lines[sq.X].Add(sq);
            }

            private void AddToColumns(Square sq)
            {
                if (!this.columns.ContainsKey(sq.Y))
                    this.columns[sq.Y] = new List<Square>();
                this.columns[sq.Y].Add(sq);
            }

            private void AddToSquare3s(Square sq)
            {
                for (int i = 0; i < 9; i++)
                    if (Square3x3.GetElement(i).Contains(sq))
                    {
                        if (!this.sq33s.ContainsKey(i))
                            this.sq33s[i] = new List<Square>();
                        this.sq33s[i].Add(sq);

                        break;
                    }
            }

            private List<Square> filled = new List<Square>();

            public Square[] GetFilledSquares()
            {
                this.Reduction();
                return this.filled.ToArray();
            }

            private void Reduction()
            {
                int n_reductions, i_s;
                List<Square> del = new List<Square>();
                do
                {
                    n_reductions = 0;
                    // 1. per righe
                    foreach (List<Square> l_sqs in this.lines.Values)
                        if (l_sqs.Count == 1)
                        {
                            // soluzione
                            Square l_solution = l_sqs[0];
                            this.filled.Add(l_solution);
                            n_reductions++;
                            // rimozione caselle
                            del.AddRange(this.columns[l_solution.Y]);
                            i_s = Square3x3.GetIndex(l_solution);
                            if (this.sq33s.ContainsKey(i_s))
                                foreach (Square sq1 in this.sq33s[i_s])
                                    if (!del.Contains(sq1))
                                        del.Add(sq1);
                            this.RemoveArray(del.ToArray());
                            del.Clear();
                        }
                    this.RemoveEmpty();
                    // 2. per colonne
                    foreach (List<Square> c_sqs in this.columns.Values)
                        if (c_sqs.Count == 1)
                        {
                            // soluzione
                            Square c_solution = c_sqs[0];
                            this.filled.Add(c_solution);
                            n_reductions++;
                            // rimozione caselle
                            del.AddRange(this.lines[c_solution.X]);
                            i_s = Square3x3.GetIndex(c_solution);
                            if (this.sq33s.ContainsKey(i_s))
                                foreach (Square sq2 in this.sq33s[i_s])
                                    if (!del.Contains(sq2))
                                        del.Add(sq2);
                            this.RemoveArray(del.ToArray());
                            del.Clear();
                        }
                    this.RemoveEmpty();
                    // 3. per riquadri
                    foreach (List<Square> s_sqs in this.sq33s.Values)
                        if (s_sqs.Count == 1)
                        {
                            // soluzione
                            Square s_solution = s_sqs[0];
                            this.filled.Add(s_solution);
                            n_reductions++;
                            // rimozione caselle
                            del.AddRange(this.lines[s_solution.X]);
                            foreach (Square sq3 in this.columns[s_solution.Y])
                                if (!del.Contains(sq3))
                                    del.Add(sq3);
                            this.RemoveArray(del.ToArray());
                            del.Clear();
                        }
                    this.RemoveEmpty();
                }
                while (n_reductions > 0);
            }

            private void RemoveArray(Square[] del)
            {
                RemoveArray(del, this.lines);
                RemoveArray(del, this.columns);
                RemoveArray(del, this.sq33s);
            }

            private static void RemoveArray(Square[] del, Dictionary<int, List<Square>> map)
            {
                foreach (List<Square> list in map.Values)
                    foreach (Square d in del)
                        list.Remove(d);
            }

            private void RemoveEmpty()
            {
                RemoveEmpty(this.lines);
                RemoveEmpty(this.columns);
                RemoveEmpty(this.sq33s);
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
    }


}