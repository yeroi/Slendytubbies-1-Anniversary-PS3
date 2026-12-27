Shader "Hidden/TerrainEngine/Splatmap/Standard Tessellation-AddPass" { Properties { _MainTex ("Base", 2D) = "white" {} }
  SubShader { Pass { SetTexture [_MainTex] { combine texture } } }
}