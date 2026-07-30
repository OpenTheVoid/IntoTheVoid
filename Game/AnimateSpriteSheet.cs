// Decompiled with JetBrains decompiler
// Type: AnimateSpriteSheet
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using UnityEngine;

#nullable disable
internal class AnimateSpriteSheet : MonoBehaviour
{
  public int Columns = 5;
  public int Rows = 5;
  public float FramesPerSecond = 10f;
  public bool RunOnce = true;
  private Material materialCopy;

  public float RunTimeInSeconds => 1f / this.FramesPerSecond * (float) (this.Columns * this.Rows);

  private void Start()
  {
    this.materialCopy = new Material(this.GetComponent<Renderer>().sharedMaterial);
    this.GetComponent<Renderer>().sharedMaterial = this.materialCopy;
    Vector2 vector2 = new Vector2(1f / (float) this.Columns, 1f / (float) this.Rows);
    this.GetComponent<Renderer>().sharedMaterial.SetTextureScale("_MainTex", vector2);
  }

  private void OnEnable() => this.StartCoroutine(this.UpdateTiling());

  private IEnumerator UpdateTiling()
  {
    AnimateSpriteSheet animateSpriteSheet = this;
    float y = 0.0f;
    Vector2 offset = Vector2.zero;
    do
    {
      for (int i = animateSpriteSheet.Rows - 1; i >= 0; --i)
      {
        y = (float) i / (float) animateSpriteSheet.Rows;
        for (int j = 0; j <= animateSpriteSheet.Columns - 1; ++j)
        {
          offset.Set((float) j / (float) animateSpriteSheet.Columns, y);
          animateSpriteSheet.GetComponent<Renderer>().sharedMaterial.SetTextureOffset("_MainTex", offset);
          yield return (object) new WaitForSeconds(1f / animateSpriteSheet.FramesPerSecond);
        }
      }
    }
    while (!animateSpriteSheet.RunOnce);
  }
}
