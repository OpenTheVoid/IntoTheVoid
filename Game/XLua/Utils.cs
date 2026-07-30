// Decompiled with JetBrains decompiler
// Type: XLua.Utils
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Runtime.CompilerServices;
using XLuaBase;

#nullable disable
namespace XLua;

public static class Utils
{
  public const int OBJ_META_IDX = -4;
  public const int METHOD_IDX = -3;
  public const int GETTER_IDX = -2;
  public const int SETTER_IDX = -1;
  public const int CLS_IDX = -4;
  public const int CLS_META_IDX = -3;
  public const int CLS_GETTER_IDX = -2;
  public const int CLS_SETTER_IDX = -1;
  public const string LuaIndexsFieldName = "LuaIndexs";
  public const string LuaNewIndexsFieldName = "LuaNewIndexs";
  public const string LuaClassIndexsFieldName = "LuaClassIndexs";
  public const string LuaClassNewIndexsFieldName = "LuaClassNewIndexs";

  public static bool LoadField(IntPtr L, int idx, string field_name)
  {
    idx = idx > 0 ? idx : XLua.LuaDLL.Lua.lua_gettop(L) + idx + 1;
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, field_name);
    XLua.LuaDLL.Lua.lua_rawget(L, idx);
    return !XLua.LuaDLL.Lua.lua_isnil(L, -1);
  }

  public static IntPtr GetMainState(IntPtr L)
  {
    IntPtr mainState = new IntPtr();
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "xlua_main_thread");
    XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
    if (XLua.LuaDLL.Lua.lua_isthread(L, -1))
      mainState = XLua.LuaDLL.Lua.lua_tothread(L, -1);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    return mainState;
  }

  public static List<Type> GetAllTypes(bool exclude_generic_definition = true)
  {
    List<Type> allTypes = new List<Type>();
    foreach (Assembly assembly in AppDomain.CurrentDomain.GetAssemblies())
    {
      try
      {
        allTypes.AddRange(((IEnumerable<Type>) assembly.GetTypes()).Where<Type>((Func<Type, bool>) (type => !exclude_generic_definition || !type.IsGenericTypeDefinition())));
      }
      catch (Exception ex)
      {
      }
    }
    return allTypes;
  }

  private static lua_CSFunction genFieldGetter(Type type, FieldInfo field)
  {
    return field.IsStatic ? (lua_CSFunction) (L =>
    {
      ObjectTranslatorPool.Instance.Find(L).PushAny(L, field.GetValue((object) null));
      return 1;
    }) : (lua_CSFunction) (L =>
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      object csObj = objectTranslator.FastGetCSObj(L, 1);
      if (csObj == null || !type.IsInstanceOfType(csObj))
        return XLua.LuaDLL.Lua.luaL_error(L, $"Expected type {type?.ToString()}, but got {(csObj == null ? "null" : csObj.GetType().ToString())}, while get field {field?.ToString()}");
      objectTranslator.PushAny(L, field.GetValue(csObj));
      return 1;
    });
  }

  private static lua_CSFunction genFieldSetter(Type type, FieldInfo field)
  {
    return field.IsStatic ? (lua_CSFunction) (L =>
    {
      object obj = ObjectTranslatorPool.Instance.Find(L).GetObject(L, 1, field.FieldType);
      if (field.FieldType.IsValueType() && Nullable.GetUnderlyingType(field.FieldType) == (Type) null && obj == null)
        return XLua.LuaDLL.Lua.luaL_error(L, $"{type.Name}.{field.Name} Expected type {field.FieldType?.ToString()}");
      field.SetValue((object) null, obj);
      return 0;
    }) : (lua_CSFunction) (L =>
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      object csObj = objectTranslator.FastGetCSObj(L, 1);
      if (csObj == null || !type.IsInstanceOfType(csObj))
        return XLua.LuaDLL.Lua.luaL_error(L, $"Expected type {type?.ToString()}, but got {(csObj == null ? "null" : csObj.GetType().ToString())}, while set field {field?.ToString()}");
      object obj = objectTranslator.GetObject(L, 2, field.FieldType);
      if (field.FieldType.IsValueType() && Nullable.GetUnderlyingType(field.FieldType) == (Type) null && obj == null)
        return XLua.LuaDLL.Lua.luaL_error(L, $"{type.Name}.{field.Name} Expected type {field.FieldType?.ToString()}");
      field.SetValue(csObj, obj);
      if (type.IsValueType())
        objectTranslator.Update(L, 1, csObj);
      return 0;
    });
  }

  private static lua_CSFunction genItemGetter(Type type, PropertyInfo[] props)
  {
    props = ((IEnumerable<PropertyInfo>) props).Where<PropertyInfo>((Func<PropertyInfo, bool>) (prop => !prop.GetIndexParameters()[0].ParameterType.IsAssignableFrom(typeof (string)))).ToArray<PropertyInfo>();
    if (props.Length == 0)
      return (lua_CSFunction) null;
    Type[] params_type = new Type[props.Length];
    for (int index = 0; index < props.Length; ++index)
      params_type[index] = props[index].GetIndexParameters()[0].ParameterType;
    object[] arg = new object[1];
    return (lua_CSFunction) (L =>
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      object csObj = objectTranslator.FastGetCSObj(L, 1);
      if (csObj == null || !type.IsInstanceOfType(csObj))
        return XLua.LuaDLL.Lua.luaL_error(L, $"Expected type {type?.ToString()}, but got {(csObj == null ? "null" : csObj.GetType().ToString())}, while get prop {props[0].Name}");
      for (int index = 0; index < props.Length; ++index)
      {
        if (objectTranslator.Assignable(L, 2, params_type[index]))
        {
          PropertyInfo prop = props[index];
          try
          {
            arg[0] = objectTranslator.GetObject(L, 2, params_type[index]);
            object o = prop.GetValue(csObj, arg);
            XLua.LuaDLL.Lua.lua_pushboolean(L, true);
            objectTranslator.PushAny(L, o);
            return 2;
          }
          catch (Exception ex)
          {
            return XLua.LuaDLL.Lua.luaL_error(L, $"try to get {type?.ToString()}.{prop.Name} throw a exception:{ex?.ToString()},stack:{ex.StackTrace}");
          }
        }
      }
      XLua.LuaDLL.Lua.lua_pushboolean(L, false);
      return 1;
    });
  }

  private static lua_CSFunction genItemSetter(Type type, PropertyInfo[] props)
  {
    props = ((IEnumerable<PropertyInfo>) props).Where<PropertyInfo>((Func<PropertyInfo, bool>) (prop => !prop.GetIndexParameters()[0].ParameterType.IsAssignableFrom(typeof (string)))).ToArray<PropertyInfo>();
    if (props.Length == 0)
      return (lua_CSFunction) null;
    Type[] params_type = new Type[props.Length];
    for (int index = 0; index < props.Length; ++index)
      params_type[index] = props[index].GetIndexParameters()[0].ParameterType;
    object[] arg = new object[1];
    return (lua_CSFunction) (L =>
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      object csObj = objectTranslator.FastGetCSObj(L, 1);
      if (csObj == null || !type.IsInstanceOfType(csObj))
        return XLua.LuaDLL.Lua.luaL_error(L, $"Expected type {type?.ToString()}, but got {(csObj == null ? "null" : csObj.GetType().ToString())}, while set prop {props[0].Name}");
      for (int index = 0; index < props.Length; ++index)
      {
        if (objectTranslator.Assignable(L, 2, params_type[index]))
        {
          PropertyInfo prop = props[index];
          try
          {
            arg[0] = objectTranslator.GetObject(L, 2, params_type[index]);
            object obj = objectTranslator.GetObject(L, 3, prop.PropertyType);
            if (obj == null)
              return XLua.LuaDLL.Lua.luaL_error(L, $"{type.Name}.{prop.Name} Expected type {prop.PropertyType?.ToString()}");
            prop.SetValue(csObj, obj, arg);
            XLua.LuaDLL.Lua.lua_pushboolean(L, true);
            return 1;
          }
          catch (Exception ex)
          {
            return XLua.LuaDLL.Lua.luaL_error(L, $"try to set {type?.ToString()}.{prop.Name} throw a exception:{ex?.ToString()},stack:{ex.StackTrace}");
          }
        }
      }
      XLua.LuaDLL.Lua.lua_pushboolean(L, false);
      return 1;
    });
  }

  private static lua_CSFunction genEnumCastFrom(Type type)
  {
    return (lua_CSFunction) (L =>
    {
      try
      {
        return ObjectTranslatorPool.Instance.Find(L).TranslateToEnumToTop(L, type, 1);
      }
      catch (Exception ex)
      {
        return XLua.LuaDLL.Lua.luaL_error(L, $"cast to {type?.ToString()} exception:{ex?.ToString()}");
      }
    });
  }

  internal static IEnumerable<MethodInfo> GetExtensionMethodsOf(Type type_to_be_extend)
  {
    if (InternalGlobals.extensionMethodMap == null)
    {
      List<Type> source = new List<Type>();
      IEnumerator<Type> enumerator = (IEnumerator<Type>) Utils.GetAllTypes().GetEnumerator();
      while (enumerator.MoveNext())
      {
        Type current = enumerator.Current;
        if (current.IsDefined(typeof (ExtensionAttribute), false) && current.IsDefined(typeof (ReflectionUseAttribute), false))
          source.Add(current);
        if (current.IsAbstract() && current.IsSealed())
        {
          foreach (FieldInfo field in current.GetFields(BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
          {
            if (field.IsDefined(typeof (ReflectionUseAttribute), false) && typeof (IEnumerable<Type>).IsAssignableFrom(field.FieldType))
              source.AddRange((field.GetValue((object) null) as IEnumerable<Type>).Where<Type>((Func<Type, bool>) (t => t.IsDefined(typeof (ExtensionAttribute), false))));
          }
          foreach (PropertyInfo property in current.GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic))
          {
            if (property.IsDefined(typeof (ReflectionUseAttribute), false) && typeof (IEnumerable<Type>).IsAssignableFrom(property.PropertyType))
              source.AddRange((property.GetValue((object) null, (object[]) null) as IEnumerable<Type>).Where<Type>((Func<Type, bool>) (t => t.IsDefined(typeof (ExtensionAttribute), false))));
          }
        }
      }
      enumerator.Dispose();
      InternalGlobals.extensionMethodMap = source.SelectMany((Func<Type, IEnumerable<MethodInfo>>) (type => (IEnumerable<MethodInfo>) type.GetMethods(BindingFlags.Static | BindingFlags.Public)), (type, method) => new
      {
        type = type,
        method = method
      }).Where(_param1 => _param1.method.IsDefined(typeof (ExtensionAttribute), false) && Utils.IsSupportedMethod(_param1.method)).GroupBy(_param1 => Utils.getExtendedType(_param1.method), _param1 => _param1.method).ToDictionary<IGrouping<Type, MethodInfo>, Type, IEnumerable<MethodInfo>>((Func<IGrouping<Type, MethodInfo>, Type>) (g => g.Key), (Func<IGrouping<Type, MethodInfo>, IEnumerable<MethodInfo>>) (g => (IEnumerable<MethodInfo>) g));
    }
    IEnumerable<MethodInfo> extensionMethodsOf = (IEnumerable<MethodInfo>) null;
    InternalGlobals.extensionMethodMap.TryGetValue(type_to_be_extend, out extensionMethodsOf);
    return extensionMethodsOf;
  }

  private static void makeReflectionWrap(
    IntPtr L,
    Type type,
    int cls_field,
    int cls_getter,
    int cls_setter,
    int obj_field,
    int obj_getter,
    int obj_setter,
    int obj_meta,
    out lua_CSFunction item_getter,
    out lua_CSFunction item_setter,
    BindingFlags access)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    BindingFlags bindingAttr = BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Static | access;
    FieldInfo[] fields = type.GetFields(bindingAttr);
    EventInfo[] events = type.GetEvents(bindingAttr | BindingFlags.Public | BindingFlags.NonPublic);
    XLua.LuaDLL.Lua.lua_checkstack(L, 2);
    for (int index = 0; index < fields.Length; ++index)
    {
      FieldInfo field = fields[index];
      string fieldName = field.Name;
      if (!field.IsStatic || !field.Name.StartsWith("__Hotfix") && !field.Name.StartsWith("_c__Hotfix") || !typeof (Delegate).IsAssignableFrom(field.FieldType))
      {
        if (((IEnumerable<EventInfo>) events).Any<EventInfo>((Func<EventInfo, bool>) (e => e.Name == fieldName)))
          fieldName = "&" + fieldName;
        if (field.IsStatic && (field.IsInitOnly || field.IsLiteral))
        {
          XLua.LuaDLL.Lua.xlua_pushasciistring(L, fieldName);
          objectTranslator.PushAny(L, field.GetValue((object) null));
          XLua.LuaDLL.Lua.lua_rawset(L, cls_field);
        }
        else
        {
          XLua.LuaDLL.Lua.xlua_pushasciistring(L, fieldName);
          objectTranslator.PushFixCSFunction(L, Utils.genFieldGetter(type, field));
          XLua.LuaDLL.Lua.lua_rawset(L, field.IsStatic ? cls_getter : obj_getter);
          XLua.LuaDLL.Lua.xlua_pushasciistring(L, fieldName);
          objectTranslator.PushFixCSFunction(L, Utils.genFieldSetter(type, field));
          XLua.LuaDLL.Lua.lua_rawset(L, field.IsStatic ? cls_setter : obj_setter);
        }
      }
    }
    foreach (EventInfo eventInfo in type.GetEvents(bindingAttr))
    {
      XLua.LuaDLL.Lua.xlua_pushasciistring(L, eventInfo.Name);
      objectTranslator.PushFixCSFunction(L, objectTranslator.methodWrapsCache.GetEventWrap(type, eventInfo.Name));
      bool flag = eventInfo.GetAddMethod(true) != (MethodInfo) null ? eventInfo.GetAddMethod(true).IsStatic : eventInfo.GetRemoveMethod(true).IsStatic;
      XLua.LuaDLL.Lua.lua_rawset(L, flag ? cls_field : obj_field);
    }
    List<PropertyInfo> propertyInfoList = new List<PropertyInfo>();
    foreach (PropertyInfo property in type.GetProperties(bindingAttr))
    {
      if (property.GetIndexParameters().Length != 0)
        propertyInfoList.Add(property);
    }
    PropertyInfo[] array = propertyInfoList.ToArray();
    item_getter = array.Length != 0 ? Utils.genItemGetter(type, array) : (lua_CSFunction) null;
    item_setter = array.Length != 0 ? Utils.genItemSetter(type, array) : (lua_CSFunction) null;
    MethodInfo[] inner = type.GetMethods(bindingAttr);
    if (access == BindingFlags.NonPublic)
      inner = ((IEnumerable<MethodInfo>) type.GetMethods(bindingAttr | BindingFlags.Public)).Join<MethodInfo, MethodInfo, string, MethodInfo>((IEnumerable<MethodInfo>) inner, (Func<MethodInfo, string>) (p => p.Name), (Func<MethodInfo, string>) (q => q.Name), (Func<MethodInfo, MethodInfo, MethodInfo>) ((p, q) => p)).ToArray<MethodInfo>();
    Dictionary<Utils.MethodKey, List<MemberInfo>> dictionary = new Dictionary<Utils.MethodKey, List<MemberInfo>>();
    for (int index = 0; index < inner.Length; ++index)
    {
      MethodInfo methodInfo = inner[index];
      string name = methodInfo.Name;
      Utils.MethodKey key = new Utils.MethodKey()
      {
        Name = name,
        IsStatic = methodInfo.IsStatic
      };
      List<MemberInfo> memberInfoList;
      if (dictionary.TryGetValue(key, out memberInfoList))
        memberInfoList.Add((MemberInfo) methodInfo);
      else if ((!methodInfo.IsSpecialName || (!(methodInfo.Name == "get_Item") || methodInfo.GetParameters().Length != 1) && (!(methodInfo.Name == "set_Item") || methodInfo.GetParameters().Length != 2) || methodInfo.GetParameters()[0].ParameterType.IsAssignableFrom(typeof (string))) && (!name.StartsWith("add_") && !name.StartsWith("remove_") || !methodInfo.IsSpecialName))
      {
        if (name.StartsWith("op_") && methodInfo.IsSpecialName)
        {
          if (InternalGlobals.supportOp.ContainsKey(name))
          {
            if (memberInfoList == null)
            {
              memberInfoList = new List<MemberInfo>();
              dictionary.Add(key, memberInfoList);
            }
            memberInfoList.Add((MemberInfo) methodInfo);
          }
        }
        else if (name.StartsWith("get_") && methodInfo.IsSpecialName && methodInfo.GetParameters().Length != 1)
        {
          string str = methodInfo.Name.Substring(4);
          XLua.LuaDLL.Lua.xlua_pushasciistring(L, str);
          objectTranslator.PushFixCSFunction(L, new lua_CSFunction(objectTranslator.methodWrapsCache._GenMethodWrap(methodInfo.DeclaringType, str, (IEnumerable<MemberInfo>) new MethodBase[1]
          {
            (MethodBase) methodInfo
          }).Call));
          XLua.LuaDLL.Lua.lua_rawset(L, methodInfo.IsStatic ? cls_getter : obj_getter);
        }
        else if (name.StartsWith("set_") && methodInfo.IsSpecialName && methodInfo.GetParameters().Length != 2)
        {
          string str = methodInfo.Name.Substring(4);
          XLua.LuaDLL.Lua.xlua_pushasciistring(L, str);
          objectTranslator.PushFixCSFunction(L, new lua_CSFunction(objectTranslator.methodWrapsCache._GenMethodWrap(methodInfo.DeclaringType, str, (IEnumerable<MemberInfo>) new MethodBase[1]
          {
            (MethodBase) methodInfo
          }).Call));
          XLua.LuaDLL.Lua.lua_rawset(L, methodInfo.IsStatic ? cls_setter : obj_setter);
        }
        else if (!(name == ".ctor") || !methodInfo.IsConstructor)
        {
          if (memberInfoList == null)
          {
            memberInfoList = new List<MemberInfo>();
            dictionary.Add(key, memberInfoList);
          }
          memberInfoList.Add((MemberInfo) methodInfo);
        }
      }
    }
    IEnumerable<MethodInfo> extensionMethodsOf = Utils.GetExtensionMethodsOf(type);
    if (extensionMethodsOf != null)
    {
      foreach (MethodInfo methodInfo in extensionMethodsOf)
      {
        Utils.MethodKey key = new Utils.MethodKey()
        {
          Name = methodInfo.Name,
          IsStatic = false
        };
        List<MemberInfo> memberInfoList;
        if (dictionary.TryGetValue(key, out memberInfoList))
        {
          memberInfoList.Add((MemberInfo) methodInfo);
        }
        else
        {
          memberInfoList = new List<MemberInfo>()
          {
            (MemberInfo) methodInfo
          };
          dictionary.Add(key, memberInfoList);
        }
      }
    }
    foreach (KeyValuePair<Utils.MethodKey, List<MemberInfo>> keyValuePair in dictionary)
    {
      if (keyValuePair.Key.Name.StartsWith("op_"))
      {
        XLua.LuaDLL.Lua.xlua_pushasciistring(L, InternalGlobals.supportOp[keyValuePair.Key.Name]);
        objectTranslator.PushFixCSFunction(L, new lua_CSFunction(objectTranslator.methodWrapsCache._GenMethodWrap(type, keyValuePair.Key.Name, (IEnumerable<MemberInfo>) keyValuePair.Value.ToArray()).Call));
        XLua.LuaDLL.Lua.lua_rawset(L, obj_meta);
      }
      else
      {
        XLua.LuaDLL.Lua.xlua_pushasciistring(L, keyValuePair.Key.Name);
        objectTranslator.PushFixCSFunction(L, new lua_CSFunction(objectTranslator.methodWrapsCache._GenMethodWrap(type, keyValuePair.Key.Name, (IEnumerable<MemberInfo>) keyValuePair.Value.ToArray()).Call));
        XLua.LuaDLL.Lua.lua_rawset(L, keyValuePair.Key.IsStatic ? cls_field : obj_field);
      }
    }
  }

  public static void loadUpvalue(IntPtr L, Type type, string metafunc, int index)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, metafunc);
    XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
    IntPtr L1 = L;
    Type o = type;
    objectTranslator.Push(L1, (object) o);
    XLua.LuaDLL.Lua.lua_rawget(L, -2);
    XLua.LuaDLL.Lua.lua_remove(L, -2);
    for (int n = 1; n <= index; ++n)
    {
      XLua.LuaDLL.Lua.lua_getupvalue(L, -n, n);
      if (XLua.LuaDLL.Lua.lua_isnil(L, -1))
      {
        XLua.LuaDLL.Lua.lua_pop(L, 1);
        XLua.LuaDLL.Lua.lua_newtable(L);
        XLua.LuaDLL.Lua.lua_pushvalue(L, -1);
        XLua.LuaDLL.Lua.lua_setupvalue(L, -n - 2, n);
      }
    }
    for (int index1 = 0; index1 < index; ++index1)
      XLua.LuaDLL.Lua.lua_remove(L, -2);
  }

  public static void RegisterEnumType(IntPtr L, Type type)
  {
    ObjectTranslator translator = ObjectTranslatorPool.Instance.Find(L);
    foreach (string name in Enum.GetNames(type))
      Utils.RegisterObject(L, translator, -4, name, Enum.Parse(type, name));
  }

  public static void MakePrivateAccessible(IntPtr L, Type type)
  {
    XLua.LuaDLL.Lua.lua_checkstack(L, 20);
    int stackPos = XLua.LuaDLL.Lua.lua_gettop(L);
    XLua.LuaDLL.Lua.luaL_getmetatable(L, type.FullName);
    if (XLua.LuaDLL.Lua.lua_isnil(L, -1))
    {
      XLua.LuaDLL.Lua.lua_settop(L, stackPos);
      throw new Exception("can not find the metatable for " + type?.ToString());
    }
    int obj_meta = XLua.LuaDLL.Lua.lua_gettop(L);
    Utils.LoadCSTable(L, type);
    if (XLua.LuaDLL.Lua.lua_isnil(L, -1))
    {
      XLua.LuaDLL.Lua.lua_settop(L, stackPos);
      throw new Exception("can not find the class for " + type?.ToString());
    }
    int cls_field = XLua.LuaDLL.Lua.lua_gettop(L);
    Utils.loadUpvalue(L, type, "LuaIndexs", 2);
    int obj_getter = XLua.LuaDLL.Lua.lua_gettop(L);
    Utils.loadUpvalue(L, type, "LuaIndexs", 1);
    int obj_field = XLua.LuaDLL.Lua.lua_gettop(L);
    Utils.loadUpvalue(L, type, "LuaNewIndexs", 1);
    int obj_setter = XLua.LuaDLL.Lua.lua_gettop(L);
    Utils.loadUpvalue(L, type, "LuaClassIndexs", 1);
    int cls_getter = XLua.LuaDLL.Lua.lua_gettop(L);
    Utils.loadUpvalue(L, type, "LuaClassNewIndexs", 1);
    int cls_setter = XLua.LuaDLL.Lua.lua_gettop(L);
    Utils.makeReflectionWrap(L, type, cls_field, cls_getter, cls_setter, obj_field, obj_getter, obj_setter, obj_meta, out lua_CSFunction _, out lua_CSFunction _, BindingFlags.NonPublic);
    XLua.LuaDLL.Lua.lua_settop(L, stackPos);
    foreach (Type nestedType in type.GetNestedTypes(BindingFlags.NonPublic))
    {
      if ((nestedType.IsAbstract() || !typeof (Delegate).IsAssignableFrom(nestedType)) && !nestedType.IsGenericTypeDefinition())
      {
        ObjectTranslatorPool.Instance.Find(L).TryDelayWrapLoader(L, nestedType);
        Utils.MakePrivateAccessible(L, nestedType);
      }
    }
  }

  [MonoPInvokeCallback(typeof (lua_CSFunction))]
  internal static int LazyReflectionCall(IntPtr L)
  {
    try
    {
      ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
      Type v;
      objectTranslator.Get<Type>(L, XLua.LuaDLL.Lua.xlua_upvalueindex(1), out v);
      LazyMemberTypes lazyMemberTypes = (LazyMemberTypes) XLua.LuaDLL.Lua.xlua_tointeger(L, XLua.LuaDLL.Lua.xlua_upvalueindex(2));
      string memberName = XLua.LuaDLL.Lua.lua_tostring(L, XLua.LuaDLL.Lua.xlua_upvalueindex(3));
      bool flag = XLua.LuaDLL.Lua.lua_toboolean(L, XLua.LuaDLL.Lua.xlua_upvalueindex(4));
      lua_CSFunction func;
      switch (lazyMemberTypes)
      {
        case LazyMemberTypes.Method:
          MemberInfo[] member = v.GetMember(memberName);
          if (member == null || member.Length == 0)
            return XLua.LuaDLL.Lua.luaL_error(L, $"can not find {memberName} for {v?.ToString()}");
          IEnumerable<MemberInfo> memberInfos = (IEnumerable<MemberInfo>) member;
          if (!flag)
          {
            IEnumerable<MethodInfo> extensionMethodsOf = Utils.GetExtensionMethodsOf(v);
            if (extensionMethodsOf != null)
              memberInfos = memberInfos.Concat<MemberInfo>(extensionMethodsOf.Where<MethodInfo>((Func<MethodInfo, bool>) (m => m.Name == memberName)).Cast<MemberInfo>());
          }
          func = new lua_CSFunction(objectTranslator.methodWrapsCache._GenMethodWrap(v, memberName, (IEnumerable<MemberInfo>) memberInfos.ToArray<MemberInfo>()).Call);
          if (flag)
            Utils.LoadCSTable(L, v);
          else
            Utils.loadUpvalue(L, v, "LuaIndexs", 1);
          if (XLua.LuaDLL.Lua.lua_isnil(L, -1))
            return XLua.LuaDLL.Lua.luaL_error(L, "can not find the meta info for " + v?.ToString());
          break;
        case LazyMemberTypes.FieldGet:
        case LazyMemberTypes.FieldSet:
          FieldInfo field = v.GetField(memberName);
          if (field == (FieldInfo) null)
            return XLua.LuaDLL.Lua.luaL_error(L, $"can not find {memberName} for {v?.ToString()}");
          if (flag)
          {
            if (lazyMemberTypes == LazyMemberTypes.FieldGet)
              Utils.loadUpvalue(L, v, "LuaClassIndexs", 1);
            else
              Utils.loadUpvalue(L, v, "LuaClassNewIndexs", 1);
          }
          else if (lazyMemberTypes == LazyMemberTypes.FieldGet)
            Utils.loadUpvalue(L, v, "LuaIndexs", 2);
          else
            Utils.loadUpvalue(L, v, "LuaNewIndexs", 1);
          func = lazyMemberTypes == LazyMemberTypes.FieldGet ? Utils.genFieldGetter(v, field) : Utils.genFieldSetter(v, field);
          break;
        case LazyMemberTypes.PropertyGet:
        case LazyMemberTypes.PropertySet:
          PropertyInfo property = v.GetProperty(memberName);
          if (property == (PropertyInfo) null)
            return XLua.LuaDLL.Lua.luaL_error(L, $"can not find {memberName} for {v?.ToString()}");
          if (flag)
          {
            if (lazyMemberTypes == LazyMemberTypes.PropertyGet)
              Utils.loadUpvalue(L, v, "LuaClassIndexs", 1);
            else
              Utils.loadUpvalue(L, v, "LuaClassNewIndexs", 1);
          }
          else if (lazyMemberTypes == LazyMemberTypes.PropertyGet)
            Utils.loadUpvalue(L, v, "LuaIndexs", 2);
          else
            Utils.loadUpvalue(L, v, "LuaNewIndexs", 1);
          if (XLua.LuaDLL.Lua.lua_isnil(L, -1))
            return XLua.LuaDLL.Lua.luaL_error(L, "can not find the meta info for " + v?.ToString());
          func = new lua_CSFunction(objectTranslator.methodWrapsCache._GenMethodWrap(property.DeclaringType, property.Name, (IEnumerable<MemberInfo>) new MethodBase[1]
          {
            lazyMemberTypes == LazyMemberTypes.PropertyGet ? (MethodBase) property.GetGetMethod() : (MethodBase) property.GetSetMethod()
          }).Call);
          break;
        case LazyMemberTypes.Event:
          EventInfo eventInfo = v.GetEvent(memberName);
          if (eventInfo == (EventInfo) null)
            return XLua.LuaDLL.Lua.luaL_error(L, $"can not find {memberName} for {v?.ToString()}");
          if (flag)
            Utils.LoadCSTable(L, v);
          else
            Utils.loadUpvalue(L, v, "LuaIndexs", 1);
          if (XLua.LuaDLL.Lua.lua_isnil(L, -1))
            return XLua.LuaDLL.Lua.luaL_error(L, "can not find the meta info for " + v?.ToString());
          func = objectTranslator.methodWrapsCache.GetEventWrap(v, eventInfo.Name);
          break;
        default:
          return XLua.LuaDLL.Lua.luaL_error(L, "unsupport member type" + lazyMemberTypes.ToString());
      }
      XLua.LuaDLL.Lua.xlua_pushasciistring(L, memberName);
      objectTranslator.PushFixCSFunction(L, func);
      XLua.LuaDLL.Lua.lua_rawset(L, -3);
      XLua.LuaDLL.Lua.lua_pop(L, 1);
      return func(L);
    }
    catch (Exception ex)
    {
      return XLua.LuaDLL.Lua.luaL_error(L, "c# exception in LazyReflectionCall:" + ex?.ToString());
    }
  }

  public static void ReflectionWrap(IntPtr L, Type type, bool privateAccessible)
  {
    XLua.LuaDLL.Lua.lua_checkstack(L, 20);
    XLua.LuaDLL.Lua.lua_gettop(L);
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    XLua.LuaDLL.Lua.luaL_getmetatable(L, type.FullName);
    if (XLua.LuaDLL.Lua.lua_isnil(L, -1))
    {
      XLua.LuaDLL.Lua.lua_pop(L, 1);
      XLua.LuaDLL.Lua.luaL_newmetatable(L, type.FullName);
    }
    XLua.LuaDLL.Lua.lua_pushlightuserdata(L, XLua.LuaDLL.Lua.xlua_tag());
    XLua.LuaDLL.Lua.lua_pushnumber(L, 1.0);
    XLua.LuaDLL.Lua.lua_rawset(L, -3);
    int num1 = XLua.LuaDLL.Lua.lua_gettop(L);
    XLua.LuaDLL.Lua.lua_newtable(L);
    int stackPos = XLua.LuaDLL.Lua.lua_gettop(L);
    XLua.LuaDLL.Lua.lua_newtable(L);
    int num2 = XLua.LuaDLL.Lua.lua_gettop(L);
    XLua.LuaDLL.Lua.lua_newtable(L);
    int num3 = XLua.LuaDLL.Lua.lua_gettop(L);
    XLua.LuaDLL.Lua.lua_newtable(L);
    int num4 = XLua.LuaDLL.Lua.lua_gettop(L);
    XLua.LuaDLL.Lua.lua_newtable(L);
    int num5 = XLua.LuaDLL.Lua.lua_gettop(L);
    Utils.SetCSTable(L, type, num5);
    XLua.LuaDLL.Lua.lua_newtable(L);
    int num6 = XLua.LuaDLL.Lua.lua_gettop(L);
    XLua.LuaDLL.Lua.lua_newtable(L);
    int num7 = XLua.LuaDLL.Lua.lua_gettop(L);
    lua_CSFunction item_getter;
    lua_CSFunction item_setter;
    Utils.makeReflectionWrap(L, type, num5, num6, num7, num2, num3, num4, num1, out item_getter, out item_setter, privateAccessible ? BindingFlags.Public | BindingFlags.NonPublic : BindingFlags.Public);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__gc");
    XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, objectTranslator.metaFunctions.GcMeta);
    XLua.LuaDLL.Lua.lua_rawset(L, num1);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__tostring");
    XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, objectTranslator.metaFunctions.ToStringMeta);
    XLua.LuaDLL.Lua.lua_rawset(L, num1);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__index");
    XLua.LuaDLL.Lua.lua_pushvalue(L, num2);
    XLua.LuaDLL.Lua.lua_pushvalue(L, num3);
    objectTranslator.PushFixCSFunction(L, item_getter);
    objectTranslator.PushAny(L, (object) type.BaseType());
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaIndexs");
    XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
    XLua.LuaDLL.Lua.lua_pushnil(L);
    XLua.LuaDLL.Lua.gen_obj_indexer(L);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaIndexs");
    XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
    objectTranslator.Push(L, (object) type);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -3);
    XLua.LuaDLL.Lua.lua_rawset(L, -3);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    XLua.LuaDLL.Lua.lua_rawset(L, num1);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__newindex");
    XLua.LuaDLL.Lua.lua_pushvalue(L, num4);
    objectTranslator.PushFixCSFunction(L, item_setter);
    objectTranslator.Push(L, (object) type.BaseType());
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaNewIndexs");
    XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
    XLua.LuaDLL.Lua.lua_pushnil(L);
    XLua.LuaDLL.Lua.gen_obj_newindexer(L);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaNewIndexs");
    XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
    objectTranslator.Push(L, (object) type);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -3);
    XLua.LuaDLL.Lua.lua_rawset(L, -3);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    XLua.LuaDLL.Lua.lua_rawset(L, num1);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "UnderlyingSystemType");
    objectTranslator.PushAny(L, (object) type);
    XLua.LuaDLL.Lua.lua_rawset(L, num5);
    if (type != (Type) null && type.IsEnum())
    {
      XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__CastFrom");
      objectTranslator.PushFixCSFunction(L, Utils.genEnumCastFrom(type));
      XLua.LuaDLL.Lua.lua_rawset(L, num5);
    }
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__index");
    XLua.LuaDLL.Lua.lua_pushvalue(L, num6);
    XLua.LuaDLL.Lua.lua_pushvalue(L, num5);
    objectTranslator.Push(L, (object) type.BaseType());
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaClassIndexs");
    XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
    XLua.LuaDLL.Lua.gen_cls_indexer(L);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaClassIndexs");
    XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
    objectTranslator.Push(L, (object) type);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -3);
    XLua.LuaDLL.Lua.lua_rawset(L, -3);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    XLua.LuaDLL.Lua.lua_rawset(L, stackPos);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__newindex");
    XLua.LuaDLL.Lua.lua_pushvalue(L, num7);
    objectTranslator.Push(L, (object) type.BaseType());
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaClassNewIndexs");
    XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
    XLua.LuaDLL.Lua.gen_cls_newindexer(L);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaClassNewIndexs");
    XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
    objectTranslator.Push(L, (object) type);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -3);
    XLua.LuaDLL.Lua.lua_rawset(L, -3);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    XLua.LuaDLL.Lua.lua_rawset(L, stackPos);
    lua_CSFunction func = (typeof (Delegate).IsAssignableFrom(type) ? objectTranslator.metaFunctions.DelegateCtor : objectTranslator.methodWrapsCache.GetConstructorWrap(type)) ?? (lua_CSFunction) (LL => XLua.LuaDLL.Lua.luaL_error(LL, "No constructor for " + type?.ToString()));
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__call");
    objectTranslator.PushFixCSFunction(L, func);
    XLua.LuaDLL.Lua.lua_rawset(L, stackPos);
    XLua.LuaDLL.Lua.lua_pushvalue(L, stackPos);
    XLua.LuaDLL.Lua.lua_setmetatable(L, num5);
    XLua.LuaDLL.Lua.lua_pop(L, 8);
  }

  public static void BeginObjectRegister(
    Type type,
    IntPtr L,
    ObjectTranslator translator,
    int meta_count,
    int method_count,
    int getter_count,
    int setter_count,
    int type_id = -1)
  {
    if (type == (Type) null)
    {
      if (type_id == -1)
        throw new Exception("Fatal: must provide a type of type_id");
      XLua.LuaDLL.Lua.xlua_rawgeti(L, LuaIndexes.LUA_REGISTRYINDEX, (long) type_id);
    }
    else
    {
      XLua.LuaDLL.Lua.luaL_getmetatable(L, type.FullName);
      if (XLua.LuaDLL.Lua.lua_isnil(L, -1))
      {
        XLua.LuaDLL.Lua.lua_pop(L, 1);
        XLua.LuaDLL.Lua.luaL_newmetatable(L, type.FullName);
      }
    }
    XLua.LuaDLL.Lua.lua_pushlightuserdata(L, XLua.LuaDLL.Lua.xlua_tag());
    XLua.LuaDLL.Lua.lua_pushnumber(L, 1.0);
    XLua.LuaDLL.Lua.lua_rawset(L, -3);
    if ((type == (Type) null || !translator.HasCustomOp(type)) && type != typeof (Decimal))
    {
      XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__gc");
      XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, translator.metaFunctions.GcMeta);
      XLua.LuaDLL.Lua.lua_rawset(L, -3);
    }
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__tostring");
    XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, translator.metaFunctions.ToStringMeta);
    XLua.LuaDLL.Lua.lua_rawset(L, -3);
    if (method_count == 0)
      XLua.LuaDLL.Lua.lua_pushnil(L);
    else
      XLua.LuaDLL.Lua.lua_createtable(L, 0, method_count);
    if (getter_count == 0)
      XLua.LuaDLL.Lua.lua_pushnil(L);
    else
      XLua.LuaDLL.Lua.lua_createtable(L, 0, getter_count);
    if (setter_count == 0)
      XLua.LuaDLL.Lua.lua_pushnil(L);
    else
      XLua.LuaDLL.Lua.lua_createtable(L, 0, setter_count);
  }

  private static int abs_idx(int top, int idx) => idx <= 0 ? top + idx + 1 : idx;

  public static void EndObjectRegister(
    Type type,
    IntPtr L,
    ObjectTranslator translator,
    lua_CSFunction csIndexer,
    lua_CSFunction csNewIndexer,
    Type base_type,
    lua_CSFunction arrayIndexer,
    lua_CSFunction arrayNewIndexer)
  {
    int top = XLua.LuaDLL.Lua.lua_gettop(L);
    int stackPos1 = Utils.abs_idx(top, -4);
    int stackPos2 = Utils.abs_idx(top, -3);
    int stackPos3 = Utils.abs_idx(top, -2);
    int stackPos4 = Utils.abs_idx(top, -1);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__index");
    XLua.LuaDLL.Lua.lua_pushvalue(L, stackPos2);
    XLua.LuaDLL.Lua.lua_pushvalue(L, stackPos3);
    if (csIndexer == null)
      XLua.LuaDLL.Lua.lua_pushnil(L);
    else
      XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, csIndexer);
    translator.Push(L, type == (Type) null ? (object) base_type : (object) type.BaseType());
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaIndexs");
    XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
    if (arrayIndexer == null)
      XLua.LuaDLL.Lua.lua_pushnil(L);
    else
      XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, arrayIndexer);
    XLua.LuaDLL.Lua.gen_obj_indexer(L);
    if (type != (Type) null)
    {
      XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaIndexs");
      XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
      translator.Push(L, (object) type);
      XLua.LuaDLL.Lua.lua_pushvalue(L, -3);
      XLua.LuaDLL.Lua.lua_rawset(L, -3);
      XLua.LuaDLL.Lua.lua_pop(L, 1);
    }
    XLua.LuaDLL.Lua.lua_rawset(L, stackPos1);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__newindex");
    XLua.LuaDLL.Lua.lua_pushvalue(L, stackPos4);
    if (csNewIndexer == null)
      XLua.LuaDLL.Lua.lua_pushnil(L);
    else
      XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, csNewIndexer);
    translator.Push(L, type == (Type) null ? (object) base_type : (object) type.BaseType());
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaNewIndexs");
    XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
    if (arrayNewIndexer == null)
      XLua.LuaDLL.Lua.lua_pushnil(L);
    else
      XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, arrayNewIndexer);
    XLua.LuaDLL.Lua.gen_obj_newindexer(L);
    if (type != (Type) null)
    {
      XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaNewIndexs");
      XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
      translator.Push(L, (object) type);
      XLua.LuaDLL.Lua.lua_pushvalue(L, -3);
      XLua.LuaDLL.Lua.lua_rawset(L, -3);
      XLua.LuaDLL.Lua.lua_pop(L, 1);
    }
    XLua.LuaDLL.Lua.lua_rawset(L, stackPos1);
    XLua.LuaDLL.Lua.lua_pop(L, 4);
  }

  public static void RegisterFunc(IntPtr L, int idx, string name, lua_CSFunction func)
  {
    idx = Utils.abs_idx(XLua.LuaDLL.Lua.lua_gettop(L), idx);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, name);
    XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, func);
    XLua.LuaDLL.Lua.lua_rawset(L, idx);
  }

  public static void RegisterLazyFunc(
    IntPtr L,
    int idx,
    string name,
    Type type,
    LazyMemberTypes memberType,
    bool isStatic)
  {
    idx = Utils.abs_idx(XLua.LuaDLL.Lua.lua_gettop(L), idx);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, name);
    ObjectTranslatorPool.Instance.Find(L).PushAny(L, (object) type);
    XLua.LuaDLL.Lua.xlua_pushinteger(L, (int) memberType);
    XLua.LuaDLL.Lua.lua_pushstring(L, name);
    XLua.LuaDLL.Lua.lua_pushboolean(L, isStatic);
    XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, InternalGlobals.LazyReflectionWrap, 4);
    XLua.LuaDLL.Lua.lua_rawset(L, idx);
  }

  public static void RegisterObject(
    IntPtr L,
    ObjectTranslator translator,
    int idx,
    string name,
    object obj)
  {
    idx = Utils.abs_idx(XLua.LuaDLL.Lua.lua_gettop(L), idx);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, name);
    translator.PushAny(L, obj);
    XLua.LuaDLL.Lua.lua_rawset(L, idx);
  }

  public static void BeginClassRegister(
    Type type,
    IntPtr L,
    lua_CSFunction creator,
    int class_field_count,
    int static_getter_count,
    int static_setter_count)
  {
    ObjectTranslator objectTranslator = ObjectTranslatorPool.Instance.Find(L);
    XLua.LuaDLL.Lua.lua_createtable(L, 0, class_field_count);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "UnderlyingSystemType");
    IntPtr L1 = L;
    Type o = type;
    objectTranslator.PushAny(L1, (object) o);
    XLua.LuaDLL.Lua.lua_rawset(L, -3);
    int num = XLua.LuaDLL.Lua.lua_gettop(L);
    Utils.SetCSTable(L, type, num);
    XLua.LuaDLL.Lua.lua_createtable(L, 0, 3);
    int stackPos = XLua.LuaDLL.Lua.lua_gettop(L);
    if (creator != null)
    {
      XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__call");
      XLua.LuaDLL.Lua.lua_pushstdcallcfunction(L, creator);
      XLua.LuaDLL.Lua.lua_rawset(L, -3);
    }
    if (static_getter_count == 0)
      XLua.LuaDLL.Lua.lua_pushnil(L);
    else
      XLua.LuaDLL.Lua.lua_createtable(L, 0, static_getter_count);
    if (static_setter_count == 0)
      XLua.LuaDLL.Lua.lua_pushnil(L);
    else
      XLua.LuaDLL.Lua.lua_createtable(L, 0, static_setter_count);
    XLua.LuaDLL.Lua.lua_pushvalue(L, stackPos);
    XLua.LuaDLL.Lua.lua_setmetatable(L, num);
  }

  public static void EndClassRegister(Type type, IntPtr L, ObjectTranslator translator)
  {
    int top = XLua.LuaDLL.Lua.lua_gettop(L);
    int stackPos1 = Utils.abs_idx(top, -4);
    int stackPos2 = Utils.abs_idx(top, -2);
    int stackPos3 = Utils.abs_idx(top, -1);
    int stackPos4 = Utils.abs_idx(top, -3);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__index");
    XLua.LuaDLL.Lua.lua_pushvalue(L, stackPos2);
    XLua.LuaDLL.Lua.lua_pushvalue(L, stackPos1);
    translator.Push(L, (object) type.BaseType());
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaClassIndexs");
    XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
    XLua.LuaDLL.Lua.gen_cls_indexer(L);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaClassIndexs");
    XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
    translator.Push(L, (object) type);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -3);
    XLua.LuaDLL.Lua.lua_rawset(L, -3);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    XLua.LuaDLL.Lua.lua_rawset(L, stackPos4);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "__newindex");
    XLua.LuaDLL.Lua.lua_pushvalue(L, stackPos3);
    translator.Push(L, (object) type.BaseType());
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaClassNewIndexs");
    XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
    XLua.LuaDLL.Lua.gen_cls_newindexer(L);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "LuaClassNewIndexs");
    XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
    translator.Push(L, (object) type);
    XLua.LuaDLL.Lua.lua_pushvalue(L, -3);
    XLua.LuaDLL.Lua.lua_rawset(L, -3);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    XLua.LuaDLL.Lua.lua_rawset(L, stackPos4);
    XLua.LuaDLL.Lua.lua_pop(L, 4);
  }

  private static List<string> getPathOfType(Type type)
  {
    List<string> pathOfType = new List<string>();
    if (type.Namespace != null)
      pathOfType.AddRange((IEnumerable<string>) type.Namespace.Split('.'));
    string str = type.ToString().Substring(type.Namespace == null ? 0 : type.Namespace.Length + 1);
    if (type.IsNested)
      pathOfType.AddRange((IEnumerable<string>) str.Split('+'));
    else
      pathOfType.Add(str);
    return pathOfType;
  }

  public static void LoadCSTable(IntPtr L, Type type)
  {
    int stackPos = XLua.LuaDLL.Lua.lua_gettop(L);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "xlua_csharp_namespace");
    XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
    List<string> pathOfType = Utils.getPathOfType(type);
    for (int index = 0; index < pathOfType.Count; ++index)
    {
      XLua.LuaDLL.Lua.xlua_pushasciistring(L, pathOfType[index]);
      if (XLua.LuaDLL.Lua.xlua_pgettable(L, -2) != 0)
      {
        XLua.LuaDLL.Lua.lua_settop(L, stackPos);
        XLua.LuaDLL.Lua.lua_pushnil(L);
        break;
      }
      if (!XLua.LuaDLL.Lua.lua_istable(L, -1) && index < pathOfType.Count - 1)
      {
        XLua.LuaDLL.Lua.lua_settop(L, stackPos);
        XLua.LuaDLL.Lua.lua_pushnil(L);
        break;
      }
      XLua.LuaDLL.Lua.lua_remove(L, -2);
    }
  }

  public static void SetCSTable(IntPtr L, Type type, int cls_table)
  {
    int num = XLua.LuaDLL.Lua.lua_gettop(L);
    cls_table = Utils.abs_idx(num, cls_table);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "xlua_csharp_namespace");
    XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
    List<string> pathOfType = Utils.getPathOfType(type);
    for (int index = 0; index < pathOfType.Count - 1; ++index)
    {
      XLua.LuaDLL.Lua.xlua_pushasciistring(L, pathOfType[index]);
      if (XLua.LuaDLL.Lua.xlua_pgettable(L, -2) != 0)
      {
        string str = XLua.LuaDLL.Lua.lua_tostring(L, -1);
        XLua.LuaDLL.Lua.lua_settop(L, num);
        throw new Exception($"SetCSTable for [{type?.ToString()}] error: {str}");
      }
      if (XLua.LuaDLL.Lua.lua_isnil(L, -1))
      {
        XLua.LuaDLL.Lua.lua_pop(L, 1);
        XLua.LuaDLL.Lua.lua_createtable(L, 0, 0);
        XLua.LuaDLL.Lua.xlua_pushasciistring(L, pathOfType[index]);
        XLua.LuaDLL.Lua.lua_pushvalue(L, -2);
        XLua.LuaDLL.Lua.lua_rawset(L, -4);
      }
      else if (!XLua.LuaDLL.Lua.lua_istable(L, -1))
      {
        XLua.LuaDLL.Lua.lua_settop(L, num);
        throw new Exception($"SetCSTable for [{type?.ToString()}] error: ancestors is not a table!");
      }
      XLua.LuaDLL.Lua.lua_remove(L, -2);
    }
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, pathOfType[pathOfType.Count - 1]);
    XLua.LuaDLL.Lua.lua_pushvalue(L, cls_table);
    XLua.LuaDLL.Lua.lua_rawset(L, -3);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
    XLua.LuaDLL.Lua.xlua_pushasciistring(L, "xlua_csharp_namespace");
    XLua.LuaDLL.Lua.lua_rawget(L, LuaIndexes.LUA_REGISTRYINDEX);
    ObjectTranslatorPool.Instance.Find(L).PushAny(L, (object) type);
    XLua.LuaDLL.Lua.lua_pushvalue(L, cls_table);
    XLua.LuaDLL.Lua.lua_rawset(L, -3);
    XLua.LuaDLL.Lua.lua_pop(L, 1);
  }

  public static bool IsParamsMatch(MethodInfo delegateMethod, MethodInfo bridgeMethod)
  {
    if (delegateMethod == (MethodInfo) null || bridgeMethod == (MethodInfo) null || delegateMethod.ReturnType != bridgeMethod.ReturnType)
      return false;
    ParameterInfo[] parameters1 = delegateMethod.GetParameters();
    ParameterInfo[] parameters2 = bridgeMethod.GetParameters();
    if (parameters1.Length != parameters2.Length)
      return false;
    for (int index = 0; index < parameters1.Length; ++index)
    {
      if (parameters1[index].ParameterType != parameters2[index].ParameterType || parameters1[index].IsOut != parameters2[index].IsOut)
        return false;
    }
    int index1 = parameters1.Length - 1;
    return index1 < 0 || parameters1[index1].IsDefined(typeof (ParamArrayAttribute), false) == parameters2[index1].IsDefined(typeof (ParamArrayAttribute), false);
  }

  public static bool IsSupportedMethod(MethodInfo method)
  {
    if (!method.ContainsGenericParameters)
      return true;
    ParameterInfo[] parameters = method.GetParameters();
    Type returnType = method.ReturnType;
    bool flag1 = false;
    bool flag2 = !returnType.IsGenericParameter;
    for (int index = 0; index < parameters.Length; ++index)
    {
      Type parameterType = parameters[index].ParameterType;
      if (parameterType.IsGenericParameter)
      {
        Type[] parameterConstraints = parameterType.GetGenericParameterConstraints();
        if (parameterConstraints.Length == 0)
          return false;
        foreach (Type type in parameterConstraints)
        {
          if (!type.IsClass() || type == typeof (ValueType))
            return false;
        }
        flag1 = true;
        if (!flag2 && parameterType == returnType)
          flag2 = true;
      }
    }
    return flag1 & flag2;
  }

  public static MethodInfo MakeGenericMethodWithConstraints(MethodInfo method)
  {
    try
    {
      Type[] genericArguments = method.GetGenericArguments();
      Type[] typeArray = new Type[genericArguments.Length];
      for (int index = 0; index < genericArguments.Length; ++index)
      {
        Type[] parameterConstraints = genericArguments[index].GetGenericParameterConstraints();
        typeArray[index] = parameterConstraints[0];
      }
      return method.MakeGenericMethod(typeArray);
    }
    catch (Exception ex)
    {
      return (MethodInfo) null;
    }
  }

  private static Type getExtendedType(MethodInfo method)
  {
    Type parameterType = method.GetParameters()[0].ParameterType;
    if (!parameterType.IsGenericParameter)
      return parameterType;
    Type[] parameterConstraints = parameterType.GetGenericParameterConstraints();
    Type type = parameterConstraints.Length != 0 ? parameterConstraints[0] : throw new InvalidOperationException();
    return type.IsClass() ? type : throw new InvalidOperationException();
  }

  public static bool IsStaticPInvokeCSFunction(lua_CSFunction csFunction)
  {
    return csFunction.Method.IsStatic && Attribute.IsDefined((MemberInfo) csFunction.Method, typeof (MonoPInvokeCallbackAttribute));
  }

  public static bool IsPublic(Type type)
  {
    if (type.IsNested)
      return type.IsNestedPublic() && Utils.IsPublic(type.DeclaringType);
    if (type.IsGenericType())
    {
      foreach (Type genericArgument in type.GetGenericArguments())
      {
        if (!Utils.IsPublic(genericArgument))
          return false;
      }
    }
    return type.IsPublic();
  }

  private struct MethodKey
  {
    public string Name;
    public bool IsStatic;
  }
}
