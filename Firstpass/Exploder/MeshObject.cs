// Decompiled with JetBrains decompiler
// Type: Exploder.MeshObject
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Exploder;

internal struct MeshObject
{
  public ExploderMesh mesh;
  public Material material;
  public ExploderTransform transform;
  public Transform parent;
  public Vector3 position;
  public Quaternion rotation;
  public Vector3 localScale;
  public GameObject original;
  public ExploderOption option;
  public GameObject skinnedOriginal;
  public GameObject bakeObject;
  public float distanceRatio;
  public int id;
}
