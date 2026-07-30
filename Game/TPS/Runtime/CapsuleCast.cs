// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CapsuleCast
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public class CapsuleCast : CollisionCastData
{
  public float radius;
  public float height;

  public override CollisionCastData Copy()
  {
    CapsuleCast capsuleCast = new CapsuleCast();
    capsuleCast.forward = this.forward;
    capsuleCast.MaxCollisionCount = this.MaxCollisionCount;
    capsuleCast.Camp = this.Camp;
    capsuleCast.ImpactLayers = this.ImpactLayers;
    capsuleCast.IsBlockDamage = this.IsBlockDamage;
    capsuleCast.BlockLayers = this.BlockLayers;
    capsuleCast.radius = this.radius;
    capsuleCast.height = this.height;
    return (CollisionCastData) capsuleCast;
  }
}
