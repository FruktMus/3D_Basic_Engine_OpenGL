public class GameContext
{
    public AssetManager AssetManager { get; }
    public Input Input { get; }
    public SceneManager SceneManager { get; set; }
    public GameContext(AssetManager assetManager, Input input)
    {
        AssetManager = assetManager;
        Input = input;
        SceneManager = new SceneManager(this);
    }
}