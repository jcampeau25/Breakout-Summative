using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System.Collections.Generic;

namespace Breakout_Summative
{

    enum Screen
    {
        Title,
        Game,
        Lose,
        Win,
        Pause
    }

    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;

        Texture2D paddleTexture, ballTexture, brickTexture, titleTexture;

        SpriteFont scoreFont, titleFont;

        Rectangle window;

        Paddle paddle;
        Ball ball;
        List<Brick> bricks;

        KeyboardState keyboardState;

        Screen screen;

        SoundEffect bounceSound, breakSound, gameMusic;
        SoundEffectInstance gameMusicInstance;

        int score;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            // TODO: Add your initialization logic here
            _graphics.PreferredBackBufferWidth = 800;
            _graphics.PreferredBackBufferHeight = 600;
            _graphics.ApplyChanges();

            score = 0;

            window = new Rectangle(0, 0, _graphics.PreferredBackBufferWidth, _graphics.PreferredBackBufferHeight);

            bricks = new List<Brick>();

            screen = Screen.Title;

            base.Initialize();
            paddle = new Paddle(paddleTexture, new Rectangle(50, 520, 100, 20), Vector2.Zero, Color.White);
            
            ball = new Ball(ballTexture, new Rectangle(10, 400, 10, 10), new Vector2(2, 2), Color.White, bounceSound, breakSound);

            int rowX = 45;

            for (int i = 0; i < 12; i++ )
            {
                bricks.Add(new Brick(brickTexture, new Rectangle(rowX, 45, 50, 20), Color.Red));
                bricks.Add(new Brick(brickTexture, new Rectangle(rowX, 75, 50, 20), Color.Orange));
                bricks.Add(new Brick(brickTexture, new Rectangle(rowX, 105, 50, 20), Color.Yellow));
                bricks.Add(new Brick(brickTexture, new Rectangle(rowX, 135, 50, 20), Color.Green));
                bricks.Add(new Brick(brickTexture, new Rectangle(rowX, 165, 50, 20), Color.Blue));
                bricks.Add(new Brick(brickTexture, new Rectangle(rowX, 195, 50, 20), Color.Purple));



                rowX += 60;

            }

            gameMusicInstance.Play();
            gameMusicInstance.IsLooped = true;
            gameMusicInstance.Volume = 0.3f;

        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            paddleTexture = Content.Load<Texture2D>("Images/paddle");
            ballTexture = Content.Load<Texture2D>("Images/circle");
            brickTexture = Content.Load<Texture2D>("Images/rectangle");
            titleTexture = Content.Load<Texture2D>("Images/Breakout_OG-logo");
            scoreFont = Content.Load<SpriteFont>("Fonts/Score Font");
            titleFont = Content.Load<SpriteFont>("Fonts/Title Font");

            bounceSound = Content.Load<SoundEffect>("Sounds/ballbounce");
            breakSound = Content.Load<SoundEffect>("Sounds/bricksound");
            gameMusic = Content.Load<SoundEffect>("Sounds/Doubt Instrumental");
            gameMusicInstance = gameMusic.CreateInstance();

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))
                Exit();

            // TODO: Add your update logic here

            keyboardState = Keyboard.GetState();



            if (screen == Screen.Game)
            {
                paddle.Update(keyboardState, window);

               

                foreach (Brick brick in bricks)
                {
                    if (ball.Location.Intersects(brick.Rect))
                    {
                        breakSound.Play();
                    }
                }

                ball.Update(window, paddle, bricks);

                if (ball.Location.Top > window.Height)
                {
                    screen = Screen.Lose;
                }

                if (bricks.Count == 0)
                {
                    screen = Screen.Win;
                }

                if (keyboardState.IsKeyDown(Keys.P))
                {
                    screen = Screen.Pause;
                }
            }

            else if (screen == Screen.Title)
            {
                if (keyboardState.IsKeyDown(Keys.Enter))
                {
                    screen = Screen.Game;
                }
            }

            else if (screen == Screen.Pause)
            {
                if (keyboardState.IsKeyDown(Keys.Enter))
                {
                    screen = Screen.Game;
                }
            }

                score = 72 - bricks.Count;

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);

            // TODO: Add your drawing code here

            _spriteBatch.Begin();

            if (screen == Screen.Title)
            {
                _spriteBatch.Draw(titleTexture, window, Color.White);
                _spriteBatch.DrawString(scoreFont, "ENTER to start", new Vector2(30, 500), Color.White);
                _spriteBatch.DrawString(scoreFont, "'p' to pause while in game", new Vector2(30, 550), Color.White);


            }

            else if (screen == Screen.Game)
            {

                paddle.Draw(_spriteBatch);

                ball.Draw(_spriteBatch);
                foreach (Brick brick in bricks)
                {
                    brick.Draw(_spriteBatch);
                }



                _spriteBatch.DrawString(scoreFont, $"SCORE: {score}", new Vector2(10, 550), Color.White);
            }

            else if (screen == Screen.Lose)
            {
                _spriteBatch.DrawString(titleFont, "GAME OVER", new Vector2(225, 200), Color.Red);
                _spriteBatch.DrawString(scoreFont, $"SCORE: {score}", new Vector2(330, 300), Color.White);
                _spriteBatch.DrawString(scoreFont, $"ESC to Quit", new Vector2(330, 350), Color.White);

            }

            else if (screen == Screen.Win)
            {
                _spriteBatch.Draw(brickTexture, window, Color.White);
                _spriteBatch.DrawString(titleFont, "YOU WIN", new Vector2(240, 200), Color.CornflowerBlue);
                _spriteBatch.DrawString(scoreFont, $"SCORE: {score}", new Vector2(330, 300), Color.Black);
                _spriteBatch.DrawString(scoreFont, $"ESC to Quit", new Vector2(330, 350), Color.Black);

            }

            else if (screen == Screen.Pause)
            {
                paddle.Draw(_spriteBatch);

                ball.Draw(_spriteBatch);

                foreach (Brick brick in bricks)
                {
                    brick.Draw(_spriteBatch);
                }



                _spriteBatch.DrawString(scoreFont, $"SCORE: {score}", new Vector2(10, 550), Color.White);
                _spriteBatch.Draw(brickTexture, window, Color.Gray * 0.8f);
                _spriteBatch.DrawString(titleFont, "GAME PAUSED", new Vector2(175, 100), Color.CornflowerBlue);
                _spriteBatch.DrawString(scoreFont, "A,D to move", new Vector2(50, 300), Color.White);
                _spriteBatch.DrawString(scoreFont, "ENTER to Resume", new Vector2(300, 300), Color.White);
                _spriteBatch.DrawString(scoreFont, "ESC to Quit", new Vector2(580, 300), Color.White);

            }

            _spriteBatch.End();

            base.Draw(gameTime);
        }
    }
}
