// Decompiled with JetBrains decompiler
// Type: Spine.IInterpolation
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Spine;

public abstract class IInterpolation
{
  public static IInterpolation Pow2 = (IInterpolation) new Pow(2f);
  public static IInterpolation Pow2Out = (IInterpolation) new PowOut(2f);

  protected abstract float Apply(float a);

  public float Apply(float start, float end, float a) => start + (end - start) * this.Apply(a);
}
