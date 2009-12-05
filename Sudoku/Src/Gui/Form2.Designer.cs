namespace Sudoku
{
    partial class Form2
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.btn1 = new System.Windows.Forms.Button();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mi_file = new System.Windows.Forms.ToolStripMenuItem();
            this.mi_load = new System.Windows.Forms.ToolStripMenuItem();
            this.mi_save = new System.Windows.Forms.ToolStripMenuItem();
            this.mi_tools = new System.Windows.Forms.ToolStripMenuItem();
            this.mi_solve = new System.Windows.Forms.ToolStripMenuItem();
            this.mi_solvebrute = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mi_clear_solution = new System.Windows.Forms.ToolStripMenuItem();
            this.mi_clear = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mi_options = new System.Windows.Forms.ToolStripMenuItem();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.progressbar1 = new System.Windows.Forms.ProgressBar();
            this.background1 = new System.ComponentModel.BackgroundWorker();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.panel1 = new System.Windows.Forms.Panel();
            this.comboBox1 = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.ctBoard1 = new Sudoku.Gui.CtBoard();
            this.menuStrip1.SuspendLayout();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // btn1
            // 
            this.btn1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btn1.Location = new System.Drawing.Point(70, 3);
            this.btn1.Name = "btn1";
            this.btn1.Size = new System.Drawing.Size(58, 23);
            this.btn1.TabIndex = 0;
            this.btn1.Text = "Risolvi";
            this.btn1.UseVisualStyleBackColor = true;
            this.btn1.Click += new System.EventHandler(this.solve_Click);
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mi_file,
            this.mi_tools});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(608, 24);
            this.menuStrip1.TabIndex = 3;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // mi_file
            // 
            this.mi_file.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mi_load,
            this.mi_save});
            this.mi_file.Name = "mi_file";
            this.mi_file.Size = new System.Drawing.Size(35, 20);
            this.mi_file.Text = "File";
            // 
            // mi_load
            // 
            this.mi_load.Name = "mi_load";
            this.mi_load.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.mi_load.Size = new System.Drawing.Size(210, 22);
            this.mi_load.Text = "Apri...";
            this.mi_load.Click += new System.EventHandler(this.mi_load_Click);
            // 
            // mi_save
            // 
            this.mi_save.Name = "mi_save";
            this.mi_save.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.mi_save.Size = new System.Drawing.Size(210, 22);
            this.mi_save.Text = "Salva con nome...";
            this.mi_save.Click += new System.EventHandler(this.mi_save_Click);
            // 
            // mi_tools
            // 
            this.mi_tools.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mi_solve,
            this.mi_solvebrute,
            this.toolStripSeparator1,
            this.mi_clear_solution,
            this.mi_clear,
            this.toolStripSeparator2,
            this.mi_options});
            this.mi_tools.Name = "mi_tools";
            this.mi_tools.Size = new System.Drawing.Size(65, 20);
            this.mi_tools.Text = "Strumenti";
            // 
            // mi_solve
            // 
            this.mi_solve.Name = "mi_solve";
            this.mi_solve.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.W)));
            this.mi_solve.Size = new System.Drawing.Size(210, 22);
            this.mi_solve.Text = "Risolvi e spiega";
            this.mi_solve.Click += new System.EventHandler(this.mi_solve_Click);
            // 
            // mi_solvebrute
            // 
            this.mi_solvebrute.Name = "mi_solvebrute";
            this.mi_solvebrute.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.E)));
            this.mi_solvebrute.Size = new System.Drawing.Size(210, 22);
            this.mi_solvebrute.Text = "Risolvi di forza";
            this.mi_solvebrute.Click += new System.EventHandler(this.mi_solvebrute_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(207, 6);
            // 
            // mi_clear_solution
            // 
            this.mi_clear_solution.Name = "mi_clear_solution";
            this.mi_clear_solution.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Z)));
            this.mi_clear_solution.Size = new System.Drawing.Size(210, 22);
            this.mi_clear_solution.Text = "Cancella soluzione";
            this.mi_clear_solution.Click += new System.EventHandler(this.mi_clear_solution_Click);
            // 
            // mi_clear
            // 
            this.mi_clear.Name = "mi_clear";
            this.mi_clear.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.X)));
            this.mi_clear.Size = new System.Drawing.Size(210, 22);
            this.mi_clear.Text = "Cancella tutto";
            this.mi_clear.Click += new System.EventHandler(this.mi_clear_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(207, 6);
            // 
            // mi_options
            // 
            this.mi_options.Name = "mi_options";
            this.mi_options.Size = new System.Drawing.Size(210, 22);
            this.mi_options.Text = "Opzioni...";
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.Filter = "All files|*.*";
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.DefaultExt = "txt";
            this.saveFileDialog1.Filter = "Txt files|*.txt";
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.Location = new System.Drawing.Point(2, 74);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(333, 16);
            this.label2.TabIndex = 4;
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.Location = new System.Drawing.Point(2, 58);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(333, 16);
            this.label1.TabIndex = 3;
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // progressbar1
            // 
            this.progressbar1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.progressbar1.Location = new System.Drawing.Point(2, 33);
            this.progressbar1.Name = "progressbar1";
            this.progressbar1.Size = new System.Drawing.Size(333, 20);
            this.progressbar1.TabIndex = 2;
            // 
            // background1
            // 
            this.background1.WorkerReportsProgress = true;
            this.background1.WorkerSupportsCancellation = true;
            this.background1.DoWork += new System.ComponentModel.DoWorkEventHandler(this.background1_DoWork);
            this.background1.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.background1_RunWorkerCompleted);
            this.background1.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.background1_ProgressChanged);
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer1.Location = new System.Drawing.Point(0, 24);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.ctBoard1);
            this.splitContainer1.Panel1.Controls.Add(this.panel1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.label3);
            this.splitContainer1.Panel2.Controls.Add(this.listBox1);
            this.splitContainer1.Size = new System.Drawing.Size(608, 420);
            this.splitContainer1.SplitterDistance = 353;
            this.splitContainer1.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.comboBox1);
            this.panel1.Controls.Add(this.btn1);
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.progressbar1);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(12, 316);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(337, 94);
            this.panel1.TabIndex = 2;
            // 
            // comboBox1
            // 
            this.comboBox1.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.comboBox1.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBox1.FormattingEnabled = true;
            this.comboBox1.Items.AddRange(new object[] {
            "con spiegazione",
            "di forza"});
            this.comboBox1.Location = new System.Drawing.Point(134, 4);
            this.comboBox1.MaxDropDownItems = 20;
            this.comboBox1.Name = "comboBox1";
            this.comboBox1.Size = new System.Drawing.Size(132, 21);
            this.comboBox1.TabIndex = 1;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(3, 9);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(115, 13);
            this.label3.TabIndex = 2;
            this.label3.Text = "Soluzione passo passo";
            // 
            // listBox1
            // 
            this.listBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.listBox1.FormattingEnabled = true;
            this.listBox1.IntegralHeight = false;
            this.listBox1.Location = new System.Drawing.Point(6, 24);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(233, 386);
            this.listBox1.TabIndex = 1;
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // ctBoard1
            // 
            this.ctBoard1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.ctBoard1.BackColor = System.Drawing.SystemColors.Control;
            this.ctBoard1.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ctBoard1.Location = new System.Drawing.Point(15, 11);
            this.ctBoard1.Name = "ctBoard1";
            this.ctBoard1.Size = new System.Drawing.Size(323, 296);
            this.ctBoard1.SolutionForeColor = System.Drawing.SystemColors.HotTrack;
            this.ctBoard1.SquareBackColor = System.Drawing.SystemColors.Control;
            this.ctBoard1.SquareForeColor = System.Drawing.SystemColors.ControlText;
            this.ctBoard1.SquareMarkedBackColor = System.Drawing.SystemColors.ControlDark;
            this.ctBoard1.TabIndex = 0;
            // 
            // Form2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(608, 444);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.menuStrip1);
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(442, 369);
            this.Name = "Form2";
            this.Text = "Sudoku";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            this.splitContainer1.ResumeLayout(false);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button btn1;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mi_file;
        private System.Windows.Forms.ToolStripMenuItem mi_load;
        private System.Windows.Forms.ToolStripMenuItem mi_save;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ProgressBar progressbar1;
        private System.ComponentModel.BackgroundWorker background1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.ToolStripMenuItem mi_tools;
        private System.Windows.Forms.ToolStripMenuItem mi_clear;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ToolStripMenuItem mi_clear_solution;
        private System.Windows.Forms.ComboBox comboBox1;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Label label3;
        private Sudoku.Gui.CtBoard ctBoard1;
        private System.Windows.Forms.ToolStripMenuItem mi_solve;
        private System.Windows.Forms.ToolStripMenuItem mi_solvebrute;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem mi_options;
    }
}

