// Decompiled with JetBrains decompiler
// Type: CommonRemoveBuffByBuffFlagComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime;
using TPSData;

#nullable disable
public class CommonRemoveBuffByBuffFlagComponent : CommonComponentBase
{
  public SharedPBeUnit m_BuffTarget;
  public SharedPBeUnitList m_BuffTargetList;
  public BuffFlag m_BuffFlag;
  public SharedPFloat m_Layer;

  public override void OnAwake(int uid)
  {
    this.m_BuffTarget?.SafeSetReferenceID(uid);
    this.m_BuffTargetList?.SafeSetReferenceID(uid);
    this.m_Layer?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonRemoveBuffByBuffFlagComponent buffFlagComponent = ReferencePool.Acquire<CommonRemoveBuffByBuffFlagComponent>();
    buffFlagComponent.m_BuffTarget = this.m_BuffTarget?.Copy();
    buffFlagComponent.m_BuffTargetList = this.m_BuffTargetList?.Copy();
    buffFlagComponent.m_BuffFlag = this.m_BuffFlag;
    buffFlagComponent.m_Layer = this.m_Layer?.Copy();
    return (IComponent) buffFlagComponent;
  }

  public override void Clear()
  {
    SharedPBeUnit buffTarget = this.m_BuffTarget;
    if (buffTarget != null)
      ((IReference) buffTarget).Release();
    SharedPBeUnitList buffTargetList = this.m_BuffTargetList;
    if (buffTargetList != null)
      ((IReference) buffTargetList).Release();
    SharedPFloat layer = this.m_Layer;
    if (layer == null)
      return;
    ((IReference) layer).Release();
  }

  public override bool OnEnter()
  {
    SharedPFloat layer = this.m_Layer;
    int buffLayer = layer != null ? (int) layer.Value : -1;
    foreach (BeUnit buffTarget in this.GetBuffTargets())
    {
      if (buffTarget != null)
      {
        Dictionary<int, BuffUnit> buffs = Singleton<BuffManager>.instance.GetBuffs((IBuffTarget) buffTarget);
        if (buffs != null && buffs.Count > 0)
        {
          for (int index = buffs.Count - 1; index >= 0; --index)
          {
            KeyValuePair<int, BuffUnit> keyValuePair = buffs.ElementAt<KeyValuePair<int, BuffUnit>>(index);
            if (!((keyValuePair.Value.BuffFlag & (InfinityFlags<BuffFlag>) this.m_BuffFlag) == 0))
              Singleton<BuffManager>.instance.BuffBeRemoved((IBuffTarget) buffTarget, keyValuePair.Key, buffLayer);
          }
        }
      }
    }
    return true;
  }

  public override bool OnExit() => true;

  private IEnumerable<BeUnit> GetBuffTargets()
  {
    if (this.m_BuffTarget?.Value != null)
      yield return this.m_BuffTarget.Value;
    if (this.m_BuffTargetList?.Value != null)
    {
      foreach (BeUnit buffTarget in this.m_BuffTargetList.Value)
        yield return buffTarget;
    }
  }
}
