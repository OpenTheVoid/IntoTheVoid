// Decompiled with JetBrains decompiler
// Type: VolumeFollowCamera
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using UnityEngine;
using UnityEngine.Rendering;

#nullable disable
[DefaultExecutionOrder(110)]
public class VolumeFollowCamera : MonoBehaviour
{
  public VolumeFollowCamera.VolumeType volumeType;
  private Camera m_targetCamera;
  private Volume m_volume;
  private bool m_isRegistered;
  private int m_UniqueId;

  private Camera targetCamera
  {
    get
    {
      if (!(bool) (Object) this.m_targetCamera)
        this.m_targetCamera = this.volumeType == VolumeFollowCamera.VolumeType.UIVolume ? Singleton<UICameraManager>.instance.uiCamera : Camera.main;
      return this.m_targetCamera;
    }
  }

  public int VolumeId => this.m_UniqueId;

  public Volume Volume
  {
    get
    {
      if (!(bool) (Object) this.m_volume)
        this.m_volume = this.GetComponent<Volume>();
      return this.m_volume;
    }
  }

  private void LateUpdate()
  {
    if (!(bool) (Object) GameEntry.Lua || !(bool) (Object) this.targetCamera)
      return;
    this.transform.position = this.targetCamera.transform.position;
  }

  private void OnDestroy()
  {
    this.UnregisterFromVolumeManager();
    this.m_targetCamera = (Camera) null;
  }

  private void Awake()
  {
    if ((bool) (Object) this.Volume)
      return;
    LogManager.LogError($"VolumeFollowCamera: GameObject {this.gameObject.name} 缺少Volume组件");
  }

  private void Start()
  {
    if (this.volumeType != VolumeFollowCamera.VolumeType.MainVolume)
      return;
    this.RegisterToVolumeManager();
  }

  public void RegisterToVolumeManager()
  {
    if (this.m_isRegistered)
      return;
    if (!(bool) (Object) this.Volume)
    {
      LogManager.LogError($"无法注册Volume {this.VolumeId}：缺少Volume组件");
    }
    else
    {
      VolumeManager instance = Singleton<VolumeManager>.GetInstance();
      if (instance != null)
      {
        this.m_UniqueId = VolumeManager.GetUid;
        instance.RegisterVolume(this.m_UniqueId, this.m_volume);
        this.m_isRegistered = true;
      }
      else
        LogManager.LogError("VolumeManager实例不存在，无法注册Volume");
    }
  }

  public void UnregisterFromVolumeManager()
  {
    if (!this.m_isRegistered)
      return;
    VolumeManager instance = Singleton<VolumeManager>.GetInstance();
    if (instance == null)
      return;
    int uniqueId = this.VolumeId != 0 ? this.VolumeId : ((bool) (Object) this.Volume ? this.Volume.GetInstanceID() : 0);
    if (uniqueId != 0)
      instance.UnregisterVolume(uniqueId);
    this.m_isRegistered = false;
  }

  public enum VolumeType
  {
    MainVolume,
    UIVolume,
  }
}
