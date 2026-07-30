// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.UI_Knob
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (Image))]
[AddComponentMenu("UI/Extensions/UI_Knob")]
public class UI_Knob : 
  Selectable,
  IPointerDownHandler,
  IEventSystemHandler,
  IPointerUpHandler,
  IPointerEnterHandler,
  IPointerExitHandler,
  IDragHandler,
  IInitializePotentialDragHandler
{
  [Tooltip("Direction of rotation CW - clockwise, CCW - counterClockwise")]
  public UI_Knob.Direction direction;
  [HideInInspector]
  public float KnobValue;
  [Tooltip("Max value of the knob, maximum RAW output value knob can reach, overrides snap step, IF set to 0 or higher than loops, max value will be set by loops")]
  public float MaxValue;
  [Tooltip("How many rotations knob can do, if higher than max value, the latter will limit max value")]
  public int Loops;
  [Tooltip("Clamp output value between 0 and 1, useful with loops > 1")]
  public bool ClampOutput01;
  [Tooltip("snap to position?")]
  public bool SnapToPosition;
  [Tooltip("Number of positions to snap")]
  public int SnapStepsPerLoop = 10;
  [Tooltip("Parent touch area to extend the touch radius")]
  public RectTransform ParentTouchMask;
  [Tooltip("Default background color of the touch mask. Defaults as transparent")]
  public Color MaskBackground = new Color(0.0f, 0.0f, 0.0f, 0.0f);
  [Space(30f)]
  public KnobFloatValueEvent OnValueChanged;
  private float _currentLoops;
  private float _previousValue;
  private float _initAngle;
  private float _currentAngle;
  private Vector2 _currentVector;
  private Quaternion _initRotation;
  private bool _canDrag;
  private bool _screenSpaceOverlay;

  protected override void Awake()
  {
    this._screenSpaceOverlay = this.GetComponentInParent<Canvas>().rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay;
  }

  protected override void Start() => this.CheckForParentTouchMask();

  private void CheckForParentTouchMask()
  {
    if (!(bool) (Object) this.ParentTouchMask)
      return;
    this.ParentTouchMask.gameObject.GetOrAddComponent<Image>().color = this.MaskBackground;
    EventTrigger orAddComponent = this.ParentTouchMask.gameObject.GetOrAddComponent<EventTrigger>();
    orAddComponent.triggers.Clear();
    EventTrigger.Entry entry1 = new EventTrigger.Entry();
    entry1.eventID = EventTriggerType.PointerDown;
    entry1.callback.AddListener((UnityAction<BaseEventData>) (data => this.OnPointerDown((PointerEventData) data)));
    orAddComponent.triggers.Add(entry1);
    EventTrigger.Entry entry2 = new EventTrigger.Entry();
    entry2.eventID = EventTriggerType.PointerUp;
    entry2.callback.AddListener((UnityAction<BaseEventData>) (data => this.OnPointerUp((PointerEventData) data)));
    orAddComponent.triggers.Add(entry2);
    EventTrigger.Entry entry3 = new EventTrigger.Entry();
    entry3.eventID = EventTriggerType.PointerEnter;
    entry3.callback.AddListener((UnityAction<BaseEventData>) (data => this.OnPointerEnter((PointerEventData) data)));
    orAddComponent.triggers.Add(entry3);
    EventTrigger.Entry entry4 = new EventTrigger.Entry();
    entry4.eventID = EventTriggerType.PointerExit;
    entry4.callback.AddListener((UnityAction<BaseEventData>) (data => this.OnPointerExit((PointerEventData) data)));
    orAddComponent.triggers.Add(entry4);
    EventTrigger.Entry entry5 = new EventTrigger.Entry();
    entry5.eventID = EventTriggerType.Drag;
    entry5.callback.AddListener((UnityAction<BaseEventData>) (data => this.OnDrag((PointerEventData) data)));
    orAddComponent.triggers.Add(entry5);
  }

  public override void OnPointerUp(PointerEventData eventData) => this._canDrag = false;

  public override void OnPointerEnter(PointerEventData eventData) => this._canDrag = true;

  public override void OnPointerExit(PointerEventData eventData) => this._canDrag = false;

  public override void OnPointerDown(PointerEventData eventData)
  {
    this._canDrag = true;
    base.OnPointerDown(eventData);
    this._initRotation = this.transform.rotation;
    this._currentVector = !this._screenSpaceOverlay ? eventData.position - (Vector2) Camera.main.WorldToScreenPoint(this.transform.position) : eventData.position - (Vector2) this.transform.position;
    this._initAngle = Mathf.Atan2(this._currentVector.y, this._currentVector.x) * 57.29578f;
  }

  public void OnDrag(PointerEventData eventData)
  {
    if (!this._canDrag)
      return;
    this._currentVector = !this._screenSpaceOverlay ? eventData.position - (Vector2) Camera.main.WorldToScreenPoint(this.transform.position) : eventData.position - (Vector2) this.transform.position;
    this._currentAngle = Mathf.Atan2(this._currentVector.y, this._currentVector.x) * 57.29578f;
    Quaternion quaternion1 = Quaternion.AngleAxis(this._currentAngle - this._initAngle, this.transform.forward);
    quaternion1.eulerAngles = new Vector3(0.0f, 0.0f, quaternion1.eulerAngles.z);
    Quaternion quaternion2 = this._initRotation * quaternion1;
    if (this.direction == UI_Knob.Direction.CW)
    {
      this.KnobValue = (float) (1.0 - (double) quaternion2.eulerAngles.z / 360.0);
      if (this.SnapToPosition)
      {
        this.SnapToPositionValue(ref this.KnobValue);
        quaternion2.eulerAngles = new Vector3(0.0f, 0.0f, (float) (360.0 - 360.0 * (double) this.KnobValue));
      }
    }
    else
    {
      this.KnobValue = quaternion2.eulerAngles.z / 360f;
      if (this.SnapToPosition)
      {
        this.SnapToPositionValue(ref this.KnobValue);
        quaternion2.eulerAngles = new Vector3(0.0f, 0.0f, 360f * this.KnobValue);
      }
    }
    this.UpdateKnobValue();
    this.transform.rotation = quaternion2;
    this.InvokeEvents(this.KnobValue + this._currentLoops);
    this._previousValue = this.KnobValue;
  }

  private void UpdateKnobValue()
  {
    if ((double) Mathf.Abs(this.KnobValue - this._previousValue) > 0.5)
    {
      if ((double) this.KnobValue < 0.5 && this.Loops > 1 && (double) this._currentLoops < (double) (this.Loops - 1))
        ++this._currentLoops;
      else if ((double) this.KnobValue > 0.5 && (double) this._currentLoops >= 1.0)
      {
        --this._currentLoops;
      }
      else
      {
        if ((double) this.KnobValue > 0.5 && (double) this._currentLoops == 0.0)
        {
          this.KnobValue = 0.0f;
          this.transform.localEulerAngles = Vector3.zero;
          this.InvokeEvents(this.KnobValue + this._currentLoops);
          return;
        }
        if ((double) this.KnobValue < 0.5 && (double) this._currentLoops == (double) (this.Loops - 1))
        {
          this.KnobValue = 1f;
          this.transform.localEulerAngles = Vector3.zero;
          this.InvokeEvents(this.KnobValue + this._currentLoops);
          return;
        }
      }
    }
    if ((double) this.MaxValue <= 0.0 || (double) this.KnobValue + (double) this._currentLoops <= (double) this.MaxValue)
      return;
    this.KnobValue = this.MaxValue;
    this.transform.localEulerAngles = new Vector3(0.0f, 0.0f, this.direction == UI_Knob.Direction.CW ? (float) (360.0 - 360.0 * (double) this.MaxValue) : 360f * this.MaxValue);
    this.InvokeEvents(this.KnobValue);
  }

  public void SetKnobValue(float value, int loops = 0)
  {
    Quaternion identity = Quaternion.identity;
    this.KnobValue = value;
    this._currentLoops = (float) loops;
    if (this.SnapToPosition)
      this.SnapToPositionValue(ref this.KnobValue);
    identity.eulerAngles = this.direction != UI_Knob.Direction.CW ? new Vector3(0.0f, 0.0f, 360f * this.KnobValue) : new Vector3(0.0f, 0.0f, (float) (360.0 - 360.0 * (double) this.KnobValue));
    this.UpdateKnobValue();
    this.transform.rotation = identity;
    this.InvokeEvents(this.KnobValue + this._currentLoops);
    this._previousValue = this.KnobValue;
  }

  private void SnapToPositionValue(ref float knobValue)
  {
    float num1 = 1f / (float) this.SnapStepsPerLoop;
    float num2 = Mathf.Round(knobValue / num1) * num1;
    knobValue = num2;
  }

  private void InvokeEvents(float value)
  {
    if (this.ClampOutput01)
      value /= (float) this.Loops;
    this.OnValueChanged.Invoke(value);
  }

  public virtual void OnInitializePotentialDrag(PointerEventData eventData)
  {
    eventData.useDragThreshold = false;
  }

  public enum Direction
  {
    CW,
    CCW,
  }
}
