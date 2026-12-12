using OpenTK.Mathematics;

public class Transform
{
    public Transform? Parent { get; private set; }  
    private readonly List<Transform> _children = new();
    public IReadOnlyList<Transform> Children => _children;

    private Vector3 _localPosition = Vector3.Zero;
    private Quaternion _localRotation = Quaternion.Identity;
    private Vector3 _localRotationEuler = Vector3.Zero;
    private Vector3 _localScale = Vector3.One; 

    public Matrix4 Matrix { get; private set; } = Matrix4.Identity;
    private Vector3 _position = Vector3.Zero; 
    private Quaternion _rotation = Quaternion.Identity; 
    private Vector3 _rotationEuler = Vector3.Zero;

    private bool _isDirty = true;
    private const float degToRad = MathF.PI / 180f;

    public Vector3 Position
    {
        get => _localPosition;
        set
        {
            _localPosition = value;

            MarkDirty();
        }
    }

    public Vector3 Rotation
    {
        get => _localRotationEuler;
        set
        {
            _localRotationEuler = value;

            Vector3 radians = _localRotationEuler * degToRad;

            _localRotation = Quaternion.FromEulerAngles(radians);  // creates a quaternion with yaw(x), pitch(y), roll(z) in radians

            MarkDirty();
        }
    }
    
    public Vector3 Scale
    {
        get => _localScale;
        set
        {
            _localScale = value;
            MarkDirty();
        }
    }
    public Vector3 GlobalPosition
    {
        get
        {
            UpdateMatrix();
            return _position;
        }
        set
        {
            if (Parent != null)
            {
                Parent.UpdateMatrix();

                Matrix4 parentMatrix = Parent.Matrix;

                float determinant = parentMatrix.Determinant;

                if (MathF.Abs(determinant) < 1e-6f)
                    throw new InvalidOperationException(
                        "Parent matrix is not invertible."
                    );

                Matrix4 inverseParent = Matrix4.Invert(parentMatrix);

                _localPosition = Vector3.TransformPosition(
                    value,
                    inverseParent
                );
            }
            else 
                _localPosition = value;
           
            MarkDirty();
        }
    }

    public Vector3 GlobalRotation // have to double check if the resulting orientation is correct
    {
        get
        {
            UpdateMatrix();
            return _rotationEuler;
        }
        set
        {
            Quaternion desiredRotation = Quaternion.FromEulerAngles(value * degToRad);

            if (Parent != null)
            {
                Parent.UpdateMatrix();

                _localRotation =
                    Quaternion.Invert(Parent._rotation) * desiredRotation;
            }
            else
                _localRotation = desiredRotation;

            _localRotationEuler = _localRotation.ToEulerAngles() / degToRad;

            MarkDirty();
        }
    }

    public void UpdateMatrix()
    {
        if (!_isDirty)
            return;

        Matrix4 localMatrix =
            Matrix4.CreateScale(_localScale) *
            Matrix4.CreateFromQuaternion(_localRotation) *
            Matrix4.CreateTranslation(_localPosition);

        if (Parent != null)
        {
            Parent.UpdateMatrix();

            Matrix = localMatrix * Parent.Matrix;
        }
        else
        {
            Matrix = localMatrix;
        }

        _position = new Vector3(
            Matrix.M41, 
            Matrix.M42, 
            Matrix.M43
        );

        _rotation = Parent == null
            ? _localRotation
            : Parent._rotation * _localRotation;

        _rotationEuler = _rotation.ToEulerAngles() / degToRad;

        _isDirty = false;
    }

    public void MarkDirty()
    {
        _isDirty = true;

        foreach (var child in Children)
            child.MarkDirty();
    }

    public void SetParent(Transform? parent)
    {
        if (parent == Parent)
            return;

        for (Transform? current = parent; current != null; current = current.Parent)
        {
            if (current == this)
                throw new InvalidOperationException("Circular hierarchy detected");
        }

        Parent?._children.Remove(this);

        Parent = parent;

        Parent?._children.Add(this);

        MarkDirty();
    }

    public Vector3 Forward()
    {
        UpdateMatrix();
        Vector3 forward = Vector3.Transform
        (
            -Vector3.UnitZ,
            _rotation
        );
        return forward;
    }

    public Vector3 Right()
    {
        UpdateMatrix();
        Vector3 right = Vector3.Transform
        (
            Vector3.UnitX,
            _rotation
        );
        return right;
    }

    public Vector3 Up()
    {
        UpdateMatrix();
        Vector3 up = Vector3.Transform
        (
            Vector3.UnitY,
            _rotation
        );
        return up; 
    }
}