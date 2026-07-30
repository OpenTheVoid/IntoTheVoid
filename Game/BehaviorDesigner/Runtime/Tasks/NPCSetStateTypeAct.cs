// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.NPCSetStateTypeAct
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPS.RunTime.Map;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("设置当前NPC的状态类型")]
[TaskCategory("RORCustom/NPC/NPCSetStateTypeAct")]
public class NPCSetStateTypeAct : Action
{
  [Header("要监听的事件类型")]
  public NPCStateType npcStateType;
  private InteractiveUnit aiUnit;

  public override void OnStart()
  {
    this.aiUnit = this.gameObject.GetComponent<InteractiveObject>()?.beUnit;
  }

  public override TaskStatus OnUpdate()
  {
    if (this.aiUnit == null || this.aiUnit.Invalid())
      return TaskStatus.Failure;
    Singleton<MapManager>.instance.currentNpcData?.SetNpcState(this.aiUnit.LevelID, this.npcStateType);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.aiUnit = (InteractiveUnit) null;
  }
}
