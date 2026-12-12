public class Engine
{
    private readonly Window _window = new Window();
    private readonly GameLoop _gameLoop = new GameLoop();
    private readonly Renderer _renderer;
    private readonly AssetManager _assetManager = new AssetManager();
    private readonly SceneManager _sceneManager;
    private readonly World _world; 
    private readonly Input _inputs = new Input();
    private readonly GameContext _gameContext;

    private readonly List<ISystem> _systems = new();
    
    public Engine()
    {
        _gameContext = new GameContext(_assetManager, _inputs);
        _renderer = new Renderer(_window);
        _sceneManager = _gameContext.SceneManager;
        _world = _sceneManager.World;
    }

    public void Run()
    {
        try 
        {
            Start();

            while (!_window.State.IsClosing) // gameloop
            {
                _gameLoop.Loop();

                if (_gameLoop.ShouldUpdate)
                    Update(_gameLoop.DeltaTime);

                for (int i = 0; i < _gameLoop.FixedUpdateCount; i++)
                    FixedUpdate(_gameLoop.FixedDeltaTime);

                Render();
            }
        }
        finally
        {
            Console.WriteLine("Shutting down...");
            ShutDown();
        }
    }

    private void Start()
    {
        AddSystem(_window);
        AddSystem(_renderer);
        _inputs.Hook(_window.NativeWindow);

        _assetManager.Initialize();

        _sceneManager.LoadScene(Scenes.GameScene); //Starting scene
    }

    private void Update(float deltaTime)
    {
        UpdateSystems();
        _world.Update(deltaTime);
        _inputs.Update();
    }

    private void Render()
    {
        if (_sceneManager.CurrentScene != null)
            _renderer.Render(_sceneManager.CurrentScene.RenderGroup.Groups, _sceneManager.CurrentScene.Camera); //_renderer.Render(_world.Renderables(), _sceneManager.CurrentScene.Camera);
    }

    private void UpdateSystems()
    {
        foreach (var system in _systems)
            system.Update();
    }

    private void FixedUpdate(float fixedDeltaTime)
    {
        foreach (var system in _systems)
            system.FixedUpdate();

        _world.FixedUpdate(fixedDeltaTime);
    }

    private void AddSystem(ISystem system)
    {
        _systems.Add(system);
        system.Initialize();
    }
    
    private void ShutDown() // shuts down in reverse order of creation
    {
        for (int i = _systems.Count - 1; i >= 0; i--)
            _systems[i].Shutdown();
        
        _sceneManager.Dispose();
        _assetManager.Dispose();
    }

}