// Decompiled with JetBrains decompiler
// Type: MeshRawImage
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
[AddComponentMenu("UI/Custom/Mesh RawImage")]
[RequireComponent(typeof (RawImage))]
public class MeshRawImage : BaseMeshEffect
{
  public MeshMask mask;
  [Tooltip("每次ModifyMesh时让Mask与Image做差集重建网格，Mask会退化成凸边形，解决SpriteWrap问题(不建议勾选)")]
  public bool isRebuildMeshMask;
  private List<UIVertex> _uiVertices = new List<UIVertex>();
  private Vector3 lastPos = Vector3.zero;
  private Quaternion lastRot = Quaternion.identity;
  private Vector3 lastScale = Vector3.one;
  private RawImage _image;

  public RawImage image
  {
    get
    {
      if ((UnityEngine.Object) this._image == (UnityEngine.Object) null)
        this._image = this.GetComponent<RawImage>();
      return this._image;
    }
  }

  private void Update()
  {
    if (!(this.transform.localPosition != this.lastPos) && !(this.transform.localRotation != this.lastRot) && !(this.transform.localScale != this.lastScale))
      return;
    this.graphic.SetVerticesDirty();
    this.lastPos = this.transform.localPosition;
    this.lastRot = this.transform.localRotation;
    this.lastScale = this.transform.localScale;
  }

  public override void ModifyMesh(VertexHelper vh)
  {
    if (!this.enabled)
      return;
    vh.Clear();
    this._uiVertices.Clear();
    if (!(bool) (UnityEngine.Object) this.mask)
      return;
    List<Vector2> poly1 = this.mask.vertices.Select<Vector2, Vector3>((Func<Vector2, Vector3>) (x => this.transform.InverseTransformPoint(this.mask.transform.TransformPoint((Vector3) x)))).Select<Vector3, Vector2>((Func<Vector3, Vector2>) (x => new Vector2(x.x, x.y))).ToList<Vector2>();
    List<int> indices = this.mask.triangles;
    if (this.isRebuildMeshMask)
    {
      List<Vector2> poly2 = new List<Vector2>();
      Rect rect = this.transform.GetComponent<RectTransform>().rect;
      poly2.Add(new Vector2(rect.xMin, rect.yMin));
      poly2.Add(new Vector2(rect.xMin, rect.yMax));
      poly2.Add(new Vector2(rect.xMax, rect.yMax));
      poly2.Add(new Vector2(rect.xMax, rect.yMin));
      List<Vector2> interPoly;
      if (ImageUtil.PolygonClip(poly1, poly2, out interPoly))
      {
        if (interPoly[0] == interPoly[interPoly.Count - 1])
          interPoly.RemoveAt(interPoly.Count - 1);
        poly1 = interPoly;
        indices = ((IEnumerable<int>) new Triangulator(interPoly.ToArray()).Triangulate()).ToList<int>();
      }
    }
    if (poly1 == null || indices == null)
      return;
    float width = this.image.rectTransform.rect.width;
    Rect rect1 = this.image.rectTransform.rect;
    float height = rect1.height;
    Vector4 vector4_1;
    if (!((UnityEngine.Object) this.image.texture != (UnityEngine.Object) null))
    {
      vector4_1 = Vector4.zero;
    }
    else
    {
      rect1 = this._image.uvRect;
      double yMin = (double) rect1.yMin;
      rect1 = this._image.uvRect;
      double xMin = (double) rect1.xMin;
      rect1 = this._image.uvRect;
      double yMax = (double) rect1.yMax;
      rect1 = this._image.uvRect;
      double xMax = (double) rect1.xMax;
      vector4_1 = new Vector4((float) yMin, (float) xMin, (float) yMax, (float) xMax);
    }
    Vector4 vector4_2 = vector4_1;
    float num1 = vector4_2.z - vector4_2.x;
    float num2 = vector4_2.w - vector4_2.y;
    float num3 = num1 / width;
    float num4 = num2 / height;
    float num5 = vector4_2.x + num1 * this.image.rectTransform.pivot.x;
    float num6 = vector4_2.y + num2 * this.image.rectTransform.pivot.y;
    for (int index = 0; index < poly1.Count; ++index)
    {
      UIVertex uiVertex = new UIVertex()
      {
        color = (Color32) this.image.color,
        position = (Vector3) poly1[index]
      };
      uiVertex.uv0 = (Vector4) new Vector2(uiVertex.position.x * num3 + num5, uiVertex.position.y * num4 + num6);
      this._uiVertices.Add(uiVertex);
    }
    vh.AddUIVertexStream(this._uiVertices, indices);
  }
}
