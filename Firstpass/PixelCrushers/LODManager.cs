// Decompiled with JetBrains decompiler
// Type: PixelCrushers.LODManager
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class LODManager : MonoBehaviour
{
  [Tooltip("The LODs (levels of detail).")]
  [SerializeField]
  private LODManager.LOD[] m_levels;
  [Tooltip("The frequency at which to check distance from the player and update the current LOD if necessary.")]
  [SerializeField]
  private float m_monitorFrequency = 5f;
  private int m_currentLevel;
  private WaitForSeconds m_currentWaitForSeconds = new WaitForSeconds(60f);
  private float m_currentWaitForSecondsValue;

  public LODManager.LOD[] levels
  {
    get => this.m_levels;
    set => this.m_levels = value;
  }

  public float monitorFrequency
  {
    get => this.m_monitorFrequency;
    set => this.m_monitorFrequency = value;
  }

  public Transform player { get; set; }

  private void Start()
  {
    this.FindPlayer();
    this.StartCoroutine(this.MonitorLOD());
  }

  public void FindPlayer()
  {
    GameObject withTag = GameObject.FindWithTag("Player");
    this.player = (UnityEngine.Object) withTag != (UnityEngine.Object) null ? withTag.transform : (Transform) null;
  }

  private IEnumerator MonitorLOD()
  {
    yield return (object) new WaitForSeconds(UnityEngine.Random.value);
    this.m_currentWaitForSecondsValue = -1f;
    while (true)
    {
      this.CheckLOD();
      if ((double) this.monitorFrequency != (double) this.m_currentWaitForSecondsValue)
      {
        this.m_currentWaitForSecondsValue = this.monitorFrequency;
        this.m_currentWaitForSeconds = new WaitForSeconds(this.monitorFrequency);
      }
      yield return (object) this.m_currentWaitForSeconds;
    }
  }

  public void CheckLOD()
  {
    if ((UnityEngine.Object) this.player == (UnityEngine.Object) null || this.levels == null || this.levels.Length == 0)
      return;
    float distance = Vector3.Distance(this.transform.position, this.player.position);
    if (this.levels[this.m_currentLevel].Contains(distance))
      return;
    for (int parameter = 0; parameter < this.levels.Length; ++parameter)
    {
      if (this.levels[parameter].Contains(distance))
      {
        this.m_currentLevel = parameter;
        this.BroadcastMessage("OnLOD", (object) parameter, SendMessageOptions.DontRequireReceiver);
        break;
      }
    }
  }

  public static List<string> ZonePluginActivator()
  {
    return new List<string>()
    {
      "monitorFrequency|System.Single|0|99999|1|The frequency at which to check distance from the player and update the current LOD if necessary."
    };
  }

  [Serializable]
  public class LOD
  {
    [Tooltip("The minimum distance for this LOD.")]
    [SerializeField]
    private float m_minDistance;
    [Tooltip("The max distance for this LOD.")]
    [SerializeField]
    private float m_maxDistance = float.PositiveInfinity;

    public float minDistance
    {
      get => this.m_minDistance;
      set => this.m_minDistance = value;
    }

    public float maxDistance
    {
      get => this.m_maxDistance;
      set => this.m_maxDistance = value;
    }

    public bool Contains(float distance)
    {
      return (double) this.minDistance <= (double) distance && (double) distance <= (double) this.maxDistance;
    }
  }
}
