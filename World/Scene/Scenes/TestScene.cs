public class TestScene : Scene
{
    public TestScene(RenderGroup renderGroup) : base(renderGroup) { }

    private TestQuad _testQuad = new TestQuad();
    private SceneSwitcher _sceneSwitch = new SceneSwitcher();

    public override void Load(World world)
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