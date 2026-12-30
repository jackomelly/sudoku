namespace Sudoku
{
    partial class Form1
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
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mi_file = new System.Windows.Forms.ToolStripMenuItem();
            this.mi_load = new System.Windows.Forms.ToolStripMenuItem();
            this.mi_save = new System.Windows.Forms.ToolStripMenuItem();
            this.mi_rank = new System.Windows.Forms.ToolStripMenuItem();
            this.mi_rank_current = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.mi_rank_change = new System.Windows.Forms.ToolStripMenuItem();
            this.mi_tools = new System.Windows.Forms.ToolStripMenuItem();
            this.mi_solveExplain = new System.Windows.Forms.ToolStripMenuItem();
            this.mi_solveBruteForce = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.mi_break = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.mi_clear_solution = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.mi_clear = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.mi_options = new System.Windows.Forms.ToolStripMenuItem();
            this.miFontTable = new System.Windows.Forms.ToolStripMenuItem();
            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.label1 = new System.Windows.Forms.Label();
            this.progressbar1 = new System.Windows.Forms.ProgressBar();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.listBox1 = new System.Windows.Forms.ListBox();
            this.fontDialog1 = new System.Windows.Forms.FontDialog();
            this.ctBoard = new Sudoku.Gui.CtBoardGrid();
            this.menuStrip1.SuspendLayout();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mi_file,
            this.mi_rank,
            this.mi_tools});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(616, 24);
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
            this.mi_load.Size = new System.Drawing.Size(167, 22);
            this.mi_load.Text = "Open...";
            this.mi_load.Click += new System.EventHandler(this.mi_load_Click);
            // 
            // mi_save
            // 
            this.mi_save.Name = "mi_save";
            this.mi_save.Size = new System.Drawing.Size(167, 22);
            this.mi_save.Text = "Save as...";
            this.mi_save.Click += new System.EventHandler(this.mi_save_Click);
            // 
            // mi_rank
            // 
            this.mi_rank.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mi_rank_current,
            this.toolStripSeparator5,
            this.mi_rank_change});
            this.mi_rank.Name = "mi_rank";
            this.mi_rank.Size = new System.Drawing.Size(45, 20);
            this.mi_rank.Text = "Rank";
            // 
            // mi_rank_current
            // 
            this.mi_rank_current.Enabled = false;
            this.mi_rank_current.Name = "mi_rank_current";
            this.mi_rank_current.Size = new System.Drawing.Size(177, 22);
            this.mi_rank_current.Text = "Rank 3";
            // 
            // toolStripSeparator5
            // 
            this.toolStripSeparator5.Name = "toolStripSeparator5";
            this.toolStripSeparator5.Size = new System.Drawing.Size(174, 6);
            // 
            // mi_rank_change
            // 
            this.mi_rank_change.Name = "mi_rank_change";
            this.mi_rank_change.Size = new System.Drawing.Size(177, 22);
            this.mi_rank_change.Text = "Change";
            // 
            // mi_tools
            // 
            this.mi_tools.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mi_solveExplain,
            this.mi_solveBruteForce,
            this.toolStripSeparator3,
            this.mi_break,
            this.toolStripSeparator2,
            this.mi_clear_solution,
            this.toolStripSeparator1,
            this.mi_clear,
            this.toolStripSeparator4,
            this.mi_options});
            this.mi_tools.Name = "mi_tools";
            this.mi_tools.Size = new System.Drawing.Size(66, 20);
            this.mi_tools.Text = "Tools";
            // 
            // mi_solveExplain
            // 
            this.mi_solveExplain.Name = "mi_solveExplain";
            this.mi_solveExplain.Size = new System.Drawing.Size(177, 22);
            this.mi_solveExplain.Text = "Solve and explain";
            this.mi_solveExplain.Click += new System.EventHandler(this.btnSolve_Click);
            // 
            // mi_solveBruteForce
            // 
            this.mi_solveBruteForce.Name = "mi_solveBruteForce";
            this.mi_solveBruteForce.Size = new System.Drawing.Size(177, 22);
            this.mi_solveBruteForce.Text = "Solve (brute force)";
            this.mi_solveBruteForce.Click += new System.EventHandler(this.btnSolve_Click);
            // 
            // toolStripSeparator3
            // 
            this.toolStripSeparator3.Name = "toolStripSeparator3";
            this.toolStripSeparator3.Size = new System.Drawing.Size(174, 6);
            // 
            // mi_break
            // 
            this.mi_break.Enabled = false;
            this.mi_break.Name = "mi_break";
            this.mi_break.Size = new System.Drawing.Size(177, 22);
            this.mi_break.Text = "Break";
            this.mi_break.Click += new System.EventHandler(this.btnBreak_Click);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(174, 6);
            // 
            // mi_clear_solution
            // 
            this.mi_clear_solution.Name = "mi_clear_solution";
            this.mi_clear_solution.Size = new System.Drawing.Size(177, 22);
            this.mi_clear_solution.Text = "Clear solution";
            this.mi_clear_solution.Click += new System.EventHandler(this.mi_clear_solution_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(174, 6);
            // 
            // mi_clear
            // 
            this.mi_clear.Name = "mi_clear";
            this.mi_clear.Size = new System.Drawing.Size(177, 22);
            this.mi_clear.Text = "Clear board";
            this.mi_clear.Click += new System.EventHandler(this.mi_clear_Click);
            // 
            // toolStripSeparator4
            // 
            this.toolStripSeparator4.Name = "toolStripSeparator4";
            this.toolStripSeparator4.Size = new System.Drawing.Size(174, 6);
            // 
            // mi_options
            // 
            this.mi_options.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.miFontTable});
            this.mi_options.Name = "mi_options";
            this.mi_options.Size = new System.Drawing.Size(177, 22);
            this.mi_options.Text = "Options";
            // 
            // miFontTable
            // 
            this.miFontTable.Name = "miFontTable";
            this.miFontTable.Size = new System.Drawing.Size(144, 22);
            this.miFontTable.Text = "Board font...";
            this.miFontTable.Click += new System.EventHandler(this.miTableFont_Click);
            // 
            // openFileDialog1
            // 
            this.openFileDialog1.Filter = "All files|*.*";
            // 
            // saveFileDialog1
            // 
            this.saveFileDialog1.DefaultExt = "md";
            this.saveFileDialog1.Filter = "Markdown files|*.md";
            // 
            // label1
            // 
            this.label1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.label1.Location = new System.Drawing.Point(2, 28);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(379, 17);
            this.label1.TabIndex = 3;
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // progressbar1
            // 
            this.progressbar1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.progressbar1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.progressbar1.ForeColor = System.Drawing.Color.Black;
            this.progressbar1.Location = new System.Drawing.Point(2, 5);
            this.progressbar1.Name = "progressbar1";
            this.progressbar1.Size = new System.Drawing.Size(378, 18);
            this.progressbar1.TabIndex = 2;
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
            this.splitContainer1.Panel1.Controls.Add(this.panel1);
            this.splitContainer1.Panel1.Controls.Add(this.ctBoard);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.label3);
            this.splitContainer1.Panel2.Controls.Add(this.listBox1);
            this.splitContainer1.Size = new System.Drawing.Size(616, 428);
            this.splitContainer1.SplitterDistance = 395;
            this.splitContainer1.TabIndex = 0;
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.progressbar1);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(8, 350);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(383, 68);
            this.panel1.TabIndex = 2;
            // 
            // label2
            // 
            this.label2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.label2.Location = new System.Drawing.Point(2, 45);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(379, 17);
            this.label2.TabIndex = 4;
            this.label2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(3, 8);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(119, 12);
            this.label3.TabIndex = 2;
            this.label3.Text = "Step-by-step solution";
            // 
            // listBox1
            // 
            this.listBox1.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.listBox1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(43)))), ((int)(((byte)(43)))));
            this.listBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.listBox1.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawVariable;
            this.listBox1.FormattingEnabled = true;
            this.listBox1.IntegralHeight = false;
            this.listBox1.Location = new System.Drawing.Point(6, 22);
            this.listBox1.Name = "listBox1";
            this.listBox1.Size = new System.Drawing.Size(203, 396);
            this.listBox1.TabIndex = 1;
            this.listBox1.DrawItem += new System.Windows.Forms.DrawItemEventHandler(this.listBox1_DrawItem);
            this.listBox1.MeasureItem += new System.Windows.Forms.MeasureItemEventHandler(this.listBox1_MeasureItem);
            this.listBox1.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            this.listBox1.Resize += new System.EventHandler(this.listBox1_Resize);
            // 
            // ctBoard
            // 
            this.ctBoard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.ctBoard.Font = new System.Drawing.Font("Verdana", 17F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ctBoard.Location = new System.Drawing.Point(11, 10);
            this.ctBoard.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            this.ctBoard.Name = "ctBoard";
            this.ctBoard.Size = new System.Drawing.Size(376, 334);
            this.ctBoard.TabIndex = 0;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(43)))), ((int)(((byte)(43)))), ((int)(((byte)(43)))));
            this.ClientSize = new System.Drawing.Size(616, 452);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Verdana", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(192)))));
            this.MainMenuStrip = this.menuStrip1;
            this.MinimumSize = new System.Drawing.Size(442, 343);
            this.Name = "Form1";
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

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mi_file;
        private System.Windows.Forms.ToolStripMenuItem mi_load;
        private System.Windows.Forms.ToolStripMenuItem mi_save;
        private System.Windows.Forms.ToolStripMenuItem mi_rank;
        private System.Windows.Forms.ToolStripMenuItem mi_rank_current;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripMenuItem mi_rank_change;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.ProgressBar progressbar1;
        private System.Windows.Forms.Label label1;
        private Sudoku.Gui.CtBoardGrid ctBoard;
        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.ToolStripMenuItem mi_tools;
        private System.Windows.Forms.ToolStripMenuItem mi_clear;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ToolStripMenuItem mi_clear_solution;
        private System.Windows.Forms.ListBox listBox1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mi_solveExplain;
        private System.Windows.Forms.ToolStripMenuItem mi_solveBruteForce;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripMenuItem mi_break;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripMenuItem mi_options;
        private System.Windows.Forms.ToolStripMenuItem miFontTable;
        private System.Windows.Forms.FontDialog fontDialog1;
    }
}

