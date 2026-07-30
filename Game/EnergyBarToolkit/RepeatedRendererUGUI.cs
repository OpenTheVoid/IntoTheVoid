// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.RepeatedRendererUGUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

[SelectionBase]
[ExecuteInEditMode]
[RequireComponent(typeof (EnergyBar))]
public class RepeatedRendererUGUI : EnergyBarUGUIBase
{
  public EnergyBarUGUIBase.SpriteTex spriteIcon = new EnergyBarUGUIBase.SpriteTex();
  public EnergyBarUGUIBase.SpriteTex spriteSlot = new EnergyBarUGUIBase.SpriteTex();
  public int repeatCount = 5;
  public Vector2 repeatPositionDelta = new Vector2(32f, 0.0f);
  public float repeatRotation;
  public bool repeatKeepOrientation;
  public bool repeatKeepPosition;
  public RepeatedRendererUGUI.GrowType growType;
  public EnergyBarBase.GrowDirection growDirection;
  public bool effectBlink;
  public float effectBlinkValue = 0.2f;
  public float effectBlinkRatePerSecond = 1f;
  public Color effectBlinkColor = new Color(1f, 1f, 1f, 0.0f);
  public RepeatedRendererUGUI.BlinkOperator effectBlinkOperator = RepeatedRendererUGUI.BlinkOperator.LessOrEqual;
  [SerializeField]
  private int lastRebuildHash;
  private bool dirty;
  [SerializeField]
  private List<Image2> slotImages = new List<Image2>(32 /*0x20*/);
  [SerializeField]
  private List<Image2> iconImages = new List<Image2>(32 /*0x20*/);
  [SerializeField]
  private List<Vector2> originPositions = new List<Vector2>(32 /*0x20*/);
  [SerializeField]
  private Vector2 sizeOrigin;
  [SerializeField]
  private Vector2 scaleRatio = Vector2.one;
  private float _effectBlinkAccum;

  public bool forceBlinking { get; set; }

  private bool Blink { get; set; }

  private Color IconTintTransparent
  {
    get
    {
      return new Color(this.spriteIcon.color.r, this.spriteIcon.color.g, this.spriteIcon.color.g, 0.0f);
    }
  }

  public override void SetNativeSize()
  {
    if (this.spriteIcon == null)
    {
      this.Rebuild();
      if (this.spriteIcon == null)
      {
        Debug.LogWarning((object) "Cannot resize bar that has not been created yet");
        return;
      }
    }
    this.SetSize(this.rectTransform, this.ComputeNativeSize());
  }

  private Vector2 ComputeNativeSize()
  {
    if ((UnityEngine.Object) this.spriteIcon.sprite == (UnityEngine.Object) null)
      return Vector2.zero;
    Rect rect = this.spriteIcon.sprite.rect;
    int num1 = Mathf.RoundToInt(rect.width);
    rect = this.spriteIcon.sprite.rect;
    int num2 = Mathf.RoundToInt(rect.height);
    return new Vector2((float) (int) ((double) num1 + (double) Mathf.Abs(this.repeatPositionDelta.x * (float) (this.repeatCount - 1))), (float) (int) ((double) num2 + (double) Mathf.Abs(this.repeatPositionDelta.y * (float) (this.repeatCount - 1))));
  }

  public Image2 GetIconImage(int index) => this.iconImages[index];

  public Image2 GetSlotImage(int index) => this.slotImages[index];

  public int GetIconCount() => this.repeatCount;

  public int GetFullyVisibleIconCount()
  {
    return (int) Mathf.Floor(this.ValueF2 * (float) this.repeatCount);
  }

  public int GetVisibleIconCount() => (int) Mathf.Ceil(this.ValueF2 * (float) this.repeatCount);

  protected override void Update()
  {
    base.Update();
    this.UpdateRebuild();
    this.UpdateBar();
    this.UpdateBlinkEffect();
    this.UpdateVisible();
    this.UpdateSize();
  }

  private void OnValidate() => this.repeatCount = Mathf.Max(1, this.repeatCount);

  private void UpdateBar()
  {
    if (this.iconImages.Count == 0)
      return;
    double f = (double) this.ValueF2 * (double) this.repeatCount;
    int num1 = (int) Mathf.Floor((float) f);
    float num2 = (float) f - (float) num1;
    for (int index = 0; index < this.repeatCount; ++index)
    {
      Image2 iconImage = this.iconImages[index];
      if (this.slotImages.Count > 0)
        this.UpdateSlot(this.slotImages[index]);
      if (index < num1)
        this.SetIconVisible(iconImage);
      else if (index > num1)
      {
        this.SetIconInvisible(iconImage);
      }
      else
      {
        switch (this.growType)
        {
          case RepeatedRendererUGUI.GrowType.None:
            if (Mathf.Approximately(num2, 0.0f))
            {
              this.SetIconInvisible(iconImage);
              continue;
            }
            this.SetIconVisible(iconImage);
            continue;
          case RepeatedRendererUGUI.GrowType.Grow:
            this.SetIconVisible(iconImage, num2);
            continue;
          case RepeatedRendererUGUI.GrowType.Fade:
            this.SetIconVisible(iconImage);
            iconImage.color = Color.Lerp(this.IconTintTransparent, this.spriteIcon.color, num2);
            continue;
          case RepeatedRendererUGUI.GrowType.Fill:
            this.SetIconVisible(iconImage);
            iconImage.growDirection = this.growDirection;
            iconImage.fillValue = num2;
            continue;
          default:
            Debug.Log((object) ("Unknown grow type: " + this.growType.ToString()));
            continue;
        }
      }
    }
  }

  private void UpdateSize()
  {
    if ((UnityEngine.Object) this.spriteIcon.sprite == (UnityEngine.Object) null)
      return;
    Vector2 nativeSize = this.ComputeNativeSize();
    Vector2 size = this.rectTransform.rect.size;
    this.scaleRatio = new Vector2(size.x / nativeSize.x, size.y / nativeSize.y);
    Rect rect = this.spriteIcon.sprite.rect;
    for (int index = 0; index < this.iconImages.Count; ++index)
      this.UpdateSpriteSize(this.originPositions[index], this.iconImages[index], rect);
    for (int index = 0; index < this.slotImages.Count; ++index)
      this.UpdateSpriteSize(this.originPositions[index], this.slotImages[index], rect);
  }

  private void UpdateSpriteSize(Vector2 originPosition, Image2 image, Rect spriteRect)
  {
    float x = originPosition.x * this.scaleRatio.x;
    float y = originPosition.y * this.scaleRatio.y;
    MadTransform.SetLocalPosition((Transform) image.rectTransform, new Vector3(x, y));
    this.SetSize(image.rectTransform, new Vector2(spriteRect.width * this.scaleRatio.x, spriteRect.height * this.scaleRatio.y));
  }

  private void SetIconVisible(Image2 image, float scale = 1f)
  {
    image.color = this.ComputeColor(this.spriteIcon.color);
    image.fillValue = 1f;
    MadTransform.SetLocalScale(image.transform, new Vector3(scale, scale, scale));
    image.enabled = true;
  }

  private void UpdateSlot(Image2 image)
  {
    if (!((UnityEngine.Object) image != (UnityEngine.Object) null))
      return;
    image.color = this.ComputeColor(this.spriteSlot.color);
  }

  private void SetIconInvisible(Image2 image) => image.enabled = false;

  private void UpdateVisible()
  {
    if (!this.IsVisible())
    {
      for (int index = 0; index < this.iconImages.Count; ++index)
        this.iconImages[index].enabled = false;
      for (int index = 0; index < this.slotImages.Count; ++index)
        this.slotImages[index].enabled = false;
    }
    else
    {
      if (!this.Blink)
        return;
      for (int index = 0; index < this.iconImages.Count; ++index)
        this.iconImages[index].enabled = false;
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
      case RepeatedRendererUGUI.BlinkOperator.LessThan:
        return (double) this.ValueF2 < (double) this.effectBlinkValue;
      case RepeatedRendererUGUI.BlinkOperator.LessOrEqual:
        return (double) this.ValueF2 <= (double) this.effectBlinkValue;
      case RepeatedRendererUGUI.BlinkOperator.GreaterThan:
        return (double) this.ValueF2 > (double) this.effectBlinkValue;
      case RepeatedRendererUGUI.BlinkOperator.GreaterOrEqual:
        return (double) this.ValueF2 >= (double) this.effectBlinkValue;
      default:
        throw new ArgumentOutOfRangeException();
    }
  }

  private void UpdateRebuild()
  {
    if (!this.RebuildNeeded())
      return;
    this.Rebuild();
  }

  private bool RebuildNeeded()
  {
    if (this.iconImages.Count == 0 && this.spriteIcon != null && this.repeatCount != 0 || this.iconImages.Count > 0 && (UnityEngine.Object) this.iconImages[0] == (UnityEngine.Object) null)
      return true;
    int num = MadHashCode.Add(MadHashCode.Add(MadHashCode.Add(MadHashCode.Add(MadHashCode.Add(MadHashCode.Add(MadHashCode.Add(MadHashCode.Add(37, (object) this.spriteIcon), (object) this.spriteSlot), this.repeatCount), this.repeatPositionDelta), this.repeatRotation), this.repeatKeepOrientation), this.repeatKeepPosition), this.rectTransform.pivot);
    if (num == this.lastRebuildHash && !this.dirty)
      return false;
    this.lastRebuildHash = num;
    this.dirty = false;
    return true;
  }

  public override void Rebuild()
  {
    this.RemoveCreatedChildren();
    this.iconImages.Clear();
    this.slotImages.Clear();
    this.originPositions.Clear();
    this.BuildIconsAndSlots();
    this.MoveLabelToTop();
  }

  private void BuildIconsAndSlots()
  {
    Vector2 zero1 = Vector2.zero;
    Vector2 zero2 = Vector2.zero;
    bool hasMinMax = false;
    for (int count = 0; count < this.repeatCount; ++count)
    {
      if ((UnityEngine.Object) this.spriteSlot.sprite != (UnityEngine.Object) null)
      {
        Image2 child = this.CreateChild<Image2>($"slot_{count + 1:D2}");
        child.sprite = this.spriteSlot.sprite;
        child.color = this.spriteSlot.color;
        child.material = this.spriteSlot.material;
        child.transform.localPosition = (Vector3) this.ComputePosition(count);
        if (this.repeatKeepOrientation)
          child.transform.localRotation = Quaternion.identity;
        else
          child.transform.localRotation = Quaternion.Euler(0.0f, 0.0f, this.repeatRotation * (float) count);
        this.slotImages.Add(child);
        this.Expand(ref zero1, ref zero2, ref hasMinMax, child.rectTransform);
      }
      if ((UnityEngine.Object) this.spriteIcon.sprite != (UnityEngine.Object) null)
      {
        Image2 child = this.CreateChild<Image2>($"icon_{count + 1:D2}");
        child.sprite = this.spriteIcon.sprite;
        child.color = this.spriteIcon.color;
        child.material = this.spriteIcon.material;
        child.transform.localPosition = (Vector3) this.ComputePosition(count);
        if (this.repeatKeepOrientation)
          child.transform.localRotation = Quaternion.identity;
        else
          child.transform.localRotation = Quaternion.Euler(0.0f, 0.0f, this.repeatRotation * (float) count);
        this.iconImages.Add(child);
        this.Expand(ref zero1, ref zero2, ref hasMinMax, child.rectTransform);
      }
    }
    this.sizeOrigin = this.ComputeNativeSize();
    this.SetNativeSize();
    Vector2 vector2_1 = new Vector2((float) (0.5 * (double) this.sizeOrigin.x - (double) this.rectTransform.pivot.x * (double) this.sizeOrigin.x), (float) (0.5 * (double) this.sizeOrigin.y - (double) this.rectTransform.pivot.y * (double) this.sizeOrigin.y));
    Vector2 vector2_2 = -this.repeatPositionDelta * (float) (this.repeatCount - 1) * 0.5f;
    for (int index = 0; index < this.slotImages.Count; ++index)
      this.slotImages[index].rectTransform.localPosition = (Vector3) (this.ComputePosition(index) + (vector2_2 + vector2_1));
    for (int index = 0; index < this.iconImages.Count; ++index)
    {
      Image2 iconImage = this.iconImages[index];
      iconImage.rectTransform.localPosition = (Vector3) (this.ComputePosition(index) + (vector2_2 + vector2_1));
      this.originPositions.Add((Vector2) iconImage.rectTransform.localPosition);
    }
    if (!(this.scaleRatio != Vector2.one))
      return;
    Vector2 size = this.rectTransform.rect.size;
    size.x *= this.scaleRatio.x;
    size.y *= this.scaleRatio.y;
    this.SetSize(this.rectTransform, size);
    this.UpdateSize();
  }

  private Vector2 ComputePosition(int count)
  {
    if (this.repeatKeepPosition || Mathf.Approximately(0.0f, this.repeatRotation))
      return this.repeatPositionDelta * (float) count;
    Vector2 zero = Vector2.zero;
    float num1 = Vector2.Angle(Vector2.right, this.repeatPositionDelta.normalized);
    for (int index = 0; index < count; ++index)
    {
      num1 += this.repeatRotation;
      float num2 = Mathf.Sin((float) Math.PI / 180f * num1);
      float num3 = Mathf.Cos((float) Math.PI / 180f * num1);
      zero += new Vector2(num3 * this.repeatPositionDelta.magnitude, num2 * this.repeatPositionDelta.magnitude);
    }
    return zero;
  }

  private void Expand(ref Vector2 min, ref Vector2 max, ref bool hasMinMax, RectTransform tr)
  {
    Rect rect = tr.rect;
    float num1 = rect.xMin + tr.localPosition.x;
    float num2 = rect.xMax + tr.localPosition.x;
    float num3 = rect.yMin + tr.localPosition.y;
    float num4 = rect.yMax + tr.localPosition.y;
    if (!hasMinMax)
    {
      min.x = num1;
      min.y = num3;
      max.x = num2;
      max.y = num4;
      hasMinMax = true;
    }
    else
    {
      if ((double) num1 < (double) min.x)
        min.x = num1;
      if ((double) num3 < (double) min.y)
        min.y = num3;
      if ((double) num2 > (double) max.x)
        max.x = num2;
      if ((double) num4 <= (double) max.y)
        return;
      max.y = num4;
    }
  }

  public enum GrowType
  {
    None,
    Grow,
    Fade,
    Fill,
  }

  public enum BlinkOperator
  {
    LessThan,
    LessOrEqual,
    GreaterThan,
    GreaterOrEqual,
  }
}
