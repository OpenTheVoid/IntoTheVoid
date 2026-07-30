// Decompiled with JetBrains decompiler
// Type: TPS.UI.TeamComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.Manager;
using Frame.Render;
using Opsive.UltimateCharacterController.Game;
using System;
using System.Collections.Generic;
using TMPro;
using TPS.Lua;
using TPS.RunTime;
using TPSFramework;
using UI.ThreeDimensional;
using UnityEngine;

#nullable disable
namespace TPS.UI;

public class TeamComponent : MonoBehaviour
{
  private Camera _teamCamera;
  private Vector3 _charaPosition;
  private BaseObject _teamBeObject;
  private GameObject _teamLightObj;
  private GameObject _teamVolume;
  private PrefabLightmapData _prefabLightmapData;
  private TMP_Text _teamIndex;
  private Action _createTeamShuttleMachineSuccessCallback;
  private static readonly int CullingMask = 1 << LayerManager.TeamView | 1 << LayerManager.Wall;
  private int _expectLoadCount;
  private TeamCharacterManager _manager;
  private Dictionary<int, TeamEntityData> _teamEntityDic;
  private Dictionary<int, TeamUnitData> _teamDataDic;
  private const float MinFOV = 55f;
  private const float MaxFOV = 70f;
  private const float BaseFOV = 55f;
  private const float BaseAspect = 1.77777779f;
  private const float AspectStep = 0.045f;

  public void StartLoadTeamShuttleMachine(Action callBack)
  {
    this._createTeamShuttleMachineSuccessCallback = callBack;
    if ((UnityEngine.Object) this._teamBeObject == (UnityEngine.Object) null)
    {
      EntityExtension.Show3DUIEntity(61273000, new TPSFramework.CreateBeObjectSuccessCallback(this.CreateTeamEntitySuccess));
    }
    else
    {
      this._teamCamera.gameObject.CustomActive(true);
      Action machineSuccessCallback = this._createTeamShuttleMachineSuccessCallback;
      if (machineSuccessCallback == null)
        return;
      machineSuccessCallback();
    }
  }

  public void StartLoadTeamCharacterByTeamMap(
    int activeTeamIndex,
    Dictionary<int, TeamUnitData> teamDataMap)
  {
    this.EnsureManagerInitialized();
    if (this.LoadedBeforeCheckEvent(teamDataMap))
    {
      this._expectLoadCount = this._teamDataDic.Count;
      if (this._expectLoadCount > 0)
        this._manager.RequestSwitchTeam(this._teamDataDic, this._charaPosition, new Action<TeamCharacterManager.TeamLoadRequest>(this.LoadBeforeEvent), new Action<TeamEntityData>(this.LoadendEvent), new Action<string>(this.OnCharacterLoadError));
    }
    this._teamIndex.text = activeTeamIndex.ToString();
  }

  private bool LoadedBeforeCheckEvent(Dictionary<int, TeamUnitData> teamDataMap)
  {
    this._teamDataDic.Clear();
    this._manager.ClearRequestData();
    bool flag = false;
    for (int index = 1; index <= 4; ++index)
    {
      TeamUnitData teamData;
      if (teamDataMap.TryGetValue(index, out teamData))
      {
        switch (this.CheckTeamUnitData(index, teamData))
        {
          case TeamComponent.ChangeType.Normal:
            flag = flag;
            continue;
          case TeamComponent.ChangeType.Hide:
            flag = flag;
            this.HideTeamCharaEntityByTeamIndex(index);
            continue;
          case TeamComponent.ChangeType.Change:
            flag = true;
            this.HideTeamCharaEntityByTeamIndex(index);
            this._teamDataDic[index] = teamData;
            continue;
          default:
            continue;
        }
      }
      else
      {
        flag = true;
        this.HideTeamCharaEntityByTeamIndex(index);
      }
    }
    return flag;
  }

  private TeamComponent.ChangeType CheckTeamUnitData(int posIndex, TeamUnitData teamData)
  {
    if (teamData.resID <= 0)
      return TeamComponent.ChangeType.Hide;
    TeamEntityData cacheData;
    return this._teamEntityDic.TryGetValue(posIndex, out cacheData) && this.TeamUnitDataHadLoad(teamData, (UIObject3DDataBase) cacheData) ? TeamComponent.ChangeType.Normal : TeamComponent.ChangeType.Change;
  }

  private bool TeamUnitDataHadLoad(TeamUnitData teamData, UIObject3DDataBase cacheData)
  {
    return teamData.asyncData is CharaWFData asyncData1 && cacheData is TeamCharacterData teamCharacterData ? asyncData1.frameSeqID == teamCharacterData.OtherLoadInfo.frameSeqID && teamData.resID == teamCharacterData.ResID : teamData.asyncData is PetHelpData asyncData2 && cacheData is UIObject3DPetData uiObject3DpetData && asyncData2 == uiObject3DpetData.PetData;
  }

  private void LoadBeforeEvent(TeamCharacterManager.TeamLoadRequest req)
  {
    this._teamEntityDic[req.PosIndex] = req.TeamCharacterData;
  }

  private void LoadendEvent(TeamEntityData data)
  {
  }

  private void OnCharacterLoadError(string error)
  {
  }

  public void HideTeamCharaEntityByTeamIndex(int teamIndex)
  {
    TeamEntityData teamEntityData;
    if (this._teamEntityDic == null || !this._teamEntityDic.Remove(teamIndex, out teamEntityData) || teamEntityData == null)
      return;
    teamEntityData.Recycle();
  }

  public void DisposeSelf()
  {
    this.ExitTeamCameraState();
    this._DestroyTeamShuttleMachine();
    this._DestroyAllCharacter();
    this._manager?.ClearAll();
  }

  private void EnsureManagerInitialized()
  {
    if (this._manager == null)
      this._manager = new TeamCharacterManager();
    if (this._teamEntityDic == null)
      this._teamEntityDic = new Dictionary<int, TeamEntityData>();
    if (this._teamDataDic != null)
      return;
    this._teamDataDic = new Dictionary<int, TeamUnitData>();
  }

  private void _DestroyTeamShuttleMachine()
  {
    if ((UnityEngine.Object) this._teamBeObject != (UnityEngine.Object) null)
      EntityExtension.HideCommonEntity(this._teamBeObject);
    this._teamBeObject = (BaseObject) null;
  }

  private void _DestroyAllCharacter()
  {
    if (this._teamEntityDic != null)
    {
      for (int teamIndex = 1; teamIndex <= 4; ++teamIndex)
        this.HideTeamCharaEntityByTeamIndex(teamIndex);
      this._teamEntityDic.Clear();
    }
    this._teamDataDic?.Clear();
  }

  public void EnterTeamCameraState()
  {
    this.InitGameObject();
    this.ChangeTeamCameraActiveState(true);
    RenderMachineMgr.EnterState(RenderStateType.TeamChooseState);
    this.AddOrRmvTeamCamToStack(true);
  }

  public void ExitTeamCameraState()
  {
    this.AddOrRmvTeamCamToStack(false);
    this.ChangeTeamCameraActiveState(false);
  }

  public void ChangeTeamCameraActiveState(bool bTrue)
  {
    Camera teamCamera = this._teamCamera;
    if (teamCamera != null)
      teamCamera.gameObject.CustomActive(bTrue);
    GameObject teamLightObj = this._teamLightObj;
    if (teamLightObj != null)
      teamLightObj.CustomActive(bTrue);
    GameObject teamVolume = this._teamVolume;
    if (teamVolume == null)
      return;
    teamVolume.CustomActive(bTrue);
  }

  private void AddOrRmvTeamCamToStack(bool isAdd)
  {
    if ((UnityEngine.Object) this._teamCamera == (UnityEngine.Object) null)
      return;
    if (isAdd)
    {
      this._teamCamera.gameObject.CustomActive(true);
      Singleton<CameraManager>.instance.AddCameraToStack(this._teamCamera, 0);
    }
    else
      Singleton<CameraManager>.instance.RmvCameraToStack(this._teamCamera);
  }

  private void InitGameObject()
  {
    GameObject teamLightObj = this._teamLightObj;
    if (teamLightObj != null)
      teamLightObj.CustomActive(true);
    GameObject teamVolume = this._teamVolume;
    if (teamVolume == null)
      return;
    teamVolume.CustomActive(true);
  }

  private void CreateTeamEntitySuccess(CommonEntityObject entity)
  {
    this._teamBeObject = (BaseObject) entity;
    entity.Visible = false;
    this.InitComponent();
    this._teamBeObject.Visible = true;
    this.AfterInitTeamEntityEvent();
  }

  private void InitComponent()
  {
    this._teamCamera = this._teamBeObject?.transform.Find("TeamCamera")?.GetComponent<Camera>();
    if ((bool) (UnityEngine.Object) this._teamCamera)
    {
      this._teamCamera.gameObject.CustomActive(false);
      this._teamCamera.cullingMask = TeamComponent.CullingMask;
    }
    if ((UnityEngine.Object) this._teamBeObject != (UnityEngine.Object) null)
      this._teamBeObject.transform.position = new Vector3(999f, 999f, 999f);
    Transform transform = this._teamBeObject.transform.Find("CharacterPos");
    if ((UnityEngine.Object) transform != (UnityEngine.Object) null)
      this._charaPosition = transform.position;
    else
      LogManager.LogError("error [InitPosition] CharacterPos cant find!!!!");
    this._teamLightObj = this._teamBeObject?.transform.Find("TeamEditer_New_White/Directional Light")?.gameObject;
    GameObject teamLightObj = this._teamLightObj;
    if (teamLightObj != null)
      teamLightObj.CustomActive(false);
    this._teamVolume = this._teamBeObject?.transform.Find("TeamEditer_New_White/CameraGlobal Volume")?.gameObject;
    GameObject teamVolume = this._teamVolume;
    if (teamVolume != null)
      teamVolume.CustomActive(false);
    this._prefabLightmapData = this._teamBeObject?.transform.GetComponentInChildren<PrefabLightmapData>();
    this._prefabLightmapData?.ReActive();
    this._teamIndex = this._teamBeObject?.transform.Find("TeamEditer_New_White/AdapterRoot/Normal/TeamIndex")?.GetComponent<TMP_Text>();
  }

  private void AfterInitTeamEntityEvent()
  {
    Action machineSuccessCallback = this._createTeamShuttleMachineSuccessCallback;
    if (machineSuccessCallback == null)
      return;
    machineSuccessCallback();
  }

  public enum ChangeType
  {
    Normal,
    Hide,
    Change,
  }
}
