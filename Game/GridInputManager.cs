// Decompiled with JetBrains decompiler
// Type: GridInputManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using CODEROR.Scripts.BuildSystem;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using System;
using Unity.Mathematics;
using UnityEngine;

#nullable disable
public class GridInputManager : MonoBehaviour
{
  [SerializeField]
  private Camera sceneCamera;
  [SerializeField]
  private Vector2 offset;
  [SerializeField]
  private float dragCameraSpeed = 1f;
  [SerializeField]
  private float arcViewDistance = 2f;
  [SerializeField]
  private float arcViewHeightOffset;
  [SerializeField]
  public PlacementSystem placement;
  private float orbitValue = 0.5f;
  public Vector3 PreviewCameraEndPod = Vector3.zero;
  public Vector3 EditCameraEndPod = Vector3.zero;
  private Vector3 lastPosition;
  private Vector3 originCamPos = Vector3.zero;
  private Vector3 originRotation;
  [SerializeField]
  private LayerMask placementLayermask;
  [SerializeField]
  private LayerMask chooseWeaponLayermask;
  public Action<float> OndragCamera;

  public Camera Camera => this.sceneCamera;

  private void Awake()
  {
    Vector3 localPosition = this.sceneCamera.transform.localPosition;
    this.originCamPos = new Vector3(0.0f, localPosition.y, localPosition.z);
    this.originRotation = new Vector3(90f, 0.0f, 0.0f);
    if (!((UnityEngine.Object) this.placement == (UnityEngine.Object) null))
      return;
    this.placement = this.GetComponentInParent<PlacementSystem>();
  }

  public void MoveCameraDelta(float mouseX)
  {
    if ((UnityEngine.Object) this.placement != (UnityEngine.Object) null && this.placement.surfaceMode == PlacementSurfaceMode.Arc)
    {
      this.orbitValue = Mathf.Clamp01(this.orbitValue - mouseX * (1f / 1000f) * this.dragCameraSpeed);
      Vector3 camPos;
      Quaternion camRot;
      this.placement.ComputeArcCameraPose(Mathf.Lerp(this.placement.arcStartAngleDeg, this.placement.arcEndAngleDeg, this.orbitValue), this.arcViewDistance, this.arcViewHeightOffset, true, out camPos, out camRot);
      this.sceneCamera.transform.position = camPos;
      this.sceneCamera.transform.rotation = camRot;
      Action<float> ondragCamera = this.OndragCamera;
      if (ondragCamera == null)
        return;
      ondragCamera(this.orbitValue);
    }
    else
    {
      Vector3 vector3 = this.sceneCamera.transform.localPosition + new Vector3((float) (-(double) mouseX * 0.10000000149011612) * this.dragCameraSpeed, 0.0f, 0.0f);
      vector3.x = math.clamp(vector3.x, this.offset.x, this.offset.y);
      this.sceneCamera.transform.localPosition = vector3;
      float num = (float) (((double) vector3.x - (double) this.offset.x) * 1.0 / (((double) this.offset.y - (double) this.offset.x) * 1.0));
      Action<float> ondragCamera = this.OndragCamera;
      if (ondragCamera == null)
        return;
      ondragCamera(num);
    }
  }

  public void SetCameraPosValue(float value)
  {
    if ((UnityEngine.Object) this.placement != (UnityEngine.Object) null && this.placement.surfaceMode == PlacementSurfaceMode.Arc)
    {
      this.orbitValue = Mathf.Clamp01(value);
      Vector3 camPos;
      Quaternion camRot;
      this.placement.ComputeArcCameraPose(Mathf.Lerp(this.placement.arcStartAngleDeg, this.placement.arcEndAngleDeg, this.orbitValue), this.arcViewDistance, this.arcViewHeightOffset, true, out camPos, out camRot);
      this.sceneCamera.transform.position = camPos;
      this.sceneCamera.transform.rotation = camRot;
    }
    else
    {
      Vector3 localPosition = this.sceneCamera.transform.localPosition;
      this.sceneCamera.transform.localPosition = new Vector3(this.offset.x + (this.offset.y - this.offset.x) * value, localPosition.y, localPosition.z);
    }
  }

  public Vector3 GetSelectedMapPosition(Vector3 mousePos)
  {
    mousePos.z = this.sceneCamera.nearClipPlane;
    RaycastHit hitInfo;
    if (UnityEngine.Physics.Raycast(this.sceneCamera.ScreenPointToRay(mousePos), out hitInfo, 100f, (int) this.placementLayermask))
      this.lastPosition = hitInfo.point;
    return this.lastPosition;
  }

  public bool TryGetPlacementHit(Vector3 screenPos, out RaycastHit hit)
  {
    return UnityEngine.Physics.Raycast(this.sceneCamera.ScreenPointToRay(screenPos), out hit, 1000f, (int) this.placementLayermask);
  }

  public WallRackShowItem GetChooseWeaponMapPosition(Vector3 getPos)
  {
    Ray ray = this.sceneCamera.ScreenPointToRay(getPos);
    RaycastHit hitInfo;
    if (UnityEngine.Physics.Raycast(ray, out hitInfo, 1000f, (int) this.chooseWeaponLayermask))
    {
      GameObject gameObject = hitInfo.transform.gameObject;
      string name = gameObject.name;
      WallRackShowItem component;
      return gameObject.gameObject.TryGetComponent<WallRackShowItem>(out component) ? component : (WallRackShowItem) null;
    }
    Debug.DrawRay(ray.origin, ray.direction * 1000f, Color.green);
    return (WallRackShowItem) null;
  }

  public void ShowCamera()
  {
    ShortcutExtensions.DOLocalMove(this.sceneCamera.transform, this.EditCameraEndPod, 0.5f);
    TweenSettingsExtensions.OnComplete<TweenerCore<Quaternion, Vector3, QuaternionOptions>>(ShortcutExtensions.DOLocalRotate(this.sceneCamera.transform, this.originRotation, 0.5f), (TweenCallback) (() =>
    {
      if (!((UnityEngine.Object) this.placement != (UnityEngine.Object) null) || this.placement.surfaceMode != PlacementSurfaceMode.Arc)
        return;
      Vector3 camPos;
      Quaternion camRot;
      this.placement.ComputeArcCameraPose(Mathf.Lerp(this.placement.arcStartAngleDeg, this.placement.arcEndAngleDeg, this.orbitValue), this.arcViewDistance, this.arcViewHeightOffset, true, out camPos, out camRot);
      this.sceneCamera.transform.position = camPos;
      this.sceneCamera.transform.rotation = camRot;
    }));
  }

  public void HideCamera(Vector3 endPos, Vector3 endRot)
  {
    ShortcutExtensions.DOLocalMove(this.sceneCamera.transform, endPos, 0.5f);
    ShortcutExtensions.DOLocalRotate(this.sceneCamera.transform, endRot, 0.5f);
  }
}
