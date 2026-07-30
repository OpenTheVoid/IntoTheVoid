// Decompiled with JetBrains decompiler
// Type: ReflectionUtils
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Newtonsoft.Json;
using Sirenix.Serialization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using UnityEngine;

#nullable disable
public static class ReflectionUtils
{
  public static readonly Assembly Assembly_CSharp = Assembly.Load("Assembly-CSharp");
  public static readonly Assembly Assembly_UnityEngine = Assembly.Load("UnityEngine");
  private const BindingFlags flagsInstance = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
  private const BindingFlags flagsStatic = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

  public static Dictionary<string, object> GetClassOrStructData(
    object data,
    bool containsPropertyInfo = false)
  {
    System.Type type = data.GetType();
    FieldInfo[] fields = type.GetFields();
    Dictionary<string, object> classOrStructData = new Dictionary<string, object>();
    for (int index = 0; index < fields.Length; ++index)
    {
      object obj = fields[index].GetValue(data);
      string name = fields[index].Name;
      if (obj != null)
        classOrStructData.Add(name, obj);
    }
    if (!containsPropertyInfo)
      return classOrStructData;
    foreach (PropertyInfo property in type.GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public))
    {
      if (property.CanRead)
      {
        try
        {
          string name = property.Name;
          object obj = property.GetValue(data, (object[]) null);
          classOrStructData.Add(name, obj);
        }
        catch (Exception ex)
        {
          Debug.LogError((object) ex.ToString());
        }
      }
    }
    return classOrStructData;
  }

  public static object SetClassOrStructData(
    Dictionary<string, object> dic,
    System.Type type,
    bool containsPropertyInfo = false,
    object instance = null)
  {
    object obj = instance ?? Activator.CreateInstance(type);
    FieldInfo[] fields = type.GetFields();
    for (int index = 0; index < fields.Length; ++index)
    {
      string name = fields[index].Name;
      if (dic.ContainsKey(name))
        fields[index].SetValue(obj, dic[name]);
    }
    if (!containsPropertyInfo)
      return obj;
    PropertyInfo[] properties = type.GetProperties(BindingFlags.DeclaredOnly | BindingFlags.Instance | BindingFlags.Public);
    for (int index = 0; index < properties.Length; ++index)
    {
      if (properties[index].CanWrite)
      {
        try
        {
          string name = properties[index].Name;
          if (dic.ContainsKey(name))
            properties[index].SetValue(obj, dic[name], (object[]) null);
        }
        catch (Exception ex)
        {
          Debug.LogError((object) ex.ToString());
        }
      }
    }
    return obj;
  }

  public static System.Type[] GetChildTypes(System.Type parentType, bool isContainsAllChild = true)
  {
    List<System.Type> typeList = new List<System.Type>();
    foreach (System.Type type in Assembly.GetAssembly(parentType).GetTypes())
    {
      if (type.BaseType == parentType)
      {
        typeList.Add(type);
        if (isContainsAllChild)
        {
          System.Type[] childTypes = ReflectionUtils.GetChildTypes(type, isContainsAllChild);
          if (childTypes.Length != 0)
            typeList.AddRange((IEnumerable<System.Type>) childTypes);
        }
      }
    }
    return typeList.ToArray();
  }

  public static System.Type GetTypeByTypeFullName(string typeFullName, bool isShowErrorLog = true)
  {
    if (string.IsNullOrEmpty(typeFullName))
      return (System.Type) null;
    System.Type.GetType(typeFullName);
    Assembly executingAssembly = Assembly.GetExecutingAssembly();
    System.Type type = executingAssembly.GetType(typeFullName);
    if (type == (System.Type) null && ReflectionUtils.Assembly_CSharp != (Assembly) null && executingAssembly != ReflectionUtils.Assembly_CSharp)
      type = ReflectionUtils.Assembly_CSharp.GetType(typeFullName);
    if (type == (System.Type) null && ReflectionUtils.Assembly_UnityEngine != (Assembly) null && executingAssembly != ReflectionUtils.Assembly_UnityEngine)
      type = ReflectionUtils.Assembly_UnityEngine.GetType(typeFullName);
    if (type == (System.Type) null)
    {
      Assembly[] assemblies = AppDomain.CurrentDomain.GetAssemblies();
      for (int index = 0; index < assemblies.Length; ++index)
      {
        Assembly assembly = assemblies[index];
        if (!(assembly == executingAssembly) && !(assembly == ReflectionUtils.Assembly_CSharp) && !(assembly == ReflectionUtils.Assembly_UnityEngine))
        {
          type = assemblies[index].GetType(typeFullName);
          if (type != (System.Type) null)
            break;
        }
      }
    }
    if (type == (System.Type) null & isShowErrorLog)
      Debug.LogError((object) ("无法找到类型：" + typeFullName));
    return type;
  }

  public static System.Type GetTypefromAssemblyFullName(string AssemblyName, string fullName)
  {
    return Assembly.Load(AssemblyName).GetType(fullName);
  }

  public static object CreateDefultInstanceAll(System.Type type, bool isDeepParameters = false)
  {
    object defultInstanceAll = (object) null;
    string str = "";
    if (type.IsArray)
      defultInstanceAll = Activator.CreateInstance(type, (object) 0);
    else if (type.IsValueType)
    {
      defultInstanceAll = Activator.CreateInstance(type);
    }
    else
    {
      foreach (MethodBase constructor in type.GetConstructors(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
      {
        ParameterInfo[] parameters = constructor.GetParameters();
        object[] args = new object[parameters.Length];
        for (int index = 0; index < args.Length; ++index)
        {
          ParameterInfo parameterInfo = parameters[index];
          args[index] = !isDeepParameters ? (object) null : ReflectionUtils.CreateDefultInstance(parameterInfo.ParameterType);
        }
        try
        {
          defultInstanceAll = Activator.CreateInstance(type, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic, (Binder) null, args, (CultureInfo) null);
          if (defultInstanceAll != null)
            break;
        }
        catch (Exception ex)
        {
          str = $"{str}{ex.ToString()}\n";
        }
      }
    }
    if (defultInstanceAll == null)
      Debug.LogError((object) $"Type :{type?.ToString()}\n{str}");
    return defultInstanceAll;
  }

  public static object CreateDefultInstance(System.Type type)
  {
    if (type == (System.Type) null)
    {
      Debug.LogError((object) "Type不可为：null");
      return (object) null;
    }
    object defultInstance = ReflectionUtils.CreateDefultInstanceAll(type) ?? ReflectionUtils.CreateDefultInstanceAll(type, true);
    if (defultInstance == null)
      Debug.LogError((object) ("创建默认实例失败！Type:" + type.FullName));
    return defultInstance;
  }

  public static void SetFieldInfo(System.Type t, object instance, string fieldName, object value)
  {
    BindingFlags bindingAttr = instance == null ? BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic : BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    FieldInfo field = t.GetField(fieldName, bindingAttr);
    if (field == (FieldInfo) null)
    {
      Debug.LogError((object) $"获取失败：type:{t?.ToString()}  fieldName: {fieldName}");
    }
    else
    {
      try
      {
        field.SetValue(instance, value);
      }
      catch (Exception ex)
      {
        Debug.LogError((object) ex);
      }
    }
  }

  public static object GetFieldInfo(System.Type t, object instance, string fieldName)
  {
    BindingFlags bindingAttr = instance == null ? BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic : BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    FieldInfo field = t.GetField(fieldName, bindingAttr);
    if (field == (FieldInfo) null)
    {
      Debug.LogError((object) $"获取失败：type:{t?.ToString()}  fieldName: {fieldName}");
      return (object) null;
    }
    try
    {
      return field.GetValue(instance);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex);
    }
    return (object) null;
  }

  public static void SetPropertyInfo(System.Type t, object instance, string propertyName, object value)
  {
    BindingFlags bindingAttr = instance == null ? BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic : BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    PropertyInfo property = t.GetProperty(propertyName, bindingAttr);
    if (property == (PropertyInfo) null)
      Debug.LogError((object) $"获取失败：type:{t?.ToString()}  fieldName: {propertyName}");
    else if (!property.CanWrite)
    {
      Debug.LogError((object) $"属性不能写入：type:{t?.ToString()}  fieldName: {propertyName}");
    }
    else
    {
      try
      {
        property.SetValue(instance, value, (object[]) null);
      }
      catch (Exception ex)
      {
        Debug.LogError((object) ex);
      }
    }
  }

  public static object GetPropertyInfo(System.Type t, object instance, string propertyName)
  {
    BindingFlags bindingAttr = instance == null ? BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic : BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    PropertyInfo property = t.GetProperty(propertyName, bindingAttr);
    if (property == (PropertyInfo) null)
    {
      Debug.LogError((object) $"获取失败：type:{t?.ToString()}  fieldName: {propertyName}");
      return (object) null;
    }
    if (!property.CanRead)
    {
      Debug.LogError((object) $"属性不能读取：type:{t?.ToString()}  fieldName: {propertyName}");
      return (object) null;
    }
    try
    {
      return property.GetValue(instance, (object[]) null);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex);
    }
    return (object) null;
  }

  public static object InvokMethod(System.Type t, object instance, string methodName, ref object[] paras)
  {
    BindingFlags bindingAttr = instance == null ? BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic : BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
    MethodInfo method = t.GetMethod(methodName, bindingAttr);
    if (method == (MethodInfo) null)
    {
      Debug.LogError((object) $"获取方法失败：type:{t?.ToString()}  methodName: {methodName}");
      return (object) null;
    }
    try
    {
      return method.Invoke(instance, paras);
    }
    catch (Exception ex)
    {
      Debug.LogError((object) ex);
    }
    return (object) null;
  }

  public static string GetTypeName4CodeFormat(System.Type t)
  {
    string typeName4CodeFormat = t.Name;
    if (t.IsGenericType)
    {
      string str1 = typeName4CodeFormat.Remove(typeName4CodeFormat.IndexOf('`'));
      System.Type[] genericArguments = t.GetGenericArguments();
      string str2 = "";
      for (int index = 0; index < genericArguments.Length; ++index)
      {
        System.Type t1 = genericArguments[index];
        str2 += ReflectionUtils.GetTypeName4CodeFormat(t1);
        if (index < genericArguments.Length - 1)
          str2 += ",";
      }
      typeName4CodeFormat = $"{str1}<{str2}>";
    }
    return typeName4CodeFormat;
  }

  public static bool IsDelegate(System.Type type) => type.BaseType == typeof (MulticastDelegate);

  public static T CreateDeepCopy<T>(this T obj)
  {
    return (T) SerializationUtility.CreateCopy((object) obj);
  }

  public static object DeepCopySelf(this object obj)
  {
    if (obj == null)
      return (object) null;
    System.Type type = obj.GetType();
    if (type.IsValueType || obj is string)
      return obj;
    object defultInstance = ReflectionUtils.CreateDefultInstance(type);
    foreach (MemberInfo member in obj.GetType().GetMembers(BindingFlags.Instance | BindingFlags.Public))
    {
      if (member.MemberType == MemberTypes.Field)
      {
        FieldInfo fieldInfo = (FieldInfo) member;
        object obj1 = fieldInfo.GetValue(obj);
        if (obj1 is ICloneable)
          fieldInfo.SetValue(defultInstance, (obj1 as ICloneable).Clone());
        else
          fieldInfo.SetValue(defultInstance, obj1.DeepCopySelf());
      }
      else if (member.MemberType == MemberTypes.Property)
      {
        PropertyInfo propertyInfo = (PropertyInfo) member;
        if (propertyInfo.CanRead && propertyInfo.CanWrite)
        {
          object obj2 = propertyInfo.GetValue(obj, (object[]) null);
          if (obj2 is ICloneable)
            propertyInfo.SetValue(defultInstance, (obj2 as ICloneable).Clone(), (object[]) null);
          else
            propertyInfo.SetValue(defultInstance, obj2.DeepCopySelf(), (object[]) null);
        }
      }
    }
    return defultInstance;
  }

  public static T DeepCopyJson<T>(this T original)
  {
    return (object) original == null ? default (T) : JsonConvert.DeserializeObject<T>(JsonConvert.SerializeObject((object) original));
  }
}
