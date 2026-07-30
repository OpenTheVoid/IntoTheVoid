// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.ComboBox
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine.Events;

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (RectTransform))]
[AddComponentMenu("UI/Extensions/ComboBox")]
public class ComboBox : MonoBehaviour
{
  public Color disabledTextColor;
  public List<string> AvailableOptions;
  [SerializeField]
  private float _scrollBarWidth = 20f;
  [SerializeField]
  private int _itemsToDisplay;
  [SerializeField]
  private bool _sortItems = true;
  public ComboBox.SelectionChangedEvent OnSelectionChanged;
  private bool _isPanelActive;
  private bool _hasDrawnOnce;
  private InputField _mainInput;
  private RectTransform _inputRT;
  private RectTransform _rectTransform;
  private RectTransform _overlayRT;
  private RectTransform _scrollPanelRT;
  private RectTransform _scrollBarRT;
  private RectTransform _slidingAreaRT;
  private RectTransform _itemsPanelRT;
  private Canvas _canvas;
  private RectTransform _canvasRT;
  private ScrollRect _scrollRect;
  private List<string> _panelItems;
  private Dictionary<string, GameObject> panelObjects;
  private GameObject itemTemplate;

  public DropDownListItem SelectedItem { get; private set; }

  public string Text { get; private set; }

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

  public void Awake() => this.Initialize();

  private bool Initialize()
  {
    bool flag = true;
    try
    {
      this._rectTransform = this.GetComponent<RectTransform>();
      this._inputRT = this._rectTransform.Find("InputField").GetComponent<RectTransform>();
      this._mainInput = this._inputRT.GetComponent<InputField>();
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
      this.itemTemplate = this._rectTransform.Find("ItemTemplate").gameObject;
      this.itemTemplate.SetActive(false);
    }
    catch (NullReferenceException ex)
    {
      Debug.LogException((Exception) ex);
      Debug.LogError((object) "Something is setup incorrectly with the dropdownlist component causing a Null Reference Exception");
      flag = false;
    }
    this.panelObjects = new Dictionary<string, GameObject>();
    this._panelItems = this.AvailableOptions.ToList<string>();
    this.RebuildPanel();
    return flag;
  }

  public void AddItem(string item)
  {
    this.AvailableOptions.Add(item);
    this.RebuildPanel();
  }

  public void RemoveItem(string item)
  {
    this.AvailableOptions.Remove(item);
    this.RebuildPanel();
  }

  public void SetAvailableOptions(List<string> newOptions)
  {
    this.AvailableOptions.Clear();
    this.AvailableOptions = newOptions;
    this.RebuildPanel();
  }

  public void SetAvailableOptions(string[] newOptions)
  {
    this.AvailableOptions.Clear();
    for (int index = 0; index < newOptions.Length; ++index)
      this.AvailableOptions.Add(newOptions[index]);
    this.RebuildPanel();
  }

  public void ResetItems()
  {
    this.AvailableOptions.Clear();
    this.RebuildPanel();
  }

  private void RebuildPanel()
  {
    this._panelItems.Clear();
    foreach (string availableOption in this.AvailableOptions)
      this._panelItems.Add(availableOption.ToLower());
    if (this._sortItems)
      this._panelItems.Sort();
    List<GameObject> gameObjectList = new List<GameObject>((IEnumerable<GameObject>) this.panelObjects.Values);
    this.panelObjects.Clear();
    int num = 0;
    while (gameObjectList.Count < this.AvailableOptions.Count)
    {
      GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.itemTemplate);
      gameObject.name = "Item " + num.ToString();
      gameObject.transform.SetParent((Transform) this._itemsPanelRT, false);
      gameObjectList.Add(gameObject);
      ++num;
    }
    for (int index = 0; index < gameObjectList.Count; ++index)
    {
      gameObjectList[index].SetActive(index <= this.AvailableOptions.Count);
      if (index < this.AvailableOptions.Count)
      {
        gameObjectList[index].name = $"Item {index.ToString()} {this._panelItems[index]}";
        gameObjectList[index].transform.Find("Text").GetComponent<UnityEngine.UI.Text>().text = this._panelItems[index];
        Button component = gameObjectList[index].GetComponent<Button>();
        component.onClick.RemoveAllListeners();
        string textOfItem = this._panelItems[index];
        component.onClick.AddListener((UnityAction) (() => this.OnItemClicked(textOfItem)));
        this.panelObjects[this._panelItems[index]] = gameObjectList[index];
      }
    }
  }

  private void OnItemClicked(string item)
  {
    this.Text = item;
    this._mainInput.text = this.Text;
    this.ToggleDropdownPanel(true);
  }

  private void RedrawPanel()
  {
    float size1 = this._panelItems.Count > this.ItemsToDisplay ? this._scrollBarWidth : 0.0f;
    this._scrollBarRT.gameObject.SetActive(this._panelItems.Count > this.ItemsToDisplay);
    if (!this._hasDrawnOnce || this._rectTransform.sizeDelta != this._inputRT.sizeDelta)
    {
      this._hasDrawnOnce = true;
      this._inputRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, this._rectTransform.sizeDelta.x);
      this._inputRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, this._rectTransform.sizeDelta.y);
      this._scrollPanelRT.SetParent(this.transform, true);
      this._scrollPanelRT.anchoredPosition = new Vector2(0.0f, -this._rectTransform.sizeDelta.y);
      this._overlayRT.SetParent(this._canvas.transform, false);
      this._overlayRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, this._canvasRT.sizeDelta.x);
      this._overlayRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, this._canvasRT.sizeDelta.y);
      this._overlayRT.SetParent(this.transform, true);
      this._scrollPanelRT.SetParent((Transform) this._overlayRT, true);
    }
    if (this._panelItems.Count < 1)
      return;
    float size2 = this._rectTransform.sizeDelta.y * (float) Mathf.Min(this._itemsToDisplay, this._panelItems.Count);
    this._scrollPanelRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size2);
    this._scrollPanelRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, this._rectTransform.sizeDelta.x);
    this._itemsPanelRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, (float) ((double) this._scrollPanelRT.sizeDelta.x - (double) size1 - 5.0));
    this._itemsPanelRT.anchoredPosition = new Vector2(5f, 0.0f);
    this._scrollBarRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, size1);
    this._scrollBarRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size2);
    this._slidingAreaRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 0.0f);
    this._slidingAreaRT.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, size2 - this._scrollBarRT.sizeDelta.x);
  }

  public void OnValueChanged(string currText)
  {
    this.Text = currText;
    this.RedrawPanel();
    if (this._panelItems.Count == 0)
    {
      this._isPanelActive = true;
      this.ToggleDropdownPanel(false);
    }
    else if (!this._isPanelActive)
      this.ToggleDropdownPanel(false);
    this.OnSelectionChanged.Invoke(this.Text);
  }

  public void ToggleDropdownPanel(bool directClick)
  {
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
  public class SelectionChangedEvent : UnityEvent<string>
  {
  }
}
