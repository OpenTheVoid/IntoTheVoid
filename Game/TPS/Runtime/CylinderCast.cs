// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CylinderCast
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public class CylinderCast : CollisionCastData
{
  public float angle;
  public float radius;
  public float height;

  public override CollisionCastData Copy()
  {
    CylinderCast cylinderCast = new CylinderCast();
    cylinderCast.forward = this.forward;
    cylinderCast.MaxCollisionCount = this.MaxCollisionCount;
    cylinderCast.Camp = this.Camp;
    cylinderCast.ImpactLayers = this.ImpactLayers;
    cylinderCast.IsBlockDamage = this.IsBlockDamage;
    cylinderCast.BlockLayers = this.BlockLayers;
    cylinderCast.angle = this.angle;
    cylinderCast.radius = this.radius;
    cylinderCast.height = this.height;
    return (CollisionCastData) cylinderCast;
  }
}
