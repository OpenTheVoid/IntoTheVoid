// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.TPSDataCharCardShtWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using EasyExcel;
using System;
using TPSData;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class TPSDataCharCardShtWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (CharCardSht);
    Utils.BeginObjectRegister(type, L, translator, 0, 4, 26, 0);
    Utils.RegisterFunc(L, -3, "GetShowNameLg", new lua_CSFunction(TPSDataCharCardShtWrap._m_GetShowNameLg));
    Utils.RegisterFunc(L, -3, "GetSubNameLg", new lua_CSFunction(TPSDataCharCardShtWrap._m_GetSubNameLg));
    Utils.RegisterFunc(L, -3, "OnAfterSerialized", new lua_CSFunction(TPSDataCharCardShtWrap._m_OnAfterSerialized));
    Utils.RegisterFunc(L, -3, "GetCardShowBuff", new lua_CSFunction(TPSDataCharCardShtWrap._m_GetCardShowBuff));
    Utils.RegisterFunc(L, -2, "ID", new lua_CSFunction(TPSDataCharCardShtWrap._g_get_ID));
    Utils.RegisterFunc(L, -2, "NAME", new lua_CSFunction(TPSDataCharCardShtWrap._g_get_NAME));
    Utils.RegisterFunc(L, -2, "CardType", new lua_CSFunction(TPSDataCharCardShtWrap._g_get_CardType));
    Utils.RegisterFunc(L, -2, "CardSlot", new lua_CSFunction(TPSDataCharCardShtWrap._g_get_CardSlot));
    Utils.RegisterFunc(L, -2, "Cardgroup", new lua_CSFunction(TPSDataCharCardShtWrap._g_get_Cardgroup));
    Utils.RegisterFunc(L, -2, "Character", new lua_CSFunction(TPSDataCharCardShtWrap._g_get_Character));
    Utils.RegisterFunc(L, -2, "Condition", new lua_CSFunction(TPSDataCharCardShtWrap._g_get_Condition));
    Utils.RegisterFunc(L, -2, "SkillID", new lua_CSFunction(TPSDataCharCardShtWrap._g_get_SkillID));
    Utils.RegisterFunc(L, -2, "MaxNumber", new lua_CSFunction(TPSDataCharCardShtWrap._g_get_MaxNumber));
    Utils.RegisterFunc(L, -2, "Flag", new lua_CSFunction(TPSDataCharCardShtWrap._g_get_Flag));
    Utils.RegisterFunc(L, -2, "Target", new lua_CSFunction(TPSDataCharCardShtWrap._g_get_Target));
    Utils.RegisterFunc(L, -2, "Duration", new lua_CSFunction(TPSDataCharCardShtWrap._g_get_Duration));
    Utils.RegisterFunc(L, -2, "CardBuff", new lua_CSFunction(TPSDataCharCardShtWrap._g_get_CardBuff));
    Utils.RegisterFunc(L, -2, "Weight", new lua_CSFunction(TPSDataCharCardShtWrap._g_get_Weight));
    Utils.RegisterFunc(L, -2, "Max", new lua_CSFunction(TPSDataCharCardShtWrap._g_get_Max));
    Utils.RegisterFunc(L, -2, "Min", new lua_CSFunction(TPSDataCharCardShtWrap._g_get_Min));
    Utils.RegisterFunc(L, -2, "CPriority", new lua_CSFunction(TPSDataCharCardShtWrap._g_get_CPriority));
    Utils.RegisterFunc(L, -2, "TPriority", new lua_CSFunction(TPSDataCharCardShtWrap._g_get_TPriority));
    Utils.RegisterFunc(L, -2, "ShowName", new lua_CSFunction(TPSDataCharCardShtWrap._g_get_ShowName));
    Utils.RegisterFunc(L, -2, "Level1Describe", new lua_CSFunction(TPSDataCharCardShtWrap._g_get_Level1Describe));
    Utils.RegisterFunc(L, -2, "SubName", new lua_CSFunction(TPSDataCharCardShtWrap._g_get_SubName));
    Utils.RegisterFunc(L, -2, "Level1SubText", new lua_CSFunction(TPSDataCharCardShtWrap._g_get_Level1SubText));
    Utils.RegisterFunc(L, -2, "DesShowValue", new lua_CSFunction(TPSDataCharCardShtWrap._g_get_DesShowValue));
    Utils.RegisterFunc(L, -2, "SubShowValue", new lua_CSFunction(TPSDataCharCardShtWrap._g_get_SubShowValue));
    Utils.RegisterFunc(L, -2, "Icon", new lua_CSFunction(TPSDataCharCardShtWrap._g_get_Icon));
    Utils.RegisterFunc(L, -2, "SubIcon", new lua_CSFunction(TPSDataCharCardShtWrap._g_get_SubIcon));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(TPSDataCharCardShtWrap.__CreateInstance), 1, 0, 0);
    Utils.EndClassRegister(type, L, translator);
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int __CreateInstance(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 1)
      {
        CharCardSht o = new CharCardSht();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to TPSData.CharCardSht constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetShowNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string showNameLg = ((CharCardSht) objectTranslator.FastGetCSObj(L, 1)).GetShowNameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, showNameLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetSubNameLg(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      string subNameLg = ((CharCardSht) objectTranslator.FastGetCSObj(L, 1)).GetSubNameLg(objectTranslator.GetParams<string>(L, 2));
      XLua.LuaDLL.Lua.lua_pushstring(L, subNameLg);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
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

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetCardShowBuff(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      BuffSht cardShowBuff = ((CharCardSht) objectTranslator.FastGetCSObj(L, 1)).GetCardShowBuff();
      objectTranslator.Push(L, (object) cardShowBuff);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ID(IntPtr L)
  {
    try
    {
      CharCardSht csObj = (CharCardSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NAME(IntPtr L)
  {
    try
    {
      CharCardSht csObj = (CharCardSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.NAME);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CardType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharCardSht csObj = (CharCardSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataCardType(L, csObj.CardType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CardSlot(IntPtr L)
  {
    try
    {
      CharCardSht csObj = (CharCardSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.CardSlot);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Cardgroup(IntPtr L)
  {
    try
    {
      CharCardSht csObj = (CharCardSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.Cardgroup);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Character(IntPtr L)
  {
    try
    {
      CharCardSht csObj = (CharCardSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Character);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Condition(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharCardSht csObj = (CharCardSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.PushTPSDataCharLvType(L, csObj.Condition);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SkillID(IntPtr L)
  {
    try
    {
      CharCardSht csObj = (CharCardSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SkillID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_MaxNumber(IntPtr L)
  {
    try
    {
      CharCardSht csObj = (CharCardSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.MaxNumber);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Flag(IntPtr L)
  {
    try
    {
      CharCardSht csObj = (CharCardSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Flag);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Target(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharCardSht csObj = (CharCardSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Target);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Duration(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharCardSht csObj = (CharCardSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Duration);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CardBuff(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharCardSht csObj = (CharCardSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.CardBuff);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Weight(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharCardSht csObj = (CharCardSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Weight);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Max(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharCardSht csObj = (CharCardSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Max);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Min(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharCardSht csObj = (CharCardSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Min);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CPriority(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharCardSht csObj = (CharCardSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.CPriority);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TPriority(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharCardSht csObj = (CharCardSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.TPriority);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ShowName(IntPtr L)
  {
    try
    {
      CharCardSht csObj = (CharCardSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.ShowName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Level1Describe(IntPtr L)
  {
    try
    {
      CharCardSht csObj = (CharCardSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Level1Describe);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SubName(IntPtr L)
  {
    try
    {
      CharCardSht csObj = (CharCardSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushstring(L, csObj.SubName);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Level1SubText(IntPtr L)
  {
    try
    {
      CharCardSht csObj = (CharCardSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Level1SubText);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_DesShowValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharCardSht csObj = (CharCardSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.DesShowValue);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SubShowValue(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CharCardSht csObj = (CharCardSht) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.SubShowValue);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Icon(IntPtr L)
  {
    try
    {
      CharCardSht csObj = (CharCardSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Icon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SubIcon(IntPtr L)
  {
    try
    {
      CharCardSht csObj = (CharCardSht) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.SubIcon);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }
}
