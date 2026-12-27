Shader "Hidden/TerrainEngine/Splatmap/Standard-Base New" { Properties { _MainTex ("Base", 2D) = "white" {} }
  SubShader { Pass { SetTexture [_MainTex] { combine texture } } }
}