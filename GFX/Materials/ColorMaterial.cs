using OpenTK.Mathematics;

public class ColorMaterial : Material 
{
    private Vector4 color { get; set; } = Vector4.One;

    public Vector4 Color
    {
        get => color;
        set
        {
            if (color == value)
                return;

            color = value;

            _isDirty = true;
        }
    }

    public ColorMaterial(Shader shader) : base(shader) { } 
    public override void Change()
    {
        Shader.UniformVec4("uColor", color);
        Shader.UniformBool("uUseTexture", false);
    }
}