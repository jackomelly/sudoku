using System.ComponentModel;

namespace Sudoku.Gui
{
    public partial class CtBoardGrid : UserControl
    {
        #region 'ctor

        public CtBoardGrid()
        {
            InitializeComponent();
            //
            TableInitialize();
            //
            dgv.EditingControlShowing += dgv_EditingControlShowing;
        }

        #endregion

        #region table

        private void TableInitialize()
        {
            // check one of the conditions 'non-initialized'
            if (dgv.ColumnCount > 0)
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
            style.Font = Font;
            dgv.DefaultCellStyle = style;
            //
            // columns
            int dim = PreferredColumnWidth;
            for (int i = 0; i < 10; i++)
            {
                DataGridViewTextBoxColumn c = new DataGridViewTextBoxColumn();
                c.Width = dim;
                c.DividerWidth = (i == 0 || i == 3 || i == 6) ? 1 : 0;
                c.MaxInputLength = 1;
                dgv.Columns.Add(c);
            }
            //
            // rows
            dim = PreferredRowHeight;
            for (int i = 0; i < 10; i++)
            {
                DataGridViewRow r = new DataGridViewRow();
                r.Height = dim;
                r.DividerHeight = (i == 0 || i == 3 || i == 6) ? 1 : 0;
                dgv.Rows.Add(r);
            }
            //
            // coordinates: read-only!
            dgv.Columns[0].ReadOnly = true;
            dgv.Rows[0].ReadOnly = true;
            //
            // write down coordinate values
            char[] coord = new char[] { 'a','b','c','d','e','f','g','h','i' };
            for (int i = 0; i < coord.Length; i++)
            {
                dgv[i + 1, 0].Value = coord[i];
                dgv[0, i + 1].Value = coord[i];
            }
            //
            // cell styles
            CellStyleRefresh();
        }

        public ushort[,] TableGet()
        {
            ushort[,] table = new ushort[9, 9];
            for (int x = 0; x < 9; x++)
            {
                for (int y = 0; y < 9; y++)
                {
                    object obj = dgv[y + 1, x + 1].Value;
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
                        dgv[y + 1, x + 1].Value = (val > 0) ? val.ToString() : null;
                    }
                }
            }
            dgv.ClearSelection();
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
                    _locked_sq[x, y] = 0;
                    object obj = dgv[y + 1, x + 1].Value;
                    if (obj is string)
                    {
                        string s = (string)obj;
                        if (!string.IsNullOrEmpty(s))
                        {
                            try
                            {
                                _locked_sq[x, y] = ushort.Parse(s);
                            }
                            catch
                            {
                                // maybe the string is not a digit
                                //  (can happen when user change Font...)
                                dgv[y + 1, x + 1].Value = null;
                            }
                        }
                    }
                }
            }
            CellStyleRefresh();
        }

        public void TableClearSolution()
        {
            // restore private reference into gui control
            for (int x = 0; x < 9; x++)
            {
                for (int y = 0; y < 9; y++)
                {
                    ushort? val = _locked_sq[x, y];
                    if (val.HasValue && val.Value == 0)
                    {
                        dgv[y + 1, x + 1].Value = null;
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
                    _locked_sq[x, y] = null;
                    dgv[y + 1, x + 1].Value = null;
                }
            }
            CellStyleRefresh();
        }

        public void TableFillValues(SquareValued[] sqvs)
        {
            foreach (SquareValued sqv in sqvs)
            {
                ushort val = sqv.Value;
                if (val > 0)
                    dgv[sqv.Y + 1, sqv.X + 1].Value = val.ToString();
            }
        }

        /// <summary>
        /// Moves focus to the very first cell of the board (column a, row a).
        /// </summary>
        public void FocusFirstCell()
        {
            dgv.CurrentCell = dgv[1, 1];
            dgv.Focus();
        }

        #endregion

        #region cell styles

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            //
            dgv.Font = Font;
            //
            if (dgv.ColumnCount > 0 && dgv.RowCount > 0)
            {
                CellStyleRefresh();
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
                init = dgv.DefaultCellStyle,
                coord = CreateCellStyle(dgv.DefaultCellStyle, 0),
                locked = CreateCellStyle(dgv.DefaultCellStyle, 1),
                solution = CreateCellStyle(dgv.DefaultCellStyle, 2);
            //
            for (int x = 0; x < dgv.ColumnCount; x++)
            {
                for (int y = 0; y < dgv.RowCount; y++)
                {
                    if (x == 0 || y == 0)
                    {
                        dgv[y, x].Style = coord;
                    }
                    else
                    {
                        ushort? val = _locked_sq[x - 1, y - 1];
                        dgv[y, x].Style = (val.HasValue)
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
                if (dgv.ColumnCount > 1 && dgv.RowCount > 1)
                {
                    return dgv[1, 1].ReadOnly;
                }
                return true;
            }
            set
            {
                // NB: exclude coordinates!
                for (int x = 1; x < dgv.ColumnCount; x++)
                {
                    for (int y = 1; y < dgv.RowCount; y++)
                    {
                        dgv[y, x].ReadOnly = value;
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
            get { return (dgv.Height - 3 * DividerSize) / 10; }
        }

        private int PreferredColumnWidth
        {
            get { return (dgv.Width - 3 * DividerSize) / 10; }
        }

        #endregion

        #region board grid

        /// <summary>
        /// The DataGridView used for the board: overrides Tab/Shift+Tab (to
        /// skip the coordinate column and wrap to the first/last column of
        /// the next/previous row) and Delete (to clear a cell without
        /// needing F2 to enter edit mode first).
        /// </summary>
        private class BoardDataGridView : DataGridView
        {
            protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
            {
                if (keyData == Keys.Tab)
                {
                    MoveToNextDataCell();
                    return true;
                }
                if (keyData == (Keys.Tab | Keys.Shift))
                {
                    MoveToPreviousDataCell();
                    return true;
                }
                if (keyData == Keys.Delete)
                {
                    ClearCurrentCell();
                    return true;
                }
                return base.ProcessCmdKey(ref msg, keyData);
            }

            private void MoveToNextDataCell()
            {
                DataGridViewCell cell = CurrentCell;
                if (cell == null)
                    return;
                // NB: columns/rows 1..9 are the actual board, 0 is the coordinate label
                int column = cell.ColumnIndex, row = cell.RowIndex;
                if (column < 1 || column > 9 || row < 1 || row > 9)
                    return;
                int next_column = column + 1;
                int next_row = row;
                if (next_column > 9)
                {
                    next_column = 1;
                    next_row++;
                    if (next_row > 9)
                        next_row = 1;
                }
                CurrentCell = this[next_column, next_row];
            }

            private void MoveToPreviousDataCell()
            {
                DataGridViewCell cell = CurrentCell;
                if (cell == null)
                    return;
                // NB: columns/rows 1..9 are the actual board, 0 is the coordinate label
                int column = cell.ColumnIndex, row = cell.RowIndex;
                if (column < 1 || column > 9 || row < 1 || row > 9)
                    return;
                int prev_column = column - 1;
                int prev_row = row;
                if (prev_column < 1)
                {
                    prev_column = 9;
                    prev_row--;
                    if (prev_row < 1)
                        prev_row = 9;
                }
                CurrentCell = this[prev_column, prev_row];
            }

            private void ClearCurrentCell()
            {
                DataGridViewCell cell = CurrentCell;
                if (cell == null || cell.ReadOnly)
                    return;
                if (IsCurrentCellInEditMode)
                    EndEdit();
                cell.Value = null;
            }
        }

        #endregion

        #region handlers

        private void dgw_CellValidated(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewCell cell = dgv[e.ColumnIndex, e.RowIndex];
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

        private void dgv_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (e.Control is TextBox tb)
            {
                // the same editing control is reused for every cell: unsubscribe first
                tb.KeyPress -= EditingControl_KeyPress;
                tb.KeyPress += EditingControl_KeyPress;
            }
        }

        private void EditingControl_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar < '1' || e.KeyChar > '9')
                return;
            // compute the target cell right away, then (after letting the
            // keystroke be typed) commit the edit and move there in one go
            int column = dgv.CurrentCellAddress.X;
            int row = dgv.CurrentCellAddress.Y;
            DataGridViewCell next = NextCell(column, row);
            BeginInvoke(new Action(() =>
            {
                dgv.EndEdit();
                dgv.CurrentCell = next;
            }));
        }

        private DataGridViewCell NextCell(int columnIndex, int rowIndex)
        {
            // NB: columns/rows 1..9 are the actual board, 0 is the coordinate label
            int next_column = columnIndex + 1;
            int next_row = rowIndex;
            if (next_column > 9)
            {
                next_column = 1;
                next_row++;
                if (next_row > 9)
                    next_row = 1;
            }
            return dgv[next_column, next_row];
        }

        private void dgw_Leave(object sender, EventArgs e)
        {
            dgv.ClearSelection();
        }

        private void dgw_Resize(object sender, EventArgs e)
        {
            // width
            int w = PreferredColumnWidth;
            foreach (DataGridViewColumn c in dgv.Columns)
            {
                c.Width = w;
            }
            // height
            int h = PreferredRowHeight;
            foreach (DataGridViewRow r in dgv.Rows)
            {
                r.Height = h;
            }
        }

        #endregion
    }


}
