public abstract class Material
{
    public Shader Shader;
    protected bool _isDirty = true;

    protected Material(Shader shader)
    {
        Shader = shader;
    }

    public virtual void Apply()
    {
        if (!_isDirty)
            return;

        Change();

        _isDirty = false;
    } 

    public abstract void Change();
}