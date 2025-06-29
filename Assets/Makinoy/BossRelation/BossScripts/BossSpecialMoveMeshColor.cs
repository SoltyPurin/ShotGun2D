using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossSpecialMoveMeshColor : MonoBehaviour
{
    [SerializeField] private float radius = 3f;
    [SerializeField] private float angle = 90f; // 扇形の角度
    [SerializeField] private int segments = 20;
    [SerializeField] private Material fillMaterial; // 塗りつぶし用マテリアル
     protected void CreateMesh()
    {
        Mesh mesh = new Mesh();

        List<Vector3> vertices = new List<Vector3>();
        List<int> triangles = new List<int>();

        vertices.Add(Vector3.zero); // 中心

        for (int i = 0; i <= segments; i++)
        {
            float currentAngle = -angle / 2 + angle * i / segments;
            float rad = Mathf.Deg2Rad * currentAngle;
            vertices.Add(new Vector3(Mathf.Sin(rad) * radius, Mathf.Cos(rad) * radius, 0));
        }

        for (int i = 1; i <= segments; i++)
        {
            triangles.Add(0);
            triangles.Add(i);
            triangles.Add(i + 1);
        }

        mesh.SetVertices(vertices);
        mesh.SetTriangles(triangles, 0);
        mesh.RecalculateNormals();
    }
}
