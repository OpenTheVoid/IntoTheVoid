// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.Menu
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

public abstract class Menu : MonoBehaviour
{
  [Tooltip("Destroy the Game Object when menu is closed (reduces memory usage)")]
  public bool DestroyWhenClosed = true;
  [Tooltip("Disable menus that are under this one in the stack")]
  public bool DisableMenusUnderneath = true;

  public abstract void OnBackPressed();
}
