public class World : IDisposable
{
    private readonly GameContext _gameContext;
    private readonly List<MonoBehaviour> _behaviours = new List<MonoBehaviour>(); // abstract monobehaviour
    private readonly List<Object> _objects = new List<Object>(); // abstract object : monobehaviour
    public IReadOnlyList<Object> Objects => _objects;

    public World(GameContext context)
    {
        _gameContext = context;
    }
    /*
    public Dictionary<Shader, List<Renderable>> Renderables()
    {
        RenderGroup renderGroup = _gameContext.SceneManager.CurrentScene.RenderGroup;


        Dictionary<Shader, List<Renderable>> rends = new ();
        foreach (var obj in Objects)
        {
            foreach (var renderable in obj.Renderables)
            {
                Shader shader = renderable.Material.Shader;
                if (!rends.TryGetValue(shader, out var list))
                {
                    list = new List<Renderable>();
                    rends[shader] = list;
                }
                    
                list.Add(renderable);
            }
            
        }
        return rends;
    }*/

    public void Start(Scene scene)
    {
        if (scene.Initialized) // checks wether the scene has been loaded
        {
            scene.Load(this);
            return;
        }
        scene.Initialize(this);

        foreach (var behaviour in _behaviours) // start behaviours
            behaviour.Start();

        foreach (var obj in _objects) // start objects
            obj.Start();
    } 

    public void Update(float deltaTime)
    {
        for (int i = 0; i < _behaviours.Count; i++)
        {
            _behaviours[i].Update(deltaTime);
        }

        for (int i = 0; i < _objects.Count; i++)
        {
            _objects[i].Update(deltaTime);
        }

    }

    public void FixedUpdate(float fixedDeltaTime)
    {
        foreach (var behaviour in _behaviours) // FixedUpdate Behaviours
        {
            behaviour.FixedUpdate(fixedDeltaTime);
        }

        foreach (var obj in _objects) // FixedUpdate objects
        {
            obj.FixedUpdate(fixedDeltaTime);
        }
    }
   
    // adds behaviour, calls initialize and sets context 
    public void AddBehaviour(MonoBehaviour behaviour) 
    {
        _behaviours.Add(behaviour);
        behaviour.SetContext(_gameContext);
    }

    // adds objects, calls initialize and sets context
    public void AddObject(Object obj)
    {
        _objects.Add(obj);
        obj.SetContext(_gameContext);
    }

    public void Clear()
    {
        _objects.Clear();
        _behaviours.Clear();
    }

    public void Dispose()
    {
        Clear();
    }
}