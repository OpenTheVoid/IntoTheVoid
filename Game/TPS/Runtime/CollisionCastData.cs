// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.CollisionCastData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.Pool;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public abstract class CollisionCastData
{
  public Vector3 center;
  public Vector3 forward;
  public int MaxCollisionCount;
  public BeUnitCampRelation Camp;
  public MyLayerMask ImpactLayers;
  public bool IsBlockDamage;
  public MyLayerMask BlockLayers;

  public bool TryGet(DotInfo dotInfo, HashSet<Collider> colliders)
  {
    Collider[] colliderArray = GameFramework.Pool.ArrayPool<Collider>.Shared.Rent(this.MaxCollisionCount);
    if (!this.OverlapCast(dotInfo, colliderArray, colliders))
    {
      GameFramework.Pool.ArrayPool<Collider>.Shared.Return(colliderArray, true);
      return false;
    }
    this.CheckBlock(dotInfo, colliders);
    GameFramework.Pool.ArrayPool<Collider>.Shared.Return(colliderArray, true);
    return true;
  }

  private bool OverlapCast(DotInfo dotInfo, Collider[] colliderHit, HashSet<Collider> colliders)
  {
    BeUnit owner1 = dotInfo.AttackerSnapShot?.owner;
    BeUnit owner2 = dotInfo.ReceiverSnapShot?.owner;
    if ((Object) owner1?.beObject == (Object) null || (Object) owner2?.beObject == (Object) null)
      return false;
    int layer = owner1.GetLayerMask(this.Camp);
    if (layer == 0)
      layer = (int) this.ImpactLayers;
    return Utility.CheckOverlapCast(this, owner2.beObject.gameObject, colliderHit, layer, colliders, eliminateSelf: false);
  }

  private void CheckBlock(DotInfo dotInfo, HashSet<Collider> colliders)
  {
    if (!this.IsBlockDamage)
      return;
    Utility.CheckBlock(dotInfo.ReceiverSnapShot.owner.beObject.transform.position, colliders, (int) this.BlockLayers);
  }

  public abstract CollisionCastData Copy();
}
