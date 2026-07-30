// Decompiled with JetBrains decompiler
// Type: LayerSort
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class LayerSort : MonoBehaviour
{
  public int order;

  private void Start()
  {
    Canvas component = this.GetComponent<Canvas>();
    if ((Object) component != (Object) null)
    {
      component.overrideSorting = true;
      component.sortingOrder = this.order;
    }
    else
    {
      foreach (Renderer componentsInChild in this.GetComponentsInChildren<Renderer>())
        componentsInChild.sortingOrder = this.order;
    }
  }
}
