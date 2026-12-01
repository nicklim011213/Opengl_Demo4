#version 460 core
#extension GL_ARB_bindless_texture : require

layout(location = 0) in vec3 aPos;
layout(location = 1) in vec2 aUV;
layout(location = 2) in vec3 aNormal;
layout(location = 3) in vec4 aNormalTangent;

layout(location = 0) out vec2 bUV;
layout(location = 1) flat out int bMeshIndex;

uniform mat4 uModel;
uniform mat4 uView;
uniform mat4 uProjection;

out vec3 camPos;
out vec3 worldPos;
out mat3 TBN;

void main()
{
	worldPos = aPos;
	camPos = -transpose(mat3(uView)) * uView[3].xyz;
	bUV = aUV;
	bMeshIndex = gl_BaseInstance; 

	mat3 NormalMat = mat3(transpose(inverse(uModel)));
	vec3 N = normalize(NormalMat * aNormal);
	vec3 T = normalize(NormalMat * aNormalTangent.xyz);
	T = normalize(T - dot(T, N) * N);
	vec3 B = cross(N, T) * aNormalTangent.w;

	TBN = mat3(T, B, N);

	gl_Position = uProjection * uView * uModel * vec4(aPos, 1.0);
}

