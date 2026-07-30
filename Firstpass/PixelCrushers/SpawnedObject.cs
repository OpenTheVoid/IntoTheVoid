// Decompiled with JetBrains decompiler
// Type: PixelCrushers.SpawnedObject
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class SpawnedObject : Saver
{
  [Tooltip("Event to watch for to record that object was despawned.")]
  [SerializeField]
  private SpawnedObject.Mode m_mode = SpawnedObject.Mode.OnDestroy;
  private bool m_ignoreOnDestroy;

  public SpawnedObject.Mode mode
  {
    get => this.m_mode;
    set => this.m_mode = value;
  }

  public override void Start()
  {
    base.Start();
    SpawnedObjectManager.AddSpawnedObjectData(this);
  }

  public override void OnBeforeSceneChange()
  {
    base.OnBeforeSceneChange();
    this.m_ignoreOnDestroy = true;
  }

  public override void OnDisable()
  {
    base.OnDisable();
    if (this.m_mode != SpawnedObject.Mode.OnDisable)
      return;
    this.RecordDestruction();
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    if (this.m_mode != SpawnedObject.Mode.OnDestroy)
      return;
    this.RecordDestruction();
  }

  protected virtual void RecordDestruction()
  {
    if (!this.m_ignoreOnDestroy)
      SpawnedObjectManager.RemoveSpawnedObjectData(this);
    this.m_ignoreOnDestroy = false;
  }

  public override string RecordData() => string.Empty;

  public override void ApplyData(string data)
  {
  }

  public enum Mode
  {
    OnDisable,
    OnDestroy,
  }
}
