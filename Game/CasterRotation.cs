// Decompiled with JetBrains decompiler
// Type: CasterRotation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class CasterRotation : 
  IEffectRotation,
  IDynamicReference,
  IDynamicCopy<IEffectRotation>,
  IReference
{
  public Quaternion GetEffectRotation(ComponentData componentData)
  {
    return componentData.Caster == null || componentData.Caster.Invalid() ? Quaternion.identity : Quaternion.LookRotation(componentData.Caster.beObject.CachedTransform.forward);
  }

  public bool CheckIsValid(ComponentData componentData)
  {
    return componentData.Caster != null && !componentData.Caster.Invalid();
  }

  public void SafeSetReferenceID(int uid)
  {
  }

  public IEffectRotation Copy() => (IEffectRotation) ReferencePool.Acquire<CasterRotation>();

  public void Clear()
  {
  }
}
