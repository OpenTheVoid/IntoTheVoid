// Decompiled with JetBrains decompiler
// Type: FringeFade
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using UnityEngine;

#nullable disable
public class FringeFade : MonoBehaviour
{
  private void Start()
  {
    bool flag = Screen.height > Screen.width;
    Rect safeArea = Screen.safeArea;
    Debug.Log((object) ("safeArea==================》" + safeArea.ToString()));
    if (Application.platform != RuntimePlatform.IPhonePlayer)
      return;
    float num = (float) Screen.width - safeArea.width;
    if ((double) num > 0.0)
    {
      Vector2 offsetMin = this.GetComponent<RectTransform>().offsetMin;
      if (flag)
        offsetMin.y = num * 0.5f;
      else
        offsetMin.x = num * 0.5f;
      this.GetComponent<RectTransform>().offsetMin = offsetMin;
      Vector2 offsetMax = this.GetComponent<RectTransform>().offsetMax;
      if (flag)
        offsetMax.y = (float) (-(double) num * 0.5);
      else
        offsetMax.x = (float) (-(double) num * 0.5);
      this.GetComponent<RectTransform>().offsetMax = offsetMax;
    }
    Debug.LogWarning((object) this.GetComponent<RectTransform>().offsetMax);
  }

  private void Update()
  {
  }
}
