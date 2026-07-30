// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.VarGameObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class VarGameObject : Variable<GameObject>
{
  public static implicit operator VarGameObject(GameObject value)
  {
    VarGameObject varGameObject = ReferencePool.Acquire<VarGameObject>();
    varGameObject.Value = value;
    return varGameObject;
  }

  public static implicit operator GameObject(VarGameObject value) => value.Value;
}
