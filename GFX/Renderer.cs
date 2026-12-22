using OpenTK.Graphics.OpenGL4;

public class Renderer : ISystem
{
    private readonly Window _window;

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

    public void Render(Dictionary<Shader, Dictionary<Material, Dictionary<Mesh, List<Renderable>>>> rendGroup, Camera camera) 
    {
        ClearScreen();

        // Toggle the wireframe mode based on the camera's toggle state
        GL.PolygonMode(TriangleFace.FrontAndBack, camera.Wireframe ? PolygonMode.Line : PolygonMode.Fill);

        if (_window.ResizeRequest())// update projection for this camera
            camera.UpdateProjection(_window.AspectRatio);

        foreach (var (shader, materialGroup) in rendGroup) // shader grouping 
        {
            shader.Use();
            shader.UniformMat4("uView", camera.view);
            shader.UniformMat4("uProjection", camera.projection);

            foreach (var (material, meshGroup) in materialGroup) // material grouping
            {
                material.Apply();//add a dirty / check if state changes occured to skip unnecessary changes

                foreach (var (mesh, renderables) in meshGroup) // mesh grouping
                {
                    mesh.Bind();

                    foreach (var renderable in renderables)
                    {
                        shader.UniformMat4("uModel", renderable.Transform.Matrix);

                        mesh.Draw(); 
                    }
                }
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
    transparant objects render que
    intanced rendering
    add state change check for material
 */