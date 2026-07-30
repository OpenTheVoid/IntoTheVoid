// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SharedPGameObjectList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class SharedPGameObjectList : SharedParams<List<GameObject>>
{
  public static SharedPGameObjectList Acquire() => ReferencePool.Acquire<SharedPGameObjectList>();

  public SharedPGameObjectList Copy()
  {
    return this.CopyToParam<SharedPGameObjectList>(ReferencePool.Acquire<SharedPGameObjectList>());
  }

  public override SharedParams<List<GameObject>> CopySelf()
  {
    return (SharedParams<List<GameObject>>) this.CopyToParam<SharedPGameObjectList>(ReferencePool.Acquire<SharedPGameObjectList>());
  }
}
