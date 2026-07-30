// Decompiled with JetBrains decompiler
// Type: SaveLoadGrid
// Assembly: Assembly-CSharp, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: BF1AB7EC-C9BA-4F5B-859B-95D1F3A4B3BA
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp.dll

using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

#nullable disable
public static class SaveLoadGrid
{
  public static void SaveCurrentGrid(GridSquare gridSquare)
  {
    string id = gridSquare.Id;
    BinaryFormatter binaryFormatter = new BinaryFormatter();
    string path = $"{Application.persistentDataPath}/{gridSquare.gameObject.scene.name}";
    if (!Directory.Exists(path))
      Directory.CreateDirectory(path);
    FileStream serializationStream = new FileStream($"{Application.persistentDataPath}/{gridSquare.gameObject.scene.name}/{gridSquare.name.Replace(" ", string.Empty)}-{id}.data", FileMode.Create);
    GridData graph = new GridData(gridSquare);
    binaryFormatter.Serialize((Stream) serializationStream, (object) graph);
    serializationStream.Close();
    Debug.Log((object) "Save succesful");
  }

  public static GridData LoadCurrentGrid(GridSquare gridSquare)
  {
    string id = gridSquare.Id;
    string path1 = $"{Application.persistentDataPath}/{gridSquare.gameObject.scene.name}/{gridSquare.name.Replace(" ", string.Empty)}-{id}.data";
    string path2 = $"{Application.dataPath}/GolemiteGames/GridBuilder2/PreConfig/{gridSquare.gameObject.scene.name}/{gridSquare.name.Replace(" ", string.Empty)}-{id}.preconfig";
    if (File.Exists(path1))
    {
      BinaryFormatter binaryFormatter = new BinaryFormatter();
      FileStream fileStream = new FileStream(path1, FileMode.Open);
      FileStream serializationStream = fileStream;
      GridData gridData = binaryFormatter.Deserialize((Stream) serializationStream) as GridData;
      fileStream.Close();
      return gridData;
    }
    return File.Exists(path2) ? SaveLoadGrid.LoadPreconfiguration(gridSquare) : (GridData) null;
  }

  public static void DeleteCurrentGridSaveData(GridSquare gridSquare)
  {
    string id = gridSquare.Id;
    string path = $"{Application.persistentDataPath}/{gridSquare.gameObject.scene.name}/{gridSquare.name.Replace(" ", string.Empty)}-{id}.data";
    if (File.Exists(path))
      File.Delete(path);
    else
      Debug.Log((object) ("No save data exists for " + gridSquare?.ToString()));
  }

  public static void SavePreconfiguration(GridSquare gridSquare)
  {
    string id = gridSquare.Id;
    if (!Application.isPlaying)
    {
      Debug.Log((object) "You need to be in play mode to save configuration files");
    }
    else
    {
      BinaryFormatter binaryFormatter = new BinaryFormatter();
      string path = $"{Application.dataPath}/GolemiteGames/GridBuilder2/PreConfig/{gridSquare.gameObject.scene.name}";
      if (!Directory.Exists(path))
        Directory.CreateDirectory(path);
      string str = $"{Application.dataPath}/GolemiteGames/GridBuilder2/PreConfig/{gridSquare.gameObject.scene.name}/{gridSquare.name.Replace(" ", string.Empty)}-{id}.preconfig";
      Debug.Log((object) str);
      FileStream serializationStream = new FileStream(str, FileMode.Create);
      GridData graph = new GridData(gridSquare);
      binaryFormatter.Serialize((Stream) serializationStream, (object) graph);
      serializationStream.Close();
      SaveLoadGrid.SaveScreenShot(gridSquare);
      Debug.Log((object) "Configuration saved");
    }
  }

  public static GridData LoadPreconfiguration(GridSquare gridSquare)
  {
    string id = gridSquare.Id;
    if (!Application.isPlaying)
    {
      Debug.Log((object) "You need to be in play mode to load configuration files");
      return (GridData) null;
    }
    string path = $"{Application.dataPath}/GolemiteGames/GridBuilder2/PreConfig/{gridSquare.gameObject.scene.name}/{gridSquare.name.Replace(" ", string.Empty)}-{id}.preconfig";
    if (File.Exists(path))
    {
      BinaryFormatter binaryFormatter = new BinaryFormatter();
      FileStream fileStream = new FileStream(path, FileMode.Open);
      FileStream serializationStream = fileStream;
      GridData gridData = binaryFormatter.Deserialize((Stream) serializationStream) as GridData;
      fileStream.Close();
      return gridData;
    }
    Debug.Log((object) ("No config file found at " + path));
    return (GridData) null;
  }

  public static void DeletePreconfiguration(GridSquare gridSquare)
  {
    string id = gridSquare.Id;
    string path1 = $"{Application.dataPath}/GolemiteGames/GridBuilder2/PreConfig/{gridSquare.gameObject.scene.name}/{gridSquare.name.Replace(" ", string.Empty)}-{id}.preconfig";
    string path2 = $"{Application.dataPath}/GolemiteGames/GridBuilder2/PreConfig/{gridSquare.gameObject.scene.name}/{gridSquare.name.Replace(" ", string.Empty)}-{id}.preconfig.meta";
    if (File.Exists(path1))
    {
      Debug.Log((object) ("Deleted " + path1));
      File.Delete(path1);
      File.Delete(path2);
    }
    else
      Debug.Log((object) ("No config data exists for " + gridSquare?.ToString()));
  }

  public static void SaveScreenShot(GridSquare gridSquare)
  {
    string id = gridSquare.Id;
    string path = Application.dataPath + "/GolemiteGames/GridBuilder2/Editor/Resources/PreConfigScreenshots";
    if (!Directory.Exists(path))
      Directory.CreateDirectory(path);
    ScreenCapture.CaptureScreenshot($"{Application.dataPath}/GolemiteGames/GridBuilder2/Editor/Resources/PreConfigScreenshots/{gridSquare.name.Replace(" ", string.Empty)}-{id}.png");
  }

  public static void RemoveScreenShot(GridSquare gridSquare)
  {
    string id = gridSquare.Id;
    string path1 = $"{Application.dataPath}/GolemiteGames/GridBuilder2/Editor/Resources/PreConfigScreenshots/{gridSquare.name.Replace(" ", string.Empty)}-{id}.png";
    string path2 = $"{Application.dataPath}/GolemiteGames/GridBuilder2/Editor/Resources/PreConfigScreenshots/{gridSquare.name.Replace(" ", string.Empty)}-{id}.png.meta";
    if (!File.Exists(path1))
      return;
    File.Delete(path1);
    File.Delete(path2);
  }

  public static GridCreationData CreateGridCreationData(GridSquare gridSquare)
  {
    ScriptableObject.CreateInstance<GridCreationData>().Initialise(gridSquare.GridPoints, gridSquare.Cells, gridSquare.gridCellsStatus);
    string str = $"Assets/GolemiteGames/GridBuilder2/Resources/GridCreationData/{gridSquare.gameObject.scene.name}/{gridSquare.name}-{gridSquare.Id}".Replace(" ", string.Empty);
    string path = ("Assets/GolemiteGames/GridBuilder2/Resources/GridCreationData/" + gridSquare.gameObject.scene.name).Replace(" ", string.Empty);
    if (string.IsNullOrEmpty(str))
      return (GridCreationData) null;
    if (!Directory.Exists(path))
      Directory.CreateDirectory(path);
    if (File.Exists(str + ".asset"))
      Debug.Log((object) "Created Grid Creation Data");
    return Resources.Load<GridCreationData>($"GridCreationData/{gridSquare.gameObject.scene.name}/{gridSquare.name}-{gridSquare.Id}".Replace(" ", string.Empty));
  }
}
