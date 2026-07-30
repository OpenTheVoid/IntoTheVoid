// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.BoxCast
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class BoxCast : CollisionCastData
{
  public Vector3 size;

  public override CollisionCastData Copy()
  {
    BoxCast boxCast = new BoxCast();
    boxCast.forward = this.forward;
    boxCast.MaxCollisionCount = this.MaxCollisionCount;
    boxCast.Camp = this.Camp;
    boxCast.ImpactLayers = this.ImpactLayers;
    boxCast.IsBlockDamage = this.IsBlockDamage;
    boxCast.BlockLayers = this.BlockLayers;
    boxCast.size = this.size;
    return (CollisionCastData) boxCast;
  }
}
