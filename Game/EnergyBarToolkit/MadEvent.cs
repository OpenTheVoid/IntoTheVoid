// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadEvent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

public class MadEvent : MonoBehaviour
{
  public MadEvent.EventType eventType;
  public string message;
  public GameObject messageReceiver;

  private void Start()
  {
    MadSprite component = this.GetComponent<MadSprite>();
    if ((Object) component == (Object) null)
    {
      Debug.LogError((object) "This component must be attached along with MadSprite component!");
    }
    else
    {
      switch (this.eventType)
      {
        case MadEvent.EventType.OnMouseEnter:
          component.onMouseEnter += (MadSprite.Action) (s => this.Invoke());
          break;
        case MadEvent.EventType.OnMouseExit:
          component.onMouseExit += (MadSprite.Action) (s => this.Invoke());
          break;
        case MadEvent.EventType.OnMouseDown:
          component.onMouseDown += (MadSprite.Action) (s => this.Invoke());
          break;
        case MadEvent.EventType.OnMouseUp:
          component.onMouseUp += (MadSprite.Action) (s => this.Invoke());
          break;
        case MadEvent.EventType.OnTap:
          component.onTap += (MadSprite.Action) (s => this.Invoke());
          break;
        case MadEvent.EventType.OnFocusGain:
          component.onFocus += (MadSprite.Action) (s => this.Invoke());
          break;
        case MadEvent.EventType.OnFocusLost:
          component.onFocusLost += (MadSprite.Action) (s => this.Invoke());
          break;
        default:
          Debug.LogError((object) ("Unknown event type: " + this.eventType.ToString()));
          break;
      }
    }
  }

  private void Invoke()
  {
    if ((Object) this.messageReceiver != (Object) null)
      this.messageReceiver.SendMessage(this.message);
    else
      this.SendMessage(this.message);
  }

  public enum EventType
  {
    OnMouseEnter,
    OnMouseExit,
    OnMouseDown,
    OnMouseUp,
    OnTap,
    OnFocusGain,
    OnFocusLost,
  }
}
