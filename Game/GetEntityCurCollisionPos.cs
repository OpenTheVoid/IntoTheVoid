// Decompiled with JetBrains decompiler
// Type: GetEntityCurCollisionPos
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Linq;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class GetEntityCurCollisionPos : 
  IEffectStartPos,
  IDynamicReference,
  IDynamicCopy<IEffectStartPos>,
  IReference
{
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
      int num = self.TryGetEventArg<EventParams.OnCollision>(EntityTriggerType.OnCollision, out onCollision) ? 1 : 0;
      EventParams.OnTrigger onTrigger;
      bool eventArg = self.TryGetEventArg<EventParams.OnTrigger>(EntityTriggerType.OnEnter, out onTrigger);
      if (num == 0 && !eventArg)
        LogManager.LogError($"没有检测到Entityid:{self.ExcelID}  的OnCollision缓存数据");
      Vector3 effectPos = componentData.Caster?.beObject?.CachedTransform.position ?? Vector3.zero;
      if (num != 0)
        effectPos = onCollision.CollisionCache.First<CollisionInfo>().position;
      else if (eventArg)
      {
        Collider key = onTrigger.CacheColliders.First<Collider>();
        Vector3 vector3;
        effectPos = onTrigger.snapShotPos == null || !onTrigger.snapShotPos.TryGetValue(key, out vector3) ? key.ClosestPoint(self.beObject.CachedTransform.position) : vector3;
      }
      return effectPos;
    }
    LogManager.LogError("@策划 只有实才可以获取特效的被碰撞位置");
    BeUnit caster1 = componentData.Caster;
    return caster1 == null ? Vector3.zero : caster1.beObject.CachedTransform.position;
  }

  public GameObject GetFollowObj(ComponentData componentData)
  {
    LogManager.LogError("@策划 改类型无法做跟随");
    return (GameObject) null;
  }

  public bool CheckIsValid(ComponentData componentData)
  {
    return componentData.Self is EntityUnit self && !self.Invalid();
  }

  public BeUnit GetFollowUnit(ComponentData componentData)
  {
    LogManager.LogError("@策划 改类型无法做跟随");
    return (BeUnit) null;
  }

  public Vector3 GetFollowScale(ComponentData componentData) => Vector3.one;

  public void SafeSetReferenceID(int uid)
  {
  }

  public IEffectStartPos Copy()
  {
    return (IEffectStartPos) ReferencePool.Acquire<GetEntityCurCollisionPos>();
  }

  public void Clear()
  {
  }
}
