// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ConditionsChecker
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using GameFramework.Pool;

#nullable disable
namespace TPS.RunTime;

public class ConditionsChecker : IPoolable
{
  private ConditionBase[] cond;
  private int index;

  public void OnSpawn() => this.index = 0;

  public void OnDespawn() => this.Clear();

  public void OnDestroy() => this.cond = (ConditionBase[]) null;

  public bool IsInPool { get; set; }

  public static ConditionsChecker Acquire() => DataHelper.GetConditionsChecker();

  public void OnAwake(int uid, BaseUnit beUnit)
  {
    for (int index = 0; index < this.cond.Length; ++index)
    {
      if (this.cond[index] != null && !this.cond[index].IsStateless)
        this.cond[index].OnAwake(uid, beUnit);
    }
  }

  public void Release() => DataHelper.ReleaseConditionsChecker(this);

  public ConditionsChecker Copy()
  {
    ConditionsChecker conditionsChecker = ConditionsChecker.Acquire();
    conditionsChecker.cond = GameFramework.Pool.ArrayPool<ConditionBase>.Shared.Rent(this.cond.Length);
    for (int index = 0; index < this.cond.Length; ++index)
    {
      ConditionBase conditionBase = this.cond[index];
      conditionsChecker.cond[index] = conditionBase != null ? (!conditionBase.IsStateless ? (ConditionBase) conditionBase.Copy() : conditionBase) : (ConditionBase) null;
    }
    conditionsChecker.index = this.index;
    return conditionsChecker;
  }

  public void Init(int count)
  {
    this.cond = GameFramework.Pool.ArrayPool<ConditionBase>.Shared.Rent(count);
    this.index = 0;
  }

  public void Add(ConditionBase func)
  {
    this.cond[this.index] = func;
    ++this.index;
  }

  public bool Invoke(BaseUnit baseUnit)
  {
    foreach (ConditionBase conditionBase in this.cond)
    {
      bool flag = false;
      bool? nullable = conditionBase?.OnCondition(baseUnit);
      if (flag == (nullable ?? default) & nullable.HasValue)
        return false;
    }
    return true;
  }

  public void Clear()
  {
    if (this.cond == null)
      return;
    foreach (ConditionBase reference in this.cond)
    {
      if (reference != null && !reference.IsStateless)
        ((IReference) reference).Release();
    }
    GameFramework.Pool.ArrayPool<ConditionBase>.Shared.Return(this.cond, true);
    this.cond = (ConditionBase[]) null;
  }
}
