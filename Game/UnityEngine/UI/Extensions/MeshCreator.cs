// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.MeshCreator
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace UnityEngine.UI.Extensions;

[ExecuteInEditMode]
public class MeshCreator : MonoBehaviour
{
  public void CreateMesh(List<Vector2> points)
  {
    Vector2[] array = points.ToArray();
    int[] numArray = new Triangulator(array).Triangulate();
    Vector3[] vector3Array = new Vector3[array.Length];
    for (int index = 0; index < vector3Array.Length; ++index)
      vector3Array[index] = new Vector3(array[index].x, array[index].y, 0.0f);
    Mesh mesh = new Mesh();
    mesh.vertices = vector3Array;
    mesh.triangles = numArray;
    mesh.RecalculateNormals();
    mesh.RecalculateBounds();
    this.GetComponent<MeshFilter>().mesh = mesh;
  }
}
