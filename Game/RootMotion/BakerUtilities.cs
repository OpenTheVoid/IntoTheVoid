// Decompiled with JetBrains decompiler
// Type: RootMotion.BakerUtilities
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace RootMotion;

public static class BakerUtilities
{
  public static void ReduceKeyframes(AnimationCurve curve, float maxError)
  {
    if ((double) maxError <= 0.0)
      return;
    curve.keys = BakerUtilities.GetReducedKeyframes(curve, maxError);
  }

  public static Keyframe[] GetReducedKeyframes(AnimationCurve curve, float maxError)
  {
    Keyframe[] reducedKeyframes = curve.keys;
    int index1 = 1;
    while (index1 < reducedKeyframes.Length - 1 && reducedKeyframes.Length > 2)
    {
      Keyframe[] keyframeArray = new Keyframe[reducedKeyframes.Length - 1];
      int index2 = 0;
      for (int index3 = 0; index3 < reducedKeyframes.Length; ++index3)
      {
        if (index1 != index3)
        {
          keyframeArray[index2] = new Keyframe(reducedKeyframes[index3].time, reducedKeyframes[index3].value, reducedKeyframes[index3].inTangent, reducedKeyframes[index3].outTangent);
          ++index2;
        }
      }
      AnimationCurve animationCurve = new AnimationCurve();
      animationCurve.keys = keyframeArray;
      float num1 = Mathf.Abs(animationCurve.Evaluate(reducedKeyframes[index1].time) - reducedKeyframes[index1].value);
      float time1 = reducedKeyframes[index1].time + (float) (((double) reducedKeyframes[index1 - 1].time - (double) reducedKeyframes[index1].time) * 0.5);
      float time2 = reducedKeyframes[index1].time + (float) (((double) reducedKeyframes[index1 + 1].time - (double) reducedKeyframes[index1].time) * 0.5);
      float num2 = Mathf.Abs(animationCurve.Evaluate(time1) - curve.Evaluate(time1));
      float num3 = Mathf.Abs(animationCurve.Evaluate(time2) - curve.Evaluate(time2));
      if ((double) num1 < (double) maxError && (double) num2 < (double) maxError && (double) num3 < (double) maxError)
        reducedKeyframes = keyframeArray;
      else
        ++index1;
    }
    return reducedKeyframes;
  }

  public static void SetLoopFrame(float time, AnimationCurve curve)
  {
    Keyframe[] keys = curve.keys;
    keys[keys.Length - 1].value = keys[0].value;
    float num1 = Mathf.Lerp(keys[0].inTangent, keys[keys.Length - 1].inTangent, 0.5f);
    keys[0].inTangent = num1;
    keys[keys.Length - 1].inTangent = num1;
    float num2 = Mathf.Lerp(keys[0].outTangent, keys[keys.Length - 1].outTangent, 0.5f);
    keys[0].outTangent = num2;
    keys[keys.Length - 1].outTangent = num2;
    keys[keys.Length - 1].time = time;
    curve.keys = keys;
  }

  public static void SetTangentMode(AnimationCurve curve)
  {
  }

  public static Quaternion EnsureQuaternionContinuity(Quaternion lastQ, Quaternion q)
  {
    Quaternion quaternion = new Quaternion(-q.x, -q.y, -q.z, -q.w);
    Quaternion b1 = new Quaternion(Mathf.Lerp(lastQ.x, q.x, 0.5f), Mathf.Lerp(lastQ.y, q.y, 0.5f), Mathf.Lerp(lastQ.z, q.z, 0.5f), Mathf.Lerp(lastQ.w, q.w, 0.5f));
    Quaternion b2 = new Quaternion(Mathf.Lerp(lastQ.x, quaternion.x, 0.5f), Mathf.Lerp(lastQ.y, quaternion.y, 0.5f), Mathf.Lerp(lastQ.z, quaternion.z, 0.5f), Mathf.Lerp(lastQ.w, quaternion.w, 0.5f));
    float num = Quaternion.Angle(lastQ, b1);
    return (double) Quaternion.Angle(lastQ, b2) >= (double) num ? q : quaternion;
  }
}
