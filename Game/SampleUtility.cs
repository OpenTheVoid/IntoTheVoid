// Decompiled with JetBrains decompiler
// Type: SampleUtility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

#nullable disable
public static class SampleUtility
{
  public static AnimationClip LoadAnimationClipFromFbx(string fbxName, string clipName)
  {
    return ((IEnumerable<AnimationClip>) Resources.LoadAll<AnimationClip>(fbxName)).FirstOrDefault<AnimationClip>((Func<AnimationClip, bool>) (clip => clip.name == clipName));
  }

  public static GameObject CreateEffector(string name, Vector3 position, Quaternion rotation)
  {
    GameObject prefab = Resources.Load("Effector/Effector", typeof (GameObject)) as GameObject;
    return SampleUtility.CreateEffectorFromGO(name, prefab, position, rotation);
  }

  public static GameObject CreateBodyEffector(string name, Vector3 position, Quaternion rotation)
  {
    GameObject prefab = Resources.Load("Effector/BodyEffector", typeof (GameObject)) as GameObject;
    GameObject effectorFromGo = SampleUtility.CreateEffectorFromGO(name, prefab, position, rotation);
    effectorFromGo.transform.localScale = new Vector3(0.05f, 0.05f, 0.05f);
    return effectorFromGo;
  }

  public static GameObject CreateEffectorFromGO(
    string name,
    GameObject prefab,
    Vector3 position,
    Quaternion rotation)
  {
    GameObject effectorFromGo = UnityEngine.Object.Instantiate<GameObject>(prefab);
    effectorFromGo.name = name;
    effectorFromGo.transform.SetPositionAndRotation(position, rotation);
    effectorFromGo.transform.localScale = Vector3.one * 0.15f;
    effectorFromGo.GetComponent<MeshRenderer>().material.color = Color.magenta;
    return effectorFromGo;
  }

  public static Color FadeEffectorColorByWeight(Color original, float weight)
  {
    return (original * (float) (0.20000000298023224 + 0.800000011920929 * (double) weight)) with
    {
      a = (float) (0.20000000298023224 + 0.5 * (double) weight)
    };
  }
}
