using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Breakout_Summative
{
    public class Ball
    {
        private Rectangle _location;
        private Vector2 _speed;
        private Texture2D _texture;
        private Color _color;
        private SoundEffect _bounceSound, _breakSound;

        public Ball(Texture2D texture, Rectangle location, Vector2 speed, Color color, SoundEffect bounceSound, SoundEffect breakSound)
        {
            _location = location;
            _texture = texture;
            _color = color;
            _speed = speed;
            _bounceSound = bounceSound;
            _breakSound = breakSound;
        }

        public void Draw(SpriteBatch spritebach)
        {
            spritebach.Draw(_texture, _location, _color);
        }

        public void Update(Rectangle window, Paddle paddle, List<Brick> bricks)
        {

            bool collisionX = false;
            bool collisionY = false;
            



            // Horizontal Collision
            _location.X += (int)_speed.X;



            if (_location.Right >= window.Width || _location.Left <= 0)
            {
                _location.X -= (int)_speed.X;
                _speed.X *= -1;
            }

          


            if (_location.Intersects(paddle.Location))
            {


                if (_location.X <= paddle.X) // hits left
                {
                    _location = new Rectangle(paddle.X - _location.Width - 1, _location.Y, _location.Height, _location.Width);
                }

                else if (_location.X <= paddle.Right) // hits right
                {
                    _location = new Rectangle(paddle.Right, _location.Y, _location.Height, _location.Width);
                }

                if (!(paddle.Speed.X * _speed.X > 0)) 
                    _speed.X *= -1;

                _bounceSound.Play();
            }

            for (int i = 0; i < bricks.Count; i++)
            {
                if (_location.Intersects(bricks[i].Rect))
                {
                    collisionX = true;
                    bricks.Remove(bricks[i]);
                    i--;
                    _breakSound.Play();

                }

            }

            if (collisionX)
            {
                _location.X -= (int)_speed.X;
                _speed.X *= -1;
                collisionX = false;
            }



            // Vertical Movement
            _location.Y += (int)_speed.Y;

            if (_location.Top <= 0)
            {
                _location.Y -= (int)_speed.Y;

                _speed.Y *= -1;
            }

            if (_location.Intersects(paddle.Location))
            {
                _location.Y -= (int)_speed.Y;
                _speed.Y *= -1;

                // if paddle and ball moving in same direction
                if (paddle._speed.X * _speed.X > 0)
                {
                    _speed.X *= 2;
                }

                else if (paddle._speed.X * _speed.X < 0)
                {
                    _speed.X /= 2;
                }

                if (_speed.X > 0)
                    _speed.X = MathHelper.Clamp(_speed.X, 1f, 8f);

                else if (_speed.X < 0)
                    _speed.X = MathHelper.Clamp(_speed.X, -8f, -1f);

                _bounceSound.Play();

            }


            for (int i = 0; i < bricks.Count; i++)
            {
                if (_location.Intersects(bricks[i].Rect))
                {
                    collisionY = true;
                    bricks.Remove(bricks[i]);
                    i--;
                    _breakSound.Play();
                }

            }



            if (collisionY == true)
            {
                _location.Y -= (int)_speed.Y;
                _speed.Y *= -1;
                collisionY = false;
            }

        }



        public Rectangle Location
        {
            get { return _location; }
            set { _location = value; }
        }

        public Vector2 Speed
        {
            get { return _speed; }
            set {  _speed = value; }
        }

    }
}
