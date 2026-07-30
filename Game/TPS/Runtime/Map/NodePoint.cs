// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.NodePoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Map;

[Serializable]
public class NodePoint
{
  [SerializeField]
  public int uid;
  [SerializeField]
  public Transform targetTransform;

  public bool isValid => (UnityEngine.Object) this.targetTransform != (UnityEngine.Object) null;

  public Vector3 Position
  {
    get
    {
      return !((UnityEngine.Object) this.targetTransform != (UnityEngine.Object) null) ? Vector3.zero : this.targetTransform.position;
    }
  }

  public NodePoint(Transform trans, int id)
  {
    this.targetTransform = trans;
    this.uid = id;
  }
}
