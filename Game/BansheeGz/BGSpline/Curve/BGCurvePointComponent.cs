// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Curve.BGCurvePointComponent
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace BansheeGz.BGSpline.Curve;

public class BGCurvePointComponent : MonoBehaviour, BGCurvePointI
{
  [SerializeField]
  private BGCurvePoint point;

  public BGCurve Curve => this.point.Curve;

  public Vector3 PositionLocal
  {
    get => this.point.PositionLocal;
    set => this.point.PositionLocal = value;
  }

  public Vector3 PositionLocalTransformed
  {
    get => this.point.PositionLocalTransformed;
    set => this.point.PositionLocalTransformed = value;
  }

  public Vector3 PositionWorld
  {
    get => this.point.PositionWorld;
    set => this.point.PositionWorld = value;
  }

  public Vector3 ControlFirstLocal
  {
    get => this.point.ControlFirstLocal;
    set => this.point.ControlFirstLocal = value;
  }

  public Vector3 ControlFirstLocalTransformed
  {
    get => this.point.ControlFirstLocalTransformed;
    set => this.point.ControlFirstLocalTransformed = value;
  }

  public Vector3 ControlFirstWorld
  {
    get => this.point.ControlFirstWorld;
    set => this.point.ControlFirstWorld = value;
  }

  public Vector3 ControlSecondLocal
  {
    get => this.point.ControlSecondLocal;
    set => this.point.ControlSecondLocal = value;
  }

  public Vector3 ControlSecondLocalTransformed
  {
    get => this.point.ControlSecondLocalTransformed;
    set => this.point.ControlSecondLocalTransformed = value;
  }

  public Vector3 ControlSecondWorld
  {
    get => this.point.ControlSecondWorld;
    set => this.point.ControlSecondWorld = value;
  }

  public BGCurvePoint.ControlTypeEnum ControlType
  {
    get => this.point.ControlType;
    set => this.point.ControlType = value;
  }

  public Transform PointTransform
  {
    get => this.point.PointTransform;
    set => this.point.PointTransform = value;
  }

  public float GetFloat(string name) => this.point.GetFloat(name);

  public bool GetBool(string name) => this.point.GetBool(name);

  public int GetInt(string name) => this.point.GetInt(name);

  public Vector3 GetVector3(string name) => this.point.GetVector3(name);

  public Quaternion GetQuaternion(string name) => this.point.GetQuaternion(name);

  public Bounds GetBounds(string name) => this.point.GetBounds(name);

  public Color GetColor(string name) => this.point.GetColor(name);

  public T GetField<T>(string name) => this.point.GetField<T>(name);

  public object GetField(string name, System.Type type) => this.point.GetField(name, type);

  public void SetField(string name, object value, System.Type type)
  {
    this.point.SetField(name, value, type);
  }

  public void SetField<T>(string name, T value) => this.point.SetField<T>(name, value);

  public void SetFloat(string name, float value) => this.point.SetFloat(name, value);

  public void SetBool(string name, bool value) => this.point.SetBool(name, value);

  public void SetInt(string name, int value) => this.point.SetInt(name, value);

  public void SetVector3(string name, Vector3 value) => this.point.SetVector3(name, value);

  public void SetQuaternion(string name, Quaternion value) => this.point.SetQuaternion(name, value);

  public void SetBounds(string name, Bounds value) => this.point.SetBounds(name, value);

  public void SetColor(string name, Color value) => this.point.SetColor(name, value);

  public BGCurvePoint Point => this.point;

  public void PrivateInit(BGCurvePoint point)
  {
    this.point = point;
    this.hideFlags = HideFlags.HideInInspector;
  }

  public override string ToString()
  {
    return this.point != null ? this.point?.ToString() + " as Component" : "no data";
  }
}
