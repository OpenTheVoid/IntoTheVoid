// Decompiled with JetBrains decompiler
// Type: ControlFreak2.TouchMarkerGUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace ControlFreak2;

public class TouchMarkerGUI : MonoBehaviour
{
  public Texture2D fingerMarker;
  public Texture2D pinchHintMarker;
  public Texture2D twistHintMarker;
  public static TouchMarkerGUI mInst;

  private void OnEnable() => TouchMarkerGUI.mInst = this;

  private void OnDisable()
  {
    if (!((Object) TouchMarkerGUI.mInst == (Object) this))
      return;
    TouchMarkerGUI.mInst = (TouchMarkerGUI) null;
  }

  private void OnGUI()
  {
    if ((Object) CF2Input.activeRig == (Object) null)
      return;
    List<TouchControl> touchControls = CF2Input.activeRig.GetTouchControls();
    for (int index = 0; index < touchControls.Count; ++index)
    {
      SuperTouchZone superTouchZone = touchControls[index] as SuperTouchZone;
      if ((Object) superTouchZone != (Object) null)
        superTouchZone.DrawMarkerGUI();
    }
  }
}
