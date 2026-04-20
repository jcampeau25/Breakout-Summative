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
    public class Ball
    {
        private Rectangle _location;
        private Vector2 _speed;
        private Texture2D _texture;
        private Color _color;

        public Ball(Texture2D texture, Rectangle location, Vector2 speed, Color color)
        {
            _location = location;
            _texture = texture;
            _color = color;
            _speed = speed;
        }

        public void Draw(SpriteBatch spritebach)
        {
            spritebach.Draw(_texture, _location, _color);
        }

        public void Update(MouseState mouseState)
        {
            _location.Offset(_speed);
        }



        public Rectangle Location
        {
            get { return _location; }
            set { _location = value; }
        }

        
    }
}
