using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.IO;
using System.Linq;
public static class AnniversaryBuild {
 // Normalize near-16:9 input for the XMB without changing the source in Assets.
 static void BuildWithBackground(){
 const string file="Assets/PS3 Submission Package/BACKGROUND0.PNG";
 byte[] original=File.ReadAllBytes(file);
 Texture2D input=new Texture2D(2,2,TextureFormat.RGBA32,false);
 Texture2D output=null;
 byte[] converted=null;
 try{
 if(!input.LoadImage(original))throw new IOException("Fondo XMB ilegible");
 if(input.width!=1920||input.height!=1080){
 if(Mathf.Abs((float)input.width/input.height-16f/9f)>.03f)throw new IOException("Se necesita un fondo panoramico 16:9");
 output=new Texture2D(1920,1080,TextureFormat.RGB24,false);
 input.wrapMode=TextureWrapMode.Clamp;
 var row=new Color[1920];
 for(int y=0;y<1080;y++){
 for(int x=0;x<1920;x++)row[x]=input.GetPixelBilinear((x+.5f)/1920f,(y+.5f)/1080f);
 output.SetPixels(0,y,1920,1,row);
 }
 output.Apply(false);
 converted=output.EncodeToPNG();
 if(converted==null||converted.Length<33)throw new IOException("Fallo al preparar el fondo XMB");
 }
 }finally{Object.DestroyImmediate(input);if(output)Object.DestroyImmediate(output);}
 try{
 if(converted!=null)File.WriteAllBytes(file,converted);
 Build("ExportOnline/SLAE00001",BuildTarget.PS3);
 }finally{
 if(converted!=null&&File.Exists(file)&&File.ReadAllBytes(file).SequenceEqual(converted))File.WriteAllBytes(file,original);
 }
 }
 static string[] Paths(){return EditorBuildSettings.scenes.Where(x=>x.enabled).Select(x=>x.path).ToArray();}
 public static void Check(){
 Debug.Log("AE scenes "+Paths().Length);
 foreach(var path in Paths()){
 var scene=EditorSceneManager.OpenScene(path);
 int lost=0;
 foreach(var root in scene.GetRootGameObjects()) foreach(var tr in root.GetComponentsInChildren<Transform>(true))
 foreach(var c in tr.GetComponents<Component>())if(c==null){if(lost<3)Debug.Log("AE lost "+tr.name);lost++;}
 foreach(var t in Object.FindObjectsOfType<Terrain>()){
 var data=t.terrainData;
 if(data) Debug.Log("AE world "+data.name+" trees "+data.treeInstanceCount+" layers "+data.splatPrototypes.Length+" details "+data.detailPrototypes.Length);
 }
 Debug.Log("AE "+path+" roots "+scene.rootCount+" lost "+lost+" cameras "+Camera.allCamerasCount+" renderers "+Object.FindObjectsOfType<Renderer>().Length);
 }
 }
 public static void PS3(){
 PlayerSettings.bundleVersion="1.0.2";
 VisualSound.Ensure();
 var so=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/ProjectSettings.asset")[0]);
 so.FindProperty("ps3DLCConfigPath").stringValue="DLCconfig.txt";
 so.ApplyModifiedProperties();AssetDatabase.SaveAssets();
 EditorUserBuildSettings.sceBuildSubtarget=SCEBuildSubtarget.HddTitle;
 EditorUserBuildSettings.development=false;
 SL1TerrainBuild.ApplyTarget();
 BuildWithBackground();
 }
 public static void PC(){
 PlayerSettings.defaultScreenWidth=1280;PlayerSettings.defaultScreenHeight=720;PlayerSettings.defaultIsFullScreen=false;PlayerSettings.runInBackground=true;
 Build("PC/SL_AE.exe",BuildTarget.StandaloneWindows64);
 }
 static void Build(string name,BuildTarget target){
 string path=Path.GetFullPath("../"+name);Directory.CreateDirectory(Path.GetDirectoryName(path));
 if(Paths().Length!=6)throw new System.Exception("Faltan escenas");
 var result=BuildPipeline.BuildPlayer(Paths(),path,target,BuildOptions.None);
 if(!string.IsNullOrEmpty(result))throw new System.Exception(result);
 Debug.Log("BUILD PASS "+target);
 }
}
