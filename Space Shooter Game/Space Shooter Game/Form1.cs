using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Space_Shooter_Game
{
    public class BackGround
    {
        public Rectangle rcSrc;
        public Rectangle rcDst;
        public Bitmap bkimg;
        public int speed;
    }
    public class SpaceShip
    {
        public Rectangle rcSrc1;
        public Rectangle rcDst1;
        public Bitmap img;

        public Rectangle rcSrc2;
        public Rectangle rcDst2;
        public int x, y;
        public Bitmap img2;
    }
    public class GameOV
    {
        public Rectangle rcSrc;
        public Rectangle rcDst;
        public Bitmap img;
    }
    public class Fire
    {
        public int iFrame;
        public List<Bitmap> img;
    }
    public class Explosion
    {
        public int iFrame2;
        public List<Bitmap> img2;
        public int x1, y1;

    }

    public class Rocket
    {
        public int x1, y1;
        public int iFrame;
        public List<Bitmap> img;


    }
    public class Astroids
    {
        public int x2, y2;
        public int iFrame;
        public Bitmap img3;
        public int Speed;
        public Rectangle rcSrc3;
        public Rectangle rcDst3;
        public int AN;
    }
    public class Enemy
    {
        public int x2, y2;
        public int iFrame;
        public Bitmap img3;
        public int Speed;
        public Rectangle rcSrc3;
        public Rectangle rcDst3;
        public int AN;
    }

    public partial class Form1 : Form
    {
        Bitmap off;
        bool NotLost = false;
        List<BackGround> BKGD = new List<BackGround>();
        List<BackGround> BKGD2 = new List<BackGround>();

        List<GameOV> GameOver = new List<GameOV>();
        List<Enemy> Enemies = new List<Enemy>(); 
        List<SpaceShip> SS = new List<SpaceShip>();
        List<Fire> F = new List<Fire>();
        List<Rocket> R = new List<Rocket>();
        List<Astroids> A = new List<Astroids>();
        List<Explosion> Explosions = new List<Explosion>();
        Timer tt = new Timer();
        int ctTick = 0;
        int Harder = 0;
        bool flaglvl2 = false;
        bool flaglvl3 = false;
        bool flaglvl4 = false;
        bool flaglvl5 = false;
        bool flaglvl6= false;
        
        int Score;
        public Form1()
        {
          
                this.Size = new Size(390, 500);
                this.Load += Form1_Load1;
                this.Paint += Form1_Paint1;
                this.KeyDown += Form1_KeyDown;

                tt.Interval = 100;
                tt.Start();
                tt.Tick += Tt_Tick;
            
        }

        private void Tt_Tick(object sender, EventArgs e)
        {
            
                if (ctTick % 30== 0)
                {
                    CreateAstroids();
                }
            if (flaglvl2 == true)
            {
                if (ctTick % 25 == 0)
                {
                    CreateAstroids();
                }
            }
            if (flaglvl3 == true)
            {
                if (ctTick % 20 == 0)
                {
                    CreateAstroids();
                }
            }
            if (flaglvl4 == true)
            {
                if (ctTick % 15 == 0)
                {
                    CreateAstroids();
                    
                }
            }
            if (flaglvl5 == true)
            {
                if (ctTick % 10 == 0)
                {
                    CreateAstroids();
                }
            }
            if (flaglvl5 == true)
            {
                if (ctTick % 10 == 0)
                {
                    CreateAstroids();
                }
            }
            if (flaglvl6 == true)
            {
                if (ctTick % 15 == 0)
                {
                    CreateAstroids();
                    
                }
             }

           // if (flaglvl4 == true)
           // {
           //     if (ctTick % 35 == 0)
           //     {
           //         CreateEnemy();
           //
           //     }
           // }
           // if (flaglvl5 == true)
           // {
           //     if (ctTick % 30== 0)
           //     {
           //         CreateEnemy();
           //
           //     }
           // }
           //
           // if (flaglvl6 == true)
           // {
           //     if (ctTick % 25 == 0)
           //     {
           //         CreateEnemy();
           //
           //     }
           // }
           //




            MoveRocket();
            //MoveEnemy();
                MoveAstroids();
                isHit();
                RemoveExplosion();
                ScoreBoard();
                Lose();
                CheckLevel();
               
            
            ctTick++;
            DrawDubb(this.CreateGraphics());
            
        }

        private void Form1_KeyDown(object sender, KeyEventArgs e)
        {
            if (NotLost == false)
            {
                SpaceShip ptrav = SS[0];
                switch (e.KeyCode)
                {
                    case Keys.Right:
                        SS[0].x += 7;
                        break;
                    case Keys.Left:
                        SS[0].x -= 7;
                        break;
                    case Keys.Up:
                        SS[0].y -= 7;
                        break;
                    case Keys.Down:
                        SS[0].y += 7;
                        break;
                }
                if (e.KeyCode == Keys.Space)
                {
                    CreateRocket();
                }
                if (e.KeyCode == Keys.R)
                {
                    ResetGame();
                }
                
                ptrav.rcSrc1 = new Rectangle(0, 0, ptrav.img.Width, ptrav.img.Height);
                ptrav.rcDst1 = new Rectangle(ptrav.x, ptrav.y, ptrav.img.Width, ptrav.img.Height);
                ptrav.rcSrc2 = new Rectangle(0, 0, ptrav.img2.Width, ptrav.img2.Height);
                ptrav.rcDst2 = new Rectangle(ptrav.x, ptrav.y + 10, ptrav.img2.Width, ptrav.img2.Height);
            }
           
        }




        private void Form1_Paint1(object sender, PaintEventArgs e)
        {
            DrawDubb(e.Graphics);
        }

        private void Form1_Load1(object sender, EventArgs e)
        {
            off = new Bitmap(ClientSize.Width, ClientSize.Height);
            CreateBackground();
            CreateSpaceship();
            CreateFire();

        }

        void DrawDubb(Graphics g)
        {
            Graphics g2 = Graphics.FromImage(off);
            if (NotLost == false)
            {
                DrawScene(g2);
            }
            g.DrawImage(off, 0, 0);
        }
        void DrawScene(Graphics g)
        {
           
                g.Clear(Color.Black);

                for (int i = 0; i < BKGD.Count; i++)
                {
                    BackGround ptrav = BKGD[i];
                    g.DrawImage(ptrav.bkimg, ptrav.rcDst, ptrav.rcSrc, GraphicsUnit.Pixel);
                }
                for (int i = 0; i < SS.Count; i++)
                {
                    SpaceShip ptrav = SS[i];
                    g.DrawImage(ptrav.img, ptrav.rcDst1, ptrav.rcSrc1, GraphicsUnit.Pixel);
                    g.DrawImage(ptrav.img2, ptrav.rcDst2, ptrav.rcSrc2, GraphicsUnit.Pixel);

                }
                for (int i = 0; i < F.Count; i++)
                {
                    Fire ptrav = F[i];



                    ptrav.iFrame++;


                    if (ptrav.iFrame >= ptrav.img.Count)
                        ptrav.iFrame = 0;


                    int k = ptrav.iFrame;
                    g.DrawImage(ptrav.img[k], SS[0].x + 13, SS[0].y + 10, ptrav.img[k].Width, ptrav.img[k].Height);
                }
                for (int i = 0; i < R.Count; i++)
                {
                    Rocket rocket = R[i];


                    rocket.iFrame = (rocket.iFrame + 1) % rocket.img.Count;
                    g.DrawImage(rocket.img[rocket.iFrame], rocket.x1, rocket.y1, rocket.img[rocket.iFrame].Width, rocket.img[rocket.iFrame].Height);
                }
                for (int i = 0; i < A.Count; i++)
                {
                    Astroids ptrav = A[i];
                    g.DrawImage(ptrav.img3, ptrav.x2, ptrav.y2, ptrav.img3.Width / 4, ptrav.img3.Height / 4);
                }
                for (int i = 0; i < Explosions.Count; i++)
                {
                    Explosion E = Explosions[i];

                    if (E.iFrame2 < 6)
                    {
                        E.iFrame2 = (E.iFrame2 + 1) % E.img2.Count;
                        g.DrawImage(E.img2[E.iFrame2], E.x1, E.y1, E.img2[E.iFrame2].Width, E.img2[E.iFrame2].Height);
                    }



                }
            for (int i = 0; i < Enemies.Count; i++)
            {
                Enemy ptrav = Enemies[i];
                g.DrawImage(ptrav.img3, ptrav.x2, ptrav.y2, ptrav.img3.Width /6 , ptrav.img3.Height / 6);
            }


            for (int i = 0; i < BKGD2.Count; i++)
            {
                BackGround ptrav = BKGD2[i];
                g.DrawImage(ptrav.bkimg, ptrav.rcDst, ptrav.rcSrc, GraphicsUnit.Pixel);
            }
            for (int i = 0; i < GameOver.Count; i++)
            {
                GameOV ptrav = GameOver[i];
                g.DrawImage(ptrav.img, ptrav.rcDst, ptrav.rcSrc, GraphicsUnit.Pixel);

            }

        }
            void CreateBackground()
            {
                BackGround pnn = new BackGround();
                pnn.bkimg = new Bitmap("SpaceBk.png");
                pnn.rcSrc = new Rectangle(pnn.bkimg.Width / 2, 0, pnn.bkimg.Width / 2, pnn.bkimg.Height);
                pnn.rcSrc = new Rectangle(0, 0, pnn.bkimg.Width / 2, pnn.bkimg.Height);
                pnn.rcSrc = new Rectangle(0, 0, pnn.bkimg.Width, pnn.bkimg.Height);
                pnn.rcDst = new Rectangle(800, 300, pnn.bkimg.Width / 2, pnn.bkimg.Height);
                pnn.rcDst = new Rectangle(0, 0, pnn.bkimg.Width / 4, pnn.bkimg.Height / 4);
                pnn.rcDst = new Rectangle(0, 0, this.ClientSize.Width, this.ClientSize.Height);
                BKGD.Add(pnn);
            }

            void CreateSpaceship()
            {
                SpaceShip pnn = new SpaceShip();
                pnn.x = 150;
                pnn.y = 400;
                pnn.img = new Bitmap("FSpaceShip.png");
                pnn.rcSrc1 = new Rectangle(0, 0, pnn.img.Width, pnn.img.Height);
                pnn.rcDst1 = new Rectangle(pnn.x, pnn.y, pnn.img.Width, pnn.img.Height);
                pnn.img2 = new Bitmap("Engine.png");
                pnn.rcSrc2 = new Rectangle(0, 0, pnn.img2.Width, pnn.img2.Height);
                pnn.rcDst2 = new Rectangle(pnn.x, pnn.y + 10, pnn.img2.Width, pnn.img2.Height);
                SS.Add(pnn);
            }
       
        void CreateFire()
            {
                Fire pnn = new Fire();
                pnn.img = new List<Bitmap>();
                for (int i = 0; i < 4; i++)
                {
                    Bitmap im = new Bitmap((i + 1) + ".png");
                    im.MakeTransparent(im.GetPixel(0, 0));
                    pnn.img.Add(im);
                }
                F.Add(pnn);
            }
            void CreateRocket()
            {
                SpaceShip ship = SS[0];
                Rocket pnn = new Rocket();

                pnn.x1 = ship.x + 21;
                pnn.y1 = ship.y - 13;
                pnn.img = new List<Bitmap>();
                for (int i = 0; i < 3; i++)
                {
                    Bitmap im = new Bitmap("R" + (i + 1) + ".png");
                    im.MakeTransparent(im.GetPixel(0, 0));
                    pnn.img.Add(im);
                }
                R.Add(pnn);


            }
            void MoveRocket()

            {
                for (int i = 0; i < R.Count; i++)
                {
                    Rocket ptrav = R[i];
                    ptrav.y1 -= 5;
                    ptrav.iFrame++;
                    if (ptrav.y1 < 0)
                    {
                        R.Remove(ptrav);
                    }

                    if (ptrav.iFrame >= ptrav.img.Count)
                    {
                        ptrav.iFrame = 0;
                    }
                }

            }
            void CreateAstroids()
            {
                Random RR = new Random();
                Random RR2 = new Random();

                Astroids pnn = new Astroids();
                pnn.AN = RR2.Next(1, 4);
                pnn.x2 = RR.Next(this.ClientSize.Width);
                pnn.y2 = 0;
                pnn.img3 = new Bitmap("A" + pnn.AN + ".png");
                pnn.Speed = RR.Next(5, 20);


                pnn.rcSrc3 = new Rectangle(0, 0, pnn.img3.Width, pnn.img3.Height);
                pnn.rcDst3 = new Rectangle(pnn.x2, pnn.y2, pnn.img3.Width, pnn.img3.Height);

                A.Add(pnn);
            }
            void MoveAstroids()
            {
                for (int i = 0; i < A.Count; i++)
                {
                    Astroids ptrav = A[i];
                    ptrav.y2 += 10;
                    ptrav.iFrame++;



                }
            }
            void isHit()
            {
                for (int i = 0; i < R.Count; i++)
                {
                    Rocket rocket = R[i];
                    int rocketWidth = rocket.img[0].Width;
                    int rocketHeight = rocket.img[0].Height;
                    int rocketX = rocket.x1;
                    int rocketY = rocket.y1;

                    for (int j = 0; j < A.Count; j++)
                    {
                        Astroids asteroid = A[j];
                        int asteroidWidth = asteroid.img3.Width / 4;
                        int asteroidHeight = asteroid.img3.Height / 4;
                        int asteroidX = asteroid.x2;
                        int asteroidY = asteroid.y2;



                        if (rocketX < asteroidX + asteroidWidth &&
                    rocketX + rocketWidth > asteroidX &&
                    rocketY < asteroidY + asteroidHeight &&
                    rocketY + rocketHeight > asteroidY)
                        {
                        Score += 10;

                            R.Remove(rocket);
                            A.Remove(asteroid);
                        
                            Explosion pnn = new Explosion();
                        if (pnn.iFrame2<6)
                        { pnn.img2 = new List<Bitmap>();
                            pnn.x1 = asteroidX;
                            pnn.y1 = asteroidY;
                            for (int k = 0; k < 6; k++)
                            {
                                Bitmap im = new Bitmap("exp" + (k + 1) + ".png");
                                im.MakeTransparent(im.GetPixel(0, 0));
                                pnn.img2.Add(im);
                            }
                            Explosions.Add(pnn);
                                  
                        }

                            break;
                        }
                    }
                }

            }
            void RemoveExplosion()
        {
            for(int i=0;i<Explosions.Count; i++)
            {
                if (Explosions[i].iFrame2 >= 5)
                {
                    Explosions.RemoveAt(i);
                }
            }
        }
        void Lose()
        {
            for (int i = 0; i < SS.Count; i++)
            {
               SpaceShip ship = SS[i];
                int ShipWidth = ship.img.Width;
                int ShipHeight = ship.img.Height;
                int ShipX = SS[i].x;
                int ShipY = SS[i].y;

                for (int j = 0; j < A.Count; j++)
                {
                    Astroids asteroid = A[j];
                    int asteroidWidth = asteroid.img3.Width / 4;
                    int asteroidHeight = asteroid.img3.Height / 4;
                    int asteroidX = asteroid.x2;
                    int asteroidY = asteroid.y2;



                    if (ShipX < asteroidX + asteroidWidth &&
                ShipX + ShipWidth > asteroidX &&
                ShipY < asteroidY + asteroidHeight &&
                ShipY + ShipHeight > asteroidY)
                    {

                        
                        BackGround pnn = new BackGround();
                        pnn.bkimg = new Bitmap("SpaceBk.png");
                        pnn.rcSrc = new Rectangle(pnn.bkimg.Width / 2, 0, pnn.bkimg.Width / 2, pnn.bkimg.Height);
                        pnn.rcSrc = new Rectangle(0, 0, pnn.bkimg.Width / 2, pnn.bkimg.Height);
                        pnn.rcSrc = new Rectangle(0, 0, pnn.bkimg.Width, pnn.bkimg.Height);
                        pnn.rcDst = new Rectangle(800, 300, pnn.bkimg.Width / 2, pnn.bkimg.Height);
                        pnn.rcDst = new Rectangle(0, 0, pnn.bkimg.Width / 4, pnn.bkimg.Height / 4);
                        pnn.rcDst = new Rectangle(0, 0, this.ClientSize.Width, this.ClientSize.Height);
                        BKGD2.Add(pnn);

                        GameOV cnn = new GameOV();
                        cnn.img = new Bitmap("GameOver.png");
                        cnn.rcSrc = new Rectangle(0, 0, cnn.img.Width , cnn.img.Height);
                       
                       
                        cnn.rcDst = new Rectangle(this.ClientSize.Width/4, this.ClientSize.Height/4 , cnn.img.Width , cnn.img.Height);
                        GameOver.Add(cnn);
                        
                        

                    }
                    
                }
            }
            
        }
        void ScoreBoard()
        {
            this.Text = "Level 1 Score: "+Score;
            if (flaglvl2 == true)
            {
                this.Text = "Level 2 Score: " + Score;
            }
            if (flaglvl3 == true)
            {
                this.Text = "Level 3 Score: " + Score;
            }
            if (flaglvl4 == true)
            {
                this.Text = "Level 4 Score: " + Score;
            }
            if (flaglvl5 == true)
            {
                this.Text = "Level 5 Score: " + Score;
            }
            if (flaglvl6 == true)
            {
                this.Text = "Highest Level Survive. Score: " + Score;
            }

        }
        void ResetGame()
        {
            NotLost = false;
            BKGD.Clear();
            BKGD2.Clear();
            GameOver.Clear();
            SS.Clear();
            F.Clear();
            R.Clear();
            A.Clear();
            Enemies.Clear();
            Explosions.Clear();
            ctTick = 0;
            Score = 0;
            flaglvl2 = false;
            flaglvl3 = false;
            flaglvl4 = false;
            flaglvl5 = false;
            flaglvl6 = false;
            CreateBackground();
            CreateSpaceship();
            CreateFire();

            tt.Start(); 
        }
        void CheckLevel()
        {
            if (Score >= 50&&Score<100)
            {
                flaglvl2 = true;
            }
            if (Score >= 100 && Score < 150)
            {
                flaglvl3 = true;
            }
            if (Score >= 150 && Score < 200)
            {
                flaglvl4 = true;
            }
            if (Score >= 200 && Score<350 )
            {
                flaglvl5 = true;
            }
            if (Score >= 350)
            {
                flaglvl6 = true;
            }

        }
        //void CreateEnemy()
        //{
        //    Random RR2 = new Random();
        //    
        //
        //    Enemy pnn = new Enemy();
        // 
        //    pnn.x2 = RR2.Next(this.ClientSize.Width);
        //    pnn.y2 = 0;
        //    pnn.img3 = new Bitmap( "EnemyS.png");
        //    pnn.Speed = RR2.Next(5, 20);
        //
        //
        //    pnn.rcSrc3 = new Rectangle(0, 0, pnn.img3.Width, pnn.img3.Height);
        //    pnn.rcDst3 = new Rectangle(pnn.x2, pnn.y2, pnn.img3.Width, pnn.img3.Height);
        //
        //    Enemies.Add(pnn);
        //}
        //void MoveEnemy()
        //{
        //    for (int i = 0; i < Enemies.Count; i++)
        //    {
        //        Enemy ptrav = Enemies[i];
        //        ptrav.y2 += 5;
        //        ptrav.iFrame++;
        //    }
        //}


    }
}

