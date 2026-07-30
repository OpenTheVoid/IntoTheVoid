// Decompiled with JetBrains decompiler
// Type: GetEntityPos
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class GetEntityPos : 
  IEffectStartPos,
  IDynamicReference,
  IDynamicCopy<IEffectStartPos>,
  IReference
{
  public Vector3 GetEffectPos(ComponentData componentData, ref Vector3 offsetPos)
  {
    if (componentData.Self is EntityUnit self)
    {
      if (!self.Invalid())
        return self.beObject.CachedTransform.position;
      if ((bool) (Object) self.beObject)
        return self.beObject.CachedTransform.position;
      BeUnit caster = componentData.Caster;
      return caster == null ? Vector3.zero : caster.beObject.CachedTransform.position;
    }
    LogManager.LogError($"@策划 只有实体可以获取当前位置 {componentData.OwnerExcelID}");
    BeUnit caster1 = componentData.Caster;
    return caster1 == null ? Vector3.zero : caster1.beObject.CachedTransform.position;
  }

  public GameObject GetFollowObj(ComponentData componentData)
  {
    if (componentData.Self is EntityUnit self)
    {
      if (!self.Invalid())
        return self.beObject.gameObject;
      LogManager.LogError("实体已失效 但却仍然在创建特效");
      return componentData.Caster?.beObject.gameObject;
    }
    LogManager.LogError("@策划 只有实才可以获取跟随目标");
    return (GameObject) null;
  }

  public bool CheckIsValid(ComponentData componentData)
  {
    return componentData.Self is EntityUnit self && !self.Invalid();
  }

  public BeUnit GetFollowUnit(ComponentData componentData)
  {
    if (componentData.Self is EntityUnit self)
    {
      if (!self.Invalid())
        return (BeUnit) self;
      LogManager.LogError("实体已失效 但却仍然在创建特效");
      return (BeUnit) null;
    }
    LogManager.LogError("@策划 只有实才可以获取跟随目标");
    return (BeUnit) null;
  }

  public Vector3 GetFollowScale(ComponentData componentData) => Vector3.one;

  public void SafeSetReferenceID(int uid)
  {
  }

  public IEffectStartPos Copy() => (IEffectStartPos) ReferencePool.Acquire<GetEntityPos>();

  public void Clear()
  {
  }
}
