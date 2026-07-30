// Decompiled with JetBrains decompiler
// Type: XLua.CSObjectWrap.SystemCollectionsGenericList_1_SystemInt32_Wrap
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using XLuaBase;

#nullable disable
namespace XLua.CSObjectWrap;

public class SystemCollectionsGenericList_1_SystemInt32_Wrap
{
  public static void __Register(IntPtr L)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    Type type = typeof (List<int>);
    Utils.BeginObjectRegister(type, L, translator, 0, 29, 2, 1);
    Utils.RegisterFunc(L, -3, "Add", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._m_Add));
    Utils.RegisterFunc(L, -3, "AddRange", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._m_AddRange));
    Utils.RegisterFunc(L, -3, "AsReadOnly", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._m_AsReadOnly));
    Utils.RegisterFunc(L, -3, "BinarySearch", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._m_BinarySearch));
    Utils.RegisterFunc(L, -3, "Clear", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._m_Clear));
    Utils.RegisterFunc(L, -3, "Contains", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._m_Contains));
    Utils.RegisterFunc(L, -3, "CopyTo", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._m_CopyTo));
    Utils.RegisterFunc(L, -3, "Exists", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._m_Exists));
    Utils.RegisterFunc(L, -3, "Find", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._m_Find));
    Utils.RegisterFunc(L, -3, "FindAll", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._m_FindAll));
    Utils.RegisterFunc(L, -3, "FindIndex", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._m_FindIndex));
    Utils.RegisterFunc(L, -3, "FindLast", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._m_FindLast));
    Utils.RegisterFunc(L, -3, "FindLastIndex", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._m_FindLastIndex));
    Utils.RegisterFunc(L, -3, "ForEach", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._m_ForEach));
    Utils.RegisterFunc(L, -3, "GetEnumerator", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._m_GetEnumerator));
    Utils.RegisterFunc(L, -3, "GetRange", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._m_GetRange));
    Utils.RegisterFunc(L, -3, "IndexOf", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._m_IndexOf));
    Utils.RegisterFunc(L, -3, "Insert", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._m_Insert));
    Utils.RegisterFunc(L, -3, "InsertRange", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._m_InsertRange));
    Utils.RegisterFunc(L, -3, "LastIndexOf", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._m_LastIndexOf));
    Utils.RegisterFunc(L, -3, "Remove", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._m_Remove));
    Utils.RegisterFunc(L, -3, "RemoveAll", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._m_RemoveAll));
    Utils.RegisterFunc(L, -3, "RemoveAt", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._m_RemoveAt));
    Utils.RegisterFunc(L, -3, "RemoveRange", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._m_RemoveRange));
    Utils.RegisterFunc(L, -3, "Reverse", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._m_Reverse));
    Utils.RegisterFunc(L, -3, "Sort", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._m_Sort));
    Utils.RegisterFunc(L, -3, "ToArray", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._m_ToArray));
    Utils.RegisterFunc(L, -3, "TrimExcess", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._m_TrimExcess));
    Utils.RegisterFunc(L, -3, "TrueForAll", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._m_TrueForAll));
    Utils.RegisterFunc(L, -2, "Capacity", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._g_get_Capacity));
    Utils.RegisterFunc(L, -2, "Count", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._g_get_Count));
    Utils.RegisterFunc(L, -1, "Capacity", new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap._s_set_Capacity));
    Utils.EndObjectRegister(type, L, translator, new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap.__CSIndexer), new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap.__NewIndexer), (Type) null, (lua_CSFunction) null, (lua_CSFunction) null);
    Utils.BeginClassRegister(type, L, new lua_CSFunction(SystemCollectionsGenericList_1_SystemInt32_Wrap.__CreateInstance), 1, 0, 0);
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
        List<int> o = new List<int>();
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        List<int> o = new List<int>(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
        objectTranslator.Push(L, (object) o);
        return 1;
      }
      if (XLua.LuaDLL.Lua.lua_gettop(L) == 2)
      {
        if (objectTranslator.Assignable<IEnumerable<int>>(L, 2))
        {
          List<int> o = new List<int>((IEnumerable<int>) objectTranslator.GetObject(L, 2, typeof (IEnumerable<int>)));
          objectTranslator.Push(L, (object) o);
          return 1;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.List<int> constructor!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int __CSIndexer(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      if (objectTranslator.Assignable<List<int>>(L, 1))
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          List<int> csObj = (List<int>) objectTranslator.FastGetCSObj(L, 1);
          int index = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
          XLua.LuaDLL.Lua.lua_pushboolean(L, true);
          XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj[index]);
          return 2;
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    XLua.LuaDLL.Lua.lua_pushboolean(L, false);
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  public static int __NewIndexer(IntPtr L)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    try
    {
      if (objectTranslator.Assignable<List<int>>(L, 1))
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            ((List<int>) objectTranslator.FastGetCSObj(L, 1))[XLua.LuaDLL.Lua.xlua_tointeger(L, 2)] = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
            XLua.LuaDLL.Lua.lua_pushboolean(L, true);
            return 1;
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    XLua.LuaDLL.Lua.lua_pushboolean(L, false);
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Add(IntPtr L)
  {
    try
    {
      ((List<int>) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Add(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AddRange(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((List<int>) objectTranslator.FastGetCSObj(L, 1)).AddRange((IEnumerable<int>) objectTranslator.GetObject(L, 2, typeof (IEnumerable<int>)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_AsReadOnly(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ReadOnlyCollection<int> o = ((List<int>) objectTranslator.FastGetCSObj(L, 1)).AsReadOnly();
      objectTranslator.Push(L, (object) o);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_BinarySearch(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<int> csObj = (List<int>) objectTranslator.FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int num3 = csObj.BinarySearch(num2);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
        return 1;
      }
      if (num1 == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<IComparer<int>>(L, 3))
      {
        int num4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        IComparer<int> comparer = (IComparer<int>) objectTranslator.GetObject(L, 3, typeof (IComparer<int>));
        int num5 = csObj.BinarySearch(num4, comparer);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num5);
        return 1;
      }
      if (num1 == 5)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              if (objectTranslator.Assignable<IComparer<int>>(L, 5))
              {
                int index = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
                int count = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
                int num6 = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
                IComparer<int> comparer = (IComparer<int>) objectTranslator.GetObject(L, 5, typeof (IComparer<int>));
                int num7 = csObj.BinarySearch(index, count, num6, comparer);
                XLua.LuaDLL.Lua.xlua_pushinteger(L, num7);
                return 1;
              }
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.List<int>.BinarySearch!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Clear(IntPtr L)
  {
    try
    {
      ((List<int>) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Clear();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Contains(IntPtr L)
  {
    try
    {
      bool stackPos = ((List<int>) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Contains(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_CopyTo(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<int> csObj = (List<int>) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<int[]>(L, 2))
      {
        int[] array = (int[]) objectTranslator.GetObject(L, 2, typeof (int[]));
        csObj.CopyTo(array);
        return 0;
      }
      if (num == 3 && objectTranslator.Assignable<int[]>(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        int[] array = (int[]) objectTranslator.GetObject(L, 2, typeof (int[]));
        int arrayIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        csObj.CopyTo(array, arrayIndex);
        return 0;
      }
      if (num == 5)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (objectTranslator.Assignable<int[]>(L, 3))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 5))
              {
                int index = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
                int[] array = (int[]) objectTranslator.GetObject(L, 3, typeof (int[]));
                int arrayIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
                int count = XLua.LuaDLL.Lua.xlua_tointeger(L, 5);
                csObj.CopyTo(index, array, arrayIndex, count);
                return 0;
              }
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.List<int>.CopyTo!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Exists(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      bool stackPos = ((List<int>) objectTranslator.FastGetCSObj(L, 1)).Exists(objectTranslator.GetDelegate<Predicate<int>>(L, 2));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Find(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = ((List<int>) objectTranslator.FastGetCSObj(L, 1)).Find(objectTranslator.GetDelegate<Predicate<int>>(L, 2));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindAll(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<int> all = ((List<int>) objectTranslator.FastGetCSObj(L, 1)).FindAll(objectTranslator.GetDelegate<Predicate<int>>(L, 2));
      objectTranslator.Push(L, (object) all);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindIndex(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<int> csObj = (List<int>) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Predicate<int>>(L, 2))
      {
        Predicate<int> match = objectTranslator.GetDelegate<Predicate<int>>(L, 2);
        int index = csObj.FindIndex(match);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, index);
        return 1;
      }
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Predicate<int>>(L, 3))
      {
        int startIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Predicate<int> match = objectTranslator.GetDelegate<Predicate<int>>(L, 3);
        int index = csObj.FindIndex(startIndex, match);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, index);
        return 1;
      }
      if (num == 4)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (objectTranslator.Assignable<Predicate<int>>(L, 4))
            {
              int startIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
              int count = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
              Predicate<int> match = objectTranslator.GetDelegate<Predicate<int>>(L, 4);
              int index = csObj.FindIndex(startIndex, count, match);
              XLua.LuaDLL.Lua.xlua_pushinteger(L, index);
              return 1;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.List<int>.FindIndex!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindLast(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int last = ((List<int>) objectTranslator.FastGetCSObj(L, 1)).FindLast(objectTranslator.GetDelegate<Predicate<int>>(L, 2));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, last);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_FindLastIndex(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<int> csObj = (List<int>) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 2 && objectTranslator.Assignable<Predicate<int>>(L, 2))
      {
        Predicate<int> match = objectTranslator.GetDelegate<Predicate<int>>(L, 2);
        int lastIndex = csObj.FindLastIndex(match);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, lastIndex);
        return 1;
      }
      if (num == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && objectTranslator.Assignable<Predicate<int>>(L, 3))
      {
        int startIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        Predicate<int> match = objectTranslator.GetDelegate<Predicate<int>>(L, 3);
        int lastIndex = csObj.FindLastIndex(startIndex, match);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, lastIndex);
        return 1;
      }
      if (num == 4)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (objectTranslator.Assignable<Predicate<int>>(L, 4))
            {
              int startIndex = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
              int count = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
              Predicate<int> match = objectTranslator.GetDelegate<Predicate<int>>(L, 4);
              int lastIndex = csObj.FindLastIndex(startIndex, count, match);
              XLua.LuaDLL.Lua.xlua_pushinteger(L, lastIndex);
              return 1;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.List<int>.FindLastIndex!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ForEach(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((List<int>) objectTranslator.FastGetCSObj(L, 1)).ForEach(objectTranslator.GetDelegate<Action<int>>(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetEnumerator(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<int>.Enumerator enumerator = ((List<int>) objectTranslator.FastGetCSObj(L, 1)).GetEnumerator();
      objectTranslator.Push(L, (object) enumerator);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_GetRange(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<int> csObj = (List<int>) objectTranslator.FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      int index = num1;
      int count = num2;
      List<int> range = csObj.GetRange(index, count);
      objectTranslator.Push(L, (object) range);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_IndexOf(IntPtr L)
  {
    try
    {
      List<int> csObj = (List<int>) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int num3 = csObj.IndexOf(num2);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
        return 1;
      }
      if (num1 == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        int num4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int index = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int num5 = csObj.IndexOf(num4, index);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num5);
        return 1;
      }
      if (num1 == 4)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              int num6 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
              int index = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
              int count = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
              int num7 = csObj.IndexOf(num6, index, count);
              XLua.LuaDLL.Lua.xlua_pushinteger(L, num7);
              return 1;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.List<int>.IndexOf!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Insert(IntPtr L)
  {
    try
    {
      List<int> csObj = (List<int>) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      int index = num1;
      int num3 = num2;
      csObj.Insert(index, num3);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_InsertRange(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      ((List<int>) objectTranslator.FastGetCSObj(L, 1)).InsertRange(XLua.LuaDLL.Lua.xlua_tointeger(L, 2), (IEnumerable<int>) objectTranslator.GetObject(L, 3, typeof (IEnumerable<int>)));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_LastIndexOf(IntPtr L)
  {
    try
    {
      List<int> csObj = (List<int>) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num1 == 2 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
      {
        int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int num3 = csObj.LastIndexOf(num2);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num3);
        return 1;
      }
      if (num1 == 3 && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2) && LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
      {
        int num4 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
        int index = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
        int num5 = csObj.LastIndexOf(num4, index);
        XLua.LuaDLL.Lua.xlua_pushinteger(L, num5);
        return 1;
      }
      if (num1 == 4)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 4))
            {
              int num6 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
              int index = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
              int count = XLua.LuaDLL.Lua.xlua_tointeger(L, 4);
              int num7 = csObj.LastIndexOf(num6, index, count);
              XLua.LuaDLL.Lua.xlua_pushinteger(L, num7);
              return 1;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.List<int>.LastIndexOf!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Remove(IntPtr L)
  {
    try
    {
      bool stackPos = ((List<int>) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Remove(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveAll(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int num = ((List<int>) objectTranslator.FastGetCSObj(L, 1)).RemoveAll(objectTranslator.GetDelegate<Predicate<int>>(L, 2));
      XLua.LuaDLL.Lua.xlua_pushinteger(L, num);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveAt(IntPtr L)
  {
    try
    {
      ((List<int>) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).RemoveAt(XLua.LuaDLL.Lua.xlua_tointeger(L, 2));
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_RemoveRange(IntPtr L)
  {
    try
    {
      List<int> csObj = (List<int>) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      int num1 = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
      int num2 = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
      int index = num1;
      int count = num2;
      csObj.RemoveRange(index, count);
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Reverse(IntPtr L)
  {
    try
    {
      List<int> csObj = (List<int>) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      switch (XLua.LuaDLL.Lua.lua_gettop(L))
      {
        case 1:
          csObj.Reverse();
          return 0;
        case 3:
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
          {
            if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
            {
              int index = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
              int count = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
              csObj.Reverse(index, count);
              return 0;
            }
            break;
          }
          break;
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.List<int>.Reverse!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_Sort(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      List<int> csObj = (List<int>) objectTranslator.FastGetCSObj(L, 1);
      int num = XLua.LuaDLL.Lua.lua_gettop(L);
      if (num == 1)
      {
        csObj.Sort();
        return 0;
      }
      if (num == 2 && objectTranslator.Assignable<IComparer<int>>(L, 2))
      {
        IComparer<int> comparer = (IComparer<int>) objectTranslator.GetObject(L, 2, typeof (IComparer<int>));
        csObj.Sort(comparer);
        return 0;
      }
      if (num == 2 && objectTranslator.Assignable<Comparison<int>>(L, 2))
      {
        Comparison<int> comparison = objectTranslator.GetDelegate<Comparison<int>>(L, 2);
        csObj.Sort(comparison);
        return 0;
      }
      if (num == 4)
      {
        if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 2))
        {
          if (LuaTypes.LUA_TNUMBER == XLua.LuaDLL.Lua.lua_type(L, 3))
          {
            if (objectTranslator.Assignable<IComparer<int>>(L, 4))
            {
              int index = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
              int count = XLua.LuaDLL.Lua.xlua_tointeger(L, 3);
              IComparer<int> comparer = (IComparer<int>) objectTranslator.GetObject(L, 4, typeof (IComparer<int>));
              csObj.Sort(index, count, comparer);
              return 0;
            }
          }
        }
      }
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return XLua.LuaDLL.Lua.luaL_error(L, "invalid arguments to System.Collections.Generic.List<int>.Sort!");
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_ToArray(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      int[] array = ((List<int>) objectTranslator.FastGetCSObj(L, 1)).ToArray();
      objectTranslator.Push(L, (object) array);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TrimExcess(IntPtr L)
  {
    try
    {
      ((List<int>) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).TrimExcess();
      return 0;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _m_TrueForAll(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      bool stackPos = ((List<int>) objectTranslator.FastGetCSObj(L, 1)).TrueForAll(objectTranslator.GetDelegate<Predicate<int>>(L, 2));
      XLua.LuaDLL.Lua.lua_pushboolean(L, stackPos);
      return 1;
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _g_get_Capacity(IntPtr L)
  {
    try
    {
      List<int> csObj = (List<int>) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Capacity);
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
      List<int> csObj = (List<int>) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1);
      XLua.LuaDLL.Lua.xlua_pushinteger(L, csObj.Count);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 1;
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  private static int _s_set_Capacity(IntPtr L)
  {
    try
    {
      ((List<int>) ObjectTranslatorPool.Instance.Find(L).FastGetCSObj(L, 1)).Capacity = XLua.LuaDLL.Lua.xlua_tointeger(L, 2);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception:" + ex?.ToString());
    }
    return 0;
  }
}
