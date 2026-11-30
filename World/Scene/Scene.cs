public abstract class Scene
{
    public Camera Camera { get; }
    protected Scene()
    {
        Camera = new Camera();
    }
    public abstract void Load(World world);
}