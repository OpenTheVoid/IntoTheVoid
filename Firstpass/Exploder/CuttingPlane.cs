// Decompiled with JetBrains decompiler
// Type: Exploder.CuttingPlane
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Exploder;

internal class CuttingPlane
{
  private readonly System.Random random;
  private readonly Plane plane;
  private readonly Core core;
  private static Vector3[] rectAxis = new Vector3[3]
  {
    new Vector3(1f, 0.0f, 0.0f),
    new Vector3(0.0f, 1f, 0.0f),
    new Vector3(0.0f, 0.0f, 1f)
  };

  public CuttingPlane(Core core)
  {
    this.random = new System.Random();
    this.plane = new Plane(Vector3.one, Vector3.zero);
    this.core = core;
  }

  private Plane GetRandomPlane(ExploderMesh mesh)
  {
    this.plane.Set(new Vector3((float) (this.random.NextDouble() * 2.0 - 1.0), (float) (this.random.NextDouble() * 2.0 - 1.0), (float) (this.random.NextDouble() * 2.0 - 1.0)), mesh.centroid);
    return this.plane;
  }

  private Plane GetRectangularRegularPlane(ExploderMesh mesh, int attempt)
  {
    float num1 = mesh.max.x - mesh.min.x;
    float num2 = mesh.max.y - mesh.min.y;
    float num3 = mesh.max.z - mesh.min.z;
    int index = ((double) num1 <= (double) num2 ? ((double) num2 <= (double) num3 ? 2 : 1) : ((double) num1 <= (double) num3 ? 2 : 0)) + attempt;
    if (index > 2)
      return this.GetRandomPlane(mesh);
    this.plane.Set(CuttingPlane.rectAxis[index], mesh.centroid);
    return this.plane;
  }

  private Plane GetRectangularRandom(ExploderMesh mesh, int attempt)
  {
    int index = this.random.Next(0, 3) + attempt;
    if (index > 2)
      return this.GetRandomPlane(mesh);
    this.plane.Set(CuttingPlane.rectAxis[index], mesh.centroid);
    return this.plane;
  }

  public Plane GetPlane(ExploderMesh mesh, int attempt)
  {
    switch (this.core.parameters.CuttingStyle)
    {
      case ExploderObject.CuttingStyleOption.Random:
        return this.GetRandomPlane(mesh);
      case ExploderObject.CuttingStyleOption.RectangularRandom:
        return this.GetRectangularRandom(mesh, attempt);
      case ExploderObject.CuttingStyleOption.RectangularRegular:
        return this.GetRectangularRegularPlane(mesh, attempt);
      default:
        return (Plane) null;
    }
  }
}
