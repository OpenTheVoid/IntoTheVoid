// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataAchievementShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataAchievementShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (AchievementSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 3, 22, 0);
    Utils.RegisterFunc(L, -3, "GetShowNameLg", new lua_CSFunction(TPSDataAchievementShtWrap._m_GetShowNameLg));
    Utils.RegisterFunc(L, -3, "GetDescribeLg", new lua_CSFunction(TPSDataAchievementShtWrap._m_GetDescribeLg));
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataAchievementShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataAchievementShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "Name", new lua_CSFunction(TPSDataAchievementShtWrap._g_get_Name));
    Utils.RegisterFunc(L, -2, "AchieveCategory", new lua_CSFunction(TPSDataAchievementShtWrap._g_get_AchieveCategory));
    Utils.RegisterFunc(L, -2, "CategoryType", new lua_CSFunction(TPSDataAchievementShtWrap._g_get_CategoryType));
    Utils.RegisterFunc(L, -2, "Default", new lua_CSFunction(TPSDataAchievementShtWrap._g_get_Default));
    Utils.RegisterFunc(L, -2, "UnlockMR", new lua_CSFunction(TPSDataAchievementShtWrap._g_get_UnlockMR));
    Utils.RegisterFunc(L, -2, "LinkQuestID", new lua_CSFunction(TPSDataAchievementShtWrap._g_get_LinkQuestID));
    Utils.RegisterFunc(L, -2, "LinkQuestPoolID", new lua_CSFunction(TPSDataAchievementShtWrap._g_get_LinkQuestPoolID));
    Utils.RegisterFunc(L, -2, "ProgressType", new lua_CSFunction(TPSDataAchievementShtWrap._g_get_ProgressType));
    Utils.RegisterFunc(L, -2, "LinkTag", new lua_CSFunction(TPSDataAchievementShtWrap._g_get_LinkTag));
    Utils.RegisterFunc(L, -2, "Val1", new lua_CSFunction(TPSDataAchievementShtWrap._g_get_Val1));
    Utils.RegisterFunc(L, -2, "Val2", new lua_CSFunction(TPSDataAchievementShtWrap._g_get_Val2));
    Utils.RegisterFunc(L, -2, "Val3", new lua_CSFunction(TPSDataAchievementShtWrap._g_get_Val3));
    Utils.RegisterFunc(L, -2, "IsHidden", new lua_CSFunction(TPSDataAchievementShtWrap._g_get_IsHidden));
    Utils.RegisterFunc(L, -2, "MainAchieveID", new lua_CSFunction(TPSDataAchievementShtWrap._g_get_MainAchieveID));
    Utils.RegisterFunc(L, -2, "IsProgressShow", new lua_CSFunction(TPSDataAchievementShtWrap._g_get_IsProgressShow));
    Utils.RegisterFunc(L, -2, "Count", new lua_CSFunction(TPSDataAchievementShtWrap._g_get_Count));
    Utils.RegisterFunc(L, -2, "Reward", new lua_CSFunction(TPSDataAchievementShtWrap._g_get_Reward));
    Utils.RegisterFunc(L, -2, "RewardNum", new lua_CSFunction(TPSDataAchievementShtWrap._g_get_RewardNum));
    Utils.RegisterFunc(L, -2, "Icon", new lua_CSFunction(TPSDataAchievementShtWrap._g_get_Icon));
    Utils.RegisterFunc(L, -2, "ShowName", new lua_CSFunction(TPSDataAchievementShtWrap._g_get_ShowName));
    Utils.RegisterFunc(L, -2, "Describe", new lua_CSFunction(TPSDataAchievementShtWrap._g_get_Describe));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataAchievementShtWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        AchievementSht o = new AchievementSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.AchievementSht constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetShowNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string showNameLg = ((AchievementSht) objectTranslator.FastGetCSObj(L, 1)).GetShowNameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, showNameLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetDescribeLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string describeLg = ((AchievementSht) objectTranslator.FastGetCSObj(L, 1)).GetDescribeLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, describeLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_OnAfterSerialized(IntPtr L)
  {
    try
    {
      ((EERowData) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).OnAfterSerialized();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ID(IntPtr L)
  {
    try
    {
      AchievementSht csObj = (AchievementSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Name(IntPtr L)
  {
    try
    {
      AchievementSht csObj = (AchievementSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Name);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AchieveCategory(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AchievementSht csObj = (AchievementSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataAchieveCategory(L, csObj.AchieveCategory);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CategoryType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AchievementSht csObj = (AchievementSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataAchieveCompleteType(L, csObj.CategoryType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Default(IntPtr L)
  {
    try
    {
      AchievementSht csObj = (AchievementSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Default);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_UnlockMR(IntPtr L)
  {
    try
    {
      AchievementSht csObj = (AchievementSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.UnlockMR);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkQuestID(IntPtr L)
  {
    try
    {
      AchievementSht csObj = (AchievementSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LinkQuestID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkQuestPoolID(IntPtr L)
  {
    try
    {
      AchievementSht csObj = (AchievementSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LinkQuestPoolID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ProgressType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AchievementSht csObj = (AchievementSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataProgressType(L, csObj.ProgressType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkTag(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AchievementSht csObj = (AchievementSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataActionTag(L, csObj.LinkTag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Val1(IntPtr L)
  {
    try
    {
      AchievementSht csObj = (AchievementSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Val1);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Val2(IntPtr L)
  {
    try
    {
      AchievementSht csObj = (AchievementSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Val2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Val3(IntPtr L)
  {
    try
    {
      AchievementSht csObj = (AchievementSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Val3);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsHidden(IntPtr L)
  {
    try
    {
      AchievementSht csObj = (AchievementSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.IsHidden);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MainAchieveID(IntPtr L)
  {
    try
    {
      AchievementSht csObj = (AchievementSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MainAchieveID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_IsProgressShow(IntPtr L)
  {
    try
    {
      AchievementSht csObj = (AchievementSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.IsProgressShow);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Count(IntPtr L)
  {
    try
    {
      AchievementSht csObj = (AchievementSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Count);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Reward(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AchievementSht csObj = (AchievementSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Reward);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RewardNum(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AchievementSht csObj = (AchievementSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RewardNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Icon(IntPtr L)
  {
    try
    {
      AchievementSht csObj = (AchievementSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Icon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowName(IntPtr L)
  {
    try
    {
      AchievementSht csObj = (AchievementSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.ShowName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Describe(IntPtr L)
  {
    try
    {
      AchievementSht csObj = (AchievementSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Describe);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
