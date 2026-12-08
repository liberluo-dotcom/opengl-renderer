#version 330 core

struct DirLight {
    vec3 direction;

    vec3 ambient;
    vec3 diffuse;
    vec3 specular;
};  

out vec4 FragColor;

in vec2 TexCoords;
in vec3 Normal;
in vec3 FragPos;

uniform sampler2D texture_diffuse1;
uniform sampler2D texture_normal1;
uniform sampler2D texture_height1;
uniform sampler2D texture_specular1;
uniform DirLight dirLight;
uniform vec3 viewPos;
uniform samplerCube skybox;//环境反射

vec4 CalcDirLight(DirLight light, vec3 normal, vec3 viewDir);


void main()
{    
    //float ratio = 1.00 / 1.5;
    //vec3 I = normalize(FragPos - viewPos);
    //vec3 R = refract(I, normalize(Normal), ratio);

    vec3 norm = normalize(Normal);
    vec3 viewDir = normalize(viewPos - FragPos);
    vec4 result;
    result = CalcDirLight(dirLight, norm, viewDir);
    
    //FragColor = vec4(texture(skybox, R).rgb, 1.0);//环境反射
    
    FragColor = result;//正常渲染
    
}

vec4 CalcDirLight(DirLight light, vec3 normal, vec3 viewDir)
{
    
    float ratio = 1.00 / 1.5;
    vec3 I = normalize(FragPos - viewPos);
    vec3 R = refract(I, normalize(Normal), ratio);
    vec3 lightDir = normalize(-light.direction);
    float diff = max(dot(normal, lightDir), 0.0);
    vec3 reflectDir = reflect(-lightDir, normal);
    float spec = pow(max(dot(viewDir, reflectDir), 0.0), 8.0);
    vec3 ambient = light.ambient * vec3(texture(texture_diffuse1, TexCoords));
    vec3 diffuse = light.diffuse * diff * vec3(texture(texture_diffuse1, TexCoords));
    vec3 specular = light.specular * spec * vec3(texture(texture_specular1, TexCoords));
    float aplha = texture(texture_diffuse1, TexCoords).a;
    return vec4((ambient + diffuse + specular ),aplha);
}