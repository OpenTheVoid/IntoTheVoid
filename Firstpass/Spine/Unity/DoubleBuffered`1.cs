// Decompiled with JetBrains decompiler
// Type: Spine.Unity.DoubleBuffered`1
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

#nullable disable
namespace Spine.Unity;

public class DoubleBuffered<T> where T : new()
{
  private readonly T a = new T();
  private readonly T b = new T();
  private bool usingA;

  public T GetCurrent() => !this.usingA ? this.b : this.a;

  public T GetNext()
  {
    this.usingA = !this.usingA;
    return !this.usingA ? this.b : this.a;
  }
}
