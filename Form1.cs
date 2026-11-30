using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Memory_Game
{
    public partial class Form1 : Form
    {
        struct GameInfo
        {
            public int NumberOfPaires;
            public int MachesPaires;
            public Color OriginalColor;
            public MyPicutreBox Click1;
            public MyPicutreBox Click2;
            public int Count;


        }

        Image QustionImage = Properties.Resources.Q;
        GameInfo gameInfo = new GameInfo();

        MyPicutreBox pic;
        Panel pnlImagesContainer;
        List<Image> GameImages;
        Timer timer1;
        Timer timer2;
        Button btnRestart;



        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            InitializeGameControls();

            StartGame();


        }


        void InitializeGameControls()
        {
            //panel
            pnlImagesContainer = new Panel()
            {
                Width = 900,
                Height = 800,
                Location = new Point(250, 100),
                BorderStyle = BorderStyle.FixedSingle
            };
            Controls.Add(pnlImagesContainer);

            //timer2
            timer1 =new Timer();
            timer1.Interval = 600;
            timer1.Tick += Timer_Tick;

            //timer1
            timer2=new Timer();
            timer2.Interval = 3000;
            timer2.Tick += Timer2_Tick;

            //restart button
            btnRestart=new Button();
            btnRestart.Text = "Restart";
            btnRestart.Size = new Size(150, 80);
            btnRestart.TabIndex = 0;
            btnRestart.Location = new Point(30, pnlImagesContainer.Bottom + 30);
            btnRestart.Click += BtnRestart_Click;
            Controls.Add(btnRestart);
          
            InitializeImageBoxes(4);
        }

        void InitializeImageBoxes(int Count)
        {
            int top = 30, left = 30, space = 60;


            for (int i = 0; i < Count; i++)
            {
                for (int j = 0; j < Count; j++)
                {
                    pic = new MyPicutreBox()
                    {
                        Location = new Point(left, top),
                        Width = 150,
                        Height = 150,
                        BackgroundImage = QustionImage,
                        BackgroundImageLayout = ImageLayout.Zoom,
                        Name = $"{i}_{j}",


                    };
                    pic.MouseMove += MouseMove;
                    pic.MouseLeave += MouseLeave;
                    pic.Click += OnClick;
                    pnlImagesContainer.Controls.Add(pic);
                    left = pic.Right + space;
                }

                top += pic.Height + 40;
                left = 30;


            }
        }

        private void BtnRestart_Click(object sender, EventArgs e)
        {
            StartGame();
        }

        private void Timer2_Tick(object sender, EventArgs e)
        {
            foreach(MyPicutreBox p in pnlImagesContainer.Controls)
            {
                p.BackgroundImage = QustionImage;
            }
            timer2.Stop();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            CheckMaches();
            timer1.Stop();
        }

       


        void CheckMaches()
        {
            if (gameInfo.Click1.Tag == gameInfo.Click2.Tag)
            {
                gameInfo.MachesPaires++;

                if (gameInfo.MachesPaires == gameInfo.NumberOfPaires)
                {
                    EndGame();
                    return;
                }
                else
                {
                    gameInfo.Click1 = null;
                    gameInfo.Click2 = null;
                }
            }

            else
            {
                gameInfo.Click1.BackgroundImage = QustionImage;
                gameInfo.Click2.BackgroundImage = QustionImage;

                gameInfo.Click1 = null;
                gameInfo.Click2 = null;
            }
        }



        List<Image> AllImages = new List<Image>
        {
            Properties.Resources.peach,
            Properties.Resources.corn,
            Properties.Resources.apple,
            Properties.Resources.Humberger,
            Properties.Resources.pineapple,
            Properties.Resources.pizza,
            Properties.Resources.cheese,
            Properties.Resources.strawberry
        };
        void StartGame()
        {
            gameInfo.MachesPaires = 0;
            gameInfo.NumberOfPaires = 8;
            gameInfo.Count = gameInfo.NumberOfPaires * gameInfo.NumberOfPaires;

            gameInfo.Click1 = null;
            gameInfo.Click2 = null;

            List<Image> GameImages = new List<Image>();

            GameImages.AddRange(AllImages);
            GameImages.AddRange(AllImages);

            Random r=new Random();
            int index;

           foreach(MyPicutreBox pic in pnlImagesContainer.Controls.OfType<MyPicutreBox>())
            {
                index = r.Next(0, GameImages.Count);

                pic.Tag = GameImages[index];
                pic.BackgroundImage = GameImages[index];
                GameImages.RemoveAt(index);

            }

           timer2.Start();


        }
        void EndGame()
        {
            MessageBox.Show("End Game");
        }

        private void OnClick(object sender, EventArgs e)
        {
            MyPicutreBox picCliked = (MyPicutreBox)sender;

            if (picCliked.BackgroundImage != QustionImage)
            {
                return;
            }

            picCliked.BackgroundImage = (Image)picCliked.Tag;

            if (gameInfo.Click1 == null)
            {
                gameInfo.Click1 = picCliked;

            }

            else if (gameInfo.Click2 == null)
            {
                gameInfo.Click2 = picCliked;
                timer1.Start();
            }


        }

        private void MouseLeave(object sender, EventArgs e)
        {
            MyPicutreBox pic = (MyPicutreBox)sender;
            pic.BackColor = gameInfo.OriginalColor;
        }

        private void MouseMove(object sender, EventArgs e)
        {
            MyPicutreBox pic = (MyPicutreBox)sender;

            pic.BackColor = Color.Yellow;
        }
    }
}
