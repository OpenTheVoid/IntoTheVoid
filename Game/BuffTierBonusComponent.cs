// Decompiled with JetBrains decompiler
// Type: BuffTierBonusComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using TPS.RunTime.Battle;
using TPS.RunTime.Quest;

#nullable disable
public class BuffTierBonusComponent : EntityComponentBase
{
  public SharedPInt buffID;
  public BuffTierBonusComponent.Tier[] tiers;
  private int lastBonusForValue = -1;

  public override void EditorInit()
  {
    this.tiers = new BuffTierBonusComponent.Tier[1];
    this.tiers[0] = new BuffTierBonusComponent.Tier();
    this.tiers[0].EditorInit();
    base.EditorInit();
  }

  public override void OnAwake(int uid)
  {
    BuffTierBonusComponent.Tier[] tiers = this.tiers;
    if (tiers != null)
      tiers.SafeSetReferenceID(uid);
    this.buffID?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    BuffTierBonusComponent tierBonusComponent = ReferencePool.Acquire<BuffTierBonusComponent>();
    BuffTierBonusComponent.Tier[] tiers = this.tiers;
    tierBonusComponent.tiers = tiers != null ? tiers.Copy() : (BuffTierBonusComponent.Tier[]) null;
    tierBonusComponent.buffID = this.buffID?.Copy();
    return (IComponent) tierBonusComponent;
  }

  public override void Clear()
  {
    BuffTierBonusComponent.Tier[] tiers = this.tiers;
    if (tiers != null)
      tiers.Release();
    SharedPInt buffId = this.buffID;
    if (buffId == null)
      return;
    ((IReference) buffId).Release();
  }

  public override bool OnEnter()
  {
    this.Register();
    return true;
  }

  private void Register()
  {
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>("QuestBuffLayerChange", (BuffLayerChange));
  }

  private void UnRegister()
  {
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>("QuestBuffLayerChange", (BuffLayerChange));
  }

  private void BuffLayerChange(int val1, int val2, int val3, int val4, int val5)
  {
    if (val1 != this.buffID.Value)
      return;
    int bonusForValue = this.GetBonusForValue((float) val2);
    if (this.lastBonusForValue == bonusForValue)
      return;
    this.lastBonusForValue = bonusForValue;
    FightDataManager.buffTierBonusData.SetData(val1, this.lastBonusForValue);
    QuestEvent.QuestBuffTierChange(val1);
  }

  private int GetBonusForValue(float value)
  {
    if (this.tiers == null || this.tiers.Length == 0 || (double) value <= 0.0)
      return 0;
    for (int index = 0; index < this.tiers.Length - 1; ++index)
    {
      if ((double) value <= (double) this.tiers[index].upperBound.Value)
        return this.tiers[index].bonus.Value;
    }
    BuffTierBonusComponent.Tier[] tiers = this.tiers;
    return tiers[tiers.Length - 1].bonus.Value;
  }

  public override bool OnExit()
  {
    this.lastBonusForValue = -1;
    this.UnRegister();
    return true;
  }

  [Serializable]
  public class Tier : IReference, IDynamicEditorInit
  {
    public SharedPFloat upperBound;
    public SharedPInt bonus;

    public void EditorInit()
    {
      this.upperBound = SharedPFloat.Acquire();
      this.bonus = SharedPInt.Acquire();
    }

    public void OnAwake(int uid)
    {
      this.upperBound?.SafeSetReferenceID(uid);
      this.bonus?.SafeSetReferenceID(uid);
    }

    public BuffTierBonusComponent.Tier Copy()
    {
      BuffTierBonusComponent.Tier tier = ReferencePool.Acquire<BuffTierBonusComponent.Tier>();
      tier.upperBound = this.upperBound?.Copy();
      tier.bonus = this.bonus?.Copy();
      return tier;
    }

    public void Clear()
    {
      SharedPFloat upperBound = this.upperBound;
      if (upperBound != null)
        ((IReference) upperBound).Release();
      SharedPInt bonus = this.bonus;
      if (bonus == null)
        return;
      ((IReference) bonus).Release();
    }
  }
}
