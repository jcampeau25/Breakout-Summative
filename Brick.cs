using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Breakout_Summative
{
    public class Brick
    {
        private Rectangle _location;
        private Texture2D _texture;
        private Color _color;



        public Brick(Texture2D texture, Rectangle location, Color color)
        {
            _location = location;
            _texture = texture;
            _color = color;
        }

        public void Draw(SpriteBatch spritebach)
        {
            spritebach.Draw(_texture, _location, _color);
        }

        public Rectangle Rect
        {
            get { return _location; }
            set { _location = value; }
        }



    }




}

