// Decompiled with JetBrains decompiler
// Type: BF_FPSDisplay
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using UnityEngine;

#nullable disable
public class BF_FPSDisplay : MonoBehaviour
{
  private float deltaTime;
  private GUIStyle style;
  private bool ShowFps;

  private void Start()
  {
    this.ShowFps = true;
    this.style = new GUIStyle();
    this.style.alignment = TextAnchor.UpperLeft;
    this.style.normal.textColor = new Color(1f, 0.0f, 0.0f, 1f);
  }

  private void Update()
  {
    if (Input.GetKeyDown(KeyCode.Alpha2))
      this.ShowFps = !this.ShowFps;
    if (!this.ShowFps)
      return;
    this.deltaTime += (float) (((double) Time.unscaledDeltaTime - (double) this.deltaTime) * 0.10000000149011612);
  }

  private void OnGUI()
  {
    if (!this.ShowFps)
      return;
    int width = Screen.width;
    int height = Screen.height;
    this.style.fontSize = height * 4 / 100;
    GUI.Label(new Rect(0.0f, 0.0f, (float) width, (float) (height * 2 / 100)), $"{this.deltaTime * 1000f:0.0} ms ({1f / this.deltaTime:0.} fps)", this.style);
  }
}
