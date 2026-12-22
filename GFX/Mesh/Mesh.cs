using OpenTK.Graphics.OpenGL4;

public class Mesh : IDisposable
{
    private int _vao { get; }
    private int _vbo { get; }
    private int _ebo { get; }
    public int IndexCount { get; }
    public PrimitiveType PrimitiveType { get; }
    public DrawElementsType DrawElementsType { get; }

    public Mesh(VertexData data)
    {
        try
        {
            _vao = GL.GenVertexArray();
            GL.BindVertexArray(_vao);

            _ebo = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ElementArrayBuffer, _ebo);
            GL.BufferData(
                BufferTarget.ElementArrayBuffer,
                data.Indices.Length * sizeof(uint),
                data.Indices,
                BufferUsageHint.StaticDraw
            );

            _vbo = GL.GenBuffer();
            GL.BindBuffer(BufferTarget.ArrayBuffer, _vbo);
            GL.BufferData(
                BufferTarget.ArrayBuffer,
                data.Vertices.Length * sizeof(float),
                data.Vertices,
                BufferUsageHint.StaticDraw
            );

            foreach (var attrib in data.Attributes)
            {
                attrib.Configure(data.Stride);
            }

            PrimitiveType = data.PrimitiveType;

            IndexCount = data.Indices.Length;

            DrawElementsType = data.DrawElementsType;


            //vertex attrib pointers:
            /*Exempel
            GL.EnableVertexAttribArray(0); //enable attrib array 0 

            GL.VertexAttribPointer(0, // attrib 0
            2,  // number of components in this case 2 floats
            VertexAttribPointerType.Float,  // type of component
            false,   //For floating-point vertex attributes, you normally leave this false
            stride,   // stride is how far on data to the next jump if you have 2d pos and 2d UV stride is 2 * sizeof vec2. (16 bytes until the next vertex)
            0  // offset, the position where to start reading in this case byte 0. If you have 2 2d vectors(2d pos and 2d UV) the next attrib pointer is for UV so it will in this case start at 1 * sizeofVec2(8 bytes)(size of first AttribArray)
            );*/


            GL.BindVertexArray(0);
        }
        catch (Exception ex) 
        {
            Dispose();
            throw new Exception("Mesh constructor failed", ex);
        }
    }

    public void Bind()
    {
        GL.BindVertexArray(_vao);
    }

    public void Draw()
    {
        GL.DrawElements(
            PrimitiveType,
            IndexCount,
            DrawElementsType,
            0
        );
    }

    public void Dispose()
    {
        GL.DeleteVertexArray(_vao);
        GL.DeleteBuffer(_vbo);
        GL.DeleteBuffer(_ebo);
    }

}

/*TODO: 
 * Allow Dynamic draw. Maybe inside data.
 * 
 * 
 * 
 * one transform per object. List of transforms per instance renderable.   with attribdivisor we can change layout each object using subbufferdata. Ex having transform on layout because it changes each object(aModel)
 *  
*/
/*
            #version 330 core
                
            layout (location = 0) in vec3 aPosition;
            layout (location = 1) in vec2 aUv;
            layout (location = 2) in mat4 aModel;
            layout (location = 3) in vec2 aInstanceUv;


            uniform mat4 uProjection;
            uniform mat4 uView;

            uniform vec4 uColor;
            uniform vec2 uTileUvSize;

            out vec4 vColor;
            out vec2 vUv; // pass texture coords to fragment shader
            
            void main()
            {
                gl_Position = uProjection * uView * aModel * vec4(aPosition, 0.0, 1.0);   
                vColor = uColor;         

                vUv = aInstanceUv + aUv * uTileUvSize; // texture coordinates from vbo 
            }
 */