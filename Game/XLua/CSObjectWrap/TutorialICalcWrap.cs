// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TutorialICalcWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using Tutorial;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TutorialICalcWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (ICalc);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 0, 0);
    Utils.RegisterFunc(L, -3, "add", new lua_CSFunction(TutorialICalcWrap._m_add));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TutorialICalcWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "Tutorial.ICalc does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_add(IntPtr L)
  {
    try
    {
      ICalc csObj = (ICalc) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      int a = num1;
      int b = num2;
      int num3 = csObj.add(a, b);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
