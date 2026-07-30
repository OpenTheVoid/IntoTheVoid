// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.ShowOrHideChildGameObject
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime.Skill;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class ShowOrHideChildGameObject : EffectComponent
{
  public string GameObjectName;
  public bool Show;
  public bool AutomaticRecovery;
  public bool IsOnlyLocal;
  private Transform modelSlot;
  private Dictionary<string, GameObject> cacheDict;

  public override void Enter(GameObject ownerObj)
  {
    if ((UnityEngine.Object) ownerObj == (UnityEngine.Object) null)
      return;
    this.modelSlot = ownerObj.transform.Find("ModelSlot");
    if ((UnityEngine.Object) this.modelSlot == (UnityEngine.Object) null)
    {
      LogManager.LogError("技能逻辑[显示隐藏子物体]: ModelSlot物体不存在!!");
    }
    else
    {
      if (this.IsOnlyLocal && !ownerObj.TryGetBeUnit().IsLocalPlayer())
        return;
      this.cacheDict = new Dictionary<string, GameObject>();
      string[] strArray = this.GameObjectName.Split('|', StringSplitOptions.None);
      for (int index = 0; index < strArray.Length; ++index)
      {
        Transform transform = this.modelSlot.Find(strArray[index]);
        if ((UnityEngine.Object) transform != (UnityEngine.Object) null)
          this.cacheDict[strArray[index]] = transform.gameObject;
      }
    }
  }

  public override void Exit(GameObject ownerObj)
  {
  }

  public override void OnSkillEnd(GameObject ownerObj, SkillUnitBase skillUnitBase)
  {
    if ((UnityEngine.Object) this.modelSlot == (UnityEngine.Object) null || !this.AutomaticRecovery || this.cacheDict == null || this.cacheDict.Count <= 0)
      return;
    for (int index = 0; index < this.cacheDict.Count; ++index)
    {
      KeyValuePair<string, GameObject> keyValuePair = this.cacheDict.ElementAt<KeyValuePair<string, GameObject>>(index);
      if ((bool) (UnityEngine.Object) keyValuePair.Value && keyValuePair.Value.transform.parent.Equals((object) this.modelSlot))
      {
        Transform transform = this.modelSlot.transform.Find(keyValuePair.Key);
        if ((bool) (UnityEngine.Object) transform)
        {
          this.cacheDict[keyValuePair.Key] = transform.gameObject;
          transform.gameObject.CustomActive(true);
        }
      }
    }
  }

  public override void TakeEffect(GameObject ownerObj, float speed = 1f)
  {
    if (this.cacheDict == null || this.cacheDict.Count <= 0 || (UnityEngine.Object) this.modelSlot == (UnityEngine.Object) null)
      return;
    for (int index = 0; index < this.cacheDict.Count; ++index)
    {
      KeyValuePair<string, GameObject> keyValuePair = this.cacheDict.ElementAt<KeyValuePair<string, GameObject>>(index);
      if (!(bool) (UnityEngine.Object) keyValuePair.Value || !keyValuePair.Value.transform.parent.Equals((object) this.modelSlot))
      {
        Transform transform = this.modelSlot.transform.Find(keyValuePair.Key);
        if ((bool) (UnityEngine.Object) transform)
        {
          this.cacheDict[keyValuePair.Key] = transform.gameObject;
          transform.gameObject.CustomActive(this.Show);
        }
      }
      else
        keyValuePair.Value.gameObject.CustomActive(this.Show);
    }
  }
}
