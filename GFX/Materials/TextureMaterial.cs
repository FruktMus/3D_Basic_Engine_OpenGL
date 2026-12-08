/*using OpenTK.Mathematics;

public class TextureMaterial : Material //FLAG fortsätt här
{
    public Texture Texture { get; set; }
    
    public Vector4 Color { get; set; } = Vector4.One;

    public TextureMaterial(Shader shader, Texture texture) : base(shader) 
    {
        Texture = texture;
    } 

    public override void Apply()
    {
        Shader.Use();
        Shader.UniformInt("uTexture", Texture);
        Shader.UniformVec4("uColor", Color);
        Shader.UniformBool("uUseTexture", true);
    }
}*/