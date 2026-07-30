// Decompiled with JetBrains decompiler
// Type: FIMSpace.Basics.FBasic_TPPCameraBehaviour
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace FIMSpace.Basics;

public class FBasic_TPPCameraBehaviour : MonoBehaviour
{
  [Header("Transform to be followed by camera")]
  public Transform ToFollow;
  [Header("Offset in position in reference to target transform (focus point)")]
  public Vector3 FollowingOffset = new Vector3(0.0f, 1.5f, 0.0f);
  [Header("Offset in position in reference to camera orientation")]
  public Vector3 FollowingOffsetDirection = new Vector3(0.0f, 0.0f, 0.0f);
  [Header("Clamp values for zoom of camera")]
  public Vector2 DistanceRanges = new Vector2(5f, 10f);
  private float targetDistance;
  private float animatedDistance;
  public Vector2 RotationRanges = new Vector2(-60f, 60f);
  private Vector2 targetSphericRotation = new Vector2(0.0f, 0.0f);
  private Vector2 animatedSphericRotation = new Vector2(0.0f, 0.0f);
  [Space(10f)]
  [Tooltip("Sensitivity value for rotating camera around following object")]
  public float RotationSensitivity = 10f;
  [Header("If you want camera rotation to be smooth")]
  [Range(0.1f, 1f)]
  public float RotationSpeed = 1f;
  [Header("If you want camera to follow target with some smoothness")]
  [Range(0.0f, 1f)]
  public float HardFollowValue = 1f;
  [Header("If you want to hold cursor (cursor switch on TAB)")]
  public bool LockCursor = true;
  private bool rotateCamera = true;
  private RaycastHit sightObstacleHit;
  [Header("Layer mask to check obstacles in sight ray")]
  public LayerMask SightLayerMask;
  private Vector3 targetPosition;
  [Header("How far forward raycast should check collision for camera")]
  public float CollisionOffset = 1f;
  public EFUpdateClock UpdateClock;

  private void Start()
  {
    this.targetDistance = (float) (((double) this.DistanceRanges.x + (double) this.DistanceRanges.y) / 2.0);
    this.animatedDistance = this.DistanceRanges.y;
    this.targetSphericRotation = new Vector2(0.0f, 23f);
    this.animatedSphericRotation = this.targetSphericRotation;
    if (!this.LockCursor)
      return;
    this.HelperSwitchCursor();
  }

  private void UpdateMethods()
  {
    this.InputCalculations();
    this.ZoomCalculations();
    this.FollowCalculations();
    this.RaycastCalculations();
    this.SwitchCalculations();
  }

  private void LateUpdate()
  {
    if (this.UpdateClock != EFUpdateClock.LateUpdate)
      return;
    this.UpdateMethods();
  }

  private void Update()
  {
    if (this.UpdateClock != EFUpdateClock.Update)
      return;
    this.UpdateMethods();
  }

  private void FixedUpdate()
  {
    if (this.UpdateClock != EFUpdateClock.FixedUpdate)
      return;
    this.UpdateMethods();
  }

  private void InputCalculations()
  {
    this.targetDistance -= Input.GetAxis("Mouse ScrollWheel") * 5f;
    if (!this.rotateCamera)
      return;
    this.targetSphericRotation.x += Input.GetAxis("Mouse X") * this.RotationSensitivity;
    this.targetSphericRotation.y -= Input.GetAxis("Mouse Y") * this.RotationSensitivity;
  }

  private void ZoomCalculations()
  {
    if (!(bool) (Object) this.sightObstacleHit.transform)
      this.targetDistance = Mathf.Clamp(this.targetDistance, this.DistanceRanges.x, this.DistanceRanges.y);
    this.animatedDistance = Mathf.Lerp(this.animatedDistance, this.targetDistance, Time.deltaTime * 8f);
  }

  private void FollowCalculations()
  {
    this.targetSphericRotation.y = this.HelperClampAngle(this.targetSphericRotation.y, this.RotationRanges.x, this.RotationRanges.y);
    this.animatedSphericRotation = (double) this.RotationSpeed >= 1.0 ? this.targetSphericRotation : new Vector2(Mathf.LerpAngle(this.animatedSphericRotation.x, this.targetSphericRotation.x, Time.deltaTime * 30f * this.RotationSpeed), Mathf.LerpAngle(this.animatedSphericRotation.y, this.targetSphericRotation.y, Time.deltaTime * 30f * this.RotationSpeed));
    this.transform.rotation = Quaternion.Euler(this.animatedSphericRotation.y, this.animatedSphericRotation.x, 0.0f);
    Vector3 b = this.ToFollow.transform.position + this.FollowingOffset;
    if ((double) this.HardFollowValue < 1.0)
    {
      float num = Mathf.Lerp(0.5f, 40f, this.HardFollowValue);
      b = Vector3.Lerp(this.targetPosition, b, Time.deltaTime * num);
    }
    this.targetPosition = b;
  }

  private void RaycastCalculations()
  {
    Ray ray = new Ray(this.ToFollow.transform.position + this.FollowingOffset + this.transform.TransformVector(this.FollowingOffsetDirection), Quaternion.Euler(this.targetSphericRotation.y, this.targetSphericRotation.x, 0.0f) * -Vector3.forward);
    if (Physics.Raycast(ray, out this.sightObstacleHit, this.targetDistance + this.CollisionOffset, (int) this.SightLayerMask, QueryTriggerInteraction.Ignore))
      this.transform.position = this.sightObstacleHit.point - ray.direction * this.CollisionOffset;
    else
      this.transform.position = this.targetPosition + this.transform.rotation * -Vector3.forward * this.animatedDistance + this.transform.TransformVector(this.FollowingOffsetDirection);
  }

  private void SwitchCalculations()
  {
    if (!this.LockCursor || !Input.GetKeyDown(KeyCode.Tab))
      return;
    this.HelperSwitchCursor();
    if (Cursor.visible)
      this.rotateCamera = false;
    else
      this.rotateCamera = true;
  }

  private float HelperClampAngle(float angle, float min, float max)
  {
    if ((double) angle < -360.0)
      angle += 360f;
    if ((double) angle > 360.0)
      angle -= 360f;
    return Mathf.Clamp(angle, min, max);
  }

  private void HelperSwitchCursor()
  {
    if (Cursor.visible)
    {
      if (!Application.isFocused)
        return;
      Cursor.lockState = CursorLockMode.Locked;
      Cursor.visible = false;
    }
    else
    {
      Cursor.lockState = CursorLockMode.None;
      Cursor.visible = true;
    }
  }
}
