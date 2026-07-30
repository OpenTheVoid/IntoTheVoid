// Decompiled with JetBrains decompiler
// Type: Spine.Unity.SpineMesh
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity;

public static class SpineMesh
{
  internal const HideFlags MeshHideflags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild;

  public static Mesh NewSkeletonMesh()
  {
    Mesh mesh = new Mesh();
    mesh.MarkDynamic();
    mesh.name = "Skeleton Mesh";
    mesh.hideFlags = HideFlags.DontSaveInEditor | HideFlags.DontSaveInBuild;
    return mesh;
  }
}
