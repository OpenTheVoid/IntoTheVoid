// Decompiled with JetBrains decompiler
// Type: ReflexControl
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Events;
using System;
using TPS.RunTime.GameEvent;
using UnityEngine;

#nullable disable
public class ReflexControl : MonoBehaviour
{
  [SerializeField]
  private bool reflectionEnabledAtStart = true;
  [HideInInspector]
  public bool externalReflectionEnabled = true;
  private bool previousReflectionState;
  private Renderer[] renderers;
  private const string ReflectionKeyword = "_REFLECTION_ON";
  private const string ReflectionStr = "_Refletion";

  private void Awake()
  {
    this.renderers = this.GetComponentsInChildren<Renderer>(true);
    this.previousReflectionState = false;
    this.ChangeScenelevel(QualityManager.SceneLevel);
    Opsive.Shared.Events.EventHandler.RegisterEvent<GraphicsQualityType>("SetSceneLevel", new Action<GraphicsQualityType>(this.ChangeScenelevel));
  }

  private void OnDestroy()
  {
    Opsive.Shared.Events.EventHandler.UnregisterEvent<GraphicsQualityType>("SetSceneLevel", new Action<GraphicsQualityType>(this.ChangeScenelevel));
  }

  public void ChangeScenelevel(GraphicsQualityType level)
  {
    this.externalReflectionEnabled = level != GraphicsQualityType.Low;
    this.UpdateReflection();
  }

  public void SetReflection(bool enabled)
  {
    this.externalReflectionEnabled = enabled;
    this.UpdateReflection();
  }

  private void UpdateReflection()
  {
    bool flag = this.reflectionEnabledAtStart && this.externalReflectionEnabled;
    if (this.previousReflectionState == flag || this.renderers == null || this.renderers.Length == 0)
      return;
    foreach (Renderer renderer in this.renderers)
    {
      if (!((UnityEngine.Object) renderer == (UnityEngine.Object) null))
      {
        foreach (Material material in renderer.materials)
        {
          if (flag)
          {
            material.EnableKeyword("_REFLECTION_ON");
            material.SetFloat("_Refletion", 1f);
          }
          else
          {
            material.DisableKeyword("_REFLECTION_ON");
            material.SetFloat("_Refletion", 0.0f);
          }
        }
      }
    }
    this.previousReflectionState = flag;
  }
}
