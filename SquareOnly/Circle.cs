
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    class Circle : Figure
    {
        private int radius;

        public Circle(Form drawingForm, int centerX, int centerY, int radius)
            : base(drawingForm, centerX, centerY)
        {
            this.radius = radius;
        }

        public override void DrawBlack()
        {
            using (Graphics graphics = drawingForm.CreateGraphics())
            {
                graphics.DrawEllipse(
                    Pens.Black,
                    centerX - radius,
                    centerY - radius,
                    2 * radius,
                    2 * radius
                );
            }
        }

        public override void HideDrawingBackGround()
        {
            using (Graphics graphics = drawingForm.CreateGraphics())
            using (Pen pen = new Pen(drawingForm.BackColor))
            {
                graphics.DrawEllipse(
                    pen,
                    centerX - radius,
                    centerY - radius,
                    2 * radius,
                    2 * radius
                );
            }
        }
    }
}
