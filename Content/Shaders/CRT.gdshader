// Port of CRT_Shader.fx (Timothy Lottes' CRT shader, PD): scanlines, shadow mask, warp and bloom.
shader_type canvas_item;

uniform sampler2D screen : hint_screen_texture, filter_nearest;

uniform float hardScan = -8.0;
uniform float hardPix = -3.0;
uniform float warpX = 0.031;
uniform float warpY = 0.041;
uniform float maskDark = 0.5;
uniform float maskLight = 1.5;
uniform float scaleInLinearGamma = 0.0;
uniform float shadowMask = 3.0;
uniform float brightboost = 1.0;
uniform float hardBloomScan = 0.0;
uniform float hardBloomPix = 0.0;
uniform float bloomAmount = 0.15;
uniform float shape = 2.0;

float to_linear1(float c) {
	if (scaleInLinearGamma == 0.0) return c;
	return (c <= 0.04045) ? c / 12.92 : pow((c + 0.055) / 1.055, 2.4);
}
vec3 to_linear(vec3 c) {
	return vec3(to_linear1(c.r), to_linear1(c.g), to_linear1(c.b));
}
float to_srgb1(float c) {
	if (scaleInLinearGamma == 0.0) return c;
	return (c < 0.0031308) ? c * 12.92 : 1.055 * pow(c, 0.41666) - 0.055;
}
vec3 to_srgb(vec3 c) {
	return vec3(to_srgb1(c.r), to_srgb1(c.g), to_srgb1(c.b));
}

// Nearest emulated sample given floating point position and texel offset.
vec3 fetch(vec2 pos, vec2 off, vec2 ts) {
	pos = (floor(pos * ts + off) + vec2(0.5)) / ts;
	return to_linear(brightboost * texture(screen, pos).rgb);
}

// Distance in emulated pixels to nearest texel.
vec2 dist(vec2 pos, vec2 ts) {
	pos = pos * ts;
	return -(fract(pos) - vec2(0.5));
}

// 1D Gaussian.
float gaus(float pos, float scale) {
	return exp2(scale * pow(abs(pos), shape));
}

vec3 horz3(vec2 pos, float off, vec2 ts) {
	vec3 b = fetch(pos, vec2(-1.0, off), ts);
	vec3 c = fetch(pos, vec2(0.0, off), ts);
	vec3 d = fetch(pos, vec2(1.0, off), ts);
	float dst = dist(pos, ts).x;
	float wb = gaus(dst - 1.0, hardPix);
	float wc = gaus(dst + 0.0, hardPix);
	float wd = gaus(dst + 1.0, hardPix);
	return (b * wb + c * wc + d * wd) / (wb + wc + wd);
}

vec3 horz5(vec2 pos, float off, vec2 ts) {
	vec3 a = fetch(pos, vec2(-2.0, off), ts);
	vec3 b = fetch(pos, vec2(-1.0, off), ts);
	vec3 c = fetch(pos, vec2(0.0, off), ts);
	vec3 d = fetch(pos, vec2(1.0, off), ts);
	vec3 e = fetch(pos, vec2(2.0, off), ts);
	float dst = dist(pos, ts).x;
	float wa = gaus(dst - 2.0, hardPix);
	float wb = gaus(dst - 1.0, hardPix);
	float wc = gaus(dst + 0.0, hardPix);
	float wd = gaus(dst + 1.0, hardPix);
	float we = gaus(dst + 2.0, hardPix);
	return (a * wa + b * wb + c * wc + d * wd + e * we) / (wa + wb + wc + wd + we);
}

vec3 horz7(vec2 pos, float off, vec2 ts) {
	vec3 a = fetch(pos, vec2(-3.0, off), ts);
	vec3 b = fetch(pos, vec2(-2.0, off), ts);
	vec3 c = fetch(pos, vec2(-1.0, off), ts);
	vec3 d = fetch(pos, vec2(0.0, off), ts);
	vec3 e = fetch(pos, vec2(1.0, off), ts);
	vec3 f = fetch(pos, vec2(2.0, off), ts);
	vec3 g = fetch(pos, vec2(3.0, off), ts);
	float dst = dist(pos, ts).x;
	float wa = gaus(dst - 3.0, hardBloomPix);
	float wb = gaus(dst - 2.0, hardBloomPix);
	float wc = gaus(dst - 1.0, hardBloomPix);
	float wd = gaus(dst + 0.0, hardBloomPix);
	float we = gaus(dst + 1.0, hardBloomPix);
	float wf = gaus(dst + 2.0, hardBloomPix);
	float wg = gaus(dst + 3.0, hardBloomPix);
	return (a * wa + b * wb + c * wc + d * wd + e * we + f * wf + g * wg) / (wa + wb + wc + wd + we + wf + wg);
}

float scan(vec2 pos, float off, vec2 ts) {
	return gaus(dist(pos, ts).y + off, hardScan);
}

float bloom_scan(vec2 pos, float off, vec2 ts) {
	return gaus(dist(pos, ts).y + off, hardBloomScan);
}

// Allow nearest three lines to affect pixel.
vec3 tri(vec2 pos, vec2 ts) {
	vec3 a = horz3(pos, -1.0, ts);
	vec3 b = horz5(pos, 0.0, ts);
	vec3 c = horz3(pos, 1.0, ts);
	return a * scan(pos, -1.0, ts) + b * scan(pos, 0.0, ts) + c * scan(pos, 1.0, ts);
}

// Small bloom.
vec3 bloom(vec2 pos, vec2 ts) {
	vec3 a = horz5(pos, -2.0, ts);
	vec3 b = horz7(pos, -1.0, ts);
	vec3 c = horz7(pos, 0.0, ts);
	vec3 d = horz7(pos, 1.0, ts);
	vec3 e = horz5(pos, 2.0, ts);
	return a * bloom_scan(pos, -2.0, ts) + b * bloom_scan(pos, -1.0, ts) + c * bloom_scan(pos, 0.0, ts)
		+ d * bloom_scan(pos, 1.0, ts) + e * bloom_scan(pos, 2.0, ts);
}

// Distortion of scanlines, and end of screen alpha.
vec2 warp(vec2 pos) {
	pos = pos * 2.0 - 1.0;
	pos *= vec2(1.0 + (pos.y * pos.y) * warpX, 1.0 + (pos.x * pos.x) * warpY);
	return pos * 0.5 + 0.5;
}

vec3 rgb_mask(float x, vec3 mask) {
	if (x < 0.333) mask.r = maskLight;
	else if (x < 0.666) mask.g = maskLight;
	else mask.b = maskLight;
	return mask;
}

// Shadow mask.
vec3 mask(vec2 pos) {
	vec3 m = vec3(maskDark);
	if (shadowMask == 1.0) {
		// Very compressed TV style shadow mask.
		float mask_line = maskLight;
		float odd = fract(pos.x / 6.0) < 0.5 ? 1.0 : 0.0;
		if (fract((pos.y + odd) / 2.0) < 0.5) mask_line = maskDark;
		m = rgb_mask(fract(pos.x / 3.0), m) * mask_line;
	} else if (shadowMask == 2.0) {
		// Aperture-grille.
		m = rgb_mask(fract(pos.x / 3.0), m);
	} else if (shadowMask == 3.0) {
		// Stretched VGA style shadow mask (same as prior shaders).
		m = rgb_mask(fract((pos.x + pos.y * 3.0) / 6.0), m);
	} else if (shadowMask == 4.0) {
		// VGA style shadow mask.
		pos = floor(pos * vec2(1.0, 0.5));
		m = rgb_mask(fract((pos.x + pos.y * 3.0) / 6.0), m);
	}
	return m;
}

void fragment() {
	// The game renders at the viewport size, so texture, video and output sizes are all the screen size.
	vec2 ts = 1.0 / SCREEN_PIXEL_SIZE;
	vec2 pos = warp(SCREEN_UV);
	vec3 color = tri(pos, ts);
	color += bloom(pos, ts) * bloomAmount;
	if (shadowMask != 0.0) {
		color *= mask(floor(SCREEN_UV * ts) + vec2(0.5));
	}
	COLOR = vec4(to_srgb(color), 1.0);
}
