public class SceneSwitcher : MonoBehaviour //Temporary scene switcher for testing
{
    public override void Update(float deltaTime)
    {
        if (Input.IsKeyPressed(OpenTK.Windowing.GraphicsLibraryFramework.Keys.T))
        {
            SceneManager.LoadScene(Scenes.TestScene);
            Console.WriteLine(Scenes.TestScene);
        }
        else if (Input.IsKeyPressed(OpenTK.Windowing.GraphicsLibraryFramework.Keys.G))
        {
            SceneManager.LoadScene(Scenes.GameScene);
            Console.WriteLine(Scenes.GameScene);
        }
    }
    
}