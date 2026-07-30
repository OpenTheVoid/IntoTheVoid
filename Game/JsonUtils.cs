// Decompiled with JetBrains decompiler
// Type: JsonUtils
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Framework;
using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

#nullable disable
public static class JsonUtils
{
  private static System.Type list_Type = typeof (List<>);
  private static System.Type dictionary_Type = typeof (Dictionary<,>);
  private static BindingFlags flags = BindingFlags.Instance | BindingFlags.Public;
  private static System.Type notJsonSerialized_Type = typeof (NotJsonSerializedAttribute);

  public static string ToJson(object data)
  {
    try
    {
      object jsonObject = JsonUtils.ChangeObjectToJsonObject(data);
      return jsonObject == null ? "" : SimpleJsonTool.SerializeObject(jsonObject);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex);
    }
    return (string) null;
  }

  public static string EditorToJson(object data) => "";

  public static T FromJson<T>(string json)
  {
    try
    {
      object obj = JsonUtils.FromJson(typeof (T), json);
      return obj == null ? default (T) : (T) obj;
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"json:{json}\n{ex?.ToString()}");
    }
    return default (T);
  }

  public static object FromJson(System.Type type, string json)
  {
    try
    {
      object data = SimpleJsonTool.DeserializeObject(json);
      return JsonUtils.ChangeJsonDataToObjectByType(type, data);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"json:{json}\n{ex?.ToString()}");
    }
    return (object) null;
  }

  public static bool TryFromJson(out object res, System.Type type, string json)
  {
    try
    {
      object data = SimpleJsonTool.DeserializeObject(json);
      res = JsonUtils.ChangeJsonDataToObjectByType(type, data);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"json:{json}\n{ex?.ToString()}");
      res = (object) null;
      return false;
    }
    return true;
  }

  public static bool TryFromJson<T>(out T res, string json)
  {
    try
    {
      object res1 = (object) null;
      int num = JsonUtils.TryFromJson(out res1, typeof (T), json) ? 1 : 0;
      res = res1 == null ? default (T) : (T) res1;
      return num != 0;
    }
    catch (Exception ex)
    {
      Debug.LogError((object) $"json:{json}\n{ex?.ToString()}");
      res = default (T);
      return false;
    }
  }

  private static object JsonToList(string json, System.Type itemType)
  {
    return string.IsNullOrEmpty(json) ? (object) null : JsonUtils.JsonObjectToList(SimpleJsonTool.DeserializeObject(json), itemType);
  }

  private static object JsonObjectToList(object obj, System.Type itemType)
  {
    IList<object> objectList = obj as IList<object>;
    System.Type type = JsonUtils.list_Type.MakeGenericType(itemType);
    object defultInstance = ReflectionUtils.CreateDefultInstance(type);
    if (objectList == null || objectList.Count == 0)
      return defultInstance;
    MethodInfo method = type.GetMethod("Add");
    for (int index = 0; index < objectList.Count; ++index)
    {
      object data = objectList[index];
      object objectByType = JsonUtils.ChangeJsonDataToObjectByType(itemType, data);
      if (objectByType != null)
        method.Invoke(defultInstance, new object[1]
        {
          objectByType
        });
    }
    return defultInstance;
  }

  private static string ListToJson(object datas)
  {
    return SimpleJsonTool.SerializeObject(JsonUtils.ListArrayToJsonObject(datas, true));
  }

  private static object ListArrayToJsonObject(object datas, bool isList)
  {
    System.Type type = datas.GetType();
    int num = (int) (!isList ? type.GetProperty("Length") : type.GetProperty("Count")).GetValue(datas, (object[]) null);
    MethodInfo method;
    if (isList)
      method = type.GetMethod("get_Item", JsonUtils.flags);
    else
      method = type.GetMethod("GetValue", new System.Type[1]
      {
        typeof (int)
      });
    List<object> jsonObject1 = new List<object>();
    for (int index = 0; index < num; ++index)
    {
      object jsonObject2 = JsonUtils.ChangeObjectToJsonObject(method.Invoke(datas, new object[1]
      {
        (object) index
      }));
      if (jsonObject2 != null)
        jsonObject1.Add(jsonObject2);
    }
    return (object) jsonObject1;
  }

  private static object JsonToArray(string json, System.Type itemType)
  {
    return JsonUtils.JsonObjectToArray(SimpleJsonTool.DeserializeObject(json), itemType);
  }

  private static object JsonObjectToArray(object data, System.Type itemType)
  {
    object list = JsonUtils.JsonObjectToList(data, itemType);
    return list.GetType().GetMethod("ToArray").Invoke(list, (object[]) null);
  }

  private static string ArrayToJson(object datas)
  {
    return SimpleJsonTool.SerializeObject(JsonUtils.ListArrayToJsonObject(datas, false));
  }

  private static string ClassOrStructToJson(object data)
  {
    return SimpleJsonTool.SerializeObject(JsonUtils.ClassOrStructToJsonObject(data));
  }

  private static object ClassOrStructToJsonObject(object data)
  {
    IDictionary<object, object> jsonObject1 = (IDictionary<object, object>) new Dictionary<object, object>();
    System.Type type = data.GetType();
    foreach (FieldInfo field in type.GetFields(JsonUtils.flags))
    {
      if (!ReflectionUtils.IsDelegate(field.FieldType))
      {
        if (!JsonUtils.CheckHaveNotJsonSerializedAttribute((MemberInfo) field))
        {
          try
          {
            object data1 = field.GetValue(data);
            string name = field.Name;
            if (data1 != null)
            {
              object jsonObject2 = JsonUtils.ChangeObjectToJsonObject(data1);
              jsonObject1.Add((object) name, jsonObject2);
            }
          }
          catch
          {
          }
        }
      }
    }
    foreach (PropertyInfo property in type.GetProperties(JsonUtils.flags))
    {
      if (JsonUtils.CheckPropertyInfo(property))
      {
        if (!JsonUtils.CheckHaveNotJsonSerializedAttribute((MemberInfo) property))
        {
          try
          {
            object data2 = property.GetValue(data, (object[]) null);
            if (data2 != null)
            {
              object jsonObject3 = JsonUtils.ChangeObjectToJsonObject(data2);
              jsonObject1.Add((object) property.Name, jsonObject3);
            }
          }
          catch (Exception ex)
          {
            Debug.LogError((object) $"{type?.ToString()} property :{property.Name}\n{ex?.ToString()}");
          }
        }
      }
    }
    return (object) jsonObject1;
  }

  private static object JsonToClassOrStruct(string json, System.Type type)
  {
    return string.IsNullOrEmpty(json) ? (object) null : JsonUtils.JsonObjectToClassOrStruct(SimpleJsonTool.DeserializeObject(json), type);
  }

  private static object JsonObjectToClassOrStruct(object jsonObj, System.Type type)
  {
    IDictionary<object, object> dictionary = (IDictionary<object, object>) jsonObj;
    object defultInstance = ReflectionUtils.CreateDefultInstance(type);
    if (dictionary == null || defultInstance == null)
      return (object) null;
    foreach (KeyValuePair<object, object> keyValuePair in (IEnumerable<KeyValuePair<object, object>>) dictionary)
    {
      string name = keyValuePair.Key.ToString();
      object data = keyValuePair.Value;
      FieldInfo field = type.GetField(name, JsonUtils.flags);
      if (field != (FieldInfo) null)
      {
        object objectByType = JsonUtils.ChangeJsonDataToObjectByType(field.FieldType, data);
        field.SetValue(defultInstance, objectByType);
      }
      else
      {
        PropertyInfo property = type.GetProperty(name, JsonUtils.flags);
        if (JsonUtils.CheckPropertyInfo(property))
        {
          try
          {
            object objectByType = JsonUtils.ChangeJsonDataToObjectByType(property.PropertyType, data);
            property.SetValue(defultInstance, objectByType, (object[]) null);
          }
          catch (Exception ex)
          {
            Debug.LogError((object) $"property :{property.Name}\n{ex?.ToString()}");
          }
        }
      }
    }
    return defultInstance;
  }

  private static string DictionaryToJson(object data)
  {
    return SimpleJsonTool.SerializeObject(JsonUtils.DictionaryToJsonObject(data));
  }

  private static object DictionaryToJsonObject(object data)
  {
    System.Type type1 = data.GetType();
    int num = (int) type1.GetProperty("Count").GetValue(data, (object[]) null);
    MethodInfo method1 = type1.GetMethod("GetEnumerator");
    PropertyInfo property1 = method1.ReturnParameter.ParameterType.GetProperty("Current");
    MethodInfo method2 = method1.ReturnParameter.ParameterType.GetMethod("MoveNext");
    System.Type type2 = typeof (KeyValuePair<,>).MakeGenericType(type1.GetGenericArguments());
    PropertyInfo property2 = type2.GetProperty("Key");
    PropertyInfo property3 = type2.GetProperty("Value");
    object obj1 = method1.Invoke(data, (object[]) null);
    Dictionary<object, object> jsonObject1 = new Dictionary<object, object>();
    for (int index = 0; index < num; ++index)
    {
      method2.Invoke(obj1, (object[]) null);
      object obj2 = property1.GetValue(obj1, (object[]) null);
      object data1 = property2.GetValue(obj2, (object[]) null);
      object data2 = property3.GetValue(obj2, (object[]) null);
      object jsonObject2 = JsonUtils.ChangeObjectToJsonObject(data1);
      object jsonObject3 = JsonUtils.ChangeObjectToJsonObject(data2);
      if (jsonObject2 != null && jsonObject3 != null)
        jsonObject1.Add(jsonObject2, jsonObject3);
    }
    return (object) jsonObject1;
  }

  private static object JsonToDictionary(string json, System.Type keyType, System.Type valueType)
  {
    return JsonUtils.JsonObjectToDictionary(SimpleJsonTool.DeserializeObject(json), keyType, valueType);
  }

  private static object JsonObjectToDictionary(object data, System.Type keyType, System.Type valueType)
  {
    IDictionary<object, object> dictionary = data as IDictionary<object, object>;
    System.Type type = JsonUtils.dictionary_Type.MakeGenericType(keyType, valueType);
    object instance = Activator.CreateInstance(type);
    MethodInfo method = type.GetMethod("Add", JsonUtils.flags);
    if (dictionary != null)
    {
      foreach (KeyValuePair<object, object> keyValuePair in (IEnumerable<KeyValuePair<object, object>>) dictionary)
      {
        object key = keyValuePair.Key;
        object data1 = keyValuePair.Value;
        object objectByType1 = JsonUtils.ChangeJsonDataToObjectByType(keyType, key);
        object objectByType2 = JsonUtils.ChangeJsonDataToObjectByType(valueType, data1);
        method.Invoke(instance, new object[2]
        {
          objectByType1,
          objectByType2
        });
      }
    }
    return instance;
  }

  private static bool IsSupportBaseValueParseJson(System.Type t)
  {
    return t.IsPrimitive || t == typeof (Decimal) || t == typeof (string) || t.IsEnum || t == typeof (DateTime) || t == typeof (DateTimeOffset) || t == typeof (Guid) || t == typeof (Uri);
  }

  private static object ChangeJsonDataToObjectByType(System.Type type, object data)
  {
    object objectByType = (object) null;
    if (data == null)
      return objectByType;
    if (JsonUtils.IsSupportBaseValueParseJson(type))
      objectByType = SimpleJsonTool.DeserializeObject(data, type);
    else if (type.IsArray)
    {
      try
      {
        objectByType = JsonUtils.JsonObjectToArray(data, type.GetElementType());
      }
      catch (Exception ex)
      {
        Debug.LogError((object) $"Array无法转换类型， data：{data.GetType().FullName}  type.GetElementType(): {type.GetElementType().FullName}");
        Debug.LogError((object) ex);
      }
    }
    else if (type.IsGenericType)
    {
      if (JsonUtils.list_Type.Name == type.Name)
        objectByType = JsonUtils.JsonObjectToList(data, type.GetGenericArguments()[0]);
      else if (JsonUtils.dictionary_Type.Name == type.Name)
      {
        System.Type[] genericArguments = type.GetGenericArguments();
        objectByType = JsonUtils.JsonObjectToDictionary(data, genericArguments[0], genericArguments[1]);
      }
      else
        objectByType = JsonUtils.JsonObjectToClassOrStruct(data, type);
    }
    else if (type.IsClass || type.IsValueType)
      objectByType = JsonUtils.JsonObjectToClassOrStruct(data, type);
    if (objectByType == null)
      throw new Exception("Json Change Error !");
    try
    {
      return JsonUtils.ChangeType(objectByType, type);
    }
    catch (Exception ex)
    {
      throw new Exception($"无法转换类型， type：{type.FullName}  valueType: {objectByType.GetType().FullName}\n {ex?.ToString()}");
    }
  }

  public static object ChangeType(object value, System.Type type)
  {
    if (value == null && type.IsGenericType)
      return Activator.CreateInstance(type);
    if (value == null)
      return (object) null;
    if (type == value.GetType())
      return value;
    if (!type.IsInterface && type.IsGenericType)
    {
      System.Type genericArgument = type.GetGenericArguments()[0];
      object obj = JsonUtils.ChangeType(value, genericArgument);
      return Activator.CreateInstance(type, obj);
    }
    switch (value)
    {
      case string _ when type == typeof (Version):
        return (object) new Version(value as string);
      case IConvertible _:
        if (type == typeof (byte))
          return (object) Convert.ToByte(value);
        if (type == typeof (int))
          return (object) Convert.ToInt32(value);
        if (type == typeof (long))
          return (object) Convert.ToInt64(value);
        if (type == typeof (bool))
          return (object) Convert.ToBoolean(value);
        if (type == typeof (float))
          return (object) Convert.ToSingle(value);
        if (type == typeof (double))
          return (object) Convert.ToDouble(value);
        if (type == typeof (Decimal))
          return (object) Convert.ToDecimal(value);
        if (type == typeof (char))
          return (object) Convert.ToChar(value);
        if (type == typeof (short))
          return (object) Convert.ToInt16(value);
        if (type == typeof (sbyte))
          return (object) Convert.ToSByte(value);
        if (type == typeof (ushort))
          return (object) Convert.ToUInt16(value);
        if (type == typeof (uint))
          return (object) Convert.ToUInt32(value);
        return type == typeof (ulong) ? (object) Convert.ToUInt64(value) : Convert.ChangeType(value, type);
      default:
        return value;
    }
  }

  private static bool CheckHaveNotJsonSerializedAttribute(MemberInfo member)
  {
    object[] customAttributes = member.GetCustomAttributes(false);
    bool flag = false;
    foreach (object obj in customAttributes)
    {
      if (obj.GetType() == JsonUtils.notJsonSerialized_Type)
      {
        flag = true;
        break;
      }
    }
    return flag;
  }

  private static bool CheckPropertyInfo(PropertyInfo property)
  {
    return !(property == (PropertyInfo) null) && property.CanRead && property.CanWrite && property.GetIndexParameters().Length == 0 && !ReflectionUtils.IsDelegate(property.PropertyType);
  }

  private static object ChangeObjectToJsonObject(object data)
  {
    if (data == null)
      return data;
    System.Type type = data.GetType();
    if (ReflectionUtils.IsDelegate(type))
      return (object) null;
    object jsonObject = data;
    if (!JsonUtils.IsSupportBaseValueParseJson(type))
      jsonObject = !type.IsArray ? (type.IsClass || type.IsGenericType ? (!(JsonUtils.list_Type.Name == type.Name) ? (!(JsonUtils.dictionary_Type.Name == type.Name) ? JsonUtils.ClassOrStructToJsonObject(data) : JsonUtils.DictionaryToJsonObject(data)) : JsonUtils.ListArrayToJsonObject(data, true)) : JsonUtils.ClassOrStructToJsonObject(data)) : JsonUtils.ListArrayToJsonObject(data, false);
    return jsonObject;
  }
}
