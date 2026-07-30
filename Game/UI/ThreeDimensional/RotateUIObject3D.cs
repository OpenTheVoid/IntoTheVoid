// Decompiled with JetBrains decompiler
// Type: UI.ThreeDimensional.RotateUIObject3D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
namespace UI.ThreeDimensional;

[RequireComponent(typeof (UIObject3D))]
[AddComponentMenu("UI/UIObject3D/Rotate UIObject3D")]
public class RotateUIObject3D : MonoBehaviour
{
  public RotateUIObject3D.eRotationMode RotationMode;
  public bool RotateX;
  public float RotateXSpeed = 45f;
  public bool RotateY = true;
  public float RotateYSpeed = 45f;
  public bool RotateZ;
  public float RotateZSpeed = 45f;
  public float snapbackTime = 0.25f;
  private UIObject3D UIObject3D;
  private bool mouseIsOver;
  private Vector3 initialRotation = Vector3.zero;
  private EventTrigger _eventTrigger;
  private float timeSinceLastUpdate;

  private EventTrigger eventTrigger
  {
    get
    {
      if ((Object) this._eventTrigger == (Object) null)
        this._eventTrigger = this.GetComponent<EventTrigger>() ?? this.gameObject.AddComponent<EventTrigger>();
      return this._eventTrigger;
    }
  }

  private void Awake()
  {
    this.UIObject3D = this.GetComponent<UIObject3D>();
    this.initialRotation = UIObject3DUtilities.NormalizeRotation(this.UIObject3D.TargetRotation);
    this.SetupEvents();
  }

  private void Update()
  {
    this.timeSinceLastUpdate += Time.deltaTime;
    if (this.UIObject3D.limitFrameRate && (double) this.timeSinceLastUpdate < (double) this.UIObject3D.timeBetweenFrames)
      return;
    switch (this.RotationMode)
    {
      case RotateUIObject3D.eRotationMode.Constant:
        this.UpdateRotation();
        break;
      case RotateUIObject3D.eRotationMode.WhenMouseIsOver:
      case RotateUIObject3D.eRotationMode.WhenMouseIsOverThenSnapBack:
        if (!this.mouseIsOver)
          break;
        this.UpdateRotation();
        break;
    }
  }

  private void UpdateRotation()
  {
    UIObject3D uiObject3D = this.UIObject3D;
    uiObject3D.TargetRotation = uiObject3D.TargetRotation + new Vector3(this.RotateX ? this.RotateXSpeed * this.timeSinceLastUpdate : 0.0f, this.RotateY ? this.RotateYSpeed * this.timeSinceLastUpdate : 0.0f, this.RotateZ ? this.RotateZSpeed * this.timeSinceLastUpdate : 0.0f);
    this.timeSinceLastUpdate = 0.0f;
  }

  private void SetupEvents()
  {
    EventTrigger.Entry entry1 = new EventTrigger.Entry()
    {
      eventID = EventTriggerType.PointerEnter
    };
    EventTrigger.Entry entry2 = new EventTrigger.Entry()
    {
      eventID = EventTriggerType.PointerExit
    };
    entry1.callback.AddListener((UnityAction<BaseEventData>) (e => this.OnPointerEnter()));
    entry2.callback.AddListener((UnityAction<BaseEventData>) (e => this.OnPointerExit()));
    this.eventTrigger.triggers.Add(entry1);
    this.eventTrigger.triggers.Add(entry2);
  }

  private void OnPointerEnter() => this.mouseIsOver = true;

  private void OnPointerExit()
  {
    this.mouseIsOver = false;
    if (this.RotationMode != RotateUIObject3D.eRotationMode.WhenMouseIsOverThenSnapBack)
      return;
    this.StartCoroutine(this.SnapBack(this.snapbackTime));
  }

  private IEnumerator SnapBack(float time)
  {
    float timeStarted = Time.time;
    float percentageComplete = 0.0f;
    Vector3 snapStartRotation = UIObject3DUtilities.NormalizeRotation(this.UIObject3D.TargetRotation);
    float desiredX = (double) Mathf.Abs(snapStartRotation.x - this.initialRotation.x) >= 180.0 ? this.initialRotation.x - 180f : this.initialRotation.x;
    float desiredY = (double) Mathf.Abs(snapStartRotation.y - this.initialRotation.y) >= 180.0 ? this.initialRotation.y - 180f : this.initialRotation.y;
    float desiredZ = (double) Mathf.Abs(snapStartRotation.z - this.initialRotation.z) >= 180.0 ? this.initialRotation.z - 180f : this.initialRotation.z;
    while ((double) percentageComplete < 1.0)
    {
      this.UIObject3D.TargetRotation = new Vector3(this.RotateX ? Mathf.Lerp(snapStartRotation.x, desiredX, percentageComplete) : desiredX, this.RotateY ? Mathf.Lerp(snapStartRotation.y, desiredY, percentageComplete) : desiredY, this.RotateZ ? Mathf.Lerp(snapStartRotation.z, desiredZ, percentageComplete) : desiredZ);
      percentageComplete = (Time.time - timeStarted) / time;
      yield return (object) null;
    }
    this.UIObject3D.TargetRotation = this.initialRotation;
  }

  private void OnValidate() => this.eventTrigger.enabled = this.RotationMode != 0;

  public enum eRotationMode
  {
    Constant,
    WhenMouseIsOver,
    WhenMouseIsOverThenSnapBack,
  }
}
