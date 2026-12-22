using OpenTK.Graphics.OpenGL4;

public class VertexData
{
    public int Stride { get; } 
    public uint[] Indices { get; }
    public float[] Vertices { get; }
    public VertexAttribute[] Attributes { get; }
    public PrimitiveType PrimitiveType { get; }
    public DrawElementsType DrawElementsType { get; }

    public VertexData(
        int stride,
        uint[] indices, 
        float[] vertices,
        VertexAttribute[] attributes,
        PrimitiveType primitiveType,
        DrawElementsType drawElementsType
    ) 
    {
        Stride = stride;
        Indices = indices;
        Vertices = vertices;
        Attributes = attributes;
        PrimitiveType = primitiveType;
        DrawElementsType = drawElementsType;
    }

    public readonly record struct VertexAttribute
    (
        int Location,
        int ComponentCount,
        VertexAttribPointerType DataType, 
        bool Normalized,
        int Offset,
        int DivisorType
    )
    {
        public void Configure(int stride)
        {
            GL.EnableVertexAttribArray(Location);
 
            GL.VertexAttribPointer(
                Location,
                ComponentCount,
                DataType,
                Normalized,
                stride,
                Offset
            );

            GL.VertexAttribDivisor(
                Location, 
                DivisorType
            );
            
        }
    }
}

//TODO: 
//Validation check that attribute offsets and component counts fit inside the stride
//
//Does not currently allow GL.VertexAttribIPointer for ex ivec or uvec. Fix in configure.
//