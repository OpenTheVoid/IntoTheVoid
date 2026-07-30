// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadPlayAudioClip
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

public class MadPlayAudioClip : MonoBehaviour
{
  public MadPlayAudioClip.EventType eventType;
  public AudioClip audioClip;
  public float volume = 1f;
  public bool playIfInvisible;

  private void OnEnable()
  {
    MadSprite component = this.GetComponent<MadSprite>();
    if ((UnityEngine.Object) component == (UnityEngine.Object) null)
    {
      Debug.LogError((object) "This component requires MadSprite!");
    }
    else
    {
      switch (this.eventType)
      {
        case MadPlayAudioClip.EventType.OnMouseEnter:
          component.onMouseEnter += new MadSprite.Action(this.Invoke);
          break;
        case MadPlayAudioClip.EventType.OnMouseExit:
          component.onMouseExit += new MadSprite.Action(this.Invoke);
          break;
        case MadPlayAudioClip.EventType.OnMouseDown:
          component.onMouseDown += new MadSprite.Action(this.Invoke);
          break;
        case MadPlayAudioClip.EventType.OnMouseUp:
          component.onMouseUp += new MadSprite.Action(this.Invoke);
          break;
        case MadPlayAudioClip.EventType.OnTouchEnter:
          component.onTouchEnter += new MadSprite.Action(this.Invoke);
          break;
        case MadPlayAudioClip.EventType.OnTouchExit:
          component.onTouchExit += new MadSprite.Action(this.Invoke);
          break;
        case MadPlayAudioClip.EventType.OnFocus:
          component.onFocus += new MadSprite.Action(this.Invoke);
          break;
        case MadPlayAudioClip.EventType.OnFocusLost:
          component.onFocusLost += new MadSprite.Action(this.Invoke);
          break;
        default:
          throw new ArgumentOutOfRangeException();
      }
    }
  }

  private void Invoke(MadSprite sprite)
  {
    if (!sprite.visible && !this.playIfInvisible)
      return;
    Camera camera = Camera.main;
    if ((UnityEngine.Object) camera == (UnityEngine.Object) null)
      camera = UnityEngine.Object.FindObjectOfType(typeof (Camera)) as Camera;
    AudioSource.PlayClipAtPoint(this.audioClip, camera.transform.position, this.volume);
  }

  public enum EventType
  {
    OnMouseEnter,
    OnMouseExit,
    OnMouseDown,
    OnMouseUp,
    OnTouchEnter,
    OnTouchExit,
    OnFocus,
    OnFocusLost,
  }
}
