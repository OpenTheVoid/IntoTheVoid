// Decompiled with JetBrains decompiler
// Type: ControlFreak2.Extra.AxisEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace ControlFreak2.Extra;

public class AxisEvent : MonoBehaviour
{
  public string axisName = "Horizontal";
  [Range(0.1f, 0.9f)]
  public float axisDeadzone = 0.5f;
  private int axisId;
  private int prevAxisDir;
  public AxisEvent.EventType eventType;
  public UnityEvent positiveEvent;
  public UnityEvent negativeEvent;

  public AxisEvent()
  {
    this.positiveEvent = new UnityEvent();
    this.negativeEvent = new UnityEvent();
  }

  private void OnEnable() => this.prevAxisDir = 0;

  private void Update()
  {
    float axisRaw = CF2Input.GetAxisRaw(this.axisName, ref this.axisId);
    int num = (double) Mathf.Abs(axisRaw) > (double) this.axisDeadzone ? ((double) axisRaw > 0.0 ? 1 : -1) : 0;
    switch (this.eventType)
    {
      case AxisEvent.EventType.OnPress:
        if (num != 0 && this.prevAxisDir != num)
        {
          (num > 0 ? this.positiveEvent : this.negativeEvent).Invoke();
          break;
        }
        break;
      case AxisEvent.EventType.OnRelease:
        if (this.prevAxisDir != 0 && num != this.prevAxisDir)
        {
          (this.prevAxisDir > 0 ? this.positiveEvent : this.negativeEvent).Invoke();
          break;
        }
        break;
      case AxisEvent.EventType.WhenPressed:
        if (num != 0)
        {
          (num > 0 ? this.positiveEvent : this.negativeEvent).Invoke();
          break;
        }
        break;
    }
    this.prevAxisDir = num;
  }

  public enum EventType
  {
    OnPress,
    OnRelease,
    WhenPressed,
  }
}
