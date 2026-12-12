
using System;
using System.Windows.Forms;

namespace WindowsFormsApplication1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Figure[] figures =
            {
                new Square(this, 50, 100, 50),
                new Circle(this, 130, 100, 25),
                new Rhomb(this, 210, 100, 60, 40)
            };

            foreach (Figure figure in figures)
            {
                figure.MoveRight();
            }
        }
    }
}
