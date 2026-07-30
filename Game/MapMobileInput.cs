// Decompiled with JetBrains decompiler
// Type: MapMobileInput
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MyInk;
using TPSData;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
public class MapMobileInput : IMapInput
{
  public bool MouseDown0() => Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Began;

  public bool MouseUp0() => Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Ended;

  public bool MousePress0() => Input.touchCount == 1 && Input.GetTouch(0).phase == TouchPhase.Moved;

  public float GetScroll()
  {
    if (Input.touchCount != 2)
      return 0.0f;
    Touch touch1 = Input.GetTouch(0);
    Touch touch2 = Input.GetTouch(1);
    float magnitude = (touch1.position - touch1.deltaPosition - (touch2.position - touch2.deltaPosition)).magnitude;
    return (touch1.position - touch2.position).magnitude - magnitude;
  }

  public Vector3 ScrollPos()
  {
    return Input.touchCount == 2 ? (Vector3) ((Input.GetTouch(0).position + Input.GetTouch(1).position) / 2f) : Vector3.zero;
  }

  public bool IsOverUI()
  {
    if ((Object) EventSystem.current == (Object) null)
      return false;
    foreach (Touch touch in Input.touches)
    {
      if (IMapInput.IsPointerOverGameObject(touch.position))
        return true;
    }
    return false;
  }

  public bool IsInputInWindow() => true;

  public bool IsPlayMapDialogue()
  {
    return MonoSingleton<DialogueManager>.Instance.GetIsPlaying(DialogueType.MapChat);
  }
}
