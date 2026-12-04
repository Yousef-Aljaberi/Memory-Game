using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace Memory_Game
{
    internal class MyPicutreBox : PictureBox
    {
       public MyPicutreBox()
        {
            BorderStyle = BorderStyle.None;
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            GraphicsPath p = new GraphicsPath();

            p.AddEllipse(0, 0, Width, Height);

            Region = new Region(p);

            base.OnPaint(pevent);
        }
    }
}
