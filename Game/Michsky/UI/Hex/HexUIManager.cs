// Decompiled with JetBrains decompiler
// Type: Michsky.UI.Hex.HexUIManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
namespace Michsky.UI.Hex;

public class HexUIManager : MonoSingleton<HexUIManager>
{
  [SerializeField]
  public UIManager _customUIManager;

  public UIManager customUIManager
  {
    get
    {
      if ((Object) this._customUIManager == (Object) null)
      {
        if (Application.isPlaying)
          this._customUIManager = ResourceManager.LoadAssetSync<UIManager>("Assets/ABResources/UI/Font/Data/Hex UI Manager.asset");
        if ((Object) this._customUIManager == (Object) null)
          LogManager.LogError("[HexUIManager]=> Custom UI Manager is not assigned!");
      }
      return this._customUIManager;
    }
  }
}
