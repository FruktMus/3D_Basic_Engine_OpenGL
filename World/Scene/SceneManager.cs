public class SceneManager : IDisposable
{
    public World World { get; }
    public Scene? CurrentScene { get; private set; }
    private readonly Dictionary<Scenes, Scene> _scenes = new Dictionary<Scenes, Scene>();

    public SceneManager(GameContext context)
    {
        World = new World(context);

        RegisterScenes();
    }

    private void RegisterScenes() // register all scenes here
    {
        _scenes.Add(Scenes.GameScene, new GameScene(new RenderGroup()));
        _scenes.Add(Scenes.TestScene, new TestScene(new RenderGroup()));
    }

    public void LoadScene(Scenes name)
    {
        if (!_scenes.TryGetValue(name, out var scene))
            throw new Exception($"Scene '{name}' not found.");

        World.Clear();

        CurrentScene = scene;

        World.Start(scene);
    }

    public void Dispose()
    {
        World.Dispose();
    }
}
public enum Scenes // add scenes here
{
    GameScene,
    TestScene,
}
   