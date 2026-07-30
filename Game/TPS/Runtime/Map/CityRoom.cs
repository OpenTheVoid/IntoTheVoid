// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.Map.CityRoom
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CityInteractants;
using MEC;
using Opsive.Shared.Events;
using System;
using System.Collections.Generic;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.Map;

public class CityRoom(RoomSht sht, bool startRoom) : RoomBase(sht, startRoom), ICityTranslateEffect
{
  private CommonEntityData enterTranslateEffect;
  private CommonEntityData exitTranslateEffect;
  private const int EnterTranslateEffectID = 61274124;
  private const int ExitTranslateEffectID = 61274125;
  private float enterTranslateEffectTime;
  protected List<SpawnerSht> enemySpawnerShts;
  private static string ShuttlemachineName = "Shuttlemachine_MainScene";

  public Transform shuttlemachineObj { get; private set; }

  protected override void SetRootObj()
  {
    base.SetRootObj();
    this.shuttlemachineObj = this.roomObj.transform.Find("Root/" + CityRoom.ShuttlemachineName);
  }

  protected override void TriggerDoor(GateObject gateObject)
  {
  }

  public override List<int> GetRoomAllEnemyID() => (List<int>) null;

  public override Dictionary<int, int> GetRoomEmyIDNum() => (Dictionary<int, int>) null;

  public override int GetEnemySpawnCredit(SpawnerSht spawnerSht) => 1000000;

  protected override void SetCharacterPosAddEvent(Vector3 targetPos, Quaternion qua)
  {
    if (GameEntry.Procedure.CurrentProcedure is ProcedureCity currentProcedure)
    {
      if (currentProcedure.lockCharacterExitState)
      {
        qua = currentProcedure.characterLevelRot;
        targetPos = currentProcedure.characterLeavePos;
      }
      else
      {
        TownInteractionDataService instance = Singleton<TownInteractionDataService>.instance;
        NPCStateData npcStateData;
        if (instance.GetFixNPCs().TryGetValue(20100001, out npcStateData))
        {
          InteractionGenerate objectOfType = UnityEngine.Object.FindObjectOfType<InteractionGenerate>();
          Transform rootTransform = (UnityEngine.Object) objectOfType != (UnityEngine.Object) null ? objectOfType.transform : this.roomObj?.transform;
          Transform spawnPoint;
          if ((UnityEngine.Object) rootTransform != (UnityEngine.Object) null && instance.GetFixPosTransform(rootTransform, 20100001, npcStateData.AreaIndex, (LevelSht) null, out spawnPoint, out Transform _) && (UnityEngine.Object) spawnPoint != (UnityEngine.Object) null)
          {
            targetPos = spawnPoint.position;
            qua = spawnPoint.rotation;
          }
        }
      }
    }
    base.SetCharacterPosAddEvent(targetPos, qua);
    this.LoadTranslateEffect();
  }

  protected override bool PosUseAStar() => false;

  protected override void RoomSpawner()
  {
    base.RoomSpawner();
    Opsive.Shared.Events.EventHandler.ExecuteEvent<int>("EnterCityRoom", this.roomSht.ID);
  }

  public override void CharacterExitRoom()
  {
    base.CharacterExitRoom();
    if (this.enterTranslateEffect != null)
    {
      EntityExtension.HideCommonEntity(this.enterTranslateEffect.Id);
      this.enterTranslateEffect = (CommonEntityData) null;
    }
    if (this.exitTranslateEffect == null)
      return;
    EntityExtension.HideCommonEntity(this.exitTranslateEffect.Id);
    this.exitTranslateEffect = (CommonEntityData) null;
  }

  private void LoadTranslateEffect()
  {
    Camera camera = GameEntry.Lua.GetUICamera();
    if (this.enterTranslateEffect == null)
      this.enterTranslateEffect = EntityExtension.ShowCommonEntity(61274124, (TPSFramework.CreateBeObjectSuccessCallback) (effect =>
      {
        Transform transform = effect.transform;
        transform.SetParent(camera.transform);
        transform.localPosition = Vector3.zero;
        transform.localEulerAngles = Vector3.zero;
        ParticleSystem componentInChildren = effect.GetComponentInChildren<ParticleSystem>();
        if ((UnityEngine.Object) componentInChildren == (UnityEngine.Object) null)
        {
          LogManager.LogError("ExitTranslateEffect Dont Find Particle");
          this.enterTranslateEffectTime = 1f;
        }
        else
        {
          ParticleSystem.MainModule main = componentInChildren.main;
          this.enterTranslateEffectTime = (main).duration;
        }
        effect.gameObject.CustomActive(false);
      }));
    if (this.exitTranslateEffect != null)
      return;
    this.exitTranslateEffect = EntityExtension.ShowCommonEntity(61274125, (TPSFramework.CreateBeObjectSuccessCallback) (effect =>
    {
      Transform transform = effect.transform;
      transform.SetParent(camera.transform);
      transform.localPosition = Vector3.zero;
      transform.localEulerAngles = Vector3.zero;
      effect.gameObject.CustomActive(false);
    }));
  }

  public void PlayEnterTranslateEffect(Action callBack)
  {
    if (this.enterTranslateEffect == null || (UnityEngine.Object) this.enterTranslateEffect.BeObject == (UnityEngine.Object) null)
      return;
    this.CtrlTranslateEffectState(true, callBack);
  }

  public void PlayExitTranslateEffect()
  {
    if (this.exitTranslateEffect == null || (UnityEngine.Object) this.exitTranslateEffect.BeObject == (UnityEngine.Object) null)
      return;
    this.CtrlTranslateEffectState(false, (Action) null);
  }

  private void CtrlTranslateEffectState(bool isEnter, Action cbFun)
  {
    this.enterTranslateEffect.BeObject.CustomActive(false);
    this.exitTranslateEffect.BeObject.CustomActive(false);
    if (this.enterTranslateEffect != null && (bool) (UnityEngine.Object) this.enterTranslateEffect.BeObject)
      this.enterTranslateEffect.BeObject.CustomActive(isEnter);
    if (this.exitTranslateEffect != null && (bool) (UnityEngine.Object) this.exitTranslateEffect.BeObject)
      this.exitTranslateEffect.BeObject.CustomActive(!isEnter);
    if (!isEnter || cbFun == null)
      return;
    Timing.CallDelayed(this.enterTranslateEffectTime, cbFun);
  }
}
