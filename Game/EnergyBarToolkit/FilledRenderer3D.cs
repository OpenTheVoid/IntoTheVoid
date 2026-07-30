// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.FilledRenderer3D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

[ExecuteInEditMode]
[RequireComponent(typeof (EnergyBar))]
public class FilledRenderer3D : EnergyBar3DBase
{
  public Texture2D textureBar;
  public string atlasTextureBarGUID = "";
  public EnergyBarBase.ColorType textureBarColorType;
  public Color textureBarColor = Color.white;
  public Gradient textureBarGradient;
  public EnergyBarBase.GrowDirection growDirection;
  public float radialOffset;
  public float radialLength = 1f;
  public bool effectBlink;
  public float effectBlinkValue = 0.2f;
  public float effectBlinkRatePerSecond = 1f;
  public Color effectBlinkColor = new Color(1f, 1f, 1f, 0.0f);
  public bool effectFollow;
  public Object effectFollowObject;
  public AnimationCurve effectFollowScaleX;
  public AnimationCurve effectFollowScaleY;
  public AnimationCurve effectFollowScaleZ;
  public AnimationCurve effectFollowRotation;
  public Gradient effectFollowColor;
  [SerializeField]
  private bool effectFollowDefaultsSet;
  private MadSprite effectFollowSprite;
  private int lastRebuildHash;
  private bool dirty = true;
  private MadSprite spriteBar;
  private MadSprite spriteBurnBar;
  private float _effectBlinkAccum;

  public override EnergyBar3DBase.Pivot pivot
  {
    get => base.pivot;
    set
    {
      int num = base.pivot != value ? 1 : 0;
      base.pivot = value;
      if (num == 0)
        return;
      this.UpdatePivot();
    }
  }

  public bool forceBlinking { get; set; }

  private bool Blink { get; set; }

  private Color BarColor
  {
    get
    {
      Color localColor = Color.white;
      if (this.growDirection == EnergyBarBase.GrowDirection.ColorChange)
      {
        localColor = this.textureBarGradient.Evaluate(this.energyBar.ValueF);
      }
      else
      {
        switch (this.textureBarColorType)
        {
          case EnergyBarBase.ColorType.Solid:
            localColor = this.textureBarColor;
            break;
          case EnergyBarBase.ColorType.Gradient:
            localColor = this.textureBarGradient.Evaluate(this.energyBar.ValueF);
            break;
          default:
            MadDebug.Assert(false, "Unkwnown option: " + this.textureBarColorType.ToString());
            break;
        }
      }
      if (this.Blink)
        localColor = this.effectBlinkColor;
      return this.ComputeColor(localColor);
    }
  }

  private Color BurnColor
  {
    get
    {
      Color localColor = this.effectBurnTextureBarColor;
      if (this.Blink)
        localColor = new Color(0.0f, 0.0f, 0.0f, 0.0f);
      return this.ComputeColor(localColor);
    }
  }

  public override Rect DrawAreaRect
  {
    get
    {
      if ((Object) this.spriteBar != (Object) null && this.spriteBar.CanDraw())
        return this.spriteBar.GetBounds();
      if (!((Object) this.textureBar != (Object) null))
        return new Rect();
      Vector2 vector2 = EnergyBar3DBase.PivotOffset(this.pivot);
      float width = (float) this.textureBar.width;
      float height = (float) this.textureBar.height;
      return new Rect(vector2.x * width, (1f - vector2.y) * height, width, height);
    }
  }

  protected override void OnEnable()
  {
    base.OnEnable();
    if (this.effectFollowDefaultsSet)
      return;
    this.effectFollowScaleX = AnimationCurve.Linear(0.0f, 1f, 1f, 1f);
    this.effectFollowScaleY = AnimationCurve.Linear(0.0f, 1f, 1f, 1f);
    this.effectFollowScaleZ = AnimationCurve.Linear(0.0f, 1f, 1f, 1f);
    this.effectFollowRotation = AnimationCurve.Linear(0.0f, 0.0f, 1f, 0.0f);
    this.effectFollowDefaultsSet = true;
  }

  protected override void Update()
  {
    if (this.RebuildNeeded())
      this.Rebuild();
    base.Update();
    this.UpdateBlinkEffect();
    this.UpdateBar();
    this.UpdatePivot();
    this.UpdateFollowEffect();
  }

  private void UpdateBlinkEffect()
  {
    if (this.forceBlinking)
      this.Blink = EnergyBarCommons.Blink(this.effectBlinkRatePerSecond, ref this._effectBlinkAccum);
    else if (this.effectBlink)
      this.Blink = EnergyBarCommons.Blink(this.ValueF, this.effectBlinkValue, this.effectBlinkRatePerSecond, ref this._effectBlinkAccum);
    else
      this.Blink = false;
  }

  private void UpdateBar()
  {
    bool flag = this.IsVisible();
    if (this.effectBurn && (Object) this.spriteBurnBar != (Object) null)
    {
      this.spriteBurnBar.visible = flag;
      this.spriteBurnBar.tint = this.BurnColor;
      this.spriteBurnBar.fillValue = this.ValueFBurn;
      this.spriteBurnBar.radialFillOffset = this.radialOffset;
      this.spriteBurnBar.radialFillLength = this.radialLength;
    }
    if (!((Object) this.spriteBar != (Object) null))
      return;
    this.spriteBar.visible = flag;
    this.spriteBar.tint = this.BarColor;
    this.spriteBar.fillValue = this.ValueF2;
    this.spriteBar.radialFillOffset = this.radialOffset;
    this.spriteBar.radialFillLength = this.radialLength;
  }

  private void UpdatePivot()
  {
    MadSprite.PivotPoint pivotPoint = EnergyBar3DBase.Translate(this.pivot);
    if ((Object) this.spriteBar != (Object) null)
      this.spriteBar.pivotPoint = pivotPoint;
    if (!((Object) this.spriteBurnBar != (Object) null))
      return;
    this.spriteBurnBar.pivotPoint = pivotPoint;
  }

  private void UpdateFollowEffect()
  {
    if (!this.effectFollow)
      return;
    Color color = this.effectFollowColor.Evaluate(this.ValueF2);
    float x = this.effectFollowScaleX.Evaluate(this.ValueF2);
    float y = this.effectFollowScaleY.Evaluate(this.ValueF2);
    float z1 = this.effectFollowScaleZ.Evaluate(this.ValueF2);
    float z2 = this.effectFollowRotation.Evaluate(this.ValueF2) * 360f;
    if ((Object) this.effectFollowSprite != (Object) null)
    {
      MadTransform.SetLocalPosition(this.effectFollowSprite.transform, (Vector3) this.EdgePosition());
      MadTransform.SetLocalScale(this.effectFollowSprite.transform, new Vector3(x, y, z1));
      this.effectFollowSprite.tint = color;
      Vector3 vector3 = new Vector3(0.0f, 0.0f, z2);
      if (!(this.effectFollowSprite.transform.localEulerAngles != vector3))
        return;
      this.effectFollowSprite.transform.localEulerAngles = vector3;
    }
    else
    {
      if (!(this.effectFollowObject != (Object) null) || !(this.effectFollowObject is GameObject))
        return;
      Vector3 position = this.spriteBar.transform.TransformPoint((Vector3) this.EdgePosition());
      GameObject effectFollowObject = this.effectFollowObject as GameObject;
      MadTransform.SetPosition(effectFollowObject.transform, position);
      MadTransform.SetLocalScale(effectFollowObject.transform, new Vector3(x, y, z1));
      if ((Object) effectFollowObject.GetComponent<Renderer>() != (Object) null)
        effectFollowObject.GetComponent<Renderer>().sharedMaterial.color = color;
      Vector3 vector3 = new Vector3(0.0f, 0.0f, z2);
      if (!(effectFollowObject.transform.localEulerAngles != vector3))
        return;
      effectFollowObject.transform.localEulerAngles = vector3;
    }
  }

  private bool RebuildNeeded()
  {
    if ((Object) this.panel == (Object) null)
      return false;
    int current = EnergyBarBase.HashAdd(EnergyBarBase.HashAdd(EnergyBarBase.HashAdd(EnergyBarBase.HashAdd(EnergyBarBase.HashAdd(EnergyBarBase.HashAddTexture(EnergyBarBase.HashAdd(EnergyBarBase.HashAdd(EnergyBarBase.HashAdd(EnergyBarBase.HashAddArray(EnergyBarBase.HashAdd(EnergyBarBase.HashAddArray(EnergyBarBase.HashAdd(EnergyBarBase.HashAddArray(EnergyBarBase.HashAddTexture(EnergyBarBase.HashAddArray(EnergyBarBase.HashAdd(EnergyBarBase.HashAdd(MadHashCode.Add(37, (object) this.textureMode), (Object) this.panel), (object) this.textureMode), (object[]) this.texturesBackground), (Texture) this.textureBar), (object[]) this.texturesForeground), (Object) this.atlas), (object[]) this.atlasTexturesBackground), (object) this.atlasTextureBarGUID), (object[]) this.atlasTexturesForeground), this.guiDepth), (object) this.growDirection), this.effectBurn), (Texture) this.effectBurnTextureBar), (object) this.atlasEffectBurnTextureBarGUID), this.labelEnabled), (Object) this.labelFont), this.effectFollow), this.premultipliedAlpha);
    int num = !(this.effectFollowObject != (Object) null) || !(this.effectFollowObject is Texture) ? EnergyBarBase.HashAdd(current, this.effectFollowObject) : EnergyBarBase.HashAddTexture(current, this.effectFollowObject as Texture);
    if (num == this.lastRebuildHash && !this.dirty)
      return false;
    this.lastRebuildHash = num;
    this.dirty = false;
    return true;
  }

  protected override void Rebuild()
  {
    base.Rebuild();
    List<MadSprite> children = MadTransform.FindChildren<MadSprite>(this.transform, (MadTransform.Predicate<MadSprite>) (s => s.gameObject.hideFlags == HideFlags.HideInHierarchy));
    for (int index = 0; index < children.Count; ++index)
      MadGameObjectDestroy.SafeDestroy((Object) children[index].gameObject);
    int depth1 = this.BuildBackgroundTextures(this.guiDepth * 32 /*0x20*/);
    if ((Object) this.textureBar != (Object) null)
    {
      if (this.effectBurn)
      {
        this.spriteBurnBar = this.CreateHidden<MadSprite>("bar_effect_burn");
        this.spriteBurnBar.guiDepth = depth1++;
        if (this.TextureValid(this.effectBurnTextureBar, this.atlasEffectBurnTextureBarGUID))
          this.SetTexture(this.spriteBurnBar, this.effectBurnTextureBar, this.atlasEffectBurnTextureBarGUID);
        else
          this.SetTexture(this.spriteBurnBar, this.textureBar, this.atlasTextureBarGUID);
        this.spriteBurnBar.fillType = this.ToFillType(this.growDirection);
        this.spriteBurnBar.radialFillOffset = this.radialOffset;
        this.spriteBurnBar.radialFillLength = this.radialLength;
        MadGameObject.SetActive(this.spriteBurnBar.gameObject, true);
      }
      this.spriteBar = this.CreateHidden<MadSprite>("bar");
      this.spriteBar.guiDepth = depth1++;
      this.SetTexture(this.spriteBar, this.textureBar, this.atlasTextureBarGUID);
      this.spriteBar.fillType = this.ToFillType(this.growDirection);
      this.spriteBar.radialFillOffset = this.radialOffset;
      this.spriteBar.radialFillLength = this.radialLength;
    }
    int depth2 = this.BuildForegroundTextures(depth1);
    if (this.effectFollow && this.effectFollowObject != (Object) null && this.effectFollowObject is Texture2D)
    {
      this.effectFollowSprite = this.CreateHidden<MadSprite>("bar_effect_follow");
      this.effectFollowSprite.texture = this.effectFollowObject as Texture2D;
      this.effectFollowSprite.guiDepth = depth2++;
    }
    this.RebuildLabel(depth2);
    this.UpdateContainer();
  }

  private MadSprite.FillType ToFillType(EnergyBarBase.GrowDirection growDirection)
  {
    switch (growDirection)
    {
      case EnergyBarBase.GrowDirection.LeftToRight:
        return MadSprite.FillType.LeftToRight;
      case EnergyBarBase.GrowDirection.RightToLeft:
        return MadSprite.FillType.RightToLeft;
      case EnergyBarBase.GrowDirection.BottomToTop:
        return MadSprite.FillType.BottomToTop;
      case EnergyBarBase.GrowDirection.TopToBottom:
        return MadSprite.FillType.TopToBottom;
      case EnergyBarBase.GrowDirection.RadialCW:
        return MadSprite.FillType.RadialCW;
      case EnergyBarBase.GrowDirection.RadialCCW:
        return MadSprite.FillType.RadialCCW;
      case EnergyBarBase.GrowDirection.ExpandHorizontal:
        return MadSprite.FillType.ExpandHorizontal;
      case EnergyBarBase.GrowDirection.ExpandVertical:
        return MadSprite.FillType.ExpandVertical;
      case EnergyBarBase.GrowDirection.ColorChange:
        return MadSprite.FillType.None;
      default:
        MadDebug.Assert(false, "Unkwnown grow direction: " + growDirection.ToString());
        return MadSprite.FillType.None;
    }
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

  private Vector2 EdgePosition()
  {
    if ((Object) this.spriteBar == (Object) null)
      return Vector2.zero;
    float num1 = this.spriteBar.liveLeft * this.spriteBar.size.x;
    float num2 = this.spriteBar.liveRight * this.spriteBar.size.x;
    double num3 = (double) this.spriteBar.liveTop * (double) this.spriteBar.size.y;
    float num4 = this.spriteBar.liveBottom * this.spriteBar.size.y;
    float num5 = num2 - num1;
    double num6 = (double) num4;
    float num7 = (float) (num3 - num6);
    float x = num1 + num5 / 2f;
    float y = num4 + num7 / 2f;
    Vector2 vector2;
    switch (this.growDirection)
    {
      case EnergyBarBase.GrowDirection.LeftToRight:
        vector2 = new Vector2(num1 + num5 * this.ValueF2, y);
        break;
      case EnergyBarBase.GrowDirection.RightToLeft:
        vector2 = new Vector2(num1 + num5 * (1f - this.ValueF2), y);
        break;
      case EnergyBarBase.GrowDirection.BottomToTop:
        vector2 = new Vector2(x, num4 + num7 * (1f - this.ValueF2));
        break;
      case EnergyBarBase.GrowDirection.TopToBottom:
        vector2 = new Vector2(x, num4 + num7 * this.ValueF2);
        break;
      default:
        vector2 = Vector2.zero;
        break;
    }
    Vector2 offset = this.ComputeOffset();
    return new Vector2(vector2.x - offset.x, -vector2.y + offset.y);
  }

  private Vector2 ComputeOffset()
  {
    Rect drawAreaRect = this.DrawAreaRect;
    switch (this.pivot)
    {
      case EnergyBar3DBase.Pivot.Left:
        return new Vector2(0.0f, drawAreaRect.height / 2f);
      case EnergyBar3DBase.Pivot.Top:
        return new Vector2(drawAreaRect.width / 2f, 0.0f);
      case EnergyBar3DBase.Pivot.Right:
        return new Vector2(drawAreaRect.width, drawAreaRect.height / 2f);
      case EnergyBar3DBase.Pivot.Bottom:
        return new Vector2(drawAreaRect.width / 2f, drawAreaRect.height);
      case EnergyBar3DBase.Pivot.TopLeft:
        return Vector2.zero;
      case EnergyBar3DBase.Pivot.TopRight:
        return new Vector2(drawAreaRect.width, 0.0f);
      case EnergyBar3DBase.Pivot.BottomRight:
        return new Vector2(drawAreaRect.width, drawAreaRect.height);
      case EnergyBar3DBase.Pivot.BottomLeft:
        return new Vector2(0.0f, drawAreaRect.height);
      case EnergyBar3DBase.Pivot.Center:
        return new Vector2(drawAreaRect.width / 2f, drawAreaRect.height / 2f);
      default:
        Debug.LogError((object) ("Unknown pivot: " + this.pivot.ToString()));
        return Vector2.zero;
    }
  }
}
