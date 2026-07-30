// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.SingleKeywordDataWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class SingleKeywordDataWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (SingleKeywordData);
    Utils.BeginObjectRegister(type, L, translator, 0, 0, 1, 1);
    Utils.RegisterFunc(L, -2, "keywordDict", new lua_CSFunction(SingleKeywordDataWrap._g_get_keywordDict));
    Utils.RegisterFunc(L, -1, "keywordDict", new lua_CSFunction(SingleKeywordDataWrap._s_set_keywordDict));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(SingleKeywordDataWrap.__CreateInstance), 3, 0, 0);
    Utils.RegisterFunc(L, -4, "UIType2SkillIndex", new lua_CSFunction(SingleKeywordDataWrap._m_UIType2SkillIndex_xlua_st_));
    Utils.RegisterFunc(L, -4, "SkillIndex2UIType", new lua_CSFunction(SingleKeywordDataWrap._m_SkillIndex2UIType_xlua_st_));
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
        SingleKeywordData o = new SingleKeywordData();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to SingleKeywordData constructor!");
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_UIType2SkillIndex_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      KeywordBtnType val;
      objectTranslator.Get(L, 1, out val);
      SkillIndex o = SingleKeywordData.UIType2SkillIndex(val);
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_SkillIndex2UIType_xlua_st_(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SkillIndex v;
      objectTranslator.Get<SkillIndex>(L, 1, out v);
      KeywordBtnType val = SingleKeywordData.SkillIndex2UIType(v);
      objectTranslator.PushKeywordBtnType(L, val);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_keywordDict(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SingleKeywordData csObj = (SingleKeywordData) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.keywordDict);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [XLua.MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_keywordDict(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((SingleKeywordData) objectTranslator.FastGetCSObj(L, 1)).keywordDict = (Dictionary<KeywordBtnType, SingleKeywordData.KeywordSetData>) objectTranslator.GetObject(L, 2, typeof (Dictionary<KeywordBtnType, SingleKeywordData.KeywordSetData>));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
