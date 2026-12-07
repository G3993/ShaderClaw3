/*{
  "DESCRIPTION": "Signal Collage v3 - posterized warped fields, outlined and extruded planes, hatch patches, faceted dry-brush shards, arc bands, ball-ended rods, op-art forms, glitch slices and routing lines",
  "CREDIT": "Gelso / ShaderClaw",
  "ISFVSN": "2",
  "CATEGORIES": ["Generator"],
  "INPUTS": [
    { "NAME": "speed",    "TYPE": "float", "DEFAULT": 1.5,  "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "energy",   "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "warp",     "TYPE": "float", "DEFAULT": 1.2,  "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "contrast", "TYPE": "float", "DEFAULT": 1.25, "MIN": 0.5, "MAX": 2.0 },
    { "NAME": "shards",   "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "grain",    "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.3 },
    { "NAME": "seed",     "TYPE": "float", "DEFAULT": 4.0,  "MIN": 0.0, "MAX": 50.0 }
  ]
}*/

const vec3 COBALT = vec3(0.05, 0.15, 0.95);
const vec3 LIME   = vec3(0.75, 1.00, 0.10);
const vec3 PINK   = vec3(1.00, 0.20, 0.60);
const vec3 ORANGE = vec3(1.00, 0.42, 0.05);
const vec3 CYAN   = vec3(0.20, 0.90, 0.80);
const vec3 YELLOW = vec3(1.00, 0.85, 0.10);
const vec3 PERI   = vec3(0.55, 0.62, 0.95);
const vec3 OLIVE  = vec3(0.42, 0.47, 0.38);
const vec3 INK    = vec3(0.04, 0.03, 0.06);
const vec3 PAPER  = vec3(0.98, 0.97, 0.94);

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

vec3 pal(float k) {
    k *= 10.0;
    return k < 1.0 ? COBALT : k < 2.0 ? LIME : k < 3.0 ? PINK : k < 4.0 ? INK
         : k < 5.0 ? ORANGE : k < 6.0 ? CYAN : k < 7.0 ? YELLOW : k < 8.0 ? PERI
         : k < 9.0 ? OLIVE : PAPER;
}

float box(vec2 p, vec2 c, vec2 h) { vec2 d = abs(p - c) - h; return max(d.x, d.y); }

float seg(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
    return length(pa - ba * h);
}

// metaball field: >1 is inside the form
float fld(vec2 p, vec2 c, float off, float t, float r) {
    float s = 0.0;
    for (int i = 0; i < 5; i++) {
        float f = float(i) * 2.3 + off;
        vec2 b = c + 0.16 * vec2(sin(t * 0.31 + f * 1.7), cos(t * 0.23 + f * 2.9)) * (0.5 + hash(f));
        vec2 d = p - b;
        s += r * r / (dot(d, d) + 1e-4);
    }
    return s;
}

float route(float x, float y0, float x0, float A) {
    return y0 + A * smoothstep(x0 - 0.04, x0 + 0.04, x);
}

void main() {
    vec2 R = RENDERSIZE;
    vec2 uv = isf_FragNormCoord;
    float asp = R.x / R.y;
    vec2 p = vec2(uv.x * asp, uv.y);
    float t = TIME * speed;
    float px = 1.5 / R.y;

    // glitch slices
    float row = floor(uv.y * 24.0);
    float tick = floor(t * 2.0);
    float gz = step(1.0 - 0.2 * energy, hash(row + tick * 7.0 + seed));
    p.x += (hash(row * 3.0 + tick) - 0.5) * 0.25 * gz;

    // warped, posterized color fields with ink contours
    vec2 q = p * 1.6;
    q += warp * vec2(vn(q * 1.3 + t * 0.15), vn(q * 1.3 + 7.0 - t * 0.12));
    q += warp * 0.5 * vec2(vn(q * 3.0 + 3.0), vn(q * 3.0 + 11.0 + t * 0.1));
    float n = vn(q + seed) * 7.0;
    vec3 c = pal(hash(floor(n) + seed * 0.3));
    c = mix(INK, c, smoothstep(0.0, 0.05, fract(n)));

    // planes: difference, scribble hatch, or flat; all ink-outlined, some extruded
    for (int i = 0; i < 10; i++) {
        float f = float(i) + seed * 1.7;
        vec2 ctr = vec2(hash(f + 0.1) * asp, hash(f + 0.2));
        ctr += 0.1 * vec2(sin(t * 0.3 + f * 2.0), cos(t * 0.25 + f));
        vec2 h = vec2(0.08 + 0.3 * hash(f + 0.3), 0.04 + 0.22 * hash(f + 0.4));
        vec2 s = p;
        s.x += (hash(f + 0.5) - 0.5) * 0.7 * (p.y - ctr.y) * step(0.5, hash(f + 0.6));
        float bd = box(s, ctr, h);
        float a = 1.0 - smoothstep(-px, px, bd);
        vec3 pc = pal(hash(f + 0.8));
        float mode = hash(f + 0.9);
        float sd = box(s - vec2(0.03, -0.03), ctr, h);
        c = mix(c, INK, step(0.8, mode) * (1.0 - smoothstep(-px, px, sd)));
        float hatch = step(0.5, fract((s.x + s.y * 0.6) * 70.0)) * step(0.35, vn(s * vec2(50.0, 180.0) + f));
        vec3 outc = mode < 0.35 ? abs(c - pc) : mode < 0.55 ? mix(PAPER, INK, hatch) : pc;
        c = mix(c, outc, a);
        c = mix(c, INK, 1.0 - smoothstep(px, px * 2.0, abs(bd)));
    }

    // arc bands
    for (int i = 0; i < 2; i++) {
        float f = float(i) * 6.1 + seed + 80.0;
        vec2 cc = vec2((0.2 + 0.6 * hash(f)) * asp, 0.3 + 0.4 * hash(f + 1.0));
        float R0 = 0.2 + 0.25 * hash(f + 2.0) + 0.03 * sin(t * 0.4 + f);
        float d = abs(length(p - cc) - R0) - 0.022;
        float side = hash(f + 3.0) < 0.5 ? step(p.x, cc.x) : step(cc.y, p.y);
        c = mix(c, INK, side * (1.0 - smoothstep(px * 1.5, px * 2.5, d)));
        c = mix(c, i == 0 ? COBALT : ORANGE, side * (1.0 - smoothstep(-px, 0.0, d)));
    }

    // faceted shards with dry-brush tips
    for (int i = 0; i < 6; i++) {
        float f = float(i) * 4.3 + seed + 60.0;
        float bx = (0.1 + 0.8 * hash(f)) * asp;
        float up = step(0.35, hash(f + 1.0));
        float by = mix(1.0 - 0.3 * hash(f + 6.0), 0.3 * hash(f + 6.0), up);
        float len = (0.45 + 0.5 * hash(f + 2.0)) * shards * (0.85 + 0.15 * energy * sin(t * 0.7 + f));
        float ay = by + (up * 2.0 - 1.0) * max(len, 1e-3);
        float ax = bx + (hash(f + 3.0) - 0.5) * 0.3 + 0.04 * sin(t * 0.4 + f);
        float hw = 0.03 + 0.07 * hash(f + 4.0);
        float tt = (p.y - by) / (ay - by);
        float cxm = mix(bx, ax, tt);
        float d = abs(p.x - cxm) - hw * (1.0 - tt);
        float inr = step(0.0, tt) * step(tt, 1.0) * step(0.01, shards);
        float fill = inr * (1.0 - smoothstep(-px, px, d));
        float line = inr * (1.0 - smoothstep(px * 1.5, px * 3.0, abs(d)));
        vec3 pc = pal(hash(f + 5.0));
        pc = mix(pc, mix(pc, PAPER, 0.55), step(p.x, cxm));
        float brush = step(0.3, vn(vec2(p.x * 120.0, p.y * 6.0 + f)) + 1.2 * (1.0 - tt));
        c = mix(c, pc, fill * brush);
        c = mix(c, INK, line);
    }

    float r = 0.08 * (0.8 + 0.5 * energy);

    // pink form with heavy ink contour
    float s1 = fld(p, vec2(asp * 0.25, 0.5), 1.0 + seed, t, r);
    c = mix(c, INK, smoothstep(1.0, 1.04, s1));
    c = mix(c, PINK, smoothstep(1.35, 1.39, s1));
    c = mix(c, YELLOW, smoothstep(2.6, 2.64, s1));

    // op-art form
    float s2 = fld(p, vec2(asp * 0.72, 0.55), 7.0 + seed, t * 0.8, r * 1.15);
    vec2 w = p * 6.0 + 2.5 * vec2(vn(p * 3.0 + t * 0.1), vn(p * 3.0 + 9.0 - t * 0.07));
    float strands = smoothstep(-0.1, 0.1, sin((w.x + w.y * 0.4) * 14.0));
    c = mix(c, INK, smoothstep(1.0, 1.04, s2));
    c = mix(c, mix(PAPER, INK, strands), smoothstep(1.12, 1.16, s2));

    // ball-ended rods
    for (int i = 0; i < 3; i++) {
        float f = float(i) * 7.9 + seed + 100.0;
        vec2 a = vec2((0.15 + 0.7 * hash(f)) * asp, 0.15 + 0.7 * hash(f + 1.0));
        float ang = hash(f + 2.0) * 6.2832 + 0.25 * sin(t * 0.5 + f);
        vec2 b = a + (0.35 + 0.3 * hash(f + 3.0)) * vec2(cos(ang), sin(ang));
        float d = min(seg(p, a, b) - 0.011, length(p - a) - 0.038 * (0.8 + 0.3 * energy));
        c = mix(c, INK, 1.0 - smoothstep(-px, px, d));
    }

    // thin routing lines
    for (int i = 0; i < 5; i++) {
        float f = float(i) * 3.7 + seed + 40.0;
        float y0 = 0.1 + 0.8 * hash(f + 1.0);
        float x0 = (0.2 + 0.6 * hash(f + 2.0)) * asp + 0.08 * sin(t * 0.3 + f);
        float A = (hash(f + 3.0) - 0.5) * 0.7;
        float fy = route(p.x, y0, x0, A);
        float df = (route(p.x + 0.002, y0, x0, A) - fy) / 0.002;
        float d = abs(p.y - fy) / sqrt(1.0 + df * df);
        c = mix(c, PAPER, 1.0 - smoothstep(px * 0.8, px * 1.8, d));
    }

    // push saturation and contrast
    float l = dot(c, vec3(0.299, 0.587, 0.114));
    c = mix(vec3(l), c, 1.25);
    c = (c - 0.5) * contrast + 0.5;

    c += (hash(gl_FragCoord.x + gl_FragCoord.y * 311.0) - 0.5) * grain;
    gl_FragColor = vec4(clamp(c, 0.0, 1.0), 1.0);
}
