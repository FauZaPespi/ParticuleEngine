using System.Numerics;

namespace ParticuleEngine.Model.UI;

public interface IComponent
{
    int Id { get; }
    Vector2 Position { get; set; }
    float Scale { get; set; }
}