// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.PlaySoundInfo
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

internal sealed class PlaySoundInfo : IReference
{
  private Entity m_BindingEntity;
  private Vector3 m_WorldPosition;
  private object m_UserData;

  public PlaySoundInfo()
  {
    this.m_BindingEntity = (Entity) null;
    this.m_WorldPosition = Vector3.zero;
    this.m_UserData = (object) null;
  }

  public Entity BindingEntity => this.m_BindingEntity;

  public Vector3 WorldPosition => this.m_WorldPosition;

  public object UserData => this.m_UserData;

  public static PlaySoundInfo Create(Entity bindingEntity, Vector3 worldPosition, object userData)
  {
    PlaySoundInfo playSoundInfo = ReferencePool.Acquire<PlaySoundInfo>();
    playSoundInfo.m_BindingEntity = bindingEntity;
    playSoundInfo.m_WorldPosition = worldPosition;
    playSoundInfo.m_UserData = userData;
    return playSoundInfo;
  }

  public void Clear()
  {
    this.m_BindingEntity = (Entity) null;
    this.m_WorldPosition = Vector3.zero;
    this.m_UserData = (object) null;
  }
}
