using OpenTK.Mathematics;
using System.Drawing;

public class TestQuad : Object
{
    public override void Start()
    {
        Transform.Position = new Vector3(0, 0, -5f);
        Transform.Scale = new Vector3(2f, 2f, 2f);
        Transform.Rotation = new Vector3(0, -45f, 0);
        Transform.UpdateMatrix();

        Shader shader = AssetManager.Shaders.Get(BuiltInShader.Basic2D);

        ColorMaterial material = new ColorMaterial(shader);
        material.Color = new Vector4(Color.Green.R, Color.Green.G, Color.Green.B, Color.Green.A);

        AddRenderable(
            new Renderable(AssetManager.Meshes.GetMesh(BuiltInMesh.BasicCube), 
            material, 
            Transform
        ));
        


        /*
        _transform2.Position = new Vector3(1f, 0f, 0f);
        _transform2.Rotation = new Vector3(0f, 0f, 0f);
        _transform2.UpdateMatrix();

        ColorMaterial material2 = new ColorMaterial(shader);
        material2.Color = new Vector4(Color.Red.R, Color.Red.G, Color.Red.B, Color.Red.A);

        AddRenderable(
            new Renderable(AssetManager.Meshes.GetMesh(BuiltInMesh.BasicQuad),
            material2,
            _transform2
        ));


        _transform2.SetParent(Transform);*/
    }

    public override void Update(float deltaTime)
    {
        
        Transform.Rotation += new Vector3(45f * deltaTime, 45f * deltaTime, 45f * deltaTime);
        Transform.Position += new Vector3(0, 0, -1f * deltaTime);
        Transform.UpdateMatrix();

        /*
        _transform2.Rotation += new Vector3(45f * deltaTime, 45f * deltaTime, 0);
        _transform2.UpdateMatrix();*/
    }

}