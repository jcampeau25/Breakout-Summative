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
    internal class Paddle
    {
        private Rectangle _location;
        private Vector2 _speed;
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

        public void Update(KeyboardState keyboardState)
        {
            if (keyboardState.IsKeyDown(Keys.D))
            {
                _speed.X = 2;
            }

            if (keyboardState.IsKeyDown(Keys.A))
            {
                _speed.X = -2;
            }



            else
            {
                _speed = Vector2.Zero;
            }

                _location.Offset(_speed);
        }



        public Rectangle Location
        {
            get { return _location; }
            set { _location = value; }
        }
    }
}
