// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ConeCast
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace TPS.RunTime;

public class ConeCast : CollisionCastData
{
  public float apexAngle;
  public float slantHeight;

  public override CollisionCastData Copy()
  {
    ConeCast coneCast = new ConeCast();
    coneCast.forward = this.forward;
    coneCast.MaxCollisionCount = this.MaxCollisionCount;
    coneCast.Camp = this.Camp;
    coneCast.ImpactLayers = this.ImpactLayers;
    coneCast.IsBlockDamage = this.IsBlockDamage;
    coneCast.BlockLayers = this.BlockLayers;
    coneCast.apexAngle = this.apexAngle;
    coneCast.slantHeight = this.slantHeight;
    return (CollisionCastData) coneCast;
  }
}
