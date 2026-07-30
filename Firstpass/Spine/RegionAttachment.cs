// Decompiled with JetBrains decompiler
// Type: Spine.RegionAttachment
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Spine;

public class RegionAttachment(string name) : Attachment(name), IHasRendererObject
{
  public const int BLX = 0;
  public const int BLY = 1;
  public const int ULX = 2;
  public const int ULY = 3;
  public const int URX = 4;
  public const int URY = 5;
  public const int BRX = 6;
  public const int BRY = 7;
  internal float x;
  internal float y;
  internal float rotation;
  internal float scaleX = 1f;
  internal float scaleY = 1f;
  internal float width;
  internal float height;
  internal float regionOffsetX;
  internal float regionOffsetY;
  internal float regionWidth;
  internal float regionHeight;
  internal float regionOriginalWidth;
  internal float regionOriginalHeight;
  internal float[] offset = new float[8];
  internal float[] uvs = new float[8];
  internal float r = 1f;
  internal float g = 1f;
  internal float b = 1f;
  internal float a = 1f;

  public float X
  {
    get => this.x;
    set => this.x = value;
  }

  public float Y
  {
    get => this.y;
    set => this.y = value;
  }

  public float Rotation
  {
    get => this.rotation;
    set => this.rotation = value;
  }

  public float ScaleX
  {
    get => this.scaleX;
    set => this.scaleX = value;
  }

  public float ScaleY
  {
    get => this.scaleY;
    set => this.scaleY = value;
  }

  public float Width
  {
    get => this.width;
    set => this.width = value;
  }

  public float Height
  {
    get => this.height;
    set => this.height = value;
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

  public float[] Offset => this.offset;

  public float[] UVs => this.uvs;

  public void UpdateOffset()
  {
    float width = this.width;
    float height = this.height;
    float num1 = width * 0.5f;
    float num2 = height * 0.5f;
    float num3 = -num1;
    float num4 = -num2;
    if ((double) this.regionOriginalWidth != 0.0)
    {
      num3 += this.regionOffsetX / this.regionOriginalWidth * width;
      num4 += this.regionOffsetY / this.regionOriginalHeight * height;
      num1 -= (this.regionOriginalWidth - this.regionOffsetX - this.regionWidth) / this.regionOriginalWidth * width;
      num2 -= (this.regionOriginalHeight - this.regionOffsetY - this.regionHeight) / this.regionOriginalHeight * height;
    }
    float scaleX = this.scaleX;
    float scaleY = this.scaleY;
    float num5 = num3 * scaleX;
    float num6 = num4 * scaleY;
    float num7 = num1 * scaleX;
    float num8 = num2 * scaleY;
    double rotation = (double) this.rotation;
    float num9 = MathUtils.CosDeg((float) rotation);
    float num10 = MathUtils.SinDeg((float) rotation);
    float x = this.x;
    float y = this.y;
    float num11 = num5 * num9 + x;
    float num12 = num5 * num10;
    float num13 = num6 * num9 + y;
    float num14 = num6 * num10;
    float num15 = num7 * num9 + x;
    float num16 = num7 * num10;
    float num17 = num8 * num9 + y;
    float num18 = num8 * num10;
    float[] offset = this.offset;
    offset[0] = num11 - num14;
    offset[1] = num13 + num12;
    offset[2] = num11 - num18;
    offset[3] = num17 + num12;
    offset[4] = num15 - num18;
    offset[5] = num17 + num16;
    offset[6] = num15 - num14;
    offset[7] = num13 + num16;
  }

  public void SetUVs(float u, float v, float u2, float v2, bool rotate)
  {
    float[] uvs = this.uvs;
    if (rotate)
    {
      uvs[4] = u;
      uvs[5] = v2;
      uvs[6] = u;
      uvs[7] = v;
      uvs[0] = u2;
      uvs[1] = v;
      uvs[2] = u2;
      uvs[3] = v2;
    }
    else
    {
      uvs[2] = u;
      uvs[3] = v2;
      uvs[4] = u;
      uvs[5] = v;
      uvs[6] = u2;
      uvs[7] = v;
      uvs[0] = u2;
      uvs[1] = v2;
    }
  }

  public void ComputeWorldVertices(Bone bone, float[] worldVertices, int offset, int stride = 2)
  {
    float[] offset1 = this.offset;
    float worldX = bone.worldX;
    float worldY = bone.worldY;
    float a = bone.a;
    float b = bone.b;
    float c = bone.c;
    float d = bone.d;
    float num1 = offset1[6];
    float num2 = offset1[7];
    worldVertices[offset] = (float) ((double) num1 * (double) a + (double) num2 * (double) b) + worldX;
    worldVertices[offset + 1] = (float) ((double) num1 * (double) c + (double) num2 * (double) d) + worldY;
    offset += stride;
    float num3 = offset1[0];
    float num4 = offset1[1];
    worldVertices[offset] = (float) ((double) num3 * (double) a + (double) num4 * (double) b) + worldX;
    worldVertices[offset + 1] = (float) ((double) num3 * (double) c + (double) num4 * (double) d) + worldY;
    offset += stride;
    float num5 = offset1[2];
    float num6 = offset1[3];
    worldVertices[offset] = (float) ((double) num5 * (double) a + (double) num6 * (double) b) + worldX;
    worldVertices[offset + 1] = (float) ((double) num5 * (double) c + (double) num6 * (double) d) + worldY;
    offset += stride;
    float num7 = offset1[4];
    float num8 = offset1[5];
    worldVertices[offset] = (float) ((double) num7 * (double) a + (double) num8 * (double) b) + worldX;
    worldVertices[offset + 1] = (float) ((double) num7 * (double) c + (double) num8 * (double) d) + worldY;
  }
}
