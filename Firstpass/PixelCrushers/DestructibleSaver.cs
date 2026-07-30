// Decompiled with JetBrains decompiler
// Type: PixelCrushers.DestructibleSaver
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class DestructibleSaver : Saver
{
  [Tooltip("Event to watch for.")]
  [SerializeField]
  private DestructibleSaver.Mode m_mode = DestructibleSaver.Mode.OnDestroy;
  [Tooltip("How to re-destroy object.")]
  [SerializeField]
  private DestructibleSaver.DestroyMode m_destroyMode;
  [Tooltip("Instantiate this if already destroyed when loading game or scene.")]
  [SerializeField]
  private GameObject m_destroyedVersionPrefab;
  private DestructibleSaver.DestructibleData m_data = new DestructibleSaver.DestructibleData();
  private bool m_ignoreOnDestroy;

  public DestructibleSaver.Mode mode
  {
    get => this.m_mode;
    set => this.m_mode = value;
  }

  public DestructibleSaver.DestroyMode destroyMode
  {
    get => this.m_destroyMode;
    set => this.m_destroyMode = value;
  }

  public GameObject destroyedVersionPrefab
  {
    get => this.m_destroyedVersionPrefab;
    set => this.m_destroyedVersionPrefab = value;
  }

  public override void OnBeforeSceneChange()
  {
    base.OnBeforeSceneChange();
    this.m_ignoreOnDestroy = true;
  }

  public override void OnDisable()
  {
    base.OnDisable();
    if (this.m_mode != DestructibleSaver.Mode.OnDisable)
      return;
    this.RecordDestruction();
  }

  public override void OnDestroy()
  {
    base.OnDestroy();
    if (this.m_mode != DestructibleSaver.Mode.OnDestroy)
      return;
    this.RecordDestruction();
  }

  protected virtual void RecordDestruction()
  {
    if (!this.m_ignoreOnDestroy && (UnityEngine.Object) SaveSystem.instance != (UnityEngine.Object) null)
    {
      this.m_data.destroyed = true;
      this.m_data.position = this.transform.position;
      SaveSystem.UpdateSaveData((Saver) this, SaveSystem.Serialize((object) this.m_data));
    }
    this.m_ignoreOnDestroy = false;
  }

  public override string RecordData() => SaveSystem.Serialize((object) this.m_data);

  public override void ApplyData(string s)
  {
    DestructibleSaver.DestructibleData destructibleData = SaveSystem.Deserialize<DestructibleSaver.DestructibleData>(s, this.m_data);
    if (destructibleData == null)
      return;
    this.m_data = destructibleData;
    if (!destructibleData.destroyed)
      return;
    if ((UnityEngine.Object) this.destroyedVersionPrefab != (UnityEngine.Object) null)
      UnityEngine.Object.Instantiate<GameObject>(this.destroyedVersionPrefab, destructibleData.position, this.transform.rotation);
    switch (this.destroyMode)
    {
      case DestructibleSaver.DestroyMode.Destroy:
        UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
        break;
      case DestructibleSaver.DestroyMode.Deactivate:
        this.gameObject.SetActive(false);
        break;
    }
  }

  [Serializable]
  public class DestructibleData
  {
    public bool destroyed;
    public Vector3 position;
  }

  public enum Mode
  {
    OnDisable,
    OnDestroy,
  }

  public enum DestroyMode
  {
    Destroy,
    Deactivate,
  }
}
