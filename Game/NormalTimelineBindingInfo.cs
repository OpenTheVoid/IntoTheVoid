// Decompiled with JetBrains decompiler
// Type: NormalTimelineBindingInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
public class NormalTimelineBindingInfo : SerializedMonoBehaviour
{
  [SerializeField]
  private Dictionary<string, NormalTimelineBindingInfo.TimelineInfo> timelineInfos = new Dictionary<string, NormalTimelineBindingInfo.TimelineInfo>();
  [SerializeField]
  private List<NormalTimelineBindingInfo.PrefabObjectInfo> prefabObjectInfos = new List<NormalTimelineBindingInfo.PrefabObjectInfo>();

  public List<NormalTimelineBindingInfo.PrefabObjectInfo> GetPrefabObjectInfos()
  {
    return this.prefabObjectInfos;
  }

  public Dictionary<string, NormalTimelineBindingInfo.TimelineInfo> GetTimelineInfos()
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
  public class PrefabObjectInfo
  {
    public string nodeName;
    public string parentNodePath;
    public string prefabPath;
    public bool isActive;
    public Vector3 position;
    public Quaternion rotation;
    public Vector3 scale;
    public Dictionary<string, bool> componentStates = new Dictionary<string, bool>();
    public NormalTimelineBindingInfo.AnimatorInfo animatorInfo = new NormalTimelineBindingInfo.AnimatorInfo();
    public Dictionary<string, string> trackBindings = new Dictionary<string, string>();
  }

  [Serializable]
  public class AnimatorInfo
  {
    public string controllerPath;
    public string avatarPath;
    public bool applyRootMotion;
    public AnimatorUpdateMode updateMode;
    public AnimatorCullingMode cullingMode;
    public Dictionary<string, object> parameters = new Dictionary<string, object>();
  }
}
