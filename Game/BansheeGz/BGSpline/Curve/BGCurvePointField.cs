// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Curve.BGCurvePointField
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace BansheeGz.BGSpline.Curve;

[Serializable]
public class BGCurvePointField : MonoBehaviour
{
  [SerializeField]
  private BGCurve curve;
  [SerializeField]
  private string fieldName;
  [SerializeField]
  private BGCurvePointField.TypeEnum type;

  public string FieldName
  {
    get => this.fieldName;
    set
    {
      if (string.Equals(this.FieldName, value))
        return;
      BGCurvePointField.CheckName(this.curve, value, true);
      this.curve.FireBeforeChange("field name is changed");
      this.fieldName = value;
      this.curve.PrivateUpdateFieldsValuesIndexes();
      this.curve.FireChange(BGCurveChangedArgs.GetInstance(this.curve, BGCurveChangedArgs.ChangeTypeEnum.Fields, "field name is changed"), sender: (object) this);
    }
  }

  public BGCurvePointField.TypeEnum Type => this.type;

  public BGCurve Curve => this.curve;

  public void Init(BGCurve curve, string fieldName, BGCurvePointField.TypeEnum type)
  {
    if (!string.IsNullOrEmpty(this.fieldName))
      throw new UnityException("You can not init twice.");
    BGCurvePointField.CheckName(curve, fieldName, true);
    this.curve = curve;
    this.fieldName = fieldName;
    this.type = type;
  }

  public static string CheckName(BGCurve curve, string name, bool throwException = false)
  {
    string message = (string) null;
    if (string.IsNullOrEmpty(name))
      message = "Field's name can not be null";
    else if (name.Length > 16 /*0x10*/)
    {
      message = $"Name should be 16 chars max. Current name has {name.Length.ToString()} chars.";
    }
    else
    {
      char ch1 = name[0];
      if ((ch1 < 'A' || ch1 > 'Z') && (ch1 < 'a' || ch1 > 'z'))
      {
        message = "Name should start with a English letter.";
      }
      else
      {
        for (int index = 1; index < name.Length; ++index)
        {
          char ch2 = name[index];
          if ((ch2 < 'A' || ch2 > 'Z') && (ch2 < 'a' || ch2 > 'z') && (ch2 < '0' || ch2 > '9'))
          {
            message = "Name should contain English letters or numbers only.";
            break;
          }
        }
        if (message == null && curve.HasField(name))
          message = $"Field with name '{name}' already exists.";
      }
    }
    return !throwException || message == null ? message : throw new UnityException(message);
  }

  protected bool Equals(BGCurvePointField other)
  {
    return object.Equals((object) this.curve, (object) other.curve) && string.Equals(this.fieldName, other.fieldName);
  }

  public override bool Equals(object obj)
  {
    if (obj == null)
      return false;
    if (this == obj)
      return true;
    return !(obj.GetType() != this.GetType()) && this.Equals((BGCurvePointField) obj);
  }

  public override int GetHashCode()
  {
    return ((UnityEngine.Object) this.curve != (UnityEngine.Object) null ? this.curve.GetHashCode() : 0) ^ (this.fieldName != null ? this.fieldName.GetHashCode() : 0);
  }

  public override string ToString() => this.fieldName;

  public enum TypeEnum
  {
    Bool = 0,
    Int = 1,
    Float = 2,
    String = 3,
    Vector3 = 100, // 0x00000064
    Bounds = 101, // 0x00000065
    Color = 102, // 0x00000066
    Quaternion = 103, // 0x00000067
    AnimationCurve = 200, // 0x000000C8
    GameObject = 201, // 0x000000C9
    Component = 202, // 0x000000CA
    BGCurve = 300, // 0x0000012C
    BGCurvePointComponent = 301, // 0x0000012D
    BGCurvePointGO = 302, // 0x0000012E
  }
}
