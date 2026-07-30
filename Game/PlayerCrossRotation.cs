// Decompiled with JetBrains decompiler
// Type: PlayerCrossRotation
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Battle.Multiplayer;
using GameFramework;
using TPS.RunTime;
using UnityEngine;

using Utility = TPS.RunTime.Utility;

#nullable disable
public class PlayerCrossRotation : 
  IEffectRotation,
  IDynamicReference,
  IDynamicCopy<IEffectRotation>,
  IReference
{
  public Quaternion GetEffectRotation(ComponentData componentData)
  {
    return Singleton<RoomManagerDemo>.instance.isInMultiplayerBattle && componentData.Caster is CharacterUnit caster && !caster.Invalid() ? Quaternion.LookRotation(caster.CrossDirection()) : Quaternion.LookRotation(Utility.CrossDirection());
  }

  public bool CheckIsValid(ComponentData componentData) => true;

  public void SafeSetReferenceID(int uid)
  {
  }

  public IEffectRotation Copy() => (IEffectRotation) ReferencePool.Acquire<PlayerCrossRotation>();

  public void Clear()
  {
  }
}
