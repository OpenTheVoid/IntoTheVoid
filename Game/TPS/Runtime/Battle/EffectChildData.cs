// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.EffectChildData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.Utilities;
using System.Collections.Generic;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class EffectChildData : IDynamicReference, IDynamicCopy<EffectChildData>, IReference
{
  public SharedPInt EffectID;
  public EffectChild[] m_EffectChild;

  public void SafeSetReferenceID(int uid)
  {
    this.EffectID?.SafeSetReferenceID(uid);
    EffectChild[] effectChild = this.m_EffectChild;
    if (effectChild == null)
      return;
    effectChild.SafeSetReferenceID(uid);
  }

  public EffectChildData Copy()
  {
    EffectChildData effectChildData = ReferencePool.Acquire<EffectChildData>();
    effectChildData.EffectID = this.EffectID?.Copy();
    EffectChild[] effectChild = this.m_EffectChild;
    effectChildData.m_EffectChild = effectChild != null ? effectChild.Copy() : (EffectChild[]) null;
    return effectChildData;
  }

  public void Clear()
  {
    SharedPInt effectId = this.EffectID;
    if (effectId != null)
      ((IReference) effectId).Release();
    EffectChild[] effectChild = this.m_EffectChild;
    if (effectChild == null)
      return;
    effectChild.Release();
  }

  public void Invoke(CharacterUnit characterUnit, BuffUnit buffUnit)
  {
    SharedPInt effectId = this.EffectID;
    int num = effectId != null ? effectId.GetValue() : 0;
    if (num == 0)
      return;
    List<int> unitEffects = Singleton<EffectManager>.instance.GetUnitEffects((BaseUnit) buffUnit);
    if (LinqExtensions.IsNullOrEmpty<int>((IList<int>) unitEffects) || LinqExtensions.IsNullOrEmpty<EffectChild>((IList<EffectChild>) this.m_EffectChild))
      return;
    foreach (int uid in unitEffects)
    {
      EffectData effectData = Singleton<EffectManager>.GetInstance().GetEffectData(uid);
      if (effectData != null && effectData.EffectCompose.ExcelID == num && !((Object) effectData.BeObject == (Object) null))
      {
        foreach (EffectChild effectChild in this.m_EffectChild)
          effectChild.Invoke(characterUnit, effectData.BeObject.transform);
        break;
      }
    }
  }

  public void UnInit()
  {
    if (LinqExtensions.IsNullOrEmpty<EffectChild>((IList<EffectChild>) this.m_EffectChild))
      return;
    foreach (EffectChild effectChild in this.m_EffectChild)
      effectChild.UnInit();
  }
}
