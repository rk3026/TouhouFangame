// Port of MagicAura_Shader.fx: wavy distortion with a pulsing red/blue aura and vignette.
shader_type canvas_item;

uniform sampler2D screen : hint_screen_texture, filter_nearest;

vec2 distort(vec2 uv) {
	float strength = 0.01 * sin(TIME * 3.0 + uv.y * 15.0) * cos(TIME * 2.0 + uv.x * 10.0);
	uv.x += strength * sin(TIME + uv.y * 10.0);
	uv.y += strength * cos(TIME + uv.x * 10.0);
	return uv;
}

void fragment() {
	vec2 uv = SCREEN_UV;
	vec3 color = texture(screen, distort(uv)).rgb;

	// Add pulsating color aura
	float aura = sin(TIME * 2.0 + uv.y * 20.0) * 0.5 + 0.5;
	color.r += 0.2 * aura;
	color.b += 0.4 * (1.0 - aura);

	// Subtle radial gradient for magical effect
	color *= 1.0 - length(uv - 0.5) * 0.5;
	COLOR = vec4(color, 1.0);
}
