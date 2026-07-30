// Decompiled with JetBrains decompiler
// Type: Spine.Unity.MeshGeneratorBuffers
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity;

public struct MeshGeneratorBuffers
{
  public int vertexCount;
  public Vector3[] vertexBuffer;
  public Vector2[] uvBuffer;
  public Color32[] colorBuffer;
  public MeshGenerator meshGenerator;
}
