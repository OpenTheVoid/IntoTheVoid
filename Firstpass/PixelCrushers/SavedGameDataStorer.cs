// Decompiled with JetBrains decompiler
// Type: PixelCrushers.SavedGameDataStorer
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System.Collections;
using UnityEngine;

#nullable disable
namespace PixelCrushers;

public abstract class SavedGameDataStorer : MonoBehaviour
{
  public virtual float progress { get; protected set; }

  public abstract bool HasDataInSlot(int slotNumber);

  public abstract void StoreSavedGameData(int slotNumber, SavedGameData savedGameData);

  public abstract SavedGameData RetrieveSavedGameData(int slotNumber);

  public abstract void DeleteSavedGameData(int slotNumber);

  public virtual IEnumerator StoreSavedGameDataAsync(int slotNumber, SavedGameData savedGameData)
  {
    this.StoreSavedGameData(slotNumber, savedGameData);
    this.progress = 1f;
    yield break;
  }
}
