// Decompiled with JetBrains decompiler
// Type: UltimateSpawner.DebugUtil.SpawnControllerGUIStatsLegacy
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using UnityEngine;

#nullable disable
namespace UltimateSpawner.DebugUtil;

public class SpawnControllerGUIStatsLegacy : MonoBehaviour
{
  public SpawnController observedController;
  public int labelWidth = 180;
  public int labelOffsetY = -6;

  public virtual void Awake()
  {
    if ((UnityEngine.Object) this.observedController == (UnityEngine.Object) null)
      this.observedController = this.GetComponent<SpawnController>();
    if (!((UnityEngine.Object) this.observedController == (UnityEngine.Object) null))
      return;
    this.observedController = UnityEngine.Object.FindObjectOfType<SpawnController>();
  }

  public virtual void OnGUI()
  {
    if ((UnityEngine.Object) this.observedController == (UnityEngine.Object) null)
    {
      Debug.LogWarning((object) (this.name + ": No observed controller could be found"));
      this.enabled = false;
    }
    else
    {
      GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
      this.DisplayControllerStats("Spawn Controller Stats");
      GUILayout.EndVertical();
    }
  }

  public virtual void DisplayControllerStats(string windowTitle)
  {
    TextAnchor alignment = GUI.skin.label.alignment;
    GUI.skin.label.alignment = TextAnchor.MiddleCenter;
    GUILayout.Label(windowTitle, Array.Empty<GUILayoutOption>());
    GUI.skin.label.alignment = alignment;
    GUILayout.Label(GUIContent.none, new GUILayoutOption[1]
    {
      GUILayout.Height(1f)
    });
    this.DisplayControllerStat("Is Spawning", (object) this.observedController.IsSpawning);
    this.DisplayControllerStat("Is Trying To Spawn", (object) this.observedController.IsTryingToSpawn);
    this.DisplayControllerStat("Is Paused", (object) this.observedController.IsPaused);
    this.DisplayControllerStat("Spawned Item Count", (object) this.observedController.SpawnedItemCount);
    this.DisplayControllerStat("Total Spawned Item Count", (object) this.observedController.TotalSpawnedItemCount);
    this.DisplayControllerStat("Total Destroyed Item Count", (object) this.observedController.TotalDestroyedItemCount);
  }

  public virtual void DisplayControllerStat(string statName, object statValue)
  {
    GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
    GUILayout.Label(statName + ":", new GUILayoutOption[1]
    {
      GUILayout.Width((float) this.labelWidth)
    });
    GUILayout.Label(statValue.ToString(), Array.Empty<GUILayoutOption>());
    GUILayout.EndHorizontal();
    GUILayout.Space((float) this.labelOffsetY);
  }
}
