// Decompiled with JetBrains decompiler
// Type: PixelCrushers.Saver
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace PixelCrushers;

public abstract class Saver : MonoBehaviour
{
  [Tooltip("Save data under this key. If blank, use GameObject name.")]
  [SerializeField]
  private string m_key;
  [Tooltip("Append the name of this saver type to the key.")]
  [SerializeField]
  private bool m_appendSaverTypeToKey;
  [Tooltip("Save when changing scenes to be able to restore saved state when returning to scene.")]
  [SerializeField]
  private bool m_saveAcrossSceneChanges;
  [Tooltip("When starting, restore this saver's state from current saved game data. Normally the save system restores state when loading games or changing scenes without this checkbox.")]
  [SerializeField]
  private bool m_restoreStateOnStart;
  protected string m_runtimeKey;

  public bool appendSaverTypeToKey
  {
    get => this.m_appendSaverTypeToKey;
    set => this.m_appendSaverTypeToKey = value;
  }

  public virtual string key
  {
    get
    {
      if (string.IsNullOrEmpty(this.m_runtimeKey))
      {
        this.m_runtimeKey = !string.IsNullOrEmpty(this.m_key) ? this.m_key : this.name;
        if (this.appendSaverTypeToKey)
        {
          string name = this.GetType().Name;
          if (name.EndsWith(nameof (Saver)))
            name.Remove(name.Length - nameof (Saver).Length);
          this.m_runtimeKey += name;
        }
      }
      return this.m_runtimeKey;
    }
    set
    {
      this.m_key = value;
      this.m_runtimeKey = value;
    }
  }

  public string _internalKeyValue
  {
    get => this.m_key;
    set => this.m_key = value;
  }

  public virtual bool saveAcrossSceneChanges
  {
    get => this.m_saveAcrossSceneChanges;
    set => this.m_saveAcrossSceneChanges = value;
  }

  public virtual bool restoreStateOnStart
  {
    get => this.m_restoreStateOnStart;
    set => this.m_restoreStateOnStart = value;
  }

  public virtual void Awake()
  {
  }

  public virtual void Start()
  {
    if (!this.restoreStateOnStart)
      return;
    this.ApplyData(SaveSystem.currentSavedGameData.GetData(this.key));
  }

  public virtual void Reset()
  {
  }

  public virtual void OnEnable() => SaveSystem.RegisterSaver(this);

  public virtual void OnDisable() => SaveSystem.UnregisterSaver(this);

  public virtual void OnDestroy()
  {
  }

  public abstract string RecordData();

  public abstract void ApplyData(string s);

  public virtual void ApplyDataImmediate()
  {
  }

  public virtual void OnBeforeSceneChange()
  {
  }

  public virtual void OnRestartGame()
  {
  }
}
