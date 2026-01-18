using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography.X509Certificates;
using System.Threading;

namespace MonoGameFinal
{
    public class Game1 : Game
    {
        GraphicsDeviceManager graphics;
        SpriteBatch spriteBatch;
        int jumpCount;
        KeyboardState previousKeyboard;
        Texture2D background;
        Texture2D playerTexture;
        Texture2D platformTexture;
        Texture2D rockTexture;
        Texture2D fireballTexture;
        Texture2D acidTexture;
        Texture2D fireTexture;
        Texture2D doorTexture;
        Texture2D basamakSolUstTexture;
        Texture2D basamakOrtaSagTexture;
        Texture2D basamakOrtaSolTexture;
        Texture2D basamakSagUstTexture;
        Texture2D tabelaTexture;
        Texture2D endGameTexture;
        Texture2D okTexture;
        Texture2D door2Texture;

        Rectangle player;
        Vector2 playerVelocity;

        const float gravity = 0.6f;
        const float jumpPower = -12f;
        bool isOnGround = false;
        bool isGameOver = false;
        float gameTimer;
        SpriteFont font;

        Rectangle platform;
        Rectangle door;
        Rectangle door2;
        Rectangle basamakSolUst;
        Rectangle basamakOrtaSol;
        Rectangle basamakOrtaSağ;
        Rectangle basamakSagUst;
        Rectangle tabela;
        Rectangle endGame;
        Rectangle ok;

        List<Rectangle> rocks = new();
        List<Rectangle> fireballs = new();
        List<Rectangle> acidPits = new();
        List<Rectangle> firePits = new();

        Random random = new();

        public Game1()
        {
            graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            graphics.PreferredBackBufferWidth = 1000;
            graphics.PreferredBackBufferHeight = 600;
            graphics.ApplyChanges();

            ResetGame();
            Start();

            base.Initialize();
        }

        protected override void LoadContent()
        {
            spriteBatch = new SpriteBatch(GraphicsDevice);

            background = LoadTexture("background.png");
            playerTexture = LoadTexture("player.png");
            platformTexture = LoadTexture("platform.png");
            rockTexture = LoadTexture("rock.png");
            fireballTexture = LoadTexture("fireball.png");
            acidTexture = LoadTexture("acid.png");
            fireTexture = LoadTexture("fire.png");
            doorTexture = LoadTexture("kapi.png");
            basamakSolUstTexture = LoadTexture("basamaksolust.png");
            basamakOrtaSagTexture = LoadTexture("basamakortasag.png");
            basamakOrtaSolTexture = LoadTexture("basamakortasol.png");
            basamakSagUstTexture = LoadTexture("basamaksagust.png");
            tabelaTexture = LoadTexture("tabela.png");
            endGameTexture = LoadTexture("endgame.png");
            okTexture = LoadTexture("ok.png");
            font = Content.Load<SpriteFont>("File");
            door2Texture = LoadTexture("kapi.png");
        }


        Texture2D LoadTexture(string fileName)
        {
            using var stream = File.OpenRead(Path.Combine("Assets", fileName));
            return Texture2D.FromStream(GraphicsDevice, stream);
        }

        public void Start()
        {
            gameTimer = 0f;

            rocks.Clear();

            fireballs.Clear();

            acidPits.Clear();

            firePits.Clear();



            door = new Rectangle(945, 415, 70, 100);
            basamakSolUst = new Rectangle(0, 100, 260, 120);
            basamakOrtaSol = new Rectangle(370, 200, 145, 54);
            basamakOrtaSağ = new Rectangle(550, 135, 145, 50);
            basamakSagUst = new Rectangle(810, 117, 190, 80);
            tabela = new Rectangle(929, 80, 43, 39);
            endGame = new Rectangle(0, 0, 1000, 600);
            ok = new Rectangle(940, 285, 70, 120);
            door2 = new Rectangle(0, 10, 70, 100);
            

            for (int i = 0; i < 10; i++)
            {
                int mesafe = random.Next(50, 400);

                rocks.Add(new Rectangle(300 + i * mesafe, 460, 40, 40));
            }




            for (int i = 0; i < 10; i++)

                acidPits.Add(new Rectangle(500 + i * 300, 499, 60, 90));



            for (int i = 0; i < 5; i++)

                firePits.Add(new Rectangle(650 + i * 300, 496, 60, 100));



            for (int i = 0; i < 30; i++)

                fireballs.Add(new Rectangle(300 + i * 100, -random.Next(600), 32, 32));
        }
        
        
        public void ResetGame()
        {
            jumpCount = 0;

            player = new Rectangle(100, 460, 40, 40);

            playerVelocity = Vector2.Zero;

            platform = new Rectangle(0, 500, 1000, 100);
        }

        public void DoorEffect()
        {
            player = new Rectangle(20, 50, 40, 40);

            playerVelocity = Vector2.Zero;

        }


        protected override void Update(GameTime gameTime)
        {
            var currentKeyboard = Keyboard.GetState();
            Random random = new Random();

            var keyboard = Keyboard.GetState();

            if (currentKeyboard.IsKeyDown(Keys.Escape))
                Exit();

            if (isGameOver)
            {
    
                if (currentKeyboard.IsKeyDown(Keys.Enter))
                {
                    ResetGame();
                    Start();
                    isGameOver = false;
                }
                
            }


            else
            {
                gameTimer += (float)gameTime.ElapsedGameTime.TotalSeconds;

                if ((currentKeyboard.IsKeyDown(Keys.Space) && !previousKeyboard.IsKeyDown(Keys.Space)) || (currentKeyboard.IsKeyDown(Keys.W) && !previousKeyboard.IsKeyDown(Keys.W)))
                {

                    if (jumpCount < 2)
                    {
                        playerVelocity.Y = jumpPower;
                        isOnGround = false;
                        jumpCount++;
                    }
                }

                if (keyboard.IsKeyDown(Keys.Escape))
                    Exit();

                if (keyboard.IsKeyDown(Keys.A))
                    player.X -= 5;
                if (keyboard.IsKeyDown(Keys.D))
                    player.X += 5;




                playerVelocity.Y += gravity;
                player.Y += (int)playerVelocity.Y;

                if (player.Intersects(platform))
                {
                    player.Y = platform.Y - player.Height;
                    playerVelocity.Y = 0;
                    isOnGround = true;
                    jumpCount = 0;
                }

                if (player.Intersects(basamakSolUst))
                {

                    playerVelocity.Y = 0;
                    isOnGround = true;
                    jumpCount = 0;
                }

                if (player.Intersects(basamakOrtaSol))
                {

                    playerVelocity.Y = 0;
                    isOnGround = true;
                    jumpCount = 0;
                }

                if (player.Intersects(basamakOrtaSağ))
                {

                    playerVelocity.Y = 0;
                    isOnGround = true;
                    jumpCount = 0;
                }

                if (player.Intersects(basamakSagUst))
                {
                    playerVelocity.Y = 0;
                    isOnGround = true;
                    jumpCount = 0;
                }


                if (player.Intersects(door))
                {
                    DoorEffect();
                }

                if (player.Intersects(tabela))
                {
                    isGameOver = true;
                }

                foreach (var rock in rocks)
                {
                    if (player.Intersects(rock))
                        ResetGame();
                }

                foreach (var pit in acidPits)
                {
                    if (player.Intersects(pit))
                        ResetGame();
                }

                foreach (var pit in firePits)
                {
                    if (player.Intersects(pit))
                        ResetGame();
                }


                for (int i = 0; i < rocks.Count; i++)
                {
                    rocks[i] = new Rectangle(rocks[i].X - 3, rocks[i].Y, rocks[i].Width, rocks[i].Height);
                    int rastMes = random.Next(1000, 2000);
                    if (rocks[i].X < -50)
                    {
                        rocks[i] = new Rectangle(rastMes, rocks[i].Y, rocks[i].Width, rocks[i].Height);
                    }

                }

                for (int i = 0; i < fireballs.Count; i++)
                {
                    fireballs[i] = new Rectangle(fireballs[i].X, fireballs[i].Y + 6, fireballs[i].Width, fireballs[i].Height);

                    if (fireballs[i].Y > 600)
                        fireballs[i] = new Rectangle(fireballs[i].X, -random.Next(600), fireballs[i].Width, fireballs[i].Height);

                    if (player.Intersects(fireballs[i]))
                        ResetGame();
                }


                previousKeyboard = currentKeyboard;

            }
            
            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            spriteBatch.Begin();

            string timer = "Time: " + gameTimer.ToString("0,0");
            

            spriteBatch.Draw(background, new Rectangle(0, 0, 1000, 600), Color.White);
            spriteBatch.Draw(platformTexture, platform, Color.White);
            spriteBatch.Draw(playerTexture, player, Color.White);
            spriteBatch.Draw(doorTexture, door, Color.White);
            spriteBatch.Draw(basamakSolUstTexture, basamakSolUst, Color.White);
            spriteBatch.Draw(basamakOrtaSolTexture, basamakOrtaSol, Color.White);
            spriteBatch.Draw(basamakOrtaSagTexture, basamakOrtaSağ, Color.White);
            spriteBatch.Draw(basamakSagUstTexture, basamakSagUst, Color.White);
            spriteBatch.Draw(tabelaTexture, tabela, Color.White);
            spriteBatch.Draw(okTexture, ok, Color.White);
            spriteBatch.Draw(door2Texture, door2, Color.White);

            if (font != null)
            {
                spriteBatch.DrawString(font, timer, new Vector2(10, 10), Color.Black);
                spriteBatch.DrawString(font, timer, new Vector2(10, 10), Color.Black);
            }


            foreach (var rock in rocks)
                spriteBatch.Draw(rockTexture, rock, Color.White);

            foreach (var pit in acidPits)
                spriteBatch.Draw(acidTexture, pit, Color.White);

            foreach (var pit in firePits)
                spriteBatch.Draw(fireTexture, pit, Color.White);

            foreach (var fireball in fireballs)
                spriteBatch.Draw(fireballTexture, fireball, Color.White);


            if (isGameOver)
            {
                spriteBatch.Draw(endGameTexture, endGame, Color.White);
            }

            spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
