// Decompiled with JetBrains decompiler
// Type: MeshButton
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

#nullable disable
[AddComponentMenu("UI/Custom/Mesh Button")]
[RequireComponent(typeof (Image))]
public class MeshButton : UIBehaviour, ICanvasRaycastFilter
{
  public MeshMask mask;
  private Image _image;

  public Image image
  {
    get
    {
      if ((UnityEngine.Object) this._image == (UnityEngine.Object) null)
        this._image = this.GetComponent<Image>();
      return this._image;
    }
  }

  public virtual bool IsRaycastLocationValid(Vector2 screenPoint, Camera eventCamera)
  {
    if ((UnityEngine.Object) this.image.overrideSprite == (UnityEngine.Object) null)
      return true;
    bool flag = true;
    if ((UnityEngine.Object) this.mask != (UnityEngine.Object) null && this.mask.vertices != null)
    {
      Vector2 localPoint;
      RectTransformUtility.ScreenPointToLocalPointInRectangle(this.image.rectTransform, screenPoint, eventCamera, out localPoint);
      List<Vector2> list = this.mask.vertices.Select<Vector2, Vector2>((Func<Vector2, Vector2>) (x =>
      {
        Vector3 vector3 = this.transform.InverseTransformPoint(this.mask.transform.TransformPoint((Vector3) x));
        return new Vector2(vector3.x, vector3.y);
      })).ToList<Vector2>();
      flag = ImageUtil.Contains(localPoint, list);
    }
    return flag;
  }
}
