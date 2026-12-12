public abstract class Object : MonoBehaviour
{
    public Transform Transform { get; }
    public List<Renderable> Renderables { get; private set; } = new List<Renderable>();

    protected Object() 
    {
        Transform = new Transform();
    }

}