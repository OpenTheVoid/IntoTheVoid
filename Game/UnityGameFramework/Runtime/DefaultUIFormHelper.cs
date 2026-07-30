// Decompiled with JetBrains decompiler
// Type: UnityGameFramework.Runtime.DefaultUIFormHelper
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using GameFramework.UI;
using UnityEngine;

#nullable disable
namespace UnityGameFramework.Runtime;

public class DefaultUIFormHelper : UIFormHelperBase
{
  private ResourceComponent m_ResourceComponent;

  public override object InstantiateUIForm(object uiFormAsset)
  {
    return (object) Object.Instantiate((Object) uiFormAsset);
  }

  public override IUIForm CreateUIForm(object uiFormInstance, IUIGroup uiGroup, object userData)
  {
    GameObject gameObject = uiFormInstance as GameObject;
    if ((Object) gameObject == (Object) null)
    {
      Log.Error("UI form instance is invalid.");
      return (IUIForm) null;
    }
    Transform transform = gameObject.transform;
    transform.SetParent(((Component) uiGroup.Helper).transform);
    transform.localScale = Vector3.one;
    return (IUIForm) gameObject.SafeAddComponent<UIForm>();
  }

  public override void ReleaseUIForm(object uiFormAsset, object uiFormInstance)
  {
    this.m_ResourceComponent.UnloadAsset(uiFormAsset);
    Object.Destroy((Object) uiFormInstance);
  }

  private void Start()
  {
    this.m_ResourceComponent = GameEntry.GetComponent<ResourceComponent>();
    if (!((Object) this.m_ResourceComponent == (Object) null))
      return;
    Log.Fatal("Resource component is invalid.");
  }
}
