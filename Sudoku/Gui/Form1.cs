using System.Text;

namespace Sudoku
{

    public partial class Form1 : Form
    {
        #region 'ctor

        public Form1()
        {
            InitializeComponent();
            //
            Icon = Properties.Resources.sudoku1;
            //
            mi_solveExplain.Tag = typeof(ElementarSolver);
            mi_solveBruteForce.Tag = typeof(BruteForceSolver);
            //
            for (int rank = 2; rank <= 10; rank++)
            {
                ToolStripMenuItem item = new ToolStripMenuItem(rank.ToString());
                item.Tag = rank;
                item.Click += mi_rank_change_item_Click;
                mi_rank_change.DropDownItems.Add(item);
            }
            RankUpdate();
            //
            Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ctBoard.FocusFirstCell();
        }

        #endregion

        #region rank

        private void RankUpdate()
        {
            mi_rank_current.Text = "Rank " + ctBoard.Rank;
        }

        private void mi_rank_change_item_Click(object sender, EventArgs e)
        {
            if (sender is ToolStripItem item && item.Tag is int rank)
            {
                ctBoard.Rank = rank;
                RankUpdate();
                ResetStructures();
            }
        }

        #endregion

        #region solving (background task)

        private CancellationTokenSource solveCts;

        private void OnSolverProgress(SolverProgressInfo p)
        {
            progressbar1.Value = p.Percentage;
            // show the partial solution found so far: clear the previous
            //  partial values first, since some may have been undone
            //  (e.g. by brute-force backtracking) since the last update
            ctBoard.TableClearSolution();
            ctBoard.TableFillValues(p.FilledSquares);
        }

        private void FinalizeSolve(Solver slv, bool canceled)
        {
            ctBoard.TableFillValues(slv.FilledSquares);
            progressbar1.Value = 100;
            bool solved = slv.N_EmptySquares == 0;
            string outcome = solved
                ? string.Empty
                : canceled
                    ? "Canceled by user. "
                    : (slv is BruteForceSolver)
                        ? "No solution exists. "
                        : "Stuck: no further step found with this method. ";
            label1.Text = outcome + FormatTimeSpan(slv.SolvingTime);
            label2.Text = slv.N_Steps.ToString("N0") + " steps";
            //
            if (slv is ElementarSolver e_slv)
            {
                // comments
                listBox1.Items.Clear(); // this avoids multiple fillings
                string[] lines = e_slv.Comments;
                ushort[][,] tables = e_slv.History;
                int length = Math.Min(lines.Length, tables.Length);
                for (int i = 0; i < length; i++)
                    listBox1.Items.Add(new MyStep(lines[i], tables[i]));
                // attempts and backtracks
                label2.Text += ", " + e_slv.N_Attempts + " attempts, " + e_slv.N_Backtracks + " backtracks";
            }
        }

        #endregion

        static string FormatTimeSpan(TimeSpan span)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append(((int)span.TotalHours).ToString("00"));
            sb.Append(":");
            sb.Append(span.Minutes.ToString("00"));
            sb.Append(":");
            sb.Append(span.Seconds.ToString("00"));
            sb.Append(".");
            sb.Append(span.Milliseconds.ToString("000"));
            return sb.ToString();
        }

        class MyStep
        {
            #region construction

            public MyStep(string comment, ushort[,] table)
            {
                Comment = comment;
                Table = table;
            }

            #endregion

            #region property

            string comment;

            public string Comment
            {
                get
                {
                    if (comment == null)
                        return string.Empty;
                    return comment;
                }
                set { comment = value; }
            }

            public ushort[,] Table { get; set; }

            #endregion

            #region ToString

            public override string ToString()
            {
                return Comment;
            }

            #endregion

            #region trial step

            public bool IsTrial
            {
                get { return Comment.Contains("trial ["); }
            }

            #endregion
        }

        #region tools

        private void ClearSolution()
        {
            ctBoard.TableClearSolution();
            ResetStructures();
        }

        private void ResetStructures()
        {
            ctBoard.ReadOnly = false;
            progressbar1.Value = 0;
            label1.Text = label2.Text = string.Empty;
            listBox1.Items.Clear();
        }

        #endregion

        #region handlers

        private async void btnSolve_Click(object sender, EventArgs e)
        {
            if (solveCts != null)
                return;
            //
            // retrieve solver type
            Type type = null;
            if (sender is ToolStripItem)
            {
                ToolStripItem item = (ToolStripItem)sender;
                if (item.Tag is Type)
                {
                    type = item.Tag as Type;
                }
            }
            // create solver and start
            if (type != null)
            {
                ClearSolution();
                ctBoard.TableMarkAsInitial();
                //
                Solver slv = (Solver)Activator.CreateInstance(type,
                    new object[] { ctBoard.TableGet() });
                //
                if (!slv.SolveDone)
                {
                    mi_break.Enabled = true;
                    ctBoard.ReadOnly = true;
                    Cursor = Cursors.WaitCursor;
                    label1.Text = "Solving...";
                    //
                    solveCts = new CancellationTokenSource();
                    CancellationToken token = solveCts.Token;
                    IProgress<SolverProgressInfo> progress = new Progress<SolverProgressInfo>(OnSolverProgress);
                    try
                    {
                        await slv.SolveAsync(progress, token);
                    }
                    finally
                    {
                        solveCts.Dispose();
                        solveCts = null;
                    }
                    //
                    Cursor = Cursors.Default;
                    FinalizeSolve(slv, token.IsCancellationRequested);
                    mi_break.Enabled = false;
                }
            }
        }

        private void btnBreak_Click(object sender, EventArgs e)
        {
            mi_break.Enabled = false;
            //
            solveCts?.Cancel();
        }

        private void mi_load_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                ushort[,] table = Repository.Load(openFileDialog1.FileName);
                if (table != null)
                {
                    // the loaded file may be for a different rank: adapt the board first
                    ctBoard.Rank = Definitions.Rank(table);
                    RankUpdate();
                }
                ResetStructures();
                ctBoard.TableReset();
                ctBoard.TableSet(table);
            }
        }

        private void mi_save_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                Repository.Save(saveFileDialog1.FileName, ctBoard.TableGet());
        }

        private void mi_clear_Click(object sender, EventArgs e)
        {
            ctBoard.TableReset();
            ResetStructures();
        }

        private void mi_clear_solution_Click(object sender, EventArgs e)
        {
            ClearSolution();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem is MyStep)
            {
                MyStep step = listBox1.SelectedItem as MyStep;
                ctBoard.TableSet(step.Table);
            }
        }

        private void listBox1_MeasureItem(object sender, MeasureItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= listBox1.Items.Count)
                return;
            string text = listBox1.Items[e.Index].ToString();
            int width = Math.Max(1, listBox1.ClientSize.Width - SystemInformation.VerticalScrollBarWidth);
            Size size = TextRenderer.MeasureText(text, listBox1.Font, new Size(width, int.MaxValue), TextFormatFlags.WordBreak);
            e.ItemHeight = size.Height + 2;
        }

        private void listBox1_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= listBox1.Items.Count)
                return;
            MyStep step = listBox1.Items[e.Index] as MyStep;
            Color foreColor = (step != null && step.IsTrial) ? Color.Orange : e.ForeColor;
            e.DrawBackground();
            TextRenderer.DrawText(e.Graphics, listBox1.Items[e.Index].ToString(), e.Font, e.Bounds, foreColor,
                TextFormatFlags.WordBreak | TextFormatFlags.Left | TextFormatFlags.Top);
            e.DrawFocusRectangle();
        }

        private void listBox1_Resize(object sender, EventArgs e)
        {
            // OwnerDrawVariable list boxes don't re-measure items on their own
            //  when the available width changes: force it by re-adding them
            if (listBox1.Items.Count == 0)
                return;
            object[] items = new object[listBox1.Items.Count];
            listBox1.Items.CopyTo(items, 0);
            int selected = listBox1.SelectedIndex;
            listBox1.BeginUpdate();
            listBox1.Items.Clear();
            listBox1.Items.AddRange(items);
            listBox1.SelectedIndex = selected;
            listBox1.EndUpdate();
        }

        private void miTableFont_Click(object sender, EventArgs e)
        {
            fontDialog1.Font = ctBoard.Font;
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                ctBoard.Font = fontDialog1.Font;
            }
        }

        #endregion
    }

}