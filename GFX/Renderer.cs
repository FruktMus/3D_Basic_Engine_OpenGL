using OpenTK.Graphics.OpenGL4;


public class Renderer : ISystem
{
    private readonly Window _window;
    public ShaderManager Shaders { get; private set; } = new ShaderManager();

    public Renderer(Window window)
    {
        _window = window;
    }

    public void Initialize() 
    {
        _window.MakeCurrent();
        _window.LoadBindings();

        GL.ClearColor(0.2f, 0.4f, 0.5f, 1.0f); // backround color 
        GL.Enable(EnableCap.DepthTest);
        GL.DepthFunc(DepthFunction.Less);
    }

    public void Render(Dictionary<Shader, List<Renderable>> renderables, Camera camera) 
    {
        ClearScreen();

        // Toggle the wireframe mode based on the camera's toggle state
        GL.PolygonMode(TriangleFace.FrontAndBack, camera.Wireframe ? PolygonMode.Line : PolygonMode.Fill);

        if (_window.ResizeRequest())// update projection for this camera
            camera.UpdateProjection(_window.AspectRatio);

        foreach (var (shader, objects) in renderables)
        {
            shader.Use();
            shader.UniformMat4("uView", camera.view);
            shader.UniformMat4("uProjection", camera.projection);

            foreach (var renderable in objects)
            {
                var material = renderable.Material;

                material.Apply();

                shader.UniformMat4("uModel", renderable.Transform.Matrix);

                renderable.Mesh.Bind();

                GL.DrawElements(
                    renderable.Mesh.PrimitiveType, 
                    renderable.Mesh.IndexCount, 
                    DrawElementsType.UnsignedInt, 
                    0
                ); // FLAG //Assumes the use of unsigned int
            }
        }
    }

    void ClearScreen()
    {
        GL.Clear(ClearBufferMask.ColorBufferBit | ClearBufferMask.DepthBufferBit);
    }

    public void Shutdown()
    {

    }

}

/* TODO
    Material grouping
    transparant objects render que
    mesh grouping
    intanced rendering
    Fix the FLAG 
 */