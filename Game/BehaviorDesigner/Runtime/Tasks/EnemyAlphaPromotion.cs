// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.EnemyAlphaPromotion
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskCategory("RORCustom/Enemy")]
[TaskDescription("聚怪首领晋升组件")]
public class EnemyAlphaPromotion : Action
{
  [Tooltip("首领查找半径(最大)")]
  public SharedFloat maxRadius = (SharedFloat) 50f;
  private EnemyObject owner;

  public override void OnStart() => this.owner = this.gameObject.GetComponent<EnemyObject>();

  public override TaskStatus OnUpdate()
  {
    if (!this.EnemyAlphaSeek(this.owner, this.maxRadius.Value))
      this.owner.beUnit.AddFlag(AIFlag.Alpha);
    return TaskStatus.Success;
  }

  public bool EnemyAlphaSeek(EnemyObject owner, float maxRadius)
  {
    IReadOnlyList<EnemyUnit> allUnit = Singleton<EnemyManager>.GetInstance().GetAllUnit();
    if (((IReadOnlyCollection<EnemyUnit>) allUnit).Count == 0)
      return false;
    int id = owner.beUnit.EnemySht.ID;
    Vector3 position = owner.transform.position;
    foreach (EnemyUnit beEnemy in (IEnumerable<EnemyUnit>) allUnit)
    {
      if (!EnemyManager.AssertEnemy(beEnemy) && beEnemy.EnemySht.ID == id && (double) Vector3.Distance(beEnemy.beObject.GetNormalPointPos() + Vector3.up, position) <= (double) maxRadius && beEnemy.HasFlag(AIFlag.Alpha))
        return true;
    }
    return false;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.owner = (EnemyObject) null;
  }
}
