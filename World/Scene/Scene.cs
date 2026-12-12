public abstract class Scene
{
    public Camera Camera { get; }
    public RenderGroup RenderGroup { get; }
    public bool Initialized { get; protected set; } = false;

    protected Scene(RenderGroup renderGroup)
    {
        Camera = new Camera();
        RenderGroup = renderGroup;
    }

    public abstract void Initialize(World world);
    public abstract void Load(World world);
}