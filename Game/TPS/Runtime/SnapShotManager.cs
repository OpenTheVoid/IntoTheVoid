// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.SnapShotManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System.Collections.Generic;
using System.Diagnostics;
using TPS.RunTime.Battle;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class SnapShotManager : BattleSingletonBase<SnapShotManager>
{
  private Dictionary<int, BeUnitSnapShot> _snapShotDict = new Dictionary<int, BeUnitSnapShot>();
  private Dictionary<int, float> _snapShotUpdateTimeDict = new Dictionary<int, float>();
  private HashSet<BeUnitSnapShot> _activeSnapshots = new HashSet<BeUnitSnapShot>();
  private const float SNAPSHOT_VALID_TIME = 0.5f;

  public BeUnitSnapShot GetSnapShot(BeUnit unit, bool update = false)
  {
    if (unit == null)
    {
      LogManager.LogError("SnapShotManager.GetSnapShot: unit is null");
      return (BeUnitSnapShot) null;
    }
    int uid = unit.UID;
    float time = Time.time;
    BeUnitSnapShot snapShot1;
    if (this._snapShotDict.TryGetValue(uid, out snapShot1) && !update)
    {
      float num;
      if ((!this._snapShotUpdateTimeDict.TryGetValue(uid, out num) ? 1 : ((double) time - (double) num >= 0.5 ? 1 : 0)) == 0)
      {
        if (!this._activeSnapshots.Contains(snapShot1))
          this._activeSnapshots.Add(snapShot1);
        snapShot1.Use();
        return snapShot1;
      }
      BeUnitSnapShot newSnapShot = this.SnapShot(unit);
      this.ReplaceSnapShot(uid, newSnapShot, false);
      newSnapShot.Use();
      return newSnapShot;
    }
    BeUnitSnapShot snapShot2 = this.SnapShot(unit);
    this._snapShotDict[uid] = snapShot2;
    this._snapShotUpdateTimeDict[uid] = time;
    this._activeSnapshots.Add(snapShot2);
    snapShot2.Use();
    return snapShot2;
  }

  private void ReplaceSnapShot(int uid, BeUnitSnapShot newSnapShot, bool releaseOldIfUnused = true)
  {
    BeUnitSnapShot beUnitSnapShot;
    if (this._snapShotDict.TryGetValue(uid, out beUnitSnapShot) && releaseOldIfUnused && beUnitSnapShot.RefCount <= 0)
    {
      this._activeSnapshots.Remove(beUnitSnapShot);
      ReferencePool.Release((IReference) beUnitSnapShot);
    }
    this._snapShotDict[uid] = newSnapShot;
    this._snapShotUpdateTimeDict[uid] = Time.time;
    this._activeSnapshots.Add(newSnapShot);
  }

  public void ReleaseSnapShot(BeUnitSnapShot snapShot)
  {
    if (snapShot == null || !this._activeSnapshots.Contains(snapShot))
      return;
    --snapShot.RefCount;
    if (snapShot.RefCount > 0)
      return;
    this._activeSnapshots.Remove(snapShot);
    BeUnitSnapShot beUnitSnapShot;
    if (this._snapShotDict.TryGetValue(snapShot.OwnerUID, out beUnitSnapShot) && beUnitSnapShot == snapShot)
    {
      this._snapShotDict.Remove(snapShot.OwnerUID);
      this._snapShotUpdateTimeDict.Remove(snapShot.OwnerUID);
    }
    ((IReference) snapShot).Release();
  }

  [Conditional("ENABLE_LOG")]
  [Conditional("ENABLE_DEBUG_LOG")]
  [Conditional("ENABLE_DEBUG_AND_ABOVE_LOG")]
  public static void SnapLog(string log)
  {
  }

  public void ClearAllSnapShots()
  {
    foreach (IReference activeSnapshot in this._activeSnapshots)
      ReferencePool.Release(activeSnapshot);
    this._activeSnapshots.Clear();
    this._snapShotDict.Clear();
    this._snapShotUpdateTimeDict.Clear();
  }

  public void ClearExpiredSnapShots()
  {
    List<BeUnitSnapShot> beUnitSnapShotList = new List<BeUnitSnapShot>();
    foreach (BeUnitSnapShot activeSnapshot in this._activeSnapshots)
    {
      if (activeSnapshot.RefCount <= 0)
        beUnitSnapShotList.Add(activeSnapshot);
    }
    foreach (BeUnitSnapShot beUnitSnapShot1 in beUnitSnapShotList)
    {
      int ownerUid = beUnitSnapShot1.OwnerUID;
      BeUnitSnapShot beUnitSnapShot2;
      if (this._snapShotDict.TryGetValue(ownerUid, out beUnitSnapShot2) && beUnitSnapShot2 == beUnitSnapShot1)
      {
        this._snapShotDict.Remove(ownerUid);
        this._snapShotUpdateTimeDict.Remove(ownerUid);
      }
      this._activeSnapshots.Remove(beUnitSnapShot1);
      ReferencePool.Release((IReference) beUnitSnapShot1);
    }
  }

  private BeUnitSnapShot SnapShot(BeUnit attacker)
  {
    switch (attacker)
    {
      case CharacterUnit _:
        return ElementBeUnitSnapShot.Acquire().Snap(attacker);
      case EnemyUnit _:
        return BeUnitSnapShot.Acquire().Snap(attacker);
      case InteractiveUnit interactiveUnit:
        return interactiveUnit.InteractionLevelSht != null && interactiveUnit.InteractionLevelSht.HasLevelFixAttack ? ElementBeUnitSnapShot.Acquire().Snap(attacker) : BeUnitSnapShot.Acquire().Snap(attacker);
      case AlliedUnit _:
        return ElementBeUnitSnapShot.Acquire().Snap(attacker);
      default:
        return ElementBeUnitSnapShot.Acquire().Snap(attacker);
    }
  }
}
