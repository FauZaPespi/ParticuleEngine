using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Numerics;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using ParticuleEngine.Manager;

namespace ParticuleEngine.Model
{
    public class Entity
    {
        public int Id { get; set; }
        public Raylib_cs.Color Color { get; set; }
        public int Size { get; set; }
        public Vector2 Pos { get; set; }

        public Entity(Vector2 _pos, int _size, Raylib_cs.Color _color)
        {
            Pos = _pos;
            Size = _size;
            Color = _color;
        }

        /// <summary>
        /// Permet de créer une entité et l'Ajouter au renderManger facilement
        /// </summary>
        /// <param name="_entity">L'entité à créer</param>
        public static void Create(Entity _entity)
        {
            RenderManager.GetInstance().AddEntity(_entity);
        }
    }
}
