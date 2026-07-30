// Decompiled with JetBrains decompiler
// Type: CondTeamEnergyEnough
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;

#nullable disable
public class CondTeamEnergyEnough : ConditionBase
{
  public SharedPBool Invert;

  public override void OnAwake(int uid) => this.Invert?.SafeSetReferenceID(uid);

  public override void Clear()
  {
    SharedPBool invert = this.Invert;
    if (invert == null)
      return;
    ((IReference) invert).Release();
  }

  public override bool OnCondition()
  {
    bool flag = true;
    IReadOnlyList<CharacterUnit> allUnit = Singleton<CharacterManager>.GetInstance().GetAllUnit();
    if (allUnit == null)
      return false;
    for (int index = 0; index < ((IReadOnlyCollection<CharacterUnit>) allUnit).Count; ++index)
    {
      CharacterUnit characterUnit = allUnit[index];
      if ((double) characterUnit.GetAttrValue(AttributeType.CurEnergy, AttributeStateType.Final, false) < (double) characterUnit.GetAttrValue(AttributeType.MaxEnergy, AttributeStateType.Final, false))
      {
        flag = false;
        break;
      }
    }
    if (this.Invert != null && this.Invert.Value)
      flag = !flag;
    return flag;
  }

  public override IConditionComponent Copy()
  {
    CondTeamEnergyEnough teamEnergyEnough = ReferencePool.Acquire<CondTeamEnergyEnough>();
    teamEnergyEnough.Invert = this.Invert?.Copy();
    return (IConditionComponent) teamEnergyEnough;
  }
}
