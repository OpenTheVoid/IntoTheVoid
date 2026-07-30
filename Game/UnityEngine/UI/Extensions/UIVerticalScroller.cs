// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.UIVerticalScroller
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine.Events;

#nullable disable
namespace UnityEngine.UI.Extensions;

[RequireComponent(typeof (ScrollRect))]
[AddComponentMenu("Layout/Extensions/Vertical Scroller")]
public class UIVerticalScroller : MonoBehaviour
{
  [Tooltip("desired ScrollRect")]
  public ScrollRect scrollRect;
  [Tooltip("Center display area (position of zoomed content)")]
  public RectTransform center;
  [Tooltip("Size / spacing of elements")]
  public RectTransform elementSize;
  [Tooltip("Scale = 1/ (1+distance from center * shrinkage)")]
  public Vector2 elementShrinkage = new Vector2(0.005f, 0.005f);
  [Tooltip("Minimum element scale (furthest from center)")]
  public Vector2 minScale = new Vector2(0.7f, 0.7f);
  [Tooltip("Select the item to be in center on start.")]
  public int startingIndex = -1;
  [Tooltip("Stop scrolling past last element from inertia.")]
  public bool stopMomentumOnEnd = true;
  [Tooltip("Set Items out of center to not interactible.")]
  public bool disableUnfocused = true;
  [Tooltip("Button to go to the next page. (optional)")]
  public GameObject scrollUpButton;
  [Tooltip("Button to go to the previous page. (optional)")]
  public GameObject scrollDownButton;
  [Tooltip("Event fired when a specific item is clicked, exposes index number of item. (optional)")]
  public UIVerticalScroller.IntEvent OnButtonClicked;
  [Tooltip("Event fired when the focused item is Changed. (optional)")]
  public UIVerticalScroller.IntEvent OnFocusChanged;
  [HideInInspector]
  public GameObject[] _arrayOfElements;
  private float[] distReposition;
  private float[] distance;

  public int focusedElementIndex { get; private set; }

  public string result { get; private set; }

  [HideInInspector]
  public RectTransform scrollingPanel => this.scrollRect.content;

  public UIVerticalScroller()
  {
  }

  public UIVerticalScroller(
    RectTransform center,
    RectTransform elementSize,
    ScrollRect scrollRect,
    GameObject[] arrayOfElements)
  {
    this.center = center;
    this.elementSize = elementSize;
    this.scrollRect = scrollRect;
    this._arrayOfElements = arrayOfElements;
  }

  public void Awake()
  {
    if (!(bool) (UnityEngine.Object) this.scrollRect)
      this.scrollRect = this.GetComponent<ScrollRect>();
    if (!(bool) (UnityEngine.Object) this.center)
      Debug.LogError((object) "Please define the RectTransform for the Center viewport of the scrollable area");
    if (!(bool) (UnityEngine.Object) this.elementSize)
      this.elementSize = this.center;
    if (this._arrayOfElements != null && this._arrayOfElements.Length != 0)
      return;
    this._arrayOfElements = new GameObject[this.scrollingPanel.childCount];
    for (int index = 0; index < this.scrollingPanel.childCount; ++index)
      this._arrayOfElements[index] = this.scrollingPanel.GetChild(index).gameObject;
  }

  public void updateChildren(int startingIndex = -1, GameObject[] arrayOfElements = null)
  {
    if (arrayOfElements != null)
    {
      this._arrayOfElements = arrayOfElements;
    }
    else
    {
      this._arrayOfElements = new GameObject[this.scrollingPanel.childCount];
      for (int index = 0; index < this.scrollingPanel.childCount; ++index)
        this._arrayOfElements[index] = this.scrollingPanel.GetChild(index).gameObject;
    }
    for (int index = 0; index < this._arrayOfElements.Length; ++index)
    {
      int j = index;
      this._arrayOfElements[index].GetComponent<Button>().onClick.RemoveAllListeners();
      if (this.OnButtonClicked != null)
        this._arrayOfElements[index].GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.OnButtonClicked.Invoke(j)));
      RectTransform component = this._arrayOfElements[index].GetComponent<RectTransform>();
      Vector2 vector2_1 = new Vector2(0.5f, 0.5f);
      component.pivot = vector2_1;
      Vector2 vector2_2;
      Vector2 vector2_3 = vector2_2 = vector2_1;
      component.anchorMin = vector2_2;
      component.anchorMax = vector2_3;
      component.localPosition = (Vector3) new Vector2(0.0f, (float) index * this.elementSize.rect.size.y);
      component.sizeDelta = this.elementSize.rect.size;
    }
    this.distance = new float[this._arrayOfElements.Length];
    this.distReposition = new float[this._arrayOfElements.Length];
    this.focusedElementIndex = -1;
    if (startingIndex <= -1)
      return;
    startingIndex = startingIndex > this._arrayOfElements.Length ? this._arrayOfElements.Length - 1 : startingIndex;
    this.SnapToElement(startingIndex);
  }

  public void Start()
  {
    if ((bool) (UnityEngine.Object) this.scrollUpButton)
      this.scrollUpButton.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.ScrollUp()));
    if ((bool) (UnityEngine.Object) this.scrollDownButton)
      this.scrollDownButton.GetComponent<Button>().onClick.AddListener((UnityAction) (() => this.ScrollDown()));
    this.updateChildren(this.startingIndex, this._arrayOfElements);
  }

  public void Update()
  {
    if (this._arrayOfElements.Length < 1)
      return;
    for (int index = 0; index < this._arrayOfElements.Length; ++index)
    {
      this.distReposition[index] = this.center.GetComponent<RectTransform>().position.y - this._arrayOfElements[index].GetComponent<RectTransform>().position.y;
      this.distance[index] = Mathf.Abs(this.distReposition[index]);
      Vector2 vector2 = Vector2.Max(this.minScale, new Vector2((float) (1.0 / (1.0 + (double) this.distance[index] * (double) this.elementShrinkage.x)), (float) (1.0 / (1.0 + (double) this.distance[index] * (double) this.elementShrinkage.y))));
      this._arrayOfElements[index].GetComponent<RectTransform>().transform.localScale = new Vector3(vector2.x, vector2.y, 1f);
    }
    float num = Mathf.Min(this.distance);
    int focusedElementIndex = this.focusedElementIndex;
    for (int index = 0; index < this._arrayOfElements.Length; ++index)
    {
      this._arrayOfElements[index].GetComponent<CanvasGroup>().interactable = !this.disableUnfocused || (double) num == (double) this.distance[index];
      if ((double) num == (double) this.distance[index])
      {
        this.focusedElementIndex = index;
        this.result = this._arrayOfElements[index].GetComponentInChildren<Text>().text;
      }
    }
    if (this.focusedElementIndex != focusedElementIndex && this.OnFocusChanged != null)
      this.OnFocusChanged.Invoke(this.focusedElementIndex);
    if (!UIExtensionsInputManager.GetMouseButton(0))
      this.ScrollingElements();
    if (!this.stopMomentumOnEnd || (double) this._arrayOfElements[0].GetComponent<RectTransform>().position.y <= (double) this.center.position.y && (double) this._arrayOfElements[this._arrayOfElements.Length - 1].GetComponent<RectTransform>().position.y >= (double) this.center.position.y)
      return;
    this.scrollRect.velocity = Vector2.zero;
  }

  private void ScrollingElements()
  {
    this.scrollingPanel.anchoredPosition = new Vector2(this.scrollingPanel.anchoredPosition.x, Mathf.Lerp(this.scrollingPanel.anchoredPosition.y, this.scrollingPanel.anchoredPosition.y + this.distReposition[this.focusedElementIndex], Time.deltaTime * 2f));
  }

  public void SnapToElement(int element)
  {
    this.scrollingPanel.anchoredPosition = new Vector2(this.scrollingPanel.anchoredPosition.x, -(this.elementSize.rect.height * (float) element));
  }

  public void ScrollUp()
  {
    this.scrollingPanel.anchoredPosition = Vector2.Lerp(this.scrollingPanel.anchoredPosition, new Vector2(this.scrollingPanel.anchoredPosition.x, this.scrollingPanel.anchoredPosition.y - this.elementSize.rect.height / 1.2f), 1f);
  }

  public void ScrollDown()
  {
    this.scrollingPanel.anchoredPosition = new Vector2(this.scrollingPanel.anchoredPosition.x, this.scrollingPanel.anchoredPosition.y + this.elementSize.rect.height / 1.2f);
  }

  [Serializable]
  public class IntEvent : UnityEvent<int>
  {
  }
}
