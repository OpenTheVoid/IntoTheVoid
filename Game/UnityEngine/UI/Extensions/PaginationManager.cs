// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.PaginationManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Linq;
using UnityEngine.Events;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Pagination Manager")]
public class PaginationManager : ToggleGroup
{
  private List<Toggle> m_PaginationChildren;
  [SerializeField]
  private ScrollSnapBase scrollSnap;
  private bool isAClick;

  public int CurrentPage => this.scrollSnap.CurrentPage;

  protected PaginationManager()
  {
  }

  protected override void Start()
  {
    base.Start();
    if ((Object) this.scrollSnap == (Object) null)
    {
      Debug.LogError((object) "A ScrollSnap script must be attached");
    }
    else
    {
      if ((bool) (Object) this.scrollSnap.Pagination)
        this.scrollSnap.Pagination = (GameObject) null;
      this.scrollSnap.OnSelectionPageChangedEvent.AddListener(new UnityAction<int>(this.SetToggleGraphics));
      this.scrollSnap.OnSelectionChangeEndEvent.AddListener(new UnityAction<int>(this.OnPageChangeEnd));
      this.ResetPaginationChildren();
    }
  }

  public void ResetPaginationChildren()
  {
    this.m_PaginationChildren = ((IEnumerable<Toggle>) this.GetComponentsInChildren<Toggle>()).ToList<Toggle>();
    for (int index = 0; index < this.m_PaginationChildren.Count; ++index)
    {
      this.m_PaginationChildren[index].onValueChanged.AddListener(new UnityAction<bool>(this.ToggleClick));
      this.m_PaginationChildren[index].group = (ToggleGroup) this;
      this.m_PaginationChildren[index].isOn = false;
    }
    this.SetToggleGraphics(this.CurrentPage);
    if (this.m_PaginationChildren.Count == this.scrollSnap._scroll_rect.content.childCount)
      return;
    Debug.LogWarning((object) "Uneven pagination icon to page count");
  }

  public void GoToScreen(int pageNo) => this.scrollSnap.GoToScreen(pageNo);

  private void ToggleClick(Toggle target)
  {
    if (target.isOn)
      return;
    this.isAClick = true;
    this.GoToScreen(this.m_PaginationChildren.IndexOf(target));
  }

  private void ToggleClick(bool toggle)
  {
    if (!toggle)
      return;
    for (int index = 0; index < this.m_PaginationChildren.Count; ++index)
    {
      if (this.m_PaginationChildren[index].isOn && !this.scrollSnap._suspendEvents)
      {
        this.GoToScreen(index);
        break;
      }
    }
  }

  private void ToggleClick(int target)
  {
    this.isAClick = true;
    this.GoToScreen(target);
  }

  private void SetToggleGraphics(int pageNo)
  {
    if (this.isAClick)
      return;
    this.m_PaginationChildren[pageNo].isOn = true;
  }

  private void OnPageChangeEnd(int pageNo) => this.isAClick = false;
}
