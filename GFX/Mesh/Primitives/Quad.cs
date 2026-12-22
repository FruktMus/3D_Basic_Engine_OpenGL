using OpenTK.Graphics.OpenGL4;

public class Quad : Primitive
{ 
    public override VertexData Create()
    {
        int stride = 5 * 4; // 5 floats per vertex, 4 bytes per float;

        uint[] indices =
        {
            0, 1, 2,
            0, 2, 3
        };

        VertexData.VertexAttribute[] attributes = new[]
        {
            new VertexData.VertexAttribute(0, 3, VertexAttribPointerType.Float, false, 0, 0),
            new VertexData.VertexAttribute(1, 2, VertexAttribPointerType.Float, false, 3 * 4, 0)
        };

        float[] vertices = 
        {
            -0.5f, -0.5f, 0f,     0f, 0f,
            0.5f, -0.5f, 0f,      1f, 0f,
            0.5f, 0.5f, 0f,       1f, 1f,
            -0.5f, 0.5f, 0f,      0f, 1f
        };

        return new VertexData(stride, indices, vertices, attributes, PrimitiveType.Triangles, DrawElementsType.UnsignedInt);
    }
}