// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.GameEvent.ParaMoveBase
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime.Spline;
using UnityEngine;

#nullable disable
namespace TPS.RunTime.GameEvent;

public abstract class ParaMoveBase
{
  protected ParabolaCreateData parabolaData;
  protected Vector3 m_Velocity;
  protected float timer;
  protected bool m_HasStop;

  protected float AngleInputValidate(Vector3 start, Vector3 end, float angle)
  {
    if ((double) angle > 89.0)
      angle = 89f;
    if ((double) angle < -89.0)
      angle = -89f;
    Vector3 vector3 = end - start;
    float y = vector3.y;
    float num1 = Mathf.Sqrt((float) ((double) vector3.x * (double) vector3.x + (double) vector3.z * (double) vector3.z));
    float num2 = Mathf.Tan(angle * ((float) Math.PI / 180f));
    return (double) y - (double) num2 * (double) num1 < 0.0 ? angle : (float) ((double) Mathf.Atan(y / num1) * 57.295780181884766 + 1.0);
  }
}
