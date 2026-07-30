// Decompiled with JetBrains decompiler
// Type: MeshMask
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
[AddComponentMenu("UI/Custom/Mesh Mask")]
[RequireComponent(typeof (PolygonCollider2D))]
public class MeshMask : MonoBehaviour
{
  [MeshMaskReadOnly]
  [Tooltip("根据PolygonCollider2D自动算出")]
  public List<int> triangles;
  [MeshMaskReadOnly]
  [Tooltip("根据PolygonCollider2D自动算出")]
  public List<Vector2> vertices;
  private Image _image;
  private PolygonCollider2D _polygon2d;

  public Image image
  {
    get
    {
      if ((Object) this._image == (Object) null)
        this._image = this.GetComponent<Image>();
      return this._image;
    }
  }

  public PolygonCollider2D polygon2d
  {
    get
    {
      if ((Object) this._polygon2d == (Object) null)
        this._polygon2d = this.GetComponent<PolygonCollider2D>();
      return this._polygon2d;
    }
  }

  public void Awake()
  {
    foreach (Image image in ((IEnumerable<Image>) this.GetComponentsInChildren<Image>()).ToList<Image>())
    {
      if ((Object) image.gameObject != (Object) this.gameObject)
      {
        if ((Object) image.gameObject.GetComponent<MeshImage>() != (Object) null)
          image.gameObject.GetComponent<MeshImage>().mask = this;
        if ((Object) image.gameObject.GetComponent<MeshRawImage>() != (Object) null)
          image.gameObject.GetComponent<MeshRawImage>().mask = this;
        if ((Object) image.gameObject.GetComponent<MeshButton>() != (Object) null)
          image.gameObject.GetComponent<MeshButton>().mask = this;
      }
    }
  }

  [ContextMenu("根据Image组件生成Mask")]
  private void CreateMeshMaskByImage()
  {
  }

  [ContextMenu("根据Collider组件生成Mask")]
  private void CreateMeshMaskByPolygonCollider2D()
  {
  }
}
