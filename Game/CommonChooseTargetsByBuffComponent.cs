// Decompiled with JetBrains decompiler
// Type: CommonChooseTargetsByBuffComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPS.RunTime.Battle;

#nullable disable
public class CommonChooseTargetsByBuffComponent : CommonComponentBase
{
  public SharedPInt m_BuffID;
  public NumCompareOperator m_BuffStackCompare;
  public SharedPInt m_BuffStack;
  public SharedPBeUnitList R_Targets;

  public override void OnAwake(int uid)
  {
    this.m_BuffID?.SafeSetReferenceID(uid);
    this.m_BuffStack?.SafeSetReferenceID(uid);
    this.R_Targets?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonChooseTargetsByBuffComponent targetsByBuffComponent = ReferencePool.Acquire<CommonChooseTargetsByBuffComponent>();
    targetsByBuffComponent.m_BuffID = this.m_BuffID?.Copy();
    targetsByBuffComponent.m_BuffStackCompare = this.m_BuffStackCompare;
    targetsByBuffComponent.m_BuffStack = this.m_BuffStack?.Copy();
    targetsByBuffComponent.R_Targets = this.R_Targets?.Copy();
    return (IComponent) targetsByBuffComponent;
  }

  public override void Clear()
  {
    SharedPInt buffId = this.m_BuffID;
    if (buffId != null)
      ((IReference) buffId).Release();
    SharedPInt buffStack = this.m_BuffStack;
    if (buffStack != null)
      ((IReference) buffStack).Release();
    SharedPBeUnitList rTargets = this.R_Targets;
    if (rTargets == null)
      return;
    ((IReference) rTargets).Release();
  }

  public override bool OnEnter()
  {
    this.R_Targets?.SetValue((List<BeUnit>) null);
    List<BeUnit> targetByBuff = Singleton<BuffManager>.instance.GetTargetByBuff<BeUnit>(this.m_BuffID.Value);
    this.R_Targets?.SetValue(targetByBuff != null ? targetByBuff.Where<BeUnit>((Func<BeUnit, bool>) (unit =>
    {
      BuffUnit buff = Singleton<BuffManager>.instance.GetBuff((IBuffTarget) unit, this.m_BuffID.Value);
      if (buff == null)
        return false;
      switch (this.m_BuffStackCompare)
      {
        case NumCompareOperator.大于等于:
          return buff.buffLayer >= this.m_BuffStack.Value;
        case NumCompareOperator.小于等于:
          return buff.buffLayer <= this.m_BuffStack.Value;
        case NumCompareOperator.等于:
          return buff.buffLayer == this.m_BuffStack.Value;
        case NumCompareOperator.小于:
          return buff.buffLayer < this.m_BuffStack.Value;
        case NumCompareOperator.大于:
          return buff.buffLayer > this.m_BuffStack.Value;
        default:
          return false;
      }
    })).ToList<BeUnit>() : (List<BeUnit>) null);
    return base.OnEnter();
  }
}
