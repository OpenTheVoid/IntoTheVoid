// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.TransformRenderer3D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

[ExecuteInEditMode]
[RequireComponent(typeof (EnergyBar))]
public class TransformRenderer3D : EnergyBar3DBase
{
  public Texture2D objectTexture;
  public string objectAtlasTextureGUID;
  public Color objectTint = Color.white;
  public Vector2 objectAnchor = new Vector2(0.5f, 0.5f);
  public bool transformTranslate;
  public bool transformRotate;
  public bool transformScale;
  public EnergyBarBase.TranslateFunction translateFunction = new EnergyBarBase.TranslateFunction();
  public EnergyBarBase.RotateFunction rotateFunction = new EnergyBarBase.RotateFunction();
  public EnergyBarBase.ScaleFunction scaleFunction = new EnergyBarBase.ScaleFunction();
  private int lastRebuildHash;
  private bool dirty = true;
  private MadSprite objectSprite;

  public override Rect DrawAreaRect
  {
    get
    {
      Rect drawAreaRect = this.AnyBackgroundOrForegroundSpriteSize();
      if ((double) drawAreaRect.width == 0.0 && (Object) this.objectSprite != (Object) null && this.objectSprite.CanDraw())
        drawAreaRect = this.objectSprite.GetTransformedBounds();
      return drawAreaRect;
    }
  }

  protected override void Start()
  {
    base.Start();
    if (!this.RebuildNeeded())
      return;
    this.Rebuild();
  }

  protected override void Update()
  {
    base.Update();
    if (this.RebuildNeeded())
      this.Rebuild();
    if ((Object) this.panel == (Object) null)
      return;
    this.UpdateColor();
    this.UpdateTransform();
  }

  private void UpdateColor()
  {
    if (!((Object) this.objectSprite != (Object) null))
      return;
    this.objectSprite.tint = this.ComputeColor(this.objectTint);
  }

  private void UpdateTransform()
  {
    if (this.transformTranslate)
    {
      Vector2 vector2 = this.translateFunction.Value(this.ValueF2);
      Rect bounds = this.objectSprite.GetBounds();
      this.objectSprite.transform.localPosition = (Vector3) new Vector2(vector2.x * bounds.width, vector2.y * bounds.height);
    }
    if (this.transformRotate)
      this.objectSprite.transform.localRotation = Quaternion.identity * Quaternion.Inverse(this.rotateFunction.Value(this.ValueF2));
    if (!this.transformScale)
      return;
    this.objectSprite.transform.localScale = this.scaleFunction.Value(this.ValueF2);
  }

  private bool RebuildNeeded()
  {
    if ((Object) this.panel == (Object) null)
      return false;
    MadHashCode madHashCode = new MadHashCode();
    madHashCode.Add((object) this.textureMode);
    madHashCode.Add((object) this.atlas);
    madHashCode.Add((object) this.objectTexture);
    madHashCode.Add((object) this.objectAtlasTextureGUID);
    madHashCode.Add((object) this.objectAnchor);
    madHashCode.AddEnumerable((IEnumerable) this.texturesBackground);
    madHashCode.AddEnumerable((IEnumerable) this.atlasTexturesBackground);
    madHashCode.AddEnumerable((IEnumerable) this.texturesForeground);
    madHashCode.AddEnumerable((IEnumerable) this.atlasTexturesForeground);
    madHashCode.Add((object) this.transformTranslate);
    madHashCode.Add((object) this.transformRotate);
    madHashCode.Add((object) this.transformScale);
    madHashCode.Add((object) this.translateFunction);
    madHashCode.Add((object) this.rotateFunction);
    madHashCode.Add((object) this.scaleFunction);
    madHashCode.Add((object) this.labelEnabled);
    madHashCode.Add((object) this.labelFont);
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
    if ((Object) this.objectSprite != (Object) null)
      MadGameObjectDestroy.SafeDestroy((Object) this.objectSprite.gameObject);
    this.RebuildLabel(this.BuildForegroundTextures(this.BuildObject(this.BuildBackgroundTextures(this.guiDepth * 32 /*0x20*/))));
    this.UpdateContainer();
  }

  private int BuildObject(int nextDepth)
  {
    this.objectSprite = this.CreateHidden<MadSprite>("object");
    this.objectSprite.guiDepth = nextDepth++;
    this.SetTexture(this.objectSprite, this.objectTexture, this.objectAtlasTextureGUID);
    this.objectSprite.pivotPoint = MadSprite.PivotPoint.Custom;
    this.objectSprite.customPivotPoint = new Vector2(this.objectAnchor.x, 1f - this.objectAnchor.y);
    return nextDepth;
  }
}
