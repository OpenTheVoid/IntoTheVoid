// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.UIThreeDimensionalI3DOtherLoadInfoWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UI.ThreeDimensional;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class UIThreeDimensionalI3DOtherLoadInfoWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (I3DOtherLoadInfo);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 0, 0);
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(UIThreeDimensionalI3DOtherLoadInfoWrap._m_Equals));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(UIThreeDimensionalI3DOtherLoadInfoWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "UI.ThreeDimensional.I3DOtherLoadInfo does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Equals(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      bool stackPos = ((I3DOtherLoadInfo) objectTranslator.FastGetCSObj(L, 1)).Equals(objectTranslator.GetObject(L, 2, typeof (object)));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
