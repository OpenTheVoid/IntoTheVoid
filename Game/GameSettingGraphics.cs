// Decompiled with JetBrains decompiler
// Type: GameSettingGraphics
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime.GameEvent;
using TPSLuaFramework.GameSettingAttribute;
using UnityEngine;
using UnityEngine.Serialization;
using XLua;

#nullable disable
[Serializable]
public class GameSettingGraphics
{
  [UIBoxGroup("显示设置")]
  [UIManuallySave]
  [UIStyle(UIStyleEnum.Custom)]
  [UILabelText("全屏模式")]
  public FullScreenMode ScreenMode;
  [UIBoxGroup("显示设置")]
  [UIManuallySave]
  [UIStyle(UIStyleEnum.Custom)]
  [UILabelText("长宽比")]
  public AspectRatioType AspectRatio;
  [UIBoxGroup("进阶设置")]
  [UIStyle(UIStyleEnum.Choice)]
  [UILabelText("贴图质量")]
  [UIManuallySave]
  public GraphicsQualityType TextureQuality;
  [FormerlySerializedAs("SceneQuality")]
  [UIBoxGroup("进阶设置")]
  [UIStyle(UIStyleEnum.Choice)]
  [UILabelText("场景质量")]
  [UIManuallySave]
  public GraphicsQualityType SceneLevel;
  [UIBoxGroup("显示设置")]
  [UIStyle(UIStyleEnum.Custom)]
  [UIManuallySave]
  [UILabelText("分辨率")]
  public ResolutionQualityType ResolutionRatio;
  [UIBoxGroup("进阶设置")]
  [UIStyle(UIStyleEnum.Choice)]
  [UIManuallySave]
  [UILabelText("阴影质量")]
  public ShadowQualityType ShadowQuality;
  [UIBoxGroup("进阶设置")]
  [UIStyle(UIStyleEnum.Choice)]
  [UIManuallySave]
  [UILabelText("帧率")]
  public FPSType Fps;
  [UIBoxGroup("进阶设置")]
  [UIManuallySave]
  [UILabelText("HDR")]
  public bool HDR;
  [UIBoxGroup("进阶设置")]
  [UIManuallySave]
  [UIStyle(UIStyleEnum.Switch)]
  [UIShowIf(UIShowIfAttribute.Platform.PC)]
  [UILabelText("后处理")]
  public bool PostProcessing;
  [UIBoxGroup("进阶设置")]
  [UIManuallySave]
  [UIStyle(UIStyleEnum.Choice)]
  [UIShowIf(UIShowIfAttribute.Platform.PC)]
  [UILabelText("后处理等级")]
  public PostProcessingLevel PostProcessingLevel;
  [UIBoxGroup("进阶设置")]
  [UIManuallySave]
  [UIStyle(UIStyleEnum.Choice)]
  [UILabelText("特效质量")]
  public EffectLevel EffectLevel;
  [UIBoxGroup("进阶设置")]
  [UIManuallySave]
  [UIStyle(UIStyleEnum.Switch)]
  [UILabelText("屏幕抖动")]
  public bool ScreenJitter;
  [UIBoxGroup("进阶设置")]
  [UIStyle(UIStyleEnum.Switch)]
  [UIManuallySave]
  [UILabelText("垂直同步")]
  [UIShowIf(UIShowIfAttribute.Platform.PC)]
  public bool VSync;
  [UIBoxGroup("进阶设置")]
  [UIManuallySave]
  [UIStyle(UIStyleEnum.Choice)]
  [UILabelText("抗锯齿")]
  [FormerlySerializedAs("Msaa")]
  public AntiAliasingType antiAliasing;
  [LuaCallCSharp(GenFlag.No)]
  public static Dictionary<AspectRatioType, Dictionary<ResolutionQualityType, ResolutionType>> PcResolutionPreset = new Dictionary<AspectRatioType, Dictionary<ResolutionQualityType, ResolutionType>>()
  {
    {
      AspectRatioType.FiveToFour,
      new Dictionary<ResolutionQualityType, ResolutionType>()
      {
        {
          ResolutionQualityType.Low,
          new ResolutionType(1024 /*0x0400*/, 768 /*0x0300*/)
        },
        {
          ResolutionQualityType.Middle,
          new ResolutionType(1152, 864)
        },
        {
          ResolutionQualityType.High,
          new ResolutionType(1280 /*0x0500*/, 960)
        },
        {
          ResolutionQualityType.Highest,
          new ResolutionType(1440, 1080)
        },
        {
          ResolutionQualityType.UltraHigh,
          new ResolutionType(1600, 1200)
        },
        {
          ResolutionQualityType.InvincibleHigh,
          new ResolutionType(1920, 1440)
        },
        {
          ResolutionQualityType.UltraInvincibleHigh,
          new ResolutionType(1920, 1440)
        }
      }
    },
    {
      AspectRatioType.FourToThree,
      new Dictionary<ResolutionQualityType, ResolutionType>()
      {
        {
          ResolutionQualityType.Low,
          new ResolutionType(1024 /*0x0400*/, 768 /*0x0300*/)
        },
        {
          ResolutionQualityType.Middle,
          new ResolutionType(1152, 864)
        },
        {
          ResolutionQualityType.High,
          new ResolutionType(1280 /*0x0500*/, 960)
        },
        {
          ResolutionQualityType.Highest,
          new ResolutionType(1280 /*0x0500*/, 1024 /*0x0400*/)
        },
        {
          ResolutionQualityType.UltraHigh,
          new ResolutionType(1440, 1080)
        },
        {
          ResolutionQualityType.InvincibleHigh,
          new ResolutionType(1600, 1200)
        },
        {
          ResolutionQualityType.UltraInvincibleHigh,
          new ResolutionType(1920, 1440)
        }
      }
    },
    {
      AspectRatioType.SixteenToNine,
      new Dictionary<ResolutionQualityType, ResolutionType>()
      {
        {
          ResolutionQualityType.Low,
          new ResolutionType(1280 /*0x0500*/, 720)
        },
        {
          ResolutionQualityType.Middle,
          new ResolutionType(1360, 768 /*0x0300*/)
        },
        {
          ResolutionQualityType.High,
          new ResolutionType(1366, 768 /*0x0300*/)
        },
        {
          ResolutionQualityType.Highest,
          new ResolutionType(1600, 900)
        },
        {
          ResolutionQualityType.UltraHigh,
          new ResolutionType(1920, 1080)
        },
        {
          ResolutionQualityType.InvincibleHigh,
          new ResolutionType(2560 /*0x0A00*/, 1440)
        },
        {
          ResolutionQualityType.UltraInvincibleHigh,
          new ResolutionType(3840 /*0x0F00*/, 2160)
        }
      }
    },
    {
      AspectRatioType.SixteenToTen,
      new Dictionary<ResolutionQualityType, ResolutionType>()
      {
        {
          ResolutionQualityType.Low,
          new ResolutionType(1280 /*0x0500*/, 768 /*0x0300*/)
        },
        {
          ResolutionQualityType.Middle,
          new ResolutionType(1280 /*0x0500*/, 800)
        },
        {
          ResolutionQualityType.High,
          new ResolutionType(1440, 900)
        },
        {
          ResolutionQualityType.Highest,
          new ResolutionType(1600, 1024 /*0x0400*/)
        },
        {
          ResolutionQualityType.UltraHigh,
          new ResolutionType(1680, 1050)
        },
        {
          ResolutionQualityType.InvincibleHigh,
          new ResolutionType(1920, 1200)
        },
        {
          ResolutionQualityType.UltraInvincibleHigh,
          new ResolutionType(2560 /*0x0A00*/, 1600)
        }
      }
    },
    {
      AspectRatioType.TwoOneNine,
      new Dictionary<ResolutionQualityType, ResolutionType>()
      {
        {
          ResolutionQualityType.Low,
          new ResolutionType(1792 /*0x0700*/, 768 /*0x0300*/)
        },
        {
          ResolutionQualityType.Middle,
          new ResolutionType(2560 /*0x0A00*/, 1080)
        },
        {
          ResolutionQualityType.High,
          new ResolutionType(3440, 1440)
        },
        {
          ResolutionQualityType.Highest,
          new ResolutionType(3840 /*0x0F00*/, 1600)
        },
        {
          ResolutionQualityType.UltraHigh,
          new ResolutionType(5120, 2160)
        },
        {
          ResolutionQualityType.InvincibleHigh,
          new ResolutionType(5120, 2160)
        },
        {
          ResolutionQualityType.UltraInvincibleHigh,
          new ResolutionType(5120, 2160)
        }
      }
    },
    {
      AspectRatioType.ThreeTwoNine,
      new Dictionary<ResolutionQualityType, ResolutionType>()
      {
        {
          ResolutionQualityType.Low,
          new ResolutionType(3840 /*0x0F00*/, 1080)
        },
        {
          ResolutionQualityType.Middle,
          new ResolutionType(5120, 1440)
        },
        {
          ResolutionQualityType.High,
          new ResolutionType(5120, 1440)
        },
        {
          ResolutionQualityType.Highest,
          new ResolutionType(5120, 1440)
        },
        {
          ResolutionQualityType.UltraHigh,
          new ResolutionType(5120, 1440)
        },
        {
          ResolutionQualityType.InvincibleHigh,
          new ResolutionType(5120, 1440)
        },
        {
          ResolutionQualityType.UltraInvincibleHigh,
          new ResolutionType(5120, 1440)
        }
      }
    }
  };

  [LuaCallCSharp(GenFlag.No)]
  public static ResolutionType GetResolution(AspectRatioType a, ResolutionQualityType b)
  {
    return GameSettingGraphics.PcResolutionPreset[a][b];
  }
}
