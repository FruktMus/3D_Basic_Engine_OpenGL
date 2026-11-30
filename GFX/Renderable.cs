public class Renderable
{
    public Mesh Mesh { get; }
    public Material Material { get; }
    public Transform Transform { get; }
    
    public Renderable(Mesh mesh, Material material, Transform transform)
    {
        Mesh = mesh;
        Material = material;
        Transform = transform; 
    }
}