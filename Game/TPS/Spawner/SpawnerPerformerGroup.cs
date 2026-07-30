// Decompiled with JetBrains decompiler
// Type: TPS.Spawner.SpawnerPerformerGroup
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MEC;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Map;
using UniRx.Async;
using UnityEngine;

#nullable disable
namespace TPS.Spawner;

public class SpawnerPerformerGroup : MonoBehaviour
{
  private SpawnerPerformer[] allPerformers;
  private Dictionary<string, BeObject> loadEntityDict;
  private HashSet<int> crossRoomUnits;
  private RoomBase spawnerRoom;
  private static float MaxWaitTime = 5f;
  private bool hadLoaded;

  public void Init(RoomBase curRoom)
  {
    this.spawnerRoom = curRoom;
    this.hadLoaded = false;
    this.allPerformers = this.transform.GetComponentsInChildren<SpawnerPerformer>();
  }

  public async UniTask LoadEntity(Action callBack)
  {
    SpawnerPerformerGroup spawnerPerformerGroup = this;
    if (spawnerPerformerGroup.hadLoaded)
      return;
    spawnerPerformerGroup.hadLoaded = true;
    if (!LinqExtensions.IsNullOrEmpty<SpawnerPerformer>((IList<SpawnerPerformer>) spawnerPerformerGroup.allPerformers))
    {
      bool timingEnd = false;
      Timing.CallDelayed(SpawnerPerformerGroup.MaxWaitTime, (Action) (() => timingEnd = true));
      for (int index = 0; index < spawnerPerformerGroup.allPerformers.Length; ++index)
        spawnerPerformerGroup.allPerformers[index]?.LoadEntity(new Action<string, BeObject, bool>(spawnerPerformerGroup.LoadEntityEndFun));
      await UniTask.WaitUntil((Func<bool>) (() =>
      {
        int? count = this.loadEntityDict?.Count;
        int length = this.allPerformers.Length;
        return (count ?? default) >= length & count.HasValue | timingEnd;
      }), cancellationToken: GameGlobalManager.Token.Token);
      Action action = callBack;
      if (action != null)
        action();
    }
    int num = await UniTask.DelayFrame(0, cancellationToken: GameGlobalManager.Token.Token);
  }

  private void LoadEntityEndFun(string uid, BeObject beObject, bool crossRoom)
  {
    if (this.loadEntityDict == null)
      this.loadEntityDict = new Dictionary<string, BeObject>(this.allPerformers.Length);
    this.loadEntityDict[uid] = beObject;
    if (!crossRoom)
      return;
    if (this.crossRoomUnits == null)
      this.crossRoomUnits = new HashSet<int>();
    this.crossRoomUnits.Add(beObject.beUnit.UID);
  }

  public bool UnitIsCrossRoom(BeUnit beUnit)
  {
    if (beUnit == null || beUnit.Invalid())
      return false;
    HashSet<int> crossRoomUnits = this.crossRoomUnits;
    // ISSUE: explicit non-virtual call
    return crossRoomUnits != null && (crossRoomUnits.Contains(beUnit.UID));
  }

  public BeObject GetObjectById(string uid)
  {
    if (this.loadEntityDict == null)
      return (BeObject) null;
    BeObject objectById;
    if (this.loadEntityDict.TryGetValue(uid, out objectById))
      return objectById;
    LogManager.SpawnerLogError("[SpawnerPerformerGroup] =>dont find object by id=" + uid);
    return (BeObject) null;
  }

  public void ShowObjectByID(string uid, bool activeAI = false)
  {
    BeObject beObject;
    if (this.loadEntityDict == null || !this.loadEntityDict.TryGetValue(uid, out beObject) || (UnityEngine.Object) beObject == (UnityEngine.Object) null)
      return;
    beObject.Visible = true;
    beObject.beUnit.RemoveState(StateFlag.HideHpBar);
    if (!activeAI || !(beObject is BeAIObject beAiObject))
      return;
    beAiObject.ExitAppearState();
  }

  public void Dispose()
  {
    LinqExtensions.ForEach<SpawnerPerformer>((IEnumerable<SpawnerPerformer>) this.allPerformers, (Action<SpawnerPerformer>) (x => x.Dispose()));
    this.crossRoomUnits?.Clear();
    this.allPerformers = (SpawnerPerformer[]) null;
    this.loadEntityDict?.Clear();
    this.spawnerRoom = (RoomBase) null;
  }
}
