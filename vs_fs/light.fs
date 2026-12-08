#version 330 core
out vec4 FragColor;

in vec2 TexCoord;

uniform sampler2D texture2;

void main()
{
    //add *texture(texture2,TexCoord)
    FragColor = texture(texture2,TexCoord);
}