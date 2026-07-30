// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.EntityGetCrossDirection
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class EntityGetCrossDirection : EntityGetStartRotFunc
{
  public MyLayerMask impactLayers;

  public override void SafeSetReferenceID(int uid)
  {
  }

  public override IEntityGetStartRotation Copy()
  {
    EntityGetCrossDirection getCrossDirection = ReferencePool.Acquire<EntityGetCrossDirection>();
    getCrossDirection.impactLayers = this.impactLayers;
    return (IEntityGetStartRotation) getCrossDirection;
  }

  public override void Clear()
  {
  }

  public override Quaternion GetRot() => Quaternion.LookRotation(Utility.CrossDirection());
}
