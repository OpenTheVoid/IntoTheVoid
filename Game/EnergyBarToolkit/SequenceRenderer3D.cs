// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.SequenceRenderer3D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

[ExecuteInEditMode]
[RequireComponent(typeof (EnergyBar))]
public class SequenceRenderer3D : EnergyBar3DBase
{
  public SequenceRenderer3D.Method renderingMethod;
  public Texture2D gridTexture;
  public string gridAtlasTextureGUID;
  public int gridWidth = 2;
  public int gridHeight = 2;
  public bool gridFrameCountManual;
  public int gridFrameCount = 4;
  public Color gridTint = Color.white;
  public Texture2D[] sequenceTextures = new Texture2D[0];
  public string[] sequenceAtlasTexturesGUID = new string[0];
  private MadSprite spriteBar;
  private int lastRebuildHash;
  private bool dirty = true;

  public override Rect DrawAreaRect
  {
    get
    {
      if ((Object) this.spriteBar != (Object) null && this.spriteBar.CanDraw())
        return this.spriteBar.GetTransformedBounds();
      if (!((Object) this.gridTexture != (Object) null))
        return new Rect();
      Vector2 vector2 = EnergyBar3DBase.PivotOffset(this.pivot);
      float width = (float) this.gridTexture.width;
      float height = (float) this.gridTexture.height;
      if (this.renderingMethod == SequenceRenderer3D.Method.Grid)
      {
        width /= (float) this.gridWidth;
        height /= (float) this.gridHeight;
      }
      return new Rect(vector2.x * width, (1f - vector2.y) * height, width, height);
    }
  }

  protected override void OnEnable() => base.OnEnable();

  protected override void Update()
  {
    base.Update();
    if (this.RebuildNeeded())
      this.Rebuild();
    if ((Object) this.panel == (Object) null)
      return;
    this.UpdateColor();
    this.UpdateProgress();
    if (this.renderingMethod == SequenceRenderer3D.Method.Grid && this.spriteBar.CanDraw())
      this.spriteBar.size = new Vector2(this.spriteBar.initialSize.x / (float) this.gridWidth, this.spriteBar.initialSize.y / (float) this.gridHeight);
    this.spriteBar.pivotPoint = EnergyBar3DBase.Translate(this.pivot);
  }

  private void UpdateColor()
  {
    if ((Object) this.spriteBar == (Object) null)
      return;
    this.spriteBar.tint = this.ComputeColor(this.gridTint);
  }

  private void UpdateProgress()
  {
    switch (this.renderingMethod)
    {
      case SequenceRenderer3D.Method.Grid:
        this.UpdateGridProgress();
        break;
      case SequenceRenderer3D.Method.Sequence:
        this.UpdateSequenceProgress();
        break;
      default:
        Debug.Log((object) ("Unknown rendering method: " + this.renderingMethod.ToString()));
        break;
    }
  }

  private void UpdateGridProgress()
  {
    if (this.useAtlas)
    {
      this.spriteBar.inputType = MadSprite.InputType.TextureAtlas;
      this.spriteBar.textureAtlas = this.atlas;
      this.spriteBar.textureAtlasSpriteGUID = this.gridAtlasTextureGUID;
    }
    else
      this.spriteBar.texture = this.gridTexture;
    int num = this.Index(!this.gridFrameCountManual ? this.gridWidth * this.gridHeight : this.gridFrameCount);
    float y = (float) (this.gridHeight - 1 - num / this.gridWidth) / (float) this.gridHeight;
    float x = (float) (num % this.gridWidth) / (float) this.gridWidth;
    this.spriteBar.textureRepeat = new Vector2(1f / (float) this.gridWidth, 1f / (float) this.gridHeight);
    this.spriteBar.textureOffset = new Vector2(x, y);
  }

  private void UpdateSequenceProgress()
  {
    if (this.useAtlas)
    {
      if (this.sequenceAtlasTexturesGUID.Length == 0)
        return;
      this.spriteBar.textureAtlas = this.atlas;
      this.spriteBar.textureAtlasSpriteGUID = this.sequenceAtlasTexturesGUID[this.Index(this.sequenceAtlasTexturesGUID.Length)];
    }
    else
    {
      if (this.sequenceTextures.Length == 0)
        return;
      this.spriteBar.texture = this.sequenceTextures[this.Index(this.sequenceTextures.Length)];
    }
  }

  private int Index(int size)
  {
    return (int) Mathf.Min(Mathf.Floor(this.ValueF2 * (float) size), (float) (size - 1));
  }

  private bool RebuildNeeded()
  {
    if ((Object) this.panel == (Object) null)
      return false;
    MadHashCode madHashCode = new MadHashCode();
    madHashCode.Add((object) this.textureMode);
    madHashCode.Add((object) this.atlas);
    madHashCode.AddEnumerable((IEnumerable) this.texturesBackground);
    madHashCode.AddEnumerable((IEnumerable) this.atlasTexturesBackground);
    madHashCode.AddEnumerable((IEnumerable) this.texturesForeground);
    madHashCode.AddEnumerable((IEnumerable) this.atlasTexturesForeground);
    madHashCode.Add((object) this.renderingMethod);
    madHashCode.Add((object) this.gridTexture);
    madHashCode.Add((object) this.gridAtlasTextureGUID);
    madHashCode.AddEnumerable((IEnumerable) this.sequenceTextures);
    madHashCode.AddEnumerable((IEnumerable) this.sequenceAtlasTexturesGUID);
    madHashCode.Add((object) this.gridWidth);
    madHashCode.Add((object) this.gridHeight);
    madHashCode.Add((object) this.gridFrameCountManual);
    madHashCode.Add((object) this.gridFrameCount);
    madHashCode.Add((object) this.guiDepth);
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
    if ((Object) this.spriteBar != (Object) null)
      MadGameObjectDestroy.SafeDestroy((Object) this.spriteBar.gameObject);
    this.RebuildLabel(this.BuildForegroundTextures(this.BuildBar(this.BuildBackgroundTextures(this.guiDepth * 32 /*0x20*/))));
    this.UpdateContainer();
  }

  private int BuildBar(int nextDepth)
  {
    this.spriteBar = this.CreateHidden<MadSprite>("bar");
    this.spriteBar.guiDepth = nextDepth++;
    this.SetTexture(this.spriteBar, this.gridTexture, this.gridAtlasTextureGUID);
    return nextDepth;
  }

  public enum Method
  {
    Grid,
    Sequence,
  }
}
