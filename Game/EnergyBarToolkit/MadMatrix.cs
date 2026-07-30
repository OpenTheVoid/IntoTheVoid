// Decompiled with JetBrains decompiler
// Type: EnergyBarToolkit.MadMatrix
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace EnergyBarToolkit;

public class MadMatrix
{
  public static void Translate(ref Matrix4x4 matrix, float x, float y, float z)
  {
    MadMatrix.Translate(ref matrix, new Vector3(x, y, z));
  }

  public static void Translate(ref Matrix4x4 matrix, Vector3 vector)
  {
    matrix = Matrix4x4.TRS(vector, Quaternion.identity, Vector3.one) * matrix;
  }

  public static void Rotate(ref Matrix4x4 matrix, float x, float y, float z)
  {
    MadMatrix.Rotate(ref matrix, Quaternion.Euler(x, y, z));
  }

  public static void Rotate(ref Matrix4x4 matrix, Vector3 rotate)
  {
    MadMatrix.Rotate(ref matrix, Quaternion.Euler(rotate));
  }

  public static void Rotate(ref Matrix4x4 matrix, Quaternion rotate)
  {
    matrix = Matrix4x4.TRS(Vector3.zero, rotate, Vector3.one) * matrix;
  }

  public static void Scale(ref Matrix4x4 matrix, float x, float y, float z)
  {
    MadMatrix.Scale(ref matrix, new Vector3(x, y, z));
  }

  public static void Scale(ref Matrix4x4 matrix, Vector3 scale)
  {
    matrix = Matrix4x4.TRS(Vector3.zero, Quaternion.identity, scale) * matrix;
  }
}
