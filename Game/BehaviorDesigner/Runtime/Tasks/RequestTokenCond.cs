// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.RequestTokenCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPSData;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("请求Token")]
[TaskCategory("RORCustom/Token")]
public class RequestTokenCond : Conditional
{
  [Tooltip("token 类型")]
  public TokenType tokenType;
  [Tooltip("请求数量")]
  public int tokenNum;
  private EnemyUnit m_enemy;

  public override void OnStart()
  {
    this.m_enemy = this.gameObject.GetComponent<EnemyObject>()?.beUnit;
  }

  public override TaskStatus OnUpdate()
  {
    if (this.m_enemy == null || this.m_enemy.Invalid() || !Singleton<NormalTokenManager>.instance.GetToken((int) this.tokenType, this.tokenNum))
      return TaskStatus.Failure;
    Singleton<NormalTokenManager>.instance.AddTokenToEmy(this.m_enemy, (int) this.tokenType, this.tokenNum);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_enemy = (EnemyUnit) null;
  }
}
