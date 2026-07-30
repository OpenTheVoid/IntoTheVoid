// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Curve.BGCurvePoint
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace BansheeGz.BGSpline.Curve;

[Serializable]
public class BGCurvePoint : BGCurvePointI
{
  [SerializeField]
  private BGCurvePoint.ControlTypeEnum controlType;
  [SerializeField]
  private Vector3 positionLocal;
  [SerializeField]
  private Vector3 controlFirstLocal;
  [SerializeField]
  private Vector3 controlSecondLocal;
  [SerializeField]
  private Transform pointTransform;
  [SerializeField]
  private BGCurve curve;
  [SerializeField]
  private BGCurvePoint.FieldsValues[] fieldsValues;

  public BGCurvePoint(BGCurve curve, Vector3 position, bool useWorldCoordinates = false)
    : this(curve, position, BGCurvePoint.ControlTypeEnum.Absent, useWorldCoordinates)
  {
  }

  public BGCurvePoint(
    BGCurve curve,
    Vector3 position,
    BGCurvePoint.ControlTypeEnum controlType,
    bool useWorldCoordinates = false)
    : this(curve, position, controlType, Vector3.zero, Vector3.zero, useWorldCoordinates)
  {
  }

  public BGCurvePoint(
    BGCurve curve,
    Vector3 position,
    BGCurvePoint.ControlTypeEnum controlType,
    Vector3 controlFirst,
    Vector3 controlSecond,
    bool useWorldCoordinates = false)
    : this(curve, (Transform) null, position, controlType, controlFirst, controlSecond, useWorldCoordinates)
  {
  }

  public BGCurvePoint(
    BGCurve curve,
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
      this.positionLocal = curve.transform.InverseTransformPoint(position);
      this.controlFirstLocal = curve.transform.InverseTransformDirection(controlFirst - position);
      this.controlSecondLocal = curve.transform.InverseTransformDirection(controlSecond - position);
    }
    else
    {
      this.positionLocal = position;
      this.controlFirstLocal = controlFirst;
      this.controlSecondLocal = controlSecond;
    }
  }

  public BGCurve Curve
  {
    get => this.curve;
    set => this.curve = value;
  }

  public BGCurvePoint.FieldsValues PrivateValuesForFields
  {
    get
    {
      if (this.fieldsValues == null || this.fieldsValues.Length < 1 || this.fieldsValues[0] == null)
        this.fieldsValues = new BGCurvePoint.FieldsValues[1]
        {
          new BGCurvePoint.FieldsValues()
        };
      return this.fieldsValues[0];
    }
    set
    {
      if (this.fieldsValues == null || this.fieldsValues.Length < 1 || this.fieldsValues[0] == null)
        this.fieldsValues = new BGCurvePoint.FieldsValues[1]
        {
          new BGCurvePoint.FieldsValues()
        };
      this.fieldsValues[0] = value;
    }
  }

  public Vector3 PositionLocal
  {
    get
    {
      return !((UnityEngine.Object) this.pointTransform == (UnityEngine.Object) null) ? this.curve.transform.InverseTransformPoint(this.pointTransform.position) : this.positionLocal;
    }
    set => this.SetPosition(value);
  }

  public Vector3 PositionLocalTransformed
  {
    get
    {
      return !((UnityEngine.Object) this.pointTransform == (UnityEngine.Object) null) ? this.pointTransform.position - this.curve.transform.position : this.curve.transform.TransformPoint(this.positionLocal) - this.curve.transform.position;
    }
    set => this.SetPosition(value + this.curve.transform.position, true);
  }

  public Vector3 PositionWorld
  {
    get
    {
      return !((UnityEngine.Object) this.pointTransform == (UnityEngine.Object) null) ? this.pointTransform.position : this.curve.transform.TransformPoint(this.positionLocal);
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
      return ((UnityEngine.Object) this.pointTransform == (UnityEngine.Object) null ? this.curve.transform : this.pointTransform).TransformVector(this.controlFirstLocal);
    }
    set
    {
      this.SetControlFirstLocal(((UnityEngine.Object) this.pointTransform == (UnityEngine.Object) null ? this.curve.transform : this.pointTransform).InverseTransformVector(value));
    }
  }

  public Vector3 ControlFirstWorld
  {
    get
    {
      return (UnityEngine.Object) this.pointTransform == (UnityEngine.Object) null ? this.curve.transform.TransformPoint(new Vector3(this.positionLocal.x + this.controlFirstLocal.x, this.positionLocal.y + this.controlFirstLocal.y, this.positionLocal.z + this.controlFirstLocal.z)) : this.pointTransform.position + this.pointTransform.TransformVector(this.controlFirstLocal);
    }
    set
    {
      this.SetControlFirstLocal((UnityEngine.Object) this.pointTransform == (UnityEngine.Object) null ? this.curve.transform.InverseTransformPoint(value) - this.positionLocal : this.pointTransform.InverseTransformVector(value - this.pointTransform.position));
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
      return ((UnityEngine.Object) this.pointTransform == (UnityEngine.Object) null ? this.curve.transform : this.pointTransform).TransformVector(this.controlSecondLocal);
    }
    set
    {
      this.SetControlSecondLocal(((UnityEngine.Object) this.pointTransform == (UnityEngine.Object) null ? this.curve.transform : this.pointTransform).InverseTransformVector(value));
    }
  }

  public Vector3 ControlSecondWorld
  {
    get
    {
      return (UnityEngine.Object) this.pointTransform == (UnityEngine.Object) null ? this.curve.transform.TransformPoint(new Vector3(this.positionLocal.x + this.controlSecondLocal.x, this.positionLocal.y + this.controlSecondLocal.y, this.positionLocal.z + this.controlSecondLocal.z)) : this.pointTransform.position + this.pointTransform.TransformVector(this.controlSecondLocal);
    }
    set
    {
      this.SetControlSecondLocal((UnityEngine.Object) this.pointTransform == (UnityEngine.Object) null ? this.curve.transform.InverseTransformPoint(value) - this.positionLocal : this.pointTransform.InverseTransformVector(value - this.pointTransform.position));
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
      this.curve.FireChange(this.curve.UseEventsArgs ? BGCurveChangedArgs.GetInstance(this.Curve, (BGCurvePointI) this, "point control type is changed") : (BGCurveChangedArgs) null, sender: (object) this);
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
        this.positionLocal = this.curve.transform.InverseTransformPoint(positionWorld);
        this.controlFirstLocal = this.curve.transform.InverseTransformVector(localTransformed1);
        this.controlSecondLocal = this.curve.transform.InverseTransformVector(localTransformed2);
      }
      if (num != 0)
        this.curve.PrivateTransformForPointAdded(this.curve.IndexOf((BGCurvePointI) this));
      else if (flag)
        this.curve.PrivateTransformForPointRemoved(this.curve.IndexOf((BGCurvePointI) this));
      this.curve.FireChange(this.curve.UseEventsArgs ? BGCurveChangedArgs.GetInstance(this.Curve, (BGCurvePointI) this, "point transform is changed") : (BGCurveChangedArgs) null, sender: (object) this);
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
    return BGCurvePoint.FieldTypes.GetField(this.curve, type, name, this.PrivateValuesForFields);
  }

  public void SetField<T>(string name, T value) => this.SetField(name, (object) value, typeof (T));

  public void SetField(string name, object value, System.Type type)
  {
    this.curve.FireBeforeChange("point field value is changed");
    BGCurvePoint.FieldTypes.SetField(this.curve, type, name, value, this.PrivateValuesForFields);
    this.curve.FireChange(this.curve.UseEventsArgs ? BGCurveChangedArgs.GetInstance(this.Curve, (BGCurvePointI) this, "point field value is changed") : (BGCurveChangedArgs) null, sender: (object) this);
  }

  public void SetFloat(string name, float value)
  {
    this.curve.FireBeforeChange("point field value is changed");
    this.PrivateValuesForFields.floatValues[this.curve.IndexOfFieldValue(name)] = value;
    this.curve.FireChange(this.curve.UseEventsArgs ? BGCurveChangedArgs.GetInstance(this.Curve, (BGCurvePointI) this, "point field value is changed") : (BGCurveChangedArgs) null, sender: (object) this);
  }

  public void SetBool(string name, bool value)
  {
    this.curve.FireBeforeChange("point field value is changed");
    this.PrivateValuesForFields.boolValues[this.curve.IndexOfFieldValue(name)] = value;
    this.curve.FireChange(this.curve.UseEventsArgs ? BGCurveChangedArgs.GetInstance(this.Curve, (BGCurvePointI) this, "point field value is changed") : (BGCurveChangedArgs) null, sender: (object) this);
  }

  public void SetInt(string name, int value)
  {
    this.curve.FireBeforeChange("point field value is changed");
    this.PrivateValuesForFields.intValues[this.curve.IndexOfFieldValue(name)] = value;
    this.curve.FireChange(this.curve.UseEventsArgs ? BGCurveChangedArgs.GetInstance(this.Curve, (BGCurvePointI) this, "point field value is changed") : (BGCurveChangedArgs) null, sender: (object) this);
  }

  public void SetVector3(string name, Vector3 value)
  {
    this.curve.FireBeforeChange("point field value is changed");
    this.PrivateValuesForFields.vector3Values[this.curve.IndexOfFieldValue(name)] = value;
    this.curve.FireChange(this.curve.UseEventsArgs ? BGCurveChangedArgs.GetInstance(this.Curve, (BGCurvePointI) this, "point field value is changed") : (BGCurveChangedArgs) null, sender: (object) this);
  }

  public void SetQuaternion(string name, Quaternion value)
  {
    this.curve.FireBeforeChange("point field value is changed");
    this.PrivateValuesForFields.quaternionValues[this.curve.IndexOfFieldValue(name)] = value;
    this.curve.FireChange(this.curve.UseEventsArgs ? BGCurveChangedArgs.GetInstance(this.Curve, (BGCurvePointI) this, "point field value is changed") : (BGCurveChangedArgs) null, sender: (object) this);
  }

  public void SetBounds(string name, Bounds value)
  {
    this.curve.FireBeforeChange("point field value is changed");
    this.PrivateValuesForFields.boundsValues[this.curve.IndexOfFieldValue(name)] = value;
    this.curve.FireChange(this.curve.UseEventsArgs ? BGCurveChangedArgs.GetInstance(this.Curve, (BGCurvePointI) this, "point field value is changed") : (BGCurveChangedArgs) null, sender: (object) this);
  }

  public void SetColor(string name, Color value)
  {
    this.curve.FireBeforeChange("point field value is changed");
    this.PrivateValuesForFields.colorValues[this.curve.IndexOfFieldValue(name)] = value;
    this.curve.FireChange(this.curve.UseEventsArgs ? BGCurveChangedArgs.GetInstance(this.Curve, (BGCurvePointI) this, "point field value is changed") : (BGCurveChangedArgs) null, sender: (object) this);
  }

  public Vector3 Get(BGCurvePoint.FieldEnum field)
  {
    Vector3 vector3;
    switch (field)
    {
      case BGCurvePoint.FieldEnum.PositionWorld:
        vector3 = this.PositionWorld;
        break;
      case BGCurvePoint.FieldEnum.PositionLocal:
        vector3 = this.positionLocal;
        break;
      case BGCurvePoint.FieldEnum.ControlFirstWorld:
        vector3 = this.ControlFirstWorld;
        break;
      case BGCurvePoint.FieldEnum.ControlFirstLocal:
        vector3 = this.controlFirstLocal;
        break;
      case BGCurvePoint.FieldEnum.ControlSecondWorld:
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
    if (this.curve.SnapType != BGCurve.SnapTypeEnum.Off)
    {
      if (worldSpaceIsUsed)
      {
        this.curve.ApplySnapping(ref value);
      }
      else
      {
        Vector3 pos = this.curve.transform.TransformPoint(value);
        if (this.curve.ApplySnapping(ref pos))
          value = this.curve.transform.InverseTransformPoint(pos);
      }
    }
    if ((UnityEngine.Object) this.pointTransform == (UnityEngine.Object) null)
      this.positionLocal = !worldSpaceIsUsed ? value : this.curve.transform.InverseTransformPoint(value);
    else
      this.pointTransform.position = worldSpaceIsUsed ? value : this.curve.transform.TransformPoint(value);
    this.curve.FireChange(this.curve.UseEventsArgs ? BGCurveChangedArgs.GetInstance(this.Curve, (BGCurvePointI) this, "point position is changed") : (BGCurveChangedArgs) null, sender: (object) this);
  }

  private void SetControlFirstLocal(Vector3 value)
  {
    this.curve.FireBeforeChange("point control is changed");
    if (this.controlType == BGCurvePoint.ControlTypeEnum.BezierSymmetrical)
      this.controlSecondLocal = -value;
    this.controlFirstLocal = value;
    this.curve.FireChange(this.curve.UseEventsArgs ? BGCurveChangedArgs.GetInstance(this.Curve, (BGCurvePointI) this, "point control is changed") : (BGCurveChangedArgs) null, sender: (object) this);
  }

  private void SetControlSecondLocal(Vector3 value)
  {
    this.curve.FireBeforeChange("point control is changed");
    if (this.controlType == BGCurvePoint.ControlTypeEnum.BezierSymmetrical)
      this.controlFirstLocal = -value;
    this.controlSecondLocal = value;
    this.curve.FireChange(this.curve.UseEventsArgs ? BGCurveChangedArgs.GetInstance(this.Curve, (BGCurvePointI) this, "point control is changed") : (BGCurveChangedArgs) null, sender: (object) this);
  }

  public static void PrivateFieldDeleted(
    BGCurvePointField field,
    int indexOfField,
    BGCurvePoint.FieldsValues fieldsValues)
  {
    switch (field.Type)
    {
      case BGCurvePointField.TypeEnum.Bool:
        BGCurvePoint.Ensure<bool>(ref fieldsValues.boolValues);
        fieldsValues.boolValues = BGCurve.Remove<bool>(fieldsValues.boolValues, indexOfField);
        break;
      case BGCurvePointField.TypeEnum.Int:
        BGCurvePoint.Ensure<int>(ref fieldsValues.intValues);
        fieldsValues.intValues = BGCurve.Remove<int>(fieldsValues.intValues, indexOfField);
        break;
      case BGCurvePointField.TypeEnum.Float:
        BGCurvePoint.Ensure<float>(ref fieldsValues.floatValues);
        fieldsValues.floatValues = BGCurve.Remove<float>(fieldsValues.floatValues, indexOfField);
        break;
      case BGCurvePointField.TypeEnum.String:
        BGCurvePoint.Ensure<string>(ref fieldsValues.stringValues);
        fieldsValues.stringValues = BGCurve.Remove<string>(fieldsValues.stringValues, indexOfField);
        break;
      case BGCurvePointField.TypeEnum.Vector3:
        BGCurvePoint.Ensure<Vector3>(ref fieldsValues.vector3Values);
        fieldsValues.vector3Values = BGCurve.Remove<Vector3>(fieldsValues.vector3Values, indexOfField);
        break;
      case BGCurvePointField.TypeEnum.Bounds:
        BGCurvePoint.Ensure<Bounds>(ref fieldsValues.boundsValues);
        fieldsValues.boundsValues = BGCurve.Remove<Bounds>(fieldsValues.boundsValues, indexOfField);
        break;
      case BGCurvePointField.TypeEnum.Color:
        BGCurvePoint.Ensure<Color>(ref fieldsValues.colorValues);
        fieldsValues.colorValues = BGCurve.Remove<Color>(fieldsValues.colorValues, indexOfField);
        break;
      case BGCurvePointField.TypeEnum.Quaternion:
        BGCurvePoint.Ensure<Quaternion>(ref fieldsValues.quaternionValues);
        fieldsValues.quaternionValues = BGCurve.Remove<Quaternion>(fieldsValues.quaternionValues, indexOfField);
        break;
      case BGCurvePointField.TypeEnum.AnimationCurve:
        BGCurvePoint.Ensure<AnimationCurve>(ref fieldsValues.animationCurveValues);
        fieldsValues.animationCurveValues = BGCurve.Remove<AnimationCurve>(fieldsValues.animationCurveValues, indexOfField);
        break;
      case BGCurvePointField.TypeEnum.GameObject:
        BGCurvePoint.Ensure<GameObject>(ref fieldsValues.gameObjectValues);
        fieldsValues.gameObjectValues = BGCurve.Remove<GameObject>(fieldsValues.gameObjectValues, indexOfField);
        break;
      case BGCurvePointField.TypeEnum.Component:
        BGCurvePoint.Ensure<Component>(ref fieldsValues.componentValues);
        fieldsValues.componentValues = BGCurve.Remove<Component>(fieldsValues.componentValues, indexOfField);
        break;
      case BGCurvePointField.TypeEnum.BGCurve:
        BGCurvePoint.Ensure<BGCurve>(ref fieldsValues.bgCurveValues);
        fieldsValues.bgCurveValues = BGCurve.Remove<BGCurve>(fieldsValues.bgCurveValues, indexOfField);
        break;
      case BGCurvePointField.TypeEnum.BGCurvePointComponent:
        BGCurvePoint.Ensure<BGCurvePointComponent>(ref fieldsValues.bgCurvePointComponentValues);
        fieldsValues.bgCurvePointComponentValues = BGCurve.Remove<BGCurvePointComponent>(fieldsValues.bgCurvePointComponentValues, indexOfField);
        break;
      default:
        throw new ArgumentOutOfRangeException("field.Type", (object) field.Type, "Unsupported type " + field.Type.ToString());
    }
  }

  public static void PrivateFieldAdded(
    BGCurvePointField field,
    BGCurvePoint.FieldsValues fieldsValues)
  {
    System.Type type = BGCurvePoint.FieldTypes.GetType(field.Type);
    object instance = BGReflectionAdapter.IsValueType(type) ? Activator.CreateInstance(type) : (object) null;
    switch (field.Type)
    {
      case BGCurvePointField.TypeEnum.Bool:
        BGCurvePoint.Ensure<bool>(ref fieldsValues.boolValues);
        fieldsValues.boolValues = BGCurve.Insert<bool>(fieldsValues.boolValues, fieldsValues.boolValues.Length, (bool) instance);
        break;
      case BGCurvePointField.TypeEnum.Int:
        BGCurvePoint.Ensure<int>(ref fieldsValues.intValues);
        fieldsValues.intValues = BGCurve.Insert<int>(fieldsValues.intValues, fieldsValues.intValues.Length, (int) instance);
        break;
      case BGCurvePointField.TypeEnum.Float:
        BGCurvePoint.Ensure<float>(ref fieldsValues.floatValues);
        fieldsValues.floatValues = BGCurve.Insert<float>(fieldsValues.floatValues, fieldsValues.floatValues.Length, (float) instance);
        break;
      case BGCurvePointField.TypeEnum.String:
        BGCurvePoint.Ensure<string>(ref fieldsValues.stringValues);
        fieldsValues.stringValues = BGCurve.Insert<string>(fieldsValues.stringValues, fieldsValues.stringValues.Length, (string) instance);
        break;
      case BGCurvePointField.TypeEnum.Vector3:
        BGCurvePoint.Ensure<Vector3>(ref fieldsValues.vector3Values);
        fieldsValues.vector3Values = BGCurve.Insert<Vector3>(fieldsValues.vector3Values, fieldsValues.vector3Values.Length, (Vector3) instance);
        break;
      case BGCurvePointField.TypeEnum.Bounds:
        BGCurvePoint.Ensure<Bounds>(ref fieldsValues.boundsValues);
        fieldsValues.boundsValues = BGCurve.Insert<Bounds>(fieldsValues.boundsValues, fieldsValues.boundsValues.Length, (Bounds) instance);
        break;
      case BGCurvePointField.TypeEnum.Color:
        BGCurvePoint.Ensure<Color>(ref fieldsValues.colorValues);
        fieldsValues.colorValues = BGCurve.Insert<Color>(fieldsValues.colorValues, fieldsValues.colorValues.Length, (Color) instance);
        break;
      case BGCurvePointField.TypeEnum.Quaternion:
        BGCurvePoint.Ensure<Quaternion>(ref fieldsValues.quaternionValues);
        fieldsValues.quaternionValues = BGCurve.Insert<Quaternion>(fieldsValues.quaternionValues, fieldsValues.quaternionValues.Length, (Quaternion) instance);
        break;
      case BGCurvePointField.TypeEnum.AnimationCurve:
        BGCurvePoint.Ensure<AnimationCurve>(ref fieldsValues.animationCurveValues);
        fieldsValues.animationCurveValues = BGCurve.Insert<AnimationCurve>(fieldsValues.animationCurveValues, fieldsValues.animationCurveValues.Length, (AnimationCurve) instance);
        break;
      case BGCurvePointField.TypeEnum.GameObject:
        BGCurvePoint.Ensure<GameObject>(ref fieldsValues.gameObjectValues);
        fieldsValues.gameObjectValues = BGCurve.Insert<GameObject>(fieldsValues.gameObjectValues, fieldsValues.gameObjectValues.Length, (GameObject) instance);
        break;
      case BGCurvePointField.TypeEnum.Component:
        BGCurvePoint.Ensure<Component>(ref fieldsValues.componentValues);
        fieldsValues.componentValues = BGCurve.Insert<Component>(fieldsValues.componentValues, fieldsValues.componentValues.Length, (Component) instance);
        break;
      case BGCurvePointField.TypeEnum.BGCurve:
        BGCurvePoint.Ensure<BGCurve>(ref fieldsValues.bgCurveValues);
        fieldsValues.bgCurveValues = BGCurve.Insert<BGCurve>(fieldsValues.bgCurveValues, fieldsValues.bgCurveValues.Length, (BGCurve) instance);
        break;
      case BGCurvePointField.TypeEnum.BGCurvePointComponent:
        BGCurvePoint.Ensure<BGCurvePointComponent>(ref fieldsValues.bgCurvePointComponentValues);
        fieldsValues.bgCurvePointComponentValues = BGCurve.Insert<BGCurvePointComponent>(fieldsValues.bgCurvePointComponentValues, fieldsValues.bgCurvePointComponentValues.Length, (BGCurvePointComponent) instance);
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

  public enum ControlTypeEnum
  {
    Absent,
    BezierSymmetrical,
    BezierIndependant,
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
    [SerializeField]
    public bool[] boolValues;
    [SerializeField]
    public int[] intValues;
    [SerializeField]
    public float[] floatValues;
    [SerializeField]
    public string[] stringValues;
    [SerializeField]
    public Vector3[] vector3Values;
    [SerializeField]
    public Bounds[] boundsValues;
    [SerializeField]
    public Color[] colorValues;
    [SerializeField]
    public Quaternion[] quaternionValues;
    [SerializeField]
    public AnimationCurve[] animationCurveValues;
    [SerializeField]
    public GameObject[] gameObjectValues;
    [SerializeField]
    public Component[] componentValues;
    [SerializeField]
    public BGCurve[] bgCurveValues;
    [SerializeField]
    public BGCurvePointComponent[] bgCurvePointComponentValues;
  }

  public static class FieldTypes
  {
    private static readonly Dictionary<System.Type, Func<BGCurvePoint.FieldsValues, int, object>> type2fieldGetter = new Dictionary<System.Type, Func<BGCurvePoint.FieldsValues, int, object>>();
    private static readonly Dictionary<System.Type, Action<BGCurvePoint.FieldsValues, int, object>> type2fieldSetter = new Dictionary<System.Type, Action<BGCurvePoint.FieldsValues, int, object>>();
    private static readonly Dictionary<BGCurvePointField.TypeEnum, System.Type> type2Type = new Dictionary<BGCurvePointField.TypeEnum, System.Type>();

    static FieldTypes()
    {
      BGCurvePoint.FieldTypes.Register(BGCurvePointField.TypeEnum.Bool, typeof (bool), (Func<BGCurvePoint.FieldsValues, int, object>) ((value, index) => (object) value.boolValues[index]), (Action<BGCurvePoint.FieldsValues, int, object>) ((value, index, o) => value.boolValues[index] = Convert.ToBoolean(o)));
      BGCurvePoint.FieldTypes.Register(BGCurvePointField.TypeEnum.Int, typeof (int), (Func<BGCurvePoint.FieldsValues, int, object>) ((value, index) => (object) value.intValues[index]), (Action<BGCurvePoint.FieldsValues, int, object>) ((value, index, o) => value.intValues[index] = Convert.ToInt32(o)));
      BGCurvePoint.FieldTypes.Register(BGCurvePointField.TypeEnum.Float, typeof (float), (Func<BGCurvePoint.FieldsValues, int, object>) ((value, index) => (object) value.floatValues[index]), (Action<BGCurvePoint.FieldsValues, int, object>) ((value, index, o) => value.floatValues[index] = Convert.ToSingle(o)));
      BGCurvePoint.FieldTypes.Register(BGCurvePointField.TypeEnum.String, typeof (string), (Func<BGCurvePoint.FieldsValues, int, object>) ((value, index) => (object) value.stringValues[index]), (Action<BGCurvePoint.FieldsValues, int, object>) ((value, index, o) => value.stringValues[index] = (string) o));
      BGCurvePoint.FieldTypes.Register(BGCurvePointField.TypeEnum.Vector3, typeof (Vector3), (Func<BGCurvePoint.FieldsValues, int, object>) ((value, index) => (object) value.vector3Values[index]), (Action<BGCurvePoint.FieldsValues, int, object>) ((value, index, o) => value.vector3Values[index] = (Vector3) o));
      BGCurvePoint.FieldTypes.Register(BGCurvePointField.TypeEnum.Bounds, typeof (Bounds), (Func<BGCurvePoint.FieldsValues, int, object>) ((value, index) => (object) value.boundsValues[index]), (Action<BGCurvePoint.FieldsValues, int, object>) ((value, index, o) => value.boundsValues[index] = (Bounds) o));
      BGCurvePoint.FieldTypes.Register(BGCurvePointField.TypeEnum.Quaternion, typeof (Quaternion), (Func<BGCurvePoint.FieldsValues, int, object>) ((value, index) => (object) value.quaternionValues[index]), (Action<BGCurvePoint.FieldsValues, int, object>) ((value, index, o) => value.quaternionValues[index] = (Quaternion) o));
      BGCurvePoint.FieldTypes.Register(BGCurvePointField.TypeEnum.Color, typeof (Color), (Func<BGCurvePoint.FieldsValues, int, object>) ((value, index) => (object) value.colorValues[index]), (Action<BGCurvePoint.FieldsValues, int, object>) ((value, index, o) => value.colorValues[index] = (Color) o));
      BGCurvePoint.FieldTypes.Register(BGCurvePointField.TypeEnum.AnimationCurve, typeof (AnimationCurve), (Func<BGCurvePoint.FieldsValues, int, object>) ((value, index) => (object) value.animationCurveValues[index]), (Action<BGCurvePoint.FieldsValues, int, object>) ((value, index, o) => value.animationCurveValues[index] = (AnimationCurve) o));
      BGCurvePoint.FieldTypes.Register(BGCurvePointField.TypeEnum.GameObject, typeof (GameObject), (Func<BGCurvePoint.FieldsValues, int, object>) ((value, index) => (object) value.gameObjectValues[index]), (Action<BGCurvePoint.FieldsValues, int, object>) ((value, index, o) => value.gameObjectValues[index] = (GameObject) o));
      BGCurvePoint.FieldTypes.Register(BGCurvePointField.TypeEnum.Component, typeof (Component), (Func<BGCurvePoint.FieldsValues, int, object>) ((value, index) => (object) value.componentValues[index]), (Action<BGCurvePoint.FieldsValues, int, object>) ((value, index, o) => value.componentValues[index] = (Component) o));
      BGCurvePoint.FieldTypes.Register(BGCurvePointField.TypeEnum.BGCurve, typeof (BGCurve), (Func<BGCurvePoint.FieldsValues, int, object>) ((value, index) => (object) value.bgCurveValues[index]), (Action<BGCurvePoint.FieldsValues, int, object>) ((value, index, o) => value.bgCurveValues[index] = (BGCurve) o));
      BGCurvePoint.FieldTypes.Register(BGCurvePointField.TypeEnum.BGCurvePointComponent, typeof (BGCurvePointComponent), (Func<BGCurvePoint.FieldsValues, int, object>) ((value, index) => (object) value.bgCurvePointComponentValues[index]), (Action<BGCurvePoint.FieldsValues, int, object>) ((value, index, o) => value.bgCurvePointComponentValues[index] = (BGCurvePointComponent) o));
    }

    private static void Register(
      BGCurvePointField.TypeEnum typeEnum,
      System.Type type,
      Func<BGCurvePoint.FieldsValues, int, object> getter,
      Action<BGCurvePoint.FieldsValues, int, object> setter)
    {
      BGCurvePoint.FieldTypes.type2Type[typeEnum] = type;
      BGCurvePoint.FieldTypes.type2fieldGetter[type] = getter;
      BGCurvePoint.FieldTypes.type2fieldSetter[type] = setter;
    }

    public static System.Type GetType(BGCurvePointField.TypeEnum type)
    {
      return BGCurvePoint.FieldTypes.type2Type[type];
    }

    public static object GetField(
      BGCurve curve,
      System.Type type,
      string name,
      BGCurvePoint.FieldsValues values)
    {
      Func<BGCurvePoint.FieldsValues, int, object> func;
      if (!BGCurvePoint.FieldTypes.type2fieldGetter.TryGetValue(type, out func))
        throw new UnityException("Unsupported type for a field, type= " + type?.ToString());
      return func(values, BGCurvePoint.FieldTypes.IndexOfFieldRelative(curve, name));
    }

    public static void SetField(
      BGCurve curve,
      System.Type type,
      string name,
      object value,
      BGCurvePoint.FieldsValues values)
    {
      Action<BGCurvePoint.FieldsValues, int, object> action;
      if (!BGCurvePoint.FieldTypes.type2fieldSetter.TryGetValue(type, out action))
        throw new UnityException("Unsupported type for a field, type= " + type?.ToString());
      action(values, BGCurvePoint.FieldTypes.IndexOfFieldRelative(curve, name), value);
    }

    private static int IndexOfFieldRelative(BGCurve curve, string name)
    {
      int num = curve.IndexOfFieldValue(name);
      return num >= 0 ? num : throw new UnityException("Can not find a field with name " + name);
    }
  }
}
