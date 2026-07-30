// Decompiled with JetBrains decompiler
// Type: GameSettingAsset
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Sirenix.OdinInspector;
using TPS.RunTime;
using TPS.RunTime.GameEvent;
using UnityEngine;

#nullable disable
public class GameSettingAsset : SerializedScriptableObject
{
  public GameSettingResetFields GameSettingResetFields;
  [SerializeField]
  private GameSettingData GameSettingDataDefaultPC;
  [SerializeField]
  private GameSettingGraphicsData GameSettingGraphicsDataPC;
  [SerializeField]
  private GameSettingKeyboard keyboardSettingDataPC;
  [SerializeField]
  private AnimationCurve SpeedAccCurvePC;
  [SerializeField]
  private AnimationCurve DisAccCurvePC;
  [SerializeField]
  private float HorizontalViewValueRatioPC;
  [SerializeField]
  private float VerticalViewValueRatioPC;
  [SerializeField]
  private AnimationCurve CamInputFirstFrameCurvePC;
  [SerializeField]
  private GameSettingData GameSettingDataDefaultPhone;
  [SerializeField]
  private GameSettingGraphicsData GameSettingGraphicsDataPhone;
  [SerializeField]
  private AnimationCurve SpeedAccCurvePhone = AnimationCurve.Linear(0.0f, 0.0f, 50f, 2f);
  [SerializeField]
  private AnimationCurve DisAccCurvePhone = AnimationCurve.Linear(0.0f, 0.0f, 50f, 2f);
  [SerializeField]
  private float HorizontalViewValueRatioPhone;
  [SerializeField]
  private float VerticalViewValueRatioPhone;
  [SerializeField]
  private AnimationCurve CamInputFirstFrameCurvePhone;
  public AnimationCurve DisWeightCurve = AnimationCurve.Linear(0.0f, 0.0f, 1f, 1f);
  public AnimationCurve AngleWeightCurve = AnimationCurve.Linear(0.0f, 0.0f, 1f, 1f);
  public AnimationCurve DisAngleCurve = AnimationCurve.Linear(0.0f, 5f, 1f, 5f);
  public float PCAimAbsorbFactor = 1f;
  public GameSettingData GameSettingDataUser;

  public GameSettingData GameSettingDataDefault
  {
    get => this.GameSettingDataDefaultPC;
    set => this.GameSettingDataDefaultPC = value;
  }

  public GameSettingGraphicsData GameSettingGraphicsData
  {
    get => this.GameSettingGraphicsDataPC;
    set => this.GameSettingGraphicsDataPC = value;
  }

  public GameSettingKeyboard keyboardSettingData
  {
    get => this.keyboardSettingDataPC;
    set => this.keyboardSettingDataPC = value;
  }

  public AnimationCurve SpeedAccCurve
  {
    get => this.SpeedAccCurvePC;
    set => this.SpeedAccCurvePC = value;
  }

  public AnimationCurve DisAccCurve
  {
    get => this.DisAccCurvePC;
    set => this.DisAccCurvePC = value;
  }

  public float HorizontalViewValueRatio
  {
    get => this.HorizontalViewValueRatioPC;
    set => this.HorizontalViewValueRatioPC = value;
  }

  public float VerticalViewValueRatio
  {
    get => this.VerticalViewValueRatioPC;
    set => this.VerticalViewValueRatioPC = value;
  }

  public AnimationCurve CamInputFirstFrameCurve
  {
    get => this.CamInputFirstFrameCurvePC;
    set => this.CamInputFirstFrameCurvePC = value;
  }

  public void TryResetByPerformanceLevel()
  {
    DevicePerformanceLevel performanceLevel = DevicePerformanceUtil.GetDevicePerformanceLevel();
    if (this.GameSettingGraphicsData.GameSettingGraphicsCustom.SceneLevel != GraphicsQualityType.Lowes)
      return;
    GameSettingGraphics settingGraphicsCustom = this.GameSettingGraphicsData.GameSettingGraphicsCustom;
    GraphicsQualityType graphicsQualityType;
    switch (performanceLevel)
    {
      case DevicePerformanceLevel.Mid:
        graphicsQualityType = GraphicsQualityType.High;
        break;
      case DevicePerformanceLevel.High:
        graphicsQualityType = GraphicsQualityType.Highest;
        break;
      default:
        graphicsQualityType = GraphicsQualityType.Low;
        break;
    }
    settingGraphicsCustom.SceneLevel = graphicsQualityType;
  }
}
