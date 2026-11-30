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

    public List<Renderable> Renderables()
    {
        List<Renderable> rends = new List<Renderable>();
        foreach (var obj in Objects)
        {
            rends.AddRange(obj.Renderables);
        }
        return rends;
    }

    public void Start(Scene scene)
    {
        scene.Load(this);

        foreach (var behaviour in _behaviours) // start behaviours
            behaviour.Start();

        foreach (var obj in _objects) // start objects
            obj.Start();
    } 

    public void Update(float deltaTime)
    {
        foreach (var behaviour in _behaviours) // update behaviours
        {
            behaviour.Update(deltaTime);
        }

        foreach (var obj in _objects) // update objects
        {
            obj.Update(deltaTime);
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
        behaviour.Initialize();
    }

    // adds objects, calls initialize and sets context
    public void AddObject(Object obj)
    {
        _objects.Add(obj);
        obj.SetContext(_gameContext);
        obj.Initialize();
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