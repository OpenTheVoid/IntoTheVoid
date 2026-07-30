// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.WWWFormInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

internal sealed class WWWFormInfo : IReference
{
  private WWWForm m_WWWForm;
  private object m_UserData;

  public WWWFormInfo()
  {
    this.m_WWWForm = (WWWForm) null;
    this.m_UserData = (object) null;
  }

  public WWWForm WWWForm => this.m_WWWForm;

  public object UserData => this.m_UserData;

  public static WWWFormInfo Create(WWWForm wwwForm, object userData)
  {
    WWWFormInfo wwwFormInfo = ReferencePool.Acquire<WWWFormInfo>();
    wwwFormInfo.m_WWWForm = wwwForm;
    wwwFormInfo.m_UserData = userData;
    return wwwFormInfo;
  }

  public void Clear()
  {
    this.m_WWWForm = (WWWForm) null;
    this.m_UserData = (object) null;
  }
}
