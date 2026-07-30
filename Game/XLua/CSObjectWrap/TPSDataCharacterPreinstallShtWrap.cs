// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataCharacterPreinstallShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataCharacterPreinstallShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (CharacterPreinstallSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 1, 17, 0);
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataCharacterPreinstallShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataCharacterPreinstallShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "Name", new lua_CSFunction(TPSDataCharacterPreinstallShtWrap._g_get_Name));
    Utils.RegisterFunc(L, -2, "ItemID", new lua_CSFunction(TPSDataCharacterPreinstallShtWrap._g_get_ItemID));
    Utils.RegisterFunc(L, -2, "FrameLevel", new lua_CSFunction(TPSDataCharacterPreinstallShtWrap._g_get_FrameLevel));
    Utils.RegisterFunc(L, -2, "FrameModList", new lua_CSFunction(TPSDataCharacterPreinstallShtWrap._g_get_FrameModList));
    Utils.RegisterFunc(L, -2, "FrameModLevelList", new lua_CSFunction(TPSDataCharacterPreinstallShtWrap._g_get_FrameModLevelList));
    Utils.RegisterFunc(L, -2, "FrameExtraElectricity", new lua_CSFunction(TPSDataCharacterPreinstallShtWrap._g_get_FrameExtraElectricity));
    Utils.RegisterFunc(L, -2, "WeaponItemID", new lua_CSFunction(TPSDataCharacterPreinstallShtWrap._g_get_WeaponItemID));
    Utils.RegisterFunc(L, -2, "WeaponLevel", new lua_CSFunction(TPSDataCharacterPreinstallShtWrap._g_get_WeaponLevel));
    Utils.RegisterFunc(L, -2, "WeaponModList", new lua_CSFunction(TPSDataCharacterPreinstallShtWrap._g_get_WeaponModList));
    Utils.RegisterFunc(L, -2, "WeaponModLevelList", new lua_CSFunction(TPSDataCharacterPreinstallShtWrap._g_get_WeaponModLevelList));
    Utils.RegisterFunc(L, -2, "SuitItemID", new lua_CSFunction(TPSDataCharacterPreinstallShtWrap._g_get_SuitItemID));
    Utils.RegisterFunc(L, -2, "SkinItemID", new lua_CSFunction(TPSDataCharacterPreinstallShtWrap._g_get_SkinItemID));
    Utils.RegisterFunc(L, -2, "OtherMod", new lua_CSFunction(TPSDataCharacterPreinstallShtWrap._g_get_OtherMod));
    Utils.RegisterFunc(L, -2, "ShowModel", new lua_CSFunction(TPSDataCharacterPreinstallShtWrap._g_get_ShowModel));
    Utils.RegisterFunc(L, -2, "RogueItemPool", new lua_CSFunction(TPSDataCharacterPreinstallShtWrap._g_get_RogueItemPool));
    Utils.RegisterFunc(L, -2, "RogueWeaponItemPool", new lua_CSFunction(TPSDataCharacterPreinstallShtWrap._g_get_RogueWeaponItemPool));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataCharacterPreinstallShtWrap.__CreateInstance), 1, 0, 0);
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
        CharacterPreinstallSht o = new CharacterPreinstallSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.CharacterPreinstallSht constructor!");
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
      CharacterPreinstallSht csObj = (CharacterPreinstallSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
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
      CharacterPreinstallSht csObj = (CharacterPreinstallSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Name);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ItemID(IntPtr L)
  {
    try
    {
      CharacterPreinstallSht csObj = (CharacterPreinstallSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FrameLevel(IntPtr L)
  {
    try
    {
      CharacterPreinstallSht csObj = (CharacterPreinstallSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.FrameLevel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FrameModList(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterPreinstallSht csObj = (CharacterPreinstallSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.FrameModList);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FrameModLevelList(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterPreinstallSht csObj = (CharacterPreinstallSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.FrameModLevelList);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FrameExtraElectricity(IntPtr L)
  {
    try
    {
      CharacterPreinstallSht csObj = (CharacterPreinstallSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.FrameExtraElectricity);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponItemID(IntPtr L)
  {
    try
    {
      CharacterPreinstallSht csObj = (CharacterPreinstallSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.WeaponItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponLevel(IntPtr L)
  {
    try
    {
      CharacterPreinstallSht csObj = (CharacterPreinstallSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.WeaponLevel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponModList(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterPreinstallSht csObj = (CharacterPreinstallSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.WeaponModList);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_WeaponModLevelList(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterPreinstallSht csObj = (CharacterPreinstallSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.WeaponModLevelList);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SuitItemID(IntPtr L)
  {
    try
    {
      CharacterPreinstallSht csObj = (CharacterPreinstallSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SuitItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkinItemID(IntPtr L)
  {
    try
    {
      CharacterPreinstallSht csObj = (CharacterPreinstallSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SkinItemID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_OtherMod(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharacterPreinstallSht csObj = (CharacterPreinstallSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.OtherMod);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowModel(IntPtr L)
  {
    try
    {
      CharacterPreinstallSht csObj = (CharacterPreinstallSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ShowModel);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RogueItemPool(IntPtr L)
  {
    try
    {
      CharacterPreinstallSht csObj = (CharacterPreinstallSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.RogueItemPool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_RogueWeaponItemPool(IntPtr L)
  {
    try
    {
      CharacterPreinstallSht csObj = (CharacterPreinstallSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.RogueWeaponItemPool);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
