// Decompiled with JetBrains decompiler
// Type: Serializer
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text;

#nullable disable
public class Serializer
{
  private StringBuilder m_builder;
  private bool m_includeTypeInfoForDerivedTypes;
  private bool m_prettyPrint;
  private bool m_includePrivateFields;
  private BindingFlags m_fieldFlags;
  private string m_prefix;

  public static string Serialize(
    object obj,
    bool includeTypeInfoForDerivedTypes = false,
    bool prettyPrint = false,
    bool includePrivateFields = false)
  {
    Serializer serializer = new Serializer(includeTypeInfoForDerivedTypes, prettyPrint, includePrivateFields);
    serializer.SerializeValue(obj);
    return serializer.GetJson();
  }

  private Serializer(
    bool includeTypeInfoForDerivedTypes,
    bool prettyPrint,
    bool includePrivateFields)
  {
    this.m_builder = new StringBuilder();
    this.m_includeTypeInfoForDerivedTypes = includeTypeInfoForDerivedTypes;
    this.m_prettyPrint = prettyPrint;
    this.m_includePrivateFields = includePrivateFields;
    this.m_prefix = "";
    this.m_fieldFlags = (BindingFlags) (20 | (this.m_includePrivateFields ? 32 /*0x20*/ : 0));
  }

  private string GetJson() => this.m_builder.ToString();

  private void Indent()
  {
    if (!this.m_prettyPrint)
      return;
    this.m_prefix += "  ";
  }

  private void Outdent()
  {
    if (!this.m_prettyPrint)
      return;
    this.m_prefix = this.m_prefix.Substring(2);
  }

  private void AddIndent()
  {
    if (!this.m_prettyPrint)
      return;
    this.m_builder.Append(this.m_prefix);
  }

  private void AddLine()
  {
    if (!this.m_prettyPrint)
      return;
    this.m_builder.Append("\n");
  }

  private void AddSpace()
  {
    if (!this.m_prettyPrint)
      return;
    this.m_builder.Append(" ");
  }

  private void SerializeValue(object obj)
  {
    if (obj == null)
    {
      this.m_builder.Append("undefined");
    }
    else
    {
      Type type = obj.GetType();
      if (type.IsArray)
        this.SerializeArray(obj);
      else if (Deserializer.IsGenericList(type))
      {
        Type genericArgument = type.GetGenericArguments()[0];
        MethodInfo methodInfo = typeof (Enumerable).GetMethod("Cast").MakeGenericMethod(genericArgument);
        this.SerializeArray(typeof (Enumerable).GetMethod("ToArray").MakeGenericMethod(genericArgument).Invoke((object) null, new object[1]
        {
          methodInfo.Invoke((object) null, new object[1]
          {
            obj
          })
        }));
      }
      else if (type.IsEnum)
        this.SerializeString(obj.ToString());
      else if (type == typeof (string))
        this.SerializeString(obj as string);
      else if (type == typeof (char))
        this.SerializeString(obj.ToString());
      else if (type == typeof (bool))
        this.m_builder.Append((bool) obj ? "true" : "false");
      else if (type == typeof (bool))
      {
        this.m_builder.Append((bool) obj ? "true" : "false");
        this.m_builder.Append(Convert.ChangeType(obj, typeof (string)));
      }
      else if (type == typeof (int))
        this.m_builder.Append(obj);
      else if (type == typeof (byte))
        this.m_builder.Append(obj);
      else if (type == typeof (sbyte))
        this.m_builder.Append(obj);
      else if (type == typeof (short))
        this.m_builder.Append(obj);
      else if (type == typeof (ushort))
        this.m_builder.Append(obj);
      else if (type == typeof (int))
        this.m_builder.Append(obj);
      else if (type == typeof (uint))
        this.m_builder.Append(obj);
      else if (type == typeof (long))
        this.m_builder.Append(obj);
      else if (type == typeof (ulong))
        this.m_builder.Append(obj);
      else if (type == typeof (float))
        this.m_builder.Append(((float) obj).ToString("R", (IFormatProvider) CultureInfo.InvariantCulture));
      else if (type == typeof (double))
        this.m_builder.Append(((double) obj).ToString("R", (IFormatProvider) CultureInfo.InvariantCulture));
      else if (type == typeof (float))
        this.m_builder.Append(((float) obj).ToString("R", (IFormatProvider) CultureInfo.InvariantCulture));
      else if (type == typeof (double))
        this.m_builder.Append(((double) obj).ToString("R", (IFormatProvider) CultureInfo.InvariantCulture));
      else if (type.IsValueType)
      {
        this.SerializeObject(obj);
      }
      else
      {
        if (!type.IsClass)
          throw new InvalidOperationException("unsupport type: " + type.Name);
        this.SerializeObject(obj);
      }
    }
  }

  private void SerializeArray(object obj)
  {
    this.m_builder.Append("[");
    this.AddLine();
    this.Indent();
    Array array = obj as Array;
    bool flag = true;
    foreach (object obj1 in array)
    {
      if (!flag)
      {
        this.m_builder.Append(",");
        this.AddLine();
      }
      this.AddIndent();
      this.SerializeValue(obj1);
      flag = false;
    }
    this.AddLine();
    this.Outdent();
    this.AddIndent();
    this.m_builder.Append("]");
  }

  private void SerializeDictionary(IDictionary obj)
  {
    bool flag = true;
    foreach (object key in (IEnumerable) obj.Keys)
    {
      if (!flag)
      {
        this.m_builder.Append(',');
        this.AddLine();
      }
      this.AddIndent();
      this.SerializeString(key.ToString());
      this.m_builder.Append(':');
      this.AddSpace();
      this.SerializeValue(obj[key]);
      flag = false;
    }
  }

  private void SerializeObject(object obj)
  {
    this.m_builder.Append("{");
    this.AddLine();
    this.Indent();
    bool flag = true;
    if (this.m_includeTypeInfoForDerivedTypes)
    {
      Type type = obj.GetType();
      Type baseType = type.BaseType;
      if (baseType != (Type) null && baseType != typeof (object))
      {
        this.AddIndent();
        this.SerializeString("$dotNetType");
        this.m_builder.Append(":");
        this.AddSpace();
        this.SerializeString(type.AssemblyQualifiedName);
      }
    }
    if (obj is IDictionary dictionary)
    {
      this.SerializeDictionary(dictionary);
    }
    else
    {
      foreach (FieldInfo field in obj.GetType().GetFields(this.m_fieldFlags))
      {
        if (!field.IsStatic)
        {
          object obj1 = field.GetValue(obj);
          if (obj1 != null)
          {
            if (!flag)
            {
              this.m_builder.Append(",");
              this.AddLine();
            }
            this.AddIndent();
            this.SerializeString(field.Name);
            this.m_builder.Append(":");
            this.AddSpace();
            this.SerializeValue(obj1);
            flag = false;
          }
        }
      }
    }
    this.AddLine();
    this.Outdent();
    this.AddIndent();
    this.m_builder.Append("}");
  }

  private void SerializeString(string str)
  {
    this.m_builder.Append('"');
    foreach (char ch in str.ToCharArray())
    {
      switch (ch)
      {
        case '\b':
          this.m_builder.Append("\\b");
          break;
        case '\t':
          this.m_builder.Append("\\t");
          break;
        case '\n':
          this.m_builder.Append("\\n");
          break;
        case '\f':
          this.m_builder.Append("\\f");
          break;
        case '\r':
          this.m_builder.Append("\\r");
          break;
        case '"':
          this.m_builder.Append("\\\"");
          break;
        case '\\':
          this.m_builder.Append("\\\\");
          break;
        default:
          int int32 = Convert.ToInt32(ch);
          if (int32 >= 32 /*0x20*/ && int32 <= 126)
          {
            this.m_builder.Append(ch);
            break;
          }
          this.m_builder.Append("\\u");
          this.m_builder.Append(int32.ToString("x4"));
          break;
      }
    }
    this.m_builder.Append('"');
  }
}
