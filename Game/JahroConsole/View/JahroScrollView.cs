// Decompiled with JetBrains decompiler
// Type: JahroConsole.View.JahroScrollView
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using JahroConsole.Core.Data;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
namespace JahroConsole.View;

internal class JahroScrollView : MonoBehaviour, IDropHandler, IEventSystemHandler, IScrollHandler
{
  private const float MAX_SCROLL_DELTA = 1000f;
  private const int POOL_LENGTH = 60;
  private ScrollRect scrollRect;
  private RectTransform content;
  private Rect container;
  private RectTransform[] rectTransformCache;
  private JahroScrollItem[] objectPool;
  private ItemSubmenu itemSubmenu;
  private bool isAutoscrollEnabled;
  private float previousTopPosition;
  private int previousPositionTopPosition;
  private int previousPosition = -1;
  private int count;
  private Dictionary<int, int> heightValuesCache;
  private Dictionary<int, float> positionValuesCache;
  public JahroScrollView.HeightItem OnGetHeightForIndexPath;
  public GameObject Prefab;
  public GameObject ItemSubmenuPrefab;
  public int TopPadding = 10;
  public int BottomPadding = 10;
  public int ItemSpacing = 2;

  public event Action<int, JahroScrollItem> OnFillAtIndexPath = (_param1, _param2) => { };

  public event Action<JahroScrollItem> OnItemExpanded = _param1 => { };

  public event Action<bool> OnAutoscrollStateChanged = b => { };

  public event Action<JahroCommandEntity> OnEntityCopy = _param1 => { };

  public event Action<JahroCommandEntity> OnEntityShare = _param1 => { };

  public event Action OnResetExpand = () => { };

  public bool IsSelectMode { get; private set; }

  public bool MobileMode { get; set; }

  public bool IsAutoscrollEnabled
  {
    get => this.isAutoscrollEnabled;
    set
    {
      if (value != this.isAutoscrollEnabled)
        this.InvokeAutoscrollChangedEvent(value);
      this.isAutoscrollEnabled = value;
      if (!this.isAutoscrollEnabled)
        return;
      this.ScrollDown();
    }
  }

  private void Awake()
  {
    this.container = this.GetComponent<RectTransform>().rect;
    this.scrollRect = this.GetComponent<ScrollRect>();
    this.scrollRect.onValueChanged.AddListener(new UnityAction<Vector2>(this.OnScrollChange));
    this.content = this.scrollRect.viewport.transform.GetChild(0).GetComponent<RectTransform>();
    this.heightValuesCache = new Dictionary<int, int>();
    this.positionValuesCache = new Dictionary<int, float>();
  }

  private void PerformUpdate()
  {
    float num1 = this.content.anchoredPosition.y - (float) this.ItemSpacing;
    float num2 = Mathf.Lerp(1f, 60f, Mathf.Abs(num1 - this.previousTopPosition) / 1000f);
    this.previousTopPosition = num1;
    for (int index = 0; (double) index < (double) num2; ++index)
      this.UpdateScroller();
  }

  public void UpdateOnScreenChanged()
  {
    if (!((UnityEngine.Object) this.itemSubmenu != (UnityEngine.Object) null) || !this.itemSubmenu.IsOpen())
      return;
    this.itemSubmenu.UpdatePosition();
  }

  public void OnDrop(PointerEventData eventData)
  {
    this.isAutoscrollEnabled = this.IsInAutoscrollDistance(this.content.anchoredPosition);
    this.InvokeAutoscrollChangedEvent();
    this.PerformUpdate();
  }

  public void OnScroll(PointerEventData eventData) => this.OnDrop(eventData);

  public void ScrollDown()
  {
    this.content.anchoredPosition = this.content.anchoredPosition with
    {
      y = this.content.rect.height
    };
    this.previousPosition = this.count - 60;
    this.UpdateScroller(forced: true);
    this.isAutoscrollEnabled = true;
    this.InvokeAutoscrollChangedEvent();
  }

  public void SelectMode(bool enabled)
  {
    if (this.objectPool == null)
      return;
    this.IsSelectMode = enabled;
    foreach (JahroScrollItem jahroScrollItem in this.objectPool)
      jahroScrollItem.SelectMode(enabled);
  }

  public void SelectAll()
  {
    foreach (JahroScrollItem jahroScrollItem in this.objectPool)
    {
      if (jahroScrollItem.AssignedEntity != null && jahroScrollItem.AssignedEntity.Selected)
        jahroScrollItem.ForceSetSelection();
    }
  }

  private void UpdateScroller(int setIndex = -1, bool forced = false)
  {
    if (this.count == 0 || (UnityEngine.Object) this.content == (UnityEngine.Object) null)
      return;
    float num1 = this.content.anchoredPosition.y - (float) this.ItemSpacing;
    if ((((double) num1 > 0.0 ? 0 : ((double) this.rectTransformCache[0].anchoredPosition.y < (double) -this.TopPadding - 10.0 ? 1 : 0)) | (forced ? 1 : 0)) != 0)
    {
      this.UpdateData(this.count);
    }
    else
    {
      if ((double) num1 < 0.0 || !this.positionValuesCache.ContainsKey(this.previousPosition) || !this.heightValuesCache.ContainsKey(this.previousPosition))
        return;
      float num2 = Mathf.Abs(this.positionValuesCache[this.previousPosition]) + (float) this.heightValuesCache[this.previousPosition];
      int key1 = setIndex <= 0 ? ((double) num1 > (double) num2 ? this.previousPosition + 1 : this.previousPosition - 1) : setIndex;
      if (key1 < 0 || this.previousPosition == key1)
        return;
      if (key1 > this.previousPosition)
      {
        if (key1 - this.previousPosition > 1)
          key1 = this.previousPosition + 1;
        int index = key1 % this.objectPool.Length - 1;
        if (index < 0)
          index = this.objectPool.Length - 1;
        int key2 = key1 + this.objectPool.Length - 1;
        if (key2 < this.count)
        {
          Vector2 anchoredPosition = this.rectTransformCache[index].anchoredPosition with
          {
            y = this.positionValuesCache[key2]
          };
          this.rectTransformCache[index].anchoredPosition = anchoredPosition;
          Vector2 sizeDelta = this.rectTransformCache[index].sizeDelta with
          {
            y = (float) this.heightValuesCache[key2]
          };
          this.rectTransformCache[index].sizeDelta = sizeDelta;
          this.objectPool[index].name = key2.ToString();
          this.OnFillAtIndexPath(key2, this.objectPool[index]);
        }
      }
      else
      {
        if (this.previousPosition - key1 > 1)
          key1 = this.previousPosition - 1;
        int index = key1 % this.objectPool.Length;
        Vector2 anchoredPosition = this.rectTransformCache[index].anchoredPosition with
        {
          y = this.positionValuesCache[key1]
        };
        this.rectTransformCache[index].anchoredPosition = anchoredPosition;
        Vector2 sizeDelta = this.rectTransformCache[index].sizeDelta with
        {
          y = (float) this.heightValuesCache[key1]
        };
        this.rectTransformCache[index].sizeDelta = sizeDelta;
        this.objectPool[index].name = key1.ToString();
        this.OnFillAtIndexPath(key1, this.objectPool[index]);
      }
      this.previousPosition = Mathf.Clamp(key1, 0, this.heightValuesCache.Count - 1);
    }
  }

  private void OnScrollChange(Vector2 vector) => this.UpdateScroller();

  private void OnItemExpand(JahroScrollItem item, bool expanded)
  {
    this.UpdateScroller(forced: true);
    Action<JahroScrollItem> onItemExpanded = this.OnItemExpanded;
    if (onItemExpanded != null)
      onItemExpanded(item);
    this.IsAutoscrollEnabled = false;
  }

  private void OnItemCopy(JahroScrollItem item) => this.OnEntityCopy(item.AssignedEntity);

  private void OnItemShare(JahroScrollItem item) => this.OnEntityShare(item.AssignedEntity);

  private void OnItemOptions(JahroScrollItem item)
  {
    if ((UnityEngine.Object) this.itemSubmenu == (UnityEngine.Object) null)
      this.itemSubmenu = this.CreateSubmenuView();
    this.itemSubmenu.Open(item);
    this.IsAutoscrollEnabled = false;
  }

  public void UpdateData(int itemsCount)
  {
    float sizesAndPositions = this.CalculateSizesAndPositions(itemsCount);
    this.CreateViews();
    this.previousPosition = 0;
    this.count = itemsCount;
    this.content.sizeDelta = new Vector2(this.content.sizeDelta.x, sizesAndPositions);
    Vector2 anchoredPosition1 = this.content.anchoredPosition;
    if (this.IsInAutoscrollDistance(anchoredPosition1) && this.isAutoscrollEnabled)
      anchoredPosition1.y = this.content.rect.height;
    Vector2 zero = Vector2.zero;
    this.content.anchoredPosition = anchoredPosition1;
    int topPadding = this.TopPadding;
    for (int key = 0; key < this.objectPool.Length; ++key)
    {
      bool bActive = key < itemsCount;
      this.objectPool[key].gameObject.CustomActive(bActive);
      if (key + 1 <= this.count)
      {
        Vector2 anchoredPosition2 = this.rectTransformCache[key].anchoredPosition with
        {
          y = this.positionValuesCache[key],
          x = 0.0f
        };
        this.rectTransformCache[key].anchoredPosition = anchoredPosition2;
        Vector2 sizeDelta = this.rectTransformCache[key].sizeDelta with
        {
          y = (float) this.heightValuesCache[key]
        };
        this.rectTransformCache[key].sizeDelta = sizeDelta;
        topPadding += this.ItemSpacing + this.heightValuesCache[key];
        this.objectPool[key].name = key.ToString();
        this.OnFillAtIndexPath(key, this.objectPool[key]);
      }
    }
    for (int index = 0; index < this.count; ++index)
      this.UpdateScroller();
  }

  private float CalculateSizesAndPositions(int count)
  {
    this.heightValuesCache.Clear();
    this.positionValuesCache.Clear();
    float num = 0.0f;
    for (int index = 0; index < count; ++index)
    {
      this.heightValuesCache[index] = this.OnGetHeightForIndexPath(index);
      this.positionValuesCache[index] = (float) -((double) (this.TopPadding + index * this.ItemSpacing) + (double) num);
      num += (float) this.heightValuesCache[index];
    }
    return num + (float) (this.TopPadding + this.BottomPadding + (count == 0 ? 0 : (count - 1) * this.ItemSpacing));
  }

  private void CreateViews()
  {
    if (this.objectPool != null)
      return;
    int num1 = 0;
    foreach (int num2 in this.heightValuesCache.Values)
      num1 += num2;
    int length = Mathf.RoundToInt(this.container.height / (float) (num1 / this.heightValuesCache.Count)) + 60;
    this.objectPool = new JahroScrollItem[length];
    for (int index = 0; index < length; ++index)
    {
      GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.Prefab, Vector3.zero, Quaternion.identity);
      gameObject.transform.SetParent((Transform) this.content);
      gameObject.transform.localScale = Vector3.one;
      gameObject.transform.localPosition = Vector3.zero;
      RectTransform component1 = gameObject.GetComponent<RectTransform>();
      component1.pivot = new Vector2(0.5f, 1f);
      component1.anchorMin = new Vector2(0.0f, 1f);
      component1.anchorMax = Vector2.one;
      component1.offsetMax = Vector2.zero;
      component1.offsetMin = Vector2.zero;
      JahroScrollItem component2 = gameObject.GetComponent<JahroScrollItem>();
      component2.ParentScrollView = this;
      component2.OnExpand += new Action<JahroScrollItem, bool>(this.OnItemExpand);
      component2.OnCopy += new Action<JahroScrollItem>(this.OnItemCopy);
      component2.OnShare += new Action<JahroScrollItem>(this.OnItemShare);
      component2.OnOptions += new Action<JahroScrollItem>(this.OnItemOptions);
      this.objectPool[index] = component2;
    }
    this.rectTransformCache = new RectTransform[this.objectPool.Length];
    for (int index = 0; index < this.objectPool.Length; ++index)
      this.rectTransformCache[index] = this.objectPool[index].gameObject.GetComponent<RectTransform>();
  }

  private ItemSubmenu CreateSubmenuView()
  {
    GameObject gameObject = UnityEngine.Object.Instantiate<GameObject>(this.ItemSubmenuPrefab, Vector3.zero, Quaternion.identity);
    gameObject.GetComponent<RectTransform>().SetParent(this.scrollRect.transform, false);
    return gameObject.GetComponent<ItemSubmenu>();
  }

  private void InvokeAutoscrollChangedEvent()
  {
    this.OnAutoscrollStateChanged(this.isAutoscrollEnabled);
  }

  private void InvokeAutoscrollChangedEvent(bool value) => this.OnAutoscrollStateChanged(value);

  private bool IsInAutoscrollDistance(Vector2 contentPosition)
  {
    Rect rect = this.content.rect;
    double num = (double) rect.height - (double) contentPosition.y;
    rect = this.scrollRect.viewport.rect;
    double height = (double) rect.height;
    return (double) Mathf.Abs((float) (num - height)) < (double) Screen.height * 0.10000000149011612;
  }

  public delegate int HeightItem(int index);
}
