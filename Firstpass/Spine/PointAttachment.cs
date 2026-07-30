// Decompiled with JetBrains decompiler
// Type: Spine.PointAttachment
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Spine;

public class PointAttachment(string name) : Attachment(name)
{
  internal float x;
  internal float y;
  internal float rotation;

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

  public void ComputeWorldPosition(Bone bone, out float ox, out float oy)
  {
    bone.LocalToWorld(this.x, this.y, out ox, out oy);
  }

  public float ComputeWorldRotation(Bone bone)
  {
    double num1 = (double) MathUtils.CosDeg(this.rotation);
    float num2 = MathUtils.SinDeg(this.rotation);
    float x = (float) (num1 * (double) bone.a + (double) num2 * (double) bone.b);
    return MathUtils.Atan2((float) (num1 * (double) bone.c + (double) num2 * (double) bone.d), x) * 57.2957764f;
  }
}
