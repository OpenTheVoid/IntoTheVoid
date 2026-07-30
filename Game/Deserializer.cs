// Decompiled with JetBrains decompiler
// Type: Deserializer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using FrameWork;
using System;
using System.Collections.Generic;
using System.Reflection;

#nullable disable
public class Deserializer
{
  private Dictionary<Type, Deserializer.CustomCreator> m_creators;
  private BindingFlags m_fieldFlags;

  public static Type GetTypeByString(string typeStr) => Type.GetType(typeStr);

  public Deserializer(bool includePrivateFields = false)
  {
    this.m_creators = new Dictionary<Type, Deserializer.CustomCreator>();
    this.m_fieldFlags = (BindingFlags) (20 | (includePrivateFields ? 32 /*0x20*/ : 0));
  }

  public T Deserialize<T>(string json) => this.Deserialize<T>(Json.Deserialize(json));

  public T Deserialize<T>(object o)
  {
    return (T) this.ConvertToType(o, typeof (T), (Dictionary<string, object>) null);
  }

  public object Deserialize(Type type, string json)
  {
    return this.ConvertToType(Json.Deserialize(json), type, (Dictionary<string, object>) null);
  }

  public object Deserialize(string typeName, string json)
  {
    return this.ConvertToType(Json.Deserialize(json), Type.GetType(typeName), (Dictionary<string, object>) null);
  }

  public void RegisterCreator(Deserializer.CustomCreator creator)
  {
    this.m_creators[creator.TypeToCreate()] = creator;
  }

  private object DeserializeO(
    Type destType,
    Dictionary<string, object> src,
    Dictionary<string, object> parentSrc)
  {
    object dest = (object) null;
    if (destType == typeof (object) || destType == typeof (Dictionary<string, object>))
      return (object) src;
    Deserializer.CustomCreator customCreator;
    if (this.m_creators.TryGetValue(destType, out customCreator))
      dest = customCreator.Create(src, parentSrc);
    if (dest == null)
    {
      object typeName;
      if (src.TryGetValue("$dotNetType", out typeName))
        destType = Type.GetType((string) typeName);
      dest = Activator.CreateInstance(destType);
    }
    this.DeserializeIt(dest, src);
    return dest;
  }

  private void DeserializeIt(object dest, Dictionary<string, object> src)
  {
    FieldInfo[] fields = dest.GetType().GetFields(this.m_fieldFlags);
    this.DeserializeClassFields(dest, fields, src);
  }

  private void DeserializeClassFields(
    object dest,
    FieldInfo[] fields,
    Dictionary<string, object> src)
  {
    foreach (FieldInfo field in fields)
    {
      object obj;
      if (!field.IsStatic && src.TryGetValue(field.Name, out obj))
        this.DeserializeField(dest, field, obj, src);
    }
  }

  private void DeserializeField(
    object dest,
    FieldInfo info,
    object value,
    Dictionary<string, object> src)
  {
    Type fieldType = info.FieldType;
    object type = this.ConvertToType(value, fieldType, src);
    if (!fieldType.IsAssignableFrom(type.GetType()))
      return;
    info.SetValue(dest, type);
  }

  public static bool IsGenericList(Type type)
  {
    return type.IsGenericType && type.GetGenericTypeDefinition() == typeof (List<>);
  }

  public static bool IsGenericDictionary(Type type)
  {
    return type.IsGenericType && type.GetGenericTypeDefinition() == typeof (Dictionary<,>);
  }

  private object ConvertToType(object value, Type type, Dictionary<string, object> src)
  {
    if (type.IsArray)
      return this.ConvertToArray(value, type, src);
    if (Deserializer.IsGenericList(type))
      return this.ConvertToList(value, type, src);
    if (Deserializer.IsGenericDictionary(type))
      return this.ConvertToDictionary(value, type, src);
    if (type.IsEnum)
      return Enum.Parse(type, Convert.ToString(value));
    if (type == typeof (string))
      return (object) Convert.ToString(value);
    if (type == typeof (byte))
      return (object) Convert.ToByte(value);
    if (type == typeof (sbyte))
      return (object) Convert.ToSByte(value);
    if (type == typeof (short))
      return (object) Convert.ToInt16(value);
    if (type == typeof (ushort))
      return (object) Convert.ToUInt16(value);
    if (type == typeof (int))
      return (object) Convert.ToInt32(value);
    if (type == typeof (uint))
      return (object) Convert.ToUInt32(value);
    if (type == typeof (long))
      return (object) Convert.ToInt64(value);
    if (type == typeof (ulong))
      return (object) Convert.ToUInt64(value);
    if (type == typeof (char))
      return (object) Convert.ToChar(value);
    if (type == typeof (double))
      return (object) Convert.ToDouble(value);
    if (type == typeof (float))
      return (object) Convert.ToSingle(value);
    if (type == typeof (int))
      return (object) Convert.ToInt32(value);
    if (type == typeof (float))
      return (object) Convert.ToSingle(value);
    if (type == typeof (double))
      return (object) Convert.ToDouble(value);
    if (type == typeof (bool))
      return (object) Convert.ToBoolean(value);
    if (type == typeof (bool))
      return (object) Convert.ToBoolean(value);
    if (type.IsValueType)
      return this.DeserializeO(type, (Dictionary<string, object>) value, src);
    return type == typeof (object) || !type.IsClass ? value : this.DeserializeO(type, (Dictionary<string, object>) value, src);
  }

  private object ConvertToDictionary(object value, Type type, Dictionary<string, object> src)
  {
    Type genericTypeDefinition = type.GetGenericTypeDefinition();
    Type[] genericArguments = type.GetGenericArguments();
    Type[] typeArray = genericArguments;
    object instance = Activator.CreateInstance(genericTypeDefinition.MakeGenericType(typeArray));
    foreach (KeyValuePair<string, object> keyValuePair in (Dictionary<string, object>) value)
    {
      object type1 = this.ConvertToType((object) keyValuePair.Key, genericArguments[0], src);
      object type2 = this.ConvertToType(keyValuePair.Value, genericArguments[1], src);
      instance.GetType().GetMethod("Add").Invoke(instance, new object[2]
      {
        type1,
        type2
      });
    }
    return instance;
  }

  private object ConvertToList(object value, Type type, Dictionary<string, object> src)
  {
    Type genericTypeDefinition = type.GetGenericTypeDefinition();
    Type[] genericArguments = type.GetGenericArguments();
    Type[] typeArray = genericArguments;
    object instance = Activator.CreateInstance(genericTypeDefinition.MakeGenericType(typeArray));
    List<object> objectList = (List<object>) value;
    int num = 0;
    foreach (object obj in objectList)
    {
      object type1 = this.ConvertToType(obj, genericArguments[0], src);
      instance.GetType().GetMethod("Add").Invoke(instance, new object[1]
      {
        type1
      });
      ++num;
    }
    return instance;
  }

  private object ConvertToArray(object value, Type type, Dictionary<string, object> src)
  {
    List<object> objectList = (List<object>) value;
    int count = objectList.Count;
    Type elementType = type.GetElementType();
    Array instance = Array.CreateInstance(elementType, count);
    int index = 0;
    foreach (object obj in objectList)
    {
      object type1 = this.ConvertToType(obj, elementType, src);
      instance.SetValue(type1, index);
      ++index;
    }
    return (object) instance;
  }

  public abstract class CustomCreator
  {
    public abstract object Create(
      Dictionary<string, object> src,
      Dictionary<string, object> parentSrc);

    public abstract Type TypeToCreate();
  }
}
