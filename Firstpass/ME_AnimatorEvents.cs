// Decompiled with JetBrains decompiler
// Type: ME_AnimatorEvents
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
public class ME_AnimatorEvents : MonoBehaviour
{
  public GameObject EffectPrefab;
  public GameObject SwordPrefab;
  public Transform SwordPosition;
  public Transform StartSwordPosition;
  private GameObject EffectInstance;
  private GameObject SwordInstance;

  private void Start()
  {
    if ((Object) this.SwordInstance != (Object) null)
      Object.Destroy((Object) this.SwordInstance);
    this.SwordInstance = Object.Instantiate<GameObject>(this.SwordPrefab, this.StartSwordPosition.position, this.StartSwordPosition.rotation);
    this.SwordInstance.transform.parent = this.StartSwordPosition.transform;
  }

  public void ActivateEffect()
  {
    if ((Object) this.EffectPrefab == (Object) null || (Object) this.SwordInstance == (Object) null)
      return;
    if ((Object) this.EffectInstance != (Object) null)
      Object.Destroy((Object) this.EffectInstance);
    this.EffectInstance = Object.Instantiate<GameObject>(this.EffectPrefab);
    this.EffectInstance.transform.parent = this.SwordInstance.transform;
    this.EffectInstance.transform.localPosition = Vector3.zero;
    this.EffectInstance.transform.localRotation = new Quaternion();
    this.EffectInstance.GetComponent<PSMeshRendererUpdater>().UpdateMeshEffect(this.SwordInstance);
  }

  public void ActivateSword()
  {
    this.SwordInstance.transform.parent = this.SwordPosition.transform;
    this.SwordInstance.transform.position = this.SwordPosition.position;
    this.SwordInstance.transform.rotation = this.SwordPosition.rotation;
  }

  public void UpdateColor(float HUE)
  {
    if ((Object) this.EffectInstance == (Object) null)
      return;
    ME_EffectSettingColor effectSettingColor = this.EffectInstance.GetComponent<ME_EffectSettingColor>();
    if ((Object) effectSettingColor == (Object) null)
      effectSettingColor = this.EffectInstance.AddComponent<ME_EffectSettingColor>();
    ME_ColorHelper.HSBColor hsv = ME_ColorHelper.ColorToHSV(effectSettingColor.Color) with
    {
      H = HUE
    };
    effectSettingColor.Color = ME_ColorHelper.HSVToColor(hsv);
  }
}
