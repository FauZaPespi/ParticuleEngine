using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ParticuleEngine.Model
{
    public class Star : Entity, IComparable<Star>
    {
        public int Mass { get; set; } = 1;
        public Vector2 Velocity { get; set; }

        public Star(Vector2 _pos, int _size, Color _color, int _mass, Vector2 velocity) : base(_pos, _size, _color)
        {
            Mass = _mass;
            Velocity = velocity;
        }

        public int CompareTo(Star? other)
        {
            if (other == null) return 1;
            if (other == this) return 0;

            if (this.Mass > other.Mass) return 1;
            if (this.Mass < other.Mass) return -1;
            return 0;

        }
    }
}
