// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Battle.EntityDamageEventCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;

#nullable disable
namespace TPS.RunTime.Battle;

public class EntityDamageEventCond : ConditionBase
{
  public EntityTriggerType EventType;
  public DamageEventCond.IDamageEventCond Cond;
  public SharedPBool IsReverse;

  public override void EditorInit()
  {
    this.EventType = EntityTriggerType.None;
    this.IsReverse = SharedPBool.Acquire();
  }

  public override void OnAwake(int uid)
  {
    this.Cond?.SafeSetReferenceID(uid);
    this.IsReverse?.SafeSetReferenceID(uid);
  }

  public override IConditionComponent Copy()
  {
    EntityDamageEventCond entityDamageEventCond = ReferencePool.Acquire<EntityDamageEventCond>();
    entityDamageEventCond.Cond = this.Cond?.Copy();
    entityDamageEventCond.EventType = this.EventType;
    entityDamageEventCond.IsReverse = this.IsReverse?.Copy();
    return (IConditionComponent) entityDamageEventCond;
  }

  public override void Clear()
  {
    SharedPBool isReverse = this.IsReverse;
    if (isReverse == null)
      return;
    ((IReference) isReverse).Release();
  }

  public override bool OnCondition()
  {
    if (!(this.beUnit is EntityUnit beUnit))
    {
      LogManager.LogError($"{this.beUnit.ExcelID}:DamageInfo有关的条件判定(Entity限定) 只能用在Entity里");
      return false;
    }
    EventParams.DamageInfoCache damageInfoCache;
    if (!beUnit.TryGetEventArg<EventParams.DamageInfoCache>(this.EventType, out damageInfoCache))
    {
      LogManager.LogError($"{this.beUnit.ExcelID}:DamageInfo有关的条件判定(Entity限定) 触发 {this.EventType} 时并没有 DamageInfo 数据保存");
      return false;
    }
    DamageProcessInfo damageProcessInfo = damageInfoCache.DamageProcessInfo;
    if (damageProcessInfo == null)
    {
      LogManager.LogError($"{this.beUnit.ExcelID}:DamageInfo有关的条件判定(Entity限定) 触发 {this.EventType} 时拿到的 DamageInfo 为空");
      return false;
    }
    DamageEventCond.IDamageEventCond cond = this.Cond;
    bool flag = cond != null && cond.Invoke(damageProcessInfo);
    SharedPBool isReverse = this.IsReverse;
    return (isReverse != null ? (isReverse.GetValue() ? 1 : 0) : 0) == 0 ? flag : !flag;
  }
}
