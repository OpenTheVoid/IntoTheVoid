// Decompiled with JetBrains decompiler
// Type: MapPCInput
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using MyInk;
using TPSData;
using UnityEngine;

#nullable disable
public class MapPCInput : IMapInput
{
  public bool MouseDown0() => Input.GetMouseButtonDown(0);

  public bool MouseUp0() => Input.GetMouseButtonUp(0);

  public bool MousePress0() => Input.GetMouseButton(0);

  public Vector3 ScrollPos() => Input.mousePosition;

  public float GetScroll() => Input.GetAxis("Mouse ScrollWheel");

  public bool IsOverUI() => IMapInput.IsPointerOverGameObject((Vector2) Input.mousePosition);

  public bool IsInputInWindow()
  {
    Vector3 mousePosition = Input.mousePosition;
    return (double) mousePosition.x >= 0.0 && (double) mousePosition.y >= 0.0 && (double) mousePosition.x <= (double) Screen.width && (double) mousePosition.y <= (double) Screen.height;
  }

  public bool IsPlayMapDialogue()
  {
    return MonoSingleton<DialogueManager>.Instance.GetIsPlaying(DialogueType.MapChat);
  }
}
