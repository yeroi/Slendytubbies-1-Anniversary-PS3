Shader "Hidden/TerrainEngine/Splatmap/TerrainTriplanar-AddPass" { Properties { _MainTex ("Base", 2D) = "white" {} }
  SubShader { Pass { SetTexture [_MainTex] { combine texture } } }
}