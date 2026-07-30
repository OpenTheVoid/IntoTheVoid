// Decompiled with JetBrains decompiler
// Type: IMapInput
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;

#nullable disable
public interface IMapInput
{
  private static List<RaycastResult> raycastResults = new List<RaycastResult>();

  bool MouseDown0();

  bool MouseUp0();

  bool MousePress0();

  Vector3 ScrollPos();

  float GetScroll();

  bool IsOverUI();

  bool IsInputInWindow();

  bool IsPlayMapDialogue();

  protected static bool IsPointerOverGameObject(Vector2 pos)
  {
    EventSystem.current.RaycastAll(new PointerEventData(EventSystem.current)
    {
      pressPosition = pos,
      position = pos
    }, IMapInput.raycastResults);
    return IMapInput.raycastResults.Where<RaycastResult>((Func<RaycastResult, bool>) (x => !x.gameObject.CompareTag("MapInputIgnoreUI"))).Any<RaycastResult>();
  }
}
