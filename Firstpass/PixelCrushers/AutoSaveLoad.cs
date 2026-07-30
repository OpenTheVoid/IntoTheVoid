// Decompiled with JetBrains decompiler
// Type: PixelCrushers.AutoSaveLoad
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using UnityEngine;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class AutoSaveLoad : MonoBehaviour
{
  [Tooltip("Save to this slot.")]
  public int saveSlotNumber = 1;
  [Tooltip("Don't auto-save in these scene indices.")]
  public int[] dontSaveInScenes = new int[0];
  [Tooltip("Load the saved game when this component starts.")]
  public bool loadOnStart = true;
  [Tooltip("Save when the player quits the app.")]
  public bool saveOnQuit = true;
  [Tooltip("Save when the player pauses or minimizes the app; tick this for mobile builds.")]
  public bool saveOnPause = true;
  [Tooltip("Save when the app loses focus.")]
  public bool saveOnLoseFocus;

  private void Start()
  {
    if (!this.loadOnStart || !SaveSystem.HasSavedGameInSlot(this.saveSlotNumber))
      return;
    SaveSystem.LoadFromSlot(this.saveSlotNumber);
  }

  private void OnEnable()
  {
    Application.wantsToQuit -= new Func<bool>(this.OnWantsToQuit);
    Application.wantsToQuit += new Func<bool>(this.OnWantsToQuit);
  }

  private void OnDisable() => Application.wantsToQuit -= new Func<bool>(this.OnWantsToQuit);

  private bool OnWantsToQuit()
  {
    this.CheckSaveOnQuit();
    return true;
  }

  private void CheckSaveOnQuit()
  {
    if (!this.enabled || !this.saveOnQuit || !this.CanSaveInThisScene())
      return;
    SaveSystem.SaveToSlot(this.saveSlotNumber);
  }

  private void OnApplicationPause(bool paused)
  {
    if (!(this.enabled & paused) || !this.saveOnPause || !this.CanSaveInThisScene())
      return;
    SaveSystem.SaveToSlot(this.saveSlotNumber);
  }

  private void OnApplicationFocus(bool focusStatus)
  {
    if (!this.enabled || !this.saveOnLoseFocus || focusStatus || !this.CanSaveInThisScene())
      return;
    SaveSystem.SaveToSlot(this.saveSlotNumber);
  }

  private bool CanSaveInThisScene()
  {
    int currentSceneIndex = SaveSystem.GetCurrentSceneIndex();
    for (int index = 0; index < this.dontSaveInScenes.Length; ++index)
    {
      if (currentSceneIndex == this.dontSaveInScenes[index])
        return false;
    }
    return true;
  }

  public void Restart(string startingSceneName)
  {
    SaveSystem.DeleteSavedGameInSlot(this.saveSlotNumber);
    SaveSystem.RestartGame(startingSceneName);
  }
}
