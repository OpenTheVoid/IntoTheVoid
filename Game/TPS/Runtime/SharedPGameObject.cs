// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SharedPGameObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class SharedPGameObject : SharedParams<GameObject>
{
  public static SharedPGameObject Acquire() => ReferencePool.Acquire<SharedPGameObject>();

  public SharedPGameObject Copy()
  {
    return this.CopyToParam<SharedPGameObject>(ReferencePool.Acquire<SharedPGameObject>());
  }

  public override SharedParams<GameObject> CopySelf()
  {
    return (SharedParams<GameObject>) this.CopyToParam<SharedPGameObject>(ReferencePool.Acquire<SharedPGameObject>());
  }
}
