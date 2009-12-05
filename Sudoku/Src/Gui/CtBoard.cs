using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace Sudoku.Gui
{

    public partial class CtBoard : UserControl
    {
        #region 'ctor

        public CtBoard()
        {
            this.InitializeComponent();
            //
            this.SetStyle(ControlStyles.ResizeRedraw, true);
            //
            this.InitializeSquares();
            this.InitializeAbscissa();
            this.InitializeOrdinata();
        }

        #endregion

        #region squares

        private Control SquareContainer
        {
            get { return this.panel_squares; }
        }

        private ControlCollection SquareCollection
        {
            get { return this.SquareContainer.Controls; }
        }

        private void InitializeSquares()
        {
            if (this.SquareCollection.Count == 0)
            {
                for (ushort i = 0; i < 81; i++)
                {
                    CtSquare ct = new CtSquare();
                    ct.ForeColor = this.SquareForeColor;
                    ct.BackColor = this.SquareBackColor;
                    this.SquareCollection.Add(ct);
                }
            }
            this.ArrangeSquares();
        }

        private void ArrangeSquares()
        {
            int pad = 2;
            //
            int width = (this.SquareContainer.Width - 4 * pad) / 9,
                height = (this.SquareContainer.Height - 4 * pad) / 9;
            //
            int i = 0;
            foreach (Control ct in this.SquareCollection)
            {
                // size
                ct.Size = new Size(width-2, height-2);
                //
                // row and column
                ushort row = 0, col = 0;
                this.SetIndices(i, out row, out col);
                // location
                int x = pad + width * col + pad * ((col / 3) % 3),
                    y = pad + height * row + pad * ((row / 3) % 3);
                ct.Location = new Point(x+1, y+1);
                //
                i++;
            }
        }

        private void SetIndices(int index, out ushort row, out ushort col)
        {
            row = (ushort)((index / 9) % 9);
            col = (ushort)(index % 9);
        }

        private void SquareContainer_Resize(object sender, EventArgs e)
        {
            this.ArrangeSquares();
            this.SquareContainer.Invalidate();
        }

        #endregion

        #region coordinates

        private Control AbscissaContainer
        {
            get { return this.panel_abscissa; }
        }

        private ControlCollection AbscissaCollection
        {
            get { return this.AbscissaContainer.Controls; }
        }

        private void InitializeAbscissa()
        {
            ControlCollection collection = this.AbscissaCollection;
            if (collection.Count == 0)
            {
                foreach (string s in new string[] { "a", "b", "c", "d", "e", "f", "g", "h", "i" })
                {
                    CtSquare ct = new CtSquare();
                    ct.ValueString = s;
                    ct.ShowValueString = true;
                    ct.ShowValue = false;
                    ct.ShowPossibleValues = false;
                    collection.Add(ct);
                }
            }
            this.ArrangeAbscissa();
        }

        private void ArrangeAbscissa()
        {
            int pad = 1;
            //
            int width = (this.AbscissaContainer.Width - 10 * pad) / 9,
                height = this.AbscissaContainer.Height - 2 * pad;
            //
            int i = 0;
            foreach (Control ct in this.AbscissaCollection)
            {
                // size
                ct.Size = new Size(width, height);
                // location
                int x = pad + i * (width + pad),
                    y = pad;
                ct.Location = new Point(x, y);
                //
                i++;
            }
        }

        private void AbscissaContainer_Resize(object sender, EventArgs e)
        {
            this.ArrangeAbscissa();
            this.AbscissaContainer.Invalidate();
        }

        private Control OrdinateContainer
        {
            get { return this.panel_ordinate; }
        }

        private ControlCollection OrdinateCollection
        {
            get { return this.OrdinateContainer.Controls; }
        }

        private void InitializeOrdinata()
        {
            ControlCollection collection = this.OrdinateCollection;
            if (collection.Count == 0)
            {
                for (ushort i = 1; i <= 9; i++)
                {
                    CtSquare ct = new CtSquare();
                    ct.ValueString = i.ToString();
                    ct.ShowValueString = true;
                    ct.ShowValue = false;
                    ct.ShowPossibleValues = false;
                    collection.Add(ct);
                }
            }
            this.ArrangeOrdinates();
        }

        private void ArrangeOrdinates()
        {
            int pad = 1;
            //
            int width = this.OrdinateContainer.Width - 2 * pad,
                height = (this.OrdinateContainer.Height - 10 * pad) / 9;
            //
            int i = 0;
            foreach (Control ct in this.OrdinateCollection)
            {
                // size
                ct.Size = new Size(width, height);
                // location
                int x = pad,
                    y = pad + i * (height + pad);
                ct.Location = new Point(x, y);
                //
                i++;
            }
        }

        private void OrdinateContainer_Resize(object sender, EventArgs e)
        {
            this.ArrangeOrdinates();
            this.OrdinateContainer.Invalidate();
        }
        
        #endregion

        #region colors

        public override Color ForeColor
        {
            get { return base.ForeColor; }
            set
            {
                base.ForeColor = value;
                this.panel_abscissa.ForeColor = value;
                this.panel_ordinate.ForeColor = value;
                // to get lines between 3x3 sectors
                this.panel_squares.BackColor = value; // ;-)
                //
                foreach (CtSquare sq in this.SquareCollection)
                    sq.ForeColor = value;
                foreach (CtSquare sq in this.AbscissaCollection)
                    sq.ForeColor = value;
                foreach (CtSquare sq in this.OrdinateCollection)
                    sq.ForeColor = value;
            }
        }

        public Color SquareForeColor
        {
            get { return this.ForeColor; }
            set { this.ForeColor = value; }
        }

        public override Color BackColor
        {
            get { return base.BackColor; }
            set
            {
                base.BackColor = value;
                this.panel_squares.BackColor = value;
                this.panel_abscissa.BackColor = value;
                this.panel_ordinate.BackColor = value;
                //
                foreach (CtSquare sq in this.SquareCollection)
                    sq.BackColor = value;
                foreach (CtSquare sq in this.AbscissaCollection)
                    sq.BackColor = value;
                foreach (CtSquare sq in this.OrdinateCollection)
                    sq.BackColor = value;
            }
        }

        public Color SquareBackColor
        {
            get { return this.BackColor; }
            set { this.BackColor = value; }
        }

        private Color col_back_marked_sq;
        public Color SquareMarkedBackColor
        {
            get { return this.col_back_marked_sq; }
            set { this.col_back_marked_sq = value; }
        }

        private Color col_fore_sol;
        public Color SolutionForeColor
        {
            get { return this.col_fore_sol; }
            set { this.col_fore_sol = value; }
        }
        
        #endregion

        #region table

        [Browsable(false)]
        public ushort[,] Table
        {
            get 
            {
                ushort[,] table = new ushort[9, 9];
                for (int i = 0; i < 81; i++)
                {
                    ushort row = 0, col = 0;
                    this.SetIndices(i, out row, out col);
                    table[row, col] = ((CtSquare)this.SquareCollection[i]).Value;
                }
                return table;
            }
            set 
            {
                ushort[,] table = (value != null) ? value : new ushort[9, 9];
                for (ushort i = 0; i < 9; i++)
                {
                    for (ushort j = 0; j < 9; j++)
                    {
                        ((CtSquare)this.SquareCollection[9 * i + j]).Value = table[i, j];
                    }
                }
                this.Invalidate();
            }
        }

        public void MarkCellsAsInitial()
        {
            foreach (Control ct in this.SquareCollection)
            {
                CtSquare ctsq = (CtSquare)ct;
                if (ctsq.Value != 0)
                {
                    ct.BackColor = this.SquareMarkedBackColor;
                }
            }
        }

        public void FillSolution(SquareValued[] sqvs)
        {
            foreach (SquareValued sqv in sqvs)
            {
                CtSquare ctsq = (CtSquare)this.SquareCollection[9 * sqv.X + sqv.Y];
                ctsq.Value = sqv.Value;
                ctsq.ForeColor = this.SolutionForeColor;
            }
        }

        public void ClearSolution()
        {
            foreach (Control ct in this.SquareCollection)
            {
                CtSquare ctsq = (CtSquare)ct;
                if (ctsq.ForeColor == this.SolutionForeColor)
                {
                    ctsq.Value = 0;
                    ct.ForeColor = this.SquareForeColor;
                    ct.BackColor = this.SquareBackColor;
                }
            }
        }

        public void ClearTable()
        {
            foreach (Control ct in this.SquareCollection)
            {
                CtSquare ctsq = (CtSquare)ct;
                ctsq.Value = 0;
                ct.ForeColor = this.SquareForeColor;
                ct.BackColor = this.SquareBackColor;
            }
        }

        #endregion

        #region read only

        private bool read_only = false;
        [DefaultValue(false)]
        public bool ReadOnly
        {
            get { return this.read_only; }
            set { this.read_only = value; }
        }
        
        #endregion
    }

}
