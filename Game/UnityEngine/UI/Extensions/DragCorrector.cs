// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.DragCorrector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (EventSystem))]
[AddComponentMenu("UI/Extensions/DragCorrector")]
public class DragCorrector : MonoBehaviour
{
  public int baseTH = 6;
  public int basePPI = 210;
  public int dragTH;

  private void Start()
  {
    this.dragTH = this.baseTH * (int) Screen.dpi / this.basePPI;
    EventSystem component = this.GetComponent<EventSystem>();
    if (!(bool) (Object) component)
      return;
    component.pixelDragThreshold = this.dragTH;
  }
}
