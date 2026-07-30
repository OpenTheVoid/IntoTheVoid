// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadDraggable
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

[ExecuteInEditMode]
public class MadDraggable : MadNode
{
  public MadiTween.EaseType moveEasingType = MadiTween.EaseType.easeOutQuad;
  public float moveEasingDuration = 0.5f;
  protected Vector2 lastPosition;
  protected Vector2 inertiaForce = Vector2.zero;
  private LinkedList<Vector2> lastDeltas = new LinkedList<Vector2>();
  private int lastDeltasCount = 5;
  protected float dragDistance;
  public float deadDistance = 50f;
  protected Vector2 cachedCamPos;
  protected Vector2 estaminatedPos;
  private Touch? singleTouch;
  private bool singleTouchEnded;
  protected List<Touch> multiTouches = new List<Touch>();
  protected MadRootNode root;
  [SerializeField]
  private MadDraggable.DragMode dragMode = MadDraggable.DragMode.DragStop;
  [SerializeField]
  private Rect freeDragArea = new Rect(-200f, -200f, 400f, 400f);
  [SerializeField]
  private bool allowScaling;
  [SerializeField]
  private float scaleMax = 2f;
  [SerializeField]
  private float scaleMin = 0.25f;
  private bool addInteriaForce;

  protected float lastTouchTime { get; set; }

  protected Vector2 lastTouchCameraPos { get; set; }

  public bool dragging { get; protected set; }

  protected Vector2 cameraPos
  {
    get => -this.transform.localPosition;
    set => this.transform.localPosition = -value;
  }

  public virtual Vector2 progress => throw new NotImplementedException();

  protected virtual void OnEnable()
  {
    this.Upgrade();
    if ((double) Time.timeScale != 0.0)
      return;
    Debug.LogWarning((object) "Level selector may not work when Time.timeScale == 0. Setting it to 1.");
    Time.timeScale = 1f;
  }

  private void Upgrade()
  {
    if (!(this.GetType() == typeof (MadDraggable)))
      return;
    Debug.Log((object) "Upgrading Draggable object... Please save your scene afterwards.");
    switch (this.dragMode)
    {
      case MadDraggable.DragMode.Free:
        MadFreeDraggable madFreeDraggable = this.gameObject.AddComponent<MadFreeDraggable>();
        madFreeDraggable.dragArea = this.freeDragArea;
        madFreeDraggable.scaling = this.allowScaling;
        madFreeDraggable.scalingMax = this.scaleMax;
        madFreeDraggable.scalingMin = this.scaleMin;
        break;
      case MadDraggable.DragMode.DragStop:
        this.gameObject.AddComponent<MadDragStopDraggable>();
        break;
    }
    UnityEngine.Object.DestroyImmediate((UnityEngine.Object) this);
  }

  protected virtual void Start()
  {
    this.root = MadTransform.FindParent<MadRootNode>(this.transform);
    this.cachedCamPos = this.cameraPos;
    this.lastTouchTime = -1000f;
  }

  protected virtual void Update()
  {
    this.UpdateTouchClassification();
    if (this.IsTouchingSingle())
      this.addInteriaForce = true;
    else
      this.addInteriaForce = false;
  }

  protected virtual void FixedUpdate()
  {
    if (!this.addInteriaForce)
      return;
    this.ComputeInertiaForce();
  }

  protected virtual void LateUpdate()
  {
    if (!this.IsTouchingSingle())
      return;
    this.lastTouchTime = Time.time;
    this.lastTouchCameraPos = this.cameraPos;
  }

  private void UpdateTouchClassification()
  {
    this.singleTouchEnded = false;
    foreach (Touch touch in Input.touches)
    {
      switch (touch.phase)
      {
        case TouchPhase.Began:
          if (!this.singleTouch.HasValue && this.multiTouches.Count == 0)
          {
            this.singleTouch = new Touch?(touch);
            break;
          }
          if (this.singleTouch.HasValue)
            this.multiTouches.Add(this.singleTouch.Value);
          this.multiTouches.Add(touch);
          this.singleTouch = new Touch?();
          break;
        case TouchPhase.Ended:
        case TouchPhase.Canceled:
          if (this.singleTouch.HasValue)
            this.singleTouch = new Touch?();
          else
            this.multiTouches.Clear();
          this.singleTouchEnded = true;
          break;
        default:
          if (this.singleTouch.HasValue && this.singleTouch.Value.fingerId == touch.fingerId)
          {
            this.singleTouch = new Touch?(touch);
            break;
          }
          for (int index = 0; index < this.multiTouches.Count; ++index)
          {
            if (this.multiTouches[index].fingerId == touch.fingerId)
              this.multiTouches[index] = touch;
          }
          break;
      }
    }
  }

  protected bool IsTouchingSingle() => Input.GetMouseButton(0);

  protected bool IsTouchingJustStarted() => Input.GetMouseButtonDown(0);

  protected bool IsTouchingJustEnded() => Input.GetMouseButtonUp(0);

  protected Vector2 TouchPosition()
  {
    MadDebug.Assert(this.IsTouchingSingle(), "Not touching anything");
    return (Vector2) Input.mousePosition;
  }

  protected void RegisterDelta(Vector2 delta)
  {
    this.lastDeltas.AddLast(delta / Time.deltaTime);
    this.dragDistance += delta.magnitude;
    if (this.lastDeltas.Count <= this.lastDeltasCount)
      return;
    this.lastDeltas.RemoveFirst();
  }

  protected Vector2 ApplyScreenAspect(Vector2 delta)
  {
    float num1 = this.root.screenWidth / (float) Screen.width;
    float num2 = this.root.screenHeight / (float) Screen.height;
    delta.x *= num1;
    delta.y *= num2;
    return delta;
  }

  protected void Clear()
  {
    this.lastDeltas.Clear();
    this.dragDistance = 0.0f;
    this.inertiaForce = (Vector2) Vector3.zero;
    this.estaminatedPos = this.cameraPos;
  }

  private void ComputeInertiaForce()
  {
    if (this.lastDeltas.Count > 0)
    {
      this.inertiaForce = Vector2.zero;
      foreach (Vector2 lastDelta in this.lastDeltas)
        this.inertiaForce += lastDelta;
      this.inertiaForce /= (float) this.lastDeltas.Count;
    }
    this.estaminatedPos = this.cameraPos + this.inertiaForce * 0.12f;
  }

  protected Vector2 Ease(MadiTween.EaseType type, Vector2 start, Vector2 end, float percentage)
  {
    MadiTween.EasingFunction easingFunction = MadiTween.GetEasingFunction(type);
    return new Vector2(easingFunction(start.x, end.x, percentage), easingFunction(start.y, end.y, percentage));
  }

  protected Vector3 Ease(MadiTween.EaseType type, Vector3 start, Vector3 end, float percentage)
  {
    MadiTween.EasingFunction easingFunction = MadiTween.GetEasingFunction(type);
    return new Vector3(easingFunction(start.x, end.x, percentage), easingFunction(start.y, end.y, percentage), easingFunction(start.z, end.z, percentage));
  }

  private enum DragMode
  {
    Free,
    DragStop,
  }
}
