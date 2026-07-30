// Decompiled with JetBrains decompiler
// Type: CommonSceneAnimatorControl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using Sirenix.Utilities;
using System;
using System.Collections.Generic;
using TPS.RunTime;

#nullable disable
public class CommonSceneAnimatorControl : CommonComponentBase
{
  public SharedPString TagName;
  public SharedPString ChildName;
  public SharedPString FloatKey;
  public SharedPFloat FloatValue;
  private SceneAnimatorIdentifier _identifier;

  public override void OnAwake(int uid)
  {
    this.TagName?.SafeSetReferenceID(uid);
    this.ChildName?.SafeSetReferenceID(uid);
    this.FloatValue?.SafeSetReferenceID(uid);
    this.FloatKey?.SafeSetReferenceID(uid);
  }

  public override IComponent Copy()
  {
    CommonSceneAnimatorControl sceneAnimatorControl = ReferencePool.Acquire<CommonSceneAnimatorControl>();
    sceneAnimatorControl.TagName = this.TagName?.Copy();
    sceneAnimatorControl.FloatValue = this.FloatValue?.Copy();
    sceneAnimatorControl.ChildName = this.ChildName?.Copy();
    sceneAnimatorControl.FloatKey = this.FloatKey?.Copy();
    return (IComponent) sceneAnimatorControl;
  }

  public override void Clear()
  {
    SharedPString tagName = this.TagName;
    if (tagName != null)
      ((IReference) tagName).Release();
    SharedPString childName = this.ChildName;
    if (childName != null)
      ((IReference) childName).Release();
    SharedPFloat floatValue = this.FloatValue;
    if (floatValue != null)
      ((IReference) floatValue).Release();
    SharedPString floatKey = this.FloatKey;
    if (floatKey == null)
      return;
    ((IReference) floatKey).Release();
  }

  public override bool OnEnter()
  {
    SceneAnimatorIdentifier[] objectsOfType = UnityEngine.Object.FindObjectsOfType<SceneAnimatorIdentifier>();
    if (objectsOfType == null || this.TagName == null || this.TagName.Value == null)
      return false;
    string str = this.TagName.Value;
    SceneAnimatorIdentifier animatorIdentifier1 = (SceneAnimatorIdentifier) null;
    foreach (SceneAnimatorIdentifier animatorIdentifier2 in objectsOfType)
    {
      if (animatorIdentifier2.Tag == str)
      {
        animatorIdentifier1 = animatorIdentifier2;
        break;
      }
    }
    if ((UnityEngine.Object) animatorIdentifier1 == (UnityEngine.Object) null)
      return false;
    SharedPFloat floatValue = this.FloatValue;
    float num = floatValue != null ? floatValue.Value : 0.0f;
    string name = this.FloatKey?.Value ?? string.Empty;
    if (this.ChildName != null && this.ChildName.Value != null)
    {
      string[] strArray = this.ChildName.Value.Split('|', StringSplitOptions.None);
      if (LinqExtensions.IsNullOrEmpty<string>((IList<string>) strArray))
        return false;
      foreach (string childName in strArray)
        animatorIdentifier1.SetChildFloat(childName, name, num);
    }
    else
      animatorIdentifier1.SetFloat(name, num);
    return true;
  }

  public override bool OnExit() => true;
}
