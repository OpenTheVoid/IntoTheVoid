// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.DropDownList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine.Events;

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (RectTransform))]
[AddComponentMenu("UI/Extensions/Dropdown List")]
public class DropDownList : MonoBehaviour
{
  public Color disabledTextColor;
  public List<DropDownListItem> Items;
  public bool OverrideHighlighted = true;
  private bool _isPanelActive;
  private bool _hasDrawnOnce;
  private DropDownListButton _mainButton;
  private RectTransform _rectTransform;
  private RectTransform _overlayRT;
  private RectTransform _scrollPanelRT;
  private RectTransform _scrollBarRT;
  private RectTransform _slidingAreaRT;
  private RectTransform _itemsPanelRT;
  private Canvas _canvas;
  private RectTransform _canvasRT;
  private ScrollRect _scrollRect;
  private List<DropDownListButton> _panelItems;
  private GameObject _itemTemplate;
  [SerializeField]
  private float _scrollBarWidth = 20f;
  private int _selectedIndex = -1;
  [SerializeField]
  private int _itemsToDisplay;
  public bool SelectFirstItemOnStart;
  public DropDownList.SelectionChangedEvent OnSelectionChanged;

  public DropDownListItem SelectedItem { get; private set; }

  public float ScrollBarWidth
  {
    get => this._scrollBarWidth;
    set
    {
      this._scrollBarWidth = value;
      this.RedrawPanel();
    }
  }

  public int ItemsToDisplay
  {
    get => this._itemsToDisplay;
    set
    {
      this._itemsToDisplay = value;
      this.RedrawPanel();
    }
  }

  public void Start()
  {
    this.Initialize();
    if (!this.SelectFirstItemOnStart || this.Items.Count <= 0)
      return;
    this.ToggleDropdownPanel(false);
    this.OnItemClicked(0);
  }

  private bool Initialize()
  {
    bool flag = true;
    try
    {
      this._rectTransform = this.GetComponent<RectTransform>();
      this._mainButton = new DropDownListButton(this._rectTransform.Find("MainButton").gameObject);
      this._overlayRT = this._rectTransform.Find("Overlay").GetComponent<RectTransform>();
      this._overlayRT.gameObject.SetActive(false);
      this._scrollPanelRT = this._overlayRT.Find("ScrollPanel").GetComponent<RectTransform>();
      this._scrollBarRT = this._scrollPanelRT.Find("Scrollbar").GetComponent<RectTransform>();
      this._slidingAreaRT = this._scrollBarRT.Find("SlidingArea").GetComponent<RectTransform>();
      this._itemsPanelRT = this._scrollPanelRT.Find("Items").GetComponent<RectTransform>();
      this._canvas = this.GetComponentInParent<Canvas>();
      this._canvasRT = this._canvas.GetComponent<RectTransform>();
      this._scrollRect = this._scrollPanelRT.GetComponent<ScrollRect>();
      this._scrollRect.scrollSensitivity = this._rectTransform.sizeDelta.y / 2f;
      this._scrollRect.movementType = ScrollRect.MovementType.Clamped;
      this._scrollRect.content = this._itemsPanelRT;
      this._itemTemplate = this._rectTransform.Find("ItemTemplate").gameObject;
      this._itemTemplate.SetActive(false);
    }
    catch (NullReferenceException ex)
    {
      Debug.LogException((Exception) ex);
      Debug.LogError((object) "Something is setup incorrectly with the dropdownlist component causing a Null Reference Exception");
      flag = false;
    }
    this._panelItems = new List<DropDownListButton>();
    this.RebuildPanel();
    this.RedrawPanel();
    return flag;
  }

  public void RefreshItems(params object[] list)
  {
    this.Items.Clear();
    List<DropDownListItem> collection = new List<DropDownListItem>();
    foreach (object obj in list)
    {
      switch (obj)
      {
        case DropDownListItem _:
          collection.Add((DropDownListItem) obj);
          break;
        case string _:
          collection.Add(new DropDownListItem((string) obj));
          break;
        case Sprite _:
          collection.Add(new DropDownListItem(image: (Sprite) obj));
          break;
        default:
          throw new Exception("Only ComboBoxItems, Strings, and Sprite types are allowed");
      }
    }
    this.Items.AddRange((IEnumerable<DropDownListItem>) collection);
    this.RebuildPanel();
  }

  public void AddItem(DropDownListItem item)
  {
    this.Items.Add(item);
    this.RebuildPanel();
  }

  public void AddItem(string item)
  {
    this.Items.Add(new DropDownListItem(item));
    this.RebuildPanel();
  }

  public void AddItem(Sprite item)
  {
    this.Items.Add(new DropDownListItem(image: item));
    this.RebuildPanel();
  }

  public void RemoveItem(DropDownListItem item)
  {
    this.Items.Remove(item);
    this.RebuildPanel();
  }

  public void RemoveItem(string item)
  {
    this.Items.Remove(new DropDownListItem(item));
    this.RebuildPanel();
  }

  public void RemoveItem(Sprite item)
  {
    this.Items.Remove(new DropDownListItem(image: item));
    this.RebuildPanel();
  }

  public void ResetItems()
  {
    this.Items.Clear();
    this.RebuildPanel();
  }

  private void RebuildPanel()
  {
    if (this.Items.Count == 0)
      return;
    int count = this._panelItems.Count;
    while (this._panelItems.Count < this.Items.Count)
    {
      GameObject btnObj = UnityEngine.Object.Instantiate<GameObject>(this._itemTemplate);
      btnObj.name = "Item " + count.ToString();
      btnObj.transform.SetParent((Transform) this._itemsPanelRT, false);
      this._panelItems.Add(new DropDownListButton(btnObj));
      ++count;
    }
    for (int index = 0; index < this._panelItems.Count; ++index)
    {
      if (index < this.Items.Count)
      {
        DropDownListItem item = this.Items[index];
        this._panelItems[index].txt.text = item.Caption;
        if (item.IsDisabled)
          this._panelItems[index].txt.color = this.disabledTextColor;
        if ((UnityEngine.Object) this._panelItems[index].btnImg != (UnityEngine.Object) null)
          this._panelItems[index].btnImg.sprite = (Sprite) null;
        this._panelItems[index].img.sprite = item.Image;
        this._panelItems[index].img.color = (UnityEngine.Object) item.Image == (UnityEngine.Object) null ? new Color(1f, 1f, 1f, 0.0f) : (item.IsDisabled ? new Color(1f, 1f, 1f, 0.5f) : Color.white);
        int ii = index;
        this._panelItems[index].btn.onClick.RemoveAllListeners();
        this._panelItems[index].btn.onClick.AddListener((UnityAction) (() =>
        {
          this.OnItemClicked(ii);
          if (item.OnSelect == null)
            return;
          item.OnSelect();
        }));
      }
      this._panelItems[index].gameobject.SetActive(index < this.Items.Count);
    }
  }

  private void OnItemClicked(int indx)
  {
    if (indx != this._selectedIndex && this.OnSelectionChanged != null)
      this.OnSelectionChanged.Invoke(indx);
    this._selectedIndex = indx;
    this.ToggleDropdownPanel(true);
    this.UpdateSelected();
  }

  private void UpdateSelected()
  {
    this.SelectedItem = this._selectedIndex <= -1 || this._selectedIndex >= this.Items.Count ? (DropDownListItem) null : this.Items[this._selectedIndex];
    if (this.SelectedItem == null)
      return;
    if ((UnityEngine.Object) this.SelectedItem.Image != (UnityEngine.Object) null)
    {
      this._mainButton.img.sprite = this.SelectedItem.Image;
      this._mainButton.img.color = Color.white;
    }
    else
      this._mainButton.img.sprite = (Sprite) null;
    this._mainButton.txt.text = this.SelectedItem.Caption;
    if (!this.OverrideHighlighted)
      return;
    for (int index = 0; index < this._itemsPanelRT.childCount; ++index)
      this._panelItems[index].btnImg.color = this._selectedIndex == index ? this._mainButton.btn.colors.highlightedColor : new Color(0.0f, 0.0f, 0.0f, 0.0f);
  }

  private void RedrawPanel()
  {
    float size1 = this.Items.Count > this.ItemsToDisplay ? this._scrollBarWidth : 0.0f;
    if (!this._hasDrawnOnce || this._rectTransform.sizeDelta != this._mainButton.rectTransform.sizeDelta)
    {
      this._hasDrawnOnce = true;
      this._mainButton.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, this._rectTransform.sizeDelta.x);
      this._mainButton.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, this._rectTransform.sizeDelta.y);
      this._mainButton.txt.rectTransform.offsetMax = new Vector2(4f, 0.0f);
      this._scrollPanelRT.SetParent(this.transform, true);
      this._scrollPanelRT.anchoredPosition = new Vector2(0.0f, -this._rectTransform.sizeDelta.y);
      this._overlayRT.SetParent(this._canvas.transform, false);
      this._overlayRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, this._canvasRT.sizeDelta.x);
      this._overlayRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, this._canvasRT.sizeDelta.y);
      this._overlayRT.SetParent(this.transform, true);
      this._scrollPanelRT.SetParent((Transform) this._overlayRT, true);
    }
    if (this.Items.Count < 1)
      return;
    float size2 = this._rectTransform.sizeDelta.y * (float) Mathf.Min(this._itemsToDisplay, this.Items.Count);
    this._scrollPanelRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size2);
    this._scrollPanelRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, this._rectTransform.sizeDelta.x);
    this._itemsPanelRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, (float) ((double) this._scrollPanelRT.sizeDelta.x - (double) size1 - 5.0));
    this._itemsPanelRT.anchoredPosition = new Vector2(5f, 0.0f);
    this._scrollBarRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size1);
    this._scrollBarRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size2);
    this._slidingAreaRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 0.0f);
    this._slidingAreaRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size2 - this._scrollBarRT.sizeDelta.x);
  }

  public void ToggleDropdownPanel(bool directClick)
  {
    this._overlayRT.transform.localScale = new Vector3(1f, 1f, 1f);
    this._scrollBarRT.transform.localScale = new Vector3(1f, 1f, 1f);
    this._isPanelActive = !this._isPanelActive;
    this._overlayRT.gameObject.SetActive(this._isPanelActive);
    if (this._isPanelActive)
    {
      this.transform.SetAsLastSibling();
    }
    else
    {
      int num = directClick ? 1 : 0;
    }
  }

  [Serializable]
  public class SelectionChangedEvent : UnityEvent<int>
  {
  }
}
