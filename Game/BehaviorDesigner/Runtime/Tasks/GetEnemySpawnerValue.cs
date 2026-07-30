// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.GetEnemySpawnerValue
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskCategory("Data")]
[TaskDescription("怪物出生时获取相关参数组件")]
public class GetEnemySpawnerValue : Action
{
  [Tooltip("出生位置")]
  public SharedVector3 spawnerPosition;
  [Tooltip("出生旋转")]
  public SharedVector3 spawnerRot;
  [Tooltip("主行为树ID")]
  public SharedInt mainBehaviorTreeID;
  [Tooltip("无token行为树ID")]
  public SharedInt noTokenBehaviorTreeID;
  [Tooltip("对空行为树ID")]
  public SharedInt aimFlyBehaviorTreeID;
  private BeUnit m_BeUnit;

  public override void OnStart()
  {
    this.m_BeUnit = this.gameObject.GetComponent<BeObject>()?.beUnit;
  }

  public override TaskStatus OnUpdate()
  {
    this.spawnerPosition = (SharedVector3) this.gameObject.gameObject.transform.position;
    this.spawnerRot = (SharedVector3) this.gameObject.gameObject.transform.eulerAngles;
    if (this.m_BeUnit is EnemyUnit beUnit)
    {
      if (beUnit.EnemyLevelSht.BehaviorID == 0)
      {
        Debug.LogError((object) (beUnit.beObject.gameObject?.ToString() + "行为树配置错误"));
        this.mainBehaviorTreeID = (SharedInt) 61290005;
      }
      else
        this.mainBehaviorTreeID = (SharedInt) beUnit.EnemyLevelSht.BehaviorID;
      this.noTokenBehaviorTreeID = (SharedInt) beUnit.BehaviorConfigSht.NoTokenBehavior;
      this.aimFlyBehaviorTreeID = (SharedInt) beUnit.BehaviorConfigSht.AimFlyBehavior;
    }
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.m_BeUnit = (BeUnit) null;
  }
}
