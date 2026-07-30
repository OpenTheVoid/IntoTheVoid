// Decompiled with JetBrains decompiler
// Type: TPS.Framework.XLua.Loaders.PathLoaderBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;

#nullable disable
namespace TPS.Framework.XLua.Loaders;

public abstract class PathLoaderBase : LoaderBase, IDisposable
{
  protected string suffix = ".lua.txt";

  public PathLoaderBase(string suffix) => this.suffix = suffix;

  protected virtual string GetFullname(string className)
  {
    return $"{className.Replace(".", "/")}{this.suffix}";
  }

  protected virtual void Dispose(bool disposing)
  {
  }

  ~PathLoaderBase() => this.Dispose(false);

  public void Dispose()
  {
    this.Dispose(true);
    GC.SuppressFinalize((object) this);
  }
}
