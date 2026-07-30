// Decompiled with JetBrains decompiler
// Type: PixelCrushers.ScenePortal
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class ScenePortal : MonoBehaviour
{
  [Tooltip("Only objects with this tag can use the portal.")]
  [SerializeField]
  private string m_requiredTag = "Player";
  [Tooltip("Go to this scene.")]
  [SerializeField]
  private string m_destinationSceneName;
  [Tooltip("If not blank, move the player to the GameObject with this name.")]
  [SerializeField]
  private string m_spawnpointNameInDestinationScene;
  private bool m_isLoadingScene;

  public string requiredTag
  {
    get => this.m_requiredTag;
    set => this.m_requiredTag = value;
  }

  public string destinationSceneName
  {
    get => this.m_destinationSceneName;
    set => this.m_destinationSceneName = value;
  }

  public string spawnpointNameInDestinationScene
  {
    get => this.m_spawnpointNameInDestinationScene;
    set => this.m_spawnpointNameInDestinationScene = value;
  }

  public bool isLoadingScene
  {
    get => this.m_isLoadingScene;
    set => this.m_isLoadingScene = value;
  }

  public virtual void UsePortal()
  {
    if (this.isLoadingScene)
      return;
    this.isLoadingScene = true;
    this.LoadScene();
  }

  protected void LoadScene()
  {
    SaveSystem.LoadScene(string.IsNullOrEmpty(this.spawnpointNameInDestinationScene) ? this.destinationSceneName : $"{this.destinationSceneName}@{this.spawnpointNameInDestinationScene}");
  }

  private void OnTriggerEnter(Collider other)
  {
    if (!other.CompareTag(this.requiredTag))
      return;
    this.UsePortal();
  }
}
