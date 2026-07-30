// Decompiled with JetBrains decompiler
// Type: BehaviorDesigner.Runtime.Tasks.NPCEventCond
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPS.RunTime.Map;
using UnityEngine;

#nullable disable
namespace BehaviorDesigner.Runtime.Tasks;

[TaskDescription("Npc事件判断事件组件")]
[TaskCategory("RORCustom/NPC/NPCEventCond")]
public class NPCEventCond : Conditional
{
  [Header("要监听的事件类型")]
  public NPCEventType npcEventType;
  [Header("监听成功后是否移除npc身上该事件")]
  public SharedBool rmvEventType = (SharedBool) true;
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
    if (currentNpcData != null && !currentNpcData.HasNpcEvent(this.aiUnit.LevelID, this.npcEventType))
      return TaskStatus.Failure;
    if (this.rmvEventType.Value && currentNpcData != null)
      currentNpcData.RmvNpcEvent(this.aiUnit.LevelID, this.npcEventType);
    return TaskStatus.Success;
  }

  public override void OnReset()
  {
    base.OnReset();
    this.aiUnit = (InteractiveUnit) null;
  }
}
