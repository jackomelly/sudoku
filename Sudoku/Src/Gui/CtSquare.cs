using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace Sudoku.Gui
{

    public partial class CtSquare : UserControl
    {
        #region costruttore

        public CtSquare()
        {
            InitializeComponent();
        } 

        #endregion

        #region valore

        public ushort Value
        {
            get
            {
                return this.textBox1.Text != string.Empty
                    ? ushort.Parse(this.textBox1.Text)
                    : (ushort)0;
            }
            set 
            {
                if (value < 1 || value > 9)
                    this.textBox1.Text = string.Empty;
                else
                    this.textBox1.Text = value.ToString();
            }
        }

        private void textBox1_KeyDown(object sender, KeyEventArgs e)
        {
            // l'evento non uscirà di qui!
            e.SuppressKeyPress = true;
            //
            if (!this._readonly)
            {
                switch (e.KeyData)
                {
                    case Keys.Cancel:
                    case Keys.Delete:
                    case Keys.NumPad0:
                    case Keys.D0:
                        this.textBox1.Text = string.Empty;
                        break;

                    case Keys.NumPad1:
                    case Keys.D1:
                        this.textBox1.Text = "1";
                        break;
                    case Keys.NumPad2:
                    case Keys.D2:
                        this.textBox1.Text = "2";
                        break;
                    case Keys.NumPad3:
                    case Keys.D3:
                        this.textBox1.Text = "3";
                        break;
                    case Keys.NumPad4:
                    case Keys.D4:
                        this.textBox1.Text = "4";
                        break;
                    case Keys.NumPad5:
                    case Keys.D5:
                        this.textBox1.Text = "5";
                        break;
                    case Keys.NumPad6:
                    case Keys.D6:
                        this.textBox1.Text = "6";
                        break;
                    case Keys.NumPad7:
                    case Keys.D7:
                        this.textBox1.Text = "7";
                        break;
                    case Keys.NumPad8:
                    case Keys.D8:
                        this.textBox1.Text = "8";
                        break;
                    case Keys.NumPad9:
                    case Keys.D9:
                        this.textBox1.Text = "9";
                        break;

                    case Keys.Down:
                    case Keys.Left:
                        if (this.Value > 1)
                            this.Value--;
                        break;

                    case Keys.Up:
                    case Keys.Right:
                        if (this.Value < 9)
                            this.Value++;
                        break;
                }
            }
        }

        #endregion

        #region read only

        private bool _readonly = false;

        [DefaultValue(false)]
        public bool ReadOnly
        {
            get { return this._readonly; }
            set { this._readonly = value; }
        }

        #endregion
    }

}
