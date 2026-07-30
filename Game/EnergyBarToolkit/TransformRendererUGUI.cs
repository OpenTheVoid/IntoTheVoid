// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.TransformRendererUGUI
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.UI;

#nullable disable
namespace EnergyBarToolkit;

[RequireComponent(typeof (EnergyBar))]
[ExecuteInEditMode]
public class TransformRendererUGUI : EnergyBarUGUIBase
{
  public EnergyBarUGUIBase.SpriteTex spriteObject = new EnergyBarUGUIBase.SpriteTex();
  public Vector2 spriteObjectPivot = new Vector2(0.5f, 0.5f);
  public bool transformTranslate;
  public bool transformRotate;
  public bool transformScale;
  public EnergyBarBase.TranslateFunction translateFunction = new EnergyBarBase.TranslateFunction();
  public EnergyBarBase.RotateFunction rotateFunction = new EnergyBarBase.RotateFunction();
  public EnergyBarBase.ScaleFunction scaleFunction = new EnergyBarBase.ScaleFunction();
  [SerializeField]
  private const int BuildVersion = 1;
  [SerializeField]
  private int lastRebuildHash;
  [SerializeField]
  private bool dirty;
  [SerializeField]
  private Image imageObject;
  [SerializeField]
  private Transform imageObjectContainer;

  public override void SetNativeSize()
  {
    Vector2? nativeSize = this.ComputeNativeSize();
    if (!nativeSize.HasValue)
      return;
    this.SetSize(this.rectTransform, nativeSize.Value);
  }

  private Vector2? ComputeNativeSize()
  {
    Sprite sprite = this.FirstBackgroundOrForegroundSprite();
    if ((Object) sprite == (Object) null)
    {
      this.Rebuild();
      if ((Object) sprite == (Object) null)
      {
        Debug.LogWarning((object) "Cannot resize bar that has not been created yet");
        return new Vector2?();
      }
    }
    return new Vector2?(new Vector2(sprite.rect.width, sprite.rect.height));
  }

  private Sprite FirstBackgroundOrForegroundSprite()
  {
    for (int index = 0; index < this.spritesBackground.Count; ++index)
    {
      EnergyBarUGUIBase.SpriteTex spriteTex = this.spritesBackground[index];
      if (spriteTex != null && (Object) spriteTex.sprite != (Object) null)
        return spriteTex.sprite;
    }
    for (int index = 0; index < this.spritesForeground.Count; ++index)
    {
      EnergyBarUGUIBase.SpriteTex spriteTex = this.spritesForeground[index];
      if (spriteTex != null && (Object) spriteTex.sprite != (Object) null)
        return spriteTex.sprite;
    }
    return (Sprite) null;
  }

  protected override void Update()
  {
    base.Update();
    this.UpdateRebuild();
    if (!this.IsValid())
      return;
    this.UpdateColor();
    this.UpdateAnchor();
    this.UpdateSize();
    this.UpdateTransform();
  }

  private void UpdateAnchor() => this.imageObject.rectTransform.pivot = this.spriteObjectPivot;

  private void UpdateSize()
  {
    RectTransform rectTransform = this.rectTransform;
    Rect rect;
    for (int index = 0; index < this.createdChildren.Count; ++index)
    {
      GameObject createdChild = this.createdChildren[index];
      if (!((Object) createdChild.gameObject == (Object) this.imageObject.gameObject))
      {
        RectTransform component = createdChild.GetComponent<RectTransform>();
        if ((Object) component != (Object) null)
        {
          RectTransform rt = component;
          rect = rectTransform.rect;
          Vector2 size = rect.size;
          this.SetSize(rt, size);
        }
      }
    }
    Vector2 nativeSize;
    if (!this.TryGetNativeSize(out nativeSize))
      return;
    Vector3 localScale = default;
    ref Vector3 local = ref localScale;
    rect = rectTransform.rect;
    double x = (double) rect.width / (double) nativeSize.x;
    rect = rectTransform.rect;
    double y = (double) rect.height / (double) nativeSize.y;
    local = new Vector3((float) x, (float) y, 1f);
    MadTransform.SetLocalScale(this.imageObjectContainer.transform, localScale);
  }

  private bool TryGetNativeSize(out Vector2 nativeSize)
  {
    for (int index = 0; index < this.createdChildren.Count; ++index)
    {
      GameObject createdChild = this.createdChildren[index];
      if (!((Object) createdChild.gameObject == (Object) this.imageObject.gameObject))
      {
        Image component = createdChild.GetComponent<Image>();
        if ((Object) component != (Object) null)
        {
          nativeSize = component.sprite.rect.size;
          return true;
        }
      }
    }
    nativeSize = Vector2.zero;
    return false;
  }

  private void UpdateColor()
  {
    if (!((Object) this.imageObject != (Object) null))
      return;
    this.imageObject.color = this.ComputeColor(this.spriteObject.color);
    this.imageObject.material = this.spriteObject.material;
  }

  private void UpdateTransform()
  {
    if (this.transformTranslate)
    {
      Vector2 vector2 = this.translateFunction.Value(this.ValueF2);
      Vector2 nativeSize;
      if (this.TryGetNativeSize(out nativeSize))
        this.imageObject.transform.localPosition = (Vector3) new Vector2(vector2.x * nativeSize.x, vector2.y * nativeSize.y);
    }
    if (this.transformRotate)
    {
      Quaternion quaternion = Quaternion.identity * Quaternion.Inverse(this.rotateFunction.Value(this.ValueF2));
      if (this.imageObject.transform.localRotation != quaternion)
        this.imageObject.transform.localRotation = quaternion;
    }
    if (!this.transformScale)
      return;
    MadTransform.SetLocalScale(this.imageObject.transform, this.scaleFunction.Value(this.ValueF2));
  }

  private void UpdateRebuild()
  {
    if (!this.IsValid())
      this.RemoveCreatedChildren();
    if (!this.RebuildNeeded())
      return;
    this.Rebuild();
  }

  private bool IsValid() => (Object) this.spriteObject.sprite != (Object) null;

  private bool RebuildNeeded()
  {
    int num = MadHashCode.Add(MadHashCode.Add(MadHashCode.Add(MadHashCode.Add(MadHashCode.Add(MadHashCode.AddList<EnergyBarUGUIBase.SpriteTex>(MadHashCode.AddList<EnergyBarUGUIBase.SpriteTex>(MadHashCode.Add(MadHashCode.Add(37, 1), this.spriteObject != null ? this.spriteObject.GetHashCode() : 0), this.spritesBackground), this.spritesForeground), this.spriteObjectPivot), (bool) (Object) this.label), this.effectBurn), (object) this.effectBurnSprite), this.rectTransform.pivot);
    if (num == this.lastRebuildHash && !this.dirty)
      return false;
    this.lastRebuildHash = num;
    this.dirty = false;
    return true;
  }

  public override void Rebuild()
  {
    if (!this.IsValid())
      return;
    this.RemoveCreatedChildren();
    this.BuildBackgroundImages();
    this.BuildObject();
    this.BuildForegroundImages();
    this.UpdateSize();
    this.MoveLabelToTop();
  }

  private void BuildObject()
  {
    this.imageObjectContainer = (Transform) this.CreateChild<RectTransform>("container");
    this.imageObject = this.CreateChild<Image>("bar", this.imageObjectContainer);
    this.imageObject.sprite = this.spriteObject.sprite;
    this.imageObject.SetNativeSize();
  }
}
