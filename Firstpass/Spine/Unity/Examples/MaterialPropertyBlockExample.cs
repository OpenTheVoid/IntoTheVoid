// Decompiled with JetBrains decompiler
// Type: Spine.Unity.Examples.MaterialPropertyBlockExample
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
namespace Spine.Unity.Examples;

public class MaterialPropertyBlockExample : MonoBehaviour
{
  public float timeInterval = 1f;
  public Gradient randomColors = new Gradient();
  public string colorPropertyName = "_FillColor";
  private MaterialPropertyBlock mpb;
  private float timeToNextColor;

  private void Start() => this.mpb = new MaterialPropertyBlock();

  private void Update()
  {
    if ((double) this.timeToNextColor <= 0.0)
    {
      this.timeToNextColor = this.timeInterval;
      this.mpb.SetColor(this.colorPropertyName, this.randomColors.Evaluate(Random.value));
      this.GetComponent<MeshRenderer>().SetPropertyBlock(this.mpb);
    }
    this.timeToNextColor -= Time.deltaTime;
  }
}
