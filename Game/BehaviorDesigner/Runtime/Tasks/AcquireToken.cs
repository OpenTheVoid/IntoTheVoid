// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.AcquireToken
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskCategory("Token")]
public class AcquireToken : Action
{
  [Tooltip("token 类型")]
  public SharedTokenType tokenType;
  [Tooltip("请求数量,<=0 直接返回Success")]
  public SharedInt tokenNum;
  private EnemyUnit m_enemy;

  public override void OnStart()
  {
    this.m_enemy = this.gameObject.GetComponent<EnemyObject>()?.beUnit;
  }

  public override TaskStatus OnUpdate()
  {
    if (this.m_enemy == null || this.m_enemy.Invalid())
      return TaskStatus.Failure;
    if (this.tokenNum.Value <= 0)
      return TaskStatus.Success;
    if (!Singleton<NormalTokenManager>.instance.GetToken((int) this.tokenType.Value, this.tokenNum.Value))
      return TaskStatus.Failure;
    Singleton<NormalTokenManager>.instance.AddTokenToEmy(this.m_enemy, (int) this.tokenType.Value, this.tokenNum.Value);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_enemy = (EnemyUnit) null;
  }
}
