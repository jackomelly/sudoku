namespace Sudoku.Gui
{
    partial class CtBoard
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.panel_squares = new System.Windows.Forms.Panel();
            this.panel_abscissa = new System.Windows.Forms.Panel();
            this.panel_ordinate = new System.Windows.Forms.Panel();
            this.SuspendLayout();
            // 
            // panel_squares
            // 
            this.panel_squares.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel_squares.BackColor = System.Drawing.SystemColors.Control;
            this.panel_squares.ForeColor = System.Drawing.SystemColors.ControlText;
            this.panel_squares.Location = new System.Drawing.Point(33, 33);
            this.panel_squares.Name = "panel_squares";
            this.panel_squares.Size = new System.Drawing.Size(270, 270);
            this.panel_squares.TabIndex = 0;
            this.panel_squares.Resize += new System.EventHandler(this.SquareContainer_Resize);
            // 
            // panel_abscissa
            // 
            this.panel_abscissa.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
                        | System.Windows.Forms.AnchorStyles.Right)));
            this.panel_abscissa.Location = new System.Drawing.Point(33, 1);
            this.panel_abscissa.Name = "panel_abscissa";
            this.panel_abscissa.Size = new System.Drawing.Size(270, 30);
            this.panel_abscissa.TabIndex = 1;
            this.panel_abscissa.Resize += new System.EventHandler(this.AbscissaContainer_Resize);
            // 
            // panel_ordinate
            // 
            this.panel_ordinate.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
                        | System.Windows.Forms.AnchorStyles.Left)));
            this.panel_ordinate.Location = new System.Drawing.Point(1, 33);
            this.panel_ordinate.Name = "panel_ordinate";
            this.panel_ordinate.Size = new System.Drawing.Size(30, 270);
            this.panel_ordinate.TabIndex = 2;
            this.panel_ordinate.Resize += new System.EventHandler(this.OrdinateContainer_Resize);
            // 
            // CtBoard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.panel_ordinate);
            this.Controls.Add(this.panel_abscissa);
            this.Controls.Add(this.panel_squares);
            this.Name = "CtBoard";
            this.Size = new System.Drawing.Size(303, 303);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel_squares;
        private System.Windows.Forms.Panel panel_abscissa;
        private System.Windows.Forms.Panel panel_ordinate;

    }
}
