// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.BuffCount
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class BuffCount : EffectFromBase
{
  public SharedPInt BuffID;
  private CharacterUnit _characterUnit;

  public override void SafeSetReferenceID(int uid) => this.BuffID?.SafeSetReferenceID(uid);

  public override EffectFromBase Copy()
  {
    BuffCount buffCount = ReferencePool.Acquire<BuffCount>();
    buffCount.BuffID = this.BuffID?.Copy();
    return (EffectFromBase) buffCount;
  }

  public override void Clear()
  {
    SharedPInt buffId = this.BuffID;
    if (buffId == null)
      return;
    ((IReference) buffId).Release();
  }

  public override void Init(CharacterUnit characterUnit)
  {
    base.Init(characterUnit);
    this._characterUnit = characterUnit;
  }

  public override void UnInit() => this._characterUnit = (CharacterUnit) null;

  public override bool Invoke(out float value)
  {
    value = 0.0f;
    if (this._characterUnit == null || this.BuffID == null)
      return false;
    float num = (float) (Singleton<BuffManager>.instance.GetBuff((IBuffTarget) this._characterUnit, this.BuffID.GetValue())?.buffLayer ?? 0.0);
    value = num;
    if ((double) Mathf.Abs(this.oldValue - value) < 1.0)
      return false;
    this.oldValue = value;
    return true;
  }
}
