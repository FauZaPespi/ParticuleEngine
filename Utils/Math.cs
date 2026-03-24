using ParticuleEngine.Model;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace ParticuleEngine.Utils
{
    public static class Math
    {
        public static Entity? GetHeaviestStar(Star a, Star b)
        {
            if (a.Mass == b.Mass)
                return null;
            return (a.Mass > b.Mass) ? a : b;
        }

        public static Entity GetHeaviestStar(List<Star> ls)
        {
            List<Star> tmp = ls;
            tmp.Sort();

            return tmp.First();
        }

        public static Star EntityToStar(Entity e)
        {
            return (Star)e;
        }

        public static void ApplyGravity(Star puller, Star pulled)
        {
            Vector2 direction = puller.Pos - pulled.Pos;

            float distnaceSq = direction.LengthSquared();

            if (distnaceSq < 100f) distnaceSq = 100f;

            float G = 0.1f;

            float forceMagnitude = G * (puller.Mass * pulled.Mass) / distnaceSq;

            Vector2 forceDirection = Vector2.Normalize(direction);

            Vector2 force = forceDirection * forceMagnitude;

            Vector2 acceleration = force / pulled.Mass;
            pulled.Velocity += acceleration;
        }
    }
}
