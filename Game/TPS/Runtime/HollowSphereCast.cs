// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.HollowSphereCast
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public class HollowSphereCast : CollisionCastData
{
  public float outsideRadius;
  public float innerRadius;

  public override CollisionCastData Copy()
  {
    HollowSphereCast hollowSphereCast = new HollowSphereCast();
    hollowSphereCast.forward = this.forward;
    hollowSphereCast.MaxCollisionCount = this.MaxCollisionCount;
    hollowSphereCast.Camp = this.Camp;
    hollowSphereCast.ImpactLayers = this.ImpactLayers;
    hollowSphereCast.IsBlockDamage = this.IsBlockDamage;
    hollowSphereCast.BlockLayers = this.BlockLayers;
    hollowSphereCast.outsideRadius = this.outsideRadius;
    hollowSphereCast.innerRadius = this.innerRadius;
    return (CollisionCastData) hollowSphereCast;
  }
}
