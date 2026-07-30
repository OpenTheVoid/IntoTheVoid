// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.IsFly
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("检测怪物是否为飞行怪物")]
[TaskCategory("RORCustom/Indicator")]
public class IsFly : Conditional
{
  [Tooltip("返回反向结果")]
  public bool isNotFly;
  private EnemyObject m_EnemyObj;

  public override void OnStart() => this.m_EnemyObj = this.gameObject.GetComponent<EnemyObject>();

  public override TaskStatus OnUpdate()
  {
    bool flag = this.m_EnemyObj.beUnit.isFly;
    if (this.isNotFly)
      flag = !flag;
    return !flag ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_EnemyObj = (EnemyObject) null;
  }
}
