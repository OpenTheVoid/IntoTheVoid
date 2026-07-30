// Decompiled with JetBrains decompiler
// Type: TPS.Framework.XLua.Loaders.LoaderBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using XLua;

#nullable disable
namespace TPS.Framework.XLua.Loaders;

public abstract class LoaderBase
{
  protected abstract byte[] Load(ref string path);

  public static implicit operator LuaEnv.CustomLoader(LoaderBase loader)
  {
    return new LuaEnv.CustomLoader(loader.Load);
  }
}
