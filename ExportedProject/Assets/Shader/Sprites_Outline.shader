Shader "Sprites/Outline" {
	Properties {
		[PerRendererData] _MainTex ("Sprite Texture", 2D) = "white" {}
		_Color ("Main texture Tint", Vector) = (1,1,1,1)
		[Header(General Settings)] [MaterialToggle] _OutlineEnabled ("Outline Enabled", Float) = 1
		[MaterialToggle] _ConnectedAlpha ("Connected Alpha", Float) = 0
		[HideInInspector] _AlphaThreshold ("Alpha clean", Range(0, 1)) = 0
		_Thickness ("Width (Max recommended 100)", Float) = 10
		[KeywordEnum(Solid, Gradient, Image)] _OutlineMode ("Outline mode", Float) = 0
		[KeywordEnum(Contour, Frame)] _OutlineShape ("Outline shape", Float) = 0
		[KeywordEnum(Inside under sprite, Inside over sprite, Outside)] _OutlinePosition ("Outline Position (Frame Only)", Float) = 0
		[Header(Solid Settings)] _SolidOutline ("Outline Color Base", Vector) = (1,1,1,1)
		[Header(Gradient Settings)] _GradientOutline1 ("Outline Color 1", Vector) = (1,1,1,1)
		_GradientOutline2 ("Outline Color 2", Vector) = (1,1,1,1)
		_Weight ("Weight", Range(0, 1)) = 0.5
		_Angle ("Gradient Angle (General gradient Only)", Float) = 45
		[Header(Image Settings)] _FrameTex ("Frame Texture", 2D) = "white" {}
		_ImageOutline ("Outline Color Base", Vector) = (1,1,1,1)
		[KeywordEnum(Stretch, Tile)] _TileMode ("Frame mode", Float) = 0
		_StencilComp ("Stencil Comparison", Float) = 8
		_Stencil ("Stencil ID", Float) = 0
		_StencilOp ("Stencil Operation", Float) = 0
		_StencilWriteMask ("Stencil Write Mask", Float) = 255
		_StencilReadMask ("Stencil Read Mask", Float) = 255
		_ColorMask ("Color Mask", Float) = 15
	}
	//DummyShaderTextExporter
	SubShader{
		Tags { "RenderType"="Opaque" }
		LOD 200

		Pass
		{
			HLSLPROGRAM
			#pragma vertex vert
			#pragma fragment frag

			float4x4 unity_ObjectToWorld;
			float4x4 unity_MatrixVP;
			float4 _MainTex_ST;

			struct Vertex_Stage_Input
			{
				float4 pos : POSITION;
				float2 uv : TEXCOORD0;
			};

			struct Vertex_Stage_Output
			{
				float2 uv : TEXCOORD0;
				float4 pos : SV_POSITION;
			};

			Vertex_Stage_Output vert(Vertex_Stage_Input input)
			{
				Vertex_Stage_Output output;
				output.uv = (input.uv.xy * _MainTex_ST.xy) + _MainTex_ST.zw;
				output.pos = mul(unity_MatrixVP, mul(unity_ObjectToWorld, input.pos));
				return output;
			}

			Texture2D<float4> _MainTex;
			SamplerState sampler_MainTex;

			struct Fragment_Stage_Input
			{
				float2 uv : TEXCOORD0;
			};

			float4 frag(Fragment_Stage_Input input) : SV_TARGET
			{
				return _MainTex.Sample(sampler_MainTex, input.uv.xy);
			}

			ENDHLSL
		}
	}
}