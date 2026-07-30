// Decompiled with JetBrains decompiler
// Type: ManualElevatorComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using UnityEngine;

#nullable disable
public class ManualElevatorComponent : InteractionComponentBase
{
  [SerializeField]
  private ManualElevatorComponent.ManualElevatorData data;

  public override void Init(BeUnit beUnit)
  {
    if (beUnit == null)
      return;
    if (LinqExtensions.IsNullOrEmpty<ManualElevatorComponent.PointData>((IList<ManualElevatorComponent.PointData>) this.data.pointData))
      LogManager.LogError($"@策划 {beUnit.ExcelID}手动电梯组件：点数量为0");
    else if (this.data.startPointIndex > this.data.pointData.Length)
      LogManager.LogError($"@策划 {beUnit.ExcelID}手动电梯组件：起点编号{this.data.startPointIndex}超出点位信息数量{this.data.pointData.Length}");
    else if (this.data.eventID >= Utility.QuestEntityUniversalEventArray.Length || this.data.eventID <= 0)
      LogManager.LogError($"@策划 {beUnit.ExcelID} 轨道移动组件：未实现事件 QuestEntityUniversalEvent{this.data.eventID}");
    else if (this.data.dispatchEventID >= Utility.QuestEntityUniversalEventArray.Length || this.data.dispatchEventID <= 0)
      LogManager.LogError($"@策划 {beUnit.ExcelID} 手动电梯组件：未实现事件 QuestEntityUniversalEvent{this.data.dispatchEventID}");
    else if (this.data.eventID == this.data.dispatchEventID)
      LogManager.LogError($"@策划 {beUnit.ExcelID} 手动电梯组件：监听事件与派发事件重复,会造成死循环,请检查");
    else
      Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit>((object) beUnit, "OnLinkEntityCreate", new Action<BeUnit>(this.Wait));
  }

  public override void UnInit(BeUnit beUnit)
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit>((object) beUnit, "OnLinkEntityCreate", new Action<BeUnit>(this.Wait));
    GameEventManager.RemoveGameEvent<GameEventManualElevator>((BaseUnit) beUnit);
  }

  private void Wait(BeUnit beUnit)
  {
    GameEventManager.AddGameEvent<GameEventManualElevator>((BaseUnit) beUnit);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<ManualElevatorComponent.ManualElevatorData>((object) beUnit, "GameEventManualElevator", this.data);
  }

  [Serializable]
  public struct PointData
  {
    public string path;
    public float speedMulti;
  }

  [Serializable]
  public struct ManualElevatorData
  {
    public float speed;
    public int startPointIndex;
    public ManualElevatorComponent.PointData[] pointData;
    public Ease ease;
    public int eventID;
    public int dispatchEventID;
  }
}
