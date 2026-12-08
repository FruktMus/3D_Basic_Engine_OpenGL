public abstract class MonoBehaviour
{
    protected Input Input { get; private set; }
    protected AssetManager AssetManager { get; private set; }
    protected SceneManager SceneManager { get; private set; }

    internal void SetContext(GameContext gameContext) //internal so it can be called from World.cs
    {
        AssetManager = gameContext.AssetManager;
        Input = gameContext.Input;
        SceneManager = gameContext.SceneManager;
    }

    public virtual void Start() { }     //then use override void Start() in the inheritance class
    public virtual void Update(float deltaTime) { }
    public virtual void FixedUpdate(float fixedDeltaTime) { }
}