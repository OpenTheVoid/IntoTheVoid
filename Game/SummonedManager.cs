// Decompiled with JetBrains decompiler
// Type: SummonedManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.RunTime;
using TPS.RunTime.Map;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
public class SummonedManager : BeUnitManager<SummonedUnit, SummonedManager>
{
  public override void OnEnter()
  {
    base.OnEnter();
    Opsive.Shared.Events.EventHandler.RegisterEvent<RoomBase, bool>("BackOrExitRoom", new Action<RoomBase, bool>(this.CharacterEnterOrExitRoom));
  }

  protected override void OnExit()
  {
    base.OnExit();
    Opsive.Shared.Events.EventHandler.UnregisterEvent<RoomBase, bool>("BackOrExitRoom", new Action<RoomBase, bool>(this.CharacterEnterOrExitRoom));
  }

  public void CharacterEnterOrExitRoom(RoomBase room, bool isEnter)
  {
    if (room == null || isEnter)
      return;
    foreach (SummonedUnit summonedUnit in this.AllUnit)
    {
      if (summonedUnit != null && !summonedUnit.Invalid())
        summonedUnit.OnDestroy();
    }
  }

  public SummonedUnit Create(
    int summonedID,
    Vector3 bornPos,
    Quaternion rot,
    Vector3 scale,
    BeUnit caster = null,
    TPS.RunTime.CreateBeObjectSuccessCallback callBack = null)
  {
    if (summonedID == 0)
      return (SummonedUnit) null;
    SummonedSht summonedSht = Singleton<ExcelDataLoader>.GetInstance().Get<SummonedSht>(summonedID);
    if (summonedSht == null)
    {
      LogManager.LogError($"[SummonedSht] 找不到id : [{summonedID}]");
      return (SummonedUnit) null;
    }
    if (Singleton<ExcelDataLoader>.GetInstance().Get<SummonedSht>(summonedSht.ID) == null)
      return (SummonedUnit) null;
    SummonedUnit beUnit = this.Create<SummonedUnit>(summonedSht.ID);
    beUnit.BornPos = bornPos;
    beUnit.BornQuaternion = rot;
    beUnit.BornSize = scale;
    beUnit.OriginalCreator = caster;
    beUnit.SuccessCallBack = callBack;
    EntityExtension.ShowSummoned(summonedSht.ID, beUnit);
    return beUnit;
  }

  protected override void LateUpdate(float timer)
  {
    this.Clean<SummonedUnit, SummonedManager>();
    base.LateUpdate(timer);
  }
}
