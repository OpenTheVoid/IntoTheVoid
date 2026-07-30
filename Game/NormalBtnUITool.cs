// Decompiled with JetBrains decompiler
// Type: NormalBtnUITool
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

#nullable disable
[RequireComponent(typeof (Button))]
public class NormalBtnUITool : BtnUITool
{
  public Button btn;

  protected override void Start()
  {
    this.btn = this.GetComponent<Button>();
    if (!(bool) (Object) this.btn)
      LogManager.LogError($"gameobject={this.gameObject.name} 不存在Button组件");
    else
      this.btn.onClick.AddListener(new UnityAction(this.ClickBtn));
  }

  private void ClickBtn() => this.Play(BtnUIState.TriggerBtnClick);

  protected override void OnDestroy()
  {
    this.btn.onClick.RemoveListener(new UnityAction(this.ClickBtn));
  }
}
