#version 460 core
#extension GL_ARB_bindless_texture : require

out vec4 FragColor;

in vec2 bUV;
flat in int bMeshIndex;
in vec3 camPos;
in vec3 worldPos;
in mat3 TBN;

struct Material
{
	uvec4 DiffuseNormal;
	uvec4 MetallicRoughness;
};

struct Light
{
	// X Y Z Pos W Range
	vec4 PosRange;
	// X Y Z Color W Intensity
	vec4 ColorIntensity;
};

layout(std430, binding = 1) buffer TextureHandleBuffer
{
	Material Textures[];
};

layout(std430, binding = 2) buffer LightingBuffer
{
	Light Lights[];
};

vec3 fresnelSchlick(float CosTheta, vec3 F0)
{
	return F0 + (1.0 - F0) * pow(clamp(1.0 - CosTheta, 0.0, 1.0), 5.0);
}

float DistributionGGX(vec3 NormalVector, vec3 HalfwayVector, float Roughness)
{
	float a2 = Roughness * Roughness * Roughness * Roughness;
	float DotNormalHalfway = max(dot(NormalVector, HalfwayVector), 0.0);
	float DotNormalHalfway2 = DotNormalHalfway * DotNormalHalfway;
	float Denom = (DotNormalHalfway2 * (a2 - 1.0) + 1.0);
	Denom = 3.14159 * Denom * Denom;

	return a2 / Denom;
}

float GeometrySchlickGGX(float DotNormalView, float Roughness)
{
	float r = (Roughness + 1.0);
	float k = (r*r) / 8.0;

	return DotNormalView / (DotNormalView * (1.0 - k) + k);
}

float GeometrySmith(vec3 NormalVector, vec3 ViewVector, vec3 LightVector, float Roughness)
{
	float DotNormalView = max(dot(NormalVector, ViewVector), 0.0);
	float DotNormalLight = max(dot(NormalVector, LightVector), 0.0);
	float GGX1 = GeometrySchlickGGX(DotNormalView, Roughness);
	float GGX2 = GeometrySchlickGGX(DotNormalLight, Roughness);

	return GGX1 * GGX2;
}

void main()
{
	sampler2D DiffuseTex = sampler2D(Textures[bMeshIndex].DiffuseNormal.xy);
	sampler2D NormalTex = sampler2D(Textures[bMeshIndex].DiffuseNormal.zw);
	sampler2D MetallicTex = sampler2D(Textures[bMeshIndex].MetallicRoughness.xy);
	sampler2D RoughnessTex = sampler2D(Textures[bMeshIndex].MetallicRoughness.zw);

	vec3 TextureSpaceNormal = texture(NormalTex,bUV.xy).rgb * 2.0 - 1.0;
	vec3 NormalVector = normalize(TBN * TextureSpaceNormal);
	vec3 ViewVector = normalize(camPos - worldPos);
	
	// Roughness
	float Roughness = texture(RoughnessTex, bUV.xy).g;

	// Metallic
	float Metallic = max(texture(MetallicTex, bUV.xy).b, 0.04);

	// Diffuse
	vec4 FullDiffuse = texture(DiffuseTex, bUV.xy);
	vec3 Diffuse = FullDiffuse.rgb;
	Diffuse *= 1.0 - Metallic;

	// Alpha (Diffuse)
	float Alpha = FullDiffuse.a;

	if (Alpha < 0.2)
	{
		discard;
	}

	// F0 
	vec3 F0 = vec3(0.04);
	F0 = mix(F0, Diffuse, Metallic);

	// Ambient
	vec3 ambient = vec3(0.03) * Diffuse;

	// Final Light Result
	vec3 Lo = vec3(0.0);

	int LightCount = Lights.length();
	for (int i = 0; i != LightCount; ++i)
	{
		// Useful Vectord
		vec3 LightVector = normalize(Lights[i].PosRange.xyz - worldPos);
		vec3 HalfwayVector = normalize(ViewVector + LightVector);

		// Light Energy (including distance dropoff) + Color
		float Distance = length(Lights[i].PosRange.xyz - worldPos);
		float Attenuation = 1.0 / (Distance * Distance);
		vec3 Radiance = Attenuation * Lights[i].ColorIntensity.xyz;

		// How much light actually reflects off the Material
		vec3 F  = fresnelSchlick(max(dot(HalfwayVector, ViewVector), 0.0), F0);

		// How much light is lost due to bumps shadowing other bumps
		float G = GeometrySmith(NormalVector, ViewVector, LightVector, Roughness);
		
		// How much light is reflected due to the bumps aligning to hit your eye
		float D = DistributionGGX(NormalVector, HalfwayVector, Roughness);

		vec3 Num = D * F * G;
		float Denom = 4.0 * max(dot(NormalVector, ViewVector), 0.0) * max(dot(NormalVector, LightVector), 0.0) + 0.0001;
		vec3 Specular = Num / Denom;

		vec3 DiffuseStr = vec3(1.0) - F;

		Lo += (DiffuseStr * Diffuse / 3.14159 + Specular) * (Radiance * Lights[i].ColorIntensity.w) * max(dot(NormalVector, LightVector), 0.0);
	}

	vec3 Color = ambient + Lo;

    FragColor = vec4(Color, Alpha);
	//FragColor = vec4(vec2(bUV), 0.0, 1.0);
}
