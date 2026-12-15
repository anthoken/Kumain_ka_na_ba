using System;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace MealMate
{
    public class MealStatusCheckBox : Control
    {
        public enum MealCheckState
        {
            NotLogged = 0,   // X mark
            Pending = 1,     // pending check mark (not saved yet)
            Logged = 2       // saved/logged check mark (locked)
        }

        private MealCheckState _checkState = MealCheckState.NotLogged;

        public MealStatusCheckBox()
        {
            SetStyle(ControlStyles.UserPaint |
                     ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer |
                     ControlStyles.ResizeRedraw |
                     ControlStyles.Selectable, true);
            Cursor = Cursors.Hand;
            Size = new Size(34, 34);
            BackColor = Color.FromArgb(59, 28, 6); // solid dark brown (matches meal rows); avoids transparent-control crash
            TabStop = true;
        }

        [DefaultValue(typeof(MealCheckState), "NotLogged")]
        public MealCheckState CheckState
        {
            get { return _checkState; }
            set
            {
                if (_checkState == value) return;
                _checkState = value;
                Invalidate();
                OnCheckStateChanged(EventArgs.Empty);
            }
        }

        [Browsable(false)]
        public bool IsLogged
        {
            get { return _checkState == MealCheckState.Logged; }
        }

        [Browsable(false)]
        public bool IsPending
        {
            get { return _checkState == MealCheckState.Pending; }
        }

        public event EventHandler CheckStateChanged;

        protected virtual void OnCheckStateChanged(EventArgs e)
        {
            EventHandler handler = CheckStateChanged;
            if (handler != null)
            {
                handler(this, e);
            }
        }

        protected override void OnClick(EventArgs e)
        {
            if (!IsLogged)
            {
                CheckState = (CheckState == MealCheckState.Pending) ? MealCheckState.NotLogged : MealCheckState.Pending;
            }
            base.OnClick(e);
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (IsLogged) return;

            if (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter)
            {
                CheckState = (CheckState == MealCheckState.Pending) ? MealCheckState.NotLogged : MealCheckState.Pending;
                e.Handled = true;
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int availW = Width - Padding.Left - Padding.Right - 2;
            int availH = Height - Padding.Top - Padding.Bottom - 2;
            int size = Math.Min(availW, availH);
            if (size < 10) size = 10;
            int x = Padding.Left + Math.Max(0, (availW - size) / 2);
            int y = Padding.Top + Math.Max(0, (availH - size) / 2);
            Rectangle box = new Rectangle(x, y, size, size);

            using (SolidBrush bg = new SolidBrush(Color.White))
            {
                g.FillRectangle(bg, box);
            }

            using (Pen border = new Pen(Color.FromArgb(59, 28, 6), 2))
            {
                g.DrawRectangle(border, box);
            }

            if (_checkState == MealCheckState.NotLogged)
            {
                // Draw black X
                int pad = Math.Max(5, size / 5);
                using (Pen pen = new Pen(Color.Black, 2.5f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    g.DrawLine(pen, box.Left + pad, box.Top + pad, box.Right - pad, box.Bottom - pad);
                    g.DrawLine(pen, box.Right - pad, box.Top + pad, box.Left + pad, box.Bottom - pad);
                }
            }
            else
            {
                // Draw black check mark (pending or logged)
                using (Pen pen = new Pen(Color.Black, 2.5f))
                {
                    pen.StartCap = LineCap.Round;
                    pen.EndCap = LineCap.Round;
                    Point p1 = new Point(box.Left + (int)(size * 0.22), box.Top + (int)(size * 0.52));
                    Point p2 = new Point(box.Left + (int)(size * 0.42), box.Bottom - (int)(size * 0.24));
                    Point p3 = new Point(box.Right - (int)(size * 0.20), box.Top + (int)(size * 0.24));
                    g.DrawLines(pen, new[] { p1, p2, p3 });
                }
            }

            if (Focused)
            {
                Rectangle focus = box;
                focus.Inflate(-3, -3);
                ControlPaint.DrawFocusRectangle(g, focus);
            }
        }
    }
}
