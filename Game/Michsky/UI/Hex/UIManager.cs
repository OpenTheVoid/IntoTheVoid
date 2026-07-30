// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.UIManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TMPro;
using UnityEngine;

#nullable disable
namespace Michsky.UI.Hex;

[CreateAssetMenu(fileName = "New UI Manager", menuName = "Hex UI/UI Manager")]
public class UIManager : ScriptableObject
{
  public static string buildID = "TO24-0501";
  [SerializeField]
  private bool m_enableDynamicUpdate;
  public AudioClip hoverSound;
  public AudioClip clickSound;
  public AudioClip notificationSound;
  public Color color_EDB343 = (Color) new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
  public Color color_FD3F55 = (Color) new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
  public Color color_D8D8D8 = (Color) new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
  public Color color_929292 = (Color) new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
  public Color color_6E6E6E = (Color) new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
  public Color color_3F3F3F = (Color) new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
  public Color color_252525 = (Color) new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
  public Color color_000000 = (Color) new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);
  public TMP_FontAsset shsc_Regular;
  public TMP_FontAsset shsc_Bold;
  public TMP_FontAsset cktk_Bold;
  public TMP_FontAsset shsc_Regular_Dynamic;
  public TMP_FontAsset shsc_Bold_Dynamic;
  public TMP_FontAsset cktk_Bold_Dynamic;
  public bool enableLocalization;
  public LocalizationSettings localizationSettings;
  public static string localizationSaveKey = "GameLanguage_";
  public LocalizationLanguage currentLanguage;
  public static bool isLocalizationEnabled = false;
  public Sprite gameIcon;
  public Sprite gameLogo;
  public Sprite brandLogo;
  public bool enableSplashScreen = true;
  public bool showSplashScreenOnce = true;
  public UIManager.PressAnyKeyTextType pakType;
  public string pakText = "Press {Any Key} To Start";
  public string pakLocalizationText = "PAK_Part1 {PAK_Key} PAK_Part2";

  public bool enableDynamicUpdate
  {
    get => false;
    set
    {
    }
  }

  public enum PressAnyKeyTextType
  {
    Default,
    CKTK_Bold_Dynamic,
  }
}
