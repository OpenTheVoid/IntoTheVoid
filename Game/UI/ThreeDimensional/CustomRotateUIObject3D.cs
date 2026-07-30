// Decompiled with JetBrains decompiler
// Type: UI.ThreeDimensional.CustomRotateUIObject3D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace UI.ThreeDimensional;

[AddComponentMenu("UI/UIObject3D/Custom Rotate UIObject3D")]
public class CustomRotateUIObject3D : DragRotateUIObject3D
{
  private float previousTouchDistance;
  [Header("相机缩放")]
  [Tooltip("缩放速度")]
  [Range(0.1f, 5f)]
  public float zoomSpeed = 0.5f;
  [Header("垂直移动")]
  [Tooltip("垂直移动灵敏度")]
  [Range(0.1f, 5f)]
  public float verticalSensitivity = 0.8f;
  [Header("优化参数")]
  [Tooltip("惯性系数 (值越大惯性越小)")]
  [Range(0.8f, 0.95f)]
  public float inertiaFactor = 0.9f;
  [Tooltip("相机跟随速度")]
  [Range(5f, 10f)]
  public float cameraFollowSpeed = 7f;

  protected override void Update()
  {
    if ((Object) this.UIObject3D == (Object) null || (Object) this.UIObject3D.GetTargetContainer() == (Object) null)
      return;
    if (this.lastMousePosition == Vector2.zero)
      this.lastMousePosition = (Vector2) Input.mousePosition;
    this.HandleMouseInput();
    this.ApplyRotation();
    if (this.UIObject3D.bZoomValid)
      this.HandleScrollZoom();
    if (this.speed == Vector3.zero && !this.beingDragged)
      this.lastMousePosition = Vector2.zero;
    else
      this.lastMousePosition = (Vector2) Input.mousePosition;
  }

  private void HandleTouchInput()
  {
    if (Input.touchCount == 1 && this.beingDragged)
    {
      Touch touch = Input.GetTouch(0);
      Vector2 vector2 = (touch.position - this.lastMousePosition) * 100f;
      vector2.Set(vector2.x / (float) Screen.width, vector2.y / (float) Screen.height);
      this.speed = new Vector3(-vector2.x * (float) this._horizontalMultiplier, 0.0f, vector2.y * (float) this._axialMultiplier);
      this.averageSpeed = Vector3.Lerp(this.averageSpeed, this.speed, Time.deltaTime * this.Acceleration);
      this.speed = this.UseInertia ? this.averageSpeed : this.speed;
      if (!this.UIObject3D.bZoomValid)
        return;
      this.HandleTouchDragPosition(touch);
    }
    else
      this.ApplyInertia();
  }

  private void HandleTouchDragPosition(Touch touch)
  {
    this.AdjustContainerPosition(touch.deltaPosition.y / (float) Screen.height * this.verticalSensitivity);
  }

  private void HandlePinchZoom()
  {
    if (Input.touchCount == 2)
    {
      float magnitude = (Input.GetTouch(0).position - Input.GetTouch(1).position).magnitude;
      if ((double) this.previousTouchDistance > 0.0)
        this.AdjustFieldOfView((float) -((double) (this.previousTouchDistance - magnitude) * 0.10000000149011612 * (double) this.zoomSpeed));
      this.previousTouchDistance = magnitude;
    }
    else
      this.previousTouchDistance = 0.0f;
  }

  private void HandleMouseInput()
  {
    if (Input.GetMouseButton(0) && this.beingDragged)
    {
      Vector2 vector2 = ((Vector2) Input.mousePosition - this.lastMousePosition) * 100f;
      vector2.Set(vector2.x / (float) Screen.width, vector2.y / (float) Screen.height);
      this.speed = new Vector3(-vector2.x * (float) this._horizontalMultiplier, 0.0f, vector2.y * (float) this._axialMultiplier);
      this.averageSpeed = Vector3.Lerp(this.averageSpeed, this.speed, Time.deltaTime * this.Acceleration);
      this.speed = this.UseInertia ? this.averageSpeed : this.speed;
      if (!this.UIObject3D.bZoomValid)
        return;
      this.HandleMouseDragPosition();
    }
    else
      this.ApplyInertia();
  }

  private void HandleMouseDragPosition()
  {
    this.AdjustContainerPosition((Input.mousePosition.y - this.lastMousePosition.y) / (float) Screen.height * this.verticalSensitivity);
  }

  private void HandleScrollZoom()
  {
    if ((double) Input.mouseScrollDelta.y == 0.0)
      return;
    this.AdjustFieldOfView(Input.mouseScrollDelta.y * this.zoomSpeed);
  }

  private void AdjustContainerPosition(float deltaY)
  {
    if (!((Object) this.UIObject3D.targetContainer != (Object) null))
      return;
    this.UIObject3D.SetYOffset(deltaY);
  }

  private void ApplyRotation()
  {
    if (!(this.speed != Vector3.zero) || !this.RotateHorizontal)
      return;
    if ((Object) this.UIObject3D.rotationCenter != (Object) null)
      this.UIObject3D.targetContainer.RotateAround(this.UIObject3D.rotationCenter.position, Vector3.up, this.RotationSpeed * this.speed.x);
    this.UpdateLocalEulerAngles(this.UIObject3D.targetContainer);
  }

  private void ApplyInertia()
  {
    if (this.beingDragged)
    {
      this.speed = this.averageSpeed;
      this.beingDragged = false;
    }
    this.speed = this.UseInertia ? Vector3.Lerp(this.speed, Vector3.zero, Time.deltaTime * this.SlowSpeed * this.inertiaFactor) : Vector3.zero;
  }

  private void AdjustFieldOfView(float delta)
  {
    if (!((Object) this.UIObject3D.targetCamera != (Object) null))
      return;
    this.UIObject3D.CameraDistance += delta;
  }
}
