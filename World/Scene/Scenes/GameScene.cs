public class GameScene : Scene
{
    private TestQuad _testQuad = new TestQuad();
    private SceneSwitcher _sceneSwitch = new SceneSwitcher();

    public GameScene(RenderGroup renderGroup) : base(renderGroup) { }

    public override void Load(World world) // load the objects to the world here
    {
        world.AddObject(Camera);

        world.AddObject(_testQuad);

        world.AddBehaviour(_sceneSwitch);
    }

    public override void Initialize(World world) // initialize objects here
    {
        Initialized = true;

        _testQuad = new TestQuad();
        _sceneSwitch = new SceneSwitcher();

        Load(world);
    }

}