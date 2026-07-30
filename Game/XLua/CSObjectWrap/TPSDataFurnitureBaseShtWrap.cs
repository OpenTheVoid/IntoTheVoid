// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataFurnitureBaseShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataFurnitureBaseShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (FurnitureBaseSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 3, 18, 0);
    Utils.RegisterFunc(L, -3, "GetShowTextALg", new lua_CSFunction(TPSDataFurnitureBaseShtWrap._m_GetShowTextALg));
    Utils.RegisterFunc(L, -3, "GetShowTextBLg", new lua_CSFunction(TPSDataFurnitureBaseShtWrap._m_GetShowTextBLg));
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataFurnitureBaseShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataFurnitureBaseShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "FurName", new lua_CSFunction(TPSDataFurnitureBaseShtWrap._g_get_FurName));
    Utils.RegisterFunc(L, -2, "FurBelong", new lua_CSFunction(TPSDataFurnitureBaseShtWrap._g_get_FurBelong));
    Utils.RegisterFunc(L, -2, "FurCategory", new lua_CSFunction(TPSDataFurnitureBaseShtWrap._g_get_FurCategory));
    Utils.RegisterFunc(L, -2, "LinkItemID", new lua_CSFunction(TPSDataFurnitureBaseShtWrap._g_get_LinkItemID));
    Utils.RegisterFunc(L, -2, "LinkResourceID", new lua_CSFunction(TPSDataFurnitureBaseShtWrap._g_get_LinkResourceID));
    Utils.RegisterFunc(L, -2, "LinkResearchID", new lua_CSFunction(TPSDataFurnitureBaseShtWrap._g_get_LinkResearchID));
    Utils.RegisterFunc(L, -2, "ShowTextA", new lua_CSFunction(TPSDataFurnitureBaseShtWrap._g_get_ShowTextA));
    Utils.RegisterFunc(L, -2, "FurSubCategory", new lua_CSFunction(TPSDataFurnitureBaseShtWrap._g_get_FurSubCategory));
    Utils.RegisterFunc(L, -2, "ShowTextB", new lua_CSFunction(TPSDataFurnitureBaseShtWrap._g_get_ShowTextB));
    Utils.RegisterFunc(L, -2, "BuildCostItemID", new lua_CSFunction(TPSDataFurnitureBaseShtWrap._g_get_BuildCostItemID));
    Utils.RegisterFunc(L, -2, "BuildCostItemNum", new lua_CSFunction(TPSDataFurnitureBaseShtWrap._g_get_BuildCostItemNum));
    Utils.RegisterFunc(L, -2, "LinkInteractorID", new lua_CSFunction(TPSDataFurnitureBaseShtWrap._g_get_LinkInteractorID));
    Utils.RegisterFunc(L, -2, "LinkProductionID", new lua_CSFunction(TPSDataFurnitureBaseShtWrap._g_get_LinkProductionID));
    Utils.RegisterFunc(L, -2, "LimitArea", new lua_CSFunction(TPSDataFurnitureBaseShtWrap._g_get_LimitArea));
    Utils.RegisterFunc(L, -2, "RealTimeChange", new lua_CSFunction(TPSDataFurnitureBaseShtWrap._g_get_RealTimeChange));
    Utils.RegisterFunc(L, -2, "RealTimeMaterial", new lua_CSFunction(TPSDataFurnitureBaseShtWrap._g_get_RealTimeMaterial));
    Utils.RegisterFunc(L, -2, "RealTimeVFX", new lua_CSFunction(TPSDataFurnitureBaseShtWrap._g_get_RealTimeVFX));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataFurnitureBaseShtWrap.__CreateInstance), 1, 0, 0);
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
        FurnitureBaseSht o = new FurnitureBaseSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.FurnitureBaseSht constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetShowTextALg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string showTextAlg = ((FurnitureBaseSht) objectTranslator.FastGetCSObj(L, 1)).GetShowTextALg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, showTextAlg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetShowTextBLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string showTextBlg = ((FurnitureBaseSht) objectTranslator.FastGetCSObj(L, 1)).GetShowTextBLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, showTextBlg);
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
      FurnitureBaseSht csObj = (FurnitureBaseSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FurName(IntPtr L)
  {
    try
    {
      FurnitureBaseSht csObj = (FurnitureBaseSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.FurName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FurBelong(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FurnitureBaseSht csObj = (FurnitureBaseSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataFurBelong(L, csObj.FurBelong);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FurCategory(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FurnitureBaseSht csObj = (FurnitureBaseSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataFurCategory(L, csObj.FurCategory);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkItemID(IntPtr L)
  {
    try
    {
      FurnitureBaseSht csObj = (FurnitureBaseSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LinkItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkResourceID(IntPtr L)
  {
    try
    {
      FurnitureBaseSht csObj = (FurnitureBaseSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LinkResourceID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkResearchID(IntPtr L)
  {
    try
    {
      FurnitureBaseSht csObj = (FurnitureBaseSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LinkResearchID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowTextA(IntPtr L)
  {
    try
    {
      FurnitureBaseSht csObj = (FurnitureBaseSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.ShowTextA);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FurSubCategory(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FurnitureBaseSht csObj = (FurnitureBaseSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataFurSubCategory(L, csObj.FurSubCategory);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowTextB(IntPtr L)
  {
    try
    {
      FurnitureBaseSht csObj = (FurnitureBaseSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.ShowTextB);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BuildCostItemID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FurnitureBaseSht csObj = (FurnitureBaseSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.BuildCostItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BuildCostItemNum(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FurnitureBaseSht csObj = (FurnitureBaseSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.BuildCostItemNum);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkInteractorID(IntPtr L)
  {
    try
    {
      FurnitureBaseSht csObj = (FurnitureBaseSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LinkInteractorID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LinkProductionID(IntPtr L)
  {
    try
    {
      FurnitureBaseSht csObj = (FurnitureBaseSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LinkProductionID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LimitArea(IntPtr L)
  {
    try
    {
      FurnitureBaseSht csObj = (FurnitureBaseSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LimitArea);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RealTimeChange(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      FurnitureBaseSht csObj = (FurnitureBaseSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.RealTimeChange);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RealTimeMaterial(IntPtr L)
  {
    try
    {
      FurnitureBaseSht csObj = (FurnitureBaseSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.RealTimeMaterial);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RealTimeVFX(IntPtr L)
  {
    try
    {
      FurnitureBaseSht csObj = (FurnitureBaseSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.RealTimeVFX);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
