// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AttenuationDamage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using TPSData;

#nullable disable
namespace TPS.RunTime;

public class AttenuationDamage : NormalDamage
{
  public SharedPFloat m_AttenuationMulti;
  private int _index;

  public override void SafeSetReferenceID(int uid)
  {
    base.SafeSetReferenceID(uid);
    this.m_AttenuationMulti?.SafeSetReferenceID(uid);
    this._index = 0;
  }

  public override IGiveDamage Copy()
  {
    AttenuationDamage com = ReferencePool.Acquire<AttenuationDamage>();
    this.CopySelf((NormalDamage) com);
    com.m_AttenuationMulti = this.m_AttenuationMulti?.Copy();
    return (IGiveDamage) com;
  }

  public override void Clear()
  {
    base.Clear();
    this._index = 0;
    SharedPFloat attenuationMulti = this.m_AttenuationMulti;
    if (attenuationMulti == null)
      return;
    ((IReference) attenuationMulti).Release();
  }

  public override void GiveDamage(EntityUnit entityUnit, BeUnit target, HurtBox hurtBox)
  {
    ++this._index;
    base.GiveDamage(entityUnit, target, hurtBox);
  }

  protected override ElementInfo CreateElementInfo(EntityUnit entityUnit)
  {
    SharedPFloat attenuationMulti = this.m_AttenuationMulti;
    float num1 = (float) Math.Pow(attenuationMulti != null ? (double) attenuationMulti.Value : 1.0, (double) this._index);
    float num2 = this.m_EntityDamageMulti.Value * entityUnit.ComMult * num1;
    ElementFlag elementFlag = entityUnit.ElementFlag;
    ElementDamageInfo elementDamageInfo = new ElementDamageInfo()
    {
      OriginDamage = num2
    };
    return new ElementInfo(new OneElement()
    {
      ElementFlag = elementFlag,
      Damage = elementDamageInfo
    });
  }

  protected override CriticalInfo CreateCriticalInfo(EntityUnit entityUnit)
  {
    SharedPFloat criticalRare = this.m_CriticalRare;
    float num = criticalRare != null ? criticalRare.GetValue() : 0.0f;
    float attrValue = entityUnit.GetAttrValue(EntityAttr.AttrType.Crit);
    if ((double) num < 1.0 && (double) attrValue >= 1.0)
      ++num;
    return new CriticalInfo() { critRate = num };
  }
}
