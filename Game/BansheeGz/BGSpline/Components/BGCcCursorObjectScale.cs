// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Components.BGCcCursorObjectScale
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BansheeGz.BGSpline.Curve;
using System;
using UnityEngine;

#nullable disable
namespace BansheeGz.BGSpline.Components;

[UnityEngine.HelpURL("http://www.bansheegz.com/BGCurve/Cc/BGCcCursorObjectScale")]
[BGCc.CcDescriptor(Description = "Scale the object, according to cursor position. Scale values are taken from curve's field values.", Name = "Scale Object By Cursor", Icon = "BGCcCursorObjectScale123")]
[AddComponentMenu("BansheeGz/BGCurve/Components/BGCcScaleObject")]
[ExecuteInEditMode]
public class BGCcCursorObjectScale : BGCcWithCursorObject
{
  [SerializeField]
  [Tooltip("Field to store the scale value at points. It should be a Vector3 field.")]
  private BGCurvePointField scaleField;

  public event EventHandler ObjectScaled;

  public BGCurvePointField ScaleField
  {
    get => this.scaleField;
    set => this.ParamChanged<BGCurvePointField>(ref this.scaleField, value);
  }

  public override string Error
  {
    get
    {
      return this.ChoseMessage(base.Error, (Func<string>) (() => !((UnityEngine.Object) this.scaleField == (UnityEngine.Object) null) ? (string) null : "Scale field is not defined."));
    }
  }

  private void Update()
  {
    if ((UnityEngine.Object) this.ObjectToManipulate == (UnityEngine.Object) null || (UnityEngine.Object) this.scaleField == (UnityEngine.Object) null)
      return;
    switch (this.Curve.PointsCount)
    {
      case 0:
        break;
      case 1:
        this.ObjectToManipulate.localScale = this.Curve[0].GetVector3(this.scaleField.FieldName);
        break;
      default:
        Vector3 vector3 = this.LerpVector(this.scaleField.FieldName);
        if (float.IsNaN(vector3.x) || float.IsNaN(vector3.y) || float.IsNaN(vector3.z))
          break;
        this.ObjectToManipulate.localScale = vector3;
        if (this.ObjectScaled == null)
          break;
        this.ObjectScaled((object) this, (EventArgs) null);
        break;
    }
  }
}
