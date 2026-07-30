// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.Stepper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using UnityEngine.Events;
using UnityEngine.EventSystems;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Stepper")]
[RequireComponent(typeof (RectTransform))]
public class Stepper : UIBehaviour
{
  private Selectable[] _sides;
  [SerializeField]
  [Tooltip("The current step value of the control")]
  private int _value;
  [SerializeField]
  [Tooltip("The minimum step value allowed by the control. When reached it will disable the '-' button")]
  private int _minimum;
  [SerializeField]
  [Tooltip("The maximum step value allowed by the control. When reached it will disable the '+' button")]
  private int _maximum = 100;
  [SerializeField]
  [Tooltip("The step increment used to increment / decrement the step value")]
  private int _step = 1;
  [SerializeField]
  [Tooltip("Does the step value loop around from end to end")]
  private bool _wrap;
  [SerializeField]
  [Tooltip("A GameObject with an Image to use as a separator between segments. Size of the RectTransform will determine the size of the separator used.\nNote, make sure to disable the separator GO so that it does not affect the scene")]
  private Graphic _separator;
  private float _separatorWidth;
  [SerializeField]
  private Stepper.StepperValueChangedEvent _onValueChanged = new Stepper.StepperValueChangedEvent();

  private float separatorWidth
  {
    get
    {
      if ((double) this._separatorWidth == 0.0 && (bool) (UnityEngine.Object) this.separator)
      {
        this._separatorWidth = this.separator.rectTransform.rect.width;
        Image component = this.separator.GetComponent<Image>();
        if ((bool) (UnityEngine.Object) component)
          this._separatorWidth /= component.pixelsPerUnit;
      }
      return this._separatorWidth;
    }
  }

  public Selectable[] sides
  {
    get
    {
      if (this._sides == null || this._sides.Length == 0)
        this._sides = this.GetSides();
      return this._sides;
    }
  }

  public int value
  {
    get => this._value;
    set => this._value = value;
  }

  public int minimum
  {
    get => this._minimum;
    set => this._minimum = value;
  }

  public int maximum
  {
    get => this._maximum;
    set => this._maximum = value;
  }

  public int step
  {
    get => this._step;
    set => this._step = value;
  }

  public bool wrap
  {
    get => this._wrap;
    set => this._wrap = value;
  }

  public Graphic separator
  {
    get => this._separator;
    set
    {
      this._separator = value;
      this._separatorWidth = 0.0f;
      this.LayoutSides(this.sides);
    }
  }

  public Stepper.StepperValueChangedEvent onValueChanged
  {
    get => this._onValueChanged;
    set => this._onValueChanged = value;
  }

  protected Stepper()
  {
  }

  protected override void Start()
  {
    if (!this.isActiveAndEnabled)
      return;
    this.StartCoroutine(this.DelayedInit());
  }

  protected override void OnEnable() => this.StartCoroutine(this.DelayedInit());

  private IEnumerator DelayedInit()
  {
    yield return (object) null;
    this.RecreateSprites(this.sides);
  }

  private Selectable[] GetSides()
  {
    Selectable[] componentsInChildren = this.GetComponentsInChildren<Selectable>();
    if (componentsInChildren.Length != 2)
      throw new InvalidOperationException("A stepper must have two Button children");
    if (!this.wrap)
      this.DisableAtExtremes(componentsInChildren);
    this.LayoutSides(componentsInChildren);
    return componentsInChildren;
  }

  public void StepUp() => this.Step(this.step);

  public void StepDown() => this.Step(-this.step);

  private void Step(int amount)
  {
    this.value += amount;
    if (this.wrap)
    {
      if (this.value > this.maximum)
        this.value = this.minimum;
      if (this.value < this.minimum)
        this.value = this.maximum;
    }
    else
    {
      this.value = Math.Max(this.minimum, this.value);
      this.value = Math.Min(this.maximum, this.value);
      this.DisableAtExtremes(this.sides);
    }
    this._onValueChanged.Invoke(this.value);
  }

  private void DisableAtExtremes(Selectable[] sides)
  {
    sides[0].interactable = this.wrap || this.value > this.minimum;
    sides[1].interactable = this.wrap || this.value < this.maximum;
  }

  private void RecreateSprites(Selectable[] sides)
  {
    for (int index = 0; index < 2; ++index)
    {
      if (!((UnityEngine.Object) sides[index].image == (UnityEngine.Object) null))
      {
        Sprite sprite = Stepper.CutSprite(sides[index].image.sprite, index == 0);
        StepperSide component = sides[index].GetComponent<StepperSide>();
        if ((bool) (UnityEngine.Object) component)
          component.cutSprite = sprite;
        sides[index].image.overrideSprite = sprite;
      }
    }
  }

  internal static Sprite CutSprite(Sprite sprite, bool leftmost)
  {
    if ((double) sprite.border.x == 0.0 || (double) sprite.border.z == 0.0)
      return sprite;
    Rect rect = sprite.rect;
    Vector4 border = sprite.border;
    if (leftmost)
    {
      rect.xMax = border.z;
      border.z = 0.0f;
    }
    else
    {
      rect.xMin = border.x;
      border.x = 0.0f;
    }
    return Sprite.Create(sprite.texture, rect, sprite.pivot, sprite.pixelsPerUnit, 0U, SpriteMeshType.FullRect, border);
  }

  public void LayoutSides(Selectable[] sides = null)
  {
    sides = sides ?? this.sides;
    this.RecreateSprites(sides);
    RectTransform transform1 = this.transform as RectTransform;
    float num = transform1.rect.width / 2f - this.separatorWidth;
    for (int index = 0; index < 2; ++index)
    {
      float inset = index == 0 ? 0.0f : num + this.separatorWidth;
      RectTransform component = sides[index].GetComponent<RectTransform>();
      component.anchorMin = Vector2.zero;
      component.anchorMax = Vector2.zero;
      component.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Left, inset, num);
      component.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Top, 0.0f, transform1.rect.height);
    }
    if (!(bool) (UnityEngine.Object) this.separator)
      return;
    Transform transform2 = this.gameObject.transform.Find("Separator");
    Graphic graphic = (UnityEngine.Object) transform2 != (UnityEngine.Object) null ? transform2.GetComponent<Graphic>() : UnityEngine.Object.Instantiate<GameObject>(this.separator.gameObject).GetComponent<Graphic>();
    graphic.gameObject.name = "Separator";
    graphic.gameObject.SetActive(true);
    graphic.rectTransform.SetParent(this.transform, false);
    graphic.rectTransform.anchorMin = Vector2.zero;
    graphic.rectTransform.anchorMax = Vector2.zero;
    graphic.rectTransform.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Left, num, this.separatorWidth);
    graphic.rectTransform.SetInsetAndSizeFromParentEdge(RectTransform.Edge.Top, 0.0f, transform1.rect.height);
  }

  [Serializable]
  public class StepperValueChangedEvent : UnityEvent<int>
  {
  }
}
