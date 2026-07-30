// Decompiled with JetBrains decompiler
// Type: ControlFreak2.Extra.ButtonPressEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace ControlFreak2.Extra;

public class ButtonPressEvent : MonoBehaviour
{
  public string buttonName = "Fire1";
  private int buttonId;
  public ButtonPressEvent.EventType eventType;
  public UnityEvent buttonEvent;

  public ButtonPressEvent() => this.buttonEvent = new UnityEvent();

  private void Update()
  {
    bool flag = false;
    switch (this.eventType)
    {
      case ButtonPressEvent.EventType.OnPress:
        flag = CF2Input.GetButtonDown(this.buttonName, ref this.buttonId);
        break;
      case ButtonPressEvent.EventType.OnRelease:
        flag = CF2Input.GetButtonUp(this.buttonName, ref this.buttonId);
        break;
      case ButtonPressEvent.EventType.WhenPressed:
        flag = CF2Input.GetButton(this.buttonName, ref this.buttonId);
        break;
    }
    if (!flag)
      return;
    this.buttonEvent.Invoke();
  }

  public enum EventType
  {
    OnPress,
    OnRelease,
    WhenPressed,
  }
}
