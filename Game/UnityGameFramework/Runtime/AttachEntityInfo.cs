// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.AttachEntityInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

internal sealed class AttachEntityInfo : IReference
{
  private Transform m_ParentTransform;
  private object m_UserData;

  public AttachEntityInfo()
  {
    this.m_ParentTransform = (Transform) null;
    this.m_UserData = (object) null;
  }

  public Transform ParentTransform => this.m_ParentTransform;

  public object UserData => this.m_UserData;

  public static AttachEntityInfo Create(Transform parentTransform, object userData)
  {
    AttachEntityInfo attachEntityInfo = ReferencePool.Acquire<AttachEntityInfo>();
    attachEntityInfo.m_ParentTransform = parentTransform;
    attachEntityInfo.m_UserData = userData;
    return attachEntityInfo;
  }

  public void Clear()
  {
    this.m_ParentTransform = (Transform) null;
    this.m_UserData = (object) null;
  }
}
