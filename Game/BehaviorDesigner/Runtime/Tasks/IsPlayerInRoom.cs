// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.IsPlayerInRoom
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("检测玩家是否在房间内")]
[TaskCategory("RORCustom/Indicator")]
public class IsPlayerInRoom : Conditional
{
  [Tooltip("返回不在房间的结果")]
  public SharedBool returnNotInRoom;
  private EnemyObject m_EnemyObj;

  public override void OnStart() => this.m_EnemyObj = this.gameObject.GetComponent<EnemyObject>();

  public override TaskStatus OnUpdate() => TaskStatus.Success;

  public override void OnReset()
  {
    base.OnReset();
    this.m_EnemyObj = (EnemyObject) null;
  }
}
