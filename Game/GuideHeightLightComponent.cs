// Decompiled with JetBrains decompiler
// Type: GuideHeightLightComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class GuideHeightLightComponent : MonoBehaviour
{
  public int order = 1;
  private GuideHeightLightComponent.GuideChangeData status;
  private bool RunGuide;

  private void OnEnable() => this.RunGuide = true;

  public void ClearGuide()
  {
    Canvas component1 = this.gameObject.GetComponent<Canvas>();
    GraphicRaycaster component2 = this.gameObject.GetComponent<GraphicRaycaster>();
    if ((Object) component2 != (Object) null && this.status.isCreateGraphic)
      Object.Destroy((Object) component2);
    if ((Object) component1 != (Object) null && this.status.isCreateCanvas)
    {
      Object.Destroy((Object) component1);
    }
    else
    {
      if (!((Object) component1 != (Object) null))
        return;
      component1.overrideSorting = this.status.OldOverrideSorting;
      component1.sortingOrder = this.status.OldSortingOrder;
      component1.sortingLayerName = this.status.oldSortingLayerName;
    }
  }

  public void SetHeightLight()
  {
    Canvas canvas = this.GetComponent<Canvas>();
    GraphicRaycaster component = this.GetComponent<GraphicRaycaster>();
    if ((Object) canvas == (Object) null)
    {
      canvas = this.gameObject.AddComponent<Canvas>();
      this.status.isCreateCanvas = true;
    }
    if ((Object) component == (Object) null)
    {
      this.gameObject.AddComponent<GraphicRaycaster>();
      this.status.isCreateGraphic = true;
    }
    this.status.OldOverrideSorting = canvas.overrideSorting;
    this.status.OldSortingOrder = canvas.sortingOrder;
    this.status.oldSortingLayerName = canvas.sortingLayerName;
    canvas.overrideSorting = true;
    canvas.sortingOrder = this.order;
    canvas.sortingLayerName = "Guide";
  }

  private void Update()
  {
    if (!this.RunGuide)
      return;
    this.RunGuide = false;
    this.SetHeightLight();
  }

  protected struct GuideChangeData
  {
    public bool isCreateCanvas;
    public bool isCreateGraphic;
    public string oldSortingLayerName;
    public int OldSortingOrder;
    public bool OldOverrideSorting;
  }
}
