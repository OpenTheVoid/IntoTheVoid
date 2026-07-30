// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.ProtosS_InteractiveUnitBindWrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Google.Protobuf;
using Protos;
using System;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class ProtosS_InteractiveUnitBindWrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (S_InteractiveUnitBind);
    Utils.BeginObjectRegister(type, L, translator, 0, 7, 7, 7);
    Utils.RegisterFunc(L, -3, "Clone", new lua_CSFunction(ProtosS_InteractiveUnitBindWrap._m_Clone));
    Utils.RegisterFunc(L, -3, "Equals", new lua_CSFunction(ProtosS_InteractiveUnitBindWrap._m_Equals));
    Utils.RegisterFunc(L, -3, "GetHashCode", new lua_CSFunction(ProtosS_InteractiveUnitBindWrap._m_GetHashCode));
    Utils.RegisterFunc(L, -3, "ToString", new lua_CSFunction(ProtosS_InteractiveUnitBindWrap._m_ToString));
    Utils.RegisterFunc(L, -3, "WriteTo", new lua_CSFunction(ProtosS_InteractiveUnitBindWrap._m_WriteTo));
    Utils.RegisterFunc(L, -3, "CalculateSize", new lua_CSFunction(ProtosS_InteractiveUnitBindWrap._m_CalculateSize));
    Utils.RegisterFunc(L, -3, "MergeFrom", new lua_CSFunction(ProtosS_InteractiveUnitBindWrap._m_MergeFrom));
    Utils.RegisterFunc(L, -2, "NetworkedId", new lua_CSFunction(ProtosS_InteractiveUnitBindWrap._g_get_NetworkedId));
    Utils.RegisterFunc(L, -2, "Hp", new lua_CSFunction(ProtosS_InteractiveUnitBindWrap._g_get_Hp));
    Utils.RegisterFunc(L, -2, "Pos", new lua_CSFunction(ProtosS_InteractiveUnitBindWrap._g_get_Pos));
    Utils.RegisterFunc(L, -2, "Rot", new lua_CSFunction(ProtosS_InteractiveUnitBindWrap._g_get_Rot));
    Utils.RegisterFunc(L, -2, "InteractiveId", new lua_CSFunction(ProtosS_InteractiveUnitBindWrap._g_get_InteractiveId));
    Utils.RegisterFunc(L, -2, "Id4BindNetworkedUnit", new lua_CSFunction(ProtosS_InteractiveUnitBindWrap._g_get_Id4BindNetworkedUnit));
    Utils.RegisterFunc(L, -2, "EntityType", new lua_CSFunction(ProtosS_InteractiveUnitBindWrap._g_get_EntityType));
    Utils.RegisterFunc(L, -1, "NetworkedId", new lua_CSFunction(ProtosS_InteractiveUnitBindWrap._s_set_NetworkedId));
    Utils.RegisterFunc(L, -1, "Hp", new lua_CSFunction(ProtosS_InteractiveUnitBindWrap._s_set_Hp));
    Utils.RegisterFunc(L, -1, "Pos", new lua_CSFunction(ProtosS_InteractiveUnitBindWrap._s_set_Pos));
    Utils.RegisterFunc(L, -1, "Rot", new lua_CSFunction(ProtosS_InteractiveUnitBindWrap._s_set_Rot));
    Utils.RegisterFunc(L, -1, "InteractiveId", new lua_CSFunction(ProtosS_InteractiveUnitBindWrap._s_set_InteractiveId));
    Utils.RegisterFunc(L, -1, "Id4BindNetworkedUnit", new lua_CSFunction(ProtosS_InteractiveUnitBindWrap._s_set_Id4BindNetworkedUnit));
    Utils.RegisterFunc(L, -1, "EntityType", new lua_CSFunction(ProtosS_InteractiveUnitBindWrap._s_set_EntityType));
    Utils.EndObjectRegister(type, L, translator, (lua_CSFunction) null, (lua_CSFunction) null, (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(ProtosS_InteractiveUnitBindWrap.__CreateInstance), 8, 2, 0);
    Utils.RegisterObject(L, translator, -4, "NetworkedIdFieldNumber", (object) 1);
    Utils.RegisterObject(L, translator, -4, "HpFieldNumber", (object) 2);
    Utils.RegisterObject(L, translator, -4, "PosFieldNumber", (object) 3);
    Utils.RegisterObject(L, translator, -4, "RotFieldNumber", (object) 4);
    Utils.RegisterObject(L, translator, -4, "InteractiveIdFieldNumber", (object) 5);
    Utils.RegisterObject(L, translator, -4, "Id4BindNetworkedUnitFieldNumber", (object) 6);
    Utils.RegisterObject(L, translator, -4, "EntityTypeFieldNumber", (object) 7);
    Utils.RegisterFunc(L, -2, "Parser", new lua_CSFunction(ProtosS_InteractiveUnitBindWrap._g_get_Parser));
    Utils.RegisterFunc(L, -2, "Descriptor", new lua_CSFunction(ProtosS_InteractiveUnitBindWrap._g_get_Descriptor));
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
        S_InteractiveUnitBind o = new S_InteractiveUnitBind();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<S_InteractiveUnitBind>(L, 2))
        {
          S_InteractiveUnitBind o = new S_InteractiveUnitBind((S_InteractiveUnitBind) objectTranslator.GetObject(L, 2, typeof (S_InteractiveUnitBind)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.S_InteractiveUnitBind constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clone(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      S_InteractiveUnitBind o = ((S_InteractiveUnitBind) objectTranslator.FastGetCSObj(L, 1)).Clone();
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
      S_InteractiveUnitBind csObj = (S_InteractiveUnitBind) objectTranslator.FastGetCSObj(L, 1);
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
        if (objectTranslator.Assignable<S_InteractiveUnitBind>(L, 2))
        {
          S_InteractiveUnitBind other = (S_InteractiveUnitBind) objectTranslator.GetObject(L, 2, typeof (S_InteractiveUnitBind));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.S_InteractiveUnitBind.Equals!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetHashCode(IntPtr L)
  {
    try
    {
      int hashCode = ((S_InteractiveUnitBind) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).GetHashCode();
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
      string str = ((S_InteractiveUnitBind) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).ToString();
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
      ((S_InteractiveUnitBind) objectTranslator.FastGetCSObj(L, 1)).WriteTo((CodedOutputStream) objectTranslator.GetObject(L, 2, typeof (CodedOutputStream)));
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
      int size = ((S_InteractiveUnitBind) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).CalculateSize();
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
      S_InteractiveUnitBind csObj = (S_InteractiveUnitBind) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<S_InteractiveUnitBind>(L, 2))
      {
        S_InteractiveUnitBind other = (S_InteractiveUnitBind) objectTranslator.GetObject(L, 2, typeof (S_InteractiveUnitBind));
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
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to Protos.S_InteractiveUnitBind.MergeFrom!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Parser(IntPtr L)
  {
    try
    {
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) S_InteractiveUnitBind.Parser);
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
      ObjectTranslatorPool.Instance.Find(L).Push(L, (object) S_InteractiveUnitBind.Descriptor);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_NetworkedId(IntPtr L)
  {
    try
    {
      S_InteractiveUnitBind csObj = (S_InteractiveUnitBind) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.NetworkedId);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Hp(IntPtr L)
  {
    try
    {
      S_InteractiveUnitBind csObj = (S_InteractiveUnitBind) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Hp);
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
      S_InteractiveUnitBind csObj = (S_InteractiveUnitBind) objectTranslator.FastGetCSObj(L, 1);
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
      S_InteractiveUnitBind csObj = (S_InteractiveUnitBind) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.Rot);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_InteractiveId(IntPtr L)
  {
    try
    {
      S_InteractiveUnitBind csObj = (S_InteractiveUnitBind) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.InteractiveId);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Id4BindNetworkedUnit(IntPtr L)
  {
    try
    {
      S_InteractiveUnitBind csObj = (S_InteractiveUnitBind) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Id4BindNetworkedUnit);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_EntityType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      S_InteractiveUnitBind csObj = (S_InteractiveUnitBind) objectTranslator.FastGetCSObj(L, 1);
      objectTranslator.Push(L, (object) csObj.EntityType);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_NetworkedId(IntPtr L)
  {
    try
    {
      ((S_InteractiveUnitBind) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).NetworkedId = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Hp(IntPtr L)
  {
    try
    {
      ((S_InteractiveUnitBind) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Hp = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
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
      ((S_InteractiveUnitBind) objectTranslator.FastGetCSObj(L, 1)).Pos = (v3) objectTranslator.GetObject(L, 2, typeof (v3));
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
      ((S_InteractiveUnitBind) objectTranslator.FastGetCSObj(L, 1)).Rot = (v3) objectTranslator.GetObject(L, 2, typeof (v3));
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_InteractiveId(IntPtr L)
  {
    try
    {
      ((S_InteractiveUnitBind) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).InteractiveId = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Id4BindNetworkedUnit(IntPtr L)
  {
    try
    {
      ((S_InteractiveUnitBind) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Id4BindNetworkedUnit = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_EntityType(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      S_InteractiveUnitBind csObj = (S_InteractiveUnitBind) objectTranslator.FastGetCSObj(L, 1);
      SCreateEntityType v;
      objectTranslator.Get<SCreateEntityType>(L, 2, out v);
      csObj.EntityType = v;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
