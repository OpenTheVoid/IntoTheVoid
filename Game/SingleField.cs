// Decompiled with JetBrains decompiler
// Type: SingleField
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
[SerializeField]
public class SingleField
{
  public FieldType m_type;
  public string m_content;
  public string m_enumType;

  public SingleField()
  {
    this.m_type = FieldType.String;
    this.m_content = "";
  }

  public SingleField(FieldType type, string content, string enumType)
  {
    this.m_type = type;
    this.m_content = content;
    this.m_enumType = enumType;
    if (content != null)
      return;
    this.Reset();
  }

  public SingleField(string contrnt)
  {
    this.m_type = FieldType.String;
    this.m_content = contrnt;
  }

  public SingleField(int contrnt)
  {
    this.m_type = FieldType.Int;
    this.m_content = contrnt.ToString();
  }

  public SingleField(float content)
  {
    this.m_type = FieldType.Float;
    this.m_content = content.ToString();
  }

  public SingleField(bool content)
  {
    this.m_type = FieldType.Bool;
    this.m_content = content.ToString();
  }

  public SingleField(Vector2 content)
  {
    this.m_type = FieldType.Vector2;
    this.m_content = content.ToSaveString();
  }

  public SingleField(Vector3 content)
  {
    this.m_type = FieldType.Vector3;
    this.m_content = content.ToSaveString();
  }

  public SingleField(Color content)
  {
    this.m_type = FieldType.Color;
    this.m_content = content.ToSaveString();
  }

  public SingleField(List<string> content)
  {
    this.m_type = FieldType.StringArray;
    this.m_content = content.ToSaveString();
  }

  public SingleField(Dictionary<int, int> content)
  {
    this.m_type = FieldType.DictionaryIntInt;
    this.m_content = content.ToSaveString();
  }

  public SingleField(Dictionary<int, string> content)
  {
    this.m_type = FieldType.DictionaryIntString;
    this.m_content = content.ToSaveString();
  }

  public SingleField(Enum content)
  {
    this.m_type = FieldType.Enum;
    this.m_enumType = content.GetType().Name;
    this.m_content = content.ToString();
  }

  public void Reset()
  {
    switch (this.m_type)
    {
      case FieldType.Bool:
        this.m_content = false.ToString();
        break;
      case FieldType.Int:
        this.m_content = 0.ToString();
        break;
      case FieldType.Float:
        this.m_content = 0.0f.ToString();
        break;
      case FieldType.Vector2:
        this.m_content = Vector2.zero.ToSaveString();
        break;
      case FieldType.Vector3:
        this.m_content = Vector3.zero.ToSaveString();
        break;
      case FieldType.Color:
        this.m_content = Color.white.ToSaveString();
        break;
      case FieldType.Enum:
        if (!(this.m_enumType != "") || this.m_enumType == null)
          throw new Exception("EnumType is Null! ");
        this.m_content = Enum.GetValues(this.GetEnumType()).GetValue(0).ToString();
        break;
    }
  }

  public string GetShowString()
  {
    switch (this.m_type)
    {
      case FieldType.Bool:
        return this.GetBool().ToString();
      case FieldType.Int:
        return this.GetInt().ToString();
      case FieldType.Float:
        return this.GetFloat().ToString();
      case FieldType.Vector2:
        return this.GetVector2().ToString();
      case FieldType.Vector3:
        return this.GetVector3().ToString();
      case FieldType.Color:
        return this.GetColor().ToString();
      case FieldType.Enum:
        return this.GetEnum().ToString();
      case FieldType.DictionaryIntInt:
        return this.GetDictionaryIntInt().ToString();
      case FieldType.DictionaryIntString:
        return this.GetDictionaryIntString().ToString();
      default:
        return this.m_content;
    }
  }

  public int GetInt() => int.Parse(this.m_content);

  public Dictionary<int, int> GetDictionaryIntInt()
  {
    return ParseTool.String2DictionaryIntInt(this.m_content);
  }

  public Dictionary<int, string> GetDictionaryIntString()
  {
    return ParseTool.String2DictionaryIntString(this.m_content);
  }

  public float GetFloat() => float.Parse(this.m_content);

  public bool GetBool() => bool.Parse(this.m_content);

  public string GetString() => this.m_content;

  public string[] GetStringArray() => ParseTool.String2StringArray(this.m_content);

  public Vector2 GetVector2() => ParseTool.String2Vector2(this.m_content);

  public Vector3 GetVector3() => ParseTool.String2Vector3(this.m_content);

  public Color GetColor() => ParseTool.String2Color(this.m_content);

  public T GetEnum<T>() where T : struct => (T) Enum.Parse(typeof (T), this.m_content);

  public Enum GetEnum()
  {
    if (this.m_content == null && this.m_content == "")
      throw new Exception("GetEnum Fail Content is null !");
    if (this.GetEnumType() == (System.Type) null)
      throw new Exception($"GetEnum Fail GetEnumType() is null !　->{this.m_enumType}<-");
    try
    {
      return (Enum) Enum.Parse(this.GetEnumType(), this.m_content);
    }
    catch (Exception ex)
    {
      throw new Exception($"Enum Parse Fail! EnumType is ->{this.m_enumType}<-  GetEnumType() is ->{this.GetEnumType()?.ToString()}<- Content is ->{this.m_content}<-\n{ex.ToString()}");
    }
  }

  public System.Type GetEnumType() => System.Type.GetType(this.m_enumType);
}
