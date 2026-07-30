// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.NPCStateCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPS.RunTime.Map;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("Npc状态条件组件")]
[TaskCategory("RORCustom/NPC/NPCStateCond")]
public class NPCStateCond : Conditional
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
    INpcData currentNpcData = Singleton<MapManager>.instance.currentNpcData;
    return (currentNpcData != null ? (!currentNpcData.HasNpcState(this.aiUnit.LevelID, this.npcStateType) ? 1 : 0) : 0) != 0 ? TaskStatus.Failure : TaskStatus.Success;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.aiUnit = (InteractiveUnit) null;
  }
}
