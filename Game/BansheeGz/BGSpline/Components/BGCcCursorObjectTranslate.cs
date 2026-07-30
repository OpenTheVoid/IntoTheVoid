// Decompiled with JetBrains decompiler
// Type: BansheeGz.BGSpline.Components.BGCcCursorObjectTranslate
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using BansheeGz.BGSpline.Curve;
using System;
using UnityEngine;

#nullable disable
namespace BansheeGz.BGSpline.Components;

[UnityEngine.HelpURL("http://www.bansheegz.com/BGCurve/Cc/BGCcCursorObjectTranslate")]
[BGCc.CcDescriptor(Description = "Translate an object to the position, the cursor provides.", Name = "Translate Object By Cursor", Icon = "BGCcCursorObjectTranslate123")]
[AddComponentMenu("BansheeGz/BGCurve/Components/BGCcTranslateObject")]
[ExecuteInEditMode]
public class BGCcCursorObjectTranslate : BGCcWithCursorObject
{
  public event EventHandler ObjectTranslated;

  private void Update()
  {
    Transform objectToManipulate = this.ObjectToManipulate;
    if ((UnityEngine.Object) objectToManipulate == (UnityEngine.Object) null)
      return;
    switch (this.Curve.PointsCount)
    {
      case 0:
        break;
      case 1:
        objectToManipulate.position = this.Curve[0].PositionWorld;
        break;
      default:
        objectToManipulate.position = this.Cursor.CalculatePosition();
        if (this.ObjectTranslated == null)
          break;
        this.ObjectTranslated((object) this, (EventArgs) null);
        break;
    }
  }
}
