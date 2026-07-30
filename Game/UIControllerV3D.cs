// Decompiled with JetBrains decompiler
// Type: UIControllerV3D
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class UIControllerV3D : MonoBehaviour
{
  public Light directionalLight;
  public ReflectionProbe reflectionProbe;
  public Material daySkyboxMaterial;
  public Material nightSkyboxMaterial;
  public Transform prefabHolder;
  public Text text;
  public Image handle;
  public Gradient handleGradient;
  public ProgressControlV3D pc;
  private Transform[] prefabs;
  private List<Transform> lt;
  private int activeNumber;

  private void Start()
  {
    this.lt = new List<Transform>();
    this.prefabs = this.prefabHolder.GetComponentsInChildren<Transform>(true);
    foreach (Transform prefab in this.prefabs)
    {
      if ((Object) prefab.parent == (Object) this.prefabHolder)
        this.lt.Add(prefab);
    }
    this.prefabs = this.lt.ToArray();
    this.EnableActive();
  }

  public void ChangeColor(float sliderValue)
  {
    this.pc.ChangeColor(this.handleGradient.Evaluate(sliderValue));
    this.handle.color = this.handleGradient.Evaluate(sliderValue);
  }

  public void EnableActive()
  {
    for (int index = 0; index < this.prefabs.Length; ++index)
    {
      if (index == this.activeNumber)
      {
        this.prefabs[index].gameObject.SetActive(true);
        this.pc = this.prefabs[index].gameObject.GetComponentInChildren<ProgressControlV3D>();
        this.text.text = this.prefabs[index].name;
      }
      else
        this.prefabs[index].gameObject.SetActive(false);
    }
  }

  public void ChangeEffect(bool bo)
  {
    if (bo)
    {
      ++this.activeNumber;
      if (this.activeNumber == this.prefabs.Length)
        this.activeNumber = 0;
    }
    else
    {
      --this.activeNumber;
      if (this.activeNumber == -1)
        this.activeNumber = this.prefabs.Length - 1;
    }
    this.EnableActive();
  }

  public void SetDay()
  {
    this.directionalLight.enabled = true;
    RenderSettings.skybox = this.daySkyboxMaterial;
    this.reflectionProbe.RenderProbe();
  }

  public void SetNight()
  {
    this.directionalLight.enabled = false;
    RenderSettings.skybox = this.nightSkyboxMaterial;
    this.reflectionProbe.RenderProbe();
  }

  private void Update()
  {
    if (Input.GetKeyDown(KeyCode.Q))
      this.SetDay();
    if (Input.GetKeyDown(KeyCode.E))
      this.SetNight();
    if (Input.GetKeyDown(KeyCode.D))
      this.ChangeEffect(true);
    if (!Input.GetKeyDown(KeyCode.A))
      return;
    this.ChangeEffect(false);
  }
}
