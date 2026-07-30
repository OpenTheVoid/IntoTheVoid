// Decompiled with JetBrains decompiler
// Type: TPS.Runtime.GridBuild2.BuildSelector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using ControlFreak2;
using Opsive.Shared.Events;
using Opsive.UltimateCharacterController.Game;
using Pathfinding;
using Pathfinding.RVO;
using RootMotion.FinalIK;
using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.RunTime.Map;
using TPSData;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.Runtime.GridBuild2;

public class BuildSelector
{
  public Action<Vector3, Quaternion> _BuildFunc;
  public Action _CancelBuildFunc;
  private Dictionary<Renderer, MaterialPropertyBlock> previewRenders = new Dictionary<Renderer, MaterialPropertyBlock>();
  private CommonEntityData selectedGameObjectToPlaceEntity;
  private GameObject previewObj;
  private Camera mainCamera;
  private readonly int checkLayerMask = ~(1 << LayerManager.CameraIgnore | 1 << LayerManager.Character | 1 << LayerManager.DropLayer | 1 << LayerManager.SelfBullet | 1 << LayerManager.IgnoreRaycast);
  private Vector3 lastPreviewPosition;
  private bool hasLastPreviewPosition;
  private const int turretAreaCheckSampleCount = 8;
  private Collider[] overlapColliders = new Collider[32 /*0x20*/];
  private NavGraph navmeshGraph;

  public BuildStateType buildState { get; private set; }

  private float turretRadius => 1.5f;

  public void Enter(int showModel, Action<Vector3, Quaternion> BuildFunc, Action CancelBuildFunc)
  {
    this._BuildFunc = BuildFunc;
    this._CancelBuildFunc = CancelBuildFunc;
    this.InitializeCameraAndAStar();
    this.SetGameObjectToPlace(showModel);
    MonoEventManager.s_OnApplicationLateUpdate += new ApplicationVoidCallback(this.LateUpdate);
    Opsive.Shared.Events.EventHandler.RegisterEvent<int>("WindowStackChange", new Action<int>(this.CheckOpenWindow));
  }

  private void Exit()
  {
    MonoEventManager.s_OnApplicationLateUpdate -= new ApplicationVoidCallback(this.LateUpdate);
    Opsive.Shared.Events.EventHandler.UnregisterEvent<int>("WindowStackChange", new Action<int>(this.CheckOpenWindow));
    this._CancelBuildFunc();
  }

  private void InitializeCameraAndAStar()
  {
    this.mainCamera = Camera.main;
    if ((UnityEngine.Object) this.mainCamera == (UnityEngine.Object) null)
      this.mainCamera = Camera.current;
    this.navmeshGraph = Singleton<MapManager>.instance.activeRoom?.floorNavGraph;
    if (this.navmeshGraph != null)
      return;
    Debug.LogWarning((object) "[BuildSelector] 未找到A* Navmesh图形，建造区域合法性检查可能无法正常工作");
  }

  private void LateUpdate()
  {
    this.CheckCancelBuild();
    if ((UnityEngine.Object) this.previewObj == (UnityEngine.Object) null || (UnityEngine.Object) this.mainCamera == (UnityEngine.Object) null)
      return;
    this.UpdatePreviewPosition();
    this.CheckBuild();
  }

  private void UpdatePreviewPosition()
  {
    RaycastHit hitInfo;
    if (Physics.Raycast(this.mainCamera.transform.position, this.mainCamera.transform.forward, out hitInfo, 10f, this.checkLayerMask, QueryTriggerInteraction.Ignore))
    {
      Vector3 point = hitInfo.point;
      if (this.hasLastPreviewPosition && (double) (point - this.lastPreviewPosition).sqrMagnitude < 9.9999997473787516E-05)
        return;
      this.hasLastPreviewPosition = true;
      this.lastPreviewPosition = point;
      if (hitInfo.collider.gameObject.layer != LayerManager.MovingPlatform)
      {
        this.HideGridSelectorAndPreview();
      }
      else
      {
        this.ShowGridSelectorAndPreview();
        this.previewObj.transform.position = point;
        int num = this.IsTurretCircleCollisionValid(point) ? 1 : 0;
        bool flag = false;
        if (num != 0)
          flag = this.IsPositionValidOnAStarFloor(point);
        if (flag)
          this.SetMeshRendererState(BuildStateType.CanBuild);
        else
          this.SetMeshRendererState(BuildStateType.disBuild);
      }
    }
    else
      this.HideGridSelectorAndPreview();
  }

  private void CheckBuild()
  {
    if (!Singleton<WheelManager>.instance.GetIsPCPlatform() || !Input.GetMouseButtonDown(0) || GameGlobalManager.HasPauseFlag() || !this.GetCurrentIsWheelBuildUI())
      return;
    if ((bool) (UnityEngine.Object) CF2Input.activeRig)
      CF2Input.activeRig.ResetState();
    this.TpsPlaceObject();
  }

  private void CheckCancelBuild()
  {
    if (!Input.GetMouseButtonDown(1) && !Input.GetKeyDown(KeyCode.Escape) || !this.GetCurrentIsWheelBuildUI() || GameGlobalManager.HasPauseFlag())
      return;
    this.ReturnAlreadyPlacedObjectOrDeselect();
  }

  public void TpsPlaceObject()
  {
    if (this.buildState != BuildStateType.CanBuild)
      return;
    this._BuildFunc(this.previewObj.transform.position, this.previewObj.transform.rotation);
    this.ReturnAlreadyPlacedObjectOrDeselect();
  }

  public void ReturnAlreadyPlacedObjectOrDeselect()
  {
    this.SetMeshRendererState(BuildStateType.CancelBuild);
    this.enableAnimation();
    if (this.selectedGameObjectToPlaceEntity != null)
    {
      EntityExtension.HideEntityWithLoading(this.selectedGameObjectToPlaceEntity.Id);
      this.selectedGameObjectToPlaceEntity = (CommonEntityData) null;
      this.previewObj = (GameObject) null;
    }
    this.Exit();
  }

  public void RotatePreview()
  {
  }

  private bool GetCurrentIsWheelBuildUI()
  {
    string winName;
    if (LuaWindowConfig.GetWindowNameByID(LuaWindowConfig.WheelBuildWindow, out winName))
    {
      Transform visibleWindowExceptWin = GameEntry.Lua.GetStackVisibleWindowExceptWin();
      if ((bool) (UnityEngine.Object) visibleWindowExceptWin && visibleWindowExceptWin.name == winName)
        return true;
    }
    return false;
  }

  private void HideGridSelectorAndPreview()
  {
    if ((bool) (UnityEngine.Object) this.previewObj)
      this.previewObj.CustomActive(false);
    this.SetMeshRendererState(BuildStateType.disBuild);
  }

  private void ShowGridSelectorAndPreview()
  {
    if (!(bool) (UnityEngine.Object) this.previewObj)
      return;
    this.previewObj.CustomActive(true);
  }

  private bool IsTurretCircleCollisionValid(Vector3 centerPosition)
  {
    int num = Physics.OverlapSphereNonAlloc(centerPosition, this.turretRadius, this.overlapColliders, this.checkLayerMask, QueryTriggerInteraction.Ignore);
    bool isValid = true;
    for (int index = 0; index < num; ++index)
    {
      if (this.overlapColliders[index].gameObject.layer != LayerManager.MovingPlatform)
      {
        isValid = false;
        break;
      }
    }
    this.DrawCirclePreview(centerPosition, isValid);
    return isValid;
  }

  private void DrawCirclePreview(Vector3 centerPosition, bool isValid)
  {
  }

  private bool IsPositionValidOnAStarFloor(Vector3 position)
  {
    if (this.navmeshGraph == null)
      return false;
    NNInfo nearest = this.navmeshGraph.GetNearest(position, (NNConstraint) null);
    if (nearest.node == null || !nearest.node.Walkable)
      return false;
    Vector3 position1 = nearest.position;
    double magnitude = (double) new Vector3(position.x - position1.x, 0.0f, position.z - position1.z).magnitude;
    float num1 = 0.1f;
    float num2 = Mathf.Abs(position.y - position1.y);
    float num3 = 0.5f;
    double num4 = (double) num1;
    return magnitude <= num4 && (double) num2 <= (double) num3;
  }

  private void SetGameObjectToPlace(int showModel)
  {
    this.selectedGameObjectToPlaceEntity = EntityExtension.ShowCommonEntity(showModel, new TPSFramework.CreateBeObjectSuccessCallback(this.CreatePreviewObject));
  }

  private void CreatePreviewObject(CommonEntityObject entity)
  {
    this.previewObj = entity.gameObject;
    this.previewObj.name = "PreviewObject";
    this.previewObj.transform.rotation = Quaternion.Euler(0.0f, this.previewObj.transform.rotation.eulerAngles.y, 0.0f);
    entity.transform.GetChild(0).gameObject.SetObjScale(0.7f, 0.7f, 0.7f);
    this.InitMeshRenderer();
    this.disableAnimation();
    this.ChangePreviewObjLayer(this.previewObj, 2);
    this.SetMeshRendererState(BuildStateType.disBuild);
  }

  private void InitMeshRenderer()
  {
    this.previewRenders.Clear();
    foreach (SkinnedMeshRenderer componentsInChild in this.previewObj.transform.GetComponentsInChildren<SkinnedMeshRenderer>())
    {
      MaterialPropertyBlock properties = new MaterialPropertyBlock();
      this.previewRenders.Add((Renderer) componentsInChild, properties);
      componentsInChild.GetPropertyBlock(properties);
    }
  }

  private void disableAnimation()
  {
    if (!(bool) (UnityEngine.Object) this.previewObj)
      return;
    if ((bool) (UnityEngine.Object) this.previewObj.GetComponent<Animator>())
      this.previewObj.GetComponent<Animator>().enabled = false;
    if ((bool) (UnityEngine.Object) this.previewObj.GetComponentInChildren<ParticleSystem>())
      ((Component) this.previewObj.GetComponentInChildren<ParticleSystem>()).gameObject.SetActive(false);
    if ((bool) (UnityEngine.Object) this.previewObj.GetComponent<AnimStateController>())
      this.previewObj.GetComponent<AnimStateController>().enabled = false;
    if ((bool) (UnityEngine.Object) this.previewObj.GetComponent<AimIK>())
      this.previewObj.GetComponent<AimIK>().enabled = false;
    if (!(bool) (UnityEngine.Object) this.previewObj.GetComponent<RVOController>())
      return;
    ((Behaviour) this.previewObj.GetComponent<RVOController>()).enabled = false;
  }

  private void enableAnimation()
  {
    if (!(bool) (UnityEngine.Object) this.previewObj)
      return;
    if ((bool) (UnityEngine.Object) this.previewObj.GetComponent<Animator>())
      this.previewObj.GetComponent<Animator>().enabled = true;
    if ((bool) (UnityEngine.Object) this.previewObj.GetComponentInChildren<ParticleSystem>(true))
      ((Component) this.previewObj.GetComponentInChildren<ParticleSystem>(true)).gameObject.SetActive(true);
    if ((bool) (UnityEngine.Object) this.previewObj.GetComponent<AnimStateController>())
      this.previewObj.GetComponent<AnimStateController>().enabled = true;
    if ((bool) (UnityEngine.Object) this.previewObj.GetComponent<AimIK>())
      this.previewObj.GetComponent<AimIK>().enabled = true;
    if (!(bool) (UnityEngine.Object) this.previewObj.GetComponent<RVOController>())
      return;
    ((Behaviour) this.previewObj.GetComponent<RVOController>()).enabled = true;
  }

  private void SetMeshRendererState(BuildStateType type)
  {
    if (this.buildState == type)
      return;
    this.buildState = type;
    Opsive.Shared.Events.EventHandler.ExecuteEvent<BuildStateType>("TowerBuildStateChange", this.buildState);
    if ((UnityEngine.Object) this.previewObj == (UnityEngine.Object) null)
      return;
    foreach (KeyValuePair<Renderer, MaterialPropertyBlock> previewRender in this.previewRenders)
    {
      switch (type)
      {
        case BuildStateType.CanBuild:
          previewRender.Value.SetFloat("_Build", 1f);
          previewRender.Value.SetFloat("_Red", 0.0f);
          break;
        case BuildStateType.disBuild:
          previewRender.Value.SetFloat("_Build", 1f);
          previewRender.Value.SetFloat("_Red", 1f);
          break;
        case BuildStateType.CancelBuild:
          previewRender.Value.SetFloat("_Build", 0.0f);
          previewRender.Value.SetFloat("_Red", 0.0f);
          break;
      }
      previewRender.Key.SetPropertyBlock(previewRender.Value);
    }
  }

  private void ChangePreviewObjLayer(GameObject obj, int newLayer)
  {
    obj.layer = newLayer;
    foreach (Component componentsInChild in obj.GetComponentsInChildren<Transform>())
      componentsInChild.gameObject.layer = newLayer;
  }

  private void CheckOpenWindow(int windID)
  {
    if (windID == LuaWindowConfig.GameBattleWindow || windID == LuaWindowConfig.WheelBuildWindow || windID == LuaWindowConfig.MediaPlayWindow)
      return;
    this.ReturnAlreadyPlacedObjectOrDeselect();
  }
}
