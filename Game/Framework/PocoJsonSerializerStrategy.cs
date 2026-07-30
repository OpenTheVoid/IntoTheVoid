// Decompiled with JetBrains decompiler
// Type: Framework.PocoJsonSerializerStrategy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.CodeDom.Compiler;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;

#nullable disable
namespace Framework;

[GeneratedCode("simple-json", "1.0.0")]
public class PocoJsonSerializerStrategy : IJsonSerializerStrategy
{
  internal IDictionary<Type, ReflectionsUtils.ConstructorDelegate> ConstructorCache;
  internal IDictionary<Type, IDictionary<string, ReflectionsUtils.GetDelegate>> GetCache;
  internal IDictionary<Type, IDictionary<string, KeyValuePair<Type, ReflectionsUtils.SetDelegate>>> SetCache;
  internal static readonly Type[] EmptyTypes = new Type[0];
  internal static readonly Type[] ArrayConstructorParameterTypes = new Type[1]
  {
    typeof (int)
  };
  private static readonly string[] Iso8601Format = new string[3]
  {
    "yyyy-MM-dd\\THH:mm:ss.FFFFFFF\\Z",
    "yyyy-MM-dd\\THH:mm:ss\\Z",
    "yyyy-MM-dd\\THH:mm:ssK"
  };

  public PocoJsonSerializerStrategy()
  {
    this.ConstructorCache = (IDictionary<Type, ReflectionsUtils.ConstructorDelegate>) new ReflectionsUtils.ThreadSafeDictionary<Type, ReflectionsUtils.ConstructorDelegate>(new ReflectionsUtils.ThreadSafeDictionaryValueFactory<Type, ReflectionsUtils.ConstructorDelegate>(this.ContructorDelegateFactory));
    this.GetCache = (IDictionary<Type, IDictionary<string, ReflectionsUtils.GetDelegate>>) new ReflectionsUtils.ThreadSafeDictionary<Type, IDictionary<string, ReflectionsUtils.GetDelegate>>(new ReflectionsUtils.ThreadSafeDictionaryValueFactory<Type, IDictionary<string, ReflectionsUtils.GetDelegate>>(this.GetterValueFactory));
    this.SetCache = (IDictionary<Type, IDictionary<string, KeyValuePair<Type, ReflectionsUtils.SetDelegate>>>) new ReflectionsUtils.ThreadSafeDictionary<Type, IDictionary<string, KeyValuePair<Type, ReflectionsUtils.SetDelegate>>>(new ReflectionsUtils.ThreadSafeDictionaryValueFactory<Type, IDictionary<string, KeyValuePair<Type, ReflectionsUtils.SetDelegate>>>(this.SetterValueFactory));
  }

  protected virtual string MapClrMemberNameToJsonFieldName(string clrPropertyName)
  {
    return clrPropertyName;
  }

  internal virtual ReflectionsUtils.ConstructorDelegate ContructorDelegateFactory(Type key)
  {
    return ReflectionsUtils.GetContructor(key, !key.IsArray ? PocoJsonSerializerStrategy.EmptyTypes : PocoJsonSerializerStrategy.ArrayConstructorParameterTypes);
  }

  internal virtual IDictionary<string, ReflectionsUtils.GetDelegate> GetterValueFactory(Type type)
  {
    IDictionary<string, ReflectionsUtils.GetDelegate> dictionary = (IDictionary<string, ReflectionsUtils.GetDelegate>) new Dictionary<string, ReflectionsUtils.GetDelegate>();
    foreach (PropertyInfo property in ReflectionsUtils.GetProperties(type))
    {
      if (property.CanRead && property.CanWrite)
      {
        MethodInfo getterMethodInfo = ReflectionsUtils.GetGetterMethodInfo(property);
        if (!getterMethodInfo.IsStatic && getterMethodInfo.IsPublic)
          dictionary[this.MapClrMemberNameToJsonFieldName(property.Name)] = ReflectionsUtils.GetGetMethod(property);
      }
    }
    foreach (FieldInfo field in ReflectionsUtils.GetFields(type))
    {
      if (!field.IsStatic && field.IsPublic)
        dictionary[this.MapClrMemberNameToJsonFieldName(field.Name)] = ReflectionsUtils.GetGetMethod(field);
    }
    return dictionary;
  }

  internal virtual IDictionary<string, KeyValuePair<Type, ReflectionsUtils.SetDelegate>> SetterValueFactory(
    Type type)
  {
    IDictionary<string, KeyValuePair<Type, ReflectionsUtils.SetDelegate>> dictionary = (IDictionary<string, KeyValuePair<Type, ReflectionsUtils.SetDelegate>>) new Dictionary<string, KeyValuePair<Type, ReflectionsUtils.SetDelegate>>();
    foreach (PropertyInfo property in ReflectionsUtils.GetProperties(type))
    {
      if (property.CanWrite)
      {
        MethodInfo setterMethodInfo = ReflectionsUtils.GetSetterMethodInfo(property);
        if (!setterMethodInfo.IsStatic && setterMethodInfo.IsPublic)
          dictionary[this.MapClrMemberNameToJsonFieldName(property.Name)] = new KeyValuePair<Type, ReflectionsUtils.SetDelegate>(property.PropertyType, ReflectionsUtils.GetSetMethod(property));
      }
    }
    foreach (FieldInfo field in ReflectionsUtils.GetFields(type))
    {
      if (!field.IsInitOnly && !field.IsStatic && field.IsPublic)
        dictionary[this.MapClrMemberNameToJsonFieldName(field.Name)] = new KeyValuePair<Type, ReflectionsUtils.SetDelegate>(field.FieldType, ReflectionsUtils.GetSetMethod(field));
    }
    return dictionary;
  }

  public virtual bool TrySerializeNonPrimitiveObject(object input, out object output)
  {
    return this.TrySerializeKnownTypes(input, out output) || this.TrySerializeUnknownTypes(input, out output);
  }

  public virtual object DeserializeObject(object value, Type type)
  {
    if (type == (Type) null)
      throw new ArgumentNullException(nameof (type));
    string str = Convert.ToString(value);
    object obj1;
    if (type == typeof (Guid) && string.IsNullOrEmpty(str))
      obj1 = (object) new Guid();
    else if (value == null)
    {
      obj1 = (object) null;
    }
    else
    {
      object source = (object) null;
      switch (str)
      {
        case null:
          if (value is bool)
            return value;
          break;
        case "":
          source = !(type == typeof (Guid)) ? (!ReflectionsUtils.IsNullableType(type) || !(Nullable.GetUnderlyingType(type) == typeof (Guid)) ? (object) str : (object) null) : (object) new Guid();
          if (!ReflectionsUtils.IsNullableType(type) && Nullable.GetUnderlyingType(type) == typeof (Guid))
            return (object) str;
          break;
        default:
          if (type.IsEnum)
            return Enum.Parse(type, str);
          if (type == typeof (DateTime) || ReflectionsUtils.IsNullableType(type) && Nullable.GetUnderlyingType(type) == typeof (DateTime))
            return (object) DateTime.ParseExact(str, PocoJsonSerializerStrategy.Iso8601Format, (IFormatProvider) CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
          if (type == typeof (DateTimeOffset) || ReflectionsUtils.IsNullableType(type) && Nullable.GetUnderlyingType(type) == typeof (DateTimeOffset))
            return (object) DateTimeOffset.ParseExact(str, PocoJsonSerializerStrategy.Iso8601Format, (IFormatProvider) CultureInfo.InvariantCulture, DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal);
          if (type == typeof (Guid) || ReflectionsUtils.IsNullableType(type) && Nullable.GetUnderlyingType(type) == typeof (Guid))
            return (object) new Guid(str);
          return type == typeof (Uri) ? (object) new Uri(str) : (object) str;
      }
      bool flag1 = value is long;
      bool flag2 = value is double;
      if (flag1 && type == typeof (long) || flag2 && type == typeof (double))
        obj1 = value;
      else if (flag2 && type != typeof (double) || flag1 && type != typeof (long))
      {
        object obj2 = !typeof (IConvertible).IsAssignableFrom(type) ? value : Convert.ChangeType(value, type, (IFormatProvider) CultureInfo.InvariantCulture);
        obj1 = !ReflectionsUtils.IsNullableType(type) ? obj2 : ReflectionsUtils.ToNullableType(obj2, type);
      }
      else
      {
        switch (value)
        {
          case IDictionary<string, object> dictionary1:
            if (ReflectionsUtils.IsTypeDictionary(type))
            {
              Type[] genericTypeArguments = ReflectionsUtils.GetGenericTypeArguments(type);
              Type type1 = genericTypeArguments[0];
              Type type2 = genericTypeArguments[1];
              IDictionary dictionary = (IDictionary) this.ConstructorCache[typeof (Dictionary<,>).MakeGenericType(type1, type2)]((object[]) null);
              foreach (KeyValuePair<string, object> keyValuePair in (IEnumerable<KeyValuePair<string, object>>) dictionary1)
                dictionary.Add((object) keyValuePair.Key, this.DeserializeObject(keyValuePair.Value, type2));
              source = (object) dictionary;
              break;
            }
            if (type == typeof (object))
            {
              source = value;
              break;
            }
            source = this.ConstructorCache[type]((object[]) null);
            using (IEnumerator<KeyValuePair<string, KeyValuePair<Type, ReflectionsUtils.SetDelegate>>> enumerator = this.SetCache[type].GetEnumerator())
            {
              while (enumerator.MoveNext())
              {
                KeyValuePair<string, KeyValuePair<Type, ReflectionsUtils.SetDelegate>> current = enumerator.Current;
                object obj3;
                if (dictionary1.TryGetValue(current.Key, out obj3))
                {
                  obj3 = this.DeserializeObject(obj3, current.Value.Key);
                  current.Value.Value(source, obj3);
                }
              }
              break;
            }
          case IList<object> objectList:
            IList list = (IList) null;
            if (type.IsArray)
            {
              list = (IList) this.ConstructorCache[type]((object) objectList.Count);
              int num = 0;
              foreach (object obj4 in (IEnumerable<object>) objectList)
                list[num++] = this.DeserializeObject(obj4, type.GetElementType());
            }
            else if (ReflectionsUtils.IsTypeGenericeCollectionInterface(type) || ReflectionsUtils.IsAssignableFrom(typeof (IList), type))
            {
              Type genericTypeArgument = ReflectionsUtils.GetGenericTypeArguments(type)[0];
              list = (IList) this.ConstructorCache[typeof (List<>).MakeGenericType(genericTypeArgument)]((object) objectList.Count);
              foreach (object obj5 in (IEnumerable<object>) objectList)
                list.Add(this.DeserializeObject(obj5, genericTypeArgument));
            }
            source = (object) list;
            break;
        }
        obj1 = source;
      }
    }
    return obj1;
  }

  protected virtual object SerializeEnum(Enum p)
  {
    return (object) Convert.ToString((object) p, (IFormatProvider) CultureInfo.InvariantCulture);
  }

  protected virtual bool TrySerializeKnownTypes(object input, out object output)
  {
    bool flag = true;
    switch (input)
    {
      case DateTime dateTime2:
        output = null;
        ref object local1 = ref output;
        DateTime dateTime1 = dateTime2;
        dateTime1 = dateTime1.ToUniversalTime();
        string str1 = dateTime1.ToString(PocoJsonSerializerStrategy.Iso8601Format[0], (IFormatProvider) CultureInfo.InvariantCulture);
        local1 = (object) str1;
        break;
      case DateTimeOffset dateTimeOffset2:
        output = null;
        ref object local2 = ref output;
        DateTimeOffset dateTimeOffset1 = dateTimeOffset2;
        dateTimeOffset1 = dateTimeOffset1.ToUniversalTime();
        string str2 = dateTimeOffset1.ToString(PocoJsonSerializerStrategy.Iso8601Format[0], (IFormatProvider) CultureInfo.InvariantCulture);
        local2 = (object) str2;
        break;
      case Guid guid:
        output = (object) guid.ToString("D");
        break;
      default:
        if ((object) (input as Uri) != null)
        {
          output = (object) input.ToString();
          break;
        }
        if (input is Enum p)
        {
          output = this.SerializeEnum(p);
          break;
        }
        flag = false;
        output = (object) null;
        break;
    }
    return flag;
  }

  protected virtual bool TrySerializeUnknownTypes(object input, out object output)
  {
    if (input == null)
      throw new ArgumentNullException(nameof (input));
    output = (object) null;
    Type type = input.GetType();
    bool flag;
    if (type.FullName == null)
    {
      flag = false;
    }
    else
    {
      IDictionary<string, object> dictionary = (IDictionary<string, object>) new Dictionary<string, object>();
      foreach (KeyValuePair<string, ReflectionsUtils.GetDelegate> keyValuePair in (IEnumerable<KeyValuePair<string, ReflectionsUtils.GetDelegate>>) this.GetCache[type])
      {
        if (keyValuePair.Value != null)
          dictionary.Add(this.MapClrMemberNameToJsonFieldName(keyValuePair.Key), keyValuePair.Value(input));
      }
      output = (object) dictionary;
      flag = true;
    }
    return flag;
  }
}
