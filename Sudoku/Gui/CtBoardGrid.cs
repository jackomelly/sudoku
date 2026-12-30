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
            RebuildBoard();
            //
            dgv.EditingControlShowing += dgv_EditingControlShowing;
        }

        #endregion

        #region rank

        private int rank = 3;

        /// <summary>
        /// The rank of the board: the board is Rank^2 x Rank^2 cells,
        /// divided into Rank x Rank square boxes. Changing it rebuilds
        /// the whole grid and discards its current content.
        /// </summary>
        [DefaultValue(3)]
        public int Rank
        {
            get { return rank; }
            set
            {
                if (value < 2)
                    value = 2;
                else if (value > 10)
                    value = 10;
                if (value == rank)
                    return;
                rank = value;
                RebuildBoard();
            }
        }

        public int BoardSize
        {
            get { return rank * rank; }
        }

        #endregion

        #region table

        private void RebuildBoard()
        {
            int size = BoardSize;
            //
            dgv.Columns.Clear();
            dgv.Rows.Clear();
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
            int max_input_length = size.ToString().Length;
            for (int i = 0; i <= size; i++)
            {
                DataGridViewTextBoxColumn c = new DataGridViewTextBoxColumn();
                c.Width = dim;
                c.DividerWidth = (i % rank == 0 && i < size) ? 1 : 0;
                c.MaxInputLength = max_input_length;
                dgv.Columns.Add(c);
            }
            //
            // rows
            dim = PreferredRowHeight;
            for (int i = 0; i <= size; i++)
            {
                DataGridViewRow r = new DataGridViewRow();
                r.Height = dim;
                r.DividerHeight = (i % rank == 0 && i < size) ? 1 : 0;
                dgv.Rows.Add(r);
            }
            //
            // coordinates: read-only!
            dgv.Columns[0].ReadOnly = true;
            dgv.Rows[0].ReadOnly = true;
            //
            // write down coordinate values
            for (int i = 0; i < size; i++)
            {
                dgv[i + 1, 0].Value = (i + 1).ToString();
                dgv[0, i + 1].Value = (i + 1).ToString();
            }
            //
            // private reference squares
            _locked_sq = new ushort?[size, size];
            //
            // cell styles
            CellStyleRefresh();
        }

        public ushort[,] TableGet()
        {
            int size = BoardSize;
            ushort[,] table = new ushort[size, size];
            for (int x = 0; x < size; x++)
            {
                for (int y = 0; y < size; y++)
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
                int size = BoardSize;
                for (int x = 0; x < size; x++)
                {
                    for (int y = 0; y < size; y++)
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
        private ushort?[,] _locked_sq;

        public void TableMarkAsInitial()
        {
            int size = BoardSize;
            // copy current square values into private reference
            for (int x = 0; x < size; x++)
            {
                for (int y = 0; y < size; y++)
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
            int size = BoardSize;
            // restore private reference into gui control
            for (int x = 0; x < size; x++)
            {
                for (int y = 0; y < size; y++)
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
            int size = BoardSize;
            // reset both private reference and gui control
            for (int x = 0; x < size; x++)
            {
                for (int y = 0; y < size; y++)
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
        /// Moves focus to the very first cell of the board (column 1, row 1).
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

        /// <summary>
        /// Font used for the row/column coordinate labels: smaller than the
        /// board's own font, so the labels are not confused with the digits.
        /// </summary>
        private const float COORD_FONT_SCALE = 0.57f;

        private Font coordFont;

        private DataGridViewCellStyle CreateCellStyle(DataGridViewCellStyle style, int type)
        {
            DataGridViewCellStyle res = new DataGridViewCellStyle(style);
            switch (type)
            {
                case 0:
                    res.BackColor = Color.FromArgb(59, 59, 59);
                    res.ForeColor = Color.Silver;
                    coordFont?.Dispose();
                    coordFont = new Font(Font.FontFamily, Font.Size * COORD_FONT_SCALE, Font.Style);
                    res.Font = coordFont;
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
            get { return (dgv.Height - rank * DividerSize) / (BoardSize + 1); }
        }

        private int PreferredColumnWidth
        {
            get { return (dgv.Width - rank * DividerSize) / (BoardSize + 1); }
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
                // NB: columns/rows 1..(ColumnCount-1)/(RowCount-1) are the actual board, 0 is the coordinate label
                int last_column = ColumnCount - 1, last_row = RowCount - 1;
                int column = cell.ColumnIndex, row = cell.RowIndex;
                if (column < 1 || column > last_column || row < 1 || row > last_row)
                    return;
                int next_column = column + 1;
                int next_row = row;
                if (next_column > last_column)
                {
                    next_column = 1;
                    next_row++;
                    if (next_row > last_row)
                        next_row = 1;
                }
                CurrentCell = this[next_column, next_row];
            }

            private void MoveToPreviousDataCell()
            {
                DataGridViewCell cell = CurrentCell;
                if (cell == null)
                    return;
                // NB: columns/rows 1..(ColumnCount-1)/(RowCount-1) are the actual board, 0 is the coordinate label
                int last_column = ColumnCount - 1, last_row = RowCount - 1;
                int column = cell.ColumnIndex, row = cell.RowIndex;
                if (column < 1 || column > last_column || row < 1 || row > last_row)
                    return;
                int prev_column = column - 1;
                int prev_row = row;
                if (prev_column < 1)
                {
                    prev_column = last_column;
                    prev_row--;
                    if (prev_row < 1)
                        prev_row = last_row;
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
                    if (!ushort.TryParse(s, out ushort val) || val < 1 || val > BoardSize)
                        cell.Value = string.Empty;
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
            if (!char.IsDigit(e.KeyChar))
                return;
            if (!(dgv.EditingControl is TextBox tb))
                return;
            // compute what the text would become after this keystroke
            string current = tb.Text;
            int sel_start = tb.SelectionStart, sel_length = tb.SelectionLength;
            string prospective = current.Remove(sel_start, sel_length).Insert(sel_start, e.KeyChar.ToString());
            if (!int.TryParse(prospective, out int value) || value < 1 || value > BoardSize)
            {
                // this digit can never lead to a legal value: reject it
                e.Handled = true;
                return;
            }
            if (value * 10 > BoardSize)
            {
                // no further digit could keep the value within BoardSize:
                //  let this keystroke be typed, then commit the edit and move on
                int column = dgv.CurrentCellAddress.X;
                int row = dgv.CurrentCellAddress.Y;
                DataGridViewCell next = NextCell(column, row);
                BeginInvoke(new Action(() =>
                {
                    dgv.EndEdit();
                    dgv.CurrentCell = next;
                }));
            }
            // otherwise: let the keystroke be typed, and wait for more digits
        }

        private DataGridViewCell NextCell(int columnIndex, int rowIndex)
        {
            // NB: columns/rows 1..BoardSize are the actual board, 0 is the coordinate label
            int last = BoardSize;
            int next_column = columnIndex + 1;
            int next_row = rowIndex;
            if (next_column > last)
            {
                next_column = 1;
                next_row++;
                if (next_row > last)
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
