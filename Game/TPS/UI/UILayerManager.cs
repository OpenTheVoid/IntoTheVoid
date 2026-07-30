// Decompiled with JetBrains decompiler
// Type: TPS.UI.UILayerManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using Opsive.Shared.Game;
using Opsive.UltimateCharacterController.Game;
using TPS.RunTime;
using UnityEngine;

#nullable disable
namespace TPS.UI;

public class UILayerManager : Singleton<UILayerManager>
{
  private Transform fixedLayerParent;
  private Transform normalLayerParent;
  private Transform topbarLayerParent;
  private Transform upperParent;
  private Transform popUpLayerParent;
  private Transform d3LayerParent;
  private Transform d3UpperLayerParent;
  private RectTransform defaultUI;

  public void Initial(Transform uiRoot)
  {
    this.defaultUI = uiRoot.transform.Find("DefaultUI").GetComponent<RectTransform>();
    this.fixedLayerParent = uiRoot.transform.Find("DefaultUI/AdapterRoot/Fixed");
    this.normalLayerParent = uiRoot.transform.Find("DefaultUI/AdapterRoot/Normal");
    this.topbarLayerParent = uiRoot.transform.Find("DefaultUI/AdapterRoot/TopBar");
    this.upperParent = uiRoot.transform.Find("DefaultUI/AdapterRoot/Upper");
    this.popUpLayerParent = uiRoot.transform.Find("DefaultUI/AdapterRoot/PopUp");
    this.d3LayerParent = uiRoot.transform.Find("3DUI/AdapterRoot/Normal");
    this.d3UpperLayerParent = uiRoot.transform.Find("3DUI/AdapterRoot/Upper");
  }

  private Transform GetWinParent(WindowLayerType layerType, bool is2DWin)
  {
    switch (layerType)
    {
      case WindowLayerType.Fixed:
        return this.fixedLayerParent;
      case WindowLayerType.Normal:
        return !is2DWin ? this.d3LayerParent : this.normalLayerParent;
      case WindowLayerType.Top:
        return this.topbarLayerParent;
      case WindowLayerType.Upper:
        return !is2DWin ? this.d3UpperLayerParent : this.upperParent;
      case WindowLayerType.Pop:
        return this.popUpLayerParent;
      default:
        return this.upperParent;
    }
  }

  public Transform GetWindowRoot(int windowID)
  {
    bool is2DWin = GameEntry.Lua.Is2DWindow(windowID);
    return this.GetWinParent((WindowLayerType) GameEntry.Lua.GetWindowLayer(windowID), is2DWin);
  }

  public void SetWindowRoot(Transform windowObj, int windowID)
  {
    bool is2DWin = GameEntry.Lua.Is2DWindow(windowID);
    Transform winParent = this.GetWinParent((WindowLayerType) GameEntry.Lua.GetWindowLayer(windowID), is2DWin);
    if (!winParent.Equals((object) windowObj.transform.parent))
      windowObj.SetParent(winParent);
    RectTransform cachedComponent = GameObjectExtensions.GetCachedComponent<RectTransform>(windowObj.gameObject);
    cachedComponent.transform.localScale = Vector3.one;
    cachedComponent.SetSizeDelta(0.0f, 0.0f);
    cachedComponent.SetPivot(0.5f, 0.5f);
    cachedComponent.SetRTAnchors(0.0f, 0.0f, 1f, 1f);
    cachedComponent.SetLocalPosition(0.0f, 0.0f, 0.0f);
    cachedComponent.SetAncPosition(0.0f, 0.0f, 0.0f);
    cachedComponent.SetAsLastSibling();
    int num = is2DWin ? LayerManager.UI : LayerManager.D3UI;
    windowObj.gameObject.layer = num;
  }

  public Vector2 GetRootUISize() => this.defaultUI.sizeDelta;

  public void LogAllWindowNames()
  {
    Canvas[] componentsInChildren = this.defaultUI.parent.GetComponentsInChildren<Canvas>();
    if (componentsInChildren == null)
      return;
    foreach (Canvas canvas in componentsInChildren)
      ;
  }
}
