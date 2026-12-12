
using System.Drawing;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    class Rhomb : Figure
    {
        private int horDiagLen;
        private int vertDiagLen;

        public Rhomb(Form drawingForm, int centerX, int centerY, int horDiagLen, int vertDiagLen)
            : base(drawingForm, centerX, centerY)
        {
            this.horDiagLen = horDiagLen;
            this.vertDiagLen = vertDiagLen;
        }

        private Point[] GetCurrPoints()
        {
            return new Point[]
            {
                new Point(centerX - horDiagLen / 2, centerY),
                new Point(centerX, centerY - vertDiagLen / 2),
                new Point(centerX + horDiagLen / 2, centerY),
                new Point(centerX, centerY + vertDiagLen / 2)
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
