using System;
using System.Threading;
using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace Topic_3___Animation
{
    public enum Screen
    {
        Intro,
        TribbleYard
        
    }
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Random generator = new Random();

        int randNum, brownSize;

        Rectangle window;

        Screen currentScreen;

        Texture2D tribbleGreyTexture;

        Rectangle tribbleGreyRect;

        Vector2 tribbleGreySpeed;

        Texture2D tribbleBrownTexture;

        Rectangle tribbleBrownRect;

        Vector2 tribbleBrownSpeed;

        Texture2D tribbleCreamTexture;

        Rectangle tribbleCreamRect;

        Vector2 tribbleCreamSpeed;

        Texture2D tribbleOrangeTexture;

        Rectangle tribbleOrangeRect;

        Vector2 tribbleOrangeSpeed;

        SoundEffect tribbleCoo;

        Color backgroundColor;

        Color tribbleColor;

        MouseState mouseState;

        Texture2D introBackground;

        Song AIHB;

        Texture2D end;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            window = new Rectangle(0, 0, 800, 600);
            _graphics.PreferredBackBufferHeight = window.Height;
            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.ApplyChanges();

            tribbleGreyRect = new Rectangle(300, 10, 100, 100);
            tribbleBrownRect = new Rectangle(300, 10, 100, 100);
            tribbleCreamRect = new Rectangle(300, 10, 100, 100);
            tribbleOrangeRect = new Rectangle(300, 10, 100, 100);

            tribbleGreySpeed = new Vector2(4, 2);
            tribbleBrownSpeed = new Vector2(3, 1);
            tribbleCreamSpeed = new Vector2(1, 3);
            tribbleOrangeSpeed = new Vector2(-2, 4);

            backgroundColor = Color.CornflowerBlue;
            tribbleColor = Color.White;

            currentScreen = Screen.Intro;
            //brownSize = new Rectangle(300, 10, 100, 100);

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);

            // TODO: use this.Content to load your game content here
            tribbleGreyTexture = Content.Load<Texture2D>("tribbleGrey");
            tribbleBrownTexture = Content.Load<Texture2D>("tribbleBrown");
            tribbleCreamTexture = Content.Load<Texture2D>("tribbleCream");
            tribbleOrangeTexture = Content.Load<Texture2D>("tribbleOrange");
            introBackground = Content.Load<Texture2D>("tribble_intro");
            AIHB = Content.Load<Song>("Three Days Grace - Animal I Have Become Official Video");
            end = Content.Load<Texture2D>("gameover");

            tribbleCoo = Content.Load<SoundEffect>("tribble_coo");
        }

        protected override void Update(GameTime gameTime)
        {
            mouseState = Mouse.GetState();

            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            if (currentScreen == Screen.Intro)
            {
                if (mouseState.LeftButton == ButtonState.Pressed)
                {
                    currentScreen = Screen.TribbleYard;
                }
            }
            else if (currentScreen == Screen.TribbleYard)
            {



                // TODO: Add your update logic here ttgtwmtbwm ssppsllcatlitdtttotlsjwtoiwstbt
                tribbleGreyRect.X += (int)tribbleGreySpeed.X;

                if (tribbleGreyRect.Right > window.Width || tribbleGreyRect.Left < 0)
                {
                    tribbleGreySpeed.X *= -1;
                    tribbleCoo.Play();
                    randNum = generator.Next(14);
                    tribbleColor = GetRandomColor();
                }

                tribbleGreyRect.Y += (int)tribbleGreySpeed.Y;

                if (tribbleGreyRect.Bottom > window.Height || tribbleGreyRect.Top < 0)
                {
                    tribbleGreySpeed.Y *= -1;
                    tribbleCoo.Play();
                    randNum = generator.Next(14);
                    tribbleColor = GetRandomColor();
                }

                //

                tribbleBrownRect.X += (int)tribbleBrownSpeed.X;

                if (tribbleBrownRect.Right > window.Width)
                {
                    tribbleBrownSpeed.X *= -5;
                    tribbleBrownRect.Height = 50;
                    tribbleCoo.Play();
                }

                if (tribbleBrownRect.Left < 0)
                {
                    tribbleBrownSpeed.X /= -5;
                    tribbleBrownRect.Height = 100;
                    tribbleCoo.Play();
                }

                tribbleBrownRect.Y += (int)tribbleBrownSpeed.Y;

                if (tribbleBrownRect.Bottom > window.Height)
                {
                    tribbleBrownSpeed.Y *= -2;
                    tribbleCoo.Play();
                }

                if (tribbleBrownRect.Top < 0)
                {
                    tribbleBrownSpeed.Y /= -2;
                    tribbleCoo.Play();
                }

                //

                tribbleCreamRect.X += (int)tribbleCreamSpeed.X;

                if (tribbleCreamRect.Right > window.Width || tribbleCreamRect.Left < 0)
                {
                    MediaPlayer.Stop();
                    tribbleCreamSpeed.X *= -1;
                    tribbleCoo.Play();
                }

                tribbleCreamRect.Y += (int)tribbleCreamSpeed.Y;

                if (tribbleCreamRect.Bottom > window.Height || tribbleCreamRect.Top < 0)
                {
                    
                    MediaPlayer.IsRepeating = false;
                    MediaPlayer.Play(AIHB);
                    tribbleCreamSpeed.Y *= -1;
                    tribbleCoo.Play();
                }

                //

                tribbleOrangeRect.X += (int)tribbleOrangeSpeed.X;

                if (tribbleOrangeRect.Right > window.Width || tribbleOrangeRect.Left < 0)
                {
                    randNum = generator.Next(12);
                    backgroundColor = GetRandomColor();
                    tribbleOrangeSpeed.X *= -1;
                    tribbleCoo.Play();
                }

                tribbleOrangeRect.Y += (int)tribbleOrangeSpeed.Y;

                if (tribbleOrangeRect.Bottom > window.Height || tribbleOrangeRect.Top < 0)
                {
                    randNum = generator.Next(12);
                    backgroundColor = GetRandomColor();
                    tribbleOrangeSpeed.Y *= -1;
                    tribbleCoo.Play();
                }
            }
           // else if (currentScreen == Screen.end)
                base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            randNum = generator.Next(12);

            GraphicsDevice.Clear(backgroundColor);



            // TODO: Add your drawing code here
            _spriteBatch.Begin();

            if (currentScreen == Screen.Intro)
            {
                _spriteBatch.Draw(introBackground, window, Color.White);
            }
            else if (currentScreen == Screen.TribbleYard)
            {
                _spriteBatch.Draw(tribbleGreyTexture, tribbleGreyRect, tribbleColor);
                _spriteBatch.Draw(tribbleBrownTexture, tribbleBrownRect, Color.White);
                _spriteBatch.Draw(tribbleCreamTexture, tribbleCreamRect, Color.White);
                _spriteBatch.Draw(tribbleOrangeTexture, tribbleOrangeRect, Color.White);
            }

            _spriteBatch.End();
            base.Draw(gameTime);
        }

        public Color GetRandomColor()
        {
            randNum = generator.Next(14);
            if (randNum == 0)
            {
                return Color.CornflowerBlue;
            }
            if (randNum == 1)
            {
                return Color.LightBlue;
            }
            if (randNum == 2)
            {
                return Color.Aquamarine;
            }
            if (randNum == 3)
            {
                return Color.Maroon;
            }
            if (randNum == 4)
            {
                return Color.HotPink;
            }
            if (randNum == 5)
            {
                return Color.BlueViolet;
            }
            if (randNum == 6)
            {
                return Color.Coral;
            }
            if (randNum == 7)
            {
                return Color.OrangeRed;
            }
            if (randNum == 8)
            {
                return Color.Orange;
            }
            if (randNum == 9)
            {
                return Color.Gold;
            }
            if (randNum == 10)
            {
                return Color.GreenYellow;
            }

            if (randNum == 11)
            {
                return Color.Black;
            }

            if (randNum == 12)
            {
                return Color.White;
            }

            return Color.Cyan;


        }
        //public SoundEffect GetSoundEffect()
        //{
        //    randNum = generator.Next(14);
        //    {

            }

        }
    //}
//}
