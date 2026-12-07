using UnityEngine;

/// <summary>
/// Процедурные меши для функциональных объектов (зеркало, магнит, газ-камера),
/// чтобы не использовать кубы-плейсхолдеры.
/// </summary>
public static class MeshFactory
{
    public static Mesh CreateSphere(float diameter, int longitude, int latitude)
    {
        longitude = Mathf.Max(4, longitude);
        latitude = Mathf.Max(3, latitude);

        var vertices = new Vector3[(longitude + 1) * (latitude + 1)];
        var normals = new Vector3[vertices.Length];
        var uv = new Vector2[vertices.Length];
        var triangles = new int[longitude * latitude * 6];

        float radius = diameter * 0.5f;
        for (int y = 0; y <= latitude; y++)
        {
            float v = (float)y / latitude;
            float phi = v * Mathf.PI;
            for (int x = 0; x <= longitude; x++)
            {
                float u = (float)x / longitude;
                float theta = u * Mathf.PI * 2f;
                Vector3 n = new Vector3(
                    Mathf.Sin(phi) * Mathf.Cos(theta),
                    Mathf.Cos(phi),
                    Mathf.Sin(phi) * Mathf.Sin(theta));
                int i = y * (longitude + 1) + x;
                vertices[i] = n * radius;
                normals[i] = n;
                uv[i] = new Vector2(u, 1f - v);
            }
        }

        int t = 0;
        for (int y = 0; y < latitude; y++)
        {
            for (int x = 0; x < longitude; x++)
            {
                int a = y * (longitude + 1) + x;
                int b = a + longitude + 1;
                triangles[t++] = a;
                triangles[t++] = b;
                triangles[t++] = a + 1;
                triangles[t++] = a + 1;
                triangles[t++] = b;
                triangles[t++] = b + 1;
            }
        }

        var mesh = new Mesh { name = "ProceduralSphere" };
        mesh.vertices = vertices;
        mesh.normals = normals;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();
        return mesh;
    }

    public static Mesh CreateBox(Vector3 size)
    {
        Vector3 h = size * 0.5f;
        Vector3[] corners =
        {
            new Vector3(-h.x,-h.y,-h.z), new Vector3( h.x,-h.y,-h.z),
            new Vector3( h.x, h.y,-h.z), new Vector3(-h.x, h.y,-h.z),
            new Vector3(-h.x,-h.y, h.z), new Vector3( h.x,-h.y, h.z),
            new Vector3( h.x, h.y, h.z), new Vector3(-h.x, h.y, h.z)
        };

        int[][] faces =
        {
            new[] {0,1,2,3}, new[] {5,4,7,6}, new[] {4,0,3,7},
            new[] {1,5,6,2}, new[] {3,2,6,7}, new[] {4,5,1,0}
        };

        var vertices = new Vector3[24];
        var normals = new Vector3[24];
        var uv = new Vector2[24];
        var triangles = new int[36];
        int vi = 0, ti = 0;

        for (int f = 0; f < 6; f++)
        {
            Vector3 a = corners[faces[f][0]];
            Vector3 b = corners[faces[f][1]];
            Vector3 c = corners[faces[f][2]];
            Vector3 n = Vector3.Cross(b - a, c - a).normalized;

            for (int k = 0; k < 4; k++)
            {
                vertices[vi] = corners[faces[f][k]];
                normals[vi] = n;
                uv[vi] = new Vector2(k == 1 || k == 2 ? 1f : 0f, k >= 2 ? 1f : 0f);
                vi++;
            }

            int s = f * 4;
            triangles[ti++] = s;
            triangles[ti++] = s + 1;
            triangles[ti++] = s + 2;
            triangles[ti++] = s;
            triangles[ti++] = s + 2;
            triangles[ti++] = s + 3;
        }

        var mesh = new Mesh { name = "ProceduralBox" };
        mesh.vertices = vertices;
        mesh.normals = normals;
        mesh.uv = uv;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();
        return mesh;
    }

    /// <summary>Тор в плоскости XZ. Две половины — два сабмеша (красный/синий полюс).</summary>
    public static Mesh CreateTorus(float majorRadius, float minorRadius, int majorSegments, int minorSegments)
    {
        majorSegments = Mathf.Max(8, majorSegments);
        minorSegments = Mathf.Max(4, minorSegments);

        int vertexCount = (majorSegments + 1) * (minorSegments + 1);
        var vertices = new Vector3[vertexCount];
        var normals = new Vector3[vertexCount];
        var uv = new Vector2[vertexCount];

        for (int i = 0; i <= majorSegments; i++)
        {
            float u = (float)i / majorSegments;
            float theta = u * Mathf.PI * 2f;
            for (int j = 0; j <= minorSegments; j++)
            {
                float v = (float)j / minorSegments;
                float phi = v * Mathf.PI * 2f;
                float r = majorRadius + minorRadius * Mathf.Cos(phi);
                int index = i * (minorSegments + 1) + j;
                vertices[index] = new Vector3(r * Mathf.Cos(theta), minorRadius * Mathf.Sin(phi), r * Mathf.Sin(theta));
                normals[index] = new Vector3(Mathf.Cos(phi) * Mathf.Cos(theta), Mathf.Sin(phi), Mathf.Cos(phi) * Mathf.Sin(theta));
                uv[index] = new Vector2(u, v);
            }
        }

        var firstHalf = new System.Collections.Generic.List<int>();
        var secondHalf = new System.Collections.Generic.List<int>();
        int half = majorSegments / 2;

        for (int i = 0; i < majorSegments; i++)
        {
            var target = i < half ? firstHalf : secondHalf;
            for (int j = 0; j < minorSegments; j++)
            {
                int a = i * (minorSegments + 1) + j;
                int b = (i + 1) * (minorSegments + 1) + j;
                target.Add(a);
                target.Add(b);
                target.Add(a + 1);
                target.Add(a + 1);
                target.Add(b);
                target.Add(b + 1);
            }
        }

        var mesh = new Mesh { name = "ProceduralTorus", subMeshCount = 2 };
        mesh.vertices = vertices;
        mesh.normals = normals;
        mesh.uv = uv;
        mesh.SetTriangles(firstHalf, 0);
        mesh.SetTriangles(secondHalf, 1);
        mesh.RecalculateBounds();
        return mesh;
    }

    public static Mesh CreateQuad(float width, float height)
    {
        float w = width * 0.5f;
        float h = height * 0.5f;
        var mesh = new Mesh { name = "ProceduralQuad" };
        mesh.vertices = new[]
        {
            new Vector3(-w,-h,0f), new Vector3(w,-h,0f),
            new Vector3(w,h,0f), new Vector3(-w,h,0f)
        };
        mesh.normals = new[] { Vector3.back, Vector3.back, Vector3.back, Vector3.back };
        mesh.uv = new[] { new Vector2(0,0), new Vector2(1,0), new Vector2(1,1), new Vector2(0,1) };
        mesh.triangles = new[] { 0, 1, 2, 0, 2, 3 };
        mesh.RecalculateBounds();
        return mesh;
    }
}
