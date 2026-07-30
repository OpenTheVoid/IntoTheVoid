// Decompiled with JetBrains decompiler
// Type: ControlFreak2.Extra.KeyPressEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;

#nullable disable
namespace ControlFreak2.Extra;

public class KeyPressEvent : MonoBehaviour
{
  public KeyCode keyCode;
  public KeyPressEvent.EventType eventType;
  public UnityEvent keyEvent;

  public KeyPressEvent() => this.keyEvent = new UnityEvent();

  private void Update()
  {
    bool flag = false;
    switch (this.eventType)
    {
      case KeyPressEvent.EventType.OnPress:
        flag = CF2Input.GetKeyDown(this.keyCode);
        break;
      case KeyPressEvent.EventType.OnRelease:
        flag = CF2Input.GetKeyUp(this.keyCode);
        break;
      case KeyPressEvent.EventType.WhenPressed:
        flag = CF2Input.GetKey(this.keyCode);
        break;
    }
    if (!flag)
      return;
    this.keyEvent.Invoke();
  }

  public enum EventType
  {
    OnPress,
    OnRelease,
    WhenPressed,
  }
}
