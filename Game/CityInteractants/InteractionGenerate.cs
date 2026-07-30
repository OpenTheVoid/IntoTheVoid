// Decompiled with JetBrains decompiler
// Type: CityInteractants.InteractionGenerate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CityInteractants.Dialogue;
using MEC;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Character.Abilities;
using Protos;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPSData;
using UnityEngine;



#nullable disable
namespace CityInteractants;

public class InteractionGenerate : MonoBehaviour
{
  private Transform _rootTransform;
  private TownInteractionDataService _dataService;
  private readonly Dictionary<int, List<InteractiveUnit>> _npcInstances = new Dictionary<int, List<InteractiveUnit>>();
  private readonly Dictionary<int, Transform> _characterMoveTargets = new Dictionary<int, Transform>();
  private bool _isPlaying;

  private void Start()
  {
    this._rootTransform = this.transform;
    this._dataService = Singleton<TownInteractionDataService>.instance;
    Opsive.Shared.Events.EventHandler.RegisterEvent("RefreshAllInteraction", new Action(this.RefreshAllNPCs));
    Opsive.Shared.Events.EventHandler.RegisterEvent<InteractionState>("RefreshSingleInteraction", new Action<InteractionState>(this.RefreshSingleNPC));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, Action>("EnterUISystem", new Action<int, Action>(this.EnterUISystem));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, Action>("MoveToInteraction", new Action<int, Action>(this.MoveToInteraction));
    Opsive.Shared.Events.EventHandler.RegisterEvent<BeUnit, Action>("MoveToBeUnit", new Action<BeUnit, Action>(this.MoveToBeUnit));
    Opsive.Shared.Events.EventHandler.RegisterEvent<int, string>("CameraLookTarget", new Action<int, string>(this.CameraLookTarget));
    Opsive.Shared.Events.EventHandler.RegisterEvent<DialogueType>("ExitDialogue", new Action<DialogueType>(this.ExitCameraLookTarget));
    if (!this._dataService.GetAllActiveNPCs().ContainsKey(20100001))
      LogManager.LogError("@[城镇环境], 服务器没有角色生成的StateID>>>>>>>>>>>>>>>>>>>>>");
    this.RefreshAllNPCs();
  }

  private void OnDestroy()
  {
    this.RecycleAll();
    Opsive.Shared.Events.EventHandler.UnregisterEvent("RefreshAllInteraction", new Action(this.RefreshAllNPCs));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<InteractionState>("RefreshSingleInteraction", new Action<InteractionState>(this.RefreshSingleNPC));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, Action>("EnterUISystem", new Action<int, Action>(this.EnterUISystem));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, Action>("MoveToInteraction", new Action<int, Action>(this.MoveToInteraction));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<BeUnit, Action>("MoveToBeUnit", new Action<BeUnit, Action>(this.MoveToBeUnit));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int, string>("CameraLookTarget", new Action<int, string>(this.CameraLookTarget));
    Opsive.Shared.Events.EventHandler.UnregisterEvent<DialogueType>("ExitDialogue", new Action<DialogueType>(this.ExitCameraLookTarget));
  }

  public void CreateNPC()
  {
    this.RecycleAll();
    Timing.CallDelayed(0.5f, new Action(this.RefreshAllNPCs));
  }

  private void RefreshAllNPCs()
  {
    if (this._dataService == null)
    {
      LogManager.LogError("[InteractionGenerate], DataService为空");
    }
    else
    {
      foreach (KeyValuePair<int, NPCStateData> fixNpC in this._dataService.GetFixNPCs())
      {
        int key = fixNpC.Key;
        NPCStateData npcStateData = fixNpC.Value;
        Transform spawnPoint;
        Transform teleportPoint;
        if (this._dataService.GetFixPosTransform(this._rootTransform, key, npcStateData.AreaIndex, (LevelSht) null, out spawnPoint, out teleportPoint))
          this.CreateNPCInstance(key, spawnPoint, teleportPoint);
      }
      Dictionary<int, NPCStateData> randomNpCs = this._dataService.GetRandomNPCs();
      int num = 0;
      int interactionCount = this._dataService.GetMaxInteractionCount();
      foreach (KeyValuePair<int, NPCStateData> keyValuePair in randomNpCs)
      {
        ++num;
        if (num > interactionCount)
          break;
        int key = keyValuePair.Key;
        Transform spawnPoint;
        Transform teleportPoint;
        if (this._dataService.GetRandomPosTransform(this._rootTransform, key, out spawnPoint, out teleportPoint))
          this.CreateNPCInstance(key, spawnPoint, teleportPoint);
      }
    }
  }

  public void RefreshSingleNPC(InteractionState state)
  {
    if (this._dataService == null)
    {
      LogManager.LogError("[InteractionGenerate], DataService为空");
    }
    else
    {
      int interactionId = state.InteractionID;
      Dictionary<int, NPCStateData> fixNpCs = this._dataService.GetFixNPCs();
      Dictionary<int, NPCStateData> randomNpCs = this._dataService.GetRandomNPCs();
      Transform spawnPoint = (Transform) null;
      Transform teleportPoint = (Transform) null;
      NPCStateData npcState = (NPCStateData) null;
      int key = interactionId;
      ref NPCStateData local = ref npcState;
      if (fixNpCs.TryGetValue(key, out local))
        this._dataService.GetFixPosTransform(this._rootTransform, interactionId, npcState.AreaIndex, (LevelSht) null, out spawnPoint, out teleportPoint);
      else if (randomNpCs.TryGetValue(interactionId, out npcState))
        this._dataService.GetRandomPosTransform(this._rootTransform, interactionId, out spawnPoint, out teleportPoint);
      if (this._npcInstances.TryGetValue(interactionId, out List<InteractiveUnit> _))
      {
        if (npcState == null)
        {
          this.DestroyNPCInstance(interactionId);
        }
        else
        {
          if ((UnityEngine.Object) spawnPoint == (UnityEngine.Object) null)
            return;
          this.UpdateNPCInstance(interactionId, spawnPoint, teleportPoint, npcState);
        }
      }
      else
      {
        if (npcState == null || !((UnityEngine.Object) spawnPoint != (UnityEngine.Object) null))
          return;
        this.CreateNPCInstance(interactionId, spawnPoint, teleportPoint);
      }
    }
  }

  private void CreateNPCInstance(int npcID, Transform spawnPoint, Transform teleportPoint)
  {
    if ((UnityEngine.Object) spawnPoint == (UnityEngine.Object) null)
      return;
    InteractiveUnit interactiveUnit = Singleton<InteractiveManager>.instance.Create(npcID, spawnPoint.position, spawnPoint.localRotation, callBack: (CreateBeObjectSuccessCallback) (beObject => this.OnNPCInstanceCreated((InteractiveUnit) beObject.beUnit, npcID)));
    List<InteractiveUnit> interactiveUnitList;
    if (this._npcInstances.TryGetValue(npcID, out interactiveUnitList))
    {
      interactiveUnitList.Add(interactiveUnit);
    }
    else
    {
      interactiveUnitList = new List<InteractiveUnit>()
      {
        interactiveUnit
      };
      this._npcInstances[npcID] = interactiveUnitList;
    }
    this._characterMoveTargets[npcID] = teleportPoint;
  }

  private void UpdateNPCInstance(
    int npcID,
    Transform spawnPoint,
    Transform teleportPoint,
    NPCStateData npcState)
  {
    List<InteractiveUnit> interactiveUnitList;
    if (!this._npcInstances.TryGetValue(npcID, out interactiveUnitList) || interactiveUnitList == null || interactiveUnitList.Count == 0)
      return;
    InteractiveUnit beUnit = interactiveUnitList[0];
    if ((bool) (UnityEngine.Object) beUnit.beObject && (bool) (UnityEngine.Object) beUnit.beObject.transform)
    {
      NpcDialogueManager.RefreshInteractionBubble(beUnit);
      Transform transform = beUnit.beObject.transform;
      transform.SetPositionAndRotation(spawnPoint.position, spawnPoint.rotation);
      InteractionLevelSht interactionLevelSht = Singleton<ExcelDataLoader>.GetInstance().Get<InteractionLevelSht>(npcID);
      EntityUnit linkEntity = beUnit.beObject.GetLinkEntity();
      int num = interactionLevelSht.LinkEntity[npcState.linkEntity];
      if (linkEntity != null && (bool) (UnityEngine.Object) linkEntity.beObject)
      {
        linkEntity.beObject.transform.SetPositionAndRotation(transform.position, transform.rotation);
        if (linkEntity.ExcelID != num)
          Opsive.Shared.Events.EventHandler.ExecuteEvent<int>((object) beUnit, "OnInteractionChangeEntity", npcState.linkEntity);
      }
      else
        Opsive.Shared.Events.EventHandler.ExecuteEvent<int>((object) beUnit, "OnInteractionChangeEntity", npcState.linkEntity);
      this._characterMoveTargets[npcID] = teleportPoint;
    }
    else
      LogManager.LogError($"@主界面模型, {npcID}unit的模型找不到>>>>>>>>>");
  }

  private void DestroyNPCInstance(int npcID)
  {
    List<InteractiveUnit> interactiveUnitList;
    if (this._npcInstances.TryGetValue(npcID, out interactiveUnitList))
    {
      foreach (InteractiveUnit unit in interactiveUnitList)
      {
        InteractionStateAnimator.UnRegister(unit);
        unit.SetDead();
      }
      this._npcInstances.Remove(npcID);
    }
    this._characterMoveTargets.Remove(npcID);
  }

  private void OnNPCInstanceCreated(InteractiveUnit beUnit, int npcID)
  {
    NpcDialogueManager.RefreshInteractionBubble(beUnit);
    Opsive.Shared.Events.EventHandler.ExecuteEvent<InteractiveUnit>("OnCreateMainInteractive", beUnit);
    NPCStateData npcStateData;
    if (this._dataService.GetAllActiveNPCs().TryGetValue(npcID, out npcStateData))
      Opsive.Shared.Events.EventHandler.ExecuteEvent<int>((object) beUnit, "OnInteractionChangeEntity", npcStateData.linkEntity);
    InteractionStateAnimator.Register(beUnit);
  }

  private void EnterUISystem(int interactionID, Action callBack = null)
  {
    if ((Singleton<LevelManager>.instance.levelSht == null ? 0 : (Singleton<LevelManager>.instance.levelSht.ID == LevelManager.MainLevelID ? 1 : 0)) == 0)
    {
      if (callBack == null)
        return;
      callBack();
    }
    else
      this.MoveToInteraction(interactionID, callBack);
  }

  private void MoveToInteraction(int interactionID, Action callBack = null)
  {
    InteractiveUnit npcUnit;
    if (!this.GetNPCInstance(interactionID, out npcUnit))
    {
      if (callBack == null)
        return;
      callBack();
    }
    else
    {
      Transform trans;
      if (this._characterMoveTargets.TryGetValue(interactionID, out trans))
        this.MoveToTransform(trans, callBack);
      else
        this.MoveToBeUnit((BeUnit) npcUnit, callBack);
    }
  }

  private void MoveToBeUnit(BeUnit beUnit, Action callBack = null)
  {
    SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
    Transform transform = beUnit.beObject.transform;
    Vector3 position = transform.position + 1.8f * transform.right + 0.0f * transform.up + 1.8f * transform.forward;
    Quaternion rotation = Quaternion.LookRotation((transform.position - characterObj.transform.position) with
    {
      y = 0.0f
    });
    characterObj.CharacterLocomotion.SetPositionAndRotation(position, rotation, false, false);
    SpeedChange ability = characterObj.CharacterLocomotion.GetAbility<SpeedChange>();
    characterObj.CharacterLocomotion.TryStartAbility((Ability) ability);
    if (callBack == null)
      return;
    callBack();
  }

  private void MoveToTransform(Transform trans, Action callBack = null)
  {
    Vector3 position = trans.position;
    Quaternion rotation = trans.rotation;
    SelfObject characterObj = Singleton<CharacterManager>.instance.CharacterObj;
    characterObj.CharacterLocomotion.SetPositionAndRotation(position, rotation, false, false);
    characterObj.CharacterLocomotion.TryStartAbility((Ability) characterObj.CharacterLocomotion.GetAbility<SpeedChange>());
    if (callBack == null)
      return;
    callBack();
  }

  private bool GetNPCInstance(int npcID, out InteractiveUnit npcUnit)
  {
    npcUnit = (InteractiveUnit) null;
    List<InteractiveUnit> interactiveUnitList;
    if (!this._npcInstances.TryGetValue(npcID, out interactiveUnitList) || interactiveUnitList == null || interactiveUnitList.Count == 0 || (UnityEngine.Object) interactiveUnitList[0].beObject == (UnityEngine.Object) null)
      return false;
    npcUnit = interactiveUnitList[0];
    return true;
  }

  public void RecycleAll()
  {
    if (this._npcInstances != null)
    {
      foreach (KeyValuePair<int, List<InteractiveUnit>> npcInstance in this._npcInstances)
      {
        foreach (InteractiveUnit unit in npcInstance.Value)
        {
          InteractionStateAnimator.UnRegister(unit);
          unit.SetDead();
        }
      }
      this._npcInstances.Clear();
    }
    this._characterMoveTargets.Clear();
    Opsive.Shared.Events.EventHandler.ExecuteEvent("RecycleMainInteractive");
  }

  private void CameraLookTarget(int npcID, string assetName)
  {
    InteractiveUnit npcUnit;
    if (!this.GetNPCInstance(npcID, out npcUnit))
      return;
    Singleton<CinemaCameraManager>.instance.Play((BeObject) npcUnit.beObject, assetName);
    this._isPlaying = true;
  }

  private void ExitCameraLookTarget(DialogueType type)
  {
    if (!this._isPlaying)
      return;
    Singleton<CinemaCameraManager>.instance.Exit();
    this._isPlaying = false;
  }
}
