// Decompiled with JetBrains decompiler
// Type: Spine.MeshAttachment
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Spine;

public class MeshAttachment(string name) : VertexAttachment(name), IHasRendererObject
{
  internal float regionOffsetX;
  internal float regionOffsetY;
  internal float regionWidth;
  internal float regionHeight;
  internal float regionOriginalWidth;
  internal float regionOriginalHeight;
  private MeshAttachment parentMesh;
  internal float[] uvs;
  internal float[] regionUVs;
  internal int[] triangles;
  internal float r = 1f;
  internal float g = 1f;
  internal float b = 1f;
  internal float a = 1f;
  internal int hulllength;
  internal bool inheritDeform;

  public int HullLength
  {
    get => this.hulllength;
    set => this.hulllength = value;
  }

  public float[] RegionUVs
  {
    get => this.regionUVs;
    set => this.regionUVs = value;
  }

  public float[] UVs
  {
    get => this.uvs;
    set => this.uvs = value;
  }

  public int[] Triangles
  {
    get => this.triangles;
    set => this.triangles = value;
  }

  public float R
  {
    get => this.r;
    set => this.r = value;
  }

  public float G
  {
    get => this.g;
    set => this.g = value;
  }

  public float B
  {
    get => this.b;
    set => this.b = value;
  }

  public float A
  {
    get => this.a;
    set => this.a = value;
  }

  public string Path { get; set; }

  public object RendererObject { get; set; }

  public float RegionU { get; set; }

  public float RegionV { get; set; }

  public float RegionU2 { get; set; }

  public float RegionV2 { get; set; }

  public bool RegionRotate { get; set; }

  public float RegionOffsetX
  {
    get => this.regionOffsetX;
    set => this.regionOffsetX = value;
  }

  public float RegionOffsetY
  {
    get => this.regionOffsetY;
    set => this.regionOffsetY = value;
  }

  public float RegionWidth
  {
    get => this.regionWidth;
    set => this.regionWidth = value;
  }

  public float RegionHeight
  {
    get => this.regionHeight;
    set => this.regionHeight = value;
  }

  public float RegionOriginalWidth
  {
    get => this.regionOriginalWidth;
    set => this.regionOriginalWidth = value;
  }

  public float RegionOriginalHeight
  {
    get => this.regionOriginalHeight;
    set => this.regionOriginalHeight = value;
  }

  public bool InheritDeform
  {
    get => this.inheritDeform;
    set => this.inheritDeform = value;
  }

  public MeshAttachment ParentMesh
  {
    get => this.parentMesh;
    set
    {
      this.parentMesh = value;
      if (value == null)
        return;
      this.bones = value.bones;
      this.vertices = value.vertices;
      this.worldVerticesLength = value.worldVerticesLength;
      this.regionUVs = value.regionUVs;
      this.triangles = value.triangles;
      this.HullLength = value.HullLength;
      this.Edges = value.Edges;
      this.Width = value.Width;
      this.Height = value.Height;
    }
  }

  public int[] Edges { get; set; }

  public float Width { get; set; }

  public float Height { get; set; }

  public void UpdateUVs()
  {
    float[] regionUvs = this.regionUVs;
    if (this.uvs == null || this.uvs.Length != regionUvs.Length)
      this.uvs = new float[regionUvs.Length];
    float[] uvs = this.uvs;
    if (this.RegionRotate)
    {
      float num1 = this.regionWidth / (this.RegionV2 - this.RegionV);
      float num2 = this.regionHeight / (this.RegionU2 - this.RegionU);
      float num3 = this.RegionU - (this.RegionOriginalHeight - this.RegionOffsetY - this.RegionHeight) / num2;
      float num4 = this.RegionV - (this.RegionOriginalWidth - this.RegionOffsetX - this.RegionWidth) / num1;
      float num5 = this.RegionOriginalHeight / num2;
      float num6 = this.RegionOriginalWidth / num1;
      int index = 0;
      for (int length = uvs.Length; index < length; index += 2)
      {
        uvs[index] = num3 + regionUvs[index + 1] * num5;
        uvs[index + 1] = (float) ((double) num4 + (double) num6 - (double) regionUvs[index] * (double) num6);
      }
    }
    else
    {
      float num7 = this.regionWidth / (this.RegionU2 - this.RegionU);
      float num8 = this.regionHeight / (this.RegionV2 - this.RegionV);
      float num9 = this.RegionU - this.RegionOffsetX / num7;
      float num10 = this.RegionV - (this.RegionOriginalHeight - this.RegionOffsetY - this.RegionHeight) / num8;
      float num11 = this.RegionOriginalWidth / num7;
      float num12 = this.RegionOriginalHeight / num8;
      int index = 0;
      for (int length = uvs.Length; index < length; index += 2)
      {
        uvs[index] = num9 + regionUvs[index] * num11;
        uvs[index + 1] = num10 + regionUvs[index + 1] * num12;
      }
    }
  }

  public override bool ApplyDeform(VertexAttachment sourceAttachment)
  {
    if (this == sourceAttachment)
      return true;
    return this.inheritDeform && this.parentMesh == sourceAttachment;
  }
}
