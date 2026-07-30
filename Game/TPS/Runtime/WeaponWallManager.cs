// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.WeaponWallManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.BuildSystem;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Frame.Render;
using System;
using System.Collections.Generic;
using TPSFramework;
using UniRx.Async;
using UnityEngine;
using XLua;

#nullable disable
namespace TPS.RunTime;

[LuaCallCSharp(GenFlag.No)]
public class WeaponWallManager : Singleton<WeaponWallManager>
{
  private GameObject buildTrans;
  private Action<Vector3Int> dragWeaponEndHander;
  private GridInputManager dragCameraManager;
  private Action<float> dragCameraHander;
  private Action<int, int> DragWallItemHander;
  private Action<int, Vector3> ClickWallItemHander;
  private Action<int, int, Vector2> RotateWallItemHander;
  private Action<int> RemoveWallItemHander;
  private List<GameObject> LockGos;
  private List<WeaponData> originWeaponData;
  private List<WeaponData> updateWeaponData;
  public int totalAreaCount;
  public int unlockAreaCount;
  private Transform weaponRoot;
  private Transform showWeaponGridRoot;
  private Camera tweenCam;
  private Transform lockRoot;
  private Vector3 origionPos;
  private Quaternion origionRot;
  public Dictionary<int, WallRackShowItem> OnshowWeaponDict = new Dictionary<int, WallRackShowItem>();
  public int EditWeaponItemId;
  public Dictionary<Vector2, bool> usedGridMap = new Dictionary<Vector2, bool>();
  public Dictionary<int, bool> onLockGridMap = new Dictionary<int, bool>();
  private PlacementSystem _HoldingBuildCtrl;
  private int _WrongStateItemId;

  public PlacementSystem HoldingBuildCtrl
  {
    get => this._HoldingBuildCtrl;
    set
    {
      this._HoldingBuildCtrl = value;
      if (!((UnityEngine.Object) value != (UnityEngine.Object) null) || this.originWeaponData == null)
        return;
      this.ShowWallWeapons(this.originWeaponData);
    }
  }

  public int WrongStateItemId
  {
    get => this._WrongStateItemId;
    set => this._WrongStateItemId = value;
  }

  public Vector2 GetUILocalPos(RectTransform trans, Vector3 pos)
  {
    Vector2 finalPos;
    return UGUITool.ScreenPointToLocalPoint((RectTransform) null, UGUITool.GetUGUIForScreenPos(pos), Singleton<UICameraManager>.instance.uiCamera, out finalPos) ? finalPos : Vector2.zero;
  }

  public void InitLockArea(int areaCount, int unlockCount)
  {
    this.totalAreaCount = areaCount;
    this.unlockAreaCount = unlockCount;
    if (!(bool) (UnityEngine.Object) this.HoldingBuildCtrl || this.HoldingBuildCtrl.HorizontalCount == 0)
      return;
    int[] array = new int[areaCount];
    this.LockGos = new List<GameObject>();
    for (int index = 0; index < areaCount; ++index)
    {
      Transform transform = this.lockRoot.transform.Find("WeaponRack_Lock_" + (index + 1).ToString());
      if (index + 1 <= unlockCount)
        transform.gameObject.SetActive(false);
      else
        transform.gameObject.SetActive(true);
      array[index] = index + 1;
    }
    int[] numArray = Utility.DistributeArray(array);
    Array.Reverse<int>(numArray);
    Dictionary<int, int[]> dictionary = Utility.SplitArray(this.HoldingBuildCtrl.HorizontalCount, areaCount);
    for (int key = 0; key < numArray.Length; ++key)
    {
      if (numArray[key] > unlockCount)
      {
        foreach (int num in dictionary[key])
          this.onLockGridMap[num - 1] = true;
      }
    }
  }

  public void OnEnterWeaponWall(
    Transform wall,
    GameObject go,
    Transform weaponitemGridRoot,
    Camera cam,
    Transform lockTrans)
  {
    this.weaponRoot = wall;
    this.buildTrans = go;
    this.showWeaponGridRoot = weaponitemGridRoot;
    this.lockRoot = lockTrans;
    this.HoldingBuildCtrl = this.buildTrans.GetComponentInChildren<PlacementSystem>();
    this.dragCameraManager = this.buildTrans.GetComponentInChildren<GridInputManager>();
    this.usedGridMap.Clear();
    this.InitLockArea(this.totalAreaCount, this.unlockAreaCount);
    this.tweenCam = this.dragCameraManager.Camera;
  }

  private void ShowTweenCamera()
  {
    this.tweenCam.transform.position = Singleton<CameraManager>.instance.MainCamera.transform.position;
    this.tweenCam.transform.rotation = Singleton<CameraManager>.instance.MainCamera.transform.rotation;
    this.tweenCam.gameObject.SetActive(true);
    Singleton<CameraManager>.instance.AddCameraToStack(this.tweenCam, Singleton<CameraManager>.instance.GetCameraStackCount() - 1);
  }

  public void HideTweenCamera()
  {
    this.tweenCam.gameObject.SetActive(false);
    Singleton<CameraManager>.instance.RmvCameraToStack(this.tweenCam);
  }

  public void OnExitWeaponWall()
  {
    this.HoldingBuildCtrl = (PlacementSystem) null;
    this.OnshowWeaponDict.Clear();
    this.originWeaponData = this.updateWeaponData;
  }

  public void ResetAllWeapons(List<WeaponData> weaponData)
  {
    foreach (KeyValuePair<int, WallRackShowItem> keyValuePair in this.OnshowWeaponDict)
      keyValuePair.Value.DestroyEntity();
    this.OnshowWeaponDict.Clear();
    this.ShowWallWeapons(weaponData);
  }

  public void ShowWallWeapons(List<WeaponData> weaponData)
  {
    this.updateWeaponData = weaponData;
    if ((UnityEngine.Object) this.HoldingBuildCtrl == (UnityEngine.Object) null)
    {
      this.originWeaponData = weaponData;
    }
    else
    {
      this.usedGridMap.Clear();
      foreach (WeaponData weaponData1 in weaponData)
      {
        WeaponData data = weaponData1;
        if (!this.OnshowWeaponDict.ContainsKey(data.seqID))
        {
          EntityExtension.Show3DUIEntity(data.resID, (TPSFramework.CreateBeObjectSuccessCallback) (entity =>
          {
            if (!(bool) (UnityEngine.Object) entity)
            {
              LogManager.LogError($"加载武器失败 id={data.resID}");
            }
            else
            {
              Vector3 worldPos;
              Quaternion worldRot;
              this.HoldingBuildCtrl.ComputePlacementPose(data, out worldPos, out worldRot);
              Transform transform = entity.transform;
              transform.localScale = Vector3.one * data.Scale;
              WallRackShowItem component;
              if (entity.gameObject.TryGetComponent<WallRackShowItem>(out component))
              {
                component.WeaponInfo = data;
                component.EntityObj = entity;
              }
              else
              {
                component = entity.gameObject.AddComponent<WallRackShowItem>();
                component.WeaponInfo = data;
                component.EntityObj = entity;
              }
              component.GridBG = this.ShowItemGrid(data, worldPos, component.GridBG, worldRot);
              transform.SetParent(component.GridBG.transform, false);
              transform.localEulerAngles = new Vector3(data.OriginDirection[1], (float) (-(double) data.OriginDirection[0] - 90.0), data.OriginDirection[2]);
              transform.localPosition = new Vector3(data.OrigonAxis[0], data.OrigonAxis[1], data.OrigonAxis[2]);
              this.OnshowWeaponDict[data.seqID] = component;
              component.SetWrongState(this.WrongStateItemId == data.seqID);
              component.ShowEntity();
              if (!this.HoldingBuildCtrl.BeVaild)
                return;
              component.ShowGridSprite(true);
            }
          }));
          this.EditWeaponItemId = 0;
        }
        else if (this.EditWeaponItemId == data.seqID)
        {
          WallRackShowItem wallRackShowItem = this.OnshowWeaponDict[data.seqID];
          CommonEntityObject entityObj = wallRackShowItem.EntityObj;
          Vector3 worldPos;
          Quaternion worldRot;
          this.HoldingBuildCtrl.ComputePlacementPose(data, out worldPos, out worldRot);
          Transform transform = entityObj.transform;
          transform.localScale = Vector3.one * data.Scale;
          transform.localEulerAngles = new Vector3(data.OriginDirection[1], (float) (-(double) data.OriginDirection[0] - 90.0), data.OriginDirection[2]);
          wallRackShowItem.WeaponInfo = data;
          wallRackShowItem.GridBG = this.ShowItemGrid(data, worldPos, wallRackShowItem.GridBG, worldRot);
          this.OnshowWeaponDict[data.seqID] = wallRackShowItem;
          wallRackShowItem.SetWrongState(this.WrongStateItemId == data.seqID);
          wallRackShowItem.ShowEntity();
          this.EditWeaponItemId = 0;
          if (this.HoldingBuildCtrl.BeVaild)
            wallRackShowItem.ShowGridSprite(true);
        }
        this.AddToUsedGridMap(data);
      }
      if (this.EditWeaponItemId == 0)
        return;
      this.OnshowWeaponDict[this.EditWeaponItemId].DestroyEntity();
      this.OnshowWeaponDict.Remove(this.EditWeaponItemId);
      this.EditWeaponItemId = 0;
    }
  }

  private GameObject ShowItemGrid(
    WeaponData data,
    Vector3 pos,
    GameObject oldGO = null,
    Quaternion worldRot = default (Quaternion))
  {
    float gridCellSize = this.HoldingBuildCtrl.GridCellSize;
    Transform child = this.showWeaponGridRoot.transform.GetChild(0);
    GameObject gameObject = !((UnityEngine.Object) oldGO != (UnityEngine.Object) null) ? UnityEngine.Object.Instantiate<GameObject>(child.gameObject, this.showWeaponGridRoot.transform) : oldGO;
    gameObject.transform.position = pos;
    if (worldRot != new Quaternion() && (UnityEngine.Object) this.HoldingBuildCtrl != (UnityEngine.Object) null && this.HoldingBuildCtrl.surfaceMode == PlacementSurfaceMode.Arc)
      gameObject.transform.rotation = worldRot;
    SpriteRenderer component = gameObject.GetComponent<SpriteRenderer>();
    if ((bool) (UnityEngine.Object) component)
      component.size = data.Direction != 0 ? new Vector2((float) ((double) gridCellSize * (double) data.YCount + 9.9999997473787516E-05), (float) ((double) gridCellSize * (double) data.XCount + 9.9999997473787516E-05)) : new Vector2((float) ((double) gridCellSize * (double) data.XCount + 9.9999997473787516E-05), (float) ((double) gridCellSize * (double) data.YCount + 9.9999997473787516E-05));
    Vector3 size = (Vector3) component.size;
    int num1 = (int) ((double) size.x * 1.0 / ((double) gridCellSize * 1.0));
    int num2 = (int) ((double) size.y * 1.0 / ((double) gridCellSize * 1.0));
    double x = num1 % 2 == 0 ? -(double) gridCellSize : -(double) gridCellSize * 0.5;
    double z = num2 % 2 == 0 ? (double) gridCellSize : (double) gridCellSize * 0.5;
    gameObject.transform.localPosition += new Vector3((float) x, 0.0f, (float) z);
    if ((UnityEngine.Object) this.HoldingBuildCtrl == (UnityEngine.Object) null || this.HoldingBuildCtrl.surfaceMode == PlacementSurfaceMode.Plane)
      gameObject.transform.localEulerAngles = new Vector3(-90f, (float) (180 + data.Direction), 0.0f);
    gameObject.SetActive(true);
    return gameObject;
  }

  private void CalcuBoundPos(
    WeaponData data,
    out int startX,
    out int endX,
    out int startY,
    out int endY)
  {
    Vector2 vector2 = new Vector2((float) data.gridPosX, (float) data.gridPosY);
    startX = data.XCount % 2 == 0 ? data.gridPosX - (data.XCount / 2 - 1) : data.gridPosX - (data.XCount - 1) / 2;
    endX = data.XCount % 2 == 0 ? data.gridPosX + data.XCount / 2 : data.gridPosX + (data.XCount - 1) / 2;
    startY = data.YCount % 2 == 0 ? data.gridPosY - (data.YCount / 2 - 1) : data.gridPosY - (data.YCount - 1) / 2;
    endY = data.YCount % 2 == 0 ? data.gridPosY + data.YCount / 2 : data.gridPosY + (data.YCount - 1) / 2;
  }

  public void AddToUsedGridMap(WeaponData data)
  {
    Vector2 vector2 = new Vector2((float) data.gridPosX, (float) data.gridPosY);
    int startX;
    int endX;
    int startY;
    int endY;
    this.CalcuBoundPos(data, out startX, out endX, out startY, out endY);
    for (int x = startX; x <= endX; ++x)
    {
      for (int y = startY; y <= endY; ++y)
        this.usedGridMap[new Vector2((float) x, (float) y)] = true;
    }
  }

  public void RemoveFromUsedGridMap(WeaponData data)
  {
    Vector2 vector2 = new Vector2((float) data.gridPosX, (float) data.gridPosY);
    int startX;
    int endX;
    int startY;
    int endY;
    this.CalcuBoundPos(data, out startX, out endX, out startY, out endY);
    for (int x = startX; x <= endX; ++x)
    {
      for (int y = startY; y <= endY; ++y)
        this.usedGridMap.Remove(new Vector2((float) x, (float) y));
    }
  }

  public bool CheckCanPut(WeaponData data, WeaponData cullingData = null)
  {
    Dictionary<Vector2, bool> dictionary = new Dictionary<Vector2, bool>();
    if (cullingData != null)
    {
      Vector2 vector2 = new Vector2((float) cullingData.gridPosX, (float) cullingData.gridPosY);
      int startX;
      int endX;
      int startY;
      int endY;
      this.CalcuBoundPos(cullingData, out startX, out endX, out startY, out endY);
      for (int x = startX; x <= endX; ++x)
      {
        for (int y = startY; y <= endY; ++y)
        {
          Vector2 key = new Vector2((float) x, (float) y);
          dictionary[key] = true;
        }
      }
    }
    Vector2 vector2_1 = new Vector2((float) data.gridPosX, (float) data.gridPosY);
    int startX1;
    int endX1;
    int startY1;
    int endY1;
    this.CalcuBoundPos(data, out startX1, out endX1, out startY1, out endY1);
    for (int x = startX1; x <= endX1; ++x)
    {
      for (int y = startY1; y <= endY1; ++y)
      {
        Vector2 key = new Vector2((float) x, (float) y);
        if (!dictionary.ContainsKey(key) && this.usedGridMap.ContainsKey(key) && this.usedGridMap[key])
          return false;
      }
    }
    return true;
  }

  public async void EnterPreviewState()
  {
    this.ShowTweenCamera();
    await this.EnterCameraTween();
  }

  private async UniTask EnterCameraTween()
  {
    await UniTask.Delay(200);
    Vector3 previewCameraEndPod = this.dragCameraManager.PreviewCameraEndPod;
    Vector3 endValue = new Vector3(90f, 0.0f, 0.0f);
    Transform transform = this.tweenCam.transform;
    this.origionPos = transform.localPosition;
    this.origionRot = transform.localRotation;
    Singleton<CharacterManager>.instance.CharacterObj.Visible = false;
    Sequence s = DOTween.Sequence();
    TweenerCore<Vector3, Vector3, VectorOptions> t1 = ShortcutExtensions.DOLocalMove(this.tweenCam.transform, previewCameraEndPod, 0.5f);
    TweenerCore<Quaternion, Vector3, QuaternionOptions> t2 = ShortcutExtensions.DOLocalRotate(this.tweenCam.transform, endValue, 0.5f);
    TweenExtensions.Play<Sequence>(TweenSettingsExtensions.SetAutoKill<Sequence>(TweenSettingsExtensions.Join(TweenSettingsExtensions.Join(s, (Tween) t1), (Tween) t2), true));
    await UniTask.Delay(500);
    RenderMachineMgr.EnterState(RenderStateType.WeaponRackState);
  }

  public void ExitPreviewState()
  {
    Transform transform = Singleton<CameraManager>.instance.MainCamera.transform;
    TweenSettingsExtensions.OnComplete<TweenerCore<Vector3, Vector3, VectorOptions>>(ShortcutExtensions.DOLocalMove(this.tweenCam.transform, this.origionPos, 0.5f), (TweenCallback) (() =>
    {
      Singleton<CharacterManager>.instance.CharacterObj.Visible = true;
      this.HideTweenCamera();
    }));
    ShortcutExtensions.DOLocalRotateQuaternion(this.tweenCam.transform, this.origionRot, 0.5f);
  }

  public void EnterBuildState()
  {
    this.HoldingBuildCtrl.BeVaild = true;
    this.dragCameraManager.ShowCamera();
    this.ShowGrids(true);
  }

  public void ExitBuildState()
  {
    this.HoldingBuildCtrl.BeVaild = false;
    this.dragCameraManager.HideCamera(this.dragCameraManager.PreviewCameraEndPod, new Vector3(90f, 0.0f, 0.0f));
    this.ShowGrids(false);
  }

  public void ShowGrids(bool bShow)
  {
    foreach (KeyValuePair<int, WallRackShowItem> keyValuePair in this.OnshowWeaponDict)
      keyValuePair.Value.ShowGridSprite(bShow);
  }

  public void EnterClickEditState()
  {
  }

  public void ExitClickEditState()
  {
    this.HoldingBuildCtrl.ExitClickEdit();
    this.EditWeaponItemId = 0;
  }

  public void OnPickWeapon(WeaponData data)
  {
    if (!(bool) (UnityEngine.Object) this.HoldingBuildCtrl)
      return;
    this.HoldingBuildCtrl.InitHoldingGo(data);
    this.HoldingBuildCtrl.IsHoldingGo = true;
  }

  public void OnDragCamera(float deltaX)
  {
    if (this.HoldingBuildCtrl.IsHoldingGo)
      return;
    this.dragCameraManager.MoveCameraDelta(deltaX);
  }

  public void SetCameraPos(float value) => this.dragCameraManager.SetCameraPosValue(value);

  public void RotateWeapon(int weaponID)
  {
    if (!(bool) (UnityEngine.Object) this.OnshowWeaponDict[weaponID])
      return;
    this.HoldingBuildCtrl.RotateWeapon(this.OnshowWeaponDict[weaponID]);
  }

  public void OnReleaseWeapon()
  {
    if ((UnityEngine.Object) this.HoldingBuildCtrl == (UnityEngine.Object) null)
      return;
    WallRackShowItem wallRackShowItem1;
    if (this.OnshowWeaponDict.TryGetValue(this.EditWeaponItemId, out wallRackShowItem1) && (UnityEngine.Object) wallRackShowItem1 != (UnityEngine.Object) null && wallRackShowItem1.WeaponInfo != null)
    {
      this.EditWeaponItemId = wallRackShowItem1.WeaponInfo.seqID;
      this.HoldingBuildCtrl.InitHoldingGo(wallRackShowItem1.WeaponInfo);
      this.HoldingBuildCtrl.IsHoldingGo = true;
    }
    WallRackShowItem wallRackShowItem2;
    if (this.EditWeaponItemId != 0 && this.OnshowWeaponDict.TryGetValue(this.EditWeaponItemId, out wallRackShowItem2))
    {
      wallRackShowItem2.ShowEntity();
      if ((UnityEngine.Object) this.HoldingBuildCtrl != (UnityEngine.Object) null && this.HoldingBuildCtrl.BeVaild)
        wallRackShowItem2.ShowGridSprite(true);
    }
    this.ExitClickEditState();
  }

  public void OnRemoveWeapon(int weaponID)
  {
    Action<int> removeWallItemHander = this.RemoveWallItemHander;
    if (removeWallItemHander != null)
      removeWallItemHander(weaponID);
    this.ExitClickEditState();
  }

  public void AddDragEndHandler(Action<Vector3Int> cb)
  {
    this.dragWeaponEndHander = (Action<Vector3Int>) (a =>
    {
      Action<Vector3Int> action = cb;
      if (action != null)
        action(a);
      this.OnReleaseWeapon();
    });
    this.HoldingBuildCtrl.OnDragGoEnd += this.dragWeaponEndHander;
  }

  public void RemoveDragEndHandler()
  {
    if (this.dragWeaponEndHander == null)
      return;
    this.HoldingBuildCtrl.OnDragGoEnd -= this.dragWeaponEndHander;
    this.dragWeaponEndHander = (Action<Vector3Int>) null;
  }

  public void AddDragCameraHander(Action<float> cb)
  {
    this.dragCameraHander = cb;
    this.dragCameraManager.OndragCamera += cb;
  }

  public void RemoveDragCameraHandler()
  {
    if (this.dragCameraHander == null)
      return;
    this.dragCameraManager.OndragCamera -= this.dragCameraHander;
    this.dragCameraHander = (Action<float>) null;
  }

  public void AddDragWallItemHander(Action<int, int> cb)
  {
    this.DragWallItemHander = cb;
    this.HoldingBuildCtrl.OnDragWallItem += cb;
  }

  public void RemoveDragWallItemHander()
  {
    if (this.DragWallItemHander == null)
      return;
    this.HoldingBuildCtrl.OnDragWallItem -= this.DragWallItemHander;
    this.DragWallItemHander = (Action<int, int>) null;
  }

  public void AddClickWallItemHander(Action<int, Vector3> cb)
  {
    this.ClickWallItemHander = cb;
    this.HoldingBuildCtrl.OnClickWallItem += cb;
  }

  public void RemoveClickWallItemHander()
  {
    if (this.ClickWallItemHander == null)
      return;
    this.HoldingBuildCtrl.OnClickWallItem -= this.ClickWallItemHander;
    this.DragWallItemHander = (Action<int, int>) null;
  }

  public void AddRotateWallItemHander(Action<int, int, Vector2> cb)
  {
    this.RotateWallItemHander = cb;
    this.HoldingBuildCtrl.OnRotateWallItem += cb;
  }

  public void RemoveRotateWallItemHander()
  {
    if (this.RotateWallItemHander == null)
      return;
    this.HoldingBuildCtrl.OnRotateWallItem -= this.RotateWallItemHander;
    this.RotateWallItemHander = (Action<int, int, Vector2>) null;
  }

  public void AddRemoveWallItemHander(Action<int> cb) => this.RemoveWallItemHander = cb;

  public void RemoveRemoveWallItemHander() => this.RemoveWallItemHander = (Action<int>) null;

  public void Clear()
  {
  }
}
