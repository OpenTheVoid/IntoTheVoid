// Decompiled with JetBrains decompiler
// Type: GetEntityTriggerPos
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Linq;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class GetEntityTriggerPos : 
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
      EventParams.OnTrigger onTrigger;
      if (!self.TryGetEventArg<EventParams.OnTrigger>(EntityTriggerType.OnEnter, out onTrigger))
        return self.beObject.transform.position;
      Collider collider = onTrigger.CacheColliders.First<Collider>();
      return (Object) collider == (Object) null || (Object) collider.gameObject == (Object) null ? self.beObject.transform.position : collider.bounds.ClosestPoint(self.beObject.transform.position);
    }
    LogManager.LogError("@策划 只有实才可以获取Trigger位置");
    return Vector3.zero;
  }

  public GameObject GetFollowObj(ComponentData componentBase)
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

  public IEffectStartPos Copy() => (IEffectStartPos) ReferencePool.Acquire<GetEntityTriggerPos>();

  public void Clear()
  {
  }
}
