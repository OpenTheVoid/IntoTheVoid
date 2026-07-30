// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.CheckTokenStatuCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("检测怪物是否拥有配置的token数量")]
[TaskCategory("RORCustom/Token")]
[Obsolete("已失效")]
public class CheckTokenStatuCond : Conditional
{
  [Tooltip("token 类型")]
  public TPSData.TokenType tokenType;
  [Tooltip("比较方式")]
  public CompareNumType compareType;
  [Tooltip("目标数量")]
  public int tokenNum;
  [Tooltip("当前怪物拥有的token数量")]
  public int curentTokenNum;
  private EnemyUnit m_enemy;

  public override void OnStart()
  {
    this.m_enemy = this.gameObject.GetComponent<EnemyObject>()?.beUnit;
  }

  public override TaskStatus OnUpdate() => TaskStatus.Failure;

  public override void OnReset()
  {
    base.OnReset();
    this.curentTokenNum = 0;
    this.m_enemy = (EnemyUnit) null;
  }
}
