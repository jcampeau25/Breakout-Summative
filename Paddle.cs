using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Breakout_Summative
{
    public class Paddle
    {
        private Rectangle _location;
        public Vector2 _speed;
        private Texture2D _texture;
        private Color _color;

        public Paddle(Texture2D texture, Rectangle location, Vector2 speed, Color color)
        {
            _location = location;
            _texture = texture;
            _color = color;
            _speed = Vector2.Zero;
        }

        public void Draw(SpriteBatch spriteBatch)
        {
            spriteBatch.Draw(_texture, _location, _color);
        }

        public void Update(KeyboardState keyboardState, Rectangle window)
        {
            
            // Determine speed
            _speed = Vector2.Zero;


            if (keyboardState.IsKeyDown(Keys.D))
            {
                _speed.X += 8;
            }

            if (keyboardState.IsKeyDown(Keys.A))
            {
                _speed.X += -8;
            }

            if (_location.Right > window.Width)
            {
                _speed.X -= 8;
            }

            if (_location.Left < 0)
            {
                _speed.X += 8;
            }



            _location.Offset(_speed);
    
            if (_location.Right > 790)
            {
                _location.Offset(-_speed);
            }

            if (_location.Left < 10)
            {
                _location.Offset(-_speed);
            }



        }

        public int X
        {
            get { return _location.X; }
            set { _location.X = value; }
        }

        public int Y
        {
            get { return _location.Y; }
            set { _location.Y = value; }
        }

        public int Left
        {
            get { return _location.Left; }
            set { _location.X = value; }
        }

        public int Right
        {
            get { return _location.Right; }
        }

        public bool Contains(Rectangle rect)
        {
            return _location.Contains(rect);
        }

        public bool Contains(Vector2 point)
        {
            return _location.Contains(point);
        }

        public Rectangle Location
        {
            get { return _location; }
            set { _location = value; }
        }

        public Vector2 Speed
        {
            get { return _speed; } 
            set { _speed = value; }
        }
    }
}
