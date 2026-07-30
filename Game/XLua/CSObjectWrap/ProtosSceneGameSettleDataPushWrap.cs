// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosSceneGameSettleDataPushWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosSceneGameSettleDataPushWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (SceneGameSettleDataPush);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 22, 10);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "LevelClear", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._g_get_LevelClear));
    Utils.RegisterFunc(L, -2, "ChestlingCount", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._g_get_ChestlingCount));
    Utils.RegisterFunc(L, -2, "NodeInfos", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._g_get_NodeInfos));
    Utils.RegisterFunc(L, -2, "BattleUpdateInfo", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._g_get_BattleUpdateInfo));
    Utils.RegisterFunc(L, -2, "QuestUpdateInfo", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._g_get_QuestUpdateInfo));
    Utils.RegisterFunc(L, -2, "SettleUpdateInfo", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._g_get_SettleUpdateInfo));
    Utils.RegisterFunc(L, -2, "ChestlingUpdateInfo", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._g_get_ChestlingUpdateInfo));
    Utils.RegisterFunc(L, -2, "QuestData", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._g_get_QuestData));
    Utils.RegisterFunc(L, -2, "CharacterExpInfos", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._g_get_CharacterExpInfos));
    Utils.RegisterFunc(L, -2, "AccompanyExpInfos", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._g_get_AccompanyExpInfos));
    Utils.RegisterFunc(L, -2, "FinishedQuestIDs", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._g_get_FinishedQuestIDs));
    Utils.RegisterFunc(L, -2, "FeatureStatuses", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._g_get_FeatureStatuses));
    Utils.RegisterFunc(L, -2, "NextStoryLevelID", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._g_get_NextStoryLevelID));
    Utils.RegisterFunc(L, -2, "FinishedQuestPackIDs", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._g_get_FinishedQuestPackIDs));
    Utils.RegisterFunc(L, -2, "TrackQuestData", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._g_get_TrackQuestData));
    Utils.RegisterFunc(L, -2, "LevelID", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._g_get_LevelID));
    Utils.RegisterFunc(L, -2, "StatData", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._g_get_StatData));
    Utils.RegisterFunc(L, -2, "QuestReward", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._g_get_QuestReward));
    Utils.RegisterFunc(L, -2, "LevelSettle", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._g_get_LevelSettle));
    Utils.RegisterFunc(L, -2, "ClearTime", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._g_get_ClearTime));
    Utils.RegisterFunc(L, -2, "NextRound", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._g_get_NextRound));
    Utils.RegisterFunc(L, -2, "TmpBoost", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._g_get_TmpBoost));
    Utils.RegisterFunc(L, -1, "LevelClear", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._s_set_LevelClear));
    Utils.RegisterFunc(L, -1, "ChestlingCount", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._s_set_ChestlingCount));
    Utils.RegisterFunc(L, -1, "BattleUpdateInfo", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._s_set_BattleUpdateInfo));
    Utils.RegisterFunc(L, -1, "QuestUpdateInfo", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._s_set_QuestUpdateInfo));
    Utils.RegisterFunc(L, -1, "SettleUpdateInfo", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._s_set_SettleUpdateInfo));
    Utils.RegisterFunc(L, -1, "ChestlingUpdateInfo", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._s_set_ChestlingUpdateInfo));
    Utils.RegisterFunc(L, -1, "LevelID", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._s_set_LevelID));
    Utils.RegisterFunc(L, -1, "LevelSettle", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._s_set_LevelSettle));
    Utils.RegisterFunc(L, -1, "ClearTime", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._s_set_ClearTime));
    Utils.RegisterFunc(L, -1, "NextRound", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._s_set_NextRound));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosSceneGameSettleDataPushWrap.__CreateInstance), 23, 2, 0);
    Utils.RegisterObject(L, translator, -4, "LevelClearFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "ChestlingCountFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "NodeInfosFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "BattleUpdateInfoFieldNumber", (object) 5);
    Utils.RegisterObject(L, translator, -4, "QuestUpdateInfoFieldNumber", (object) 6);
    Utils.RegisterObject(L, translator, -4, "SettleUpdateInfoFieldNumber", (object) 7);
    Utils.RegisterObject(L, translator, -4, "ChestlingUpdateInfoFieldNumber", (object) 8);
    Utils.RegisterObject(L, translator, -4, "QuestDataFieldNumber", (object) 9);
    Utils.RegisterObject(L, translator, -4, "CharacterExpInfosFieldNumber", (object) 10);
    Utils.RegisterObject(L, translator, -4, "AccompanyExpInfosFieldNumber", (object) 11);
    Utils.RegisterObject(L, translator, -4, "FinishedQuestIDsFieldNumber", (object) 12);
    Utils.RegisterObject(L, translator, -4, "FeatureStatusesFieldNumber", (object) 13);
    Utils.RegisterObject(L, translator, -4, "NextStoryLevelIDFieldNumber", (object) 14);
    Utils.RegisterObject(L, translator, -4, "FinishedQuestPackIDsFieldNumber", (object) 15);
    Utils.RegisterObject(L, translator, -4, "TrackQuestDataFieldNumber", (object) 16 /*0x10*/);
    Utils.RegisterObject(L, translator, -4, "LevelIDFieldNumber", (object) 17);
    Utils.RegisterObject(L, translator, -4, "StatDataFieldNumber", (object) 18);
    Utils.RegisterObject(L, translator, -4, "QuestRewardFieldNumber", (object) 19);
    Utils.RegisterObject(L, translator, -4, "LevelSettleFieldNumber", (object) 20);
    Utils.RegisterObject(L, translator, -4, "ClearTimeFieldNumber", (object) 21);
    Utils.RegisterObject(L, translator, -4, "NextRoundFieldNumber", (object) 22);
    Utils.RegisterObject(L, translator, -4, "TmpBoostFieldNumber", (object) 23);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosSceneGameSettleDataPushWrap._g_get_Descriptor));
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
        SceneGameSettleDataPush o = new SceneGameSettleDataPush();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<SceneGameSettleDataPush>(L, 2))
        {
          SceneGameSettleDataPush o = new SceneGameSettleDataPush((SceneGameSettleDataPush) objectTranslator.GetObject(L, 2, typeof (SceneGameSettleDataPush)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.SceneGameSettleDataPush constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SceneGameSettleDataPush o = ((SceneGameSettleDataPush) objectTranslator.FastGetCSObj(L, 1)).Clone();
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Equals(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SceneGameSettleDataPush csObj = (SceneGameSettleDataPush) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<object>(L, 2))
      {
        object obj = objectTranslator.GetObject(L, 2, typeof (object));
        bool stackPos = csObj.Equals(obj);
        XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
        return 1;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<SceneGameSettleDataPush>(L, 2))
        {
          SceneGameSettleDataPush other = (SceneGameSettleDataPush) objectTranslator.GetObject(L, 2, typeof (SceneGameSettleDataPush));
          bool stackPos = csObj.Equals(other);
          XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.SceneGameSettleDataPush.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((SceneGameSettleDataPush) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, hashCode);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToString(IntPtr L)
  {
    try
    {
      string str = ((SceneGameSettleDataPush) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
      XLua.LuaDLL.Lua.lua_pushstring(L, str);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_WriteTo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((SceneGameSettleDataPush) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CalculateSize(IntPtr L)
  {
    try
    {
      int size = ((SceneGameSettleDataPush) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
      XLua.LuaDLL.Lua.xlua_pushinteger(L, size);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_MergeFrom(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SceneGameSettleDataPush csObj = (SceneGameSettleDataPush) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<SceneGameSettleDataPush>(L, 2))
      {
        SceneGameSettleDataPush other = (SceneGameSettleDataPush) objectTranslator.GetObject(L, 2, typeof (SceneGameSettleDataPush));
        csObj.MergeFrom(other);
        return 0;
      }
      if (num == 2)
      {
        if (objectTranslator.Assignable<CodedInputStream>(L, 2))
        {
          CodedInputStream input = (CodedInputStream) objectTranslator.GetObject(L, 2, typeof (CodedInputStream));
          csObj.MergeFrom(input);
          return 0;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.SceneGameSettleDataPush.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) SceneGameSettleDataPush.Parser);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Descriptor(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) SceneGameSettleDataPush.Descriptor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LevelClear(IntPtr L)
  {
    try
    {
      SceneGameSettleDataPush csObj = (SceneGameSettleDataPush) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.LevelClear);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ChestlingCount(IntPtr L)
  {
    try
    {
      SceneGameSettleDataPush csObj = (SceneGameSettleDataPush) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ChestlingCount);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NodeInfos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SceneGameSettleDataPush csObj = (SceneGameSettleDataPush) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.NodeInfos);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_BattleUpdateInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SceneGameSettleDataPush csObj = (SceneGameSettleDataPush) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.BattleUpdateInfo);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_QuestUpdateInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SceneGameSettleDataPush csObj = (SceneGameSettleDataPush) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.QuestUpdateInfo);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_SettleUpdateInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SceneGameSettleDataPush csObj = (SceneGameSettleDataPush) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.SettleUpdateInfo);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ChestlingUpdateInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SceneGameSettleDataPush csObj = (SceneGameSettleDataPush) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.ChestlingUpdateInfo);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_QuestData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SceneGameSettleDataPush csObj = (SceneGameSettleDataPush) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.QuestData);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CharacterExpInfos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SceneGameSettleDataPush csObj = (SceneGameSettleDataPush) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.CharacterExpInfos);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_AccompanyExpInfos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SceneGameSettleDataPush csObj = (SceneGameSettleDataPush) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.AccompanyExpInfos);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FinishedQuestIDs(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SceneGameSettleDataPush csObj = (SceneGameSettleDataPush) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.FinishedQuestIDs);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FeatureStatuses(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SceneGameSettleDataPush csObj = (SceneGameSettleDataPush) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.FeatureStatuses);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NextStoryLevelID(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SceneGameSettleDataPush csObj = (SceneGameSettleDataPush) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.NextStoryLevelID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_FinishedQuestPackIDs(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SceneGameSettleDataPush csObj = (SceneGameSettleDataPush) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.FinishedQuestPackIDs);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TrackQuestData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SceneGameSettleDataPush csObj = (SceneGameSettleDataPush) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.TrackQuestData);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LevelID(IntPtr L)
  {
    try
    {
      SceneGameSettleDataPush csObj = (SceneGameSettleDataPush) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.LevelID);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_StatData(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SceneGameSettleDataPush csObj = (SceneGameSettleDataPush) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.StatData);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_QuestReward(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SceneGameSettleDataPush csObj = (SceneGameSettleDataPush) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.QuestReward);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_LevelSettle(IntPtr L)
  {
    try
    {
      SceneGameSettleDataPush csObj = (SceneGameSettleDataPush) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.lua_pushboolean(L, csObj.LevelSettle);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_ClearTime(IntPtr L)
  {
    try
    {
      SceneGameSettleDataPush csObj = (SceneGameSettleDataPush) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.ClearTime);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NextRound(IntPtr L)
  {
    try
    {
      SceneGameSettleDataPush csObj = (SceneGameSettleDataPush) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.NextRound);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_TmpBoost(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      SceneGameSettleDataPush csObj = (SceneGameSettleDataPush) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.TmpBoost);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_LevelClear(IntPtr L)
  {
    try
    {
      ((SceneGameSettleDataPush) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LevelClear = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ChestlingCount(IntPtr L)
  {
    try
    {
      ((SceneGameSettleDataPush) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ChestlingCount = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_BattleUpdateInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((SceneGameSettleDataPush) objectTranslator.FastGetCSObj(L, 1)).BattleUpdateInfo = (UpdateInfo) objectTranslator.GetObject(L, 2, typeof (UpdateInfo));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_QuestUpdateInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((SceneGameSettleDataPush) objectTranslator.FastGetCSObj(L, 1)).QuestUpdateInfo = (UpdateInfo) objectTranslator.GetObject(L, 2, typeof (UpdateInfo));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_SettleUpdateInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((SceneGameSettleDataPush) objectTranslator.FastGetCSObj(L, 1)).SettleUpdateInfo = (UpdateInfo) objectTranslator.GetObject(L, 2, typeof (UpdateInfo));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ChestlingUpdateInfo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((SceneGameSettleDataPush) objectTranslator.FastGetCSObj(L, 1)).ChestlingUpdateInfo = (UpdateInfo) objectTranslator.GetObject(L, 2, typeof (UpdateInfo));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_LevelID(IntPtr L)
  {
    try
    {
      ((SceneGameSettleDataPush) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LevelID = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_LevelSettle(IntPtr L)
  {
    try
    {
      ((SceneGameSettleDataPush) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).LevelSettle = XLua.LuaDLL.Lua.lua_toboolean(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_ClearTime(IntPtr L)
  {
    try
    {
      ((SceneGameSettleDataPush) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ClearTime = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_NextRound(IntPtr L)
  {
    try
    {
      ((SceneGameSettleDataPush) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).NextRound = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
