shader_type canvas_item;

uniform sampler2D mask : filter_nearest;
uniform vec2 mask_origin;
uniform vec2 mask_size;

varying vec2 world_position;

void vertex() {
	world_position = (MODEL_MATRIX * vec4(VERTEX, 0.0, 1.0)).xy;
}

void fragment() {
	vec2 uv = (world_position - mask_origin) / mask_size;
	bool inside = all(greaterThanEqual(uv, vec2(0.0))) && all(lessThan(uv, vec2(1.0)));
	float mask_alpha = inside ? texture(mask, uv).a : 0.0;
	if (mask_alpha <= 0.0) {
		discard;
	}
}
