// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.UICornerCut
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Primitives/Cut Corners")]
public class UICornerCut : UIPrimitiveBase
{
  public Vector2 cornerSize = new Vector2(16f, 16f);
  [Header("Corners to cut")]
  [SerializeField]
  private bool m_cutUL = true;
  [SerializeField]
  private bool m_cutUR;
  [SerializeField]
  private bool m_cutLL;
  [SerializeField]
  private bool m_cutLR;
  [Tooltip("Up-Down colors become Left-Right colors")]
  [SerializeField]
  private bool m_makeColumns;
  [Header("Color the cut bars differently")]
  [SerializeField]
  private bool m_useColorUp;
  [SerializeField]
  private Color32 m_colorUp;
  [SerializeField]
  private bool m_useColorDown;
  [SerializeField]
  private Color32 m_colorDown;

  public bool CutUL
  {
    get => this.m_cutUL;
    set
    {
      this.m_cutUL = value;
      this.SetAllDirty();
    }
  }

  public bool CutUR
  {
    get => this.m_cutUR;
    set
    {
      this.m_cutUR = value;
      this.SetAllDirty();
    }
  }

  public bool CutLL
  {
    get => this.m_cutLL;
    set
    {
      this.m_cutLL = value;
      this.SetAllDirty();
    }
  }

  public bool CutLR
  {
    get => this.m_cutLR;
    set
    {
      this.m_cutLR = value;
      this.SetAllDirty();
    }
  }

  public bool MakeColumns
  {
    get => this.m_makeColumns;
    set
    {
      this.m_makeColumns = value;
      this.SetAllDirty();
    }
  }

  public bool UseColorUp
  {
    get => this.m_useColorUp;
    set => this.m_useColorUp = value;
  }

  public Color32 ColorUp
  {
    get => this.m_colorUp;
    set => this.m_colorUp = value;
  }

  public bool UseColorDown
  {
    get => this.m_useColorDown;
    set => this.m_useColorDown = value;
  }

  public Color32 ColorDown
  {
    get => this.m_colorDown;
    set => this.m_colorDown = value;
  }

  protected override void OnPopulateMesh(VertexHelper vh)
  {
    Rect rect1 = this.rectTransform.rect;
    Rect rect2 = rect1;
    Color32 color = (Color32) this.color;
    bool flag1 = this.m_cutUL | this.m_cutUR;
    bool flag2 = this.m_cutLL | this.m_cutLR;
    bool flag3 = this.m_cutLL | this.m_cutUL;
    bool flag4 = this.m_cutLR | this.m_cutUR;
    if (!(flag1 | flag2) || (double) this.cornerSize.sqrMagnitude <= 0.0)
      return;
    vh.Clear();
    if (flag3)
      rect2.xMin += this.cornerSize.x;
    if (flag2)
      rect2.yMin += this.cornerSize.y;
    if (flag1)
      rect2.yMax -= this.cornerSize.y;
    if (flag4)
      rect2.xMax -= this.cornerSize.x;
    if (this.m_makeColumns)
    {
      Vector2 b1 = new Vector2(rect1.xMin, this.m_cutUL ? rect2.yMax : rect1.yMax);
      Vector2 a1 = new Vector2(rect1.xMax, this.m_cutUR ? rect2.yMax : rect1.yMax);
      Vector2 a2 = new Vector2(rect1.xMin, this.m_cutLL ? rect2.yMin : rect1.yMin);
      Vector2 b2 = new Vector2(rect1.xMax, this.m_cutLR ? rect2.yMin : rect1.yMin);
      if (flag3)
        UICornerCut.AddSquare(a2, b1, new Vector2(rect2.xMin, rect1.yMax), new Vector2(rect2.xMin, rect1.yMin), rect1, this.m_useColorUp ? this.m_colorUp : color, vh);
      if (flag4)
        UICornerCut.AddSquare(a1, b2, new Vector2(rect2.xMax, rect1.yMin), new Vector2(rect2.xMax, rect1.yMax), rect1, this.m_useColorDown ? this.m_colorDown : color, vh);
    }
    else
    {
      Vector2 a3 = new Vector2(this.m_cutUL ? rect2.xMin : rect1.xMin, rect1.yMax);
      Vector2 b3 = new Vector2(this.m_cutUR ? rect2.xMax : rect1.xMax, rect1.yMax);
      Vector2 b4 = new Vector2(this.m_cutLL ? rect2.xMin : rect1.xMin, rect1.yMin);
      Vector2 a4 = new Vector2(this.m_cutLR ? rect2.xMax : rect1.xMax, rect1.yMin);
      if (flag2)
        UICornerCut.AddSquare(a4, b4, new Vector2(rect1.xMin, rect2.yMin), new Vector2(rect1.xMax, rect2.yMin), rect1, this.m_useColorDown ? this.m_colorDown : color, vh);
      if (flag1)
        UICornerCut.AddSquare(a3, b3, new Vector2(rect1.xMax, rect2.yMax), new Vector2(rect1.xMin, rect2.yMax), rect1, this.m_useColorUp ? this.m_colorUp : color, vh);
    }
    if (this.m_makeColumns)
      UICornerCut.AddSquare(new Rect(rect2.xMin, rect1.yMin, rect2.width, rect1.height), rect1, color, vh);
    else
      UICornerCut.AddSquare(new Rect(rect1.xMin, rect2.yMin, rect1.width, rect2.height), rect1, color, vh);
  }

  private static void AddSquare(Rect rect, Rect rectUV, Color32 color32, VertexHelper vh)
  {
    int num1 = UICornerCut.AddVert(rect.xMin, rect.yMin, rectUV, color32, vh);
    int idx1_1 = UICornerCut.AddVert(rect.xMin, rect.yMax, rectUV, color32, vh);
    int num2 = UICornerCut.AddVert(rect.xMax, rect.yMax, rectUV, color32, vh);
    int idx1_2 = UICornerCut.AddVert(rect.xMax, rect.yMin, rectUV, color32, vh);
    vh.AddTriangle(num1, idx1_1, num2);
    vh.AddTriangle(num2, idx1_2, num1);
  }

  private static void AddSquare(
    Vector2 a,
    Vector2 b,
    Vector2 c,
    Vector2 d,
    Rect rectUV,
    Color32 color32,
    VertexHelper vh)
  {
    int num1 = UICornerCut.AddVert(a.x, a.y, rectUV, color32, vh);
    int idx1_1 = UICornerCut.AddVert(b.x, b.y, rectUV, color32, vh);
    int num2 = UICornerCut.AddVert(c.x, c.y, rectUV, color32, vh);
    int idx1_2 = UICornerCut.AddVert(d.x, d.y, rectUV, color32, vh);
    vh.AddTriangle(num1, idx1_1, num2);
    vh.AddTriangle(num2, idx1_2, num1);
  }

  private static int AddVert(float x, float y, Rect area, Color32 color32, VertexHelper vh)
  {
    Vector2 uv0 = new Vector2(Mathf.InverseLerp(area.xMin, area.xMax, x), Mathf.InverseLerp(area.yMin, area.yMax, y));
    vh.AddVert(new Vector3(x, y), color32, (Vector4) uv0);
    return vh.currentVertCount - 1;
  }
}
