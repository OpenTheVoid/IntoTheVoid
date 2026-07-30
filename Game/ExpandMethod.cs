// Decompiled with JetBrains decompiler
// Type: ExpandMethod
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

#nullable disable
public static class ExpandMethod
{
  public static string ToSaveString(this Vector3 v3)
  {
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.Append(v3.x.ToString());
    stringBuilder.Append("|");
    stringBuilder.Append(v3.y.ToString());
    stringBuilder.Append("|");
    stringBuilder.Append(v3.z.ToString());
    return stringBuilder.ToString();
  }

  public static string ToSaveString(this Vector2 v2)
  {
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.Append(v2.x.ToString());
    stringBuilder.Append("|");
    stringBuilder.Append(v2.y.ToString());
    return stringBuilder.ToString();
  }

  public static string ToSaveString(this Color color)
  {
    StringBuilder stringBuilder = new StringBuilder();
    stringBuilder.Append(color.r.ToString());
    stringBuilder.Append("|");
    stringBuilder.Append(color.g.ToString());
    stringBuilder.Append("|");
    stringBuilder.Append(color.b.ToString());
    stringBuilder.Append("|");
    stringBuilder.Append(color.a.ToString());
    return stringBuilder.ToString();
  }

  public static string ToSaveString(this int[] list)
  {
    StringBuilder stringBuilder = new StringBuilder();
    for (int index = 0; index < list.Length; ++index)
    {
      stringBuilder.Append(list[index]);
      if (index != list.Length - 1)
        stringBuilder.Append(",");
    }
    return stringBuilder.ToString();
  }

  public static string ToSaveString(this List<string> list)
  {
    StringBuilder stringBuilder = new StringBuilder();
    for (int index = 0; index < list.Count; ++index)
    {
      stringBuilder.Append(list[index]);
      if (index != list.Count - 1)
        stringBuilder.Append(",");
    }
    return stringBuilder.ToString();
  }

  public static string ToSaveString(this Dictionary<int, int> dic)
  {
    return string.Join(",", dic.Select<KeyValuePair<int, int>, string>((Func<KeyValuePair<int, int>, string>) (m =>
    {
      int key = m.Key;
      string str1 = key.ToString();
      key = m.Value;
      string str2 = key.ToString();
      return $"{str1}:{str2}";
    })).ToArray<string>());
  }

  public static string ToSaveString(this Dictionary<string, string> dic)
  {
    return string.Join(",", dic.Select<KeyValuePair<string, string>, string>((Func<KeyValuePair<string, string>, string>) (m => $"{m.Key}:{m.Value}")).ToArray<string>());
  }

  public static string ToSaveString(this Dictionary<int, string> dic)
  {
    return string.Join(",", dic.Select<KeyValuePair<int, string>, string>((Func<KeyValuePair<int, string>, string>) (m => $"{m.Key.ToString()}:{m.Value}")).ToArray<string>());
  }

  public static string ToSaveString(this string[] list)
  {
    StringBuilder stringBuilder = new StringBuilder();
    for (int index = 0; index < list.Length; ++index)
    {
      stringBuilder.Append(list[index]);
      if (index != list.Length - 1)
        stringBuilder.Append(",");
    }
    return stringBuilder.ToString();
  }

  public static void SetNaN(ref this Vector3 self)
  {
    self.x = float.NaN;
    self.y = float.NaN;
    self.z = float.NaN;
  }

  public static bool IsNaN(this Vector3 self)
  {
    return float.IsNaN(self.x) || float.IsNaN(self.y) || float.IsNaN(self.z);
  }

  public static Vector3 Vector3RotateInXZ(this Vector3 dir, float angle)
  {
    angle *= (float) Math.PI / 180f;
    float x = (float) ((double) dir.x * (double) Mathf.Cos(angle) - (double) dir.z * (double) Mathf.Sin(angle));
    float z = (float) ((double) dir.x * (double) Mathf.Sin(angle) + (double) dir.z * (double) Mathf.Cos(angle));
    return new Vector3(x, dir.y, z);
  }

  public static Vector3 Vector3RotateInXZ2(this Vector3 dir, float angle)
  {
    angle *= (float) Math.PI / 180f;
    float x = (float) ((double) dir.x * (double) Mathf.Cos(angle) + (double) dir.z * (double) Mathf.Sin(angle));
    float z = (float) (-(double) dir.x * (double) Mathf.Sin(angle) + (double) dir.z * (double) Mathf.Cos(angle));
    return new Vector3(x, dir.y, z);
  }

  public static Vector3 PostionRotateInXZ(this Vector3 pos, Vector3 center, float angle)
  {
    angle *= -1f * (float) Math.PI / 180f;
    float x = (float) (((double) pos.x - (double) center.x) * (double) Mathf.Cos(angle) - ((double) pos.z - (double) center.z) * (double) Mathf.Sin(angle)) + center.x;
    float z = (float) (((double) pos.x - (double) center.x) * (double) Mathf.Sin(angle) + ((double) pos.z - (double) center.z) * (double) Mathf.Cos(angle)) + center.z;
    return new Vector3(x, pos.y, z);
  }

  public static float GetRotationAngle(this Vector3 dir, Vector3 aimDir)
  {
    float num = (float) (Math.Acos((double) Vector3.Dot(dir, aimDir)) * 180.0 / Math.PI);
    return (double) num != 180.0 && (double) num != 0.0 && (double) dir.x * (double) aimDir.z - (double) aimDir.x * (double) dir.z >= 0.0 ? 360f - num : num;
  }

  public static void SetScale(this Transform tr, Vector3 scale, bool recursion = true)
  {
    tr.localScale = scale;
    if (!recursion)
      return;
    foreach (Transform tr1 in tr)
      tr1.SetScale(scale);
  }

  public static void SetActiveOptimize(this GameObject go, bool isActive)
  {
    if (go.activeSelf == isActive)
      return;
    go.SetActive(isActive);
  }

  public static void CustomCrossFade(this Animator anim, string animName, int layer = 0, float time = 0.5f)
  {
    if (anim.GetCurrentAnimatorStateInfo(layer).IsName(animName) || anim.GetNextAnimatorStateInfo(layer).IsName(animName))
      return;
    anim.CrossFade(animName, time, layer);
  }

  public static float GetCrossFadeProgress(this Animator anim, int layer = 0)
  {
    return anim.GetNextAnimatorStateInfo(layer).shortNameHash == 0 ? 1f : anim.GetCurrentAnimatorStateInfo(layer).normalizedTime % 1f;
  }

  public static void RecursionPlay(this GameObject ps)
  {
    foreach (ParticleSystem componentsInChild in ps.GetComponentsInChildren<ParticleSystem>())
      componentsInChild.Play();
  }

  public static void RecursionStop(this GameObject ps)
  {
    foreach (ParticleSystem componentsInChild in ps.GetComponentsInChildren<ParticleSystem>())
      componentsInChild.Stop();
  }

  public static void RecursionPause(this GameObject ps)
  {
    foreach (ParticleSystem componentsInChild in ps.GetComponentsInChildren<ParticleSystem>())
      componentsInChild.Pause();
  }
}
