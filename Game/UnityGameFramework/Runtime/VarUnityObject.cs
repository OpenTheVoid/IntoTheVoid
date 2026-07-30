// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.VarUnityObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public sealed class VarUnityObject : Variable<Object>
{
  public static implicit operator VarUnityObject(Object value)
  {
    VarUnityObject varUnityObject = ReferencePool.Acquire<VarUnityObject>();
    varUnityObject.Value = value;
    return varUnityObject;
  }

  public static implicit operator Object(VarUnityObject value) => value.Value;
}
