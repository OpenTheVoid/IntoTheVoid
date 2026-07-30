// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.Gradient
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/Gradient")]
public class Gradient : BaseMeshEffect
{
  [SerializeField]
  private GradientMode _gradientMode;
  [SerializeField]
  private GradientDir _gradientDir;
  [SerializeField]
  private bool _overwriteAllColor;
  [SerializeField]
  private Color _vertex1 = Color.white;
  [SerializeField]
  private Color _vertex2 = Color.black;
  private Graphic targetGraphic;

  public GradientMode GradientMode
  {
    get => this._gradientMode;
    set
    {
      this._gradientMode = value;
      this.graphic.SetVerticesDirty();
    }
  }

  public GradientDir GradientDir
  {
    get => this._gradientDir;
    set
    {
      this._gradientDir = value;
      this.graphic.SetVerticesDirty();
    }
  }

  public bool OverwriteAllColor
  {
    get => this._overwriteAllColor;
    set
    {
      this._overwriteAllColor = value;
      this.graphic.SetVerticesDirty();
    }
  }

  public Color Vertex1
  {
    get => this._vertex1;
    set
    {
      this._vertex1 = value;
      this.graphic.SetAllDirty();
    }
  }

  public Color Vertex2
  {
    get => this._vertex2;
    set
    {
      this._vertex2 = value;
      this.graphic.SetAllDirty();
    }
  }

  protected override void Awake() => this.targetGraphic = this.GetComponent<Graphic>();

  public override void ModifyMesh(VertexHelper vh)
  {
    int currentVertCount = vh.currentVertCount;
    if (!this.IsActive() || currentVertCount == 0)
      return;
    List<UIVertex> stream = new List<UIVertex>();
    vh.GetUIVertexStream(stream);
    UIVertex vertex = new UIVertex();
    if (this._gradientMode == GradientMode.Global)
    {
      if (this._gradientDir == GradientDir.DiagonalLeftToRight || this._gradientDir == GradientDir.DiagonalRightToLeft)
        this._gradientDir = GradientDir.Vertical;
      float num1 = this._gradientDir == GradientDir.Vertical ? stream[stream.Count - 1].position.y : stream[stream.Count - 1].position.x;
      float num2 = (this._gradientDir == GradientDir.Vertical ? stream[0].position.y : stream[0].position.x) - num1;
      for (int i = 0; i < currentVertCount; ++i)
      {
        vh.PopulateUIVertex(ref vertex, i);
        if (this._overwriteAllColor || !((Color) vertex.color != this.targetGraphic.color))
        {
          ref Color32 local = ref vertex.color;
          local = (Color32) ((Color) local * Color.Lerp(this._vertex2, this._vertex1, ((this._gradientDir == GradientDir.Vertical ? vertex.position.y : vertex.position.x) - num1) / num2));
          vh.SetUIVertex(vertex, i);
        }
      }
    }
    else
    {
      for (int i = 0; i < currentVertCount; ++i)
      {
        vh.PopulateUIVertex(ref vertex, i);
        if (this._overwriteAllColor || this.CompareCarefully((Color) vertex.color, this.targetGraphic.color))
        {
          switch (this._gradientDir)
          {
            case GradientDir.Vertical:
              ref Color32 local1 = ref vertex.color;
              local1 = (Color32) ((Color) local1 * (i % 4 == 0 || (i - 1) % 4 == 0 ? this._vertex1 : this._vertex2));
              break;
            case GradientDir.Horizontal:
              ref Color32 local2 = ref vertex.color;
              local2 = (Color32) ((Color) local2 * (i % 4 == 0 || (i - 3) % 4 == 0 ? this._vertex1 : this._vertex2));
              break;
            case GradientDir.DiagonalLeftToRight:
              ref Color32 local3 = ref vertex.color;
              local3 = (Color32) ((Color) local3 * (i % 4 == 0 ? this._vertex1 : ((i - 2) % 4 == 0 ? this._vertex2 : Color.Lerp(this._vertex2, this._vertex1, 0.5f))));
              break;
            case GradientDir.DiagonalRightToLeft:
              ref Color32 local4 = ref vertex.color;
              local4 = (Color32) ((Color) local4 * ((i - 1) % 4 == 0 ? this._vertex1 : ((i - 3) % 4 == 0 ? this._vertex2 : Color.Lerp(this._vertex2, this._vertex1, 0.5f))));
              break;
          }
          vh.SetUIVertex(vertex, i);
        }
      }
    }
  }

  private bool CompareCarefully(Color col1, Color col2)
  {
    return (double) Mathf.Abs(col1.r - col2.r) < 3.0 / 1000.0 && (double) Mathf.Abs(col1.g - col2.g) < 3.0 / 1000.0 && (double) Mathf.Abs(col1.b - col2.b) < 3.0 / 1000.0 && (double) Mathf.Abs(col1.a - col2.a) < 3.0 / 1000.0;
  }
}
