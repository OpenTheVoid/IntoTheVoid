// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataSceneCategoryWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataSceneCategoryWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Utils.BeginObjectRegister(typeof (SceneCategory), L, translator, 0, 0, 0, 0);
    Utils.EndObjectRegister(typeof (SceneCategory), L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(typeof (SceneCategory), L, (lua_CSFunction) null, 7, 0, 0);
    Utils.RegisterObject(L, translator, -4, "Null", (object) SceneCategory.Null);
    Utils.RegisterObject(L, translator, -4, "General", (object) SceneCategory.General);
    Utils.RegisterObject(L, translator, -4, "Quest", (object) SceneCategory.Quest);
    Utils.RegisterObject(L, translator, -4, "Battle", (object) SceneCategory.Battle);
    Utils.RegisterObject(L, translator, -4, "Function", (object) SceneCategory.Function);
    Utils.RegisterObject(L, translator, -4, "MaxCount", (object) SceneCategory.MaxCount);
    Utils.RegisterFunc(L, -4, "__CastFrom", new lua_CSFunction(TPSDataSceneCategoryWrap.__CastFrom));
    Utils.EndClassRegister(typeof (SceneCategory), L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CastFrom(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    LuaTypes luaTypes = XLua.LuaDLL.Lua.lua_type(L, 1);
    switch (luaTypes)
    {
      case LuaTypes.LUA_TNUMBER:
        objectTranslator.PushTPSDataSceneCategory(L, (SceneCategory) XLua.LuaDLL.Lua.xlua_tointeger(L, 1));
        break;
      case LuaTypes.LUA_TSTRING:
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Null"))
        {
          objectTranslator.PushTPSDataSceneCategory(L, SceneCategory.Null);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "General"))
        {
          objectTranslator.PushTPSDataSceneCategory(L, SceneCategory.General);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Quest"))
        {
          objectTranslator.PushTPSDataSceneCategory(L, SceneCategory.Quest);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Battle"))
        {
          objectTranslator.PushTPSDataSceneCategory(L, SceneCategory.Battle);
          break;
        }
        if (XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "Function"))
        {
          objectTranslator.PushTPSDataSceneCategory(L, SceneCategory.Function);
          break;
        }
        if (!XLua.LuaDLL.Lua.xlua_is_eq_str(L, 1, "MaxCount"))
          return XLua.LuaDLL.Lua.luaL_error(L, "invalid string for TPSData.SceneCategory!");
        objectTranslator.PushTPSDataSceneCategory(L, SceneCategory.MaxCount);
        break;
      default:
        return XLua.LuaDLL.Lua.luaL_error(L, "invalid lua type for TPSData.SceneCategory! Expect number or string, got + " + luaTypes.ToString());
    }
    return 1;
  }
}
