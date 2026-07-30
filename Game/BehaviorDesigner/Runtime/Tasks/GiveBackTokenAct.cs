// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.GiveBackTokenAct
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("归还Token")]
[TaskCategory("RORCustom/Token")]
[Obsolete("已失效")]
public class GiveBackTokenAct : Action
{
  [Tooltip("token 类型")]
  public TPSData.TokenType tokenType;
  [Tooltip("归还数量,-1为全部归还")]
  public int num;
  private EnemyUnit m_enemy;

  public override void OnStart()
  {
    this.m_enemy = this.gameObject.GetComponent<EnemyObject>()?.beUnit;
  }

  public override TaskStatus OnUpdate() => TaskStatus.Success;

  public override void OnReset()
  {
    base.OnReset();
    this.m_enemy = (EnemyUnit) null;
  }
}
