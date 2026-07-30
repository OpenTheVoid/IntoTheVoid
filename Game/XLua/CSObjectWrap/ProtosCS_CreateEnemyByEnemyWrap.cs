// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosCS_CreateEnemyByEnemyWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosCS_CreateEnemyByEnemyWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (CS_CreateEnemyByEnemy);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 5, 5);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosCS_CreateEnemyByEnemyWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosCS_CreateEnemyByEnemyWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosCS_CreateEnemyByEnemyWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosCS_CreateEnemyByEnemyWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosCS_CreateEnemyByEnemyWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosCS_CreateEnemyByEnemyWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosCS_CreateEnemyByEnemyWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "CreatorNetId", new lua_CSFunction(ProtosCS_CreateEnemyByEnemyWrap._g_get_CreatorNetId));
    Utils.RegisterFunc(L, -2, "EnemyLevelId", new lua_CSFunction(ProtosCS_CreateEnemyByEnemyWrap._g_get_EnemyLevelId));
    Utils.RegisterFunc(L, -2, "Pos", new lua_CSFunction(ProtosCS_CreateEnemyByEnemyWrap._g_get_Pos));
    Utils.RegisterFunc(L, -2, "Rot", new lua_CSFunction(ProtosCS_CreateEnemyByEnemyWrap._g_get_Rot));
    Utils.RegisterFunc(L, -2, "Lv", new lua_CSFunction(ProtosCS_CreateEnemyByEnemyWrap._g_get_Lv));
    Utils.RegisterFunc(L, -1, "CreatorNetId", new lua_CSFunction(ProtosCS_CreateEnemyByEnemyWrap._s_set_CreatorNetId));
    Utils.RegisterFunc(L, -1, "EnemyLevelId", new lua_CSFunction(ProtosCS_CreateEnemyByEnemyWrap._s_set_EnemyLevelId));
    Utils.RegisterFunc(L, -1, "Pos", new lua_CSFunction(ProtosCS_CreateEnemyByEnemyWrap._s_set_Pos));
    Utils.RegisterFunc(L, -1, "Rot", new lua_CSFunction(ProtosCS_CreateEnemyByEnemyWrap._s_set_Rot));
    Utils.RegisterFunc(L, -1, "Lv", new lua_CSFunction(ProtosCS_CreateEnemyByEnemyWrap._s_set_Lv));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosCS_CreateEnemyByEnemyWrap.__CreateInstance), 6, 2, 0);
    Utils.RegisterObject(L, translator, -4, "CreatorNetIdFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "EnemyLevelIdFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "PosFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "RotFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "LvFieldNumber", (object) 5);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosCS_CreateEnemyByEnemyWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosCS_CreateEnemyByEnemyWrap._g_get_Descriptor));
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
        CS_CreateEnemyByEnemy o = new CS_CreateEnemyByEnemy();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<CS_CreateEnemyByEnemy>(L, 2))
        {
          CS_CreateEnemyByEnemy o = new CS_CreateEnemyByEnemy((CS_CreateEnemyByEnemy) objectTranslator.GetObject(L, 2, typeof (CS_CreateEnemyByEnemy)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.CS_CreateEnemyByEnemy constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CS_CreateEnemyByEnemy o = ((CS_CreateEnemyByEnemy) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      CS_CreateEnemyByEnemy csObj = (CS_CreateEnemyByEnemy) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<CS_CreateEnemyByEnemy>(L, 2))
        {
          CS_CreateEnemyByEnemy other = (CS_CreateEnemyByEnemy) objectTranslator.GetObject(L, 2, typeof (CS_CreateEnemyByEnemy));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.CS_CreateEnemyByEnemy.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((CS_CreateEnemyByEnemy) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((CS_CreateEnemyByEnemy) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((CS_CreateEnemyByEnemy) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((CS_CreateEnemyByEnemy) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      CS_CreateEnemyByEnemy csObj = (CS_CreateEnemyByEnemy) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<CS_CreateEnemyByEnemy>(L, 2))
      {
        CS_CreateEnemyByEnemy other = (CS_CreateEnemyByEnemy) objectTranslator.GetObject(L, 2, typeof (CS_CreateEnemyByEnemy));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.CS_CreateEnemyByEnemy.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) CS_CreateEnemyByEnemy.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) CS_CreateEnemyByEnemy.Descriptor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_CreatorNetId(IntPtr L)
  {
    try
    {
      CS_CreateEnemyByEnemy csObj = (CS_CreateEnemyByEnemy) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.CreatorNetId);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EnemyLevelId(IntPtr L)
  {
    try
    {
      CS_CreateEnemyByEnemy csObj = (CS_CreateEnemyByEnemy) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.EnemyLevelId);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Pos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CS_CreateEnemyByEnemy csObj = (CS_CreateEnemyByEnemy) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Pos);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Rot(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      CS_CreateEnemyByEnemy csObj = (CS_CreateEnemyByEnemy) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Rot);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Lv(IntPtr L)
  {
    try
    {
      CS_CreateEnemyByEnemy csObj = (CS_CreateEnemyByEnemy) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Lv);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_CreatorNetId(IntPtr L)
  {
    try
    {
      ((CS_CreateEnemyByEnemy) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CreatorNetId = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_EnemyLevelId(IntPtr L)
  {
    try
    {
      ((CS_CreateEnemyByEnemy) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).EnemyLevelId = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Pos(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((CS_CreateEnemyByEnemy) objectTranslator.FastGetCSObj(L, 1)).Pos = (v3) objectTranslator.GetObject(L, 2, typeof (v3));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Rot(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((CS_CreateEnemyByEnemy) objectTranslator.FastGetCSObj(L, 1)).Rot = (v3) objectTranslator.GetObject(L, 2, typeof (v3));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Lv(IntPtr L)
  {
    try
    {
      ((CS_CreateEnemyByEnemy) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Lv = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
