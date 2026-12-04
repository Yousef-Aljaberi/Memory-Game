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
            public MyPicutreBox FirstPictureBox;
            public MyPicutreBox SecendPictureBox;
            public int Count;
        }

        Image QustionImage = Properties.Resources.Q;
        GameInfo gameInfo = new GameInfo();

        MyPicutreBox pic;
        Panel pnlImagesContainer;
        List<Image> GameImages;
        Timer SwichImagesTimer;
        Timer StartGameTimer;
        Timer GameTimeTimer;
        Timer HinitsTimer;
        CircleButton btnRestart;
        CircleButton btnHints;
        Label lblTitel;
        Random random = new Random();


        int Seconds = 0;
        int Minutes = 0;
        Label lblTimer;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            this.Text = "Memory Game 🤔";
            this.BackColor = Color.FromArgb(248, 250, 252);
          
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
                Location = new Point(250, 200),
                BorderStyle = BorderStyle.None,
                BackColor = Color.FromArgb(224, 242, 254)


            };
            Controls.Add(pnlImagesContainer);

            // Title lable

            lblTitel = new Label();
            lblTitel.Text = "Memory Game";
            lblTitel.Font = new Font("Segoe UI", 20, FontStyle.Bold);
            lblTitel.Size = new Size(600, 100);
            lblTitel.Location = new Point((this.ClientSize.Width - lblTitel.Width) / 2, 26);
            lblTitel.TextAlign = ContentAlignment.MiddleCenter;
            lblTitel.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitel.BackColor = Color.Transparent;
            Controls.Add(lblTitel);

            //timer2
            SwichImagesTimer = new Timer();
            SwichImagesTimer.Interval = 200;

            SwichImagesTimer.Tick += (s, e) =>
            {
                CheckMaches();
                SwichImagesTimer.Stop();
            };

            //timer1
            StartGameTimer = new Timer();
            StartGameTimer.Interval = 1500;
            StartGameTimer.Tick += Timer2_Tick;


            //timer3

            GameTimeTimer = new Timer();
            GameTimeTimer.Interval = 1000;

            //timer3 event
            GameTimeTimer.Tick += (s, e) =>
             {
                 Seconds++;
                 if (Seconds >= 60)
                 {
                     Minutes++;
                     Seconds = 0;
                 }
                 lblTimer.Text = $"Time: {Minutes} : {Seconds}s";
             };


            //Hinits timer
            HinitsTimer = new Timer();
            HinitsTimer.Interval = 1000;
            HinitsTimer.Tick += HinitsTimer_Tick; ;


            //lblTimer
            lblTimer = new Label()
            {
                Text = $"Time: {Minutes} : {Seconds}s",

                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                AutoSize = true,
                BackColor = Color.Transparent,
                ForeColor = Color.FromArgb(234, 88, 12)
            };

            Controls.Add(lblTimer);

            int x = pnlImagesContainer.Right - lblTimer.Width;
            int y = pnlImagesContainer.Top - lblTimer.Height;

            lblTimer.Location = new Point(x, y);

            //restart button
            btnRestart = new CircleButton();
            btnRestart.Text = "Restart";
            btnRestart.Size = new Size(250, 150);
            btnRestart.TabIndex = 0;
            btnRestart.ForeColor = Color.White;
            btnRestart.BackColor = Color.FromArgb(52, 152, 219);
            btnRestart.Location = new Point(400, pnlImagesContainer.Bottom + 30);
            btnRestart.Click += (s, e) =>
            {
                StartGame();
            };
            Controls.Add(btnRestart);

            btnHints = new CircleButton();

            //hints button
            btnHints.Text = "Hints";
            btnHints.Size = new Size(250, 150);
            btnHints.TabIndex = 1;
            btnHints.ForeColor = Color.White;
            btnHints.BackColor = Color.FromArgb(245, 158, 11);
            btnHints.Location = new Point(btnRestart.Right + 100, pnlImagesContainer.Bottom + 30);
            btnHints.Click += BtnHints_Click;

            Controls.Add(btnHints);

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

        void StartGame()
        {
            Seconds = 0;
            Minutes = 0;

            gameInfo.MachesPaires = 0;
            gameInfo.NumberOfPaires = 8;
            gameInfo.Count = gameInfo.NumberOfPaires * gameInfo.NumberOfPaires;

            gameInfo.FirstPictureBox = null;
            gameInfo.SecendPictureBox = null;


            btnHints.Visible = true;

            List<Image> GameImages = new List<Image>();

            GameImages.AddRange(AllImages);
            GameImages.AddRange(AllImages);

            for (int i = 0; i < GameImages.Count-1; i++)
            {
                int index1 = (random.Next(0, GameImages.Count));

                Image temp=GameImages[i];
                GameImages[i]=GameImages[index1];
                GameImages[index1] = temp;
            }


            int j = 0;
            foreach(MyPicutreBox pic in pnlImagesContainer.Controls)
            {
                pic.BackgroundImage=GameImages[j];
                pic.Tag=GameImages[j];
                pic.Enabled = true;
                j++;
            }
            StartGameTimer.Start();
        }

        private void HinitsTimer_Tick(object sender, EventArgs e)
        {
            btnHints.Visible = false;


            foreach (MyPicutreBox p in pnlImagesContainer.Controls)
            {
                if (p.Enabled)
                {
                    p.BackgroundImage = QustionImage;
                }
            }
            HinitsTimer.Stop();
        }

        private void BtnHints_Click(object sender, EventArgs e)
        {
            foreach (MyPicutreBox p in pnlImagesContainer.Controls.OfType<MyPicutreBox>())
            {
                if (p.Enabled)
                {
                    p.BackgroundImage = (Image)p.Tag;
                }
            }

            HinitsTimer.Start();

        }

        private void Timer2_Tick(object sender, EventArgs e)
        {
            foreach (MyPicutreBox p in pnlImagesContainer.Controls)
            {
                p.BackgroundImage = QustionImage;
            }
            StartGameTimer.Stop();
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


        void EndGame()
        {
            GameTimeTimer.Stop();
            MessageBox.Show("👏👏 Amazing, You have a strong Memory💪💪");

            DialogResult result = MessageBox.Show("Do you want to play another roune?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Information);

            if (result == DialogResult.Yes)
            {
                StartGame();
            }
        }

        void CheckMaches()
        {
            if (gameInfo.FirstPictureBox.Tag == gameInfo.SecendPictureBox.Tag)
            {
                gameInfo.MachesPaires++;
                gameInfo.FirstPictureBox.Enabled = false;
                gameInfo.SecendPictureBox.Enabled = false;

                if (gameInfo.MachesPaires == gameInfo.NumberOfPaires)
                {
                    EndGame();
                    return;
                }
                else
                {
                    gameInfo.FirstPictureBox = null;
                    gameInfo.SecendPictureBox = null;
                }
            }

            else
            {
                gameInfo.FirstPictureBox.BackgroundImage = QustionImage;
                gameInfo.SecendPictureBox.BackgroundImage = QustionImage;

                gameInfo.FirstPictureBox = null;
                gameInfo.SecendPictureBox = null;
            }
        }
        private void OnClick(object sender, EventArgs e)
        {
            if (StartGameTimer.Enabled || HinitsTimer.Enabled)
                return;


            if (!GameTimeTimer.Enabled)
            {
                GameTimeTimer.Start();
            }

            if (gameInfo.FirstPictureBox != null && gameInfo.SecendPictureBox != null)
                return;

            MyPicutreBox picCliked = (MyPicutreBox)sender;

            if (picCliked.BackgroundImage != QustionImage)
            {
                return;
            }

            picCliked.BackgroundImage = (Image)picCliked.Tag;

            if (gameInfo.FirstPictureBox == null)
            {
                gameInfo.FirstPictureBox = picCliked;

            }

            else if (gameInfo.SecendPictureBox == null)
            {
                gameInfo.SecendPictureBox = picCliked;
                SwichImagesTimer.Start();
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

            pic.BackColor = Color.FromArgb(186, 230, 253);
        }
    }
}
