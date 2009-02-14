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
        #region costruttore

        public CtBoardGrid()
        {
            InitializeComponent();

            for (int i = 0; i < 9; i++)
            {
                DataGridViewRow row = new DataGridViewRow();
                row.DividerHeight = (i == 2 || i == 5) ? 1 : 0;
                row.Height = (this.dgw.Height - 2) / 9;
                this.dgw.Rows.Add(row);
            }
        }

        #endregion

        #region tavola

        public ushort[,] GetTable()
        {
            ushort[,] table = new ushort[9, 9];
            for (int x = 0; x < 9; x++)
                for (int y = 0; y < 9; y++)
                {
                    object obj = this.dgw[y, x].Value; // NB: [y,x] !!!
                    if (obj is string)
                    {
                        string val = (string)obj;
                        if (val != string.Empty)
                            table[x, y] = ushort.Parse(val);
                    }
                }
            return table;
        }

        public void SetTable(ushort[,] table)
        {
            if (table != null)
            {
                for (int x = 0; x < 9; x++)
                    for (int y = 0; y < 9; y++)
                    {
                        ushort val = table[x, y];
                        this.dgw[y, x].Value /* NB: [y,x]*/ = (val > 0)
                            ? val.ToString()
                            : null;
                    }
            }
            this.dgw.ClearSelection();
        }

        public void MarkCellsAsInitial()
        {
            DataGridViewCellStyle initial = this.GetCellStyleInitial();
            DataGridViewCellStyle solution = this.GetCellStyleFilled();
            foreach (DataGridViewRow row in this.dgw.Rows)
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Value != null)
                        cell.Style = initial;
                    else
                        cell.Style = solution;
                }
        }
        
        public void SetFilledSquares(SquareValued[] sqvs)
        {
            foreach (SquareValued sqv in sqvs)
            {
                ushort val = sqv.Value;
                if (val > 0)
                    this.dgw[sqv.Y, sqv.X].Value = val.ToString();
            }
        }

        public void ResetTable()
        {
            DataGridViewCellStyle solution = this.GetCellStyleFilled();
            foreach (DataGridViewRow row in this.dgw.Rows)
                foreach (DataGridViewCell cell in row.Cells)
                {
                    if (cell.Style.Equals(solution))
                        cell.Value = null;
                }
        }

        public void ClearTable()
        {
            foreach (DataGridViewRow row in this.dgw.Rows)
                foreach (DataGridViewCell cell in row.Cells)
                {
                    cell.Value = null;
                    cell.Style = this.dgw.DefaultCellStyle;
                }
        }

        #endregion

        #region stili per le celle

        private DataGridViewCellStyle GetCellStyleInitial()
        {
            DataGridViewCellStyle style = new DataGridViewCellStyle(this.dgw.DefaultCellStyle);
            style.BackColor = Color.FromArgb(234, 234, 234);
            return style;
        }

        private DataGridViewCellStyle GetCellStyleFilled()
        {
            DataGridViewCellStyle style = new DataGridViewCellStyle(this.dgw.DefaultCellStyle);
            //style.BackColor = Color.FromArgb(245, 245, 245);
            style.ForeColor = Color.Red;
            return style;
        }

        #endregion

        #region property

        [DefaultValue(false)]
        public bool ReadOnly
        {
            get { return this.dgw.ReadOnly; }
            set { this.dgw.ReadOnly = value; }
        }

        #endregion

        #region controllo testo immesso

        private void dgw_CellValidated(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewCell cell = this.dgw[e.ColumnIndex,e.RowIndex];
            if (cell.Value is string)
            {
                string s = (string)cell.Value;
                if (s != string.Empty)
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

        #endregion

        #region perdita del fuoco

        private void dgw_Leave(object sender, EventArgs e)
        {
            this.dgw.ClearSelection();
        }

        #endregion
    }


}
