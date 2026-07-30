// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadFont
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

[ExecuteInEditMode]
public class MadFont : MonoBehaviour
{
  public MadFont.InputType inputType;
  public Texture2D texture;
  public bool forceWhite;
  public string glyphs;
  public int linesCount = 1;
  public float fillFactorTolerance = 0.01f;
  public TextAsset fntFile;
  public MadFont.CreateStatus createStatus;
  public bool created;
  public Material material;
  public string dimensions;
  private MadFontData _data;

  public MadFontData data
  {
    get
    {
      if (this._data == null || this.dirty)
      {
        this._data = MadFontData.Parse(this.dimensions, this.texture);
        this.dirty = false;
      }
      return this._data;
    }
  }

  public float textureAspect
  {
    get => (float) this.material.mainTexture.width / (float) this.material.mainTexture.height;
  }

  public bool initialized { get; private set; }

  public bool dirty { get; set; }

  public override int GetHashCode()
  {
    MadHashCode madHashCode = new MadHashCode();
    madHashCode.Add((object) this.texture);
    madHashCode.Add((object) this.glyphs);
    madHashCode.Add((object) this.linesCount);
    madHashCode.Add((object) this.fillFactorTolerance);
    madHashCode.Add((object) this.createStatus);
    madHashCode.Add((object) this.created);
    madHashCode.Add((object) this.material);
    madHashCode.Add((object) this.dimensions);
    return madHashCode.GetHashCode();
  }

  public MadFont.Glyph GlyphFor(char c)
  {
    if (!this.data.charTable.ContainsKey(c))
      return c == ' ' ? this.Space() : (MadFont.Glyph) null;
    MadFontData.Char @char = this.data.charTable[c];
    return new MadFont.Glyph()
    {
      x = (float) @char.x / (float) this.data.commonScaleW,
      y = (float) (1.0 * ((double) @char.y / (double) this.data.commonScaleH)),
      width = (float) @char.width / (float) this.data.commonScaleW,
      height = (float) @char.height / (float) this.data.commonScaleH,
      xAdvance = (float) @char.xAdvance / (float) this.data.commonScaleW,
      xOffset = (float) @char.xOffset / (float) this.data.commonScaleW,
      yOffset = (float) (this.data.infoSize - (@char.yOffset + @char.height)) / (float) this.data.commonScaleH,
      widthPx = @char.width,
      heightPx = @char.height
    };
  }

  private MadFont.Glyph Space() => this.GlyphFor('-') ?? this.GlyphFor('1');

  public class Glyph
  {
    public float x;
    public float y;
    public float width;
    public float height;
    public int widthPx;
    public int heightPx;
    public float xAdvance;
    public float xOffset;
    public float yOffset;

    public float uMin => this.x;

    public float uMax => this.x + this.width;

    public float vMin => (float) (1.0 - ((double) this.y + (double) this.height));

    public float vMax => 1f - this.y;

    public override string ToString()
    {
      return $"[glyph x={this.x}, y={this.y}, width={this.width}, height={this.height}]";
    }
  }

  public enum CreateStatus
  {
    None,
    Ok,
    TooMuchGlypsDefined,
    TooMuchGlypsFound,
  }

  public enum InputType
  {
    TextureAndGlyphList,
    Bitmap,
  }
}
