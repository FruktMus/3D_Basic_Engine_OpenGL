public abstract class Scene
{
    public Camera Camera { get; }
    public bool Initialized { get; protected set; } = false;

    protected Scene()
    {
        Camera = new Camera();
    }

    public abstract void Initialize(World world);
    public abstract void Load(World world);
}