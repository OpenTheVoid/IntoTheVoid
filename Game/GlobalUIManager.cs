// Decompiled with JetBrains decompiler
// Type: GlobalUIManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System;
using System.Collections.Generic;
using TPS.RunTime;
using TPS.UI;
using TPSData;
using UnityEngine;

#nullable disable
public class GlobalUIManager : MonoSingleton<GlobalUIManager>
{
  private Dictionary<int, GameObject> UIMmp;
  private Canvas globalUICanvas;

  protected override void OnAwake()
  {
    base.OnAwake();
    UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this);
    this.globalUICanvas = this.gameObject.SafeAddComponent<Canvas>();
  }

  public void GetUI(int resID, Action OnLoadCB)
  {
    if ((bool) (UnityEngine.Object) this.UIMmp[resID])
    {
      OnLoadCB();
    }
    else
    {
      int num = (int) Singleton<UIResManager>.instance.LoadAssets(AssetPathUtility.GetResFullPath(resID), (Action<uint, GameObject>) ((serID, obj) =>
      {
        this.InitWindow(obj);
        OnLoadCB();
      }), (GameObject) null, false);
    }
  }

  private void InitWindow(GameObject obj)
  {
  }
}
