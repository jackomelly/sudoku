using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Sudoku
{

    public partial class Form2 : Form
    {
        #region costruttore

        public Form2()
        {
            InitializeComponent();

            this.Icon = Properties.Resources.sudoku1;

            this.comboBox1.SelectedIndex = 0;
        }

        #endregion

        #region solutori

        private Solver solver = null;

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

        private Solver GetSolver()
        {
            if (this.solver == null)
            {
                // segnalo la posizione come iniziale
                this.ctBoard1.MarkCellsAsInitial();
                // ricavo il solutore
                switch (this.comboBox1.SelectedIndex)
                {
                    case 0:
                        this.solver = new MyElementar(this.background1, this.ctBoard1.Table);
                        break;
                    case 1:
                        this.solver = new MyBruteForce(this.background1, this.ctBoard1.Table);
                        break;
                }
            }
            else
            {
                if (this.solver is MyElementar)
                {
                    if (this.comboBox1.SelectedIndex == 1)
                    {
                        // --> forza bruta
                        this.ClearSolution();
                        this.solver = new MyBruteForce(this.background1, this.ctBoard1.Table);
                    }
                }
                else if (this.solver is MyBruteForce)
                {
                    if (this.comboBox1.SelectedIndex == 0)
                    {
                        // --> elementare
                        this.ClearSolution();
                        this.solver = new MyElementar(this.background1, this.ctBoard1.Table);
                    }
                }
            }
            return this.solver;
        }

        private void ClearSolution()
        {
            this.ctBoard1.ClearSolution();
            this.ResetStructures();
        }

        #endregion

        #region risolvi

        private const string SOLVE = "Risolvi", STOP = "Arresta";

        private void solve_Click(object sender, EventArgs e)
        {
            if (this.background1.IsBusy)
            {
                this.background1.CancelAsync();
                this.btn1.Text = SOLVE;
            }
            else
            {
                Solver slv = this.GetSolver();
                if (!slv.SolveDone)
                {
                    this.btn1.Text = STOP;
                    this.ctBoard1.ReadOnly = true;
                    this.background1.RunWorkerAsync(slv);
                }
            }
        }

        private void mi_solve_Click(object sender, EventArgs e)
        {
            this.comboBox1.SelectedIndex = 0;
            this.solve_Click(sender, e);
        }

        private void mi_solvebrute_Click(object sender, EventArgs e)
        {
            this.comboBox1.SelectedIndex = 1;
            this.solve_Click(sender, e);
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
                this.ctBoard1.FillSolution(slv.FilledSquares);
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
                    this.listBox1.Items.Insert(0, new MyStep(lines[i], tables[i]));
                // tentativi e backtrack
                this.label2.Text += ", " + e_slv.N_Attempts + " tentativi, " + e_slv.N_Backtracks + " backtrack";
            }
            this.btn1.Text = SOLVE;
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
                        return new ushort[9, 9];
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

        #region rivedere la soluzione

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (this.listBox1.SelectedItem is MyStep)
            {
                MyStep step = this.listBox1.SelectedItem as MyStep;
                this.ctBoard1.Table = step.Table;
            }
        }

        #endregion

        #region menu

        private void mi_load_Click(object sender, EventArgs e)
        {
            if (this.openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                this.ResetStructures();
                this.ctBoard1.ClearTable();
                this.ctBoard1.Table =
                    Repository.Load(this.openFileDialog1.FileName);
            }
        }

        private void mi_save_Click(object sender, EventArgs e)
        {
            if (this.saveFileDialog1.ShowDialog() == DialogResult.OK)
                Repository.Save(this.saveFileDialog1.FileName, this.ctBoard1.Table);
        }

        private void mi_clear_Click(object sender, EventArgs e)
        {
            this.ctBoard1.ClearTable();
            this.ResetStructures();
        }

        private void mi_clear_solution_Click(object sender, EventArgs e)
        {
            this.ClearSolution();
        }

        void ResetStructures()
        {
            this.solver = null;
            this.ctBoard1.ReadOnly = false;
            this.btn1.Text = SOLVE;
            this.progressbar1.Value = 0;
            this.label1.Text = this.label2.Text = string.Empty;
            this.listBox1.Items.Clear();
        }

        #endregion
    }

}