struct VertexOutput {
    @builtin(position) position: vec4f,
    @location(0) tex_coord: vec2f,
}

struct EffectUniforms {
    resolution: vec2f,
    direction: vec2f,
    scalars: vec4f,
}

@group(0) @binding(0) var input_texture: texture_2d<f32>;
@group(0) @binding(1) var input_sampler: sampler;
@group(1) @binding(0) var<uniform> uniforms: EffectUniforms;

@fragment
fn fragment_main(input: VertexOutput) -> @location(0) vec4f {
    let texel_size = vec2f(1.0, 1.0) / uniforms.resolution;
    let sigma = uniforms.scalars.x;
    let step_size = uniforms.scalars.y;

    var color = vec4f(0.0, 0.0, 0.0, 0.0);
    var total_weight = 1.0;
    let center_color = textureSample(input_texture, input_sampler, input.tex_coord);
    color = vec4f(center_color.rgb * center_color.a, center_color.a);

    for (var index = 1; index <= 15; index = index + 1) {
        let first_position = f32(index * 2 - 1) * step_size;
        let second_position = f32(index * 2) * step_size;
        let first_weight = exp(-(first_position * first_position) / (2.0 * sigma * sigma));
        let second_weight = exp(-(second_position * second_position) / (2.0 * sigma * sigma));
        let pair_weight = first_weight + second_weight;
        if (pair_weight > 0.000001) {
            let pair_position =
                (first_position * first_weight + second_position * second_weight) / pair_weight;
            let offset = texel_size * uniforms.direction * pair_position;
            let positive_color = textureSample(input_texture, input_sampler, input.tex_coord + offset);
            let negative_color = textureSample(input_texture, input_sampler, input.tex_coord - offset);
            color += vec4f(positive_color.rgb * positive_color.a, positive_color.a) * pair_weight;
            color += vec4f(negative_color.rgb * negative_color.a, negative_color.a) * pair_weight;
            total_weight += 2.0 * pair_weight;
        }
    }

    let blurred = color / total_weight;
    if (blurred.a <= 0.00001) {
        return vec4f(0.0);
    }
    return vec4f(blurred.rgb / blurred.a, blurred.a);
}
