// Decompiled with JetBrains decompiler
// Type: EasyExcel.EERowData
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

#nullable disable
namespace EasyExcel;

[Serializable]
public abstract class EERowData
{
  private static readonly Dictionary<System.Type, FieldInfo[]> _cachedFields = new Dictionary<System.Type, FieldInfo[]>();

  public object GetKeyFieldValue()
  {
    FieldInfo rowDataKeyField = EEUtility.GetRowDataKeyField(this.GetType());
    return !(rowDataKeyField == (FieldInfo) null) ? rowDataKeyField.GetValue((object) this) : (object) null;
  }

  public abstract void OnAfterSerialized();

  protected bool TryParse<T>(string raw, out T ret) where T : Enum
  {
    if (string.IsNullOrEmpty(raw))
      raw = "Null";
    ret = (T) Enum.Parse(typeof (T), raw);
    return true;
  }

  protected bool TryParse(string raw, out string ret)
  {
    ret = raw;
    return true;
  }

  protected bool TryParse(string raw, out int ret) => int.TryParse(raw, out ret);

  protected bool TryParse(string raw, out float ret) => float.TryParse(raw, out ret);

  protected bool TryParse(string raw, out double ret) => double.TryParse(raw, out ret);

  protected bool TryParse(string raw, out bool ret) => bool.TryParse(raw, out ret);

  protected bool TryParse(string raw, out long ret) => long.TryParse(raw, out ret);

  protected bool TryParse(string raw, out Vector2 ret)
  {
    ret = Vector2.zero;
    string[] strArray = raw.Split("_", StringSplitOptions.None);
    for (int index = 0; index < strArray.Length; ++index)
    {
      float result;
      if (float.TryParse(strArray[index], out result))
      {
        switch (index)
        {
          case 0:
            ret.x = result;
            continue;
          case 1:
            ret.y = result;
            continue;
          default:
            continue;
        }
      }
    }
    return true;
  }

  protected bool TryParse(string raw, out Vector3 ret)
  {
    ret = Vector3.zero;
    string[] strArray = raw.Split("_", StringSplitOptions.None);
    for (int index = 0; index < strArray.Length; ++index)
    {
      float result;
      if (float.TryParse(strArray[index], out result))
      {
        switch (index)
        {
          case 0:
            ret.x = result;
            continue;
          case 1:
            ret.y = result;
            continue;
          case 2:
            ret.z = result;
            continue;
          default:
            continue;
        }
      }
    }
    return true;
  }

  public Vector2 ArrayToVector2(int[] array)
  {
    Vector2 vector2 = Vector2.zero;
    if (array != null)
    {
      int x = 0;
      int y = 0;
      for (int index = 0; index < array.Length; ++index)
      {
        switch (index)
        {
          case 0:
            x = array[0];
            break;
          case 1:
            y = array[1];
            break;
        }
      }
      vector2 = new Vector2((float) x, (float) y);
    }
    return vector2;
  }

  public Vector3 ArrayToVector3(int[] array)
  {
    Vector3 vector3 = Vector3.zero;
    if (array != null)
    {
      int x = 0;
      int y = 0;
      int z = 0;
      for (int index = 0; index < array.Length; ++index)
      {
        switch (index)
        {
          case 0:
            x = array[0];
            break;
          case 1:
            y = array[1];
            break;
          case 2:
            z = array[2];
            break;
        }
      }
      vector3 = new Vector3((float) x, (float) y, (float) z);
    }
    return vector3;
  }

  public Vector2 ArrayToVector2(float[] array)
  {
    Vector2 vector2 = Vector2.zero;
    if (array != null)
    {
      float x = 0.0f;
      float y = 0.0f;
      for (int index = 0; index < array.Length; ++index)
      {
        switch (index)
        {
          case 0:
            x = array[0];
            break;
          case 1:
            y = array[1];
            break;
        }
      }
      vector2 = new Vector2(x, y);
    }
    return vector2;
  }

  public Vector3 ArrayToVector3(float[] array)
  {
    Vector3 vector3 = Vector3.zero;
    if (array != null)
    {
      float x = 0.0f;
      float y = 0.0f;
      float z = 0.0f;
      for (int index = 0; index < array.Length; ++index)
      {
        switch (index)
        {
          case 0:
            x = array[0];
            break;
          case 1:
            y = array[1];
            break;
          case 2:
            z = array[2];
            break;
        }
      }
      vector3 = new Vector3(x, y, z);
    }
    return vector3;
  }

  protected void OptimizeStringFields()
  {
    System.Type type = this.GetType();
    FieldInfo[] array;
    if (!EERowData._cachedFields.TryGetValue(type, out array))
    {
      FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
      List<FieldInfo> fieldInfoList = new List<FieldInfo>(fields.Length);
      foreach (FieldInfo fieldInfo in fields)
      {
        if ((fieldInfo.IsPublic || CustomAttributeExtensions.GetCustomAttribute<SerializeField>((MemberInfo) fieldInfo) != null) && (fieldInfo.FieldType == typeof (string) || fieldInfo.FieldType == typeof (string[])))
          fieldInfoList.Add(fieldInfo);
      }
      array = fieldInfoList.ToArray();
      EERowData._cachedFields.Add(type, array);
    }
    foreach (FieldInfo fieldInfo in array)
    {
      if (fieldInfo.FieldType == typeof (string))
      {
        string str = (string) fieldInfo.GetValue((object) this);
        if (!string.IsNullOrEmpty(str))
          fieldInfo.SetValue((object) this, (object) string.Intern(str));
      }
      else
      {
        string[] strArray = (string[]) fieldInfo.GetValue((object) this);
        if (strArray != null)
        {
          for (int index = 0; index < strArray.Length; ++index)
          {
            if (!string.IsNullOrEmpty(strArray[index]))
              strArray[index] = string.Intern(strArray[index]);
          }
        }
      }
    }
  }
}
