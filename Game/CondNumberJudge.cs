// Decompiled with JetBrains decompiler
// Type: CondNumberJudge
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Guirao.UltimateTextDamage;
using TPS.RunTime;
using TPSData;

#nullable disable
public class CondNumberJudge : ConditionBase
{
  public INumberInterFace data;
  public AlterType type;
  public SharedPInt interCount;

  public override void OnAwake(int uid)
  {
    base.OnAwake(uid);
    this.interCount?.SafeSetReferenceID(uid);
    this.data?.SafeSetReferenceID(uid);
  }

  public override IConditionComponent Copy()
  {
    CondNumberJudge condNumberJudge = ReferencePool.Acquire<CondNumberJudge>();
    condNumberJudge.data = this.data?.Copy();
    condNumberJudge.type = this.type;
    condNumberJudge.interCount = this.interCount?.Copy();
    return (IConditionComponent) condNumberJudge;
  }

  public override void Clear()
  {
    SharedPInt interCount = this.interCount;
    if (interCount != null)
      ((IReference) interCount).Release();
    this.data?.Clear();
  }

  public override bool OnCondition() => this.OnceCost((OnceData) this.data);

  private bool OnceCost(OnceData data)
  {
    if (data.cost == null)
      return false;
    if (this.Cost(data.eType, data.cost.Value))
      return true;
    SharedPInt interCount = this.interCount;
    if ((interCount != null ? (interCount.Value >= 0 ? 1 : 0) : 0) != 0)
    {
      if ((int) this.entity.beUnit.GetAttrValue(EntityAttr.AttrType.InteractCount) == this.interCount.Value)
        UltimateTextDamageManager.Add($"{data.eType} < {data.cost.Value}", this.entity.transform.position);
      return false;
    }
    UltimateTextDamageManager.Add($"{data.eType} < {data.cost.Value}", this.entity.transform.position);
    return false;
  }

  private bool Cost(SkillCost etype, int cost)
  {
    CharacterUnit beUnit = Singleton<GameGlobalManager>.GetInstance().Character.beUnit;
    bool flag = false;
    switch (etype)
    {
      case SkillCost.Hp:
        flag = (double) beUnit.GetAttrValue(AttributeType.CurHp, AttributeStateType.Final, false) >= (double) cost;
        break;
      case SkillCost.Gold:
        flag = (double) Singleton<TeamManager>.instance.TeamUnit.GetAttrValue(AttributeType.Gold, AttributeStateType.Final, false) >= (double) cost;
        break;
    }
    return flag;
  }
}
