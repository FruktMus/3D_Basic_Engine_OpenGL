public class RenderGroup
{
    public readonly Dictionary<Shader, List<Renderable>> Groups = new();

    public void AddRenderables(List<Renderable> renderables)
    {
        foreach (var renderable in renderables)
        {
            Shader shader = renderable.Material.Shader;
            if (!Groups.TryGetValue(shader, out var list))
            {
                list = new List<Renderable>();
                Groups[shader] = list;
            }

            list.Add(renderable);
        }
    }

    public void AddRenderables(Renderable renderable)
    {
        Shader shader = renderable.Material.Shader;
        if (!Groups.TryGetValue(shader, out var list))
        {
            list = new List<Renderable>();
            Groups[shader] = list;
        }

        list.Add(renderable);
    }
}