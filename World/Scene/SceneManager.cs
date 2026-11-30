public class SceneManager
{
    public World World { get; }

    public Scene? CurrentScene { get; private set; }
    private readonly Dictionary<Scenes, Scene> _scenes = new Dictionary<Scenes, Scene>();

    public SceneManager(GameContext context)
    {
        World = new World(context);

        RegisterScenes();
    }

    private void RegisterScenes()
    {
        _scenes.Add(Scenes.GameScene, new GameScene());
    }

    public void LoadScene(Scenes name)
    {
        if (!_scenes.TryGetValue(name, out var scene))
            throw new Exception($"Scene '{name}' not found.");

        World.Clear();

        CurrentScene = scene;

        World.Start(scene);
    }
}
public enum Scenes
{
    GameScene,
}

/* TODO:
    fix a way to start a scene from a game script, maybe add scenemanager in some context
*/
   