// Decompiled with JetBrains decompiler
// Type: XLua.ObjectCasters
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using XLua.LuaDLL;

#nullable disable
namespace XLua;

public class ObjectCasters
{
  private Dictionary<Type, ObjectCast> castersMap = new Dictionary<Type, ObjectCast>();
  private ObjectTranslator translator;

  public ObjectCasters(ObjectTranslator translator)
  {
    this.translator = translator;
    this.castersMap[typeof (char)] = new ObjectCast(ObjectCasters.charCaster);
    this.castersMap[typeof (sbyte)] = new ObjectCast(ObjectCasters.sbyteCaster);
    this.castersMap[typeof (byte)] = new ObjectCast(ObjectCasters.byteCaster);
    this.castersMap[typeof (short)] = new ObjectCast(ObjectCasters.shortCaster);
    this.castersMap[typeof (ushort)] = new ObjectCast(ObjectCasters.ushortCaster);
    this.castersMap[typeof (int)] = new ObjectCast(ObjectCasters.intCaster);
    this.castersMap[typeof (uint)] = new ObjectCast(ObjectCasters.uintCaster);
    this.castersMap[typeof (long)] = new ObjectCast(ObjectCasters.longCaster);
    this.castersMap[typeof (ulong)] = new ObjectCast(ObjectCasters.ulongCaster);
    this.castersMap[typeof (double)] = new ObjectCast(ObjectCasters.getDouble);
    this.castersMap[typeof (float)] = new ObjectCast(ObjectCasters.floatCaster);
    this.castersMap[typeof (Decimal)] = new ObjectCast(this.decimalCaster);
    this.castersMap[typeof (bool)] = new ObjectCast(ObjectCasters.getBoolean);
    this.castersMap[typeof (string)] = new ObjectCast(ObjectCasters.getString);
    this.castersMap[typeof (object)] = new ObjectCast(this.getObject);
    this.castersMap[typeof (byte[])] = new ObjectCast(this.getBytes);
    this.castersMap[typeof (IntPtr)] = new ObjectCast(this.getIntptr);
    this.castersMap[typeof (LuaTable)] = new ObjectCast(this.getLuaTable);
    this.castersMap[typeof (LuaFunction)] = new ObjectCast(this.getLuaFunction);
  }

  private static object charCaster(IntPtr L, int idx, object target)
  {
    return (object) (char) Lua.xlua_tointeger(L, idx);
  }

  private static object sbyteCaster(IntPtr L, int idx, object target)
  {
    return (object) (sbyte) Lua.xlua_tointeger(L, idx);
  }

  private static object byteCaster(IntPtr L, int idx, object target)
  {
    return (object) (byte) Lua.xlua_tointeger(L, idx);
  }

  private static object shortCaster(IntPtr L, int idx, object target)
  {
    return (object) (short) Lua.xlua_tointeger(L, idx);
  }

  private static object ushortCaster(IntPtr L, int idx, object target)
  {
    return (object) (ushort) Lua.xlua_tointeger(L, idx);
  }

  private static object intCaster(IntPtr L, int idx, object target)
  {
    return (object) Lua.xlua_tointeger(L, idx);
  }

  private static object uintCaster(IntPtr L, int idx, object target)
  {
    return (object) Lua.xlua_touint(L, idx);
  }

  private static object longCaster(IntPtr L, int idx, object target)
  {
    return (object) Lua.lua_toint64(L, idx);
  }

  private static object ulongCaster(IntPtr L, int idx, object target)
  {
    return (object) Lua.lua_touint64(L, idx);
  }

  private static object getDouble(IntPtr L, int idx, object target)
  {
    return (object) Lua.lua_tonumber(L, idx);
  }

  private static object floatCaster(IntPtr L, int idx, object target)
  {
    return (object) (float) Lua.lua_tonumber(L, idx);
  }

  private object decimalCaster(IntPtr L, int idx, object target)
  {
    Decimal val;
    this.translator.Get(L, idx, out val);
    return (object) val;
  }

  private static object getBoolean(IntPtr L, int idx, object target)
  {
    return (object) Lua.lua_toboolean(L, idx);
  }

  private static object getString(IntPtr L, int idx, object target)
  {
    return (object) Lua.lua_tostring(L, idx);
  }

  private object getBytes(IntPtr L, int idx, object target)
  {
    return Lua.lua_type(L, idx) != LuaTypes.LUA_TSTRING ? (object) (this.translator.SafeGetCSObj(L, idx) as byte[]) : (object) Lua.lua_tobytes(L, idx);
  }

  private object getIntptr(IntPtr L, int idx, object target) => (object) Lua.lua_touserdata(L, idx);

  private object getObject(IntPtr L, int idx, object target)
  {
    switch (Lua.lua_type(L, idx))
    {
      case LuaTypes.LUA_TBOOLEAN:
        return (object) Lua.lua_toboolean(L, idx);
      case LuaTypes.LUA_TNUMBER:
        if (Lua.lua_isint64(L, idx))
          return (object) Lua.lua_toint64(L, idx);
        return Lua.lua_isinteger(L, idx) ? (object) Lua.xlua_tointeger(L, idx) : (object) Lua.lua_tonumber(L, idx);
      case LuaTypes.LUA_TSTRING:
        return (object) Lua.lua_tostring(L, idx);
      case LuaTypes.LUA_TTABLE:
        return this.getLuaTable(L, idx, (object) null);
      case LuaTypes.LUA_TFUNCTION:
        return this.getLuaFunction(L, idx, (object) null);
      case LuaTypes.LUA_TUSERDATA:
        if (Lua.lua_isint64(L, idx))
          return (object) Lua.lua_toint64(L, idx);
        if (Lua.lua_isuint64(L, idx))
          return (object) Lua.lua_touint64(L, idx);
        object csObj = this.translator.SafeGetCSObj(L, idx);
        return !(csObj is RawObject) ? csObj : (csObj as RawObject).Target;
      default:
        return (object) null;
    }
  }

  private object getLuaTable(IntPtr L, int idx, object target)
  {
    if (Lua.lua_type(L, idx) == LuaTypes.LUA_TUSERDATA)
    {
      object csObj = this.translator.SafeGetCSObj(L, idx);
      return csObj == null || !(csObj is LuaTable) ? (object) null : csObj;
    }
    if (!Lua.lua_istable(L, idx))
      return (object) null;
    Lua.lua_pushvalue(L, idx);
    return (object) new LuaTable(Lua.luaL_ref(L), this.translator.luaEnv);
  }

  private object getLuaFunction(IntPtr L, int idx, object target)
  {
    if (Lua.lua_type(L, idx) == LuaTypes.LUA_TUSERDATA)
    {
      object csObj = this.translator.SafeGetCSObj(L, idx);
      return csObj == null || !(csObj is LuaFunction) ? (object) null : csObj;
    }
    if (!Lua.lua_isfunction(L, idx))
      return (object) null;
    Lua.lua_pushvalue(L, idx);
    return (object) new LuaFunction(Lua.luaL_ref(L), this.translator.luaEnv);
  }

  public void AddCaster(Type type, ObjectCast oc) => this.castersMap[type] = oc;

  private ObjectCast genCaster(Type type)
  {
    ObjectCast fixTypeGetter = (ObjectCast) ((L, idx, target) =>
    {
      if (Lua.lua_type(L, idx) != LuaTypes.LUA_TUSERDATA)
        return (object) null;
      object csObj = this.translator.SafeGetCSObj(L, idx);
      return csObj == null || !type.IsAssignableFrom(csObj.GetType()) ? (object) null : csObj;
    });
    if (typeof (Delegate).IsAssignableFrom(type))
      return (ObjectCast) ((L, idx, target) =>
      {
        object obj = fixTypeGetter(L, idx, target);
        if (obj != null)
          return obj;
        return !Lua.lua_isfunction(L, idx) ? (object) null : this.translator.CreateDelegateBridge(L, type, idx);
      });
    if (typeof (DelegateBridgeBase).IsAssignableFrom(type))
      return (ObjectCast) ((L, idx, target) =>
      {
        object obj = fixTypeGetter(L, idx, target);
        if (obj != null)
          return obj;
        return !Lua.lua_isfunction(L, idx) ? (object) null : this.translator.CreateDelegateBridge(L, (Type) null, idx);
      });
    if (type.IsInterface())
      return (ObjectCast) ((L, idx, target) =>
      {
        object obj = fixTypeGetter(L, idx, target);
        if (obj != null)
          return obj;
        return !Lua.lua_istable(L, idx) ? (object) null : this.translator.CreateInterfaceBridge(L, type, idx);
      });
    if (type.IsEnum())
      return (ObjectCast) ((L, idx, target) =>
      {
        object obj = fixTypeGetter(L, idx, target);
        if (obj != null)
          return obj;
        switch (Lua.lua_type(L, idx))
        {
          case LuaTypes.LUA_TNUMBER:
            return Enum.ToObject(type, Lua.xlua_tointeger(L, idx));
          case LuaTypes.LUA_TSTRING:
            return Enum.Parse(type, Lua.lua_tostring(L, idx));
          default:
            throw new InvalidCastException("invalid value for enum " + type?.ToString());
        }
      });
    if (type.IsArray)
      return (ObjectCast) ((L, idx, target) =>
      {
        object obj = fixTypeGetter(L, idx, target);
        if (obj != null)
          return obj;
        if (!Lua.lua_istable(L, idx))
          return (object) null;
        uint length = Lua.xlua_objlen(L, idx);
        int num = Lua.lua_gettop(L);
        idx = idx > 0 ? idx : Lua.lua_gettop(L) + idx + 1;
        Type elementType = type.GetElementType();
        ObjectCast caster = this.GetCaster(elementType);
        Array array = target == null ? Array.CreateInstance(elementType, (int) length) : target as Array;
        if (!Lua.lua_checkstack(L, 1))
          throw new Exception("stack overflow while cast to Array");
        for (int index = 0; (long) index < (long) length; ++index)
        {
          Lua.lua_pushnumber(L, (double) (index + 1));
          Lua.lua_rawget(L, idx);
          if (elementType.IsPrimitive())
          {
            if (!StaticLuaCallbacks.TryPrimitiveArraySet(type, L, (object) array, index, num + 1))
              array.SetValue(caster(L, num + 1, (object) null), index);
          }
          else if (InternalGlobals.genTryArraySetPtr == null || !InternalGlobals.genTryArraySetPtr(type, L, this.translator, (object) array, index, num + 1))
            array.SetValue(caster(L, num + 1, (object) null), index);
          Lua.lua_pop(L, 1);
        }
        return (object) array;
      });
    if (typeof (IList).IsAssignableFrom(type) && type.IsGenericType())
    {
      Type elementType = type.GetGenericArguments()[0];
      ObjectCast elementCaster = this.GetCaster(elementType);
      return (ObjectCast) ((L, idx, target) =>
      {
        object obj1 = fixTypeGetter(L, idx, target);
        if (obj1 != null)
          return obj1;
        if (!Lua.lua_istable(L, idx))
          return (object) null;
        object obj2 = target == null ? Activator.CreateInstance(type) : target;
        int num1 = Lua.lua_gettop(L);
        idx = idx > 0 ? idx : Lua.lua_gettop(L) + idx + 1;
        IList list = obj2 as IList;
        uint num2 = Lua.xlua_objlen(L, idx);
        if (!Lua.lua_checkstack(L, 1))
          throw new Exception("stack overflow while cast to IList");
        for (int index = 0; (long) index < (long) num2; ++index)
        {
          Lua.lua_pushnumber(L, (double) (index + 1));
          Lua.lua_rawget(L, idx);
          if (index < list.Count && target != null)
          {
            if (this.translator.Assignable(L, num1 + 1, elementType))
              list[index] = elementCaster(L, num1 + 1, list[index]);
          }
          else if (this.translator.Assignable(L, num1 + 1, elementType))
            list.Add(elementCaster(L, num1 + 1, (object) null));
          Lua.lua_pop(L, 1);
        }
        return obj2;
      });
    }
    if (typeof (IDictionary).IsAssignableFrom(type) && type.IsGenericType())
    {
      Type keyType = type.GetGenericArguments()[0];
      ObjectCast keyCaster = this.GetCaster(keyType);
      Type valueType = type.GetGenericArguments()[1];
      ObjectCast valueCaster = this.GetCaster(valueType);
      return (ObjectCast) ((L, idx, target) =>
      {
        object obj = fixTypeGetter(L, idx, target);
        if (obj != null)
          return obj;
        if (!Lua.lua_istable(L, idx))
          return (object) null;
        IDictionary dictionary = (target == null ? Activator.CreateInstance(type) : target) as IDictionary;
        int num = Lua.lua_gettop(L);
        idx = idx > 0 ? idx : Lua.lua_gettop(L) + idx + 1;
        Lua.lua_pushnil(L);
        if (!Lua.lua_checkstack(L, 1))
          throw new Exception("stack overflow while cast to IDictionary");
        while (Lua.lua_next(L, idx) != 0)
        {
          if (this.translator.Assignable(L, num + 1, keyType) && this.translator.Assignable(L, num + 2, valueType))
          {
            object key = keyCaster(L, num + 1, (object) null);
            dictionary[key] = valueCaster(L, num + 2, !dictionary.Contains(key) ? (object) null : dictionary[key]);
          }
          Lua.lua_pop(L, 1);
        }
        return (object) dictionary;
      });
    }
    return type.IsClass() && type.GetConstructor(Type.EmptyTypes) != (ConstructorInfo) null || type.IsValueType() && !type.IsEnum() ? (ObjectCast) ((L, idx, target) =>
    {
      object obj3 = fixTypeGetter(L, idx, target);
      if (obj3 != null)
        return obj3;
      if (!Lua.lua_istable(L, idx))
        return (object) null;
      object obj4 = target == null ? Activator.CreateInstance(type) : target;
      int num = Lua.lua_gettop(L);
      idx = idx > 0 ? idx : Lua.lua_gettop(L) + idx + 1;
      if (!Lua.lua_checkstack(L, 1))
        throw new Exception("stack overflow while cast to " + type?.ToString());
      foreach (FieldInfo field in type.GetFields())
      {
        Lua.xlua_pushasciistring(L, field.Name);
        Lua.lua_rawget(L, idx);
        if (!Lua.lua_isnil(L, -1))
        {
          try
          {
            field.SetValue(obj4, this.GetCaster(field.FieldType)(L, num + 1, target == null || field.FieldType.IsPrimitive() || field.FieldType == typeof (string) ? (object) null : field.GetValue(obj4)));
          }
          catch (Exception ex)
          {
            throw new Exception($"exception in tran {field.Name}, msg={ex.Message}");
          }
        }
        Lua.lua_pop(L, 1);
      }
      return obj4;
    }) : fixTypeGetter;
  }

  private ObjectCast genNullableCaster(ObjectCast oc)
  {
    return (ObjectCast) ((L, idx, target) => Lua.lua_isnil(L, idx) ? (object) null : oc(L, idx, target));
  }

  public ObjectCast GetCaster(Type type)
  {
    if (type.IsByRef)
      type = type.GetElementType();
    Type underlyingType = Nullable.GetUnderlyingType(type);
    if (underlyingType != (Type) null)
      return this.genNullableCaster(this.GetCaster(underlyingType));
    ObjectCast caster;
    if (!this.castersMap.TryGetValue(type, out caster))
    {
      caster = this.genCaster(type);
      this.castersMap.Add(type, caster);
    }
    return caster;
  }
}
