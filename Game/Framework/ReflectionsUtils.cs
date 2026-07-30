// Decompiled with JetBrains decompiler
// Type: Framework.ReflectionsUtils
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using UnityEngine;

#nullable disable
namespace Framework;

[GeneratedCode("reflection-utils", "1.0.0")]
internal class ReflectionsUtils
{
  private static readonly object[] EmptyObjects = new object[0];

  public static Attribute GetAttribute(MemberInfo info, System.Type type)
  {
    return info == (MemberInfo) null || type == (System.Type) null || !Attribute.IsDefined(info, type) ? (Attribute) null : Attribute.GetCustomAttribute(info, type);
  }

  public static Attribute GetAttribute(System.Type objectType, System.Type attributeType)
  {
    return objectType == (System.Type) null || attributeType == (System.Type) null || !Attribute.IsDefined((MemberInfo) objectType, attributeType) ? (Attribute) null : Attribute.GetCustomAttribute((MemberInfo) objectType, attributeType);
  }

  public static System.Type[] GetGenericTypeArguments(System.Type type)
  {
    return type.GetGenericArguments();
  }

  public static bool IsTypeGenericeCollectionInterface(System.Type type)
  {
    bool flag;
    if (!type.IsGenericType)
    {
      flag = false;
    }
    else
    {
      System.Type genericTypeDefinition = type.GetGenericTypeDefinition();
      flag = genericTypeDefinition == typeof (IList<>) || genericTypeDefinition == typeof (ICollection<>) || genericTypeDefinition == typeof (IEnumerable<>);
    }
    return flag;
  }

  public static bool IsAssignableFrom(System.Type type1, System.Type type2)
  {
    return type1.IsAssignableFrom(type2);
  }

  public static bool IsTypeDictionary(System.Type type)
  {
    return typeof (IDictionary).IsAssignableFrom(type) || type.IsGenericType && type.GetGenericTypeDefinition() == typeof (IDictionary<,>);
  }

  public static bool IsNullableType(System.Type type)
  {
    return type.IsGenericType && type.GetGenericTypeDefinition() == typeof (Nullable<>);
  }

  public static object ToNullableType(object obj, System.Type nullableType)
  {
    return obj == null ? (object) null : Convert.ChangeType(obj, Nullable.GetUnderlyingType(nullableType), (IFormatProvider) CultureInfo.InvariantCulture);
  }

  public static bool IsValueType(System.Type type) => type.IsValueType;

  public static IEnumerable<ConstructorInfo> GetConstructors(System.Type type)
  {
    return (IEnumerable<ConstructorInfo>) type.GetConstructors();
  }

  public static ConstructorInfo GetConstructorInfo(System.Type type, params System.Type[] argsType)
  {
    foreach (ConstructorInfo constructor in ReflectionsUtils.GetConstructors(type))
    {
      ParameterInfo[] parameters = constructor.GetParameters();
      if (argsType.Length == parameters.Length)
      {
        int index = 0;
        bool flag = true;
        foreach (ParameterInfo parameter in constructor.GetParameters())
        {
          if (parameter.ParameterType != argsType[index])
          {
            flag = false;
            break;
          }
        }
        if (flag)
          return constructor;
      }
    }
    return (ConstructorInfo) null;
  }

  public static IEnumerable<PropertyInfo> GetProperties(System.Type type)
  {
    return (IEnumerable<PropertyInfo>) type.GetProperties(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
  }

  public static IEnumerable<FieldInfo> GetFields(System.Type type)
  {
    return (IEnumerable<FieldInfo>) type.GetFields(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
  }

  public static MethodInfo GetGetterMethodInfo(PropertyInfo propertyInfo)
  {
    return propertyInfo.GetGetMethod(true);
  }

  public static MethodInfo GetSetterMethodInfo(PropertyInfo propertyInfo)
  {
    return propertyInfo.GetSetMethod(true);
  }

  public static ReflectionsUtils.ConstructorDelegate GetContructor(ConstructorInfo constructorInfo)
  {
    return ReflectionsUtils.GetConstructorByReflection(constructorInfo);
  }

  public static ReflectionsUtils.ConstructorDelegate GetContructor(
    System.Type type,
    params System.Type[] argsType)
  {
    return ReflectionsUtils.GetConstructorByReflection(type, argsType);
  }

  public static ReflectionsUtils.ConstructorDelegate GetConstructorByReflection(
    ConstructorInfo constructorInfo)
  {
    return (ReflectionsUtils.ConstructorDelegate) (args => constructorInfo.Invoke(args));
  }

  public static ReflectionsUtils.ConstructorDelegate GetConstructorByReflection(
    System.Type type,
    params System.Type[] argsType)
  {
    ConstructorInfo constructorInfo = ReflectionsUtils.GetConstructorInfo(type, argsType);
    return !(constructorInfo != (ConstructorInfo) null) ? (ReflectionsUtils.ConstructorDelegate) null : ReflectionsUtils.GetConstructorByReflection(constructorInfo);
  }

  public static ReflectionsUtils.GetDelegate GetGetMethod(PropertyInfo propertyInfo)
  {
    return ReflectionsUtils.GetGetMethodByReflection(propertyInfo);
  }

  public static ReflectionsUtils.GetDelegate GetGetMethod(FieldInfo fieldInfo)
  {
    return ReflectionsUtils.GetGetMethodByReflection(fieldInfo);
  }

  public static ReflectionsUtils.GetDelegate GetGetMethodByReflection(PropertyInfo propertyInfo)
  {
    MethodInfo methodInfo = ReflectionsUtils.GetGetterMethodInfo(propertyInfo);
    Debug.Log((object) ("propertyInfo :" + propertyInfo.Name));
    Debug.Log((object) ("methodInfo :" + methodInfo.Name));
    return (ReflectionsUtils.GetDelegate) (source => methodInfo.Invoke(source, ReflectionsUtils.EmptyObjects));
  }

  public static ReflectionsUtils.GetDelegate GetGetMethodByReflection(FieldInfo fieldInfo)
  {
    return (ReflectionsUtils.GetDelegate) (source => fieldInfo.GetValue(source));
  }

  public static ReflectionsUtils.SetDelegate GetSetMethod(PropertyInfo propertyInfo)
  {
    return ReflectionsUtils.GetSetMethodByReflection(propertyInfo);
  }

  public static ReflectionsUtils.SetDelegate GetSetMethod(FieldInfo fieldInfo)
  {
    return ReflectionsUtils.GetSetMethodByReflection(fieldInfo);
  }

  public static ReflectionsUtils.SetDelegate GetSetMethodByReflection(PropertyInfo propertyInfo)
  {
    MethodInfo methodInfo = ReflectionsUtils.GetSetterMethodInfo(propertyInfo);
    return (ReflectionsUtils.SetDelegate) ((source, value) => methodInfo.Invoke(source, new object[1]
    {
      value
    }));
  }

  public static ReflectionsUtils.SetDelegate GetSetMethodByReflection(FieldInfo fieldInfo)
  {
    return (ReflectionsUtils.SetDelegate) ((source, value) => fieldInfo.SetValue(source, value));
  }

  public delegate object GetDelegate(object source);

  public delegate void SetDelegate(object source, object value);

  public delegate object ConstructorDelegate(params object[] args);

  public delegate TValue ThreadSafeDictionaryValueFactory<TKey, TValue>(TKey key);

  public sealed class ThreadSafeDictionary<TKey, TValue> : 
    IDictionary<TKey, TValue>,
    ICollection<KeyValuePair<TKey, TValue>>,
    IEnumerable<KeyValuePair<TKey, TValue>>,
    IEnumerable
  {
    private readonly object _lock = new object();
    private readonly ReflectionsUtils.ThreadSafeDictionaryValueFactory<TKey, TValue> _valueFactory;
    private Dictionary<TKey, TValue> _dictionary;

    public ICollection<TKey> Keys => (ICollection<TKey>) this._dictionary.Keys;

    public ICollection<TValue> Values => (ICollection<TValue>) this._dictionary.Values;

    public TValue this[TKey key]
    {
      get => this.Get(key);
      set => throw new NotImplementedException();
    }

    public int Count => this._dictionary.Count;

    public bool IsReadOnly => throw new NotImplementedException();

    public ThreadSafeDictionary(
      ReflectionsUtils.ThreadSafeDictionaryValueFactory<TKey, TValue> valueFactory)
    {
      this._valueFactory = valueFactory;
    }

    private TValue Get(TKey key)
    {
      TValue obj;
      return this._dictionary != null ? (this._dictionary.TryGetValue(key, out obj) ? obj : this.AddValue(key)) : this.AddValue(key);
    }

    private TValue AddValue(TKey key)
    {
      TValue obj1 = this._valueFactory(key);
      lock (this._lock)
      {
        if (this._dictionary == null)
        {
          this._dictionary = new Dictionary<TKey, TValue>();
          this._dictionary[key] = obj1;
        }
        else
        {
          TValue obj2;
          if (this._dictionary.TryGetValue(key, out obj2))
            return obj2;
          this._dictionary = new Dictionary<TKey, TValue>((IDictionary<TKey, TValue>) this._dictionary)
          {
            [key] = obj1
          };
        }
      }
      return obj1;
    }

    public void Add(TKey key, TValue value) => throw new NotImplementedException();

    public bool ContainsKey(TKey key) => this._dictionary.ContainsKey(key);

    public bool Remove(TKey key) => throw new NotImplementedException();

    public bool TryGetValue(TKey key, out TValue value)
    {
      value = this[key];
      return true;
    }

    public void Add(KeyValuePair<TKey, TValue> item) => throw new NotImplementedException();

    public void Clear() => throw new NotImplementedException();

    public bool Contains(KeyValuePair<TKey, TValue> item) => throw new NotImplementedException();

    public void CopyTo(KeyValuePair<TKey, TValue>[] array, int arrayIndex)
    {
      throw new NotImplementedException();
    }

    public bool Remove(KeyValuePair<TKey, TValue> item) => throw new NotImplementedException();

    public IEnumerator<KeyValuePair<TKey, TValue>> GetEnumerator()
    {
      return (IEnumerator<KeyValuePair<TKey, TValue>>) this._dictionary.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator() => (IEnumerator) this._dictionary.GetEnumerator();
  }
}
