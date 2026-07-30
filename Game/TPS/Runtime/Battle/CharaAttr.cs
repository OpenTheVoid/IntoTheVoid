// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.CharaAttr
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using TPSData;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Battle;

public class CharaAttr : EffectFromBase
{
  public AttributeType attributeType;
  private CharacterUnit _characterUnit;

  public override void SafeSetReferenceID(int uid)
  {
  }

  public override EffectFromBase Copy()
  {
    CharaAttr charaAttr = ReferencePool.Acquire<CharaAttr>();
    charaAttr.attributeType = this.attributeType;
    return (EffectFromBase) charaAttr;
  }

  public override void Clear()
  {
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
    value = this._characterUnit.GetAttrValue(this.attributeType, AttributeStateType.Final, false);
    if ((double) Mathf.Abs(this.oldValue - value) < 0.0099999997764825821)
      return false;
    this.oldValue = value;
    return true;
  }
}
