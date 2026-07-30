// Decompiled with JetBrains decompiler
// Type: NumberAlterComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using TPSData;

#nullable disable
public class NumberAlterComponent : EntityComponentBase
{
  public INumberInterFace data;
  public AlterType type;
  private int curCount;

  public override void OnAwake(int uid) => this.data?.SafeSetReferenceID(uid);

  public override IComponent Copy()
  {
    NumberAlterComponent numberAlterComponent = ReferencePool.Acquire<NumberAlterComponent>();
    numberAlterComponent.data = this.data?.Copy();
    numberAlterComponent.type = this.type;
    return (IComponent) numberAlterComponent;
  }

  public override void Clear() => this.data?.Clear();

  public override bool OnEnter()
  {
    this.NumberAlterComponentOnEnter(this);
    return base.OnEnter();
  }

  public override bool OnExit()
  {
    Opsive.Shared.Events.EventHandler.ExecuteEvent<NumberAlterComponent>("NumberAlterComponent_OnExit", this);
    this.curCount = 0;
    return base.OnExit();
  }

  private void NumberAlterComponentOnEnter(NumberAlterComponent com)
  {
    AlterType type = com.type;
    INumberInterFace data = com.data;
    EntityUnit mEntity = com.m_Entity;
    switch (type)
    {
      case AlterType.Once:
        this.OnceCost((OnceData) data);
        break;
      case AlterType.RepeatRegular:
        this.RepeatRegularCost((RepeatRegularData) data);
        break;
      case AlterType.RepeatiRregular:
        this.RepeatiRregularCost((RepeatiRregularData) data);
        break;
    }
  }

  private void OnceCost(OnceData data) => this.Cost(data.eType, data.cost.Value);

  private void RepeatRegularCost(RepeatRegularData data)
  {
    if (this.curCount > data.maxCount.Value)
      return;
    int cost = (int) Math.Floor((double) data.cost.Value * Math.Pow((double) data.frequency.Value, (double) this.curCount));
    ++this.curCount;
    this.Cost(data.eType, cost);
  }

  private void RepeatiRregularCost(RepeatiRregularData data)
  {
    if (this.curCount > data.maxCount.Value)
      return;
    if (data.costArray.Length != data.maxCount.Value)
    {
      LogManager.LogError("配置出错, costArray.length != maxcount");
    }
    else
    {
      int cost = data.costArray[this.curCount].Value;
      ++this.curCount;
      this.Cost(data.eType, cost);
    }
  }

  private void Cost(SkillCost etype, int cost)
  {
    switch (etype)
    {
      case SkillCost.Hp:
        CharacterUnit beUnit = Singleton<GameGlobalManager>.GetInstance().Character.beUnit;
        if ((double) beUnit.GetAttrValue(AttributeType.CurHp, AttributeStateType.Final, false) < (double) cost)
          break;
        beUnit.AddAttrValue(AttributeType.CurHp, (float) -cost);
        break;
      case SkillCost.Gold:
        TeamUnit teamUnit = Singleton<TeamManager>.instance.TeamUnit;
        if ((double) teamUnit.GetAttrValue(AttributeType.Gold, AttributeStateType.Final, false) < (double) cost)
          break;
        teamUnit.AddAttrValue(AttributeType.Gold, (float) -cost);
        break;
    }
  }
}
