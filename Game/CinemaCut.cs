// Decompiled with JetBrains decompiler
// Type: CinemaCut
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Cinemachine;
using ControlFreak2;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using TPS.RunTime;
using TPSData;
using UnityEngine;

#nullable disable
public class CinemaCut : MonoBehaviour
{
  public CinemachineSmoothPath _smoothPath;
  public CinemachineVirtualCamera _virtualCamera;
  public Transform LookAtTarget;
  public CinemachineSmoothPath _lookAtPath;
  private TweenerCore<float, float, FloatOptions> tweenerCore;

  private void Start() => ((Behaviour) this._virtualCamera).enabled = false;

  public void Update()
  {
  }

  public void PlayCameraChine(int resID, CallBack OnLoadSucc = null, CallBack OnCompleteCB = null)
  {
    ResourceManager.LoadScriptObject<CinemachineAsset>(AssetPathUtility.GetAssetFullPath(resID), (CallBack<CinemachineAsset>) (asset =>
    {
      CallBack callBack = OnLoadSucc;
      if (callBack != null)
        callBack();
      this.PlayCameraChine(asset, OnCompleteCB);
    }), (CallBack) (() =>
    {
      LogManager.LogError($"加载运镜资源失败 资源ID={resID}");
      CallBack callBack = OnLoadSucc;
      if (callBack == null)
        return;
      callBack();
    }));
  }

  private string GetObjectPath(Transform obj)
  {
    string objectPath = obj.name;
    for (Transform parent = obj.parent; (Object) parent != (Object) null; parent = parent.parent)
      objectPath = $"{parent.name}/{objectPath}";
    return objectPath;
  }

  public void PlayCameraChine(CinemachineAsset asset, CallBack OnCompleteCB = null)
  {
    Camera mainCamera = Singleton<CameraManager>.instance.MainCamera;
    Vector3 position = mainCamera.transform.position;
    Quaternion rotation = mainCamera.transform.rotation;
    Vector3 vector3_1 = 2f * mainCamera.transform.forward;
    Vector3 vector3_2 = position + vector3_1;
    Transform transform = Singleton<CharacterManager>.GetInstance().Character.beObject.transform;
    Singleton<CharacterManager>.GetInstance().Character.beObject.CharacterLocomotion.ForceUpdatePositionAndRotation();
    mainCamera.gameObject.SafeAddComponent<CinemachineBrain>();
    ((Component) this._lookAtPath).transform.position = Vector3.zero;
    if (asset.LookAtWaypoints != null && asset.LookAtWaypoints.Length != 0)
    {
      this._lookAtPath.m_Waypoints = new CinemachineSmoothPath.Waypoint[asset.LookAtWaypoints.Length + 1];
      for (int index = 0; index < asset.LookAtWaypoints.Length; ++index)
      {
        Vector3 vector3_3 = vector3_2 + asset.LookAtWaypoints[index].position.x * mainCamera.transform.right + asset.LookAtWaypoints[index].position.y * transform.transform.up + asset.LookAtWaypoints[index].position.z * mainCamera.transform.forward;
        this._lookAtPath.m_Waypoints[index].position = vector3_3;
      }
      this._lookAtPath.m_Waypoints[asset.LookAtWaypoints.Length].position = vector3_2;
    }
    else
    {
      this._lookAtPath.m_Waypoints = new CinemachineSmoothPath.Waypoint[1];
      this._lookAtPath.m_Waypoints[0].position = vector3_2;
    }
    ((CinemachinePathBase) this._lookAtPath).InvalidateDistanceCache();
    Vector3 cameraStartPos = ((CinemachinePathBase) this._lookAtPath).EvaluatePositionAtUnit(0.0f, (CinemachinePathBase.PositionUnits) 2);
    this.LookAtTarget.position = cameraStartPos;
    ((Component) this._smoothPath).transform.position = Vector3.zero;
    this._smoothPath.m_Waypoints = new CinemachineSmoothPath.Waypoint[asset.Waypoints.Length + 1];
    float num = 1.6f;
    for (int index = 0; index < asset.Waypoints.Length; ++index)
    {
      Vector3 vector3_4 = (mainCamera.transform.position + asset.Waypoints[index].position.x * mainCamera.transform.right + asset.Waypoints[index].position.z * mainCamera.transform.forward) with
      {
        y = transform.position.y + asset.Waypoints[index].position.y + num
      };
      this._smoothPath.m_Waypoints[index].position = vector3_4;
    }
    this._smoothPath.m_Waypoints[asset.Waypoints.Length].position = mainCamera.transform.position;
    ((CinemachinePathBase) this._smoothPath).InvalidateDistanceCache();
    this._virtualCamera.m_Lens = LensSettings.FromCamera(mainCamera);
    ((Behaviour) this._virtualCamera).enabled = true;
    ((CinemachineVirtualCameraBase) this._virtualCamera).LookAt = this.LookAtTarget;
    TweenerCore<float, float, FloatOptions> tweenerCore1 = this.tweenerCore;
    if (tweenerCore1 != null)
      TweenExtensions.Kill((Tween) tweenerCore1);
    this.Block();
    cameraStartPos = ((CinemachinePathBase) this._smoothPath).EvaluatePositionAtUnit(0.0f, (CinemachinePathBase.PositionUnits) 2);
    ((Component) this._virtualCamera).transform.position = cameraStartPos;
    this.tweenerCore = TweenSettingsExtensions.SetAutoKill<TweenerCore<float, float, FloatOptions>>(DOTween.To((DOGetter<float>) (() => 0.0f), (DOSetter<float>) (value =>
    {
      cameraStartPos = ((CinemachinePathBase) this._smoothPath).EvaluatePositionAtUnit(value, (CinemachinePathBase.PositionUnits) 2);
      ((Component) this._virtualCamera).transform.position = cameraStartPos;
      cameraStartPos = ((CinemachinePathBase) this._lookAtPath).EvaluatePositionAtUnit(value, (CinemachinePathBase.PositionUnits) 2);
      this.LookAtTarget.position = cameraStartPos;
    }), 1f, asset.duration * 1f), false);
    if (asset.SpeedCurve == null)
      TweenSettingsExtensions.SetEase<TweenerCore<float, float, FloatOptions>>(this.tweenerCore, Ease.Linear);
    else
      TweenSettingsExtensions.SetEase<TweenerCore<float, float, FloatOptions>>(this.tweenerCore, asset.SpeedCurve);
    TweenSettingsExtensions.SetDelay<TweenerCore<float, float, FloatOptions>>(this.tweenerCore, asset.delay);
    this.tweenerCore.onComplete = (TweenCallback) (() =>
    {
      ((CinemachineVirtualCameraBase) this._virtualCamera).LookAt = (Transform) null;
      ((Behaviour) this._virtualCamera).enabled = false;
      this.Resume();
      CallBack callBack = OnCompleteCB;
      if (callBack != null)
        callBack();
      TweenerCore<float, float, FloatOptions> tweenerCore2 = this.tweenerCore;
      if (tweenerCore2 != null)
        TweenExtensions.Kill((Tween) tweenerCore2);
      this.tweenerCore = (TweenerCore<float, float, FloatOptions>) null;
    });
  }

  private void Block()
  {
    CameraBlockManager.AddState(CameraBlockManager.CameraFlag.PlayCinemaCamera);
    Singleton<CharacterManager>.GetInstance().Character.AddState(StateFlag.BlockAim | StateFlag.BlockSkill | StateFlag.BlockInputJump);
    InputRig.globalInput = false;
  }

  private void Resume()
  {
    CameraBlockManager.RemoveState(CameraBlockManager.CameraFlag.PlayCinemaCamera);
    Singleton<CharacterManager>.GetInstance().Character.RemoveState(StateFlag.BlockAim | StateFlag.BlockSkill | StateFlag.BlockInputJump);
    InputRig.globalInput = true;
  }
}
