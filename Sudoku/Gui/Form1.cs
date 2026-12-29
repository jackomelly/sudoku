using System.ComponentModel;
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
            mi_solveExplain.Tag = typeof(MyElementar);
            mi_solveBruteForce.Tag = typeof(MyBruteForce);
            //
            Load += Form1_Load;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            ctBoard.FocusFirstCell();
        }

        #endregion

        #region solvers

        class MyBruteForce : BruteForceSolver
        {
            #region construction

            private BackgroundWorker bkgr;

            public MyBruteForce(BackgroundWorker bkgr, ushort[,] table)
                : base(table)
            {
                this.bkgr = bkgr;
            }

            #endregion

            #region update

            private int counter = 0;
            private const int PERIOD = 1000;

            protected override void ReportProgress(ref bool cancel)
            {
                /* * *
                 * NB: the update runs only every so many calculation steps.
                 *  this avoids overloading the GUI, because crossing over
                 *   to the other thread only happens every so many calculation steps
                 */

                if (ProgressPercentage == 100
                    || counter > PERIOD)
                {
                    // reset
                    counter = 0;
                    // report progress
                    bkgr.ReportProgress(ProgressPercentage);
                    // has cancellation been requested?
                    cancel = bkgr.CancellationPending;
                }
                // increment
                counter++;
            }

            #endregion
        }

        class MyElementar : ElementarSolver
        {
            #region construction

            private BackgroundWorker bkgr;

            public MyElementar(BackgroundWorker bkgr, ushort[,] table)
                : base(table)
            {
                this.bkgr = bkgr;
            }

            #endregion

            #region update

            private int counter = 0;
            private const int PERIOD = 25;

            protected override void ReportProgress(ref bool cancel)
            {
                /* * *
                 * NB: the update runs only every so many calculation steps.
                 *  this avoids overloading the GUI, because crossing over
                 *   to the other thread only happens every so many calculation steps
                 */

                if (ProgressPercentage == 100
                    || counter > PERIOD)
                {
                    // reset
                    counter = 0;
                    // report progress
                    bkgr.ReportProgress(ProgressPercentage);
                    // has cancellation been requested?
                    cancel = bkgr.CancellationPending;
                }
                // increment
                counter++;
            }

            #endregion
        }

        #endregion

        #region background

        private void background1_DoWork(object sender, DoWorkEventArgs e)
        {
            if (e.Argument is Solver)
            {
                (e.Argument as Solver).Solve();
                e.Result = e.Argument;
            }
        }

        private void background1_ProgressChanged(object sender, ProgressChangedEventArgs e)
        {
            progressbar1.Value = e.ProgressPercentage;
        }

        private void background1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Result is Solver)
            {
                Solver slv = e.Result as Solver;
                ctBoard.TableFillValues(slv.FilledSquares);
                progressbar1.Value = 100;
                bool solved = slv.N_EmptySquares == 0;
                string outcome = solved
                    ? string.Empty
                    : (slv is BruteForceSolver)
                        ? "No solution exists. "
                        : "Stuck: no further step found with this method. ";
                label1.Text = outcome + FormatTimeSpan(slv.SolvingTime);
                label2.Text = slv.N_Steps.ToString("N0") + " steps";
            }
            if (e.Result is ElementarSolver)
            {
                ElementarSolver e_slv = e.Result as ElementarSolver;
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
            mi_break.Enabled = false;
        }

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

            ushort[,] table;

            public ushort[,] Table
            {
                get
                {
                    if (table == null)
                    {
                        table = new ushort[9, 9];
                    }
                    return table;
                }
                set { table = value; }
            }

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

        #endregion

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

        private void btnSolve_Click(object sender, EventArgs e)
        {
            if (!background1.IsBusy)
            {
                mi_break.Enabled = true;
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
                        new object[] { background1, ctBoard.TableGet() });
                    //
                    if (!slv.SolveDone)
                    {
                        ctBoard.ReadOnly = true;
                        background1.RunWorkerAsync(slv);
                    }
                }
            }
        }

        private void btnBreak_Click(object sender, EventArgs e)
        {
            mi_break.Enabled = false;
            //
            background1.CancelAsync();
        }

        private void mi_load_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                ResetStructures();
                ctBoard.TableReset();
                ctBoard.TableSet(
                    Repository.Load(openFileDialog1.FileName));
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
            e.ItemHeight = listBox1.Font.Height + 2;
        }

        private void listBox1_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= listBox1.Items.Count)
                return;
            MyStep step = listBox1.Items[e.Index] as MyStep;
            Color foreColor = (step != null && step.IsTrial) ? Color.Orange : e.ForeColor;
            e.DrawBackground();
            using (SolidBrush brush = new SolidBrush(foreColor))
                e.Graphics.DrawString(listBox1.Items[e.Index].ToString(), e.Font, brush, e.Bounds);
            e.DrawFocusRectangle();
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