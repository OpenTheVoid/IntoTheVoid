// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.DGTweeningAxisConstraintWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using DG.Tweening;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class DGTweeningAxisConstraintWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    XLua.Utils.BeginObjectRegister(typeof (AxisConstraint), L, translator, 0, 0, 0, 0);
    XLua.Utils.EndObjectRegister(typeof (AxisConstraint), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    XLua.Utils.BeginClassRegister(typeof (AxisConstraint), L, (lua_CSFunction) null, 6, 0, 0);
    XLua.Utils.RegisterObject(L, translator, -4, "None", (object) AxisConstraint.None);
    XLua.Utils.RegisterObject(L, translator, -4, "X", (object) AxisConstraint.X);
    XLua.Utils.RegisterObject(L, translator, -4, "Y", (object) AxisConstraint.Y);
    XLua.Utils.RegisterObject(L, translator, -4, "Z", (object) AxisConstraint.Z);
    XLua.Utils.RegisterObject(L, translator, -4, "W", (object) AxisConstraint.W);
    XLua.Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(DGTweeningAxisConstraintWrap.__CastFrom));
    XLua.Utils.EndClassRegister(typeof (AxisConstraint), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushDGTweeningAxisConstraint(L, (AxisConstraint) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "None"))
        {
          objectTranslator.PushDGTweeningAxisConstraint(L, AxisConstraint.None);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "X"))
        {
          objectTranslator.PushDGTweeningAxisConstraint(L, AxisConstraint.X);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Y"))
        {
          objectTranslator.PushDGTweeningAxisConstraint(L, AxisConstraint.Y);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Z"))
        {
          objectTranslator.PushDGTweeningAxisConstraint(L, AxisConstraint.Z);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "W"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for DG.Tweening.AxisConstraint!");
        objectTranslator.PushDGTweeningAxisConstraint(L, AxisConstraint.W);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for DG.Tweening.AxisConstraint! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
