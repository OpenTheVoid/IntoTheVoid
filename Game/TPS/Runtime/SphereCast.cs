// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SphereCast
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public class SphereCast : CollisionCastData
{
  public IRadius radius;

  public override CollisionCastData Copy()
  {
    SphereCast sphereCast = new SphereCast();
    sphereCast.forward = this.forward;
    sphereCast.MaxCollisionCount = this.MaxCollisionCount;
    sphereCast.Camp = this.Camp;
    sphereCast.ImpactLayers = this.ImpactLayers;
    sphereCast.IsBlockDamage = this.IsBlockDamage;
    sphereCast.BlockLayers = this.BlockLayers;
    sphereCast.radius = this.radius;
    return (CollisionCastData) sphereCast;
  }
}
