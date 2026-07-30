// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadText
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

public class MadText : MadSprite
{
  public MadFont font;
  public MadAtlas atlas;
  public string text = "";
  public MadText.Align align;
  public float scale = 24f;
  public float letterSpacing = 1f;
  public bool wordWrap;
  public float wordWrapLength = 1000f;
  private int hash;
  private int linesCount;
  private Rect bounds;
  private List<string> lines = new List<string>();
  private List<float> lineWidths = new List<float>();
  [SerializeField]
  public string fontTextureGUID;

  public override Rect GetBounds() => this.bounds;

  private void UpdateTextIfNeeded()
  {
    int currentHash1 = 37;
    int currentHash2 = currentHash1 + MadHashCode.Add(currentHash1, (object) this.text);
    int currentHash3 = currentHash2 + MadHashCode.Add(currentHash2, this.wordWrap);
    int currentHash4 = currentHash3 + MadHashCode.Add(currentHash3, this.wordWrapLength);
    int num = currentHash4 + MadHashCode.Add(currentHash4, this.scale);
    if (num == this.hash)
      return;
    this.UpdateText();
    this.hash = num;
  }

  private void UpdateText()
  {
    this.lineWidths.Clear();
    this.lines.Clear();
    if (!this.CanDraw())
    {
      this.linesCount = 0;
      this.bounds = new Rect();
    }
    else
    {
      string[] strArray = this.text.Split('\n', StringSplitOptions.None);
      this.linesCount = 0;
      float num1 = 0.0f;
      for (int index1 = 0; index1 < strArray.Length; ++index1)
      {
        string text = strArray[index1];
        float num2 = this.LineWidth(text);
        if (this.wordWrap && (double) num2 > (double) this.wordWrapLength)
        {
          List<string> stringList = this.WordWrap(text, num2);
          for (int index2 = 0; index2 < stringList.Count; ++index2)
          {
            this.lines.Add(stringList[index2]);
            float b = this.LineWidth(stringList[index2]);
            this.lineWidths.Add(b);
            num1 = Mathf.Max(num1, b);
            ++this.linesCount;
          }
        }
        else
        {
          this.lines.Add(text);
          num1 = Mathf.Max(num1, num2);
          this.lineWidths.Add(num2);
          ++this.linesCount;
        }
      }
      float num3 = this.scale * (float) this.linesCount;
      Rect bounds = new Rect(0.0f, 0.0f, num1, num3);
      this.UpdatePivotPoint();
      Vector3 vector3_1 = this.PivotPointTranslate((Vector3) new Vector2(0.0f, 0.0f), bounds);
      Vector3 vector3_2 = this.PivotPointTranslate((Vector3) new Vector2(num1, num3), bounds);
      this.bounds = new Rect(vector3_1.x, vector3_1.y, vector3_2.x - vector3_1.x, vector3_2.y - vector3_1.y);
      this.UpdateCollider();
    }
  }

  private void UpdateCollider()
  {
    BoxCollider component = this.GetComponent<BoxCollider>();
    if (!((UnityEngine.Object) component != (UnityEngine.Object) null))
      return;
    component.center = (Vector3) this.bounds.center;
    component.size = new Vector3(this.bounds.width, this.bounds.height, 0.01f);
  }

  private float LineWidth(string text)
  {
    float num = 0.0f;
    foreach (char c in text)
    {
      MadFont.Glyph g = this.font.GlyphFor(c);
      if (g == null)
      {
        Debug.LogWarning((object) $"No glyph found for '{c.ToString()}' (code {((int) c).ToString()})");
      }
      else
      {
        float xAdvance;
        this.GlyphBounds(g, out xAdvance);
        num += xAdvance;
      }
    }
    return num;
  }

  private List<string> WordWrap(string text, float lineWidth)
  {
    string[] words = text.Split(' ', StringSplitOptions.None);
    float num1 = 0.0f;
    float num2 = this.LineWidth(" ");
    int index1 = 0;
    List<string> stringList = new List<string>();
    for (int index2 = 0; index2 < words.Length; ++index2)
    {
      float num3 = this.LineWidth(words[index2]);
      if ((double) num1 + (double) num2 + (double) num3 > (double) this.wordWrapLength)
      {
        if (index2 != index1)
        {
          string str = this.Join(words, index1, index2 - index1, " ");
          stringList.Add(str);
          index1 = index2;
          num1 = num3;
        }
        else
        {
          string str = this.Join(words, index1, 1, " ");
          stringList.Add(str);
          index1 = index2 + 1;
          num1 = 0.0f;
        }
      }
      else
        num1 += num2 + num3;
    }
    if (index1 < words.Length)
    {
      string str = this.Join(words, index1, words.Length - index1, " ");
      stringList.Add(str);
    }
    return stringList;
  }

  private string Join(string[] words, int index, int count, string glue)
  {
    if (count <= 0)
    {
      Debug.LogError((object) ("Illegal argument: " + count.ToString()));
      return "";
    }
    StringBuilder stringBuilder = new StringBuilder(count * 7);
    for (int index1 = 0; index1 < count; ++index1)
    {
      if (index1 > 0)
        stringBuilder.Append(glue);
      stringBuilder.Append(words[index + index1]);
    }
    return stringBuilder.ToString();
  }

  private Rect GlyphBounds(MadFont.Glyph g, out float xAdvance)
  {
    float scale = this.scale;
    float num1 = (float) this.font.data.infoSize / (float) this.font.data.commonScaleH;
    float num2 = g.height / num1 * this.scale;
    double x = (double) g.xOffset / (double) num1 * (double) this.scale;
    float num3 = g.yOffset / num1 * this.scale;
    xAdvance = g.xAdvance / num1 * this.scale * this.font.textureAspect;
    float num4 = num2 / g.height * g.width;
    double y = (double) num3;
    double width = (double) num4 * (double) this.font.textureAspect;
    double height = (double) num2;
    return new Rect((float) x, (float) y, (float) width, (float) height);
  }

  public override bool CanDraw()
  {
    return (UnityEngine.Object) this.font != (UnityEngine.Object) null && !string.IsNullOrEmpty(this.text);
  }

  public override Material GetMaterial()
  {
    return (UnityEngine.Object) this.atlas != (UnityEngine.Object) null && this.atlas.GetItem(this.fontTextureGUID) != null ? this.panel.materialStore.MaterialFor((Texture) this.atlas.atlasTexture, "Energy Bar Toolkit/Unlit/Transparent Tint") : this.GetFontMaterial();
  }

  private Material GetFontMaterial()
  {
    if (this.panel.renderMode != MadPanel.RenderMode.DepthBased)
      return this.font.material;
    string name = this.font.material.shader.name;
    switch (name)
    {
      case "Energy Bar Toolkit/Unlit/Font":
        return this.panel.materialStore.MaterialFor((Texture) this.font.texture, "Energy Bar Toolkit/Unlit/Font Depth Based");
      case "Energy Bar Toolkit/Unlit/Font White":
        return this.panel.materialStore.MaterialFor((Texture) this.font.texture, "Energy Bar Toolkit/Unlit/Font White Depth Based");
      default:
        Debug.LogError((object) ("Unknown font shader: " + name));
        return this.font.material;
    }
  }

  public override void DrawOn(
    ref MadList<Vector3> vertices,
    ref MadList<Color32> colors,
    ref MadList<Vector2> uv,
    ref MadList<int> triangles,
    out Material material)
  {
    this.UpdateTextIfNeeded();
    this.UpdatePivotPoint();
    Matrix4x4 matrix4x4 = this.TransformMatrix();
    Rect bounds = this.GetBounds();
    MadAtlas.Item obj = (MadAtlas.Item) null;
    if ((UnityEngine.Object) this.atlas != (UnityEngine.Object) null)
      obj = this.atlas.GetItem(this.fontTextureGUID);
    material = this.GetMaterial();
    float num1 = (float) this.linesCount * this.scale - this.scale;
    for (int index1 = 0; index1 < this.linesCount; ++index1)
    {
      string line = this.lines[index1];
      float lineWidth = this.lineWidths[index1];
      float num2;
      switch (this.align)
      {
        case MadText.Align.Left:
          num2 = 0.0f;
          break;
        case MadText.Align.Center:
          num2 = (float) (((double) bounds.width - (double) lineWidth) / 2.0);
          break;
        case MadText.Align.Right:
          num2 = bounds.width - lineWidth;
          break;
        default:
          Debug.LogError((object) ("Unknown align: " + this.align.ToString()));
          num2 = 0.0f;
          break;
      }
      for (int index2 = 0; index2 < line.Length; ++index2)
      {
        char c = line[index2];
        int count = vertices.Count;
        MadFont.Glyph g = this.font.GlyphFor(c);
        if (g == null)
        {
          Debug.LogWarning((object) $"Glyph not found: '{c.ToString()}' (code {((int) c).ToString()})");
        }
        else
        {
          float xAdvance;
          Rect rect = this.GlyphBounds(g, out xAdvance);
          if (c != ' ')
          {
            float x1 = num2 + rect.x;
            float y1 = num1 + rect.y;
            float x2 = x1 + rect.width;
            float y2 = y1 + rect.height;
            vertices.Add(matrix4x4.MultiplyPoint(this.PivotPointTranslate(new Vector3(x1, y1, 0.0f), bounds)));
            vertices.Add(matrix4x4.MultiplyPoint(this.PivotPointTranslate(new Vector3(x1, y2, 0.0f), bounds)));
            vertices.Add(matrix4x4.MultiplyPoint(this.PivotPointTranslate(new Vector3(x2, y2, 0.0f), bounds)));
            vertices.Add(matrix4x4.MultiplyPoint(this.PivotPointTranslate(new Vector3(x2, y1, 0.0f), bounds)));
            colors.Add((Color32) this.tint);
            colors.Add((Color32) this.tint);
            colors.Add((Color32) this.tint);
            colors.Add((Color32) this.tint);
            uv.Add(this.FixUV(new Vector2(g.uMin, g.vMin), obj));
            uv.Add(this.FixUV(new Vector2(g.uMin, g.vMax), obj));
            uv.Add(this.FixUV(new Vector2(g.uMax, g.vMax), obj));
            uv.Add(this.FixUV(new Vector2(g.uMax, g.vMin), obj));
            triangles.Add(count);
            triangles.Add(1 + count);
            triangles.Add(2 + count);
            triangles.Add(count);
            triangles.Add(2 + count);
            triangles.Add(3 + count);
          }
          num2 += xAdvance;
        }
      }
      num1 -= this.scale;
    }
  }

  private Vector2 FixUV(Vector2 uv, MadAtlas.Item item)
  {
    if (item == null)
      return uv;
    Rect region = item.region;
    return new Vector2(region.x + region.width * uv.x, region.y + region.height * uv.y);
  }

  public enum Align
  {
    Left,
    Center,
    Right,
  }
}
