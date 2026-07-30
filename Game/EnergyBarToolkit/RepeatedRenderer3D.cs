// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.RepeatedRenderer3D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

[ExecuteInEditMode]
[RequireComponent(typeof (EnergyBar))]
public class RepeatedRenderer3D : EnergyBar3DBase
{
  public Texture2D textureIcon;
  public Texture2D textureSlot;
  public string atlasTextureIconGUID;
  public string atlasTextureSlotGUID;
  public Color tintIcon = Color.white;
  public Color tintSlot = Color.white;
  public int repeatCount = 5;
  public Vector2 repeatPositionDelta = new Vector2(32f, 0.0f);
  public float repeatRotationDelta;
  public RepeatedRenderer3D.GrowType growType;
  public MadSprite.FillType fillDirection;
  private List<MadSprite> slotSprites = new List<MadSprite>();
  private List<MadSprite> iconSprites = new List<MadSprite>();
  private int lastRebuildHash;
  private bool dirty = true;

  public override EnergyBar3DBase.Pivot pivot
  {
    get => base.pivot;
    set
    {
      int num = base.pivot != value ? 1 : 0;
      base.pivot = value;
      if (num == 0)
        return;
      this.Rebuild();
    }
  }

  public override Rect DrawAreaRect
  {
    get
    {
      Rect rect;
      Vector2 iconSize;
      if (this.iconSprites != null && this.iconSprites.Count > 0 && (UnityEngine.Object) this.iconSprites[0] != (UnityEngine.Object) null)
      {
        rect = this.iconSprites[0].GetBounds();
        iconSize = new Vector2(rect.width, rect.height);
      }
      else if (!this.useAtlas && (UnityEngine.Object) this.textureIcon != (UnityEngine.Object) null)
      {
        iconSize = new Vector2((float) this.textureIcon.width, (float) this.textureIcon.height);
        rect = new Rect((float) (-(double) iconSize.x / 2.0), iconSize.y / 2f, iconSize.x, iconSize.y);
      }
      else
      {
        if (!this.useAtlas || !this.AtlasTextureValid(this.atlasTextureIconGUID))
          return new Rect();
        MadAtlas.Item obj = this.atlas.GetItem(this.atlasTextureIconGUID);
        iconSize = new Vector2((float) obj.pixelsWidth, (float) obj.pixelsHeight);
        rect = new Rect((float) (-(double) iconSize.x / 2.0), iconSize.y / 2f, iconSize.x, iconSize.y);
      }
      Vector2 drawAreaSize = this.ComputeDrawAreaSize(iconSize);
      Vector2 vector2 = this.LocalIconOffset(iconSize);
      return new Rect(rect.x + vector2.x, rect.y + vector2.y, drawAreaSize.x, drawAreaSize.y);
    }
  }

  public event Action<MadSprite> onIconShow;

  public event Action<MadSprite> onIconHide;

  public MadSprite GetSlotSprite(int index) => this.slotSprites[index];

  public MadSprite GetIconSprite(int index) => this.iconSprites[index];

  private new void Start() => base.Start();

  protected override void Update()
  {
    base.Update();
    if (this.RebuildNeeded())
      this.Rebuild();
    if ((UnityEngine.Object) this.panel == (UnityEngine.Object) null)
      return;
    this.UpdateBar();
    this.UpdateVisible();
  }

  private void UpdateBar()
  {
    if (this.iconSprites == null || this.iconSprites.Count != this.repeatCount)
      return;
    double f = (double) this.ValueF2 * (double) this.repeatCount;
    int num1 = (int) Mathf.Floor((float) f);
    float num2 = (float) f - (float) num1;
    for (int index = 0; index < this.repeatCount; ++index)
    {
      MadSprite iconSprite = this.iconSprites[index];
      if (this.slotSprites.Count > 0)
        this.UpdateSlot(this.slotSprites[index]);
      if (index < num1)
        this.SetIconVisible(iconSprite);
      else if (index > num1)
      {
        this.SetIconInvisible(iconSprite);
      }
      else
      {
        if ((double) num2 == 0.0)
          this.SetIconInvisible(iconSprite);
        else
          this.SetIconVisible(iconSprite);
        switch (this.growType)
        {
          case RepeatedRenderer3D.GrowType.None:
            continue;
          case RepeatedRenderer3D.GrowType.Grow:
            iconSprite.transform.localScale = new Vector3(num2, num2, num2);
            continue;
          case RepeatedRenderer3D.GrowType.Fade:
            iconSprite.tint = Color.Lerp(this.IconTintTransparent, this.tintIcon, num2);
            continue;
          case RepeatedRenderer3D.GrowType.Fill:
            iconSprite.fillType = this.fillDirection;
            iconSprite.fillValue = num2;
            continue;
          default:
            Debug.Log((object) ("Unknown grow type: " + this.growType.ToString()));
            continue;
        }
      }
    }
  }

  private void SetIconVisible(MadSprite sprite)
  {
    int num = !sprite.visible ? 1 : 0;
    sprite.tint = this.ComputeColor(this.tintIcon);
    sprite.fillValue = 1f;
    MadTransform.SetLocalScale(sprite.transform, 1f);
    sprite.visible = true;
    if (num == 0 || this.onIconShow == null)
      return;
    this.onIconShow(sprite);
  }

  private void UpdateSlot(MadSprite sprite)
  {
    if (!((UnityEngine.Object) sprite != (UnityEngine.Object) null))
      return;
    sprite.tint = this.ComputeColor(this.tintSlot);
    MadTransform.SetLocalScale(sprite.transform, 1f);
  }

  private void SetIconInvisible(MadSprite sprite)
  {
    int num = sprite.visible ? 1 : 0;
    sprite.visible = false;
    if (num == 0 || this.onIconHide == null)
      return;
    this.onIconHide(sprite);
  }

  private void UpdateVisible()
  {
    bool flag = this.IsVisible();
    if (flag)
      return;
    foreach (MadSprite iconSprite in this.iconSprites)
      iconSprite.visible = flag;
    foreach (MadSprite slotSprite in this.slotSprites)
      slotSprite.visible = flag;
  }

  private Color IconTintTransparent
  {
    get => new Color(this.tintIcon.r, this.tintIcon.g, this.tintIcon.g, 0.0f);
  }

  private bool RebuildNeeded()
  {
    if ((UnityEngine.Object) this.panel == (UnityEngine.Object) null)
      return false;
    MadHashCode madHashCode = new MadHashCode();
    madHashCode.AddEnumerable((IEnumerable) this.texturesBackground);
    madHashCode.Add((object) this.atlas);
    madHashCode.Add((object) this.textureIcon);
    madHashCode.Add((object) this.textureSlot);
    madHashCode.Add((object) this.atlasTextureIconGUID);
    madHashCode.Add((object) this.atlasTextureSlotGUID);
    madHashCode.Add((object) this.repeatCount);
    madHashCode.Add((object) this.repeatPositionDelta);
    madHashCode.Add((object) this.repeatRotationDelta);
    madHashCode.Add((object) this.guiDepth);
    madHashCode.Add((object) this.growType);
    madHashCode.Add((object) this.fillDirection);
    madHashCode.Add((object) this.labelEnabled);
    madHashCode.Add((object) this.labelFont);
    madHashCode.Add((object) this.pivot);
    madHashCode.Add((object) this.premultipliedAlpha);
    int hashCode = madHashCode.GetHashCode();
    if (hashCode == this.lastRebuildHash && !this.dirty)
      return false;
    this.lastRebuildHash = hashCode;
    this.dirty = false;
    return true;
  }

  protected override void Rebuild()
  {
    base.Rebuild();
    this.RebuildClear();
    this.RebuildLabel(this.RebuildBuild());
    this.UpdateBar();
    this.UpdateContainer();
  }

  private void RebuildClear()
  {
    this.iconSprites.Clear();
    this.slotSprites.Clear();
  }

  private int RebuildBuild() => this.BuildTextures(this.guiDepth * 32 /*0x20*/);

  private int BuildTextures(int depth)
  {
    Vector2 zero = Vector2.zero;
    float num = 0.0f;
    for (int index = 0; index < this.repeatCount; ++index)
    {
      if (this.TextureValid(this.textureSlot, this.atlasTextureSlotGUID))
      {
        MadSprite hidden = this.CreateHidden<MadSprite>($"slot_{index + 1:D2}");
        this.SetTexture(hidden, this.textureSlot, this.atlasTextureSlotGUID);
        hidden.transform.localPosition = (Vector3) zero;
        hidden.transform.localEulerAngles = new Vector3(0.0f, 0.0f, num);
        Vector2 vector2 = this.RotateVector(this.LocalIconOffset(hidden.size), num);
        hidden.transform.localPosition += (Vector3) vector2;
        hidden.guiDepth = depth++;
        this.slotSprites.Add(hidden);
      }
      if (this.TextureValid(this.textureIcon, this.atlasTextureIconGUID))
      {
        MadSprite hidden = this.CreateHidden<MadSprite>($"icon_{index + 1:D2}");
        this.SetTexture(hidden, this.textureIcon, this.atlasTextureIconGUID);
        hidden.transform.localPosition = (Vector3) zero;
        hidden.transform.localEulerAngles = new Vector3(0.0f, 0.0f, num);
        Vector2 vector2 = this.RotateVector(this.LocalIconOffset(hidden.size), num);
        hidden.transform.localPosition += (Vector3) vector2;
        hidden.guiDepth = depth++;
        this.iconSprites.Add(hidden);
      }
      num += this.repeatRotationDelta;
      Vector2 vector2_1 = this.RotateVector(this.repeatPositionDelta, num);
      zero += vector2_1;
    }
    return depth;
  }

  private Vector2 RotateVector(Vector2 v, float degrees)
  {
    double f = Math.PI / 180.0 * (double) degrees;
    float num1 = Mathf.Cos((float) f);
    float num2 = Mathf.Sin((float) f);
    return new Vector2((float) ((double) v.x * (double) num1 - (double) v.y * (double) num2), (float) ((double) v.x * (double) num2 + (double) v.y * (double) num1));
  }

  private Vector2 LocalIconOffset(Vector2 iconSize)
  {
    Vector2 vector2 = new Vector2(iconSize.x / 2f, iconSize.y / 2f);
    Vector2 drawAreaSize = this.ComputeDrawAreaSize(iconSize);
    float x = drawAreaSize.x;
    float y = drawAreaSize.y;
    float num1 = x / 2f;
    float num2 = y / 2f;
    switch (this.pivot)
    {
      case EnergyBar3DBase.Pivot.Left:
        return vector2 + new Vector2(0.0f, -num2);
      case EnergyBar3DBase.Pivot.Top:
        return vector2 + new Vector2(-num1, -y);
      case EnergyBar3DBase.Pivot.Right:
        return vector2 + new Vector2(-x, -num2);
      case EnergyBar3DBase.Pivot.Bottom:
        return vector2 + new Vector2(-num1, 0.0f);
      case EnergyBar3DBase.Pivot.TopLeft:
        return vector2 + new Vector2(0.0f, -y);
      case EnergyBar3DBase.Pivot.TopRight:
        return vector2 + new Vector2(-x, -y);
      case EnergyBar3DBase.Pivot.BottomRight:
        return vector2 + new Vector2(-x, 0.0f);
      case EnergyBar3DBase.Pivot.BottomLeft:
        return vector2;
      case EnergyBar3DBase.Pivot.Center:
        return vector2 + new Vector2(-num1, -num2);
      default:
        Debug.Log((object) ("Unknown pivot point: " + this.pivot.ToString()));
        return Vector2.zero;
    }
  }

  private Vector2 ComputeDrawAreaSize(Vector2 iconSize)
  {
    return new Vector2(iconSize.x + this.repeatPositionDelta.x * (float) (this.repeatCount - 1), iconSize.y + this.repeatPositionDelta.y * (float) (this.repeatCount - 1));
  }

  public enum GrowType
  {
    None,
    Grow,
    Fade,
    Fill,
  }

  public enum CutDirection
  {
    LeftToRight,
    TopToBottom,
    RightToLeft,
    BottomToTop,
  }
}
