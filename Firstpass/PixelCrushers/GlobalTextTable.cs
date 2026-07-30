// Decompiled with JetBrains decompiler
// Type: PixelCrushers.GlobalTextTable
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class GlobalTextTable : MonoBehaviour
{
  [Tooltip("The global TextTable.")]
  [SerializeField]
  private TextTable m_textTable;
  protected static GlobalTextTable s_instance;

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
  private static void InitStaticVariables() => GlobalTextTable.s_instance = (GlobalTextTable) null;

  protected virtual void Awake()
  {
    if (!((Object) GlobalTextTable.s_instance == (Object) null))
      return;
    GlobalTextTable.s_instance = this;
  }

  protected virtual void OnDestroy()
  {
    if (!((Object) GlobalTextTable.s_instance == (Object) this))
      return;
    GlobalTextTable.s_instance = (GlobalTextTable) null;
  }

  public static GlobalTextTable instance => GlobalTextTable.s_instance;

  public static TextTable textTable
  {
    get
    {
      return !((Object) GlobalTextTable.instance != (Object) null) ? (TextTable) null : GlobalTextTable.instance.m_textTable;
    }
    set
    {
      if (!((Object) GlobalTextTable.instance != (Object) null))
        return;
      GlobalTextTable.instance.m_textTable = value;
      if (!((Object) UILocalizationManager.instance != (Object) null))
        return;
      UILocalizationManager.instance.UpdateUIs(GlobalTextTable.currentLanguage);
    }
  }

  public static string currentLanguage
  {
    get => UILocalizationManager.instance.currentLanguage;
    set => UILocalizationManager.instance.currentLanguage = value;
  }

  public static string Lookup(StringField fieldName)
  {
    return fieldName == null ? string.Empty : GlobalTextTable.Lookup(fieldName.value);
  }

  public static string Lookup(string fieldName)
  {
    if (string.IsNullOrEmpty(fieldName))
      return string.Empty;
    return (Object) GlobalTextTable.textTable == (Object) null ? fieldName : GlobalTextTable.textTable.GetFieldTextForLanguage(fieldName, GlobalTextTable.currentLanguage);
  }
}
