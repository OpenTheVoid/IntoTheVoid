// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.EffectChild
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class EffectChild : IDynamicReference, IDynamicCopy<EffectChild>, IReference
{
  public SharedPString Path;
  public EffectFromBase EffectFrom;
  public EffectToBase EffectTo;
  private Transform child;

  public void SafeSetReferenceID(int uid)
  {
    this.Path?.SafeSetReferenceID(uid);
    this.EffectFrom?.SafeSetReferenceID(uid);
    this.EffectTo?.SafeSetReferenceID(uid);
  }

  public EffectChild Copy()
  {
    EffectChild effectChild = ReferencePool.Acquire<EffectChild>();
    effectChild.Path = this.Path?.Copy();
    effectChild.EffectFrom = this.EffectFrom?.Copy();
    effectChild.EffectTo = this.EffectTo?.Copy();
    return effectChild;
  }

  public void Clear()
  {
    SharedPString path = this.Path;
    if (path != null)
      ((IReference) path).Release();
    EffectFromBase effectFrom = this.EffectFrom;
    if (effectFrom != null)
      ((IReference) effectFrom).Release();
    EffectToBase effectTo = this.EffectTo;
    if (effectTo == null)
      return;
    ((IReference) effectTo).Release();
  }

  public void UnInit()
  {
    this.EffectFrom?.UnInit();
    this.EffectTo?.UnInit();
    this.child = (Transform) null;
  }

  public void Invoke(CharacterUnit characterUnit, Transform parent)
  {
    if (this.Path == null || this.EffectTo == null)
      return;
    if ((Object) this.child == (Object) null)
    {
      string n = this.Path.GetValue();
      this.child = parent.Find(n);
      this.EffectFrom?.Init(characterUnit);
      this.EffectTo.Init(this.child);
    }
    float num;
    if (!this.TryGetValue(out num))
      return;
    this.EffectTo.Invoke(num);
  }

  private bool TryGetValue(out float value)
  {
    value = 0.0f;
    return this.EffectFrom != null && this.EffectFrom.Invoke(out value);
  }
}
