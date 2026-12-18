// Port of Glitch_Shader.fx: chromatic split, jitter and rolling scanlines over the whole screen.
shader_type canvas_item;

uniform sampler2D screen : hint_screen_texture, filter_nearest;

float rand(vec2 uv) {
	return fract(sin(dot(uv, vec2(12.9898, 78.233))) * 43758.5453);
}

vec2 distort(vec2 uv) {
	float amount = 0.005 * sin(TIME * 2.0 + uv.y * 10.0);
	uv.x += amount * (rand(uv + TIME) - 0.5);
	return uv;
}

void fragment() {
	vec2 texture_size = 1.0 / SCREEN_PIXEL_SIZE;
	vec2 d = distort(SCREEN_UV);
	vec3 color;
	color.r = texture(screen, d + vec2(0.005, 0.0)).r;
	color.g = texture(screen, d).g;
	color.b = texture(screen, d - vec2(0.005, 0.0)).b;

	// Add scanlines
	float scanline = sin(SCREEN_UV.y * texture_size.y * 0.5 + TIME * 10.0) * 0.1;
	color *= 1.0 - scanline;
	COLOR = vec4(color, 1.0);
}
