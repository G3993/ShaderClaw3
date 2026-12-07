/*{
  "DESCRIPTION": "Bead Flow - a folded liquid surface carpeted with glossy beads, pushed around by vortices, turbulence and gravity, with parallax depth, shadows and specular lighting",
  "CREDIT": "Gelso / ShaderClaw",
  "ISFVSN": "2",
  "CATEGORIES": ["Generator"],
  "INPUTS": [
    { "NAME": "speed",   "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "swirl",   "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "turb",    "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "gravity", "TYPE": "float", "DEFAULT": 0.5,  "MIN": -2.0, "MAX": 2.0 },
    { "NAME": "size",    "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.4, "MAX": 3.0 },
    { "NAME": "depth",   "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "gloss",   "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "energy",  "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "seed",    "TYPE": "float", "DEFAULT": 3.0,  "MIN": 0.0, "MAX": 50.0 }
  ]
}*/

float gT;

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

mat2 rot(float a) { float c = cos(a), s = sin(a); return mat2(c, -s, s, c); }

// the forces: three roaming vortices, two octaves of turbulence, and a gravity drift.
// returns the coordinate the fluid at p has been carried from
vec2 warp(vec2 p) {
    for (int i = 0; i < 3; i++) {
        float f = float(i) * 4.1 + seed;
        vec2 c = vec2(0.5 + 0.45 * sin(gT * 0.11 + f * 2.0), 0.5 + 0.4 * cos(gT * 0.09 + f * 3.1));
        vec2 d = p - c;
        float a = swirl * exp(-dot(d, d) * 6.0) * (2.0 + sin(gT * 0.3 + f)) * (i == 1 ? -1.0 : 1.0);
        p = c + rot(a) * d;
    }
    p += turb * 0.5 * (vec2(vn(p * 1.5 + gT * 0.10), vn(p * 1.5 + 7.0 - gT * 0.12)) - 0.5);
    p += turb * 0.2 * (vec2(vn(p * 4.0 + gT * 0.2), vn(p * 4.0 + 3.0 - gT * 0.17)) - 0.5);
    p.y += gravity * gT * 0.05;
    return p;
}

// surface height in fluid space: soft swells plus sharp folds
float height(vec2 q) {
    float fold = 1.0 - abs(2.0 * vn(q * 2.6 + seed) - 1.0);
    return 0.6 * vn(q * 1.2 + seed * 2.0) + 0.3 * fold + 0.1 * vn(q * 6.0);
}

vec3 swatch(float i) {
    i = mod(i, 6.0);
    return i < 1.0 ? vec3(0.25, 0.15, 0.90) : i < 2.0 ? vec3(0.95, 0.70, 0.30)
         : i < 3.0 ? vec3(0.72, 0.70, 0.95) : i < 4.0 ? vec3(0.10, 0.80, 0.75)
         : i < 5.0 ? vec3(0.30, 0.85, 0.35) : vec3(0.90, 0.15, 0.55);
}

vec3 pal(float x) {
    x *= 6.0;
    return mix(swatch(floor(x)), swatch(floor(x) + 1.0), smoothstep(0.35, 0.65, fract(x)));
}

void main() {
    vec2 R = RENDERSIZE;
    vec2 uv = isf_FragNormCoord;
    float asp = R.x / R.y;
    vec2 p = vec2(uv.x * asp, uv.y);
    gT = TIME * speed;

    // parallax: high ground leans toward the viewer
    float h0 = height(warp(p));
    vec2 p2 = p + depth * 0.08 * (h0 - 0.5) * vec2(0.3, 1.0);
    vec2 q = warp(p2);
    float h = height(q);

    // slope of the liquid surface, and a shadow probe toward the light
    vec2 e = vec2(0.004, 0.0);
    vec2 grad = vec2(height(warp(p2 + e.xy)) - h, height(warp(p2 + e.yx)) - h) / e.x;
    vec3 L = normalize(vec3(-0.4 + 0.2 * sin(gT * 0.2), 0.6, 0.7));
    float hl = height(warp(p2 + L.xy * 0.04));
    float shadow = mix(1.0, smoothstep(-0.03, 0.08, h - hl + 0.03), min(depth, 1.0));

    // beads ride in fluid space, so the forces carry and shear them.
    // two bead scales, chosen by region
    float region = vn(q * 0.8 + seed * 3.0) * 1.3 + 0.35 * vn(q * 2.2 + 5.0);
    float dens = mix(60.0, 26.0, step(0.9, region)) / size;
    vec2 g = q * dens;
    vec2 ig = floor(g), fg = fract(g);
    float md = 9.0, mid = 0.0;
    vec2 mdv = vec2(0.0);
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 o = vec2(float(i), float(j));
            float idh = dot(ig + o, vec2(1.0, 57.0)) + seed;
            vec2 ctr = o + 0.5 + 0.3 * (vec2(hash(idh), hash(idh + 0.5)) - 0.5);
            vec2 dv = fg - ctr;
            float dd = dot(dv, dv);
            if (dd < md) { md = dd; mdv = dv; mid = idh; }
        }
    }
    float rb = 0.48 * (0.75 + 0.25 * hash(mid + 2.0)) * (1.0 + 0.08 * energy * sin(gT * 2.0 + mid));
    float z = sqrt(max(1.0 - md / (rb * rb), 0.0));

    // normal: bead dome on top of the liquid slope
    vec3 N = normalize(vec3(mdv / rb * 0.9 - grad * depth * 0.35, max(z, 0.05)));
    float diff = max(dot(N, L), 0.0);
    float spec = pow(max(dot(reflect(-L, N), vec3(0.0, 0.0, 1.0)), 0.0), 40.0) * gloss;

    // colour: flowing regions, with stray accent beads
    vec3 base = pal(region * 0.8 + h * 0.25);
    float bh = hash(mid + 7.0);
    vec3 col = bh < 0.15 ? pal(bh * 9.0 + region) : base * (0.75 + 0.5 * hash(mid + 9.0));

    vec3 c = col * (0.12 + 0.95 * diff * shadow) + spec * shadow * vec3(1.0, 0.97, 0.92);
    c *= smoothstep(0.0, 0.3, z);                              // dark gaps between beads
    c *= mix(1.0, smoothstep(0.22, 0.5, h), min(depth, 1.0));  // crevices fall into black
    c += 0.06 * col * pow(1.0 - z, 2.0) * step(0.01, z);       // faint rim glow

    gl_FragColor = vec4(clamp(c, 0.0, 1.0), 1.0);
}
