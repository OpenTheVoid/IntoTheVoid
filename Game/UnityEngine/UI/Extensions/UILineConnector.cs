// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.UILineConnector
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/UI Line Connector")]
[RequireComponent(typeof (UILineRenderer))]
[ExecuteInEditMode]
public class UILineConnector : MonoBehaviour
{
  public RectTransform[] transforms;
  public bool IsRelative;
  private Vector2[] previousPositions;
  private RectTransform canvas;
  private RectTransform rt;
  private UILineRenderer lr;

  private void Awake()
  {
    this.rt = this.GetComponent<RectTransform>();
    this.lr = this.GetComponent<UILineRenderer>();
    RectTransform componentInParent = this.GetComponentInParent<RectTransform>();
    if (!(bool) (Object) componentInParent)
      return;
    Canvas parentCanvas = componentInParent.GetParentCanvas();
    if (!(bool) (Object) parentCanvas)
      return;
    this.canvas = parentCanvas.GetComponent<RectTransform>();
  }

  private void Update()
  {
    if (this.transforms == null || this.transforms.Length < 1 || !(bool) (Object) this.canvas)
      return;
    if (this.previousPositions != null && this.previousPositions.Length == this.transforms.Length)
    {
      bool flag = false;
      for (int index = 0; index < this.transforms.Length; ++index)
      {
        if (!flag && this.previousPositions[index] != this.transforms[index].anchoredPosition)
          flag = true;
      }
      if (!flag)
        return;
    }
    Vector2 pivot1 = this.rt.pivot;
    Vector2 pivot2 = this.canvas.pivot;
    Vector3[] vector3Array1 = new Vector3[this.transforms.Length];
    Vector3[] vector3Array2 = new Vector3[this.transforms.Length];
    Vector2[] vector2Array = new Vector2[this.transforms.Length];
    for (int index = 0; index < this.transforms.Length; ++index)
      vector3Array1[index] = this.transforms[index].TransformPoint((Vector3) pivot1);
    for (int index = 0; index < this.transforms.Length; ++index)
      vector3Array2[index] = this.canvas.InverseTransformPoint(vector3Array1[index]);
    for (int index = 0; index < this.transforms.Length; ++index)
    {
      if (this.IsRelative)
      {
        if (this.transforms[index].position == this.rt.position)
          vector2Array[index] = Vector2.zero;
        else if (index == 0)
        {
          vector2Array[index] = new Vector2(vector3Array2[index].x, vector3Array2[index].y);
        }
        else
        {
          Vector2 vector2_1 = new Vector2(vector3Array2[index].x, vector3Array2[index].y);
          Vector2 vector2_2 = new Vector2(vector3Array2[index - 1].x, vector3Array2[index - 1].y);
          vector2Array[index] = vector2_1 - vector2_2;
        }
      }
      else
        vector2Array[index] = new Vector2(vector3Array2[index].x, vector3Array2[index].y);
    }
    this.lr.Points = vector2Array;
    this.lr.RelativeSize = false;
    this.lr.drivenExternally = true;
    this.previousPositions = new Vector2[this.transforms.Length];
    for (int index = 0; index < this.transforms.Length; ++index)
      this.previousPositions[index] = this.transforms[index].anchoredPosition;
  }

  public void AddTransform(RectTransform rectTransform)
  {
    if ((Object) rectTransform == (Object) null)
      return;
    List<RectTransform> list = ((IEnumerable<RectTransform>) this.transforms).ToList<RectTransform>();
    list.Add(rectTransform);
    this.transforms = list.ToArray();
  }

  public void AddTransforms(RectTransform[] rectTransforms)
  {
    if (rectTransforms == null)
      return;
    this.transforms = rectTransforms;
  }
}
