Shader "Nature/Terrain/Standard Tessellation" { Properties { _MainTex ("Base", 2D) = "white" {} }
  SubShader { Pass { SetTexture [_MainTex] { combine texture } } }
}