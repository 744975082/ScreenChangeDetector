using System;
using System.Drawing;
using System.Windows.Forms;

namespace ScreenChangeDetector
{
    public partial class RegionSelectorForm : Form
    {
        public Rectangle SelectedRegion { get; private set; }
        public Screen SelectedScreen { get; set; }

        private Point startPoint;
        private Point endPoint;
        private bool isSelecting = false;

        public RegionSelectorForm()
        {
            InitializeComponent();
            this.FormBorderStyle = FormBorderStyle.None;
            this.WindowState = FormWindowState.Maximized;
            this.BackColor = Color.Black;
            this.Opacity = 0.3;
            this.DoubleBuffered = true;
            this.Cursor = Cursors.Cross;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            startPoint = e.Location;
            isSelecting = true;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (isSelecting)
            {
                endPoint = e.Location;
                this.Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            isSelecting = false;

            int x = Math.Min(startPoint.X, endPoint.X);
            int y = Math.Min(startPoint.Y, endPoint.Y);
            int width = Math.Abs(startPoint.X - endPoint.X);
            int height = Math.Abs(startPoint.Y - endPoint.Y);

            // 确保最小尺寸为1x1
            if (width < 1) width = 1;
            if (height < 1) height = 1;

            // 使用屏幕绝对坐标
            SelectedRegion = new Rectangle(
                x + SelectedScreen.Bounds.X,
                y + SelectedScreen.Bounds.Y,
                width,
                height);

            this.DialogResult = DialogResult.OK;
            this.Close();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);

            if (isSelecting)
            {
                int x = Math.Min(startPoint.X, endPoint.X);
                int y = Math.Min(startPoint.Y, endPoint.Y);
                int width = Math.Abs(startPoint.X - endPoint.X);
                int height = Math.Abs(startPoint.Y - endPoint.Y);

                // 绘制红色边框（3像素宽）
                using (var pen = new Pen(Color.Red, 3))
                {
                    e.Graphics.DrawRectangle(pen, x, y, width, height);
                }
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyCode == Keys.Escape)
            {
                this.DialogResult = DialogResult.Cancel;
                this.Close();
            }
        }
    }
}