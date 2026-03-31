using System.Numerics;
using ParticuleEngine.Model.UI;
using Raylib_cs;

namespace ParticuleEngine.Model;

public class TextComponent : IComponent
{
    public int Id { get; set; }
    public Vector2 Position { get; set; }
    public float Scale { get; set; }
    
    public string Text { get; set; }
    public Color Color { get; set; }

    public TextComponent(string text, Vector2 position, float scale, Color color)
    {
        Text = text;
        Position = position;
        Scale = scale;
        Color = color;
    }
}