// Decompiled with JetBrains decompiler
// Type: CondEntityEffectIsExist
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.Utilities;
using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
public class CondEntityEffectIsExist : ConditionBase
{
  public SharedPInt m_EffectID;
  public TPS.RunTime.EffectType m_EffectCheckType;
  public SharedPBool m_Inverse;

  public override void OnAwake(int uid)
  {
    this.m_EffectID?.SafeSetReferenceID(uid);
    this.m_Inverse?.SafeSetReferenceID(uid);
  }

  public override void Clear()
  {
    SharedPInt effectId = this.m_EffectID;
    if (effectId != null)
      ((IReference) effectId).Release();
    SharedPBool inverse = this.m_Inverse;
    if (inverse == null)
      return;
    ((IReference) inverse).Release();
  }

  public override bool OnCondition()
  {
    SharedPInt effectId = this.m_EffectID;
    if ((effectId != null ? (effectId.Value > 0 ? 1 : 0) : 0) == 0)
      return false;
    int num1 = !LinqExtensions.IsNullOrEmpty<int>((IList<int>) Singleton<EffectManager>.GetInstance().GetEntityUnitEffects(this.beUnit, this.m_EffectCheckType, this.m_EffectID.Value)) ? 1 : 0;
    SharedPBool inverse = this.m_Inverse;
    int num2 = inverse == null || !inverse.Value ? 1 : 0;
    return num1 == num2;
  }

  public override IConditionComponent Copy()
  {
    CondEntityEffectIsExist entityEffectIsExist = ReferencePool.Acquire<CondEntityEffectIsExist>();
    entityEffectIsExist.m_EffectID = this.m_EffectID?.Copy();
    entityEffectIsExist.m_EffectCheckType = this.m_EffectCheckType;
    entityEffectIsExist.m_Inverse = this.m_Inverse?.Copy();
    return (IConditionComponent) entityEffectIsExist;
  }
}
