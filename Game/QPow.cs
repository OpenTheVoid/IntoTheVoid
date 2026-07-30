// Decompiled with JetBrains decompiler
// Type: QPow
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public static class QPow
{
  public static Quaternion Pow(Quaternion s, float x)
  {
    s = QPow.NormalizeSafe(s);
    if ((double) s.w < 0.0)
      s = new Quaternion(-s.x, -s.y, -s.z, -s.w);
    float y = Mathf.Sqrt((float) ((double) s.x * (double) s.x + (double) s.y * (double) s.y + (double) s.z * (double) s.z));
    if ((double) y < 9.9999997171806854E-10)
      return Quaternion.identity;
    float num1 = Mathf.Atan2(y, s.w);
    Vector3 vector3 = new Vector3(s.x, s.y, s.z) / y;
    double f = (double) x * (double) num1;
    float num2 = Mathf.Sin((float) f);
    float w = Mathf.Cos((float) f);
    return new Quaternion(vector3.x * num2, vector3.y * num2, vector3.z * num2, w);
  }

  private static Quaternion NormalizeSafe(Quaternion q)
  {
    float num1 = Mathf.Sqrt((float) ((double) q.x * (double) q.x + (double) q.y * (double) q.y + (double) q.z * (double) q.z + (double) q.w * (double) q.w));
    if ((double) num1 < 9.999999960041972E-13)
      return Quaternion.identity;
    float num2 = 1f / num1;
    return new Quaternion(q.x * num2, q.y * num2, q.z * num2, q.w * num2);
  }
}
