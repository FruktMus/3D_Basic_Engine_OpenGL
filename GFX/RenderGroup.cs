public class RenderGroup
{
    public readonly Dictionary<Shader, Dictionary<Material, Dictionary<Mesh, List<Renderable>>>> Groups = new ();

    public void AddRenderables(List<Renderable> renderables)
    {
        foreach (var renderable in renderables)
        {
            AddRenderables(renderable);
        }
    }

    public void AddRenderables(Renderable renderable)
    {
        Material material = renderable.Material;
        Shader shader = material.Shader;
        Mesh mesh = renderable.Mesh;

        if (!Groups.TryGetValue(shader, out var materialGroup))
        {
            materialGroup = new Dictionary<Material, Dictionary<Mesh, List<Renderable>>>();
            Groups[shader] = materialGroup;
        }

        if (!materialGroup.TryGetValue(material, out var meshGroup))
        {
            meshGroup = new Dictionary<Mesh, List<Renderable>>();
            materialGroup[material] = meshGroup;
        }

        if (!meshGroup.TryGetValue(mesh, out var list))
        {
            list = new List<Renderable>();
            meshGroup[mesh] = list;
        }

        list.Add(renderable);
    }
}