// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataAttachPointShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataAttachPointShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (AttachPointSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 24, 0);
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataAttachPointShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataAttachPointShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "Name", new lua_CSFunction(TPSDataAttachPointShtWrap._g_get_Name));
    Utils.RegisterFunc(L, -2, "AttachPointName", new lua_CSFunction(TPSDataAttachPointShtWrap._g_get_AttachPointName));
    Utils.RegisterFunc(L, -2, "HPRatio", new lua_CSFunction(TPSDataAttachPointShtWrap._g_get_HPRatio));
    Utils.RegisterFunc(L, -2, "AttachPointType", new lua_CSFunction(TPSDataAttachPointShtWrap._g_get_AttachPointType));
    Utils.RegisterFunc(L, -2, "ShowUIBlood", new lua_CSFunction(TPSDataAttachPointShtWrap._g_get_ShowUIBlood));
    Utils.RegisterFunc(L, -2, "SkillPs", new lua_CSFunction(TPSDataAttachPointShtWrap._g_get_SkillPs));
    Utils.RegisterFunc(L, -2, "APResistFix", new lua_CSFunction(TPSDataAttachPointShtWrap._g_get_APResistFix));
    Utils.RegisterFunc(L, -2, "AttachFix", new lua_CSFunction(TPSDataAttachPointShtWrap._g_get_AttachFix));
    Utils.RegisterFunc(L, -2, "HpUIHigh", new lua_CSFunction(TPSDataAttachPointShtWrap._g_get_HpUIHigh));
    Utils.RegisterFunc(L, -2, "OverDMg", new lua_CSFunction(TPSDataAttachPointShtWrap._g_get_OverDMg));
    Utils.RegisterFunc(L, -2, "PointFocusScale", new lua_CSFunction(TPSDataAttachPointShtWrap._g_get_PointFocusScale));
    Utils.RegisterFunc(L, -2, "MaterialType", new lua_CSFunction(TPSDataAttachPointShtWrap._g_get_MaterialType));
    Utils.RegisterFunc(L, -2, "MaterialTypeShow", new lua_CSFunction(TPSDataAttachPointShtWrap._g_get_MaterialTypeShow));
    Utils.RegisterFunc(L, -2, "GenSoundBool", new lua_CSFunction(TPSDataAttachPointShtWrap._g_get_GenSoundBool));
    Utils.RegisterFunc(L, -2, "GlossBool", new lua_CSFunction(TPSDataAttachPointShtWrap._g_get_GlossBool));
    Utils.RegisterFunc(L, -2, "GlossPrefabName", new lua_CSFunction(TPSDataAttachPointShtWrap._g_get_GlossPrefabName));
    Utils.RegisterFunc(L, -2, "AOEDistancePriority", new lua_CSFunction(TPSDataAttachPointShtWrap._g_get_AOEDistancePriority));
    Utils.RegisterFunc(L, -2, "AOEDmgPriority", new lua_CSFunction(TPSDataAttachPointShtWrap._g_get_AOEDmgPriority));
    Utils.RegisterFunc(L, -2, "DmgShowBool", new lua_CSFunction(TPSDataAttachPointShtWrap._g_get_DmgShowBool));
    Utils.RegisterFunc(L, -2, "FalterFloat", new lua_CSFunction(TPSDataAttachPointShtWrap._g_get_FalterFloat));
    Utils.RegisterFunc(L, -2, "ElementExtraRate", new lua_CSFunction(TPSDataAttachPointShtWrap._g_get_ElementExtraRate));
    Utils.RegisterFunc(L, -2, "DropItem", new lua_CSFunction(TPSDataAttachPointShtWrap._g_get_DropItem));
    Utils.RegisterFunc(L, -2, "DropRate", new lua_CSFunction(TPSDataAttachPointShtWrap._g_get_DropRate));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataAttachPointShtWrap.__CreateInstance), 1, 0, 0);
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
        AttachPointSht o = new AttachPointSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.AttachPointSht constructor!");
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
      AttachPointSht csObj = (AttachPointSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      AttachPointSht csObj = (AttachPointSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Name);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AttachPointName(IntPtr L)
  {
    try
    {
      AttachPointSht csObj = (AttachPointSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.AttachPointName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HPRatio(IntPtr L)
  {
    try
    {
      AttachPointSht csObj = (AttachPointSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.HPRatio);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AttachPointType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AttachPointSht csObj = (AttachPointSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataAttachPointType(L, csObj.AttachPointType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowUIBlood(IntPtr L)
  {
    try
    {
      AttachPointSht csObj = (AttachPointSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.ShowUIBlood);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillPs(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AttachPointSht csObj = (AttachPointSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.SkillPs);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_APResistFix(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AttachPointSht csObj = (AttachPointSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.APResistFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AttachFix(IntPtr L)
  {
    try
    {
      AttachPointSht csObj = (AttachPointSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.AttachFix);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_HpUIHigh(IntPtr L)
  {
    try
    {
      AttachPointSht csObj = (AttachPointSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.HpUIHigh);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OverDMg(IntPtr L)
  {
    try
    {
      AttachPointSht csObj = (AttachPointSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.OverDMg);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_PointFocusScale(IntPtr L)
  {
    try
    {
      AttachPointSht csObj = (AttachPointSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.PointFocusScale);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MaterialType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AttachPointSht csObj = (AttachPointSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataMaterialType(L, csObj.MaterialType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MaterialTypeShow(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AttachPointSht csObj = (AttachPointSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataMaterialType(L, csObj.MaterialTypeShow);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GenSoundBool(IntPtr L)
  {
    try
    {
      AttachPointSht csObj = (AttachPointSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.GenSoundBool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GlossBool(IntPtr L)
  {
    try
    {
      AttachPointSht csObj = (AttachPointSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.GlossBool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_GlossPrefabName(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AttachPointSht csObj = (AttachPointSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.GlossPrefabName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AOEDistancePriority(IntPtr L)
  {
    try
    {
      AttachPointSht csObj = (AttachPointSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.AOEDistancePriority);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AOEDmgPriority(IntPtr L)
  {
    try
    {
      AttachPointSht csObj = (AttachPointSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.AOEDmgPriority);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DmgShowBool(IntPtr L)
  {
    try
    {
      AttachPointSht csObj = (AttachPointSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.DmgShowBool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FalterFloat(IntPtr L)
  {
    try
    {
      AttachPointSht csObj = (AttachPointSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.FalterFloat);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ElementExtraRate(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      AttachPointSht csObj = (AttachPointSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ElementExtraRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DropItem(IntPtr L)
  {
    try
    {
      AttachPointSht csObj = (AttachPointSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.DropItem);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DropRate(IntPtr L)
  {
    try
    {
      AttachPointSht csObj = (AttachPointSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushnumber(L, (double) csObj.DropRate);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
