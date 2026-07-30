// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.EnemyShowWarningTips
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskCategory("RORCustom/Enemy")]
[TaskDescription("怪物攻击前提前预警事件")]
public class EnemyShowWarningTips : Action
{
  private EnemyObject m_EnemyObj;

  public override void OnStart() => this.m_EnemyObj = this.gameObject.GetComponent<EnemyObject>();

  public override TaskStatus OnUpdate() => TaskStatus.Success;

  public override void OnReset()
  {
    base.OnReset();
    this.m_EnemyObj = (EnemyObject) null;
  }
}
