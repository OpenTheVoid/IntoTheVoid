// Decompiled with JetBrains decompiler
// Type: DrawParabolaInEditor
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using TPS.RunTime.Spline;
using UnityEngine;

#nullable disable
public class DrawParabolaInEditor : MonoBehaviour
{
  public bool drawOnSelected;
  public Transform start;
  public Transform end;
  public float angle = 45f;
  public float gravity = 9.8f;

  public void OnDrawGizmos()
  {
    if (this.drawOnSelected)
      return;
    this.Draw();
  }

  public void OnDrawGizmosSelected()
  {
    if (!this.drawOnSelected)
      return;
    this.Draw();
  }

  private void Draw()
  {
    if ((UnityEngine.Object) this.start == (UnityEngine.Object) null || (UnityEngine.Object) this.end == (UnityEngine.Object) null)
      return;
    Vector3 position1 = this.start.position;
    Vector3 position2 = this.end.position;
    float gravity = -Mathf.Abs(this.gravity);
    float initialAngle = this.AngleInputValidate(position1, position2, this.angle);
    Vector3 vector3_1 = Parabola.JobSafe_ParabolaVelocityCalc(position1, position2, initialAngle, gravity);
    Vector3 vector3_2 = new Vector3(vector3_1.x, 0.0f, vector3_1.z);
    float num1 = ((position2 - position1) with { y = 0.0f }).magnitude / vector3_2.magnitude;
    if ((double) num1 <= 0.0)
      return;
    Vector3 from = position1;
    for (float num2 = 0.0f; (double) num2 < (double) num1; num2 += 0.02f)
    {
      Vector3 to = from + vector3_1 * 0.02f;
      Gizmos.DrawLine(from, to);
      from = to;
      vector3_1.y += gravity * 0.02f;
    }
    Gizmos.DrawLine(from, position2);
  }

  private float AngleInputValidate(Vector3 start, Vector3 end, float angle)
  {
    if ((double) angle == 90.0)
      angle = 89f;
    if ((double) angle == -90.0)
      angle = -89f;
    Vector3 vector3 = end - start;
    float y = vector3.y;
    float num1 = Mathf.Sqrt((float) ((double) vector3.x * (double) vector3.x + (double) vector3.z * (double) vector3.z));
    float num2 = Mathf.Tan(angle * ((float) Math.PI / 180f));
    return (double) y - (double) num2 * (double) num1 < 0.0 ? angle : (float) ((double) Mathf.Atan(y / num1) * 57.295780181884766 + 1.0);
  }
}
