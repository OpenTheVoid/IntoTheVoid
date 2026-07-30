// Decompiled with JetBrains decompiler
// Type: UnityEngine.UI.Extensions.UISoftAdditiveEffect
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

#nullable disable
namespace UnityEngine.UI.Extensions;

[AddComponentMenu("UI/Effects/Extensions/UISoftAdditiveEffect")]
[ExecuteInEditMode]
[RequireComponent(typeof (RectTransform))]
public class UISoftAdditiveEffect : MonoBehaviour
{
  private MaskableGraphic mGraphic;

  private void Start() => this.SetMaterial();

  public void SetMaterial()
  {
    this.mGraphic = this.GetComponent<MaskableGraphic>();
    if ((Object) this.mGraphic != (Object) null)
    {
      if (!((Object) this.mGraphic.material == (Object) null) && !(this.mGraphic.material.name == "Default UI Material"))
        return;
      this.mGraphic.material = new Material(ShaderLibrary.GetShaderInstance("UI Extensions/UISoftAdditive"));
    }
    else
      Debug.LogError((object) "Please attach component to a Graphical UI component");
  }

  public void OnValidate() => this.SetMaterial();
}
