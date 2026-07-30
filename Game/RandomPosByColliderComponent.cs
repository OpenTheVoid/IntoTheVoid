// Decompiled with JetBrains decompiler
// Type: RandomPosByColliderComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using UnityEngine;

#nullable disable
public class RandomPosByColliderComponent : InteractionComponentBase
{
  [SerializeField]
  private RandomPosByColliderComponent.RandomPosData data;

  public override void Init(BeUnit beUnit)
  {
    if (beUnit == null)
      return;
    if (this.data.eventID >= Utility.QuestEntityUniversalEventArray.Length || this.data.eventID <= 0)
      LogManager.LogError($"@策划 {beUnit.ExcelID} 根据Collider随机位置组件：未实现事件 QuestEntityUniversalEvent{this.data.eventID}");
    else
      Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit>((object) beUnit, "OnLinkEntityCreate", new Action<BeUnit>(this.Wait));
  }

  public override void UnInit(BeUnit beUnit)
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit>((object) beUnit, "OnLinkEntityCreate", new Action<BeUnit>(this.Wait));
    GameEventManager.RemoveGameEvent<GameEventRandomPosByCollider>((BaseUnit) beUnit);
  }

  private void Wait(BeUnit beUnit)
  {
    GameEventManager.AddGameEvent<GameEventRandomPosByCollider>((BaseUnit) beUnit);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<RandomPosByColliderComponent.RandomPosData>((object) beUnit, "GameEventRandomPosByCollider", this.data);
  }

  [Serializable]
  public struct TargetData
  {
    public DispatchEventComponent.GameObjectType FindType;
    public string name;
  }

  [Serializable]
  public struct RandomPosData
  {
    public int eventID;
    public float interval;
    public RandomPosByColliderComponent.TargetData[] targetsData;
  }
}
