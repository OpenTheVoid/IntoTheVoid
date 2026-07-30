// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.SegmentedControl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Segmented Control/Segmented Control")]
[RequireComponent(typeof (RectTransform))]
public class SegmentedControl : UIBehaviour
{
  private Selectable[] m_segments;
  [SerializeField]
  [Tooltip("A GameObject with an Image to use as a separator between segments. Size of the RectTransform will determine the size of the separator used.\nNote, make sure to disable the separator GO so that it does not affect the scene")]
  private Graphic m_separator;
  private float m_separatorWidth;
  [SerializeField]
  [Tooltip("When True, it allows each button to be toggled on/off")]
  private bool m_allowSwitchingOff;
  [SerializeField]
  [Tooltip("The selected default for the control (zero indexed array)")]
  private int m_selectedSegmentIndex = -1;
  [SerializeField]
  [Tooltip("Event to fire once the selection has been changed")]
  private SegmentedControl.SegmentSelectedEvent m_onValueChanged = new SegmentedControl.SegmentSelectedEvent();
  internal Selectable selectedSegment;

  protected float SeparatorWidth
  {
    get
    {
      if ((double) this.m_separatorWidth == 0.0 && (bool) (UnityEngine.Object) this.separator)
      {
        this.m_separatorWidth = this.separator.rectTransform.rect.width;
        Image component = this.separator.GetComponent<Image>();
        if ((bool) (UnityEngine.Object) component)
          this.m_separatorWidth /= component.pixelsPerUnit;
      }
      return this.m_separatorWidth;
    }
  }

  public Selectable[] segments
  {
    get
    {
      if (this.m_segments == null || this.m_segments.Length == 0)
        this.m_segments = this.GetChildSegments();
      return this.m_segments;
    }
  }

  public Graphic separator
  {
    get => this.m_separator;
    set
    {
      this.m_separator = value;
      this.m_separatorWidth = 0.0f;
      this.LayoutSegments();
    }
  }

  public bool allowSwitchingOff
  {
    get => this.m_allowSwitchingOff;
    set => this.m_allowSwitchingOff = value;
  }

  public int selectedSegmentIndex
  {
    get => Array.IndexOf<Selectable>(this.segments, this.selectedSegment);
    set
    {
      value = Math.Max(value, -1);
      value = Math.Min(value, this.segments.Length - 1);
      this.m_selectedSegmentIndex = value;
      if ((bool) (UnityEngine.Object) this.selectedSegment)
      {
        Segment component = this.selectedSegment.GetComponent<Segment>();
        if ((bool) (UnityEngine.Object) component)
          component.selected = false;
        this.selectedSegment = (Selectable) null;
      }
      if (value == -1)
        return;
      this.selectedSegment = this.segments[value];
      Segment component1 = this.selectedSegment.GetComponent<Segment>();
      if (!(bool) (UnityEngine.Object) component1)
        return;
      component1.selected = true;
    }
  }

  public SegmentedControl.SegmentSelectedEvent onValueChanged
  {
    get => this.m_onValueChanged;
    set => this.m_onValueChanged = value;
  }

  protected SegmentedControl()
  {
  }

  protected override void Start()
  {
    base.Start();
    if (!this.isActiveAndEnabled)
      return;
    this.StartCoroutine(this.DelayedInit());
  }

  protected override void OnEnable() => this.StartCoroutine(this.DelayedInit());

  private IEnumerator DelayedInit()
  {
    yield return (object) null;
    this.LayoutSegments();
    if (this.m_selectedSegmentIndex != -1)
      this.selectedSegmentIndex = this.m_selectedSegmentIndex;
  }

  private Selectable[] GetChildSegments()
  {
    Selectable[] componentsInChildren = this.GetComponentsInChildren<Selectable>();
    if (componentsInChildren.Length < 2)
      throw new InvalidOperationException("A segmented control must have at least two Button children");
    for (int index = 0; index < componentsInChildren.Length; ++index)
    {
      Segment component = componentsInChildren[index].GetComponent<Segment>();
      if ((UnityEngine.Object) component != (UnityEngine.Object) null)
      {
        component.index = index;
        component.segmentedControl = this;
      }
    }
    return componentsInChildren;
  }

  private void RecreateSprites()
  {
    for (int index = 0; index < this.segments.Length; ++index)
    {
      if (!((UnityEngine.Object) this.segments[index].image == (UnityEngine.Object) null))
      {
        Sprite sprite = SegmentedControl.CutSprite(this.segments[index].image.sprite, index == 0, index == this.segments.Length - 1);
        Segment component = this.segments[index].GetComponent<Segment>();
        if ((bool) (UnityEngine.Object) component)
          component.cutSprite = sprite;
        this.segments[index].image.overrideSprite = sprite;
      }
    }
  }

  internal static Sprite CutSprite(Sprite sprite, bool leftmost, bool rightmost)
  {
    if ((double) sprite.border.x == 0.0 || (double) sprite.border.z == 0.0)
      return sprite;
    Rect rect = sprite.rect;
    Vector4 border = sprite.border;
    if (!leftmost)
    {
      rect.xMin = border.x;
      border.x = 0.0f;
    }
    if (!rightmost)
    {
      rect.xMax = border.z;
      border.z = 0.0f;
    }
    return Sprite.Create(sprite.texture, rect, sprite.pivot, sprite.pixelsPerUnit, 0U, SpriteMeshType.FullRect, border);
  }

  public void LayoutSegments()
  {
    this.RecreateSprites();
    RectTransform transform1 = this.transform as RectTransform;
    float size = (float) ((double) transform1.rect.width / (double) this.segments.Length - (double) this.SeparatorWidth * (double) (this.segments.Length - 1));
    for (int index = 0; index < this.segments.Length; ++index)
    {
      float inset = (size + this.SeparatorWidth) * (float) index;
      RectTransform component = this.segments[index].GetComponent<RectTransform>();
      component.anchorMin = Vector2.zero;
      component.anchorMax = Vector2.zero;
      component.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Left, inset, size);
      Rect rect = transform1.rect;
      component.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Top, 0.0f, rect.height);
      if ((bool) (UnityEngine.Object) this.separator && index > 0)
      {
        Transform transform2 = this.gameObject.transform.Find("Separator " + index.ToString());
        Graphic graphic = (UnityEngine.Object) transform2 != (UnityEngine.Object) null ? transform2.GetComponent<Graphic>() : UnityEngine.Object.Instantiate<GameObject>(this.separator.gameObject).GetComponent<Graphic>();
        graphic.gameObject.name = "Separator " + index.ToString();
        graphic.gameObject.SetActive(true);
        graphic.rectTransform.SetParent(this.transform, false);
        graphic.rectTransform.anchorMin = Vector2.zero;
        graphic.rectTransform.anchorMax = Vector2.zero;
        graphic.rectTransform.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Left, inset - this.SeparatorWidth, this.SeparatorWidth);
        RectTransform rectTransform = graphic.rectTransform;
        rect = transform1.rect;
        double height = (double) rect.height;
        rectTransform.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Top, 0.0f, (float) height);
      }
    }
  }

  [Serializable]
  public class SegmentSelectedEvent : UnityEvent<int>
  {
  }
}
