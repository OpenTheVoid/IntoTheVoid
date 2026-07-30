// Decompiled with JetBrains decompiler
// Type: TPSFramework.ParticleSystemLevelSetting
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using System.Linq;
using TPS.RunTime.GameEvent;
using UnityEngine;

#nullable disable
namespace TPSFramework;

public class ParticleSystemLevelSetting : MonoBehaviour
{
  public List<ParticleSystemLevelSetting.ParticleSystemLevelSettingCount> particleCountDict;
  public List<ParticleSystemLevelSetting.TrailRendererLevelSetting> trailRendererDict;
  public bool RuntimeRefresh;
  private EffectLevel lastEffectLevel = EffectLevel.High;

  public string AllText()
  {
    return $"粒子数汇总: 低 {this.particleCountDict.Sum<ParticleSystemLevelSetting.ParticleSystemLevelSettingCount>((Func<ParticleSystemLevelSetting.ParticleSystemLevelSettingCount, int>) (next => Math.Max(next.lowParticleCount, 0)))} , 中 {this.particleCountDict.Sum<ParticleSystemLevelSetting.ParticleSystemLevelSettingCount>((Func<ParticleSystemLevelSetting.ParticleSystemLevelSettingCount, int>) (next => Math.Max(next.midParticleCount, 0)))}, 高 {this.particleCountDict.Sum<ParticleSystemLevelSetting.ParticleSystemLevelSettingCount>((Func<ParticleSystemLevelSetting.ParticleSystemLevelSettingCount, int>) (next => Math.Max(next.highParticleCount, 0)))}";
  }

  public string AllTrailText()
  {
    return $"拖尾数汇总: 低 {this.trailRendererDict.Count<ParticleSystemLevelSetting.TrailRendererLevelSetting>((Func<ParticleSystemLevelSetting.TrailRendererLevelSetting, bool>) (t => t.lowVertexCount > 0))} , 中 {this.trailRendererDict.Count<ParticleSystemLevelSetting.TrailRendererLevelSetting>((Func<ParticleSystemLevelSetting.TrailRendererLevelSetting, bool>) (t => t.midVertexCount > 0))}, 高 {this.trailRendererDict.Count<ParticleSystemLevelSetting.TrailRendererLevelSetting>((Func<ParticleSystemLevelSetting.TrailRendererLevelSetting, bool>) (t => t.highVertexCount > 0))}";
  }

  public void Awake()
  {
    if (!this.RuntimeRefresh)
      return;
    GlobalEvent.AddEvent((Enum) GameSettingTag.Graphic, new EventHandle(this.OnGraphicChange));
  }

  public void OnDestroy()
  {
    if (!this.RuntimeRefresh)
      return;
    GlobalEvent.RemoveEvent((Enum) GameSettingTag.Graphic, new EventHandle(this.OnGraphicChange));
  }

  public void OnGraphicChange(object[] args)
  {
    if (!(args[0] is SettingGraphicType.EffectLevel) || !(args[1] is EffectLevel level))
      return;
    this.SetEffectLevel(level);
  }

  public void OnEnable() => this.SetEffectLevel(QualityManager.EffectLevel);

  public void SetEffectLevel(EffectLevel level)
  {
    if (level == this.lastEffectLevel)
      return;
    this.lastEffectLevel = QualityManager.EffectLevel;
    this.SetParticleLevel(level);
    this.SetTrailLevel(level);
  }

  public void SetParticleLevel(EffectLevel level)
  {
    this.lastEffectLevel = QualityManager.EffectLevel;
    foreach (ParticleSystemLevelSetting.ParticleSystemLevelSettingCount levelSettingCount in this.particleCountDict)
    {
      if ((UnityEngine.Object) levelSettingCount.p == (UnityEngine.Object) null)
      {
        LogManager.LogError($"特效 {this.gameObject.name} 中的 ParticleSystemLevelSetting 有空的粒子系统");
      }
      else
      {
        ParticleSystem.MainModule main = levelSettingCount.p.main;
        switch (QualityManager.EffectLevel)
        {
          case EffectLevel.Low:
            if (levelSettingCount.lowParticleCount <= 0)
            {
              ((Component) levelSettingCount.p).gameObject.CustomActive(false);
              continue;
            }
            ((Component) levelSettingCount.p).gameObject.CustomActive(true);
            (main).maxParticles = levelSettingCount.lowParticleCount;
            continue;
          case EffectLevel.Middle:
            if (levelSettingCount.midParticleCount <= 0)
            {
              ((Component) levelSettingCount.p).gameObject.CustomActive(false);
              continue;
            }
            ((Component) levelSettingCount.p).gameObject.CustomActive(true);
            (main).maxParticles = levelSettingCount.midParticleCount;
            continue;
          case EffectLevel.High:
            if (levelSettingCount.highParticleCount <= 0)
            {
              ((Component) levelSettingCount.p).gameObject.CustomActive(false);
              continue;
            }
            ((Component) levelSettingCount.p).gameObject.CustomActive(true);
            (main).maxParticles = levelSettingCount.highParticleCount;
            continue;
          default:
            continue;
        }
      }
    }
  }

  public void SetTrailLevel(EffectLevel level)
  {
    foreach (ParticleSystemLevelSetting.TrailRendererLevelSetting rendererLevelSetting in this.trailRendererDict)
    {
      if ((UnityEngine.Object) rendererLevelSetting.trail == (UnityEngine.Object) null)
      {
        LogManager.LogError($"特效 {this.gameObject.name} 中的 ParticleSystemLevelSetting 有空的拖尾渲染器");
      }
      else
      {
        switch (level)
        {
          case EffectLevel.Low:
            if (rendererLevelSetting.lowVertexCount <= 0)
            {
              rendererLevelSetting.trail.gameObject.CustomActive(false);
              continue;
            }
            rendererLevelSetting.trail.gameObject.CustomActive(true);
            continue;
          case EffectLevel.Middle:
            if (rendererLevelSetting.midVertexCount <= 0)
            {
              rendererLevelSetting.trail.gameObject.CustomActive(false);
              continue;
            }
            rendererLevelSetting.trail.gameObject.CustomActive(true);
            continue;
          case EffectLevel.High:
            if (rendererLevelSetting.highVertexCount <= 0)
            {
              rendererLevelSetting.trail.gameObject.CustomActive(false);
              continue;
            }
            rendererLevelSetting.trail.gameObject.CustomActive(true);
            continue;
          default:
            continue;
        }
      }
    }
  }

  [Serializable]
  public struct ParticleSystemLevelSettingCount
  {
    public ParticleSystem p;
    public int lowParticleCount;
    public int midParticleCount;
    public int highParticleCount;

    public string GetMax()
    {
      ParticleSystem.MainModule main = this.p.main;
      return "粒子maxParticles参考值: " + (main).maxParticles.ToString();
    }
  }

  [Serializable]
  public struct TrailRendererLevelSetting
  {
    public TrailRenderer trail;
    public int lowVertexCount;
    public int midVertexCount;
    public int highVertexCount;

    public string GetTrailInfo()
    {
      return (UnityEngine.Object) this.trail == (UnityEngine.Object) null ? "拖尾为空" : $"拖尾参考值: 时间{this.trail.time:F2}, 顶点{this.trail.numCornerVertices}";
    }
  }
}
