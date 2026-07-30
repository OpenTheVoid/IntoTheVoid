// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.Image2
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Sprites;
using UnityEngine.UI;

#nullable disable
namespace EnergyBarToolkit;

public class Image2 : MaskableGraphic
{
  public Sprite sprite;
  [SerializeField]
  private Sprite cachedSprite;
  [SerializeField]
  private Vector4 cachedPadding;
  private static Dictionary<int, Vector4> cachedPaddings = new Dictionary<int, Vector4>();
  public EnergyBarBase.GrowDirection growDirection;
  [SerializeField]
  private float _fillValue = 1f;
  public float radialFillOffset;
  public float radialFillLength = 1f;
  public Vector2 uvOffset = Vector2.zero;
  public Vector2 uvTiling = Vector2.one;
  public bool readable;

  public float fillValue
  {
    get => this._fillValue;
    set
    {
      this._fillValue = value;
      this.SetVerticesDirty();
    }
  }

  public override Texture mainTexture
  {
    get
    {
      return (UnityEngine.Object) this.sprite == (UnityEngine.Object) null ? (Texture) Graphic.s_WhiteTexture : (Texture) this.sprite.texture;
    }
  }

  [Obsolete("Use OnPopulateMesh(VertexHelper vh) instead.", false)]
  protected override void OnPopulateMesh(Mesh mesh)
  {
    if (this.growDirection != EnergyBarBase.GrowDirection.RadialCW && this.growDirection != EnergyBarBase.GrowDirection.RadialCCW)
      this.FillRegular(mesh);
    else
      this.FillQuad(mesh);
  }

  private void FillRegular(Mesh mesh)
  {
    if ((UnityEngine.Object) this.sprite == (UnityEngine.Object) null)
      return;
    Vector4 drawingDimensions = this.GetDrawingDimensions(false);
    float x = drawingDimensions.x;
    float z = drawingDimensions.z;
    float y = drawingDimensions.y;
    float w = drawingDimensions.w;
    Vector2 zero1 = Vector2.zero;
    Vector2 zero2 = Vector2.zero;
    if (this.growDirection == EnergyBarBase.GrowDirection.ExpandHorizontal)
    {
      zero1.x = Mathf.Lerp(0.5f, 0.0f, this.fillValue);
      zero2.x = Mathf.Lerp(0.5f, 1f, this.fillValue);
    }
    else
    {
      zero1.x = this.growDirection != EnergyBarBase.GrowDirection.RightToLeft ? 0.0f : Mathf.Lerp(1f, 0.0f, this.fillValue);
      zero2.x = this.growDirection != EnergyBarBase.GrowDirection.LeftToRight ? 1f : Mathf.Lerp(0.0f, 1f, this.fillValue);
    }
    if (this.growDirection == EnergyBarBase.GrowDirection.ExpandVertical)
    {
      zero2.y = Mathf.Lerp(0.5f, 1f, this.fillValue);
      zero1.y = Mathf.Lerp(0.5f, 0.0f, this.fillValue);
    }
    else
    {
      zero2.y = this.growDirection != EnergyBarBase.GrowDirection.BottomToTop ? 1f : Mathf.Lerp(0.0f, 1f, this.fillValue);
      zero1.y = this.growDirection != EnergyBarBase.GrowDirection.TopToBottom ? 0.0f : Mathf.Lerp(1f, 0.0f, this.fillValue);
    }
    Vector4 vector4 = this.FixUV(DataUtility.GetOuterUV(this.sprite));
    float num1 = vector4.z - vector4.x;
    float num2 = vector4.w - vector4.y;
    Vector2 vector2_1 = new Vector2(vector4.x + num1 * zero1.x, vector4.y + num2 * zero1.y);
    Vector2 vector2_2 = new Vector2(vector4.z - num1 * (1f - zero2.x), vector4.w - num2 * (1f - zero2.y));
    if (this.uvOffset != Vector2.zero)
    {
      vector2_1.x += this.uvOffset.x;
      vector2_2.x += this.uvOffset.x;
      vector2_1.y += this.uvOffset.y;
      vector2_2.y += this.uvOffset.y;
    }
    if (this.uvTiling != Vector2.one)
    {
      vector2_2.x = vector2_1.x + (vector2_2.x - vector2_1.x) * this.uvTiling.x;
      vector2_2.y = vector2_1.y + (vector2_2.y - vector2_1.y) * this.uvTiling.y;
    }
    zero1.x *= z - x;
    zero1.y *= w - y;
    zero2.x *= z - x;
    zero2.y *= w - y;
    zero1.x += x;
    zero1.y += y;
    zero2.x += x;
    zero2.y += y;
    using (VertexHelper vertexHelper = new VertexHelper())
    {
      vertexHelper.AddVert((Vector3) new Vector2(zero1.x, zero1.y), (Color32) this.color, (Vector4) new Vector2(vector2_1.x, vector2_1.y));
      vertexHelper.AddVert((Vector3) new Vector2(zero1.x, zero2.y), (Color32) this.color, (Vector4) new Vector2(vector2_1.x, vector2_2.y));
      vertexHelper.AddVert((Vector3) new Vector2(zero2.x, zero2.y), (Color32) this.color, (Vector4) new Vector2(vector2_2.x, vector2_2.y));
      vertexHelper.AddVert((Vector3) new Vector2(zero2.x, zero1.y), (Color32) this.color, (Vector4) new Vector2(vector2_2.x, vector2_1.y));
      vertexHelper.AddTriangle(0, 1, 2);
      vertexHelper.AddTriangle(2, 3, 0);
      vertexHelper.FillMesh(mesh);
    }
  }

  private Vector4 FixUV(Vector4 outerUv)
  {
    if (Application.HasProLicense() || Application.unityVersion.StartsWith("5.") || (UnityEngine.Object) this.sprite == (UnityEngine.Object) null)
      return outerUv;
    Vector4 cachedPadding = this.GetCachedPadding();
    Rect rect = this.sprite.rect;
    float width = rect.width;
    rect = this.sprite.rect;
    float height = rect.height;
    outerUv.x += cachedPadding.x / width;
    outerUv.y += cachedPadding.y / height;
    outerUv.z -= cachedPadding.z / width;
    outerUv.w -= cachedPadding.w / height;
    return outerUv;
  }

  private void FillQuad(Mesh mesh)
  {
    int num1 = this.growDirection == EnergyBarBase.GrowDirection.RadialCCW ? 1 : 0;
    Image2.Quad other1 = new Image2.Quad(num1 != 0);
    Image2.Quad other2 = new Image2.Quad(num1 != 0);
    Image2.Quad other3 = new Image2.Quad(num1 != 0);
    Image2.Quad other4 = new Image2.Quad(num1 != 0);
    other1.anchor = Image2.Quad.Point.BottomRight;
    other2.anchor = Image2.Quad.Point.BottomLeft;
    other3.anchor = Image2.Quad.Point.TopLeft;
    other4.anchor = Image2.Quad.Point.TopRight;
    Image2.Quad quad1 = new Image2.Quad(other1);
    Image2.Quad quad2 = new Image2.Quad(other2);
    Image2.Quad quad3 = new Image2.Quad(other3);
    Image2.Quad quad4 = new Image2.Quad(other4);
    Image2.Quad[] quadArray = new Image2.Quad[8];
    if (num1 == 0)
    {
      quadArray[0] = other2;
      quadArray[1] = other3;
      quadArray[2] = other4;
      quadArray[3] = other1;
      quadArray[4] = quad2;
      quadArray[5] = quad3;
      quadArray[6] = quad4;
      quadArray[7] = quad1;
    }
    else
    {
      quadArray[7] = quad2;
      quadArray[6] = quad3;
      quadArray[5] = quad4;
      quadArray[4] = quad1;
      quadArray[3] = other2;
      quadArray[2] = other3;
      quadArray[1] = other4;
      quadArray[0] = other1;
    }
    float num2 = this.radialFillOffset % 1f;
    if ((double) num2 < 0.0)
      ++num2;
    float num3 = Mathf.Clamp01(this.fillValue) * this.radialFillLength;
    float f1 = num2 * 4f;
    float f2 = (float) (((double) num2 + (double) num3) * 4.0);
    for (int index = Mathf.FloorToInt(f1); index < Mathf.CeilToInt(f2); ++index)
    {
      Image2.Quad quad5 = quadArray[index % 8];
      quad5.offset = (double) index >= (double) f1 ? 0.0f : f1 - (float) index;
      quad5.progress = (double) f2 <= (double) (index + 1) ? f2 - (float) index - quad5.offset : 1f - quad5.offset;
    }
    float right = 1f;
    float top = 1f;
    float num4 = right / 2f;
    float num5 = top / 2f;
    MadList<Vector2> madList = new MadList<Vector2>(4);
    MadList<Vector2> uvs = new MadList<Vector2>(4);
    using (VertexHelper vertexHelper = new VertexHelper())
    {
      Vector4 outerUv = this.FixUV(DataUtility.GetOuterUV(this.sprite));
      other2.Points(num4, top, right, num5, madList);
      this.PreparePointsAndUvs(madList, uvs, outerUv);
      this.AddToMesh(vertexHelper, madList, uvs);
      quad2.Points(num4, top, right, num5, madList);
      this.PreparePointsAndUvs(madList, uvs, outerUv);
      this.AddToMesh(vertexHelper, madList, uvs);
      other3.Points(num4, num5, right, 0.0f, madList);
      this.PreparePointsAndUvs(madList, uvs, outerUv);
      this.AddToMesh(vertexHelper, madList, uvs);
      quad3.Points(num4, num5, right, 0.0f, madList);
      this.PreparePointsAndUvs(madList, uvs, outerUv);
      this.AddToMesh(vertexHelper, madList, uvs);
      other4.Points(0.0f, num5, num4, 0.0f, madList);
      this.PreparePointsAndUvs(madList, uvs, outerUv);
      this.AddToMesh(vertexHelper, madList, uvs);
      quad4.Points(0.0f, num5, num4, 0.0f, madList);
      this.PreparePointsAndUvs(madList, uvs, outerUv);
      this.AddToMesh(vertexHelper, madList, uvs);
      other1.Points(0.0f, top, num4, num5, madList);
      this.PreparePointsAndUvs(madList, uvs, outerUv);
      this.AddToMesh(vertexHelper, madList, uvs);
      quad1.Points(0.0f, top, num4, num5, madList);
      this.PreparePointsAndUvs(madList, uvs, outerUv);
      this.AddToMesh(vertexHelper, madList, uvs);
      vertexHelper.FillMesh(mesh);
    }
  }

  private void PreparePointsAndUvs(MadList<Vector2> points, MadList<Vector2> uvs, Vector4 outerUv)
  {
    uvs.Clear();
    Vector4 drawingDimensions = this.GetDrawingDimensions(false);
    float x = drawingDimensions.x;
    float z = drawingDimensions.z;
    float y = drawingDimensions.y;
    double w = (double) drawingDimensions.w;
    float num1 = z - x;
    double num2 = (double) y;
    float num3 = (float) (w - num2);
    float num4 = outerUv.z - outerUv.x;
    float num5 = outerUv.w - outerUv.y;
    for (int index = 0; index < points.Count; ++index)
    {
      Vector2 point = points[index];
      Vector2 e = new Vector2(outerUv.x + num4 * point.x, outerUv.y + num5 * point.y);
      if (this.uvOffset != Vector2.zero)
      {
        e.x += this.uvOffset.x;
        e.y += this.uvOffset.y;
      }
      point.x *= num1;
      point.y *= num3;
      point.x += x;
      point.y += y;
      points[index] = point;
      uvs.Add(e);
    }
  }

  private void AddToMesh(VertexHelper vertexHelper, MadList<Vector2> points, MadList<Vector2> uvs)
  {
    for (int index = 0; index < points.Count; ++index)
    {
      Vector2 point = points[index];
      Vector2 uv = uvs[index];
      vertexHelper.AddVert((Vector3) point, (Color32) this.color, (Vector4) new Vector2(uv.x, uv.y));
    }
    if (points.Count < 4)
      return;
    int num = vertexHelper.currentVertCount - 4;
    vertexHelper.AddTriangle(num, 1 + num, 2 + num);
    vertexHelper.AddTriangle(2 + num, 3 + num, num);
  }

  public override void SetNativeSize()
  {
    if ((UnityEngine.Object) this.sprite == (UnityEngine.Object) null)
      return;
    Rect rect = this.sprite.rect;
    int x = Mathf.RoundToInt(rect.width);
    rect = this.sprite.rect;
    int y = Mathf.RoundToInt(rect.height);
    this.rectTransform.anchorMax = this.rectTransform.anchorMin;
    this.rectTransform.sizeDelta = new Vector2((float) x, (float) y);
    this.SetAllDirty();
  }

  public Vector4 GetDrawingDimensions(bool shouldPreserveAspect)
  {
    Vector4 cachedPadding = this.GetCachedPadding();
    Vector2 vector2 = !((UnityEngine.Object) this.sprite == (UnityEngine.Object) null) ? new Vector2(this.sprite.rect.width, this.sprite.rect.height) : Vector2.zero;
    Rect pixelAdjustedRect = this.GetPixelAdjustedRect();
    int num1 = Mathf.RoundToInt(vector2.x);
    int num2 = Mathf.RoundToInt(vector2.y);
    Vector4 drawingDimensions = new Vector4(cachedPadding.x / (float) num1, cachedPadding.y / (float) num2, ((float) num1 - cachedPadding.z) / (float) num1, ((float) num2 - cachedPadding.w) / (float) num2);
    if (shouldPreserveAspect && (double) vector2.sqrMagnitude > 0.0)
    {
      float num3 = vector2.x / vector2.y;
      float num4 = pixelAdjustedRect.width / pixelAdjustedRect.height;
      if ((double) num3 > (double) num4)
      {
        float height = pixelAdjustedRect.height;
        pixelAdjustedRect.height = pixelAdjustedRect.width * (1f / num3);
        pixelAdjustedRect.y += (height - pixelAdjustedRect.height) * this.rectTransform.pivot.y;
      }
      else
      {
        float width = pixelAdjustedRect.width;
        pixelAdjustedRect.width = pixelAdjustedRect.height * num3;
        pixelAdjustedRect.x += (width - pixelAdjustedRect.width) * this.rectTransform.pivot.x;
      }
    }
    drawingDimensions = new Vector4(pixelAdjustedRect.x + pixelAdjustedRect.width * drawingDimensions.x, pixelAdjustedRect.y + pixelAdjustedRect.height * drawingDimensions.y, pixelAdjustedRect.x + pixelAdjustedRect.width * drawingDimensions.z, pixelAdjustedRect.y + pixelAdjustedRect.height * drawingDimensions.w);
    return drawingDimensions;
  }

  private Vector4 GetCachedPadding()
  {
    if (Application.HasProLicense() || !Application.unityVersion.StartsWith("4."))
      return DataUtility.GetPadding(this.sprite);
    Vector4 cachedPadding;
    if ((UnityEngine.Object) this.sprite != (UnityEngine.Object) this.cachedSprite)
    {
      cachedPadding = this.GetPadding(this.sprite);
      this.cachedSprite = this.sprite;
      this.cachedPadding = cachedPadding;
    }
    else
      cachedPadding = this.cachedPadding;
    return cachedPadding;
  }

  private Vector4 GetPadding(Sprite sprite)
  {
    if ((UnityEngine.Object) sprite == (UnityEngine.Object) null)
      return Vector4.zero;
    if (Application.HasProLicense() || !Application.unityVersion.StartsWith("4."))
      return DataUtility.GetPadding(sprite);
    int instanceId = sprite.texture.GetInstanceID();
    if (Image2.cachedPaddings.ContainsKey(instanceId))
      return Image2.cachedPaddings[instanceId];
    Vector4 paddingManual = this.GetPaddingManual(sprite);
    Image2.cachedPaddings[instanceId] = paddingManual;
    return paddingManual;
  }

  private Vector4 GetPaddingManual(Sprite sprite)
  {
    return !this.readable ? Vector4.zero : Utils.ComputePadding(sprite.texture, sprite.rect);
  }

  private class Quad
  {
    public Image2.Quad.Point anchor;
    public float offset;
    public float progress;
    public bool invert;

    public Quad(bool invert) => this.invert = invert;

    public Quad(Image2.Quad other)
    {
      this.anchor = other.anchor;
      this.offset = other.offset;
      this.progress = other.progress;
      this.invert = other.invert;
    }

    public MadList<Vector2> Points(
      float left,
      float top,
      float right,
      float bottom,
      MadList<Vector2> list)
    {
      list.Clear();
      if ((double) this.progress == 0.0)
        return list;
      if ((double) this.progress == 1.0)
      {
        list.Add(new Vector2(left, bottom));
        list.Add(new Vector2(left, top));
        list.Add(new Vector2(right, top));
        list.Add(new Vector2(right, bottom));
      }
      else
      {
        float num1 = this.Y(this.progress + this.offset);
        float x1 = left + (right - left) * num1;
        float y1 = bottom + (top - bottom) * num1;
        float num2 = this.offset + this.progress;
        float num3 = this.Y(this.offset);
        float x2 = left + (right - left) * num3;
        float y2 = bottom + (top - bottom) * num3;
        switch (this.anchor)
        {
          case Image2.Quad.Point.TopLeft:
            if (!this.invert)
            {
              if ((double) num2 < 0.5)
              {
                list.Add(new Vector2(left, top));
                list.Add(new Vector2(right, top - y2));
                list.Add(new Vector2(right, top - y1));
                list.Add(new Vector2(right, top - y1));
                break;
              }
              if ((double) this.offset < 0.5)
              {
                list.Add(new Vector2(left, top));
                list.Add(new Vector2(right, top - y2));
                list.Add(new Vector2(right, bottom));
                list.Add(new Vector2(x1, bottom));
                break;
              }
              list.Add(new Vector2(left, top));
              list.Add(new Vector2(x2, bottom));
              list.Add(new Vector2(x1, bottom));
              list.Add(new Vector2(x1, bottom));
              break;
            }
            if ((double) num2 < 0.5)
            {
              list.Add(new Vector2(left, top));
              list.Add(new Vector2(x2, bottom));
              list.Add(new Vector2(x1, bottom));
              list.Add(new Vector2(x1, bottom));
              break;
            }
            if ((double) this.offset < 0.5)
            {
              list.Add(new Vector2(left, top));
              list.Add(new Vector2(x2, bottom));
              list.Add(new Vector2(right, bottom));
              list.Add(new Vector2(right, top - y1));
              break;
            }
            list.Add(new Vector2(left, top));
            list.Add(new Vector2(right, top - y2));
            list.Add(new Vector2(right, top - y1));
            list.Add(new Vector2(right, top - y1));
            break;
          case Image2.Quad.Point.TopRight:
            if (!this.invert)
            {
              if ((double) num2 < 0.5)
              {
                list.Add(new Vector2(right, top));
                list.Add(new Vector2(right - x2, bottom));
                list.Add(new Vector2(right - x1, bottom));
                list.Add(new Vector2(right - x1, bottom));
                break;
              }
              if ((double) this.offset < 0.5)
              {
                list.Add(new Vector2(right, top));
                list.Add(new Vector2(right - x2, bottom));
                list.Add(new Vector2(left, bottom));
                list.Add(new Vector2(left, top - y1));
                break;
              }
              list.Add(new Vector2(right, top));
              list.Add(new Vector2(left, top - y2));
              list.Add(new Vector2(left, top - y1));
              list.Add(new Vector2(left, top - y1));
              break;
            }
            if ((double) num2 < 0.5)
            {
              list.Add(new Vector2(right, top));
              list.Add(new Vector2(left, top - y2));
              list.Add(new Vector2(left, top - y1));
              list.Add(new Vector2(left, top - y1));
              break;
            }
            if ((double) this.offset < 0.5)
            {
              list.Add(new Vector2(right, top));
              list.Add(new Vector2(left, top - y2));
              list.Add(new Vector2(left, bottom));
              list.Add(new Vector2(right - x1, bottom));
              break;
            }
            list.Add(new Vector2(right, top));
            list.Add(new Vector2(right - x2, bottom));
            list.Add(new Vector2(right - x1, bottom));
            list.Add(new Vector2(right - x1, bottom));
            break;
          case Image2.Quad.Point.BottomRight:
            if (!this.invert)
            {
              if ((double) num2 < 0.5)
              {
                list.Add(new Vector2(right, bottom));
                list.Add(new Vector2(left, y2));
                list.Add(new Vector2(left, y1));
                list.Add(new Vector2(left, y1));
                break;
              }
              if ((double) this.offset < 0.5)
              {
                list.Add(new Vector2(right, bottom));
                list.Add(new Vector2(left, y2));
                list.Add(new Vector2(left, top));
                list.Add(new Vector2(right - x1, top));
                break;
              }
              list.Add(new Vector2(right, bottom));
              list.Add(new Vector2(right - x2, top));
              list.Add(new Vector2(right - x1, top));
              list.Add(new Vector2(right - x1, top));
              break;
            }
            if ((double) num2 < 0.5)
            {
              list.Add(new Vector2(right, bottom));
              list.Add(new Vector2(right - x2, top));
              list.Add(new Vector2(right - x1, top));
              list.Add(new Vector2(right - x1, top));
              break;
            }
            if ((double) this.offset < 0.5)
            {
              list.Add(new Vector2(right, bottom));
              list.Add(new Vector2(right - x2, top));
              list.Add(new Vector2(left, top));
              list.Add(new Vector2(left, y1));
              break;
            }
            list.Add(new Vector2(right, bottom));
            list.Add(new Vector2(left, y2));
            list.Add(new Vector2(left, y1));
            list.Add(new Vector2(left, y1));
            break;
          case Image2.Quad.Point.BottomLeft:
            if (!this.invert)
            {
              if ((double) num2 < 0.5)
              {
                list.Add(new Vector2(left, bottom));
                list.Add(new Vector2(x2, top));
                list.Add(new Vector2(x1, top));
                list.Add(new Vector2(x1, top));
                break;
              }
              if ((double) this.offset < 0.5)
              {
                list.Add(new Vector2(left, bottom));
                list.Add(new Vector2(x2, top));
                list.Add(new Vector2(right, top));
                list.Add(new Vector2(right, y1));
                break;
              }
              list.Add(new Vector2(left, bottom));
              list.Add(new Vector2(right, y2));
              list.Add(new Vector2(right, y1));
              list.Add(new Vector2(right, y1));
              break;
            }
            if ((double) num2 < 0.5)
            {
              list.Add(new Vector2(left, bottom));
              list.Add(new Vector2(right, y2));
              list.Add(new Vector2(right, y1));
              list.Add(new Vector2(right, y1));
              break;
            }
            if ((double) this.offset < 0.5)
            {
              list.Add(new Vector2(left, bottom));
              list.Add(new Vector2(right, y2));
              list.Add(new Vector2(right, top));
              list.Add(new Vector2(x1, top));
              break;
            }
            list.Add(new Vector2(left, bottom));
            list.Add(new Vector2(x2, top));
            list.Add(new Vector2(x1, top));
            list.Add(new Vector2(x1, top));
            break;
          default:
            Debug.LogError((object) ("Unknown anchor: " + this.anchor.ToString()));
            break;
        }
      }
      return list;
    }

    private float Y(float val)
    {
      float num = 1f;
      return Mathf.Tan((float) (((double) val < 0.5 ? (double) val : 1.0 - (double) val) * 90.0 * (Math.PI / 180.0))) * num;
    }

    public enum Point
    {
      TopLeft,
      TopRight,
      BottomRight,
      BottomLeft,
    }
  }
}
