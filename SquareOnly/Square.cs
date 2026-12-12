
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    class Square : Figure
    {
        private int sideLength;

        public Square(Form drawingForm, int centerX, int centerY, int sideLength)
            : base(drawingForm, centerX, centerY)
        {
            this.sideLength = sideLength;
        }

        private Point[] GetCurrPoints()
        {
            int size = sideLength / 2;

            return new Point[]
            {
                new Point(centerX - size, centerY - size),
                new Point(centerX - size, centerY + size),
                new Point(centerX + size, centerY + size),
                new Point(centerX + size, centerY - size)
            };
        }

        public override void DrawBlack()
        {
            using (Graphics graphics = drawingForm.CreateGraphics())
            {
                graphics.DrawPolygon(Pens.Black, GetCurrPoints());
            }
        }

        public override void HideDrawingBackGround()
        {
            using (Graphics graphics = drawingForm.CreateGraphics())
            using (Pen pen = new Pen(drawingForm.BackColor))
            {
                graphics.DrawPolygon(pen, GetCurrPoints());
            }
        }
    }
}
