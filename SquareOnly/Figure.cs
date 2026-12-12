
using System.Threading;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    abstract class Figure
    {
        protected int centerX;
        protected int centerY;
        protected Form drawingForm;

        public Figure(Form drawingForm, int centerX, int centerY)
        {
            this.drawingForm = drawingForm;
            this.centerX = centerX;
            this.centerY = centerY;
        }

        public abstract void DrawBlack();

        public abstract void HideDrawingBackGround();

        public void MoveRight()
        {
            for (int i = 0; i < 50; i++)
            {
                DrawBlack();
                Thread.Sleep(100);
                HideDrawingBackGround();
                centerX++;
            }
        }
    }
}
