public class GameScene : Scene
{
    public GameScene() : base() { }

    public override void Load(World world)
    {
        world.AddObject(Camera);

        var testQuad = new TestQuad();
        world.AddObject(testQuad);
    }
}