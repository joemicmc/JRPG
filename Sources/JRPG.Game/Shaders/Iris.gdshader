shader_type canvas_item;

instance uniform float radius : hint_range(0.0, 1.0) = 0.0;
instance uniform float pixel_size = 8.0;

void fragment() {
	vec2 resolution = 1.0 / SCREEN_PIXEL_SIZE;
	vec2 aspect = vec2(resolution.x / resolution.y, 1.0);
	vec2 pixel_uv = (floor(SCREEN_UV * resolution / pixel_size) + 0.5) * pixel_size / resolution;
	float distance_to_centre = length((pixel_uv - vec2(0.5)) * aspect);
	float edge = radius * length(vec2(0.5) * aspect);
	COLOR = vec4(0.0, 0.0, 0.0, step(edge, distance_to_centre));
}
