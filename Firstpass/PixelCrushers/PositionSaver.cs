// Decompiled with JetBrains decompiler
// Type: PixelCrushers.PositionSaver
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class PositionSaver : Saver
{
  [Tooltip("When changing scenes, if a player spawnpoint is specified, move this GameObject to the spawnpoint.")]
  [SerializeField]
  private bool m_usePlayerSpawnpoint;
  [Tooltip("Record positions in every scene. If unticked, only records position in most recent scene.")]
  [SerializeField]
  private bool m_multiscene;
  protected PositionSaver.PositionData m_data;
  protected PositionSaver.MultiscenePositionData m_multisceneData;
  protected NavMeshAgent m_navMeshAgent;

  public bool usePlayerSpawnpoint
  {
    get => this.m_usePlayerSpawnpoint;
    set => this.m_usePlayerSpawnpoint = value;
  }

  protected bool multiscene => this.m_multiscene;

  public override void Awake()
  {
    base.Awake();
    if (this.m_multiscene)
      this.m_multisceneData = new PositionSaver.MultiscenePositionData();
    else
      this.m_data = new PositionSaver.PositionData();
    this.m_navMeshAgent = this.GetComponent<NavMeshAgent>();
  }

  public override string RecordData()
  {
    int buildIndex = SceneManager.GetActiveScene().buildIndex;
    if (this.multiscene)
    {
      bool flag = false;
      for (int index = 0; index < this.m_multisceneData.positions.Count; ++index)
      {
        if (this.m_multisceneData.positions[index].scene == buildIndex)
        {
          flag = true;
          this.m_multisceneData.positions[index].position = this.transform.position;
          this.m_multisceneData.positions[index].rotation = this.transform.rotation;
          break;
        }
      }
      if (!flag)
        this.m_multisceneData.positions.Add(new PositionSaver.ScenePositionData(buildIndex, this.transform.position, this.transform.rotation));
      return SaveSystem.Serialize((object) this.m_multisceneData);
    }
    this.m_data.scene = buildIndex;
    this.m_data.position = this.transform.position;
    this.m_data.rotation = this.transform.rotation;
    return SaveSystem.Serialize((object) this.m_data);
  }

  public override void ApplyData(string s)
  {
    if (this.usePlayerSpawnpoint && (UnityEngine.Object) SaveSystem.playerSpawnpoint != (UnityEngine.Object) null)
    {
      this.SetPosition(SaveSystem.playerSpawnpoint.transform.position, SaveSystem.playerSpawnpoint.transform.rotation);
    }
    else
    {
      if (string.IsNullOrEmpty(s))
        return;
      int buildIndex = SceneManager.GetActiveScene().buildIndex;
      if (this.multiscene)
      {
        PositionSaver.MultiscenePositionData multiscenePositionData = SaveSystem.Deserialize<PositionSaver.MultiscenePositionData>(s, this.m_multisceneData);
        if (multiscenePositionData == null)
          return;
        this.m_multisceneData = multiscenePositionData;
        for (int index = 0; index < this.m_multisceneData.positions.Count; ++index)
        {
          if (this.m_multisceneData.positions[index].scene == buildIndex)
          {
            this.SetPosition(this.m_multisceneData.positions[index].position, this.m_multisceneData.positions[index].rotation);
            break;
          }
        }
      }
      else
      {
        PositionSaver.PositionData positionData = SaveSystem.Deserialize<PositionSaver.PositionData>(s, this.m_data);
        if (positionData == null)
          return;
        this.m_data = positionData;
        if (positionData.scene != buildIndex && positionData.scene != -1)
          return;
        this.SetPosition(positionData.position, positionData.rotation);
      }
    }
  }

  protected virtual void SetPosition(Vector3 position, Quaternion rotation)
  {
    if ((UnityEngine.Object) this.m_navMeshAgent != (UnityEngine.Object) null)
      this.m_navMeshAgent.Warp(position);
    else
      this.transform.position = position;
    this.transform.rotation = rotation;
  }

  [Serializable]
  public class PositionData
  {
    public int scene = -1;
    public Vector3 position;
    public Quaternion rotation;
  }

  [Serializable]
  public class ScenePositionData
  {
    public int scene;
    public Vector3 position;
    public Quaternion rotation;

    public ScenePositionData(int _scene, Vector3 _position, Quaternion _rotation)
    {
      this.scene = _scene;
      this.position = _position;
      this.rotation = _rotation;
    }
  }

  [Serializable]
  public class MultiscenePositionData
  {
    public List<PositionSaver.ScenePositionData> positions = new List<PositionSaver.ScenePositionData>();
  }
}
