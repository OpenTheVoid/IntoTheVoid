// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.BuffCountPercent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class BuffCountPercent : EffectFromBase
{
  public SharedPInt BuffID;
  public SharedPBool Reverse;
  private CharacterUnit _characterUnit;

  public override void SafeSetReferenceID(int uid)
  {
    this.BuffID?.SafeSetReferenceID(uid);
    this.Reverse?.SafeSetReferenceID(uid);
  }

  public override EffectFromBase Copy()
  {
    BuffCountPercent buffCountPercent = ReferencePool.Acquire<BuffCountPercent>();
    buffCountPercent.BuffID = this.BuffID?.Copy();
    buffCountPercent.Reverse = this.Reverse?.Copy();
    return (EffectFromBase) buffCountPercent;
  }

  public override void Clear()
  {
    SharedPInt buffId = this.BuffID;
    if (buffId != null)
      ((IReference) buffId).Release();
    SharedPBool reverse = this.Reverse;
    if (reverse == null)
      return;
    ((IReference) reverse).Release();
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
    BuffUnit buff = Singleton<BuffManager>.instance.GetBuff((IBuffTarget) this._characterUnit, this.BuffID.GetValue());
    float num = (float) (buff?.buffLayer ?? 0.0) / (float) (buff?.MaxStack ?? 1.0);
    SharedPBool reverse = this.Reverse;
    bool flag = reverse != null && reverse.GetValue();
    value = flag ? 1f - num : num;
    if ((double) Mathf.Abs(this.oldValue - value) < 0.0099999997764825821)
      return false;
    this.oldValue = value;
    return true;
  }
}
