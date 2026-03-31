using ParticuleEngine.Model;
using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ParticuleEngine.Model.UI;

namespace ParticuleEngine.Manager
{
    public class RenderManager
    {
        private static RenderManager _instance = null;
        private static List<Entity> entites = null;
        private static List<IComponent> components = null;

        /// <summary>
        /// Retrieve the instance of the RenderManager
        /// </summary>
        /// <returns>Instance of RenderManager</returns>
        public static RenderManager GetInstance()
        {
            if (_instance == null)
                _instance = new RenderManager();
            return _instance;
        }

        private RenderManager()
        {
            entites = new List<Entity>();
            components = new List<IComponent>();
        }

        /// <summary>
        /// Insert a new entity inside of the entites list
        /// </summary>
        /// <param name="e">Entity to add</param>
        public void AddEntity(Entity e)
        {
            entites.Add(e);
        }

        public void AddComponent(IComponent c)
        {
            components.Add(c);
        }

        /// <summary>
        /// Remove from the entites list an entity based on his Id
        /// </summary>
        /// <param name="i">Id of the entity</param>
        public void RemoveEById(int i)
        {
            entites.Remove(entites.Where(x => x.Id == i).First());
        }

        /// <summary>
        /// Remove from the components list an component based on his Id
        /// </summary>
        /// <param name="i">Id of the entity</param>
        public void RemoveCById(int i)
        {
            components.Remove(components.Where(x => x.Id == i).First());
        }

        public List<Entity> GetEntities()
        {
            return entites;
        }

        public List<IComponent> GetComponents()
        {
            return components;
        }

        public List<Star> GetStars()
        {
            return entites.ConvertAll<Star>(new Converter<Entity, Star>(Utils.Math.EntityToStar));
        }

        public void ApplyEffect(Func<Star, bool> func)
        {
            foreach (Star s in entites)
            {
                func(s);
            }
        }

        /// <summary>
        /// Render on the Raylib window all entites in the entites list
        /// </summary>
        public void RenderEntites()
        {
            foreach (Entity e in entites)
            {
                this.RenderEntity(e);
            }
        }

        /// <summary>
        /// Render an entity on the raylib window
        /// </summary>
        /// <param name="e">Entity to render</param>
        public void RenderEntity(Entity e)
        {
            Raylib.DrawCircle((int)e.Pos.X, (int)e.Pos.Y, e.Size, e.Color);
        }

        public void RenderComponents()
        {
            foreach (IComponent component in components)
            {
                RenderComponent((dynamic)component);
            }
        }

        public void RenderComponent(TextComponent component)
        {
            Console.WriteLine("Drawing real text");
            Raylib.DrawText(component.Text, (int)component.Position.X, (int)component.Position.Y, (int)component.Scale, component.Color);
        }

        public void RenderComponent(IComponent component)
        {
            Console.WriteLine("Nothing is drew");
            // Nothing
        }
    }
}