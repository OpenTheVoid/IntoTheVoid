// Decompiled with JetBrains decompiler
// Type: PlayerForwardRotation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class PlayerForwardRotation : 
  IEffectRotation,
  IDynamicReference,
  IDynamicCopy<IEffectRotation>,
  IReference
{
  public Quaternion GetEffectRotation(ComponentData componentData)
  {
    return (Object) Singleton<CharacterManager>.instance.CharacterObj == (Object) null ? Quaternion.identity : Quaternion.LookRotation(Singleton<CharacterManager>.instance.CharacterObj.transform.forward);
  }

  public bool CheckIsValid(ComponentData componentData)
  {
    return (Object) Singleton<CharacterManager>.instance.CharacterObj != (Object) null;
  }

  public void SafeSetReferenceID(int uid)
  {
  }

  public IEffectRotation Copy() => (IEffectRotation) ReferencePool.Acquire<PlayerForwardRotation>();

  public void Clear()
  {
  }
}
