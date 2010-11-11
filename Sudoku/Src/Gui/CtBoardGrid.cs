using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace Sudoku.Gui
{
    public partial class CtBoardGrid : UserControl
    {
        #region 'ctor

        public CtBoardGrid()
        {
            this.InitializeComponent();
            //
            this.TableInitialize();
        }

        #endregion

        #region table

        private void TableInitialize()
        {
            // check one of the conditions 'non-initialized'
            if (this.dgv.ColumnCount > 0)
                return;
            //
            // default cell style
            DataGridViewCellStyle style = new DataGridViewCellStyle();
            style.BackColor = Color.Black;
            style.ForeColor = Color.LemonChiffon;
            style.SelectionBackColor = Color.Yellow;
            style.SelectionForeColor = Color.Black;
            style.Format = "N0";
            style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            style.WrapMode = DataGridViewTriState.False;
            style.Font = this.Font;
            this.dgv.DefaultCellStyle = style;
            //
            // columns
            int dim = this.PreferredColumnWidth;
            for (int i = 0; i < 10; i++)
            {
                DataGridViewTextBoxColumn c = new DataGridViewTextBoxColumn();
                c.Width = dim;
                c.DividerWidth = (i == 0 || i == 3 || i == 6) ? 1 : 0;
                c.MaxInputLength = 1;
                this.dgv.Columns.Add(c);
            }
            //
            // rows
            dim = this.PreferredRowHeight;
            for (int i = 0; i < 10; i++)
            {
                DataGridViewRow r = new DataGridViewRow();
                r.Height = dim;
                r.DividerHeight = (i == 0 || i == 3 || i == 6) ? 1 : 0;
                this.dgv.Rows.Add(r);
            }
            //
            // coordinates: read-only!
            this.dgv.Columns[0].ReadOnly = true;
            this.dgv.Rows[0].ReadOnly = true;
            //
            // write down coordinate values
            char[] coord = new char[] { 'a','b','c','d','e','f','g','h','i' };
            for (int i = 0; i < coord.Length; i++)
            {
                this.dgv[i + 1, 0].Value = coord[i];
                this.dgv[0, i + 1].Value = coord[i];
            }
            //
            // cell styles
            this.CellStyleRefresh();
        }

        public ushort[,] TableGet()
        {
            ushort[,] table = new ushort[9, 9];
            for (int x = 0; x < 9; x++)
            {
                for (int y = 0; y < 9; y++)
                {
                    object obj = this.dgv[y + 1, x + 1].Value;
                    if (obj is string)
                    {
                        string s = (string)obj;
                        if (!string.IsNullOrEmpty(s))
                        {
                            try
                            {
                                table[x, y] = ushort.Parse(s);
                            }
                            catch { }
                        }
                    }
                }
            }
            return table;
        }

        public void TableSet(ushort[,] table)
        {
            if (table != null)
            {
                for (int x = 0; x < 9; x++)
                {
                    for (int y = 0; y < 9; y++)
                    {
                        ushort val = table[x, y];
                        this.dgv[y + 1, x + 1].Value = (val > 0) ? val.ToString() : null;
                    }
                }
            }
            this.dgv.ClearSelection();
        }

        // private reference squares
        // the single square value can be:
        //  - null: default
        //  - != 0: locked (cannot change during solving procedure)
        //  - == 0: solution (value changes during solving procedure)
        //
        private ushort?[,] _locked_sq = new ushort?[9, 9];

        public void TableMarkAsInitial()
        {
            // copy current square values into private reference
            for (int x = 0; x < 9; x++)
            {
                for (int y = 0; y < 9; y++)
                {
                    this._locked_sq[x, y] = 0;
                    object obj = this.dgv[y + 1, x + 1].Value;
                    if (obj is string)
                    {
                        string s = (string)obj;
                        if (!string.IsNullOrEmpty(s))
                        {
                            try
                            {
                                this._locked_sq[x, y] = ushort.Parse(s);
                            }
                            catch
                            {
                                // maybe the string is not a digit
                                //  (can happen when user change Font...)
                                this.dgv[y + 1, x + 1].Value = null;
                            }
                        }
                    }
                }
            }
            this.CellStyleRefresh();
        }

        public void TableClearSolution()
        {
            // restore private reference into gui control
            for (int x = 0; x < 9; x++)
            {
                for (int y = 0; y < 9; y++)
                {
                    ushort? val = this._locked_sq[x, y];
                    if (val.HasValue && val.Value == 0)
                    {
                        this.dgv[y + 1, x + 1].Value = null;
                    }
                }
            }
            //this.CellStyleRefresh();
        }

        public void TableReset()
        {
            // reset both private reference and gui control
            for (int x = 0; x < 9; x++)
            {
                for (int y = 0; y < 9; y++)
                {
                    this._locked_sq[x, y] = null;
                    this.dgv[y + 1, x + 1].Value = null;
                }
            }
            this.CellStyleRefresh();
        }

        public void TableFillValues(SquareValued[] sqvs)
        {
            foreach (SquareValued sqv in sqvs)
            {
                ushort val = sqv.Value;
                if (val > 0)
                    this.dgv[sqv.Y + 1, sqv.X + 1].Value = val.ToString();
            }
        }

        #endregion

        #region cell styles

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            //
            this.dgv.Font = this.Font;
            //
            if (this.dgv.ColumnCount > 0 && this.dgv.RowCount > 0)
            {
                this.CellStyleRefresh();
            }
        }

        private DataGridViewCellStyle CreateCellStyle(DataGridViewCellStyle style, int type)
        {
            DataGridViewCellStyle res = new DataGridViewCellStyle(style);
            switch (type)
            {
                case 0:
                    res.BackColor = Color.FromArgb(59, 59, 59);
                    res.ForeColor = Color.Silver;
                    break;
                case 1:
                    res.BackColor = Color.FromArgb(83, 83, 83);
                    res.ForeColor = Color.Silver;
                    break;
                case 2:
                    res.ForeColor = Color.LightYellow;
                    break;
            }
            return res;
        }

        private void CellStyleRefresh()
        {
            // single square
            //  - null: default style
            //  - != 0: locked style (locked, ready for solving)
            //  - == 0: solution style (will be filled during solving)
            //
            DataGridViewCellStyle
                init = this.dgv.DefaultCellStyle,
                coord = this.CreateCellStyle(this.dgv.DefaultCellStyle, 0),
                locked = this.CreateCellStyle(this.dgv.DefaultCellStyle, 1),
                solution = this.CreateCellStyle(this.dgv.DefaultCellStyle, 2);
            //
            for (int x = 0; x < this.dgv.ColumnCount; x++)
            {
                for (int y = 0; y < this.dgv.RowCount; y++)
                {
                    if (x == 0 || y == 0)
                    {
                        this.dgv[y, x].Style = coord;
                    }
                    else
                    {
                        ushort? val = this._locked_sq[x - 1, y - 1];
                        this.dgv[y, x].Style = (val.HasValue)
                            ? ((val.Value != 0) ? locked : solution)
                            : init;
                    }
                }
            }
        }

        #endregion

        #region property

        [DefaultValue(false)]
        public bool ReadOnly
        {
            get
            {
                // NB: exclude coordinates!
                if (dgv.ColumnCount > 1 && this.dgv.RowCount > 1)
                {
                    return this.dgv[1, 1].ReadOnly;
                }
                return true;
            }
            set
            {
                // NB: exclude coordinates!
                for (int x = 1; x < this.dgv.ColumnCount; x++)
                {
                    for (int y = 1; y < this.dgv.RowCount; y++)
                    {
                        this.dgv[y, x].ReadOnly = value;
                    }
                }
            }
        }

        private int DividerSize
        {
            get { return 1; }
        }

        private int PreferredRowHeight
        {
            get { return (this.dgv.Height - 3 * this.DividerSize) / 10; }
        }

        private int PreferredColumnWidth
        {
            get { return (this.dgv.Width - 3 * this.DividerSize) / 10; }
        }

        #endregion

        #region handlers

        private void dgw_CellValidated(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewCell cell = this.dgv[e.ColumnIndex, e.RowIndex];
            if (cell.Value is string)
            {
                string s = (string)cell.Value;
                if (!string.IsNullOrEmpty(s))
                {
                    switch (s[0])
                    {
                        case '1':
                        case '2':
                        case '3':
                        case '4':
                        case '5':
                        case '6':
                        case '7':
                        case '8':
                        case '9':
                            break;
                        default:
                            cell.Value = string.Empty;
                            break;
                    }
                }
            }
        }

        private void dgw_Leave(object sender, EventArgs e)
        {
            this.dgv.ClearSelection();
        }

        private void dgw_Resize(object sender, EventArgs e)
        {
            // width
            int w = this.PreferredColumnWidth;
            foreach (DataGridViewColumn c in this.dgv.Columns)
            {
                c.Width = w;
            }
            // height
            int h = this.PreferredRowHeight;
            foreach (DataGridViewRow r in this.dgv.Rows)
            {
                r.Height = h;
            }
        }

        #endregion
    }


}
