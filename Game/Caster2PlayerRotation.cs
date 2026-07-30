// Decompiled with JetBrains decompiler
// Type: Caster2PlayerRotation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class Caster2PlayerRotation : 
  IEffectRotation,
  IDynamicReference,
  IDynamicCopy<IEffectRotation>,
  IReference
{
  public Quaternion GetEffectRotation(ComponentData componentData)
  {
    if (componentData.Caster == null || componentData.Caster.Invalid())
      return Quaternion.identity;
    SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
    return (Object) componentData.Caster.beObject == (Object) characterObj ? Quaternion.identity : Quaternion.LookRotation(characterObj.transform.position - componentData.Caster.beObject.CachedTransform.position);
  }

  public bool CheckIsValid(ComponentData componentData)
  {
    return componentData.Caster != null && !componentData.Caster.Invalid();
  }

  public void SafeSetReferenceID(int uid)
  {
  }

  public IEffectRotation Copy() => (IEffectRotation) ReferencePool.Acquire<Caster2PlayerRotation>();

  public void Clear()
  {
  }
}
