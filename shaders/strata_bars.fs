/*{
  "DESCRIPTION": "Strata Bars - vertical felt-like columns with stacked color bands that rise and fall like a slow equalizer",
  "CREDIT": "Gelso / ShaderClaw",
  "ISFVSN": "2",
  "CATEGORIES": ["Generator"],
  "INPUTS": [
    { "NAME": "columns", "TYPE": "float", "DEFAULT": 46.0, "MIN": 8.0, "MAX": 140.0 },
    { "NAME": "speed",   "TYPE": "float", "DEFAULT": 0.6,  "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "energy",  "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gap",     "TYPE": "float", "DEFAULT": 0.12, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "grain",   "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.3 },
    { "NAME": "seed",    "TYPE": "float", "DEFAULT": 3.0,  "MIN": 0.0, "MAX": 50.0 }
  ]
}*/

const vec3 BLACK = vec3(0.13, 0.13, 0.15);
const vec3 AMBER = vec3(0.96, 0.65, 0.12);
const vec3 OCHRE = vec3(0.85, 0.60, 0.15);
const vec3 RED   = vec3(0.93, 0.33, 0.22);
const vec3 PINK  = vec3(0.96, 0.72, 0.76);
const vec3 CREAM = vec3(0.95, 0.84, 0.52);
const vec3 MINT  = vec3(0.66, 0.93, 0.70);
const vec3 GREEN = vec3(0.16, 0.60, 0.38);
const vec3 WHITE = vec3(0.93, 0.93, 0.92);

float hash(float n) { return fract(sin(n * 127.1) * 43758.5453); }

float vn(vec2 p) {
    vec2 i = floor(p), f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    float a = hash(i.x + i.y * 57.0);
    float b = hash(i.x + 1.0 + i.y * 57.0);
    float c = hash(i.x + (i.y + 1.0) * 57.0);
    float d = hash(i.x + 1.0 + (i.y + 1.0) * 57.0);
    return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

// per-column value that drifts smoothly in time; k picks an independent channel
float jit(float id, float k, float t) {
    return vn(vec2(id * 13.7 + k * 31.0 + seed, t * (0.2 + 0.05 * k) + k * 7.0));
}

void main() {
    vec2 uv = isf_FragNormCoord;
    vec2 frag = gl_FragCoord.xy;
    float t = TIME * speed;

    float id = floor(uv.x * columns);
    float fx = fract(uv.x * columns);
    float u  = id / columns;

    // slow, wide fields: ridge shapes the dark base, region picks the backdrop
    float ridge  = vn(vec2(u * 4.0 + seed, t * 0.12));
    float region = vn(vec2(u * 2.2 + seed * 3.1 + 5.0, t * 0.05));
    float warm   = smoothstep(0.3, 0.6, region);

    // stacked band tops, bottom to top
    float h0 = energy * (0.05 + 0.75 * ridge * ridge) * (0.35 + 0.9 * jit(id, 1.0, t));
    float h1 = h0 + energy * warm * (0.15 + 0.5 * jit(id, 2.0, t));
    float h2 = h1 + 0.22 * pow(jit(id, 3.0, t), 2.0);
    float h3 = h2 + 0.10 * jit(id, 4.0, t);

    // some columns hang a dark bar from the top
    float drip = 1.0 - step(0.72, hash(id * 3.3 + seed)) * (0.08 + 0.5 * jit(id, 5.0, t));

    float pick = hash(id * 7.7 + seed + 1.0);
    vec3 acc = pick < 0.45 ? RED : pick < 0.65 ? MINT : pick < 0.80 ? GREEN : OCHRE;

    vec3 sky = mix(WHITE, PINK, step(0.45, region));
    sky = mix(sky, MINT, step(region, 0.22));

    vec3 c = sky;
    float y = uv.y;
    if (y < h3) c = CREAM;
    if (y < h2) c = acc;
    if (y < h1) c = AMBER;
    if (y < h0) c = BLACK;
    if (y > drip) c = BLACK;

    // thin light seam between columns
    float g = gap * 0.5;
    c = mix(vec3(0.97), c, step(g, fx) * step(fx, 1.0 - g));

    // felt-like tooth
    c += (hash(frag.x + frag.y * 311.0) - 0.5) * grain;
    c *= 1.0 - 0.05 * vn(frag * 0.08);

    gl_FragColor = vec4(c, 1.0);
}
