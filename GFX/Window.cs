using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;
using OpenTK.Windowing.Common;
using OpenTK.Windowing.Desktop;
using OpenTK.Windowing.GraphicsLibraryFramework;
using System.ComponentModel;
public class Window : ISystem
{
    public NativeWindow NativeWindow { get; private set; } = null!;

    private static readonly Vector2i _windowSize = new Vector2i(1280, 720);

    private int _zoomLevel = 1;
    public Matrix4 projection { get; private set; }
    public float AspectRatio => (float)NativeWindow.Size.X / NativeWindow.Size.Y;
    public bool ResizeRequest()
    {
        return NativeWindow.Size != _state.Size;
    }

    public readonly struct WindowState
    {
        public bool IsClosing { get; init; }
        public Vector2i Size { get; init; }
    }

    private WindowState _state = new()
    {
        Size = _windowSize,
        IsClosing = false
    };

    public WindowState State => _state;

    public void Initialize()
    {
        var nativeSettings = new NativeWindowSettings()
        {
            Title = "Game Window",
            ClientSize = _windowSize,

            NumberOfSamples = 4, // Samples per pixel MSAA level
            DepthBits = 24, // precision of depth buffer
            StencilBits = 8, // used to control where rendering is allowed

            APIVersion = new Version(3, 3),
            Profile = ContextProfile.Core
        };

        NativeWindow = new NativeWindow(nativeSettings);

        NativeWindow.Resize += OnResize;
        NativeWindow.Closing += OnClosing;
    }

    public void Update()
    {
        NativeWindow.Context.SwapBuffers();
        NativeWindow.ProcessEvents(0);
    }

    private void OnResize(ResizeEventArgs e)
    {
        _state = new WindowState
        {
            Size = new Vector2i(e.Width, e.Height),
            IsClosing = _state.IsClosing
        };

        GL.Viewport(0, 0, e.Width, e.Height);

        Vector2i screenSize = new Vector2i(e.Width, e.Height) * _zoomLevel;
        float aspectRatio = (float)screenSize.X / screenSize.Y;

    }

    private void OnClosing(CancelEventArgs e)
    {
        _state = new WindowState
        {
            Size = _state.Size,
            IsClosing = true
        };
    }

    public void Shutdown()
    {
        NativeWindow.Close();
        NativeWindow.Dispose();
    }

    public void MakeCurrent()
    {
        NativeWindow.MakeCurrent();
    }

    public void LoadBindings()
    {
        GL.LoadBindings(new GLFWBindingsContext());
    }
}