// Decompiled with JetBrains decompiler
// Type: CinemachineAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Cinemachine;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class CinemachineAsset : SerializedScriptableObject
{
  [HideInInspector]
  public int ID;
  public string ShowName;
  public CinemachineSmoothPath.Waypoint[] Waypoints;
  public float duration;
  public float delay;
  public CinemachineSmoothPath.Waypoint[] LookAtWaypoints;
  public AnimationCurve SpeedCurve;
  public PlayableAsset PlayableAsset;
  public bool LerpIn;
  public bool LerpOut;

  public void Invoke()
  {
    GameObject.Find("CinemaChineTest").GetComponent<CinemaCut>().PlayCameraChine(this);
  }
}
