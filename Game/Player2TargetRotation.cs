// Decompiled with JetBrains decompiler
// Type: Player2TargetRotation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class Player2TargetRotation : 
  IEffectRotation,
  IDynamicReference,
  IDynamicCopy<IEffectRotation>,
  IReference
{
  public Quaternion GetEffectRotation(ComponentData componentData)
  {
    SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
    BeUnit attackTarget = characterObj.GetAttackTarget();
    return attackTarget == null ? Quaternion.identity : Quaternion.LookRotation(attackTarget.beObject.transform.position - characterObj.transform.position);
  }

  public bool CheckIsValid(ComponentData componentData)
  {
    SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
    return (bool) (Object) characterObj && characterObj.GetAttackTarget() != null;
  }

  public void SafeSetReferenceID(int uid)
  {
  }

  public IEffectRotation Copy() => (IEffectRotation) ReferencePool.Acquire<Player2TargetRotation>();

  public void Clear()
  {
  }
}
