using OpenTK.Graphics.OpenGL4;
using OpenTK.Mathematics;

public class Shader : IDisposable
{
    public int Program { get; }
    private bool _disposed = false;
    private readonly Dictionary<string, int> _locations = new Dictionary<string, int>();

    public Shader(string vertexSource, string fragmentSource)
    {
        int vertexShader = 0;
        int fragmentShader = 0;

        try
        {
            vertexShader = CreateShader(ShaderType.VertexShader, vertexSource);
            fragmentShader = CreateShader(ShaderType.FragmentShader, fragmentSource);
            Program = CreateShaderProgram(vertexShader, fragmentShader);
            GL.DeleteShader(vertexShader);
            GL.DeleteShader(fragmentShader);
        }
        catch (Exception ex) 
        {
            if (vertexShader != 0)
                GL.DeleteShader(vertexShader);
            if (fragmentShader != 0)
                GL.DeleteShader(fragmentShader);

            Dispose();
            throw new Exception("Shader constructor failed", ex);
        }
    }

    private int CreateShader(ShaderType type, string source)
    {
        int shader = GL.CreateShader(type);
        GL.ShaderSource(shader, source);
        GL.CompileShader(shader);
        CheckShaderCompile(shader);
        return shader;
    }

    private int CreateShaderProgram(int vertexShader, int fragmentShader)
    {
        int program = GL.CreateProgram();

        try
        {
            GL.AttachShader(program, vertexShader);
            GL.AttachShader(program, fragmentShader);
            GL.LinkProgram(program);
            CheckProgramLink(program);
            GL.ValidateProgram(program);

            return program;
        }
        catch
        {
            GL.DeleteProgram(program);
            throw;
        }
       
    }

    private void CheckShaderCompile(int shader)
    {
        GL.GetShader(shader, ShaderParameter.CompileStatus, out int success);
        if (success == 0)
        {
            string infoLog = GL.GetShaderInfoLog(shader);
            throw new Exception($"Error compiling shader: {infoLog}");
        }
    }

    private void CheckProgramLink(int program)
    {
        GL.GetProgram(program, GetProgramParameterName.LinkStatus, out int success);
        if (success == 0)
        {
            string infoLog = GL.GetProgramInfoLog(program);
            throw new Exception($"Error linking shader program: {infoLog}");
        }
    }

    public void Use()
    {
        GL.UseProgram(Program);
    }

    public int UniformLoc(string name)
    {
        if (!_locations.TryGetValue(name, out var location))
        {
            location = GL.GetUniformLocation(Program, name);
            _locations.Add(name, location);

            if (location == -1)
                Console.WriteLine($"Uniform '{name}' not found.");
        }
        return location;
    }

    public void UniformMat4(string name, Matrix4 matrix)
    {
        int location = UniformLoc(name);
        GL.UniformMatrix4(location, false, ref matrix);
    }

    public void UniformVec2(string name, Vector2 vector)
    {
        int location = UniformLoc(name);
        GL.Uniform2(location, vector);
    }

    public void UniformVec3(string name, Vector3 vector)
    {
        int location = UniformLoc(name);
        GL.Uniform3(location, vector);
    }

    public void UniformVec4(string name, Vector4 vector)
    {
        int location = UniformLoc(name);
        GL.Uniform4(location, vector);
    }
    public void UniformFloat(string name, float value)
    {
        int location = UniformLoc(name);
        GL.Uniform1(location, value);
    }

    public void UniformInt(string name, int value)
    {
        int location = UniformLoc(name);
        GL.Uniform1(location, value);
    }

    public void UniformBool(string name, bool value)
    {
        int location = UniformLoc(name);
        GL.Uniform1(location, value ? 1 : 0);
    }

    public void Dispose()
    {
        if (_disposed) 
            return;

        if (Program != 0)
        {
            GL.DeleteProgram(Program);
        }
        
        _disposed = true;
    }
}