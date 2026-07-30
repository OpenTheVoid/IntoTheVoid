// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.GameEventRandomPosByCollider
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public class GameEventRandomPosByCollider : IGameEvent
{
  private InteractiveUnit _interactiveUnit;
  private EntityUnit _linkEntity;
  private RandomPosByColliderComponent.RandomPosData m_Data;
  private Collider _collider;
  private Transform[] _targets;

  public override string GameEventTag => nameof (GameEventRandomPosByCollider);

  public override void Init(BaseUnit baseUnit)
  {
    this.target = baseUnit;
    this._interactiveUnit = baseUnit as InteractiveUnit;
    if ((UnityEngine.Object) this._interactiveUnit?.beObject == (UnityEngine.Object) null)
      return;
    this._linkEntity = this._interactiveUnit.beObject.GetLinkEntity();
    if (this._linkEntity == null)
    {
      LogManager.LogError(this._interactiveUnit.beObject.name + "没有关联实体");
    }
    else
    {
      this._collider = this._interactiveUnit.beObject.GetComponent<Collider>();
      if ((UnityEngine.Object) this._collider == (UnityEngine.Object) null)
        LogManager.UnitLogError((BaseUnit) this._interactiveUnit, "根据Collider随机位置事件：自身找不到Collider");
      else
        Opsive.Shared.Events.EventHandler.RegisterEvent<RandomPosByColliderComponent.RandomPosData>((object) this._interactiveUnit, this.GameEventTag, new Action<RandomPosByColliderComponent.RandomPosData>(this.InitData));
    }
  }

  public override void UnInit()
  {
    if (this._interactiveUnit != null)
      Opsive.Shared.Events.EventHandler.UnregisterEvent<RandomPosByColliderComponent.RandomPosData>((object) this._interactiveUnit, this.GameEventTag, new Action<RandomPosByColliderComponent.RandomPosData>(this.InitData));
    if (this._linkEntity != null)
    {
      // ISSUE: method pointer
      Opsive.Shared.Events.EventHandler.UnregisterEvent<int, int, int, int, int>((object) this._linkEntity, Utility.QuestEntityUniversalEventArray[this.m_Data.eventID], (this.Invoke));
    }
    this._linkEntity = (EntityUnit) null;
    this._interactiveUnit = (InteractiveUnit) null;
    this._targets = (Transform[]) null;
  }

  private void InitData(RandomPosByColliderComponent.RandomPosData data)
  {
    this.m_Data = data;
    if (!this.TryFindTargets(data.targetsData))
      return;
    // ISSUE: method pointer
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, int, int, int, int>((object) this._linkEntity, Utility.QuestEntityUniversalEventArray[data.eventID], (this.Invoke));
  }

  private bool TryFindTargets(
    RandomPosByColliderComponent.TargetData[] targetsData)
  {
    if (LinqExtensions.IsNullOrEmpty<RandomPosByColliderComponent.TargetData>((IList<RandomPosByColliderComponent.TargetData>) targetsData))
      return false;
    this._targets = new Transform[targetsData.Length];
    for (int index = 0; index < targetsData.Length; ++index)
    {
      RandomPosByColliderComponent.TargetData targetData = targetsData[index];
      string name = targetData.name;
      Transform transform1;
      switch (targetData.FindType)
      {
        case DispatchEventComponent.GameObjectType.Find:
          transform1 = ((BeUnit) this.target).beObject.transform.Find(name);
          break;
        case DispatchEventComponent.GameObjectType.ParentFind:
          transform1 = ((BeUnit) this.target).beObject.transform.parent.Find(name);
          break;
        case DispatchEventComponent.GameObjectType.ParentParentFind:
          transform1 = ((BeUnit) this.target).beObject.transform.parent.parent.Find(name);
          break;
        case DispatchEventComponent.GameObjectType.ParentParentParentFind:
          transform1 = ((BeUnit) this.target).beObject.transform.parent.parent.parent.Find(name);
          break;
        default:
          transform1 = (Transform) null;
          break;
      }
      Transform transform2 = transform1;
      if ((UnityEngine.Object) transform2 == (UnityEngine.Object) null)
      {
        LogManager.UnitLogError((BaseUnit) this._interactiveUnit, "根据Collider随机位置事件：找不到物体" + name);
        return false;
      }
      this._targets[index] = transform2;
    }
    return true;
  }

  private void Invoke(int val1, int val2, int val3, int val4, int val5)
  {
    InteractiveObject beObject = this._interactiveUnit?.beObject;
    if ((UnityEngine.Object) beObject == (UnityEngine.Object) null)
      return;
    float interval = this.m_Data.interval;
    int length = this._targets.Length;
    if (this._collider is BoxCollider collider)
    {
      Vector3 halfSize = collider.size / 2f;
      for (int index = 0; index < length; ++index)
      {
        Vector3 vector3_1 = this.NotOverlapRandom(halfSize, index - 1, interval);
        Vector3 vector3_2 = beObject.transform.position + beObject.transform.rotation * (collider.center + vector3_1);
        this._targets[index].position = vector3_2;
      }
    }
    else
      LogManager.LogError($"RandomPointsComponent: 未实现类型 {this._collider.GetType()}");
  }

  private Vector3 NotOverlapRandom(Vector3 halfSize, int loopCount, float interval)
  {
    Vector3 pos = this.RandomPos(halfSize);
    for (int index = 0; index < 100 && this.OverLap(pos, loopCount, interval); ++index)
      pos = this.RandomPos(halfSize);
    return pos;
  }

  private Vector3 RandomPos(Vector3 halfSize)
  {
    double x = (double) UnityEngine.Random.Range(-halfSize.x, halfSize.x);
    float num1 = UnityEngine.Random.Range(-halfSize.y, halfSize.y);
    float num2 = UnityEngine.Random.Range(-halfSize.z, halfSize.z);
    double y = (double) num1;
    double z = (double) num2;
    return new Vector3((float) x, (float) y, (float) z);
  }

  private bool OverLap(Vector3 pos, int loopCount, float interval)
  {
    for (int index = 0; index < loopCount; ++index)
    {
      Vector3 position = this._targets[index].position;
      if ((double) Vector3.Distance(pos, position) <= (double) interval)
        return true;
    }
    return false;
  }
}
