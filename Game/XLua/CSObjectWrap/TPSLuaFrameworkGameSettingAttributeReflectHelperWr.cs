// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSLuaFrameworkGameSettingAttributeReflectHelperWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Reflection;
using TPSLuaFramework.GameSettingAttribute;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSLuaFrameworkGameSettingAttributeReflectHelperWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (ReflectHelper);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSLuaFrameworkGameSettingAttributeReflectHelperWrap.__CreateInstance), 2, 0, 0);
    Utils.RegisterFunc(L, -4, "GetFields", new lua_CSFunction(TPSLuaFrameworkGameSettingAttributeReflectHelperWrap._m_GetFields_xlua_st_));
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    return XLua.LuaDLL.Lua.luaL_error(L, "TPSLuaFramework.GameSettingAttribute.ReflectHelper does not have a constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetFields_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FieldInfo[] fields = ReflectHelper.GetFields(objectTranslator.GetObject(L, 1, typeof (object)));
      objectTranslator.Push(L, (object) fields);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }
}
