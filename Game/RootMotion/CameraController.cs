// Decompiled with JetBrains decompiler
// Type: RootMotion.CameraController
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace RootMotion;

public class CameraController : MonoBehaviour
{
  public Transform target;
  public Transform rotationSpace;
  public CameraController.UpdateMode updateMode = CameraController.UpdateMode.LateUpdate;
  public bool lockCursor = true;
  [Header("Position")]
  public bool smoothFollow;
  public Vector3 offset = new Vector3(0.0f, 1.5f, 0.5f);
  public float followSpeed = 10f;
  [Header("Rotation")]
  public float rotationSensitivity = 3.5f;
  public float yMinLimit = -20f;
  public float yMaxLimit = 80f;
  public bool rotateAlways = true;
  public bool rotateOnLeftButton;
  public bool rotateOnRightButton;
  public bool rotateOnMiddleButton;
  [Header("Distance")]
  public float distance = 10f;
  public float minDistance = 4f;
  public float maxDistance = 10f;
  public float zoomSpeed = 10f;
  public float zoomSensitivity = 1f;
  [Header("Blocking")]
  public LayerMask blockingLayers;
  public float blockingRadius = 1f;
  public float blockingSmoothTime = 0.1f;
  [Range(0.0f, 1f)]
  public float blockedOffset = 0.5f;
  private Vector3 targetDistance;
  private Vector3 position;
  private Quaternion rotation = Quaternion.identity;
  private Vector3 smoothPosition;
  private Camera cam;
  private bool fixedFrame;
  private float fixedDeltaTime;
  private Quaternion r = Quaternion.identity;
  private Vector3 lastUp;
  private float blockedDistance = 10f;
  private float blockedDistanceV;

  public float x { get; private set; }

  public float y { get; private set; }

  public float distanceTarget { get; private set; }

  public void SetAngles(Quaternion rotation)
  {
    Vector3 eulerAngles = rotation.eulerAngles;
    this.x = eulerAngles.y;
    this.y = eulerAngles.x;
  }

  public void SetAngles(float yaw, float pitch)
  {
    this.x = yaw;
    this.y = pitch;
  }

  protected virtual void Awake()
  {
    Vector3 eulerAngles = this.transform.eulerAngles;
    this.x = eulerAngles.y;
    this.y = eulerAngles.x;
    this.distanceTarget = this.distance;
    this.smoothPosition = this.transform.position;
    this.cam = this.GetComponent<Camera>();
    this.lastUp = (UnityEngine.Object) this.rotationSpace != (UnityEngine.Object) null ? this.rotationSpace.up : Vector3.up;
  }

  protected virtual void Update()
  {
    if (this.updateMode != CameraController.UpdateMode.Update)
      return;
    this.UpdateTransform();
  }

  protected virtual void FixedUpdate()
  {
    this.fixedFrame = true;
    this.fixedDeltaTime += Time.deltaTime;
    if (this.updateMode != CameraController.UpdateMode.FixedUpdate)
      return;
    this.UpdateTransform();
  }

  protected virtual void LateUpdate()
  {
    this.UpdateInput();
    if (this.updateMode == CameraController.UpdateMode.LateUpdate)
      this.UpdateTransform();
    if (this.updateMode != CameraController.UpdateMode.FixedLateUpdate || !this.fixedFrame)
      return;
    this.UpdateTransform(this.fixedDeltaTime);
    this.fixedDeltaTime = 0.0f;
    this.fixedFrame = false;
  }

  public void UpdateInput()
  {
    if (!this.cam.enabled)
      return;
    Cursor.lockState = this.lockCursor ? CursorLockMode.Locked : CursorLockMode.None;
    Cursor.visible = !this.lockCursor;
    if ((this.rotateAlways || this.rotateOnLeftButton && Input.GetMouseButton(0) || this.rotateOnRightButton && Input.GetMouseButton(1) ? 1 : (!this.rotateOnMiddleButton ? 0 : (Input.GetMouseButton(2) ? 1 : 0))) != 0)
    {
      this.x += Input.GetAxis("Mouse X") * this.rotationSensitivity;
      this.y = this.ClampAngle(this.y - Input.GetAxis("Mouse Y") * this.rotationSensitivity, this.yMinLimit, this.yMaxLimit);
    }
    this.distanceTarget = Mathf.Clamp(this.distanceTarget + this.zoomAdd, this.minDistance, this.maxDistance);
  }

  public void UpdateTransform() => this.UpdateTransform(Time.deltaTime);

  public void UpdateTransform(float deltaTime)
  {
    if (!this.cam.enabled)
      return;
    this.rotation = Quaternion.AngleAxis(this.x, Vector3.up) * Quaternion.AngleAxis(this.y, Vector3.right);
    if ((UnityEngine.Object) this.rotationSpace != (UnityEngine.Object) null)
    {
      this.r = Quaternion.FromToRotation(this.lastUp, this.rotationSpace.up) * this.r;
      this.rotation = this.r * this.rotation;
      this.lastUp = this.rotationSpace.up;
    }
    if ((UnityEngine.Object) this.target != (UnityEngine.Object) null)
    {
      this.distance += (this.distanceTarget - this.distance) * this.zoomSpeed * deltaTime;
      this.smoothPosition = this.smoothFollow ? Vector3.Lerp(this.smoothPosition, this.target.position, deltaTime * this.followSpeed) : this.target.position;
      Vector3 origin = this.smoothPosition + this.rotation * this.offset;
      Vector3 direction = this.rotation * -Vector3.forward;
      if ((int) this.blockingLayers != -1)
      {
        RaycastHit hitInfo;
        this.blockedDistance = !Physics.SphereCast(origin, this.blockingRadius, direction, out hitInfo, this.distanceTarget - this.blockingRadius, (int) this.blockingLayers) ? this.distanceTarget : Mathf.SmoothDamp(this.blockedDistance, hitInfo.distance + this.blockingRadius * (1f - this.blockedOffset), ref this.blockedDistanceV, this.blockingSmoothTime);
        this.distance = Mathf.Min(this.distance, this.blockedDistance);
      }
      this.position = origin + direction * this.distance;
      this.transform.position = this.position;
    }
    this.transform.rotation = this.rotation;
  }

  private float zoomAdd
  {
    get
    {
      float axis = Input.GetAxis("Mouse ScrollWheel");
      if ((double) axis > 0.0)
        return -this.zoomSensitivity;
      return (double) axis < 0.0 ? this.zoomSensitivity : 0.0f;
    }
  }

  private float ClampAngle(float angle, float min, float max)
  {
    if ((double) angle < -360.0)
      angle += 360f;
    if ((double) angle > 360.0)
      angle -= 360f;
    return Mathf.Clamp(angle, min, max);
  }

  [Serializable]
  public enum UpdateMode
  {
    Update,
    FixedUpdate,
    LateUpdate,
    FixedLateUpdate,
  }
}
