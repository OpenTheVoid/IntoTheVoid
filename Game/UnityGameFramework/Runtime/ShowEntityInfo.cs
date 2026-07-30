// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.ShowEntityInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using System;

#nullable disable
namespace UnityGameFramework.Runtime;

internal sealed class ShowEntityInfo : IReference
{
  private Type m_EntityLogicType;
  private object m_UserData;

  public ShowEntityInfo()
  {
    this.m_EntityLogicType = (Type) null;
    this.m_UserData = (object) null;
  }

  public Type EntityLogicType => this.m_EntityLogicType;

  public object UserData => this.m_UserData;

  public static ShowEntityInfo Create(Type entityLogicType, object userData)
  {
    ShowEntityInfo showEntityInfo = ReferencePool.Acquire<ShowEntityInfo>();
    showEntityInfo.m_EntityLogicType = entityLogicType;
    showEntityInfo.m_UserData = userData;
    return showEntityInfo;
  }

  public void Clear()
  {
    this.m_EntityLogicType = (Type) null;
    this.m_UserData = (object) null;
  }
}
