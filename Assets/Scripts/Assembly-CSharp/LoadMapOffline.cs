using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LoadMapOffline : Photon.MonoBehaviour
{
    bool requested;
    private void Start()
    {
        PhotonNetwork.offlineMode = true;
        PlayerPrefs.SetString("gamemode", "TDM");
        if (PhotonNetwork.room != null) PhotonNetwork.LeaveRoom();
        if (!PhotonNetwork.CreateRoom("Offline", new RoomOptions(), new TypedLobby()))
            Debug.LogError("[Anniversary] Offline room could not be created.");
    }

    public void OnCreatedRoom()
    {
        if (requested) return;
        requested = true;
        PhotonNetwork.isMessageQueueRunning = true;
        var go = new GameObject("Anniversary offline loading");
        DontDestroyOnLoad(go);
        go.AddComponent<AnniversaryOfflineLoader>();
    }
}

// Release menu assets while the small single-player staging scene is active.
public class AnniversaryOfflineLoader : MonoBehaviour
{
    AsyncOperation operation;
    string error;
    IEnumerator Start()
    {
        Debug.Log("[Anniversary] Before cleanup managed bytes=" + System.GC.GetTotalMemory(false));
        yield return null;
        yield return Resources.UnloadUnusedAssets();
        System.GC.Collect();
        Debug.Log("[Anniversary] After cleanup managed bytes=" + System.GC.GetTotalMemory(false));
        yield return null;
        if (!Application.CanStreamedLevelBeLoaded("MAP"))
        {
            error = "MAP is not included in the build.";
            yield break;
        }
        try { operation = SceneManager.LoadSceneAsync("MAP"); }
        catch (System.Exception ex) { error = ex.Message; Debug.LogException(ex); }
        if (operation == null)
        {
            if (string.IsNullOrEmpty(error)) error = "Could not load MAP.";
            yield break;
        }
        while (!operation.isDone) yield return null;
        PhotonNetwork.isMessageQueueRunning = true;
        Debug.Log("[Anniversary] MAP loaded.");
        Destroy(gameObject);
    }
    void OnGUI()
    {
        GUI.depth = -32000;
        float w = Mathf.Min(360, Screen.width - 20);
        Rect box = new Rect((Screen.width-w)/2, Screen.height/2-48, w, 96);
        GUI.Box(box, "");
        GUI.Label(new Rect(box.x+12, box.y+8, w-24, 32),
            string.IsNullOrEmpty(error) ? "Loading..." : error);
        if (!string.IsNullOrEmpty(error) && PadPointer.Button(new Rect(box.x+12,box.y+48,w-24,36),"Main menu"))
        {
            PhotonNetwork.LeaveRoom();
            PhotonNetwork.offlineMode = false;
            Application.LoadLevel("MENU");
            Destroy(gameObject);
        }
    }
}
