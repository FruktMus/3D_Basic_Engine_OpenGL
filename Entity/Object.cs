public abstract class Object : MonoBehaviour
{
    public Transform Transform { get; }

    protected void AddRenderable(Renderable renderable)
    {
        SceneManager.CurrentScene?.RenderGroup.AddRenderables(renderable);
    }

    protected Object() 
    {
        Transform = new Transform();
    }

}