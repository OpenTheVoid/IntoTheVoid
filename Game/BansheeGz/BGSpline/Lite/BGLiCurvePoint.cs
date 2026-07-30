// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Lite.BGLiCurvePoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BansheeGz.BGSpline.Curve;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace BansheeGz.BGSpline.Lite;

[Serializable]
public class BGLiCurvePoint
{
  private BGLiCurve curve;
  private Vector3 positionLocal;
  private Vector3 controlFirstLocal;
  private Vector3 controlSecondLocal;
  private BGCurvePoint.ControlTypeEnum controlType;
  private Transform pointTransform;
  private BGLiCurvePoint.FieldsValues[] fieldsValues;

  public BGLiCurvePoint(BGLiCurve curve, Vector3 position, bool useWorldCoordinates = false)
    : this(curve, position, BGCurvePoint.ControlTypeEnum.Absent, useWorldCoordinates)
  {
  }

  public BGLiCurvePoint(
    BGLiCurve curve,
    Vector3 position,
    BGCurvePoint.ControlTypeEnum controlType,
    bool useWorldCoordinates = false)
    : this(curve, position, controlType, Vector3.zero, Vector3.zero, useWorldCoordinates)
  {
  }

  public BGLiCurvePoint(
    BGLiCurve curve,
    Vector3 position,
    BGCurvePoint.ControlTypeEnum controlType,
    Vector3 controlFirst,
    Vector3 controlSecond,
    bool useWorldCoordinates = false)
    : this(curve, (Transform) null, position, controlType, controlFirst, controlSecond, useWorldCoordinates)
  {
  }

  public BGLiCurvePoint(
    BGLiCurve curve,
    Transform pointTransform,
    Vector3 position,
    BGCurvePoint.ControlTypeEnum controlType,
    Vector3 controlFirst,
    Vector3 controlSecond,
    bool useWorldCoordinates = false)
  {
    this.curve = curve;
    this.controlType = controlType;
    this.pointTransform = pointTransform;
    if (useWorldCoordinates)
    {
      this.positionLocal = curve.InverseTransformPoint(position);
      this.controlFirstLocal = curve.InverseTransformDirection(controlFirst - position);
      this.controlSecondLocal = curve.InverseTransformDirection(controlSecond - position);
    }
    else
    {
      this.positionLocal = position;
      this.controlFirstLocal = controlFirst;
      this.controlSecondLocal = controlSecond;
    }
  }

  public BGLiCurve Curve => this.curve;

  public BGLiCurvePoint.FieldsValues PrivateValuesForFields
  {
    get
    {
      if (this.fieldsValues == null || this.fieldsValues.Length < 1 || this.fieldsValues[0] == null)
        this.fieldsValues = new BGLiCurvePoint.FieldsValues[1]
        {
          new BGLiCurvePoint.FieldsValues()
        };
      return this.fieldsValues[0];
    }
    set
    {
      if (this.fieldsValues == null || this.fieldsValues.Length < 1 || this.fieldsValues[0] == null)
        this.fieldsValues = new BGLiCurvePoint.FieldsValues[1]
        {
          new BGLiCurvePoint.FieldsValues()
        };
      this.fieldsValues[0] = value;
    }
  }

  public Vector3 PositionLocal
  {
    get
    {
      return !((UnityEngine.Object) this.pointTransform == (UnityEngine.Object) null) ? this.curve.InverseTransformPoint(this.pointTransform.position) : this.positionLocal;
    }
    set => this.SetPosition(value);
  }

  public Vector3 PositionLocalTransformed
  {
    get
    {
      return !((UnityEngine.Object) this.pointTransform == (UnityEngine.Object) null) ? this.pointTransform.position - this.curve.position : this.curve.TransformPoint(this.positionLocal) - this.curve.position;
    }
    set => this.SetPosition(value + this.curve.position, true);
  }

  public Vector3 PositionWorld
  {
    get
    {
      return !((UnityEngine.Object) this.pointTransform == (UnityEngine.Object) null) ? this.pointTransform.position : this.curve.TransformPoint(this.positionLocal);
    }
    set => this.SetPosition(value, true);
  }

  public Vector3 ControlFirstLocal
  {
    get => this.controlFirstLocal;
    set => this.SetControlFirstLocal(value);
  }

  public Vector3 ControlFirstLocalTransformed
  {
    get
    {
      return !((UnityEngine.Object) this.pointTransform == (UnityEngine.Object) null) ? this.pointTransform.TransformVector(this.controlFirstLocal) : this.curve.TransformVector(this.controlFirstLocal);
    }
    set
    {
      this.SetControlFirstLocal((UnityEngine.Object) this.pointTransform == (UnityEngine.Object) null ? this.curve.InverseTransformVector(value) : this.pointTransform.InverseTransformVector(value));
    }
  }

  public Vector3 ControlFirstWorld
  {
    get
    {
      return (UnityEngine.Object) this.pointTransform == (UnityEngine.Object) null ? this.curve.TransformPoint(new Vector3(this.positionLocal.x + this.controlFirstLocal.x, this.positionLocal.y + this.controlFirstLocal.y, this.positionLocal.z + this.controlFirstLocal.z)) : this.pointTransform.position + this.pointTransform.TransformVector(this.controlFirstLocal);
    }
    set
    {
      this.SetControlFirstLocal((UnityEngine.Object) this.pointTransform == (UnityEngine.Object) null ? this.curve.InverseTransformPoint(value) - this.positionLocal : this.pointTransform.InverseTransformVector(value - this.pointTransform.position));
    }
  }

  public Vector3 ControlSecondLocal
  {
    get => this.controlSecondLocal;
    set => this.SetControlSecondLocal(value);
  }

  public Vector3 ControlSecondLocalTransformed
  {
    get
    {
      return !((UnityEngine.Object) this.pointTransform == (UnityEngine.Object) null) ? this.pointTransform.TransformVector(this.controlSecondLocal) : this.curve.TransformVector(this.controlSecondLocal);
    }
    set
    {
      this.SetControlSecondLocal((UnityEngine.Object) this.pointTransform == (UnityEngine.Object) null ? this.curve.InverseTransformVector(value) : this.pointTransform.InverseTransformVector(value));
    }
  }

  public Vector3 ControlSecondWorld
  {
    get
    {
      return (UnityEngine.Object) this.pointTransform == (UnityEngine.Object) null ? this.curve.TransformPoint(new Vector3(this.positionLocal.x + this.controlSecondLocal.x, this.positionLocal.y + this.controlSecondLocal.y, this.positionLocal.z + this.controlSecondLocal.z)) : this.pointTransform.position + this.pointTransform.TransformVector(this.controlSecondLocal);
    }
    set
    {
      this.SetControlSecondLocal((UnityEngine.Object) this.pointTransform == (UnityEngine.Object) null ? this.curve.InverseTransformPoint(value) - this.positionLocal : this.pointTransform.InverseTransformVector(value - this.pointTransform.position));
    }
  }

  public BGCurvePoint.ControlTypeEnum ControlType
  {
    get => this.controlType;
    set
    {
      if (this.controlType == value)
        return;
      this.curve.FireBeforeChange("point control type is changed");
      this.controlType = value;
      if (this.controlType == BGCurvePoint.ControlTypeEnum.BezierSymmetrical)
        this.controlSecondLocal = -this.controlFirstLocal;
      this.curve.FireChange(this.curve.UseEventsArgs ? BGLiCurveChangedArgs.GetInstance(this.Curve, this, "point control type is changed") : (BGLiCurveChangedArgs) null, sender: (object) this);
    }
  }

  public Transform PointTransform
  {
    get => this.pointTransform;
    set
    {
      if ((UnityEngine.Object) this.pointTransform == (UnityEngine.Object) value)
        return;
      this.curve.FireBeforeChange("point transform is changed");
      int num = !((UnityEngine.Object) this.pointTransform == (UnityEngine.Object) null) ? 0 : ((UnityEngine.Object) value != (UnityEngine.Object) null ? 1 : 0);
      bool flag = (UnityEngine.Object) value == (UnityEngine.Object) null && (UnityEngine.Object) this.pointTransform != (UnityEngine.Object) null;
      Vector3 localTransformed1 = this.ControlFirstLocalTransformed;
      Vector3 localTransformed2 = this.ControlSecondLocalTransformed;
      Vector3 positionWorld = this.PositionWorld;
      this.pointTransform = value;
      if ((UnityEngine.Object) this.pointTransform != (UnityEngine.Object) null)
      {
        this.pointTransform.position = positionWorld;
        this.controlFirstLocal = this.pointTransform.InverseTransformVector(localTransformed1);
        this.controlSecondLocal = this.pointTransform.InverseTransformVector(localTransformed2);
      }
      else
      {
        this.positionLocal = this.curve.InverseTransformPoint(positionWorld);
        this.controlFirstLocal = this.curve.InverseTransformVector(localTransformed1);
        this.controlSecondLocal = this.curve.InverseTransformVector(localTransformed2);
      }
      if (num != 0)
        this.curve.PrivateTransformForPointAdded(this.curve.IndexOf(this));
      else if (flag)
        this.curve.PrivateTransformForPointRemoved(this.curve.IndexOf(this));
      this.curve.FireChange(this.curve.UseEventsArgs ? BGLiCurveChangedArgs.GetInstance(this.Curve, this, "point transform is changed") : (BGLiCurveChangedArgs) null, sender: (object) this);
    }
  }

  public T GetField<T>(string name)
  {
    System.Type type = typeof (T);
    return (T) this.GetField(name, type);
  }

  public float GetFloat(string name)
  {
    return this.PrivateValuesForFields.floatValues[this.curve.IndexOfFieldValue(name)];
  }

  public bool GetBool(string name)
  {
    return this.PrivateValuesForFields.boolValues[this.curve.IndexOfFieldValue(name)];
  }

  public int GetInt(string name)
  {
    return this.PrivateValuesForFields.intValues[this.curve.IndexOfFieldValue(name)];
  }

  public Vector3 GetVector3(string name)
  {
    return this.PrivateValuesForFields.vector3Values[this.curve.IndexOfFieldValue(name)];
  }

  public Quaternion GetQuaternion(string name)
  {
    return this.PrivateValuesForFields.quaternionValues[this.curve.IndexOfFieldValue(name)];
  }

  public Bounds GetBounds(string name)
  {
    return this.PrivateValuesForFields.boundsValues[this.curve.IndexOfFieldValue(name)];
  }

  public Color GetColor(string name)
  {
    return this.PrivateValuesForFields.colorValues[this.curve.IndexOfFieldValue(name)];
  }

  public object GetField(string name, System.Type type)
  {
    return BGLiCurvePoint.FieldTypes.GetField(this.curve, type, name, this.PrivateValuesForFields);
  }

  public void SetField<T>(string name, T value) => this.SetField(name, (object) value, typeof (T));

  public void SetField(string name, object value, System.Type type)
  {
    this.curve.FireBeforeChange("point field value is changed");
    BGLiCurvePoint.FieldTypes.SetField(this.curve, type, name, value, this.PrivateValuesForFields);
    this.curve.FireChange(this.curve.UseEventsArgs ? BGLiCurveChangedArgs.GetInstance(this.Curve, this, "point field value is changed") : (BGLiCurveChangedArgs) null, sender: (object) this);
  }

  public void SetFloat(string name, float value)
  {
    this.curve.FireBeforeChange("point field value is changed");
    this.PrivateValuesForFields.floatValues[this.curve.IndexOfFieldValue(name)] = value;
    this.curve.FireChange(this.curve.UseEventsArgs ? BGLiCurveChangedArgs.GetInstance(this.Curve, this, "point field value is changed") : (BGLiCurveChangedArgs) null, sender: (object) this);
  }

  public void SetBool(string name, bool value)
  {
    this.curve.FireBeforeChange("point field value is changed");
    this.PrivateValuesForFields.boolValues[this.curve.IndexOfFieldValue(name)] = value;
    this.curve.FireChange(this.curve.UseEventsArgs ? BGLiCurveChangedArgs.GetInstance(this.Curve, this, "point field value is changed") : (BGLiCurveChangedArgs) null, sender: (object) this);
  }

  public void SetInt(string name, int value)
  {
    this.curve.FireBeforeChange("point field value is changed");
    this.PrivateValuesForFields.intValues[this.curve.IndexOfFieldValue(name)] = value;
    this.curve.FireChange(this.curve.UseEventsArgs ? BGLiCurveChangedArgs.GetInstance(this.Curve, this, "point field value is changed") : (BGLiCurveChangedArgs) null, sender: (object) this);
  }

  public void SetVector3(string name, Vector3 value)
  {
    this.curve.FireBeforeChange("point field value is changed");
    this.PrivateValuesForFields.vector3Values[this.curve.IndexOfFieldValue(name)] = value;
    this.curve.FireChange(this.curve.UseEventsArgs ? BGLiCurveChangedArgs.GetInstance(this.Curve, this, "point field value is changed") : (BGLiCurveChangedArgs) null, sender: (object) this);
  }

  public void SetQuaternion(string name, Quaternion value)
  {
    this.curve.FireBeforeChange("point field value is changed");
    this.PrivateValuesForFields.quaternionValues[this.curve.IndexOfFieldValue(name)] = value;
    this.curve.FireChange(this.curve.UseEventsArgs ? BGLiCurveChangedArgs.GetInstance(this.Curve, this, "point field value is changed") : (BGLiCurveChangedArgs) null, sender: (object) this);
  }

  public void SetBounds(string name, Bounds value)
  {
    this.curve.FireBeforeChange("point field value is changed");
    this.PrivateValuesForFields.boundsValues[this.curve.IndexOfFieldValue(name)] = value;
    this.curve.FireChange(this.curve.UseEventsArgs ? BGLiCurveChangedArgs.GetInstance(this.Curve, this, "point field value is changed") : (BGLiCurveChangedArgs) null, sender: (object) this);
  }

  public void SetColor(string name, Color value)
  {
    this.curve.FireBeforeChange("point field value is changed");
    this.PrivateValuesForFields.colorValues[this.curve.IndexOfFieldValue(name)] = value;
    this.curve.FireChange(this.curve.UseEventsArgs ? BGLiCurveChangedArgs.GetInstance(this.Curve, this, "point field value is changed") : (BGLiCurveChangedArgs) null, sender: (object) this);
  }

  public Vector3 Get(BGLiCurvePoint.FieldEnum field)
  {
    Vector3 vector3;
    switch (field)
    {
      case BGLiCurvePoint.FieldEnum.PositionWorld:
        vector3 = this.PositionWorld;
        break;
      case BGLiCurvePoint.FieldEnum.PositionLocal:
        vector3 = this.positionLocal;
        break;
      case BGLiCurvePoint.FieldEnum.ControlFirstWorld:
        vector3 = this.ControlFirstWorld;
        break;
      case BGLiCurvePoint.FieldEnum.ControlFirstLocal:
        vector3 = this.controlFirstLocal;
        break;
      case BGLiCurvePoint.FieldEnum.ControlSecondWorld:
        vector3 = this.ControlSecondWorld;
        break;
      default:
        vector3 = this.controlSecondLocal;
        break;
    }
    return vector3;
  }

  public override string ToString() => $"Point [localPosition={this.positionLocal.ToString()}]";

  private void SetPosition(Vector3 value, bool worldSpaceIsUsed = false)
  {
    this.curve.FireBeforeChange("point position is changed");
    if (this.curve.SnapType != BGLiCurve.SnapTypeEnum.Off)
    {
      if (worldSpaceIsUsed)
      {
        this.curve.ApplySnapping(ref value);
      }
      else
      {
        Vector3 pos = this.curve.TransformPoint(value);
        if (this.curve.ApplySnapping(ref pos))
          value = this.curve.InverseTransformPoint(pos);
      }
    }
    if ((UnityEngine.Object) this.pointTransform == (UnityEngine.Object) null)
      this.positionLocal = !worldSpaceIsUsed ? value : this.curve.InverseTransformPoint(value);
    else
      this.pointTransform.position = worldSpaceIsUsed ? value : this.curve.TransformPoint(value);
    this.curve.FireChange(this.curve.UseEventsArgs ? BGLiCurveChangedArgs.GetInstance(this.Curve, this, "point position is changed") : (BGLiCurveChangedArgs) null, sender: (object) this);
  }

  private void SetControlFirstLocal(Vector3 value)
  {
    this.curve.FireBeforeChange("point control is changed");
    if (this.controlType == BGCurvePoint.ControlTypeEnum.BezierSymmetrical)
      this.controlSecondLocal = -value;
    this.controlFirstLocal = value;
    this.curve.FireChange(this.curve.UseEventsArgs ? BGLiCurveChangedArgs.GetInstance(this.Curve, this, "point control is changed") : (BGLiCurveChangedArgs) null, sender: (object) this);
  }

  private void SetControlSecondLocal(Vector3 value)
  {
    this.curve.FireBeforeChange("point control is changed");
    if (this.controlType == BGCurvePoint.ControlTypeEnum.BezierSymmetrical)
      this.controlFirstLocal = -value;
    this.controlSecondLocal = value;
    this.curve.FireChange(this.curve.UseEventsArgs ? BGLiCurveChangedArgs.GetInstance(this.Curve, this, "point control is changed") : (BGLiCurveChangedArgs) null, sender: (object) this);
  }

  public static void PrivateFieldDeleted(
    BGLiCurvePointField field,
    int indexOfField,
    BGLiCurvePoint.FieldsValues fieldsValues)
  {
    switch (field.Type)
    {
      case BGLiCurvePointField.TypeEnum.Bool:
        BGLiCurvePoint.Ensure<bool>(ref fieldsValues.boolValues);
        fieldsValues.boolValues = BGLiCurve.Remove<bool>(fieldsValues.boolValues, indexOfField);
        break;
      case BGLiCurvePointField.TypeEnum.Int:
        BGLiCurvePoint.Ensure<int>(ref fieldsValues.intValues);
        fieldsValues.intValues = BGLiCurve.Remove<int>(fieldsValues.intValues, indexOfField);
        break;
      case BGLiCurvePointField.TypeEnum.Float:
        BGLiCurvePoint.Ensure<float>(ref fieldsValues.floatValues);
        fieldsValues.floatValues = BGLiCurve.Remove<float>(fieldsValues.floatValues, indexOfField);
        break;
      case BGLiCurvePointField.TypeEnum.String:
        BGLiCurvePoint.Ensure<string>(ref fieldsValues.stringValues);
        fieldsValues.stringValues = BGLiCurve.Remove<string>(fieldsValues.stringValues, indexOfField);
        break;
      case BGLiCurvePointField.TypeEnum.Vector3:
        BGLiCurvePoint.Ensure<Vector3>(ref fieldsValues.vector3Values);
        fieldsValues.vector3Values = BGLiCurve.Remove<Vector3>(fieldsValues.vector3Values, indexOfField);
        break;
      case BGLiCurvePointField.TypeEnum.Bounds:
        BGLiCurvePoint.Ensure<Bounds>(ref fieldsValues.boundsValues);
        fieldsValues.boundsValues = BGLiCurve.Remove<Bounds>(fieldsValues.boundsValues, indexOfField);
        break;
      case BGLiCurvePointField.TypeEnum.Color:
        BGLiCurvePoint.Ensure<Color>(ref fieldsValues.colorValues);
        fieldsValues.colorValues = BGLiCurve.Remove<Color>(fieldsValues.colorValues, indexOfField);
        break;
      case BGLiCurvePointField.TypeEnum.Quaternion:
        BGLiCurvePoint.Ensure<Quaternion>(ref fieldsValues.quaternionValues);
        fieldsValues.quaternionValues = BGLiCurve.Remove<Quaternion>(fieldsValues.quaternionValues, indexOfField);
        break;
      case BGLiCurvePointField.TypeEnum.AnimationCurve:
        BGLiCurvePoint.Ensure<AnimationCurve>(ref fieldsValues.animationCurveValues);
        fieldsValues.animationCurveValues = BGLiCurve.Remove<AnimationCurve>(fieldsValues.animationCurveValues, indexOfField);
        break;
      case BGLiCurvePointField.TypeEnum.GameObject:
        BGLiCurvePoint.Ensure<GameObject>(ref fieldsValues.gameObjectValues);
        fieldsValues.gameObjectValues = BGLiCurve.Remove<GameObject>(fieldsValues.gameObjectValues, indexOfField);
        break;
      case BGLiCurvePointField.TypeEnum.Component:
        BGLiCurvePoint.Ensure<Component>(ref fieldsValues.componentValues);
        fieldsValues.componentValues = BGLiCurve.Remove<Component>(fieldsValues.componentValues, indexOfField);
        break;
      case BGLiCurvePointField.TypeEnum.BGCurve:
        BGLiCurvePoint.Ensure<BGLiCurve>(ref fieldsValues.bgCurveValues);
        fieldsValues.bgCurveValues = BGLiCurve.Remove<BGLiCurve>(fieldsValues.bgCurveValues, indexOfField);
        break;
      default:
        throw new ArgumentOutOfRangeException("field.Type", (object) field.Type, "Unsupported type " + field.Type.ToString());
    }
  }

  public static void PrivateFieldAdded(
    BGLiCurvePointField field,
    BGLiCurvePoint.FieldsValues fieldsValues)
  {
    System.Type type = BGLiCurvePoint.FieldTypes.GetType(field.Type);
    object instance = BGReflectionAdapter.IsValueType(type) ? Activator.CreateInstance(type) : (object) null;
    switch (field.Type)
    {
      case BGLiCurvePointField.TypeEnum.Bool:
        BGLiCurvePoint.Ensure<bool>(ref fieldsValues.boolValues);
        fieldsValues.boolValues = BGLiCurve.Insert<bool>(fieldsValues.boolValues, fieldsValues.boolValues.Length, (bool) instance);
        break;
      case BGLiCurvePointField.TypeEnum.Int:
        BGLiCurvePoint.Ensure<int>(ref fieldsValues.intValues);
        fieldsValues.intValues = BGLiCurve.Insert<int>(fieldsValues.intValues, fieldsValues.intValues.Length, (int) instance);
        break;
      case BGLiCurvePointField.TypeEnum.Float:
        BGLiCurvePoint.Ensure<float>(ref fieldsValues.floatValues);
        fieldsValues.floatValues = BGLiCurve.Insert<float>(fieldsValues.floatValues, fieldsValues.floatValues.Length, (float) instance);
        break;
      case BGLiCurvePointField.TypeEnum.String:
        BGLiCurvePoint.Ensure<string>(ref fieldsValues.stringValues);
        fieldsValues.stringValues = BGLiCurve.Insert<string>(fieldsValues.stringValues, fieldsValues.stringValues.Length, (string) instance);
        break;
      case BGLiCurvePointField.TypeEnum.Vector3:
        BGLiCurvePoint.Ensure<Vector3>(ref fieldsValues.vector3Values);
        fieldsValues.vector3Values = BGLiCurve.Insert<Vector3>(fieldsValues.vector3Values, fieldsValues.vector3Values.Length, (Vector3) instance);
        break;
      case BGLiCurvePointField.TypeEnum.Bounds:
        BGLiCurvePoint.Ensure<Bounds>(ref fieldsValues.boundsValues);
        fieldsValues.boundsValues = BGLiCurve.Insert<Bounds>(fieldsValues.boundsValues, fieldsValues.boundsValues.Length, (Bounds) instance);
        break;
      case BGLiCurvePointField.TypeEnum.Color:
        BGLiCurvePoint.Ensure<Color>(ref fieldsValues.colorValues);
        fieldsValues.colorValues = BGLiCurve.Insert<Color>(fieldsValues.colorValues, fieldsValues.colorValues.Length, (Color) instance);
        break;
      case BGLiCurvePointField.TypeEnum.Quaternion:
        BGLiCurvePoint.Ensure<Quaternion>(ref fieldsValues.quaternionValues);
        fieldsValues.quaternionValues = BGLiCurve.Insert<Quaternion>(fieldsValues.quaternionValues, fieldsValues.quaternionValues.Length, (Quaternion) instance);
        break;
      case BGLiCurvePointField.TypeEnum.AnimationCurve:
        BGLiCurvePoint.Ensure<AnimationCurve>(ref fieldsValues.animationCurveValues);
        fieldsValues.animationCurveValues = BGLiCurve.Insert<AnimationCurve>(fieldsValues.animationCurveValues, fieldsValues.animationCurveValues.Length, (AnimationCurve) instance);
        break;
      case BGLiCurvePointField.TypeEnum.GameObject:
        BGLiCurvePoint.Ensure<GameObject>(ref fieldsValues.gameObjectValues);
        fieldsValues.gameObjectValues = BGLiCurve.Insert<GameObject>(fieldsValues.gameObjectValues, fieldsValues.gameObjectValues.Length, (GameObject) instance);
        break;
      case BGLiCurvePointField.TypeEnum.Component:
        BGLiCurvePoint.Ensure<Component>(ref fieldsValues.componentValues);
        fieldsValues.componentValues = BGLiCurve.Insert<Component>(fieldsValues.componentValues, fieldsValues.componentValues.Length, (Component) instance);
        break;
      case BGLiCurvePointField.TypeEnum.BGCurve:
        BGLiCurvePoint.Ensure<BGLiCurve>(ref fieldsValues.bgCurveValues);
        fieldsValues.bgCurveValues = BGLiCurve.Insert<BGLiCurve>(fieldsValues.bgCurveValues, fieldsValues.bgCurveValues.Length, (BGLiCurve) instance);
        break;
      default:
        throw new ArgumentOutOfRangeException("field.Type", (object) field.Type, "Unsupported type " + field.Type.ToString());
    }
  }

  private static void Ensure<T>(ref T[] array)
  {
    if (array != null)
      return;
    array = new T[0];
  }

  public enum FieldEnum
  {
    PositionWorld,
    PositionLocal,
    ControlFirstWorld,
    ControlFirstLocal,
    ControlSecondWorld,
    ControlSecondLocal,
  }

  [Serializable]
  public sealed class FieldsValues
  {
    public bool[] boolValues;
    public int[] intValues;
    public float[] floatValues;
    public string[] stringValues;
    public Vector3[] vector3Values;
    public Bounds[] boundsValues;
    public Color[] colorValues;
    public Quaternion[] quaternionValues;
    public AnimationCurve[] animationCurveValues;
    public GameObject[] gameObjectValues;
    public Component[] componentValues;
    public BGLiCurve[] bgCurveValues;
  }

  public static class FieldTypes
  {
    private static readonly Dictionary<System.Type, Func<BGLiCurvePoint.FieldsValues, int, object>> type2fieldGetter = new Dictionary<System.Type, Func<BGLiCurvePoint.FieldsValues, int, object>>();
    private static readonly Dictionary<System.Type, Action<BGLiCurvePoint.FieldsValues, int, object>> type2fieldSetter = new Dictionary<System.Type, Action<BGLiCurvePoint.FieldsValues, int, object>>();
    private static readonly Dictionary<BGLiCurvePointField.TypeEnum, System.Type> type2Type = new Dictionary<BGLiCurvePointField.TypeEnum, System.Type>();

    static FieldTypes()
    {
      BGLiCurvePoint.FieldTypes.Register(BGLiCurvePointField.TypeEnum.Bool, typeof (bool), (Func<BGLiCurvePoint.FieldsValues, int, object>) ((value, index) => (object) value.boolValues[index]), (Action<BGLiCurvePoint.FieldsValues, int, object>) ((value, index, o) => value.boolValues[index] = Convert.ToBoolean(o)));
      BGLiCurvePoint.FieldTypes.Register(BGLiCurvePointField.TypeEnum.Int, typeof (int), (Func<BGLiCurvePoint.FieldsValues, int, object>) ((value, index) => (object) value.intValues[index]), (Action<BGLiCurvePoint.FieldsValues, int, object>) ((value, index, o) => value.intValues[index] = Convert.ToInt32(o)));
      BGLiCurvePoint.FieldTypes.Register(BGLiCurvePointField.TypeEnum.Float, typeof (float), (Func<BGLiCurvePoint.FieldsValues, int, object>) ((value, index) => (object) value.floatValues[index]), (Action<BGLiCurvePoint.FieldsValues, int, object>) ((value, index, o) => value.floatValues[index] = Convert.ToSingle(o)));
      BGLiCurvePoint.FieldTypes.Register(BGLiCurvePointField.TypeEnum.String, typeof (string), (Func<BGLiCurvePoint.FieldsValues, int, object>) ((value, index) => (object) value.stringValues[index]), (Action<BGLiCurvePoint.FieldsValues, int, object>) ((value, index, o) => value.stringValues[index] = (string) o));
      BGLiCurvePoint.FieldTypes.Register(BGLiCurvePointField.TypeEnum.Vector3, typeof (Vector3), (Func<BGLiCurvePoint.FieldsValues, int, object>) ((value, index) => (object) value.vector3Values[index]), (Action<BGLiCurvePoint.FieldsValues, int, object>) ((value, index, o) => value.vector3Values[index] = (Vector3) o));
      BGLiCurvePoint.FieldTypes.Register(BGLiCurvePointField.TypeEnum.Bounds, typeof (Bounds), (Func<BGLiCurvePoint.FieldsValues, int, object>) ((value, index) => (object) value.boundsValues[index]), (Action<BGLiCurvePoint.FieldsValues, int, object>) ((value, index, o) => value.boundsValues[index] = (Bounds) o));
      BGLiCurvePoint.FieldTypes.Register(BGLiCurvePointField.TypeEnum.Quaternion, typeof (Quaternion), (Func<BGLiCurvePoint.FieldsValues, int, object>) ((value, index) => (object) value.quaternionValues[index]), (Action<BGLiCurvePoint.FieldsValues, int, object>) ((value, index, o) => value.quaternionValues[index] = (Quaternion) o));
      BGLiCurvePoint.FieldTypes.Register(BGLiCurvePointField.TypeEnum.Color, typeof (Color), (Func<BGLiCurvePoint.FieldsValues, int, object>) ((value, index) => (object) value.colorValues[index]), (Action<BGLiCurvePoint.FieldsValues, int, object>) ((value, index, o) => value.colorValues[index] = (Color) o));
      BGLiCurvePoint.FieldTypes.Register(BGLiCurvePointField.TypeEnum.AnimationCurve, typeof (AnimationCurve), (Func<BGLiCurvePoint.FieldsValues, int, object>) ((value, index) => (object) value.animationCurveValues[index]), (Action<BGLiCurvePoint.FieldsValues, int, object>) ((value, index, o) => value.animationCurveValues[index] = (AnimationCurve) o));
      BGLiCurvePoint.FieldTypes.Register(BGLiCurvePointField.TypeEnum.GameObject, typeof (GameObject), (Func<BGLiCurvePoint.FieldsValues, int, object>) ((value, index) => (object) value.gameObjectValues[index]), (Action<BGLiCurvePoint.FieldsValues, int, object>) ((value, index, o) => value.gameObjectValues[index] = (GameObject) o));
      BGLiCurvePoint.FieldTypes.Register(BGLiCurvePointField.TypeEnum.Component, typeof (Component), (Func<BGLiCurvePoint.FieldsValues, int, object>) ((value, index) => (object) value.componentValues[index]), (Action<BGLiCurvePoint.FieldsValues, int, object>) ((value, index, o) => value.componentValues[index] = (Component) o));
      BGLiCurvePoint.FieldTypes.Register(BGLiCurvePointField.TypeEnum.BGCurve, typeof (BGLiCurve), (Func<BGLiCurvePoint.FieldsValues, int, object>) ((value, index) => (object) value.bgCurveValues[index]), (Action<BGLiCurvePoint.FieldsValues, int, object>) ((value, index, o) => value.bgCurveValues[index] = (BGLiCurve) o));
    }

    private static void Register(
      BGLiCurvePointField.TypeEnum typeEnum,
      System.Type type,
      Func<BGLiCurvePoint.FieldsValues, int, object> getter,
      Action<BGLiCurvePoint.FieldsValues, int, object> setter)
    {
      BGLiCurvePoint.FieldTypes.type2Type[typeEnum] = type;
      BGLiCurvePoint.FieldTypes.type2fieldGetter[type] = getter;
      BGLiCurvePoint.FieldTypes.type2fieldSetter[type] = setter;
    }

    public static System.Type GetType(BGLiCurvePointField.TypeEnum type)
    {
      return BGLiCurvePoint.FieldTypes.type2Type[type];
    }

    public static object GetField(
      BGLiCurve curve,
      System.Type type,
      string name,
      BGLiCurvePoint.FieldsValues values)
    {
      Func<BGLiCurvePoint.FieldsValues, int, object> func;
      if (!BGLiCurvePoint.FieldTypes.type2fieldGetter.TryGetValue(type, out func))
        throw new UnityException("Unsupported type for a field, type= " + type?.ToString());
      return func(values, BGLiCurvePoint.FieldTypes.IndexOfFieldRelative(curve, name));
    }

    public static void SetField(
      BGLiCurve curve,
      System.Type type,
      string name,
      object value,
      BGLiCurvePoint.FieldsValues values)
    {
      Action<BGLiCurvePoint.FieldsValues, int, object> action;
      if (!BGLiCurvePoint.FieldTypes.type2fieldSetter.TryGetValue(type, out action))
        throw new UnityException("Unsupported type for a field, type= " + type?.ToString());
      action(values, BGLiCurvePoint.FieldTypes.IndexOfFieldRelative(curve, name), value);
    }

    private static int IndexOfFieldRelative(BGLiCurve curve, string name)
    {
      int num = curve.IndexOfFieldValue(name);
      return num >= 0 ? num : throw new UnityException("Can not find a field with name " + name);
    }
  }
}
