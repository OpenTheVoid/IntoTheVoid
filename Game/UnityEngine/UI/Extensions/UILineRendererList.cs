// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.UILineRendererList
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine.Sprites;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Primitives/UILineRendererList")]
[RequireComponent(typeof (RectTransform))]
public class UILineRendererList : UIPrimitiveBase
{
  private const float MIN_MITER_JOIN = 0.2617994f;
  private const float MIN_BEVEL_NICE_JOIN = 0.5235988f;
  private static Vector2 UV_TOP_LEFT;
  private static Vector2 UV_BOTTOM_LEFT;
  private static Vector2 UV_TOP_CENTER_LEFT;
  private static Vector2 UV_TOP_CENTER_RIGHT;
  private static Vector2 UV_BOTTOM_CENTER_LEFT;
  private static Vector2 UV_BOTTOM_CENTER_RIGHT;
  private static Vector2 UV_TOP_RIGHT;
  private static Vector2 UV_BOTTOM_RIGHT;
  private static Vector2[] startUvs;
  private static Vector2[] middleUvs;
  private static Vector2[] endUvs;
  private static Vector2[] fullUvs;
  [SerializeField]
  [Tooltip("Points to draw lines between\n Can be improved using the Resolution Option")]
  internal List<Vector2> m_points;
  [SerializeField]
  [Tooltip("Thickness of the line")]
  internal float lineThickness = 2f;
  [SerializeField]
  [Tooltip("Use the relative bounds of the Rect Transform (0,0 -> 0,1) or screen space coordinates")]
  internal bool relativeSize;
  [SerializeField]
  [Tooltip("Do the points identify a single line or split pairs of lines")]
  internal bool lineList;
  [SerializeField]
  [Tooltip("Add end caps to each line\nMultiple caps when used with Line List")]
  internal bool lineCaps;
  [SerializeField]
  [Tooltip("Resolution of the Bezier curve, different to line Resolution")]
  internal int bezierSegmentsPerCurve = 10;
  [Tooltip("The type of Join used between lines, Square/Mitre or Curved/Bevel")]
  public UILineRendererList.JoinType LineJoins;
  [Tooltip("Bezier method to apply to line, see docs for options\nCan't be used in conjunction with Resolution as Bezier already changes the resolution")]
  public UILineRendererList.BezierType BezierMode;
  [HideInInspector]
  public bool drivenExternally;

  public float LineThickness
  {
    get => this.lineThickness;
    set
    {
      this.lineThickness = value;
      this.SetAllDirty();
    }
  }

  public bool RelativeSize
  {
    get => this.relativeSize;
    set
    {
      this.relativeSize = value;
      this.SetAllDirty();
    }
  }

  public bool LineList
  {
    get => this.lineList;
    set
    {
      this.lineList = value;
      this.SetAllDirty();
    }
  }

  public bool LineCaps
  {
    get => this.lineCaps;
    set
    {
      this.lineCaps = value;
      this.SetAllDirty();
    }
  }

  public int BezierSegmentsPerCurve
  {
    get => this.bezierSegmentsPerCurve;
    set => this.bezierSegmentsPerCurve = value;
  }

  public List<Vector2> Points
  {
    get => this.m_points;
    set
    {
      if (this.m_points == value)
        return;
      this.m_points = value;
      this.SetAllDirty();
    }
  }

  public void AddPoint(Vector2 pointToAdd)
  {
    this.m_points.Add(pointToAdd);
    this.SetAllDirty();
  }

  public void RemovePoint(Vector2 pointToRemove)
  {
    this.m_points.Remove(pointToRemove);
    this.SetAllDirty();
  }

  public void ClearPoints()
  {
    this.m_points.Clear();
    this.SetAllDirty();
  }

  private void PopulateMesh(VertexHelper vh, List<Vector2> pointsToDraw)
  {
    if (this.BezierMode != UILineRendererList.BezierType.None && this.BezierMode != UILineRendererList.BezierType.Catenary && pointsToDraw.Count > 3)
    {
      BezierPath bezierPath = new BezierPath();
      bezierPath.SetControlPoints(pointsToDraw);
      bezierPath.SegmentsPerCurve = this.bezierSegmentsPerCurve;
      List<Vector2> vector2List;
      switch (this.BezierMode)
      {
        case UILineRendererList.BezierType.Basic:
          vector2List = bezierPath.GetDrawingPoints0();
          break;
        case UILineRendererList.BezierType.Improved:
          vector2List = bezierPath.GetDrawingPoints1();
          break;
        default:
          vector2List = bezierPath.GetDrawingPoints2();
          break;
      }
      pointsToDraw = vector2List;
    }
    if (this.BezierMode == UILineRendererList.BezierType.Catenary && pointsToDraw.Count == 2)
    {
      CableCurve cableCurve = new CableCurve(pointsToDraw);
      cableCurve.slack = this.Resolution;
      cableCurve.steps = this.BezierSegmentsPerCurve;
      pointsToDraw.Clear();
      pointsToDraw.AddRange((IEnumerable<Vector2>) cableCurve.Points());
    }
    if (this.ImproveResolution != ResolutionMode.None)
      pointsToDraw = this.IncreaseResolution(pointsToDraw);
    float num1 = !this.relativeSize ? 1f : this.rectTransform.rect.width;
    float num2 = !this.relativeSize ? 1f : this.rectTransform.rect.height;
    float num3 = -this.rectTransform.pivot.x * num1;
    float num4 = -this.rectTransform.pivot.y * num2;
    List<UIVertex[]> uiVertexArrayList = new List<UIVertex[]>();
    if (this.lineList)
    {
      for (int index = 1; index < pointsToDraw.Count; index += 2)
      {
        Vector2 start = pointsToDraw[index - 1];
        Vector2 end = pointsToDraw[index];
        start = new Vector2(start.x * num1 + num3, start.y * num2 + num4);
        end = new Vector2(end.x * num1 + num3, end.y * num2 + num4);
        if (this.lineCaps)
          uiVertexArrayList.Add(this.CreateLineCap(start, end, UILineRendererList.SegmentType.Start));
        uiVertexArrayList.Add(this.CreateLineSegment(start, end, UILineRendererList.SegmentType.Middle));
        if (this.lineCaps)
          uiVertexArrayList.Add(this.CreateLineCap(start, end, UILineRendererList.SegmentType.End));
      }
    }
    else
    {
      for (int index = 1; index < pointsToDraw.Count; ++index)
      {
        Vector2 start = pointsToDraw[index - 1];
        Vector2 end = pointsToDraw[index];
        start = new Vector2(start.x * num1 + num3, start.y * num2 + num4);
        end = new Vector2(end.x * num1 + num3, end.y * num2 + num4);
        if (this.lineCaps && index == 1)
          uiVertexArrayList.Add(this.CreateLineCap(start, end, UILineRendererList.SegmentType.Start));
        uiVertexArrayList.Add(this.CreateLineSegment(start, end, UILineRendererList.SegmentType.Middle));
        if (this.lineCaps && index == pointsToDraw.Count - 1)
          uiVertexArrayList.Add(this.CreateLineCap(start, end, UILineRendererList.SegmentType.End));
      }
    }
    for (int index = 0; index < uiVertexArrayList.Count; ++index)
    {
      if (!this.lineList && index < uiVertexArrayList.Count - 1)
      {
        Vector3 from = uiVertexArrayList[index][1].position - uiVertexArrayList[index][2].position;
        Vector3 to = uiVertexArrayList[index + 1][2].position - uiVertexArrayList[index + 1][1].position;
        float num5 = Vector2.Angle((Vector2) from, (Vector2) to) * ((float) Math.PI / 180f);
        float num6 = Mathf.Sign(Vector3.Cross(from.normalized, to.normalized).z);
        float num7 = this.lineThickness / (2f * Mathf.Tan(num5 / 2f));
        Vector3 vector3_1 = uiVertexArrayList[index][2].position - from.normalized * num7 * num6;
        Vector3 vector3_2 = uiVertexArrayList[index][3].position + from.normalized * num7 * num6;
        UILineRendererList.JoinType joinType = this.LineJoins;
        if (joinType == UILineRendererList.JoinType.Miter)
        {
          if ((double) num7 < (double) from.magnitude / 2.0 && (double) num7 < (double) to.magnitude / 2.0 && (double) num5 > 0.2617993950843811)
          {
            uiVertexArrayList[index][2].position = vector3_1;
            uiVertexArrayList[index][3].position = vector3_2;
            uiVertexArrayList[index + 1][0].position = vector3_2;
            uiVertexArrayList[index + 1][1].position = vector3_1;
          }
          else
            joinType = UILineRendererList.JoinType.Bevel;
        }
        if (joinType == UILineRendererList.JoinType.Bevel)
        {
          if ((double) num7 < (double) from.magnitude / 2.0 && (double) num7 < (double) to.magnitude / 2.0 && (double) num5 > 0.52359879016876221)
          {
            if ((double) num6 < 0.0)
            {
              uiVertexArrayList[index][2].position = vector3_1;
              uiVertexArrayList[index + 1][1].position = vector3_1;
            }
            else
            {
              uiVertexArrayList[index][3].position = vector3_2;
              uiVertexArrayList[index + 1][0].position = vector3_2;
            }
          }
          UIVertex[] verts = new UIVertex[4]
          {
            uiVertexArrayList[index][2],
            uiVertexArrayList[index][3],
            uiVertexArrayList[index + 1][0],
            uiVertexArrayList[index + 1][1]
          };
          vh.AddUIVertexQuad(verts);
        }
      }
      vh.AddUIVertexQuad(uiVertexArrayList[index]);
    }
    if (vh.currentVertCount <= 64000)
      return;
    Debug.LogError((object) $"Max Verticies size is 64000, current mesh verticies count is [{vh.currentVertCount.ToString()}] - Cannot Draw");
    vh.Clear();
  }

  protected override void OnPopulateMesh(VertexHelper vh)
  {
    if (this.m_points == null || this.m_points.Count <= 0)
      return;
    this.GeneratedUVs();
    vh.Clear();
    this.PopulateMesh(vh, this.m_points);
  }

  private UIVertex[] CreateLineCap(Vector2 start, Vector2 end, UILineRendererList.SegmentType type)
  {
    if (type == UILineRendererList.SegmentType.Start)
      return this.CreateLineSegment(start - (end - start).normalized * this.lineThickness / 2f, start, UILineRendererList.SegmentType.Start);
    if (type == UILineRendererList.SegmentType.End)
    {
      Vector2 end1 = end + (end - start).normalized * this.lineThickness / 2f;
      return this.CreateLineSegment(end, end1, UILineRendererList.SegmentType.End);
    }
    Debug.LogError((object) "Bad SegmentType passed in to CreateLineCap. Must be SegmentType.Start or SegmentType.End");
    return (UIVertex[]) null;
  }

  private UIVertex[] CreateLineSegment(
    Vector2 start,
    Vector2 end,
    UILineRendererList.SegmentType type)
  {
    Vector2 vector2_1 = new Vector2(start.y - end.y, end.x - start.x).normalized * this.lineThickness / 2f;
    Vector2 vector2_2 = start - vector2_1;
    Vector2 vector2_3 = start + vector2_1;
    Vector2 vector2_4 = end + vector2_1;
    Vector2 vector2_5 = end - vector2_1;
    switch (type)
    {
      case UILineRendererList.SegmentType.Start:
        return this.SetVbo(new Vector2[4]
        {
          vector2_2,
          vector2_3,
          vector2_4,
          vector2_5
        }, UILineRendererList.startUvs);
      case UILineRendererList.SegmentType.End:
        return this.SetVbo(new Vector2[4]
        {
          vector2_2,
          vector2_3,
          vector2_4,
          vector2_5
        }, UILineRendererList.endUvs);
      case UILineRendererList.SegmentType.Full:
        return this.SetVbo(new Vector2[4]
        {
          vector2_2,
          vector2_3,
          vector2_4,
          vector2_5
        }, UILineRendererList.fullUvs);
      default:
        return this.SetVbo(new Vector2[4]
        {
          vector2_2,
          vector2_3,
          vector2_4,
          vector2_5
        }, UILineRendererList.middleUvs);
    }
  }

  protected override void GeneratedUVs()
  {
    if ((UnityEngine.Object) this.activeSprite != (UnityEngine.Object) null)
    {
      Vector4 outerUv = DataUtility.GetOuterUV(this.activeSprite);
      Vector4 innerUv = DataUtility.GetInnerUV(this.activeSprite);
      UILineRendererList.UV_TOP_LEFT = new Vector2(outerUv.x, outerUv.y);
      UILineRendererList.UV_BOTTOM_LEFT = new Vector2(outerUv.x, outerUv.w);
      UILineRendererList.UV_TOP_CENTER_LEFT = new Vector2(innerUv.x, innerUv.y);
      UILineRendererList.UV_TOP_CENTER_RIGHT = new Vector2(innerUv.z, innerUv.y);
      UILineRendererList.UV_BOTTOM_CENTER_LEFT = new Vector2(innerUv.x, innerUv.w);
      UILineRendererList.UV_BOTTOM_CENTER_RIGHT = new Vector2(innerUv.z, innerUv.w);
      UILineRendererList.UV_TOP_RIGHT = new Vector2(outerUv.z, outerUv.y);
      UILineRendererList.UV_BOTTOM_RIGHT = new Vector2(outerUv.z, outerUv.w);
    }
    else
    {
      UILineRendererList.UV_TOP_LEFT = Vector2.zero;
      UILineRendererList.UV_BOTTOM_LEFT = new Vector2(0.0f, 1f);
      UILineRendererList.UV_TOP_CENTER_LEFT = new Vector2(0.5f, 0.0f);
      UILineRendererList.UV_TOP_CENTER_RIGHT = new Vector2(0.5f, 0.0f);
      UILineRendererList.UV_BOTTOM_CENTER_LEFT = new Vector2(0.5f, 1f);
      UILineRendererList.UV_BOTTOM_CENTER_RIGHT = new Vector2(0.5f, 1f);
      UILineRendererList.UV_TOP_RIGHT = new Vector2(1f, 0.0f);
      UILineRendererList.UV_BOTTOM_RIGHT = Vector2.one;
    }
    UILineRendererList.startUvs = new Vector2[4]
    {
      UILineRendererList.UV_TOP_LEFT,
      UILineRendererList.UV_BOTTOM_LEFT,
      UILineRendererList.UV_BOTTOM_CENTER_LEFT,
      UILineRendererList.UV_TOP_CENTER_LEFT
    };
    UILineRendererList.middleUvs = new Vector2[4]
    {
      UILineRendererList.UV_TOP_CENTER_LEFT,
      UILineRendererList.UV_BOTTOM_CENTER_LEFT,
      UILineRendererList.UV_BOTTOM_CENTER_RIGHT,
      UILineRendererList.UV_TOP_CENTER_RIGHT
    };
    UILineRendererList.endUvs = new Vector2[4]
    {
      UILineRendererList.UV_TOP_CENTER_RIGHT,
      UILineRendererList.UV_BOTTOM_CENTER_RIGHT,
      UILineRendererList.UV_BOTTOM_RIGHT,
      UILineRendererList.UV_TOP_RIGHT
    };
    UILineRendererList.fullUvs = new Vector2[4]
    {
      UILineRendererList.UV_TOP_LEFT,
      UILineRendererList.UV_BOTTOM_LEFT,
      UILineRendererList.UV_BOTTOM_RIGHT,
      UILineRendererList.UV_TOP_RIGHT
    };
  }

  protected override void ResolutionToNativeSize(float distance)
  {
    if (!this.UseNativeSize)
      return;
    this.m_Resolution = distance / (this.activeSprite.rect.width / this.pixelsPerUnit);
    this.lineThickness = this.activeSprite.rect.height / this.pixelsPerUnit;
  }

  private enum SegmentType
  {
    Start,
    Middle,
    End,
    Full,
  }

  public enum JoinType
  {
    Bevel,
    Miter,
  }

  public enum BezierType
  {
    None,
    Quick,
    Basic,
    Improved,
    Catenary,
  }
}
