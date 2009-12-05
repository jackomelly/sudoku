using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace Sudoku.Gui
{

    public partial class CtSquare : UserControl
    {
        #region 'ctor

        public CtSquare()
        {
            InitializeComponent();
            //
            SetStyle(ControlStyles.ResizeRedraw, true);
            //
            for (int i = 0; i < this.possible.Length; i++)
            {
                this.possible[i] = true;
            }
        }
        
        #endregion

        #region property

        private ushort value = 0;
        [DefaultValue((ushort)0)]
        public ushort Value
        {
            get { return this.value; }
            set
            {
                this.value = value;
                this.Invalidate();
            }
        }

        private bool show_value = true;
        [DefaultValue(true)]
        public bool ShowValue
        {
            get { return this.show_value; }
            set
            {
                this.show_value = value;
                this.Invalidate();
            }
        }

        private string value_string = string.Empty;
        [DefaultValue("")]
        public string ValueString
        {
            get { return this.value_string; }
            set 
            {
                this.value_string = (value != null) ? value : string.Empty;
                this.Invalidate();
            }
        }

        private bool show_valuestring = true;
        [DefaultValue(true)]
        public bool ShowValueString
        {
            get { return this.show_valuestring; }
            set
            {
                this.show_valuestring = value;
                this.Invalidate();
            }
        }

        private bool show_possible = false;
        [DefaultValue(false)]
        public bool ShowPossibleValues
        {
            get { return this.show_possible; }
            set 
            {
                this.show_possible = value;
                this.Invalidate();
            }
        }

        /// <summary>
        /// Array of boolean.
        /// 0 : value 1 is possible.
        /// [...]
        /// i : value i+1 is possible.
        /// </summary>
        private bool[] possible = new bool[9];
        
        public bool IsPossible(ushort val)
        {
            int index = val - 1;
            return (0 <= index && index < this.possible.Length)
                ? this.possible[index]
                : false;
        }

        public void IsPossible_set(ushort val, bool is_possible)
        {
            int index = val - 1;
            if (0 <= index && index < this.possible.Length)
            {
                this.possible[index] = is_possible;
                this.Invalidate();
            }
        }

        #endregion

        #region OnPaint

        protected override void OnPaint(PaintEventArgs e)
        {
            SizeF size;
            Graphics g = e.Graphics;
            Brush brush = new SolidBrush(this.ForeColor);
            //
            string s = null;
            if (this.ShowValue)
            {
                if (this.Value != 0) s = this.Value.ToString();
            }
            else if (this.ShowValueString)
            {
                s = this.ValueString;
            }
            // (1) Value or ValueString
            if (s != null)
            {
                // real size
                size = g.MeasureString(s, this.Font);
                // scale transform
                g.ScaleTransform(this.Width / size.Width, this.Height / size.Height);
                // draw
                g.DrawString(s, this.Font, brush, 0, 0);
                //
                return;
            }
            // (2) Possible Values
            if (this.ShowPossibleValues)
            {
                // parameters of scale
                float scale_x = 0, scale_y = 0;
                for (int i = 0; i < 9; i++)
                {
                    size = g.MeasureString((i + 1).ToString(), this.Font);
                    if (scale_x < size.Width)
                        scale_x = size.Width;
                    if (scale_y < size.Height)
                        scale_y = size.Height;
                }
                scale_x = this.Width / (3 * scale_x);
                scale_y = this.Height / (3 * scale_y);
                //
                float x_inc = this.Width / 3, y_inc = this.Height / 3;
                for (int i = 0; i < 9; i++)
                {
                    g.ResetTransform();
                    // translate
                    float translate_x = x_inc * (i % 3),
                        translate_y = y_inc * ((i / 3) % 3);
                    g.TranslateTransform(translate_x, translate_y);
                    // scale
                    g.ScaleTransform(scale_x, scale_y);
                    //
                    if (this.possible[i])
                        g.DrawString((i + 1).ToString(), this.Font, brush, 0, 0);
                }
            }
        }
        
        #endregion
    }

}
