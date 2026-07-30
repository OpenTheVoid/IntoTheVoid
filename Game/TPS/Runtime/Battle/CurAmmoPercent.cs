// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CurAmmoPercent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class CurAmmoPercent : EffectFromBase
{
  public SharedPBool Reverse;
  private CharacterUnit _characterUnit;

  public override void SafeSetReferenceID(int uid) => this.Reverse?.SafeSetReferenceID(uid);

  public override EffectFromBase Copy()
  {
    CurAmmoPercent curAmmoPercent = ReferencePool.Acquire<CurAmmoPercent>();
    curAmmoPercent.Reverse = this.Reverse?.Copy();
    return (EffectFromBase) curAmmoPercent;
  }

  public override void Clear()
  {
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
    if (this._characterUnit == null)
      return false;
    float num = this._characterUnit.GetAttrValue(AttributeType.CurAmmo, AttributeStateType.Final, false) / this._characterUnit.GetAttrValue(AttributeType.MaxAmmo, AttributeStateType.Final, false);
    SharedPBool reverse = this.Reverse;
    bool flag = reverse != null && reverse.GetValue();
    value = flag ? 1f - num : num;
    if ((double) Mathf.Abs(this.oldValue - value) < 0.0099999997764825821)
      return false;
    this.oldValue = value;
    return true;
  }
}
