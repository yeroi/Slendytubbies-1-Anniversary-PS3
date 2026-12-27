using UnityEngine;
public class DirectXMode:MonoBehaviour{
 public Material dirx9,dirx11;
 void Awake(){var t=GetComponent<Terrain>();if(t)t.materialType=Terrain.MaterialType.BuiltInLegacyDiffuse;}
}