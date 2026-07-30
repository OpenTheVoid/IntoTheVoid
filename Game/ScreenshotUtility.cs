// Decompiled with JetBrains decompiler
// Type: ScreenshotUtility
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.Collections;
using System.IO;
using UnityEngine;
using UnityEngine.UI;

#nullable disable
public class ScreenshotUtility : MonoBehaviour
{
  public static string screenshotPath;
  private static Image imageUI;

  public static void CaptureAndDisplayScreenshot(Image image)
  {
    ScreenshotUtility.screenshotPath = Path.Combine(Application.persistentDataPath, "Screenshot.png");
    ScreenCapture.CaptureScreenshot("Screenshot.png");
    ScreenshotUtility.imageUI = image;
    if (!((Object) ScreenshotUtility.imageUI != (Object) null))
      return;
    ScreenshotUtility.imageUI.gameObject.GetComponent<MonoBehaviour>().StartCoroutine(ScreenshotUtility.LoadTexture(ScreenshotUtility.screenshotPath));
  }

  private static IEnumerator LoadTexture(string path)
  {
    while (!File.Exists(path))
      yield return (object) null;
    byte[] data = File.ReadAllBytes(path);
    Texture2D texture2D = new Texture2D(2, 2);
    ImageConversion.LoadImage(texture2D, data);
    Sprite sprite = Sprite.Create(texture2D, new Rect(0.0f, 0.0f, (float) texture2D.width, (float) texture2D.height), new Vector2(0.5f, 0.5f));
    if ((Object) ScreenshotUtility.imageUI != (Object) null)
      ScreenshotUtility.imageUI.sprite = sprite;
  }
}
