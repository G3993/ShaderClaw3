/*{
  "DESCRIPTION": "Wash Stipple Veil - three surfaces sharing one flow: a soft stained colour wash with specks and drips, stippled contour bands of dots, and a pale brushed veil with broken gaps",
  "CREDIT": "Gelso / ShaderClaw",
  "ISFVSN": "2",
  "CATEGORIES": ["Generator"],
  "INPUTS": [
    { "NAME": "speed",   "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "wash",    "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "stipple", "TYPE": "float", "DEFAULT": 0.5,  "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "veil",    "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "flow",    "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "dotsize", "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.4, "MAX": 3.0 },
    { "NAME": "grain",   "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.3 },
    { "NAME": "seed",    "TYPE": "float", "DEFAULT": 4.0,  "MIN": 0.0, "MAX": 50.0 }
  ]
}*/

const vec3 CORAL = vec3(0.95, 0.35, 0.25);
const vec3 RED   = vec3(0.88, 0.20, 0.20);
const vec3 MAUVE = vec3(0.62, 0.35, 0.60);
const vec3 BLUSH = vec3(0.93, 0.68, 0.70);
const vec3 SLATE = vec3(0.35, 0.50, 0.50);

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

// the flow all three layers share
vec2 wp(vec2 p) {
    p += flow * 0.35 * (vec2(vn(p * 1.3 + gT * 0.05), vn(p * 1.3 + 7.0 - gT * 0.04)) - 0.5);
    p += flow * 0.15 * (vec2(vn(p * 3.1 + 3.0), vn(p * 3.1 + 11.0 + gT * 0.06)) - 0.5);
    return p;
}

// contour field for the stippled bands
float fld(vec2 p) {
    vec2 q = wp(p);
    return vn(q * 2.2 + seed) + 0.35 * vn(q * 5.0 + 4.0);
}

// where the stipple layer is present
float mk(vec2 p) {
    float thr = 1.0 - stipple;
    return smoothstep(thr - 0.1, thr + 0.1, vn(p * 1.1 + seed * 2.0 + gT * 0.02));
}

vec3 spal(float i) {
    i = mod(i, 7.0);
    return i < 1.0 ? vec3(0.78, 0.25, 0.15) : i < 2.0 ? vec3(0.88, 0.65, 0.15)
         : i < 3.0 ? vec3(0.58, 0.48, 0.78) : i < 4.0 ? vec3(0.25, 0.52, 0.65)
         : i < 5.0 ? vec3(0.96, 0.95, 0.92) : i < 6.0 ? vec3(0.85, 0.50, 0.60)
         : vec3(0.50, 0.18, 0.10);
}

void main() {
    vec2 R = RENDERSIZE;
    vec2 uv = isf_FragNormCoord;
    float asp = R.x / R.y;
    vec2 p = vec2(uv.x * asp, uv.y);
    gT = TIME * speed;
    vec2 q = wp(p);

    // 1. stained wash: soft blooms of colour bleeding into each other
    vec3 c = mix(CORAL, RED, smoothstep(0.3, 0.7, vn(q * 1.5 + 20.0 - gT * 0.03)));
    c = mix(c, MAUVE, smoothstep(0.55, 0.75, vn(q * 0.9 + seed * 4.0)));
    c = mix(c, BLUSH, smoothstep(0.60, 0.85, vn(q * 0.7 + 40.0)));
    c = mix(c, SLATE, smoothstep(0.72, 0.90, vn(q * 0.8 + 60.0)));
    c = mix(CORAL, c, wash);
    // specks
    vec2 sg = p * 14.0;
    vec2 si = floor(sg);
    float sh = hash(si.x + si.y * 57.0 + seed);
    vec2 sc = vec2(hash(sh * 91.0), hash(sh * 53.0)) * 0.6 + 0.2;
    float sd = length(fract(sg) - sc);
    c = mix(c, sh > 0.85 ? vec3(1.0, 0.95, 0.9) : vec3(1.0, 0.75, 0.25),
            step(0.6, sh) * wash * exp(-sd * sd * 500.0) * (0.6 + 0.4 * sin(gT * 0.8 + sh * 40.0)));
    // drips
    for (int i = 0; i < 2; i++) {
        float f = float(i) * 9.3 + seed;
        float dx = (0.2 + 0.6 * hash(f)) * asp + 0.08 * sin(p.y * 4.0 + f) + 0.03 * sin(p.y * 11.0 + gT * 0.2 + f);
        float y0 = 0.25 + 0.3 * hash(f + 1.0);
        float m = smoothstep(y0, y0 + 0.05, p.y) * smoothstep(y0 + 0.5, y0 + 0.4, p.y);
        c = mix(c, i == 0 ? vec3(0.80, 0.92, 0.75) : vec3(0.55, 0.10, 0.10),
                0.8 * wash * m * (1.0 - smoothstep(0.004, 0.014, abs(p.x - dx))));
    }

    // 2. stipple: dots on a jittered grid, each coloured by the contour band under its centre
    float D = 90.0 / dotsize;
    vec2 g = p * D;
    vec2 ig = floor(g), fg = fract(g);
    float md = 9.0;
    vec2 mc = vec2(0.5);
    for (int j = -1; j <= 1; j++) {
        for (int i = -1; i <= 1; i++) {
            vec2 o = vec2(float(i), float(j));
            float idh = dot(ig + o, vec2(1.0, 57.0)) + seed;
            vec2 ctr = o + 0.5 + 0.45 * (vec2(hash(idh), hash(idh + 0.5)) - 0.5);
            vec2 dv = fg - ctr;
            float dd = dot(dv, dv);
            if (dd < md) { md = dd; mc = ctr; }
        }
    }
    vec2 cpos = (ig + mc) / D;
    float band = floor(fld(cpos) * 7.0 + gT * 0.05);
    float dotm = 1.0 - smoothstep(0.34, 0.42, sqrt(md));
    c = mix(c, vec3(0.30, 0.12, 0.08), 0.9 * smoothstep(0.45, 0.6, mk(p)));
    c = mix(c, spal(band) * (0.9 + 0.2 * hash(band + cpos.x * 31.0)), dotm * step(0.5, mk(cpos)));

    // 3. veil: pale brushed paint with broken gaps that let the layers below show
    float thr2 = 1.0 - veil;
    float m2 = smoothstep(thr2 - 0.12, thr2 + 0.12, vn(p * 0.9 + seed * 5.0 - gT * 0.015));
    float v = vn(q * 3.2 + 70.0) + 0.5 * vn(q * 7.0 + 80.0);
    float paint = smoothstep(0.5, 0.62, v);
    vec2 bp = vec2(0.825 * p.x - 0.565 * p.y, 0.565 * p.x + 0.825 * p.y);
    float brush = vn(bp * vec2(70.0, 7.0));
    vec3 vc = mix(vec3(0.985, 0.975, 0.90), vec3(0.97, 0.88, 0.45), paint * (0.85 + 0.15 * brush));
    c = mix(c, vc, m2 * mix(0.55, 0.95, paint));

    c += (hash(gl_FragCoord.x + gl_FragCoord.y * 311.0) - 0.5) * grain;
    gl_FragColor = vec4(clamp(c, 0.0, 1.0), 1.0);
}
