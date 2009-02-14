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
        #region costruttore

        public CtBoard()
        {
            InitializeComponent();
        }

        #endregion

        #region sudoku

        public ushort[,] GetTable()
        {
            ushort[,] table = new ushort[9, 9];

            table[0, 0] = this.sq11.Value;
            table[0, 1] = this.sq12.Value;
            table[0, 2] = this.sq13.Value;
            table[0, 3] = this.sq14.Value;
            table[0, 4] = this.sq15.Value;
            table[0, 5] = this.sq16.Value;
            table[0, 6] = this.sq17.Value;
            table[0, 7] = this.sq18.Value;
            table[0, 8] = this.sq19.Value;

            table[1, 0] = this.sq21.Value;
            table[1, 1] = this.sq22.Value;
            table[1, 2] = this.sq23.Value;
            table[1, 3] = this.sq24.Value;
            table[1, 4] = this.sq25.Value;
            table[1, 5] = this.sq26.Value;
            table[1, 6] = this.sq27.Value;
            table[1, 7] = this.sq28.Value;
            table[1, 8] = this.sq29.Value;

            table[2, 0] = this.sq31.Value;
            table[2, 1] = this.sq32.Value;
            table[2, 2] = this.sq33.Value;
            table[2, 3] = this.sq34.Value;
            table[2, 4] = this.sq35.Value;
            table[2, 5] = this.sq36.Value;
            table[2, 6] = this.sq37.Value;
            table[2, 7] = this.sq38.Value;
            table[2, 8] = this.sq39.Value;

            table[3, 0] = this.sq41.Value;
            table[3, 1] = this.sq42.Value;
            table[3, 2] = this.sq43.Value;
            table[3, 3] = this.sq44.Value;
            table[3, 4] = this.sq45.Value;
            table[3, 5] = this.sq46.Value;
            table[3, 6] = this.sq47.Value;
            table[3, 7] = this.sq48.Value;
            table[3, 8] = this.sq49.Value;

            table[4, 0] = this.sq51.Value;
            table[4, 1] = this.sq52.Value;
            table[4, 2] = this.sq53.Value;
            table[4, 3] = this.sq54.Value;
            table[4, 4] = this.sq55.Value;
            table[4, 5] = this.sq56.Value;
            table[4, 6] = this.sq57.Value;
            table[4, 7] = this.sq58.Value;
            table[4, 8] = this.sq59.Value;

            table[5, 0] = this.sq61.Value;
            table[5, 1] = this.sq62.Value;
            table[5, 2] = this.sq63.Value;
            table[5, 3] = this.sq64.Value;
            table[5, 4] = this.sq65.Value;
            table[5, 5] = this.sq66.Value;
            table[5, 6] = this.sq67.Value;
            table[5, 7] = this.sq68.Value;
            table[5, 8] = this.sq69.Value;

            table[6, 0] = this.sq71.Value;
            table[6, 1] = this.sq72.Value;
            table[6, 2] = this.sq73.Value;
            table[6, 3] = this.sq74.Value;
            table[6, 4] = this.sq75.Value;
            table[6, 5] = this.sq76.Value;
            table[6, 6] = this.sq77.Value;
            table[6, 7] = this.sq78.Value;
            table[6, 8] = this.sq79.Value;

            table[7, 0] = this.sq81.Value;
            table[7, 1] = this.sq82.Value;
            table[7, 2] = this.sq83.Value;
            table[7, 3] = this.sq84.Value;
            table[7, 4] = this.sq85.Value;
            table[7, 5] = this.sq86.Value;
            table[7, 6] = this.sq87.Value;
            table[7, 7] = this.sq88.Value;
            table[7, 8] = this.sq89.Value;

            table[8, 0] = this.sq91.Value;
            table[8, 1] = this.sq92.Value;
            table[8, 2] = this.sq93.Value;
            table[8, 3] = this.sq94.Value;
            table[8, 4] = this.sq95.Value;
            table[8, 5] = this.sq96.Value;
            table[8, 6] = this.sq97.Value;
            table[8, 7] = this.sq98.Value;
            table[8, 8] = this.sq99.Value;

            return table;
        }

        public void SetTable(ushort[,] table)
        {
            this.sq11.Value = table[0, 0];
            this.sq12.Value = table[0, 1];
            this.sq13.Value = table[0, 2];
            this.sq14.Value = table[0, 3];
            this.sq15.Value = table[0, 4];
            this.sq16.Value = table[0, 5];
            this.sq17.Value = table[0, 6];
            this.sq18.Value = table[0, 7];
            this.sq19.Value = table[0, 8];

            this.sq21.Value = table[1, 0];
            this.sq22.Value = table[1, 1];
            this.sq23.Value = table[1, 2];
            this.sq24.Value = table[1, 3];
            this.sq25.Value = table[1, 4];
            this.sq26.Value = table[1, 5];
            this.sq27.Value = table[1, 6];
            this.sq28.Value = table[1, 7];
            this.sq29.Value = table[1, 8];

            this.sq31.Value = table[2, 0];
            this.sq32.Value = table[2, 1];
            this.sq33.Value = table[2, 2];
            this.sq34.Value = table[2, 3];
            this.sq35.Value = table[2, 4];
            this.sq36.Value = table[2, 5];
            this.sq37.Value = table[2, 6];
            this.sq38.Value = table[2, 7];
            this.sq39.Value = table[2, 8];

            this.sq41.Value = table[3, 0];
            this.sq42.Value = table[3, 1];
            this.sq43.Value = table[3, 2];
            this.sq44.Value = table[3, 3];
            this.sq45.Value = table[3, 4];
            this.sq46.Value = table[3, 5];
            this.sq47.Value = table[3, 6];
            this.sq48.Value = table[3, 7];
            this.sq49.Value = table[3, 8];

            this.sq51.Value = table[4, 0];
            this.sq52.Value = table[4, 1];
            this.sq53.Value = table[4, 2];
            this.sq54.Value = table[4, 3];
            this.sq55.Value = table[4, 4];
            this.sq56.Value = table[4, 5];
            this.sq57.Value = table[4, 6];
            this.sq58.Value = table[4, 7];
            this.sq59.Value = table[4, 8];

            this.sq61.Value = table[5, 0];
            this.sq62.Value = table[5, 1];
            this.sq63.Value = table[5, 2];
            this.sq64.Value = table[5, 3];
            this.sq65.Value = table[5, 4];
            this.sq66.Value = table[5, 5];
            this.sq67.Value = table[5, 6];
            this.sq68.Value = table[5, 7];
            this.sq69.Value = table[5, 8];

            this.sq71.Value = table[6, 0];
            this.sq72.Value = table[6, 1];
            this.sq73.Value = table[6, 2];
            this.sq74.Value = table[6, 3];
            this.sq75.Value = table[6, 4];
            this.sq76.Value = table[6, 5];
            this.sq77.Value = table[6, 6];
            this.sq78.Value = table[6, 7];
            this.sq79.Value = table[6, 8];

            this.sq81.Value = table[7, 0];
            this.sq82.Value = table[7, 1];
            this.sq83.Value = table[7, 2];
            this.sq84.Value = table[7, 3];
            this.sq85.Value = table[7, 4];
            this.sq86.Value = table[7, 5];
            this.sq87.Value = table[7, 6];
            this.sq88.Value = table[7, 7];
            this.sq89.Value = table[7, 8];

            this.sq91.Value = table[8, 0];
            this.sq92.Value = table[8, 1];
            this.sq93.Value = table[8, 2];
            this.sq94.Value = table[8, 3];
            this.sq95.Value = table[8, 4];
            this.sq96.Value = table[8, 5];
            this.sq97.Value = table[8, 6];
            this.sq98.Value = table[8, 7];
            this.sq99.Value = table[8, 8];
        }

        public void Clear()
        {
            foreach (CtSquare sq in this.Controls)
                sq.Value = 0;
        }

        #endregion

        #region read only

        [DefaultValue(false)]
        public bool ReadOnly
        {
            get
            {
                foreach (CtSquare sq in this.Controls)
                    if (sq.ReadOnly)
                        return true;
                return false;
            }
            set
            {
                foreach (CtSquare sq in this.Controls)
                    sq.ReadOnly = value;
            }
        }

        #endregion
    }

}
