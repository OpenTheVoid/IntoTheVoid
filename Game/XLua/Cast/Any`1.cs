// Decompiled with JetBrains decompiler
// Type: XLua.Cast.Any`1
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace XLua.Cast;

public class Any<T> : RawObject
{
  private T mTarget;

  public Any(T i) => this.mTarget = i;

  public object Target => (object) this.mTarget;
}
