// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.SlicedRendererUGUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

#nullable disable
namespace EnergyBarToolkit;

[SelectionBase]
[ExecuteInEditMode]
[RequireComponent(typeof (EnergyBar))]
public class SlicedRendererUGUI : EnergyBarUGUIBase
{
  public Sprite spriteBar;
  public EnergyBarBase.ColorType spriteBarColorType;
  public Color spriteBarColor = Color.white;
  public Gradient spriteBarGradient;
  public float spriteBarMinSize;
  public EnergyBarBase.GrowDirection growDirection;
  public Vector3 barImageScale = new Vector3(1f, 1f, 1f);
  public Vector3 barImageOffset = new Vector3(0.0f, 0.0f, 0.0f);
  public bool effectBlink;
  public float effectBlinkValue = 0.2f;
  public float effectBlinkRatePerSecond = 1f;
  public Color effectBlinkColor = new Color(1f, 1f, 1f, 0.0f);
  public SlicedRendererUGUI.BlinkOperator effectBlinkOperator = SlicedRendererUGUI.BlinkOperator.LessOrEqual;
  [SerializeField]
  private int lastRebuildHash;
  [SerializeField]
  private bool dirty;
  [SerializeField]
  [FormerlySerializedAs("barImage")]
  private Image imageBar;
  [SerializeField]
  [FormerlySerializedAs("burnImage")]
  private Image imageBurn;
  private float _effectBlinkAccum;

  public bool forceBlinking { get; set; }

  private bool Blink { get; set; }

  public override void SetNativeSize()
  {
    if ((UnityEngine.Object) this.imageBar == (UnityEngine.Object) null)
    {
      this.Rebuild();
      if ((UnityEngine.Object) this.imageBar == (UnityEngine.Object) null)
      {
        Debug.LogWarning((object) "Cannot resize bar that has not been created yet");
        return;
      }
    }
    int x = Mathf.RoundToInt(this.imageBar.sprite.rect.width);
    int y = Mathf.RoundToInt(this.imageBar.sprite.rect.height);
    this.rectTransform.anchorMax = this.rectTransform.anchorMin;
    this.rectTransform.sizeDelta = new Vector2((float) x, (float) y);
  }

  public bool GrowDirectionSupportedByFollowEffect(EnergyBarBase.GrowDirection growDirection)
  {
    switch (growDirection)
    {
      case EnergyBarBase.GrowDirection.LeftToRight:
      case EnergyBarBase.GrowDirection.RightToLeft:
      case EnergyBarBase.GrowDirection.BottomToTop:
      case EnergyBarBase.GrowDirection.TopToBottom:
        return true;
      default:
        return false;
    }
  }

  protected override void Start()
  {
    base.Start();
    if (!((UnityEngine.Object) this.imageBar == (UnityEngine.Object) null))
      return;
    this.dirty = true;
  }

  protected override void Update()
  {
    base.Update();
    this.UpdateRebuild();
    this.UpdateNonIntrusive();
  }

  private void UpdateSize()
  {
    RectTransform component = this.GetComponent<RectTransform>();
    for (int index = 0; index < this.createdChildren.Count; ++index)
      this.SetSize(this.createdChildren[index].GetComponent<RectTransform>(), component.rect.size);
  }

  private void UpdateNonIntrusive()
  {
    this.UpdateSize();
    this.UpdateBarScaleAndOffset();
    this.UpdateValue();
    this.UpdateBlinkEffect();
    this.UpdateBurnEffect();
    this.UpdateBarOffset();
    this.UpdateColor();
  }

  private void UpdateBarScaleAndOffset()
  {
    if (!((UnityEngine.Object) this.imageBar != (UnityEngine.Object) null))
      return;
    Vector2 pivot = this.rectTransform.pivot;
    Rect rect = this.imageBar.rectTransform.rect;
    Vector3 localPosition = new Vector3(this.barImageOffset.x + (float) -((double) pivot.x - 0.5) * rect.width, this.barImageOffset.y + (float) -((double) pivot.y - 0.5) * rect.height, this.barImageOffset.z);
    MadTransform.SetLocalScale(this.imageBar.transform, this.barImageScale);
    MadTransform.SetLocalPosition(this.imageBar.transform, localPosition);
    if (!((UnityEngine.Object) this.imageBurn != (UnityEngine.Object) null))
      return;
    MadTransform.SetLocalScale(this.imageBurn.transform, this.barImageScale);
    MadTransform.SetLocalPosition(this.imageBurn.transform, localPosition);
  }

  private void UpdateBarOffset()
  {
    if (!((UnityEngine.Object) this.imageBar != (UnityEngine.Object) null))
      return;
    this.UpdateBarOffset(this.imageBar);
    if (!((UnityEngine.Object) this.imageBurn != (UnityEngine.Object) null))
      return;
    this.UpdateBarOffset(this.imageBurn);
  }

  private void UpdateBarOffset(Image bar)
  {
    Vector2 pivot = this.rectTransform.pivot;
    Rect rect = bar.rectTransform.rect;
    float num1 = (float) -((double) pivot.x - 0.5) * rect.width;
    float num2 = (float) -((double) pivot.y - 0.5) * rect.height;
    Vector3 localPosition = new Vector3(bar.transform.localPosition.x + this.barImageOffset.x + num1, bar.transform.localPosition.y + this.barImageOffset.y + num2, this.barImageOffset.z);
    MadTransform.SetLocalPosition(bar.transform, localPosition);
  }

  private void UpdateValue()
  {
    if ((UnityEngine.Object) this.imageBar == (UnityEngine.Object) null)
      return;
    this.SetBarValue(this.imageBar, this.ValueF2);
  }

  private void SetBarValue(Image image, float valueF)
  {
    RectTransform rectTransform = image.rectTransform;
    float x = rectTransform.localPosition.x;
    float y = rectTransform.localPosition.y;
    float width1 = rectTransform.rect.width;
    float height1 = rectTransform.rect.height;
    float spriteBarMinSize = this.spriteBarMinSize;
    Rect rect1 = this.rectTransform.rect;
    double width2 = (double) rect1.width;
    rect1 = this.rectTransform.rect;
    float height2 = rect1.height;
    double num1 = (double) spriteBarMinSize;
    float num2 = (float) (width2 - num1) * valueF + spriteBarMinSize;
    float h = (height2 - spriteBarMinSize) * valueF + spriteBarMinSize;
    Rect rect2;
    switch (this.growDirection)
    {
      case EnergyBarBase.GrowDirection.LeftToRight:
        RectTransform rt1 = rectTransform;
        double w1 = (double) num2;
        rect2 = rectTransform.rect;
        double height3 = (double) rect2.height;
        this.SetSize(rt1, (float) w1, (float) height3);
        goto case EnergyBarBase.GrowDirection.ColorChange;
      case EnergyBarBase.GrowDirection.RightToLeft:
        RectTransform rt2 = rectTransform;
        double w2 = (double) num2;
        rect2 = rectTransform.rect;
        double height4 = (double) rect2.height;
        this.SetSize(rt2, (float) w2, (float) height4);
        goto case EnergyBarBase.GrowDirection.ColorChange;
      case EnergyBarBase.GrowDirection.BottomToTop:
        this.SetSize(rectTransform, rectTransform.rect.width, h);
        goto case EnergyBarBase.GrowDirection.ColorChange;
      case EnergyBarBase.GrowDirection.TopToBottom:
        this.SetSize(rectTransform, rectTransform.rect.width, h);
        goto case EnergyBarBase.GrowDirection.ColorChange;
      case EnergyBarBase.GrowDirection.RadialCW:
        Debug.LogError((object) ("Unsupported grow direction: " + this.growDirection.ToString()), (UnityEngine.Object) this);
        goto case EnergyBarBase.GrowDirection.ColorChange;
      case EnergyBarBase.GrowDirection.RadialCCW:
        Debug.LogError((object) ("Unsupported grow direction: " + this.growDirection.ToString()), (UnityEngine.Object) this);
        goto case EnergyBarBase.GrowDirection.ColorChange;
      case EnergyBarBase.GrowDirection.ExpandHorizontal:
        RectTransform rt3 = rectTransform;
        double w3 = (double) num2;
        rect2 = rectTransform.rect;
        double height5 = (double) rect2.height;
        this.SetSize(rt3, (float) w3, (float) height5);
        goto case EnergyBarBase.GrowDirection.ColorChange;
      case EnergyBarBase.GrowDirection.ExpandVertical:
        this.SetSize(rectTransform, rectTransform.rect.width, h);
        goto case EnergyBarBase.GrowDirection.ColorChange;
      case EnergyBarBase.GrowDirection.ColorChange:
        rect2 = rectTransform.rect;
        double width3 = (double) rect2.width;
        rect2 = rectTransform.rect;
        float height6 = rect2.height;
        double num3 = (double) width1;
        float num4 = (float) (width3 - num3);
        float num5 = height6 - height1;
        switch (this.growDirection)
        {
          case EnergyBarBase.GrowDirection.LeftToRight:
            rectTransform.localPosition = new Vector3(x + num4 / 2f, rectTransform.localPosition.y, rectTransform.localPosition.z);
            goto case EnergyBarBase.GrowDirection.ColorChange;
          case EnergyBarBase.GrowDirection.RightToLeft:
            rectTransform.localPosition = new Vector3(x - num4 / 2f, rectTransform.localPosition.y, rectTransform.localPosition.z);
            goto case EnergyBarBase.GrowDirection.ColorChange;
          case EnergyBarBase.GrowDirection.BottomToTop:
            rectTransform.localPosition = new Vector3(rectTransform.localPosition.x, y + num5 / 2f, rectTransform.localPosition.z);
            goto case EnergyBarBase.GrowDirection.ColorChange;
          case EnergyBarBase.GrowDirection.TopToBottom:
            rectTransform.localPosition = new Vector3(rectTransform.localPosition.x, y - num5 / 2f, rectTransform.localPosition.z);
            goto case EnergyBarBase.GrowDirection.ColorChange;
          case EnergyBarBase.GrowDirection.RadialCW:
            Debug.LogError((object) ("Unsupported grow direction: " + this.growDirection.ToString()), (UnityEngine.Object) this);
            goto case EnergyBarBase.GrowDirection.ColorChange;
          case EnergyBarBase.GrowDirection.RadialCCW:
            Debug.LogError((object) ("Unsupported grow direction: " + this.growDirection.ToString()), (UnityEngine.Object) this);
            goto case EnergyBarBase.GrowDirection.ColorChange;
          case EnergyBarBase.GrowDirection.ExpandHorizontal:
            rectTransform.localPosition = new Vector3(0.0f, 0.0f, rectTransform.localPosition.z);
            goto case EnergyBarBase.GrowDirection.ColorChange;
          case EnergyBarBase.GrowDirection.ExpandVertical:
            rectTransform.localPosition = new Vector3(0.0f, 0.0f, rectTransform.localPosition.z);
            goto case EnergyBarBase.GrowDirection.ColorChange;
          case EnergyBarBase.GrowDirection.ColorChange:
            image.SetVerticesDirty();
            return;
          default:
            throw new ArgumentOutOfRangeException();
        }
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  private void UpdateBlinkEffect()
  {
    if (this.forceBlinking)
      this.Blink = EnergyBarCommons.Blink(this.effectBlinkRatePerSecond, ref this._effectBlinkAccum);
    else if (this.CanBlink())
      this.Blink = EnergyBarCommons.Blink(this.effectBlinkRatePerSecond, ref this._effectBlinkAccum);
    else
      this.Blink = false;
  }

  private bool CanBlink()
  {
    if (!this.effectBlink)
      return false;
    switch (this.effectBlinkOperator)
    {
      case SlicedRendererUGUI.BlinkOperator.LessThan:
        return (double) this.ValueF2 < (double) this.effectBlinkValue;
      case SlicedRendererUGUI.BlinkOperator.LessOrEqual:
        return (double) this.ValueF2 <= (double) this.effectBlinkValue;
      case SlicedRendererUGUI.BlinkOperator.GreaterThan:
        return (double) this.ValueF2 > (double) this.effectBlinkValue;
      case SlicedRendererUGUI.BlinkOperator.GreaterOrEqual:
        return (double) this.ValueF2 >= (double) this.effectBlinkValue;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  private void UpdateBurnEffect()
  {
    if ((UnityEngine.Object) this.imageBurn == (UnityEngine.Object) null)
      return;
    if (Mathf.Approximately(this.ValueFBurn, this.ValueF2))
    {
      this.imageBurn.enabled = false;
    }
    else
    {
      this.imageBurn.enabled = true;
      this.imageBurn.color = this.GetBurnColor();
      this.SetBarValue(this.imageBurn, this.ValueFBurn);
    }
  }

  private Color GetBurnColor()
  {
    Color localColor = this.effectBurnSprite.color;
    if (this.Blink)
      localColor = new Color(0.0f, 0.0f, 0.0f, 0.0f);
    return this.ComputeColor(localColor);
  }

  private void UpdateColor() => this.imageBar.color = this.ComputeBarColor();

  private Color ComputeBarColor()
  {
    Color localColor = Color.white;
    if (this.growDirection == EnergyBarBase.GrowDirection.ColorChange)
    {
      localColor = this.spriteBarGradient.Evaluate(this.energyBar.ValueF);
    }
    else
    {
      switch (this.spriteBarColorType)
      {
        case EnergyBarBase.ColorType.Solid:
          localColor = this.spriteBarColor;
          break;
        case EnergyBarBase.ColorType.Gradient:
          localColor = this.spriteBarGradient.Evaluate(this.energyBar.ValueF);
          break;
        default:
          MadDebug.Assert(false, "Unkwnown option: " + this.spriteBarColorType.ToString());
          break;
      }
    }
    if (this.Blink)
      localColor = this.effectBlinkColor;
    return this.ComputeColor(localColor);
  }

  public void UpdateRebuild()
  {
    if (!this.RebuildNeeded())
      return;
    this.Rebuild();
  }

  private bool RebuildNeeded()
  {
    int num = MadHashCode.Add(MadHashCode.Add(MadHashCode.Add(MadHashCode.Add(MadHashCode.Add(MadHashCode.Add(MadHashCode.AddList<EnergyBarUGUIBase.SpriteTex>(MadHashCode.AddList<EnergyBarUGUIBase.SpriteTex>(MadHashCode.Add(37, (UnityEngine.Object) this.spriteBar != (UnityEngine.Object) null ? this.spriteBar.GetInstanceID() : 0), this.spritesBackground), this.spritesForeground), (int) this.spriteBarColorType), (int) this.growDirection), (bool) (UnityEngine.Object) this.label), this.effectBurn), (object) this.effectBurnSprite), this.rectTransform.pivot);
    if (num == this.lastRebuildHash && !this.dirty)
      return false;
    this.lastRebuildHash = num;
    this.dirty = false;
    return true;
  }

  public override void Rebuild()
  {
    this.RemoveCreatedChildren();
    this.BuildBackgroundImages();
    if (this.effectBurn)
      this.BuildBurnBar();
    this.BuildBar();
    this.BuildForegroundImages();
    this.UpdateSize();
    this.MoveLabelToTop();
  }

  private void BuildBurnBar()
  {
    this.imageBurn = this.CreateChild<Image>("burn_bar");
    this.imageBurn.type = Image.Type.Sliced;
    this.imageBurn.sprite = this.imageBurn.sprite ?? this.spriteBar;
    this.imageBurn.SetNativeSize();
  }

  private void BuildBar()
  {
    this.imageBar = this.CreateChild<Image>("bar");
    this.imageBar.type = Image.Type.Sliced;
    this.imageBar.sprite = this.spriteBar;
    this.imageBar.SetNativeSize();
  }

  protected override Image.Type GetImageType() => Image.Type.Sliced;

  public enum BlinkOperator
  {
    LessThan,
    LessOrEqual,
    GreaterThan,
    GreaterOrEqual,
  }
}
