// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.UISquircle
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Extensions/Primitives/Squircle")]
public class UISquircle : UIPrimitiveBase
{
  private const float C = 1f;
  [Space]
  public UISquircle.Type squircleType = UISquircle.Type.Scaled;
  [Range(1f, 40f)]
  public float n = 4f;
  [Min(0.1f)]
  public float delta = 5f;
  public float quality = 0.1f;
  [Min(0.0f)]
  public float radius = 1000f;
  private float a;
  private float b;
  private List<Vector2> vert = new List<Vector2>();

  private float SquircleFunc(float t, bool xByY)
  {
    return xByY ? (float) Math.Pow(1.0 - Math.Pow((double) t / (double) this.a, (double) this.n), 1.0 / (double) this.n) * this.b : (float) Math.Pow(1.0 - Math.Pow((double) t / (double) this.b, (double) this.n), 1.0 / (double) this.n) * this.a;
  }

  protected override void OnPopulateMesh(VertexHelper vh)
  {
    float num1 = 0.0f;
    float num2 = 0.0f;
    float x = this.rectTransform.rect.width / 2f;
    float y = this.rectTransform.rect.height / 2f;
    if (this.squircleType == UISquircle.Type.Classic)
    {
      this.a = x;
      this.b = y;
    }
    else
    {
      this.a = Mathf.Min(new float[3]{ x, y, this.radius });
      this.b = this.a;
      num1 = x - this.a;
      num2 = y - this.a;
    }
    float t1 = 0.0f;
    float t2 = 1f;
    this.vert.Clear();
    this.vert.Add(new Vector2(0.0f, y));
    for (; (double) t1 < (double) t2; t1 += this.delta)
    {
      t2 = this.SquircleFunc(t1, true);
      this.vert.Add(new Vector2(num1 + t1, num2 + t2));
    }
    if (float.IsNaN(this.vert.Last<Vector2>().y))
      this.vert.RemoveAt(this.vert.Count - 1);
    for (; (double) t2 > 0.0; t2 -= this.delta)
    {
      float num3 = this.SquircleFunc(t2, false);
      this.vert.Add(new Vector2(num1 + num3, num2 + t2));
    }
    this.vert.Add(new Vector2(x, 0.0f));
    for (int index = 1; index < this.vert.Count - 1; ++index)
    {
      if ((double) this.vert[index].x < (double) this.vert[index].y)
      {
        if ((double) this.vert[index - 1].y - (double) this.vert[index].y < (double) this.quality)
        {
          this.vert.RemoveAt(index);
          --index;
        }
      }
      else if ((double) this.vert[index].x - (double) this.vert[index - 1].x < (double) this.quality)
      {
        this.vert.RemoveAt(index);
        --index;
      }
    }
    this.vert.AddRange(this.vert.AsEnumerable<Vector2>().Reverse<Vector2>().Select<Vector2, Vector2>((Func<Vector2, Vector2>) (t => new Vector2(t.x, -t.y))));
    this.vert.AddRange(this.vert.AsEnumerable<Vector2>().Reverse<Vector2>().Select<Vector2, Vector2>((Func<Vector2, Vector2>) (t => new Vector2(-t.x, t.y))));
    vh.Clear();
    for (int index = 0; index < this.vert.Count - 1; ++index)
    {
      vh.AddVert((Vector3) this.vert[index], (Color32) this.color, (Vector4) Vector2.zero);
      vh.AddVert((Vector3) this.vert[index + 1], (Color32) this.color, (Vector4) Vector2.zero);
      vh.AddVert((Vector3) Vector2.zero, (Color32) this.color, (Vector4) Vector2.zero);
      vh.AddTriangle(index * 3, index * 3 + 1, index * 3 + 2);
    }
  }

  public enum Type
  {
    Classic,
    Scaled,
  }
}
