// Decompiled with JetBrains decompiler
// Type: GetTeamPos
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPS.RunTime;
using UnityEngine;

#nullable disable
public class GetTeamPos : 
  IEffectStartPos,
  IDynamicReference,
  IDynamicCopy<IEffectStartPos>,
  IReference
{
  public Vector3 GetEffectPos(ComponentData componentData, ref Vector3 offsetPos) => Vector3.zero;

  public GameObject GetFollowObj(ComponentData componentData) => (GameObject) null;

  public bool CheckIsValid(ComponentData componentData) => true;

  public BeUnit GetFollowUnit(ComponentData componentData) => (BeUnit) null;

  public Vector3 GetFollowScale(ComponentData componentData) => Vector3.one;

  public void SafeSetReferenceID(int uid)
  {
  }

  public IEffectStartPos Copy() => (IEffectStartPos) ReferencePool.Acquire<GetTeamPos>();

  public void Clear()
  {
  }
}
