// Decompiled with JetBrains decompiler
// Type: TPS.RunTime.AutoNavigationManager
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using TPS.RunTime.Battle;
using TPS.RunTime.Map;
using TPSFramework;
using UnityEngine;

#nullable disable
namespace TPS.RunTime;

public class AutoNavigationManager : BattleSingletonBase<AutoNavigationManager>
{
  private NavigationLine navigationLine;
  private Vector3 targetPos;

  public void ShowNavigationPath(Vector3 pos)
  {
    this.targetPos = pos;
    if ((Object) this.navigationLine == (Object) null)
      EntityExtension.ShowCommonEntity("UI/Prefab/Guide/NavigationLine", new TPSFramework.CreateBeObjectSuccessCallback(this.ShowCommonEntityCB));
    else
      this.OnShowNavigationPath();
  }

  public void HideNavigationPath()
  {
    if (!(bool) (Object) this.navigationLine)
      return;
    this.navigationLine.ExitDrawLine();
  }

  private void ShowCommonEntityCB(CommonEntityObject entity)
  {
    this.navigationLine = entity.GetComponent<NavigationLine>();
    this.OnShowNavigationPath();
  }

  private void OnShowNavigationPath() => this.navigationLine.StartDrawLine(this.targetPos);
}
