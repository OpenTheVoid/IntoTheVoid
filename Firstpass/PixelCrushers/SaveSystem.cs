// Decompiled with JetBrains decompiler
// Type: PixelCrushers.SaveSystem
// Assembly: Assembly-CSharp-firstpass, Version=0.0.0.0, Culture=neutral, PublicKeyToken=null
// MVID: CB63CE68-BE6B-4FA2-B734-3D1FD32F0277
// Assembly location: D:\Documents\project\Reverse\IntoTheVoid\assets\TextAsset\Assembly-CSharp-firstpass.dll

using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;

#nullable disable
namespace PixelCrushers;

[AddComponentMenu("")]
public class SaveSystem : MonoBehaviour
{
  public const int NoSceneIndex = -1;
  public const string LastSavedGameSlotPlayerPrefsKey = "savedgame_lastSlotNum";
  [Tooltip("When loading a game, load the scene that the game was saved in.")]
  [SerializeField]
  private bool m_saveCurrentScene = true;
  [Tooltip("When loading a game/scene, wait this many frames before applying saved data to allow other scripts to initialize first.")]
  [SerializeField]
  private int m_framesToWaitBeforeApplyData = 1;
  [Tooltip("Log debug info.")]
  [SerializeField]
  private bool m_debug;
  private static SaveSystem m_instance = (SaveSystem) null;
  private static List<Saver> m_savers = new List<Saver>();
  private static SavedGameData m_savedGameData = new SavedGameData();
  private static DataSerializer m_serializer = (DataSerializer) null;
  private static SavedGameDataStorer m_storer = (SavedGameDataStorer) null;
  private static SceneTransitionManager m_sceneTransitionManager = (SceneTransitionManager) null;
  private static GameObject m_playerSpawnpoint = (GameObject) null;
  private static int m_currentSceneIndex = -1;
  private static List<string> m_addedScenes = new List<string>();
  private static AsyncOperation m_currentAsyncOperation = (AsyncOperation) null;
  private static bool m_isQuitting = false;

  [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
  private static void InitStaticVariables()
  {
    SaveSystem.m_instance = (SaveSystem) null;
    SaveSystem.m_savers = new List<Saver>();
    SaveSystem.m_savedGameData = new SavedGameData();
    SaveSystem.m_serializer = (DataSerializer) null;
    SaveSystem.m_storer = (SavedGameDataStorer) null;
    SaveSystem.m_sceneTransitionManager = (SceneTransitionManager) null;
    SaveSystem.m_playerSpawnpoint = (GameObject) null;
    SaveSystem.m_currentSceneIndex = -1;
    SaveSystem.m_addedScenes = new List<string>();
    SaveSystem.m_currentAsyncOperation = (AsyncOperation) null;
    SaveSystem.m_isQuitting = false;
  }

  public static bool saveCurrentScene
  {
    get
    {
      return !((UnityEngine.Object) SaveSystem.m_instance != (UnityEngine.Object) null) || SaveSystem.m_instance.m_saveCurrentScene;
    }
    set
    {
      if (!((UnityEngine.Object) SaveSystem.m_instance != (UnityEngine.Object) null))
        return;
      SaveSystem.m_instance.m_saveCurrentScene = value;
    }
  }

  public static int framesToWaitBeforeApplyData
  {
    get
    {
      return !((UnityEngine.Object) SaveSystem.m_instance != (UnityEngine.Object) null) ? 1 : SaveSystem.m_instance.m_framesToWaitBeforeApplyData;
    }
    set
    {
      if (!((UnityEngine.Object) SaveSystem.m_instance != (UnityEngine.Object) null))
        return;
      SaveSystem.m_instance.m_framesToWaitBeforeApplyData = value;
    }
  }

  public static bool debug
  {
    get
    {
      return (UnityEngine.Object) SaveSystem.m_instance != (UnityEngine.Object) null && SaveSystem.m_instance.m_debug && Debug.isDebugBuild;
    }
    set
    {
      if (!((UnityEngine.Object) SaveSystem.m_instance != (UnityEngine.Object) null))
        return;
      SaveSystem.m_instance.m_debug = value;
    }
  }

  public static SaveSystem instance
  {
    get
    {
      if ((UnityEngine.Object) SaveSystem.m_instance == (UnityEngine.Object) null && !SaveSystem.m_isQuitting)
        SaveSystem.m_instance = new GameObject("Save System", new System.Type[1]
        {
          typeof (SaveSystem)
        }).GetComponent<SaveSystem>();
      return SaveSystem.m_instance;
    }
  }

  public static DataSerializer serializer
  {
    get
    {
      if ((UnityEngine.Object) SaveSystem.m_serializer == (UnityEngine.Object) null)
      {
        SaveSystem.m_serializer = SaveSystem.instance.GetComponent<DataSerializer>();
        if ((UnityEngine.Object) SaveSystem.m_serializer == (UnityEngine.Object) null && !SaveSystem.m_isQuitting)
        {
          Debug.Log((object) $"Save System: No DataSerializer found on {SaveSystem.instance.name}. Adding JsonDataSerializer.", (UnityEngine.Object) SaveSystem.instance);
          SaveSystem.m_serializer = (DataSerializer) SaveSystem.instance.gameObject.AddComponent<JsonDataSerializer>();
        }
      }
      return SaveSystem.m_serializer;
    }
  }

  public static SavedGameDataStorer storer
  {
    get
    {
      if ((UnityEngine.Object) SaveSystem.m_storer == (UnityEngine.Object) null)
      {
        SaveSystem.m_storer = SaveSystem.instance.GetComponent<SavedGameDataStorer>();
        if ((UnityEngine.Object) SaveSystem.m_storer == (UnityEngine.Object) null && !SaveSystem.m_isQuitting)
        {
          Debug.Log((object) $"Save System: No SavedGameDataStorer found on {SaveSystem.instance.name}. Adding PlayerPrefsSavedGameDataStorer.", (UnityEngine.Object) SaveSystem.instance);
          SaveSystem.m_storer = (SavedGameDataStorer) SaveSystem.instance.gameObject.AddComponent<PlayerPrefsSavedGameDataStorer>();
        }
      }
      return SaveSystem.m_storer;
    }
  }

  public static SceneTransitionManager sceneTransitionManager
  {
    get
    {
      if ((UnityEngine.Object) SaveSystem.m_sceneTransitionManager == (UnityEngine.Object) null)
        SaveSystem.m_sceneTransitionManager = SaveSystem.instance.GetComponentInChildren<SceneTransitionManager>();
      return SaveSystem.m_sceneTransitionManager;
    }
  }

  public static AsyncOperation currentAsyncOperation
  {
    get => SaveSystem.m_currentAsyncOperation;
    set => SaveSystem.m_currentAsyncOperation = value;
  }

  public static SavedGameData currentSavedGameData => SaveSystem.m_savedGameData;

  public static GameObject playerSpawnpoint
  {
    get => SaveSystem.m_playerSpawnpoint;
    set => SaveSystem.m_playerSpawnpoint = value;
  }

  public static int currentSceneIndex
  {
    get
    {
      if (SaveSystem.m_currentSceneIndex == -1)
        SaveSystem.m_currentSceneIndex = SaveSystem.GetCurrentSceneIndex();
      return SaveSystem.m_currentSceneIndex;
    }
  }

  public static event SaveSystem.SceneLoadedDelegate sceneLoaded = (_param1, _param2) => { };

  public static event Action saveStarted = () => { };

  public static event Action saveEnded = () => { };

  public static event Action loadStarted = () => { };

  public static event Action loadEnded = () => { };

  private void Awake()
  {
    if ((UnityEngine.Object) SaveSystem.m_instance == (UnityEngine.Object) null)
    {
      SaveSystem.m_instance = this;
      if ((UnityEngine.Object) this.transform.parent != (UnityEngine.Object) null)
        this.transform.SetParent((Transform) null);
      UnityEngine.Object.DontDestroyOnLoad((UnityEngine.Object) this.gameObject);
    }
    else
      UnityEngine.Object.Destroy((UnityEngine.Object) this.gameObject);
  }

  private void OnApplicationQuit()
  {
    SaveSystem.m_isQuitting = true;
    SaveSystem.BeforeSceneChange();
  }

  private void OnEnable()
  {
    SceneManager.sceneLoaded -= new UnityAction<Scene, LoadSceneMode>(this.OnSceneLoaded);
    SceneManager.sceneLoaded += new UnityAction<Scene, LoadSceneMode>(this.OnSceneLoaded);
  }

  private void OnDisable()
  {
    SceneManager.sceneLoaded -= new UnityAction<Scene, LoadSceneMode>(this.OnSceneLoaded);
  }

  public void OnSceneLoaded(Scene scene, LoadSceneMode mode)
  {
    this.FinishedLoadingScene(scene.name, scene.buildIndex);
  }

  public static string GetCurrentSceneName() => SceneManager.GetActiveScene().name;

  public static int GetCurrentSceneIndex() => SceneManager.GetActiveScene().buildIndex;

  private static IEnumerator LoadSceneInternal(string sceneName)
  {
    if ((UnityEngine.Object) SaveSystem.sceneTransitionManager == (UnityEngine.Object) null)
    {
      if (sceneName.StartsWith("index:"))
        SceneManager.LoadScene(SafeConvert.ToInt(sceneName.Substring("index:".Length)));
      else
        SceneManager.LoadScene(sceneName);
    }
    else
      yield return (object) SaveSystem.instance.StartCoroutine(SaveSystem.LoadSceneInternalTransitionCoroutine(sceneName));
  }

  private static IEnumerator LoadSceneInternalTransitionCoroutine(string sceneName)
  {
    yield return (object) SaveSystem.instance.StartCoroutine(SaveSystem.sceneTransitionManager.LeaveScene());
    SaveSystem.m_currentAsyncOperation = !sceneName.StartsWith("index:") ? SceneManager.LoadSceneAsync(sceneName) : SceneManager.LoadSceneAsync(SafeConvert.ToInt(sceneName.Substring("index:".Length)));
    while (SaveSystem.m_currentAsyncOperation != null && !SaveSystem.m_currentAsyncOperation.isDone)
      yield return (object) null;
    SaveSystem.m_currentAsyncOperation = (AsyncOperation) null;
    SaveSystem.instance.StartCoroutine(SaveSystem.sceneTransitionManager.EnterScene());
  }

  public static IEnumerator LoadAdditiveSceneInternal(string sceneName)
  {
    yield return (object) SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
    Scene sceneByName = SceneManager.GetSceneByName(sceneName);
    if (sceneByName.IsValid())
    {
      foreach (GameObject rootGameObject in sceneByName.GetRootGameObjects())
        SaveSystem.RecursivelyApplySavers(rootGameObject.transform);
    }
  }

  private static void RecursivelyApplySavers(Transform t)
  {
    if ((UnityEngine.Object) t == (UnityEngine.Object) null)
      return;
    Saver component = t.GetComponent<Saver>();
    if ((UnityEngine.Object) component != (UnityEngine.Object) null)
      component.ApplyData(SaveSystem.currentSavedGameData.GetData(component.key));
    foreach (Transform t1 in t)
      SaveSystem.RecursivelyApplySavers(t1);
  }

  public static void UnloadAdditiveSceneInternal(string sceneName)
  {
    SceneManager.UnloadSceneAsync(sceneName);
  }

  public void SaveGameToSlot(int slotNumber) => SaveSystem.SaveToSlot(slotNumber);

  public void LoadGameFromSlot(int slotNumber) => SaveSystem.LoadFromSlot(slotNumber);

  public void LoadSceneAtSpawnpoint(string sceneNameAndSpawnpoint)
  {
    SaveSystem.LoadScene(sceneNameAndSpawnpoint);
  }

  public static bool HasSavedGameInSlot(int slotNumber)
  {
    return SaveSystem.storer.HasDataInSlot(slotNumber);
  }

  public static void DeleteSavedGameInSlot(int slotNumber)
  {
    SaveSystem.storer.DeleteSavedGameData(slotNumber);
  }

  public static void SaveToSlot(int slotNumber)
  {
    SaveSystem.instance.StartCoroutine(SaveSystem.SaveToSlotCoroutine(slotNumber));
  }

  private static IEnumerator SaveToSlotCoroutine(int slotNumber)
  {
    SaveSystem.saveStarted();
    yield return (object) null;
    PlayerPrefs.SetInt("savedgame_lastSlotNum", slotNumber);
    yield return (object) SaveSystem.storer.StoreSavedGameDataAsync(slotNumber, SaveSystem.RecordSavedGameData());
    SaveSystem.saveEnded();
  }

  public static void LoadFromSlot(int slotNumber)
  {
    if (!SaveSystem.HasSavedGameInSlot(slotNumber))
    {
      if (!Debug.isDebugBuild)
        return;
      Debug.LogWarning((object) $"Save System: LoadFromSlot({slotNumber.ToString()}) but there is no saved game in this slot.");
    }
    else if (SaveSystem.loadStarted.GetInvocationList().Length > 1)
      SaveSystem.instance.StartCoroutine(SaveSystem.LoadFromSlotCoroutine(slotNumber));
    else
      SaveSystem.LoadFromSlotNow(slotNumber);
  }

  private static IEnumerator LoadFromSlotCoroutine(int slotNumber)
  {
    SaveSystem.loadStarted();
    yield return (object) null;
    SaveSystem.LoadFromSlotNow(slotNumber);
    if (SaveSystem.loadEnded.GetInvocationList().Length > 1)
      SaveSystem.sceneLoaded += new SaveSystem.SceneLoadedDelegate(SaveSystem.NotifyLoadEndedWhenSceneLoaded);
  }

  private static void NotifyLoadEndedWhenSceneLoaded(string sceneName, int sceneIndex)
  {
    SaveSystem.sceneLoaded -= new SaveSystem.SceneLoadedDelegate(SaveSystem.NotifyLoadEndedWhenSceneLoaded);
    SaveSystem.loadEnded();
  }

  private static void LoadFromSlotNow(int slotNumber)
  {
    SaveSystem.LoadGame(SaveSystem.storer.RetrieveSavedGameData(slotNumber));
  }

  public static void RegisterSaver(Saver saver)
  {
    if ((UnityEngine.Object) saver == (UnityEngine.Object) null || SaveSystem.m_savers.Contains(saver))
      return;
    SaveSystem.m_savers.Add(saver);
  }

  public static void UnregisterSaver(Saver saver) => SaveSystem.m_savers.Remove(saver);

  public static void ClearSavedGameData() => SaveSystem.m_savedGameData = new SavedGameData();

  public static SavedGameData RecordSavedGameData()
  {
    SaveSystem.m_savedGameData.sceneName = SaveSystem.GetCurrentSceneName();
    for (int index = 0; index < SaveSystem.m_savers.Count; ++index)
    {
      try
      {
        Saver saver = SaveSystem.m_savers[index];
        SaveSystem.m_savedGameData.SetData(saver.key, SaveSystem.GetSaverSceneIndex(saver), saver.RecordData());
      }
      catch (Exception ex)
      {
        Debug.LogException(ex);
      }
    }
    return SaveSystem.m_savedGameData;
  }

  private static int GetSaverSceneIndex(Saver saver)
  {
    return !((UnityEngine.Object) saver == (UnityEngine.Object) null) && saver.saveAcrossSceneChanges ? -1 : SaveSystem.currentSceneIndex;
  }

  public static void UpdateSaveData(Saver saver, string data)
  {
    SaveSystem.m_savedGameData.SetData(saver.key, SaveSystem.GetSaverSceneIndex(saver), data);
  }

  public static void ApplySavedGameData(SavedGameData savedGameData)
  {
    if (savedGameData == null)
      return;
    SaveSystem.m_savedGameData = savedGameData;
    if (SaveSystem.m_savers.Count <= 0)
      return;
    for (int index = SaveSystem.m_savers.Count - 1; index >= 0; --index)
    {
      try
      {
        if (0 <= index)
        {
          if (index < SaveSystem.m_savers.Count)
          {
            Saver saver = SaveSystem.m_savers[index];
            if ((UnityEngine.Object) saver != (UnityEngine.Object) null)
              saver.ApplyData(savedGameData.GetData(saver.key));
          }
        }
      }
      catch (Exception ex)
      {
        Debug.LogException(ex);
      }
    }
  }

  public static void ApplySavedGameData()
  {
    SaveSystem.ApplySavedGameData(SaveSystem.m_savedGameData);
  }

  public static void BeforeSceneChange()
  {
    for (int index = 0; index < SaveSystem.m_savers.Count; ++index)
    {
      try
      {
        SaveSystem.m_savers[index].OnBeforeSceneChange();
      }
      catch (Exception ex)
      {
        Debug.LogException(ex);
      }
    }
    try
    {
      SceneNotifier.NotifyWillUnloadScene(SaveSystem.m_currentSceneIndex);
    }
    catch (Exception ex)
    {
      Debug.LogException(ex);
    }
  }

  public static void LoadGame(SavedGameData savedGameData)
  {
    if (savedGameData == null)
    {
      if (!Debug.isDebugBuild)
        return;
      Debug.LogWarning((object) "SaveSystem.LoadGame received null saved game data. Not loading.");
    }
    else if (SaveSystem.saveCurrentScene)
      SaveSystem.instance.StartCoroutine(SaveSystem.LoadSceneCoroutine(savedGameData, (string) null));
    else
      SaveSystem.ApplySavedGameData(savedGameData);
  }

  public static void LoadScene(string sceneNameAndSpawnpoint)
  {
    if (string.IsNullOrEmpty(sceneNameAndSpawnpoint))
      return;
    string str = sceneNameAndSpawnpoint;
    string empty = string.Empty;
    if (sceneNameAndSpawnpoint.Contains("@"))
    {
      string[] strArray = sceneNameAndSpawnpoint.Split('@', StringSplitOptions.None);
      str = strArray[0];
      empty = strArray.Length > 1 ? strArray[1] : (string) null;
    }
    SavedGameData savedGameData = SaveSystem.RecordSavedGameData();
    savedGameData.sceneName = str;
    SaveSystem.instance.StartCoroutine(SaveSystem.LoadSceneCoroutine(savedGameData, empty));
  }

  private static IEnumerator LoadSceneCoroutine(SavedGameData savedGameData, string spawnpointName)
  {
    if (savedGameData != null)
    {
      if (SaveSystem.debug)
        Debug.Log((object) $"Save System: Loading scene {savedGameData.sceneName}{(string.IsNullOrEmpty(spawnpointName) ? string.Empty : $" [spawn at {spawnpointName}]")}");
      SaveSystem.m_savedGameData = savedGameData;
      SaveSystem.BeforeSceneChange();
      yield return (object) SaveSystem.LoadSceneInternal(savedGameData.sceneName);
      SaveSystem.ApplyDataImmediate();
      for (int i = 0; i < SaveSystem.framesToWaitBeforeApplyData; ++i)
        yield return (object) null;
      yield return (object) new WaitForEndOfFrame();
      SaveSystem.m_playerSpawnpoint = !string.IsNullOrEmpty(spawnpointName) ? GameObject.Find(spawnpointName) : (GameObject) null;
      if (!string.IsNullOrEmpty(spawnpointName) && (UnityEngine.Object) SaveSystem.m_playerSpawnpoint == (UnityEngine.Object) null)
        Debug.LogWarning((object) $"Save System: Can't find spawnpoint '{spawnpointName}'. Is spelling and capitalization correct?");
      SaveSystem.ApplySavedGameData(savedGameData);
    }
  }

  private static void ApplyDataImmediate()
  {
    if (SaveSystem.m_savers.Count <= 0)
      return;
    try
    {
      for (int index = SaveSystem.m_savers.Count - 1; index >= 0; --index)
      {
        if (0 <= index && index < SaveSystem.m_savers.Count)
        {
          Saver saver = SaveSystem.m_savers[index];
          if ((UnityEngine.Object) saver != (UnityEngine.Object) null)
            saver.ApplyDataImmediate();
        }
      }
    }
    catch (Exception ex)
    {
      Debug.LogException(ex);
    }
  }

  private void FinishedLoadingScene(string sceneName, int sceneIndex)
  {
    SaveSystem.m_currentSceneIndex = sceneIndex;
    SaveSystem.m_savedGameData.DeleteObsoleteSaveData(sceneIndex);
    SaveSystem.sceneLoaded(sceneName, sceneIndex);
  }

  public static void LoadAdditiveScene(string sceneName)
  {
    if (string.IsNullOrEmpty(sceneName) || SaveSystem.m_addedScenes.Contains(sceneName))
      return;
    SaveSystem.m_addedScenes.Add(sceneName);
    SaveSystem.instance.StartCoroutine(SaveSystem.LoadAdditiveSceneInternal(sceneName));
  }

  public static void UnloadAdditiveScene(string sceneName)
  {
    if (!SaveSystem.m_addedScenes.Contains(sceneName))
      return;
    SaveSystem.m_addedScenes.Remove(sceneName);
    SaveSystem.UnloadAdditiveSceneInternal(sceneName);
  }

  public static void RestartGame(string startingSceneName)
  {
    SaveSystem.ClearSavedGameData();
    SaveSystem.BeforeSceneChange();
    SaveSystem.SaversRestartGame();
    SaveSystem.instance.StartCoroutine(SaveSystem.LoadSceneInternal(startingSceneName));
  }

  public static void SaversRestartGame()
  {
    if (SaveSystem.m_savers.Count <= 0)
      return;
    for (int index = SaveSystem.m_savers.Count - 1; index >= 0; --index)
    {
      try
      {
        if (0 <= index)
        {
          if (index < SaveSystem.m_savers.Count)
          {
            Saver saver = SaveSystem.m_savers[index];
            if ((UnityEngine.Object) saver != (UnityEngine.Object) null)
              saver.OnRestartGame();
          }
        }
      }
      catch (Exception ex)
      {
        Debug.LogException(ex);
      }
    }
  }

  public static string Serialize(object data) => SaveSystem.serializer.Serialize(data);

  public static T Deserialize<T>(string s, T data = default)
  {
    return SaveSystem.serializer.Deserialize<T>(s, data);
  }

  public delegate void SceneLoadedDelegate(string sceneName, int sceneIndex);
}
