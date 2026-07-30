// Decompiled with JetBrains decompiler
// Type: PerformanceLevel
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime;
using TPS.RunTime.GameEvent;
using UnityEngine;

#nullable disable
public class PerformanceLevel : MonoBehaviour
{
  public bool auto;
  public GraphicsQualityType performanceLevel = GraphicsQualityType.High;
  public PerformanceLevel.DeviceType Device;
  public DevicePerformanceLevel DeviceLevel;

  public void SetActiveByLevel(GraphicsQualityType level)
  {
    bool flag = true;
    DevicePerformanceLevel performanceLevel = DevicePerformanceUtil.GetDevicePerformanceLevel();
    switch (this.Device)
    {
      case PerformanceLevel.DeviceType.None:
        flag = true;
        break;
      case PerformanceLevel.DeviceType.Device:
        flag = performanceLevel >= this.DeviceLevel;
        break;
      case PerformanceLevel.DeviceType.OnlyMobile:
        flag = !Application.isMobilePlatform || performanceLevel >= this.DeviceLevel;
        break;
    }
    if (!flag)
      this.gameObject.SetActive(false);
    else
      this.gameObject.SetActive(this.performanceLevel <= level);
  }

  public void OnEnable()
  {
    if (!this.auto)
      return;
    this.SetActiveByLevel(QualityManager.SceneLevel);
  }

  public enum DeviceType
  {
    None,
    Device,
    OnlyMobile,
  }
}
