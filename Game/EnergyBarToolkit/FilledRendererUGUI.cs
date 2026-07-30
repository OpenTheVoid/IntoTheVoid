// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.FilledRendererUGUI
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
[RequireComponent(typeof (EnergyBar))]
public class FilledRendererUGUI : EnergyBarUGUIBase
{
  public Sprite spriteBar;
  public Material spriteBarMaterial;
  public EnergyBarBase.ColorType spriteBarColorType;
  public Color spriteBarColor = Color.white;
  public Gradient spriteBarGradient;
  public EnergyBarBase.GrowDirection growDirection;
  public float radialOffset;
  public float radialLength = 1f;
  public Vector3 barImageScale = new Vector3(1f, 1f, 1f);
  public Vector3 barImageOffset = new Vector3(0.0f, 0.0f, 0.0f);
  public Vector2 barImageRepeater = new Vector2(1f, 1f);
  public bool effectBlink;
  public float effectBlinkValue = 0.2f;
  public float effectBlinkRatePerSecond = 1f;
  public Color effectBlinkColor = new Color(1f, 1f, 1f, 0.0f);
  public FilledRendererUGUI.BlinkOperator effectBlinkOperator = FilledRendererUGUI.BlinkOperator.LessOrEqual;
  public bool effectFollow;
  public GameObject effectFollowObject;
  public Vector3 effectFollowOffset = Vector3.zero;
  public AnimationCurve effectFollowScaleX = AnimationCurve.Linear(0.0f, 1f, 1f, 1f);
  public AnimationCurve effectFollowScaleY = AnimationCurve.Linear(0.0f, 1f, 1f, 1f);
  public AnimationCurve effectFollowScaleZ = AnimationCurve.Linear(0.0f, 1f, 1f, 1f);
  public AnimationCurve effectFollowRotation = AnimationCurve.Linear(0.0f, 0.0f, 1f, 0.0f);
  public Gradient effectFollowColor;
  public bool effectTiled;
  public Sprite effectTiledSprite;
  public Vector2 effectTiledTiling = new Vector2(2f, 2f);
  public Vector2 effectTiledStartOffset = new Vector2(0.0f, 0.0f);
  public Vector2 effectTiledOffsetChangeSpeed = new Vector2(-1f, 0.0f);
  public Color effectTiledTint = Color.white;
  [SerializeField]
  private Image2 effectTilledImageBarMask;
  [SerializeField]
  private Image2 effectTilledImageTiles;
  [SerializeField]
  private int lastRebuildHash;
  [SerializeField]
  private bool dirty;
  [SerializeField]
  [FormerlySerializedAs("barImage")]
  private Image2 imageBar;
  [SerializeField]
  [FormerlySerializedAs("burnImage")]
  private Image2 imageBurn;
  private float _effectBlinkAccum;
  private float _lastValueF2;
  private float _lastValueFBurn;
  private bool _needsRebuild;
  private Vector2 _lastSize;
  private bool _isVisible = true;
  private Vector3 _lastBarScale = Vector3.zero;
  private Vector3 _lastBarPosition = Vector3.zero;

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
    if ((UnityEngine.Object) this.imageBar == (UnityEngine.Object) null)
    {
      this.dirty = true;
      this._needsRebuild = true;
    }
    this._lastValueF2 = -1f;
    this._lastValueFBurn = -1f;
    this._lastSize = this.rectTransform.rect.size;
  }

  protected override void Update()
  {
    base.Update();
    if (!this._isVisible && !this.gameObject.activeInHierarchy)
    {
      this._isVisible = this.gameObject.activeInHierarchy;
    }
    else
    {
      this._isVisible = this.gameObject.activeInHierarchy;
      if (this._needsRebuild || this.RebuildNeeded())
      {
        this.Rebuild();
        this._needsRebuild = false;
      }
      this.UpdateNonIntrusiveOptimized();
    }
  }

  private void UpdateNonIntrusiveOptimized()
  {
    Vector2 size = this.rectTransform.rect.size;
    if (size != this._lastSize)
    {
      this.UpdateSize();
      this._lastSize = size;
    }
    if ((UnityEngine.Object) this.imageBar != (UnityEngine.Object) null)
      this.UpdateBarScaleAndOffset();
    float valueF2 = this.ValueF2;
    if (!Mathf.Approximately(this._lastValueF2, valueF2))
    {
      this.UpdateValue();
      this._lastValueF2 = valueF2;
    }
    this.UpdateBlinkEffect();
    float valueFburn = this.ValueFBurn;
    if ((UnityEngine.Object) this.imageBurn != (UnityEngine.Object) null && (!Mathf.Approximately(this._lastValueFBurn, valueFburn) || this.Blink))
    {
      this.UpdateBurnEffect();
      this._lastValueFBurn = valueFburn;
    }
    if (this.effectTiled && (UnityEngine.Object) this.effectTilledImageTiles != (UnityEngine.Object) null)
      this.UpdateTiledEffect();
    if (this.effectFollow && (UnityEngine.Object) this.effectFollowObject != (UnityEngine.Object) null)
      this.UpdateFollowEffect();
    this.UpdateColor();
    if (!((UnityEngine.Object) this.imageBar != (UnityEngine.Object) null) || (double) this.imageBar.radialFillOffset == (double) this.radialOffset && (double) this.imageBar.radialFillLength == (double) this.radialLength)
      return;
    this.UpdateRadialOffset();
  }

  private void UpdateSize()
  {
    Vector2 size = this.rectTransform.rect.size;
    for (int index = 0; index < this.createdChildren.Count; ++index)
    {
      GameObject createdChild = this.createdChildren[index];
      if (!((UnityEngine.Object) createdChild == (UnityEngine.Object) null) && !((UnityEngine.Object) createdChild.gameObject == (UnityEngine.Object) null))
        this.SetSize(createdChild.GetComponent<RectTransform>(), size);
    }
  }

  private void UpdateNonIntrusive()
  {
    this.UpdateSize();
    this.UpdateBarScaleAndOffset();
    this.UpdateValue();
    this.UpdateBlinkEffect();
    this.UpdateBurnEffect();
    this.UpdateTiledEffect();
    this.UpdateFollowEffect();
    this.UpdateColor();
    this.UpdateRadialOffset();
  }

  private void UpdateBarScaleAndOffset()
  {
    if ((UnityEngine.Object) this.imageBar != (UnityEngine.Object) null)
    {
      Vector2 pivot = this.rectTransform.pivot;
      Rect rect = this.imageBar.rectTransform.rect;
      Vector3 localPosition = new Vector3(this.barImageOffset.x + (float) -((double) pivot.x - 0.5) * rect.width, this.barImageOffset.y + (float) -((double) pivot.y - 0.5) * rect.height, this.barImageOffset.z);
      MadGameObject.SetActive(this.imageBar.gameObject, true);
      if (this._lastBarScale != this.barImageScale)
      {
        MadTransform.SetLocalScale(this.imageBar.transform, this.barImageScale);
        this._lastBarScale = this.barImageScale;
      }
      if (this._lastBarPosition != localPosition)
      {
        MadTransform.SetLocalPosition(this.imageBar.transform, localPosition);
        this._lastBarPosition = localPosition;
      }
      if ((UnityEngine.Object) this.effectTilledImageBarMask != (UnityEngine.Object) null)
      {
        MadTransform.SetLocalScale(this.effectTilledImageBarMask.transform, this.barImageScale);
        MadTransform.SetLocalPosition(this.effectTilledImageBarMask.transform, localPosition);
      }
    }
    if (!((UnityEngine.Object) this.imageBurn != (UnityEngine.Object) null))
      return;
    Vector2 pivot1 = this.rectTransform.pivot;
    Rect rect1 = this.imageBurn.rectTransform.rect;
    Vector3 localPosition1 = new Vector3(this.barImageOffset.x + (float) -((double) pivot1.x - 0.5) * rect1.width, this.barImageOffset.y + (float) -((double) pivot1.y - 0.5) * rect1.height, this.barImageOffset.z);
    MadTransform.SetLocalScale(this.imageBurn.transform, this.barImageScale);
    MadTransform.SetLocalPosition(this.imageBurn.transform, localPosition1);
  }

  private void UpdateTiledEffect()
  {
    if (!this.effectTiled || (UnityEngine.Object) this.effectTilledImageTiles == (UnityEngine.Object) null)
      return;
    bool flag = false;
    if (this.effectTilledImageTiles.uvTiling != this.effectTiledTiling)
    {
      this.effectTilledImageTiles.uvTiling = this.effectTiledTiling;
      flag = true;
    }
    if (this.effectTilledImageTiles.color != this.effectTiledTint)
      this.effectTilledImageTiles.color = this.effectTiledTint;
    if (Application.isPlaying)
    {
      Vector2 vector2 = this.effectTiledOffsetChangeSpeed * Time.deltaTime;
      if (vector2 != Vector2.zero)
      {
        this.effectTilledImageTiles.uvOffset += vector2;
        flag = true;
      }
    }
    else if (this.effectTilledImageTiles.uvOffset != this.effectTiledStartOffset)
    {
      this.effectTilledImageTiles.uvOffset = this.effectTiledStartOffset;
      flag = true;
    }
    if (!flag)
      return;
    this.effectTilledImageTiles.SetVerticesDirty();
  }

  private void UpdateValue()
  {
    if ((UnityEngine.Object) this.imageBar == (UnityEngine.Object) null || Mathf.Approximately(this.imageBar.fillValue, this.ValueF2))
      return;
    this.imageBar.fillValue = this.ValueF2;
    this.imageBar.SetVerticesDirty();
    if (!((UnityEngine.Object) this.effectTilledImageBarMask != (UnityEngine.Object) null))
      return;
    this.effectTilledImageBarMask.fillValue = this.ValueF2;
    this.effectTilledImageBarMask.SetVerticesDirty();
  }

  public void ResetFillValue()
  {
    if ((UnityEngine.Object) this.imageBar != (UnityEngine.Object) null)
      this.imageBar.fillValue = 0.0f;
    if ((UnityEngine.Object) this.imageBurn != (UnityEngine.Object) null)
      this.imageBurn.fillValue = 0.0f;
    this._lastValueF2 = -1f;
    this._lastValueFBurn = -1f;
  }

  private void UpdateBlinkEffect()
  {
    if (!this.forceBlinking && !this.effectBlink)
      this.Blink = false;
    else if ((this.forceBlinking ? 1 : (this.CanBlink() ? 1 : 0)) != 0)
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
      case FilledRendererUGUI.BlinkOperator.LessThan:
        return (double) this.ValueF2 < (double) this.effectBlinkValue;
      case FilledRendererUGUI.BlinkOperator.LessOrEqual:
        return (double) this.ValueF2 <= (double) this.effectBlinkValue;
      case FilledRendererUGUI.BlinkOperator.GreaterThan:
        return (double) this.ValueF2 > (double) this.effectBlinkValue;
      case FilledRendererUGUI.BlinkOperator.GreaterOrEqual:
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
      this.imageBurn.fillValue = this.ValueFBurn;
    }
  }

  private void UpdateFollowEffect()
  {
    if (!this.effectFollow)
      return;
    this.UpdateEffectFollowDefaults();
    Color color = this.effectFollowColor.Evaluate(this.ValueF2);
    float x = this.effectFollowScaleX.Evaluate(this.ValueF2);
    float y = this.effectFollowScaleY.Evaluate(this.ValueF2);
    float z1 = this.effectFollowScaleZ.Evaluate(this.ValueF2);
    float z2 = this.effectFollowRotation.Evaluate(this.ValueF2) * 360f;
    if (!((UnityEngine.Object) this.effectFollowObject != (UnityEngine.Object) null))
      return;
    Vector3 position = this.imageBar.transform.TransformPoint((Vector3) this.EdgePosition());
    GameObject effectFollowObject = this.effectFollowObject;
    MadTransform.SetPosition(effectFollowObject.transform, position);
    MadTransform.SetLocalScale(effectFollowObject.transform, new Vector3(x, y, z1));
    if ((UnityEngine.Object) effectFollowObject.GetComponent<Renderer>() != (UnityEngine.Object) null)
      effectFollowObject.GetComponent<Renderer>().sharedMaterial.color = color;
    Vector3 vector3 = new Vector3(0.0f, 0.0f, z2);
    if (effectFollowObject.transform.localEulerAngles != vector3)
      effectFollowObject.transform.localEulerAngles = vector3;
    Graphic component = effectFollowObject.GetComponent<Graphic>();
    if (!(bool) (UnityEngine.Object) component)
      return;
    component.color = color;
  }

  private void UpdateEffectFollowDefaults()
  {
    if (this.effectFollowScaleX.length == 0)
      this.effectFollowScaleX = AnimationCurve.Linear(0.0f, 1f, 1f, 1f);
    if (this.effectFollowScaleY.length == 0)
      this.effectFollowScaleY = AnimationCurve.Linear(0.0f, 1f, 1f, 1f);
    if (this.effectFollowScaleZ.length == 0)
      this.effectFollowScaleZ = AnimationCurve.Linear(0.0f, 1f, 1f, 1f);
    if (this.effectFollowRotation.length != 0)
      return;
    this.effectFollowRotation = AnimationCurve.Linear(0.0f, 0.0f, 1f, 0.0f);
  }

  private Vector2 EdgePosition()
  {
    if ((UnityEngine.Object) this.spriteBar == (UnityEngine.Object) null)
      return Vector2.zero;
    Vector4 drawingDimensions = this.imageBar.GetDrawingDimensions(false);
    float x1 = drawingDimensions.x;
    float z = drawingDimensions.z;
    float y1 = drawingDimensions.y;
    double w = (double) drawingDimensions.w;
    float num1 = z - x1;
    double num2 = (double) y1;
    float num3 = (float) (w - num2);
    float x2 = x1 + num1 / 2f;
    float y2 = y1 + num3 / 2f;
    Vector2 vector2;
    switch (this.growDirection)
    {
      case EnergyBarBase.GrowDirection.LeftToRight:
        vector2 = new Vector2(x1 + num1 * this.ValueF2, y2);
        break;
      case EnergyBarBase.GrowDirection.RightToLeft:
        vector2 = new Vector2(x1 + num1 * this.ValueF2, y2);
        break;
      case EnergyBarBase.GrowDirection.BottomToTop:
        vector2 = new Vector2(x2, y1 + num3 * this.ValueF2);
        break;
      case EnergyBarBase.GrowDirection.TopToBottom:
        vector2 = new Vector2(x2, y1 + num3 * this.ValueF2);
        break;
      default:
        vector2 = Vector2.zero;
        break;
    }
    return new Vector2(vector2.x + this.effectFollowOffset.x, vector2.y + this.effectFollowOffset.y);
  }

  private Color GetBurnColor()
  {
    Color localColor = this.effectBurnSprite.color;
    if (this.Blink)
      localColor = new Color(0.0f, 0.0f, 0.0f, 0.0f);
    return this.ComputeColor(localColor);
  }

  private void UpdateColor()
  {
    Color barColor = this.ComputeBarColor();
    if ((UnityEngine.Object) this.imageBar == (UnityEngine.Object) null || (UnityEngine.Object) this.imageBar.gameObject == (UnityEngine.Object) null || this.imageBar.color == barColor)
      return;
    this.imageBar.color = barColor;
    if (!this.effectTiled)
      return;
    this.effectTilledImageTiles.color = EnergyBarBase.Multiply(new Color(1f, 1f, 1f, barColor.a), this.effectTiledTint);
  }

  private void UpdateRadialOffset()
  {
    if ((UnityEngine.Object) this.imageBar == (UnityEngine.Object) null)
      return;
    this.imageBar.radialFillOffset = this.radialOffset;
    this.imageBar.radialFillLength = this.radialLength;
    if (!(bool) (UnityEngine.Object) this.imageBurn)
      return;
    this.imageBurn.radialFillOffset = this.radialOffset;
    this.imageBurn.radialFillLength = this.radialLength;
  }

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
    int num = MadHashCode.Add(MadHashCode.Add(MadHashCode.Add(MadHashCode.Add(MadHashCode.Add(MadHashCode.Add(MadHashCode.Add(MadHashCode.Add(MadHashCode.Add(MadHashCode.AddList<EnergyBarUGUIBase.SpriteTex>(MadHashCode.AddList<EnergyBarUGUIBase.SpriteTex>(MadHashCode.Add(MadHashCode.Add(37, (UnityEngine.Object) this.spriteBar != (UnityEngine.Object) null ? this.spriteBar.GetInstanceID() : 0), (UnityEngine.Object) this.spriteBarMaterial != (UnityEngine.Object) null ? this.spriteBarMaterial.GetInstanceID() : 0), this.spritesBackground), this.spritesForeground), (int) this.spriteBarColorType), (int) this.growDirection), (bool) (UnityEngine.Object) this.label), this.effectBurn), (object) this.effectBurnSprite), this.rectTransform.pivot), this.effectTiled), (bool) (UnityEngine.Object) this.effectTiledSprite), this.barImageRepeater);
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
    if (this.effectTiled)
      this.BuildEffectTilled();
    this.BuildForegroundImages();
    this.UpdateSize();
    this.MoveLabelToTop();
  }

  public void ShowBar()
  {
    if (!(bool) (UnityEngine.Object) this.imageBar)
      return;
    this.imageBar.enabled = true;
  }

  public void HideBar()
  {
    if (!(bool) (UnityEngine.Object) this.imageBar)
      return;
    this.imageBar.enabled = false;
  }

  private void BuildBurnBar()
  {
    this.imageBurn = this.CreateChild<Image2>("burn_bar");
    this.imageBurn.sprite = !(bool) (UnityEngine.Object) this.effectBurnSprite.sprite ? this.spriteBar : this.effectBurnSprite.sprite;
    this.imageBurn.material = this.effectBurnSprite.material;
    this.imageBurn.SetNativeSize();
    this.imageBurn.growDirection = this.growDirection;
    this.imageBurn.uvTiling = this.barImageRepeater;
    this.imageBurn.gameObject.SafeAddComponent<CanvasRenderer>();
  }

  private void BuildBar()
  {
    this.imageBar = this.CreateChild<Image2>("bar");
    this.imageBar.sprite = this.spriteBar;
    this.imageBar.material = this.spriteBarMaterial;
    this.imageBar.SetNativeSize();
    this.imageBar.growDirection = this.growDirection;
    this.imageBar.readable = true;
    this.imageBar.uvTiling = this.barImageRepeater;
    this.imageBar.gameObject.SafeAddComponent<CanvasRenderer>();
  }

  private void BuildEffectTilled()
  {
    this.effectTilledImageBarMask = this.CreateChild<Image2>("bar_mask");
    this.effectTilledImageBarMask.sprite = this.spriteBar;
    this.effectTilledImageBarMask.SetNativeSize();
    this.effectTilledImageBarMask.growDirection = this.growDirection;
    this.effectTilledImageBarMask.readable = true;
    this.effectTilledImageBarMask.gameObject.AddComponent<Mask>().showMaskGraphic = false;
    this.effectTilledImageTiles = this.CreateChild<Image2>("tiles", this.effectTilledImageBarMask.transform);
    this.effectTilledImageTiles.sprite = this.effectTiledSprite;
  }

  public enum BlinkOperator
  {
    LessThan,
    LessOrEqual,
    GreaterThan,
    GreaterOrEqual,
  }
}
