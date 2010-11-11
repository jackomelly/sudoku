using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Sudoku
{

    public partial class Form1 : Form
    {
        #region 'ctor

        public Form1()
        {
            this.InitializeComponent();
            //
            this.Icon = Properties.Resources.sudoku1;
            //
            this.mi_solveExplain.Tag = typeof(MyElementar);
            this.mi_solveBruteForce.Tag = typeof(MyBruteForce);
        }

        #endregion

        #region solvers

        class MyBruteForce : BruteForceSolver
        {
            #region costruzione

            private BackgroundWorker bkgr;

            public MyBruteForce(BackgroundWorker bkgr, ushort[,] table)
                : base(table)
            {
                this.bkgr = bkgr;
            }

            #endregion

            #region aggiornamento

            private int counter = 0;
            private const int PERIOD = 1000;

            protected override void ReportProgress(ref bool cancel)
            {
                /* * *
                 * NB: eseguo l'aggiornamento ogni tot passi di calcolo.
                 *  così evito di sovraccaricare la GUI, perché l'attraversamento
                 *   tra un thread e l'altro avviene solo ogni tot passi di calcolo
                 */

                if (this.ProgressPercentage == 100
                    || this.counter > PERIOD)
                {
                    // reset
                    this.counter = 0;
                    // riporto il progresso
                    this.bkgr.ReportProgress(this.ProgressPercentage);
                    // è stata richiesta la cancellazione?
                    cancel = this.bkgr.CancellationPending;
                }
                // incremento
                this.counter++;
            }

            #endregion
        }

        class MyElementar : ElementarSolver
        {
            #region costruzione

            private BackgroundWorker bkgr;

            public MyElementar(BackgroundWorker bkgr, ushort[,] table)
                : base(table)
            {
                this.bkgr = bkgr;
            }

            #endregion

            #region aggiornamento

            private int counter = 0;
            private const int PERIOD = 25;

            protected override void ReportProgress(ref bool cancel)
            {
                /* * *
                 * NB: eseguo l'aggiornamento ogni tot passi di calcolo.
                 *  così evito di sovraccaricare la GUI, perché l'attraversamento
                 *   tra un thread e l'altro avviene solo ogni tot passi di calcolo
                 */

                if (this.ProgressPercentage == 100
                    || this.counter > PERIOD)
                {
                    // reset
                    this.counter = 0;
                    // riporto il progresso
                    this.bkgr.ReportProgress(this.ProgressPercentage);
                    // è stata richiesta la cancellazione?
                    cancel = this.bkgr.CancellationPending;
                }
                // incremento
                this.counter++;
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
            this.progressbar1.Value = e.ProgressPercentage;
        }

        private void background1_RunWorkerCompleted(object sender, RunWorkerCompletedEventArgs e)
        {
            if (e.Result is Solver)
            {
                Solver slv = e.Result as Solver;
                this.ctBoard.TableFillValues(slv.FilledSquares);
                this.label1.Text = FormatTimeSpan(slv.SolvingTime);
                this.label2.Text = slv.N_Steps.ToString("N0") + " passi";
            }
            if (e.Result is ElementarSolver)
            {
                ElementarSolver e_slv = e.Result as ElementarSolver;
                // commenti
                this.listBox1.Items.Clear(); // così evito riempimenti multipli
                string[] lines = e_slv.Comments;
                ushort[][,] tables = e_slv.History;
                int length = Math.Min(lines.Length, tables.Length);
                for (int i = 0; i < length; i++)
                    this.listBox1.Items.Add(new MyStep(lines[i], tables[i]));
                // tentativi e backtrack
                this.label2.Text += ", " + e_slv.N_Attempts + " tentativi, " + e_slv.N_Backtracks + " backtrack";
            }
            this.mi_break.Enabled = false;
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
            #region costruzione

            public MyStep(string comment, ushort[,] table)
            {
                this.Comment = comment;
                this.Table = table;
            }

            #endregion

            #region property

            string comment;

            public string Comment
            {
                get
                {
                    if (this.comment == null)
                        return string.Empty;
                    return this.comment;
                }
                set { this.comment = value; }
            }

            ushort[,] table;

            public ushort[,] Table
            {
                get
                {
                    if (this.table == null)
                    {
                        this.table = new ushort[9, 9];
                    }
                    return this.table;
                }
                set { this.table = value; }
            }

            #endregion

            #region ToString

            public override string ToString()
            {
                return this.Comment;
            }

            #endregion
        }

        #endregion

        #region tools

        private void ClearSolution()
        {
            this.ctBoard.TableClearSolution();
            this.ResetStructures();
        }

        private void ResetStructures()
        {
            this.ctBoard.ReadOnly = false;
            this.progressbar1.Value = 0;
            this.label1.Text = this.label2.Text = string.Empty;
            this.listBox1.Items.Clear();
        }

        #endregion

        #region handlers

        private void btnSolve_Click(object sender, EventArgs e)
        {
            if (!this.background1.IsBusy)
            {
                this.mi_break.Enabled = true;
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
                    this.ClearSolution();
                    this.ctBoard.TableMarkAsInitial();
                    //
                    Solver slv = (Solver)Activator.CreateInstance(type,
                        new object[] { this.background1, this.ctBoard.TableGet() });
                    //
                    if (!slv.SolveDone)
                    {
                        this.ctBoard.ReadOnly = true;
                        this.background1.RunWorkerAsync(slv);
                    }
                }
            }
        }

        private void btnBreak_Click(object sender, EventArgs e)
        {
            this.mi_break.Enabled = false;
            //
            this.background1.CancelAsync();
        }

        private void mi_load_Click(object sender, EventArgs e)
        {
            if (this.openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                this.ResetStructures();
                this.ctBoard.TableReset();
                this.ctBoard.TableSet(
                    Repository.Load(this.openFileDialog1.FileName));
            }
        }

        private void mi_save_Click(object sender, EventArgs e)
        {
            if (this.saveFileDialog1.ShowDialog() == DialogResult.OK)
                Repository.Save(this.saveFileDialog1.FileName, this.ctBoard.TableGet());
        }

        private void mi_clear_Click(object sender, EventArgs e)
        {
            this.ctBoard.TableReset();
            this.ResetStructures();
        }

        private void mi_clear_solution_Click(object sender, EventArgs e)
        {
            this.ClearSolution();
        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.listBox1.SelectedItem is MyStep)
            {
                MyStep step = this.listBox1.SelectedItem as MyStep;
                this.ctBoard.TableSet(step.Table);
            }
        }

        private void miTableFont_Click(object sender, EventArgs e)
        {
            this.fontDialog1.Font = this.ctBoard.Font;
            if (this.fontDialog1.ShowDialog() == DialogResult.OK)
            {
                this.ctBoard.Font = this.fontDialog1.Font;
            }
        }

        #endregion
    }

}