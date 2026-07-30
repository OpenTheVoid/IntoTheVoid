// Decompiled with JetBrains decompiler
// Type: TimelineBindingInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using Sirenix.Serialization;
using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Playables;

#nullable disable
public class TimelineBindingInfo : SerializedMonoBehaviour
{
  [SerializeField]
  [OdinSerialize]
  private Dictionary<string, TimelineBindingInfo.TimelineInfo> timelineInfos = new Dictionary<string, TimelineBindingInfo.TimelineInfo>();
  [SerializeField]
  [OdinSerialize]
  private List<TimelineBindingInfo.PrefabInfo> prefabChildrenInfos = new List<TimelineBindingInfo.PrefabInfo>();
  [SerializeField]
  [OdinSerialize]
  private List<TimelineBindingInfo.WeaponPrefabInfo> weaponPrefabChildrenInfos = new List<TimelineBindingInfo.WeaponPrefabInfo>();

  private void Start()
  {
    int num = 1;
    PlayableDirector[] componentsInChildren = ((Component) this).gameObject.GetComponentsInChildren<PlayableDirector>(true);
    if (componentsInChildren.Length == 0)
      return;
    foreach (PlayableDirector playableDirector in componentsInChildren)
    {
      ((Component) playableDirector).gameObject.SetActive(num == 1);
      playableDirector.playOnAwake = false;
      ++num;
    }
  }

  public List<TimelineBindingInfo.PrefabInfo> GetPrefabInfos() => this.prefabChildrenInfos;

  public List<TimelineBindingInfo.WeaponPrefabInfo> GetWeaponPrefabInfos()
  {
    return this.weaponPrefabChildrenInfos;
  }

  public Dictionary<string, TimelineBindingInfo.TimelineInfo> GetTimelineInfos()
  {
    return this.timelineInfos;
  }

  [Serializable]
  public class TimelineInfo
  {
    public string playablePath;
    public Dictionary<string, string> bindingInfo = new Dictionary<string, string>();
  }

  [Serializable]
  public class PrefabInfo
  {
    public string nodeName;
    public string parentNodeName;
    public string prefabPath;
    public bool isActive;
    public Vector3 position;
    public Quaternion rotation;
    public Vector3 scale;
    public Dictionary<string, bool> componentInfo = new Dictionary<string, bool>();
    public Dictionary<string, bool> childInfo = new Dictionary<string, bool>();
    public Dictionary<string, string> bindingInfo = new Dictionary<string, string>();
  }

  [Serializable]
  public class WeaponPrefabInfo
  {
    public string nodeName;
    public string parentNodeName;
    public string prefabPath;
    public bool isActive;
    public Vector3 position;
    public Quaternion rotation;
    public Vector3 scale;
    public Dictionary<string, bool> componentInfo = new Dictionary<string, bool>();
    public Dictionary<string, bool> childInfo = new Dictionary<string, bool>();
    public Dictionary<string, string> bindingInfo = new Dictionary<string, string>();
  }
}
