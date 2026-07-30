// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadFreeDraggable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

[ExecuteInEditMode]
public class MadFreeDraggable : MadDraggable
{
  public Bounds dragBounds = new Bounds(Vector3.zero, new Vector3(400f, 400f));
  public MadFreeDraggable.ScaleMode scaleMode;
  public float scalingMax = 2f;
  public float scalingMin = 0.25f;
  public bool moveEasing = true;
  public bool scaleEasing = true;
  public MadiTween.EaseType scaleEasingType = MadiTween.EaseType.easeOutQuad;
  public float scaleEasingDuration = 0.5f;
  public float virtualDistanceModifier = 1f;
  private Vector3 scaleSource;
  private Vector3 scaleTarget;
  private float scaleStartTime;
  private bool moveAnim;
  private Vector3 moveAnimStartPosition;
  private Vector3 moveAnimEndPosition;
  private float moveAnimStartTime;
  private float moveAnimDuration;
  private MadiTween.EaseType moveAnimEaseType;
  [Obsolete("Use dragBounds.")]
  public Rect dragArea = new Rect(0.0f, 0.0f, 0.0f, 0.0f);
  [Obsolete("Use scaleMode.")]
  public bool scaling;

  public override Vector2 progress
  {
    get
    {
      MadRootNode parent = MadTransform.FindParent<MadRootNode>(this.transform);
      Vector2 vector2_1 = new Vector2(this.dragBounds.min.x, this.dragBounds.min.y);
      Vector2 vector2_2 = new Vector2(this.dragBounds.max.x, this.dragBounds.max.y);
      Vector3 vector3_1 = this.transform.InverseTransformPoint(parent.ScreenGlobal(0.0f, 0.0f));
      Vector3 vector3_2 = this.transform.InverseTransformPoint(parent.ScreenGlobal(1f, 1f));
      float num1 = vector3_2.x - vector3_1.x;
      float num2 = vector3_2.y - vector3_1.y;
      float num3 = vector2_2.x - vector2_1.x;
      float num4 = vector2_2.y - vector2_1.y;
      return new Vector2((float) (((double) vector3_1.x - (double) vector2_1.x) / ((double) num3 - (double) num1)), (float) (((double) vector3_1.y - (double) vector2_1.y) / ((double) num4 - (double) num2)));
    }
  }

  private void OnValidate()
  {
    this.scalingMin = Mathf.Min(this.scalingMin, this.scalingMax);
    this.scalingMax = Mathf.Max(this.scalingMin, this.scalingMax);
  }

  private void OnDrawGizmosSelected()
  {
    Vector3 center = this.transform.TransformPoint(this.dragBounds.center);
    Vector3 vector3_1 = this.transform.TransformPoint(new Vector3(this.dragBounds.max.x, this.dragBounds.max.y, 0.01f));
    Vector3 vector3_2 = this.transform.TransformPoint(new Vector3(this.dragBounds.min.x, this.dragBounds.min.y, 0.01f));
    Vector2 vector2 = new Vector2(vector3_1.x - vector3_2.x, vector3_1.y - vector3_2.y);
    Gizmos.color = Color.red;
    Vector3 size = (Vector3) vector2;
    Gizmos.DrawWireCube(center, size);
  }

  protected override void OnEnable()
  {
    base.OnEnable();
    this.Upgrade();
  }

  private void Upgrade()
  {
    Rect dragArea = this.dragArea;
    int num = this.scaling ? 1 : 0;
    if ((double) dragArea.width != 0.0)
    {
      this.dragBounds = new Bounds((Vector3) dragArea.center, (Vector3) new Vector2(dragArea.xMax - dragArea.xMin, dragArea.yMax - dragArea.yMin));
      this.dragArea = new Rect(0.0f, 0.0f, 0.0f, 0.0f);
    }
    if (num == 0)
      return;
    this.scaleMode = MadFreeDraggable.ScaleMode.Free;
    this.scaling = false;
  }

  protected override void Start()
  {
    base.Start();
    this.scaleSource = this.scaleTarget = this.transform.localScale;
    this.StartScaleMode();
  }

  private void StartScaleMode()
  {
    if (this.scaleMode != MadFreeDraggable.ScaleMode.FitToAreaWidth && this.scaleMode != MadFreeDraggable.ScaleMode.FitToAreaHeight)
      return;
    MadRootNode parent = MadTransform.FindParent<MadRootNode>(this.transform);
    Vector3 vector3;
    switch (this.scaleMode)
    {
      case MadFreeDraggable.ScaleMode.FitToAreaWidth:
        float x = this.dragBounds.size.x;
        vector3 = Vector3.one * parent.screenWidth / x;
        break;
      case MadFreeDraggable.ScaleMode.FitToAreaHeight:
        float y = this.dragBounds.size.y;
        vector3 = Vector3.one * parent.screenHeight / y;
        break;
      default:
        Debug.Log((object) ("Unknown scale mode: " + this.scaleMode.ToString()));
        vector3 = Vector3.one;
        break;
    }
    this.transform.localScale = vector3;
  }

  protected override void Update()
  {
    if (!Application.isPlaying)
      return;
    base.Update();
    this.cachedCamPos = this.cameraPos;
    this.UpdateScaling();
    this.UpdateMoving();
    if (!this.IsTouchingSingle())
    {
      this.dragging = false;
      if (this.scaleMode == MadFreeDraggable.ScaleMode.Free)
      {
        float num = this.ScaleModifier();
        if ((double) num != 0.0)
        {
          this.scaleSource = this.transform.localScale;
          this.scaleTarget += this.scaleTarget * num;
          this.scaleTarget = this.ClampLocalScale(this.scaleTarget);
          this.scaleStartTime = Time.time;
          this.MoveToLocal(this.cachedCamPos * (this.scaleTarget.x / this.scaleSource.x), this.scaleEasingType, this.scaleEasingDuration);
        }
      }
      float num1 = Time.time - this.lastTouchTime;
      if (this.moveEasing && (double) num1 < (double) this.moveEasingDuration && !this.moveAnim)
        this.MoveToLocal(this.estaminatedPos, this.moveEasingType, this.moveEasingDuration);
      else
        this.Clear();
      this.cameraPos = this.cachedCamPos;
      this.ClampPosition();
    }
    else
    {
      this.StopMoving();
      Vector2 cachedCamPos = this.cachedCamPos;
      Vector2 vector2_1 = this.TouchPosition();
      Vector2 vector2_2 = this.ApplyScreenAspect(vector2_1 - this.lastPosition) * this.virtualDistanceModifier;
      if (this.IsTouchingJustStarted())
      {
        this.lastPosition = vector2_1;
      }
      else
      {
        this.cachedCamPos = this.cachedCamPos - vector2_2;
        this.lastPosition = vector2_1;
      }
      this.RegisterDelta(this.ApplyScreenAspect(this.cachedCamPos - cachedCamPos));
      if ((double) this.dragDistance <= (double) this.deadDistance)
        return;
      this.dragging = true;
      this.cameraPos = this.cachedCamPos;
      this.ClampPosition();
    }
  }

  private void UpdateScaling()
  {
    if (this.scaleMode != MadFreeDraggable.ScaleMode.Free)
      return;
    float num = Time.time - this.scaleStartTime;
    if (this.scaleEasing && (double) num < (double) this.scaleEasingDuration)
      this.transform.localScale = this.Ease(this.scaleEasingType, this.scaleSource, this.scaleTarget, num / this.scaleEasingDuration);
    else
      this.transform.localScale = this.scaleTarget;
  }

  private void UpdateMoving()
  {
    if (!this.moveAnim)
      return;
    if ((double) this.moveAnimStartTime + (double) this.moveAnimDuration > (double) Time.time)
    {
      this.cachedCamPos = (Vector2) this.Ease(this.moveAnimEaseType, this.moveAnimStartPosition, this.moveAnimEndPosition, (Time.time - this.moveAnimStartTime) / this.moveAnimDuration);
    }
    else
    {
      this.cachedCamPos = (Vector2) this.moveAnimEndPosition;
      this.moveAnim = false;
    }
  }

  public void MoveToLocal(Vector2 position)
  {
    this.MoveToLocal(position, MadiTween.EaseType.easeInQuad, 0.0f);
  }

  public void MoveToLocal(Vector2 position, MadiTween.EaseType easeType, float time)
  {
    if ((double) time == 0.0)
    {
      this.cameraPos = MadMath.ClosestPoint(this.dragBounds, position);
      this.moveAnim = false;
    }
    else
    {
      this.moveAnimStartPosition = (Vector3) this.cachedCamPos;
      this.moveAnimEndPosition = (Vector3) position;
      this.moveAnimStartTime = Time.time;
      this.moveAnimDuration = time;
      this.moveAnimEaseType = easeType;
      this.moveAnim = true;
    }
  }

  private void StopMoving() => this.moveAnim = false;

  private void ClampPosition()
  {
    Vector2 cameraPos = this.cameraPos;
    MadRootNode parent = MadTransform.FindParent<MadRootNode>(this.transform);
    Vector2 vector2_1 = new Vector2(this.dragBounds.min.x, this.dragBounds.min.y);
    Vector2 vector2_2 = new Vector2(this.dragBounds.max.x, this.dragBounds.max.y);
    Vector3 vector3_1 = this.transform.InverseTransformPoint(parent.ScreenGlobal(0.0f, 0.0f));
    Vector3 vector3_2 = this.transform.InverseTransformPoint(parent.ScreenGlobal(1f, 1f));
    float num1 = vector3_1.x - vector2_1.x;
    float num2 = vector3_2.x - vector2_2.x;
    float num3 = vector3_2.y - vector2_2.y;
    float num4 = vector3_1.y - vector2_1.y;
    float x = this.transform.localScale.x;
    float num5 = num1 * x;
    float num6 = num2 * x;
    float num7 = num3 * x;
    float num8 = num4 * x;
    if ((double) this.dragBounds.size.x < (double) vector3_2.x - (double) vector3_1.x)
      cameraPos.x = (float) (((double) vector2_2.x + (double) vector2_1.x) / 2.0);
    else if ((double) num5 < 0.0)
      cameraPos.x -= num5;
    else if ((double) num6 > 0.0)
      cameraPos.x -= num6;
    if ((double) this.dragBounds.size.y < (double) vector3_2.y - (double) vector3_1.y)
      cameraPos.y = (float) (((double) vector2_1.y + (double) vector2_2.y) / 2.0);
    else if ((double) num8 < 0.0)
      cameraPos.y -= num8;
    else if ((double) num7 > 0.0)
      cameraPos.y -= num7;
    this.cameraPos = cameraPos;
    switch (this.scaleMode)
    {
      case MadFreeDraggable.ScaleMode.FitToAreaWidth:
        this.cameraPos = new Vector2(this.transform.position.x + this.dragBounds.center.x * this.transform.localScale.x, this.cameraPos.y);
        break;
      case MadFreeDraggable.ScaleMode.FitToAreaHeight:
        this.cameraPos = new Vector2(this.cameraPos.x, this.transform.position.y + this.dragBounds.center.y * this.transform.localScale.y);
        break;
    }
  }

  private Vector3 ClampLocalScale(Vector3 scale)
  {
    if ((double) scale.x < (double) this.scalingMin)
      return new Vector3(this.scalingMin, this.scalingMin, this.scalingMin);
    return (double) scale.x > (double) this.scalingMax ? new Vector3(this.scalingMax, this.scalingMax, this.scalingMax) : scale;
  }

  private float ScaleModifier() => Input.GetAxis("Mouse ScrollWheel");

  public enum ScaleMode
  {
    None,
    FitToAreaWidth,
    FitToAreaHeight,
    Free,
  }
}
