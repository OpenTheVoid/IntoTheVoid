// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.UIScrollToSelectionXY
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/UI ScrollTo Selection XY")]
[RequireComponent(typeof (ScrollRect))]
public class UIScrollToSelectionXY : MonoBehaviour
{
  public float scrollSpeed = 10f;
  [SerializeField]
  private RectTransform layoutListGroup;
  private RectTransform targetScrollObject;
  private bool scrollToSelection = true;
  private RectTransform scrollWindow;
  private ScrollRect targetScrollRect;

  private void Start()
  {
    this.targetScrollRect = this.GetComponent<ScrollRect>();
    this.scrollWindow = this.targetScrollRect.GetComponent<RectTransform>();
  }

  private void Update() => this.ScrollRectToLevelSelection();

  private void ScrollRectToLevelSelection()
  {
    EventSystem current = EventSystem.current;
    if (((Object) this.targetScrollRect == (Object) null || (Object) this.layoutListGroup == (Object) null ? 1 : ((Object) this.scrollWindow == (Object) null ? 1 : 0)) != 0)
      return;
    RectTransform component = (Object) current.currentSelectedGameObject != (Object) null ? current.currentSelectedGameObject.GetComponent<RectTransform>() : (RectTransform) null;
    if ((Object) component != (Object) this.targetScrollObject)
      this.scrollToSelection = true;
    if (((Object) component == (Object) null ? 1 : (!this.scrollToSelection ? 1 : 0)) != 0 || (Object) component.transform.parent != (Object) this.layoutListGroup.transform)
      return;
    bool flag1 = false;
    bool flag2 = false;
    if (this.targetScrollRect.vertical)
    {
      float f = (float) ((double) this.layoutListGroup.anchoredPosition.y - (double) -component.anchoredPosition.y);
      this.targetScrollRect.verticalNormalizedPosition += f / this.layoutListGroup.sizeDelta.y * Time.deltaTime * this.scrollSpeed;
      flag2 = (double) Mathf.Abs(f) < 2.0;
    }
    if (this.targetScrollRect.horizontal)
    {
      float f = (float) ((double) this.layoutListGroup.anchoredPosition.x - (double) -component.anchoredPosition.x);
      this.targetScrollRect.horizontalNormalizedPosition += f / this.layoutListGroup.sizeDelta.x * Time.deltaTime * this.scrollSpeed;
      flag1 = (double) Mathf.Abs(f) < 2.0;
    }
    if (flag1 & flag2)
      this.scrollToSelection = false;
    this.targetScrollObject = component;
  }
}
