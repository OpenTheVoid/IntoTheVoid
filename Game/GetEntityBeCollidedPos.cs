// Decompiled with JetBrains decompiler
// Type: GetEntityBeCollidedPos
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Linq;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class GetEntityBeCollidedPos : 
  IEffectStartPos,
  IDynamicReference,
  IDynamicCopy<IEffectStartPos>,
  IReference
{
  public TPSData.PointType PointType;

  public Vector3 GetEffectPos(ComponentData componentData, ref Vector3 offsetPos)
  {
    if (componentData.Self is EntityUnit self)
    {
      if (self.Invalid())
      {
        BeUnit caster = componentData.Caster;
        return caster == null ? Vector3.zero : caster.beObject.CachedTransform.position;
      }
      EventParams.OnCollision onCollision;
      bool eventArg1 = self.TryGetEventArg<EventParams.OnCollision>(EntityTriggerType.OnCollision, out onCollision);
      EventParams.OnTrigger onTrigger;
      bool eventArg2 = self.TryGetEventArg<EventParams.OnTrigger>(EntityTriggerType.OnEnter, out onTrigger);
      if (!eventArg1 && !eventArg2)
      {
        LogManager.LogError($"没有检测到 Entityid:{self.ExcelID} 的OnCollision缓存数据");
        return self.beObject.transform.position;
      }
      Collider collider = eventArg1 ? onCollision.CollisionCache.First<CollisionInfo>().hitCollider : onTrigger.CacheColliders.First<Collider>();
      Vector3 effectPos = collider.ClosestPoint(self.beObject.CachedTransform.position);
      if (this.PointType == TPSData.PointType.Null)
        return effectPos;
      BeUnit beUnit = collider.gameObject.GetComponent<HurtBox>()?.TryGetOwnerBeObject()?.beUnit;
      return beUnit == null || beUnit.Invalid() ? effectPos : beUnit.beObject.GetPointPos(this.PointType);
    }
    LogManager.LogError("@策划 只有实才可以获取特效的被碰撞位置");
    BeUnit caster1 = componentData.Caster;
    return caster1 == null ? Vector3.zero : caster1.beObject.CachedTransform.position;
  }

  public GameObject GetFollowObj(ComponentData componentData)
  {
    LogManager.LogError("@策划 该类型无法做跟随");
    return (GameObject) null;
  }

  public bool CheckIsValid(ComponentData componentData)
  {
    return componentData.Self is EntityUnit self && !self.Invalid();
  }

  public BeUnit GetFollowUnit(ComponentData componentData)
  {
    LogManager.LogError("@策划 该类型无法做跟随");
    return (BeUnit) null;
  }

  public Vector3 GetFollowScale(ComponentData componentData) => Vector3.one;

  public void SafeSetReferenceID(int uid)
  {
  }

  public IEffectStartPos Copy()
  {
    GetEntityBeCollidedPos entityBeCollidedPos = ReferencePool.Acquire<GetEntityBeCollidedPos>();
    entityBeCollidedPos.PointType = this.PointType;
    return (IEffectStartPos) entityBeCollidedPos;
  }

  public void Clear()
  {
  }
}
