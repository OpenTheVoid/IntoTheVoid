// Decompiled with JetBrains decompiler
// Type: PixelCrushers.PlayerPrefsSavedGameDataStorer
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class PlayerPrefsSavedGameDataStorer : SavedGameDataStorer
{
  [Tooltip("Save games under this PlayerPrefs key")]
  [SerializeField]
  private string m_playerPrefsKeyBase = "Save";
  [Tooltip("Encrypt saved game data.")]
  public bool encrypt;
  [Tooltip("If encrypting, use this password.")]
  public string encryptionPassword = "My Password";
  [Tooltip("Log debug info.")]
  [SerializeField]
  private bool m_debug;

  public string playerPrefsKeyBase
  {
    get => this.m_playerPrefsKeyBase;
    set => this.m_playerPrefsKeyBase = value;
  }

  public bool debug => this.m_debug && Debug.isDebugBuild;

  public string GetPlayerPrefsKey(int slotNumber)
  {
    return this.m_playerPrefsKeyBase + slotNumber.ToString();
  }

  public override bool HasDataInSlot(int slotNumber)
  {
    return PlayerPrefs.HasKey(this.GetPlayerPrefsKey(slotNumber));
  }

  public override void StoreSavedGameData(int slotNumber, SavedGameData savedGameData)
  {
    string plainText = SaveSystem.Serialize((object) savedGameData);
    if (this.debug)
      Debug.Log((object) $"Save System: Storing in PlayerPrefs key {this.GetPlayerPrefsKey(slotNumber)}: {plainText}");
    PlayerPrefs.SetString(this.GetPlayerPrefsKey(slotNumber), this.encrypt ? EncryptionUtility.Encrypt(plainText, this.encryptionPassword) : plainText);
    PlayerPrefs.Save();
  }

  public override SavedGameData RetrieveSavedGameData(int slotNumber)
  {
    if (this.debug && this.HasDataInSlot(slotNumber))
      Debug.Log((object) $"Save System: Retrieved from PlayerPrefs key {this.GetPlayerPrefsKey(slotNumber)}: {PlayerPrefs.GetString(this.GetPlayerPrefsKey(slotNumber))}");
    string str = PlayerPrefs.GetString(this.GetPlayerPrefsKey(slotNumber));
    if (this.encrypt)
    {
      string plainText;
      str = EncryptionUtility.TryDecrypt(str, this.encryptionPassword, out plainText) ? plainText : string.Empty;
    }
    return !this.HasDataInSlot(slotNumber) ? new SavedGameData() : SaveSystem.Deserialize<SavedGameData>(str);
  }

  public override void DeleteSavedGameData(int slotNumber)
  {
    PlayerPrefs.DeleteKey(this.GetPlayerPrefsKey(slotNumber));
    PlayerPrefs.Save();
  }
}
