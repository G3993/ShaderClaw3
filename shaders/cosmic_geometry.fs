/*{
  "DESCRIPTION": "Cosmic Geometry - non-objective composition: a big disc with an orbiting sphere, a gradient wedge, disc clusters, crescents, haloed squares, rings, staff lines and small drifting marks on a pale or dark ground",
  "CREDIT": "Gelso / ShaderClaw",
  "ISFVSN": "2",
  "CATEGORIES": ["Generator"],
  "INPUTS": [
    { "NAME": "speed",  "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "energy", "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "dark",   "TYPE": "float", "DEFAULT": 0.0,  "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "count",  "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "grain",  "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.3 },
    { "NAME": "seed",   "TYPE": "float", "DEFAULT": 6.0,  "MIN": 0.0, "MAX": 50.0 }
  ]
}*/

const vec3 RED    = vec3(0.86, 0.13, 0.12);
const vec3 ORANGE = vec3(0.93, 0.55, 0.15);
const vec3 YELLOW = vec3(0.97, 0.85, 0.30);
const vec3 ROSE   = vec3(0.82, 0.50, 0.55);
const vec3 MAUVE  = vec3(0.60, 0.35, 0.60);
const vec3 SKY    = vec3(0.55, 0.68, 0.88);
const vec3 OCHRE  = vec3(0.60, 0.48, 0.30);
const vec3 GREEN  = vec3(0.20, 0.50, 0.30);
const vec3 CREAM  = vec3(0.94, 0.92, 0.85);
const vec3 PLUM   = vec3(0.25, 0.13, 0.22);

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

vec3 pal(float k) {
    k *= 8.0;
    return k < 1.0 ? ORANGE : k < 2.0 ? YELLOW : k < 3.0 ? ROSE : k < 4.0 ? MAUVE
         : k < 5.0 ? SKY : k < 6.0 ? OCHRE : k < 7.0 ? GREEN : CREAM;
}

float tri(vec2 p, vec2 a, vec2 b, vec2 c) {
    vec2 e0 = b - a, e1 = c - b, e2 = a - c;
    vec2 v0 = p - a, v1 = p - b, v2 = p - c;
    vec2 q0 = v0 - e0 * clamp(dot(v0, e0) / dot(e0, e0), 0.0, 1.0);
    vec2 q1 = v1 - e1 * clamp(dot(v1, e1) / dot(e1, e1), 0.0, 1.0);
    vec2 q2 = v2 - e2 * clamp(dot(v2, e2) / dot(e2, e2), 0.0, 1.0);
    float s = sign(e0.x * e2.y - e0.y * e2.x);
    vec2 d = min(min(vec2(dot(q0, q0), s * (v0.x * e0.y - v0.y * e0.x)),
                     vec2(dot(q1, q1), s * (v1.x * e1.y - v1.y * e1.x))),
                     vec2(dot(q2, q2), s * (v2.x * e2.y - v2.y * e2.x)));
    return -sqrt(d.x) * sign(d.y);
}

float seg(vec2 p, vec2 a, vec2 b) {
    vec2 pa = p - a, ba = b - a;
    return length(pa - ba * clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0));
}

// a flat disc lit like a small sphere
vec3 ball(vec3 col, vec2 q, float r) {
    return col * (0.55 + 0.6 * clamp(1.0 - length(q - vec2(-0.3, 0.3) * r) / (1.3 * r), 0.0, 1.0));
}

void main() {
    vec2 R = RENDERSIZE;
    vec2 uv = isf_FragNormCoord;
    float asp = R.x / R.y;
    vec2 p = vec2(uv.x * asp, uv.y);
    vec2 mid = vec2(asp * 0.5, 0.5);
    float t = TIME * speed;
    float px = 1.5 / R.y;
    float beat = 1.0 + 0.06 * energy * sin(t * 1.3);

    // ground: silvery with violet corners, or near black
    vec3 light = mix(vec3(0.88, 0.88, 0.87), vec3(0.30, 0.20, 0.42),
                     smoothstep(0.45, 1.0, length((p - mid) * vec2(1.0, 1.15)) + 0.2 * vn(p * 2.0 + seed)));
    vec3 c = mix(light, vec3(0.06, 0.055, 0.07), dark);
    vec3 ink = mix(vec3(0.10), CREAM, dark);

    // gradient wedge with a hairline outline
    float ang = hash(seed) * 6.2832 + 0.15 * sin(t * 0.2);
    vec2 va = mid + rot(ang) * vec2(-0.60, 0.25);
    vec2 vb = mid + rot(ang) * vec2(0.55, 0.40);
    vec2 vc = mid + rot(ang) * vec2(-0.10, -0.48);
    float d = tri(p, va, vb, vc);
    float g = clamp(dot(p - vc, normalize((va + vb) * 0.5 - vc)) / 0.7, 0.0, 1.0);
    vec3 wc = mix(vec3(0.08, 0.15, 0.45), mix(vec3(0.92), vec3(0.20, 0.20, 0.24), dark), smoothstep(0.0, 0.45, g));
    c = mix(c, wc, 0.92 * (1.0 - smoothstep(-px, px, d)));
    c = mix(c, ink, 1.0 - smoothstep(0.001, 0.001 + px, abs(d)));

    // staff of five thin parallel lines
    vec2 q = rot(-(hash(seed + 5.0) - 0.5) * 1.2) * (p - mid - vec2(0.05, 0.28));
    for (int i = 0; i < 5; i++) {
        float ld = abs(q.y - (float(i) - 2.0) * 0.014);
        c = mix(c, ink, 0.8 * step(abs(q.x), 0.35) * (1.0 - smoothstep(0.0008, 0.0008 + px, ld)));
    }

    // crescents
    for (int i = 0; i < 2; i++) {
        float f = float(i) * 13.1 + seed + 10.0;
        vec2 cc = vec2((0.15 + 0.7 * hash(f)) * asp, 0.15 + 0.7 * hash(f + 1.0));
        float r = 0.10 + 0.08 * hash(f + 2.0);
        float a2 = hash(f + 3.0) * 6.2832 + 0.2 * sin(t * 0.3 + f);
        vec2 o = r * 0.35 * vec2(cos(a2), sin(a2));
        d = max(length(p - cc) - r, -(length(p - cc - o) - r * 0.95));
        c = mix(c, mix(PLUM, MAUVE, dark), 1.0 - smoothstep(-px, px, d));
    }

    // the big disc, with an inset square and an orbiting sphere
    vec2 bc = vec2(asp * (0.3 + 0.4 * hash(seed + 1.0)), 0.42 + 0.12 * hash(seed + 2.0))
            + 0.03 * vec2(sin(t * 0.2), cos(t * 0.17));
    float br = 0.2 * beat;
    c = mix(c, ink, 0.7 * (1.0 - smoothstep(0.001, 0.001 + px, abs(length(p - bc) - br * 1.08))));
    c = mix(c, RED, 1.0 - smoothstep(-px, px, length(p - bc) - br));
    vec2 sq = rot(0.1 * sin(t * 0.25)) * (p - bc - vec2(0.0, 0.02));
    float sd = max(abs(sq.x), abs(sq.y)) - br * 0.42;
    c = mix(c, CREAM, step(0.5, hash(seed + 3.0)) * (1.0 - smoothstep(-px, px, sd)));
    vec2 oc = bc + br * 0.5 * vec2(cos(t * 0.5), sin(t * 0.5));
    float orr = br * 0.2;
    c = mix(c, ball(vec3(0.75, 0.15, 0.18), p - oc, orr), 1.0 - smoothstep(-px, px, length(p - oc) - orr));

    // two clusters of packed discs, laid out on a slow-turning spiral
    for (int k = 0; k < 2; k++) {
        float f = float(k) * 21.7 + seed + 30.0;
        vec2 cc = vec2((0.2 + 0.6 * hash(f)) * asp, 0.2 + 0.6 * hash(f + 1.0));
        for (int j = 0; j < 7; j++) {
            float fj = float(j);
            float a3 = fj * 2.4 + t * 0.1 * (k == 0 ? 1.0 : -1.0) + f;
            vec2 pc = cc + 0.056 * sqrt(fj) * vec2(cos(a3), sin(a3));
            float r = (0.018 + 0.022 * hash(f + fj * 3.3)) * beat;
            vec3 col = k == 0 ? pal(hash(f + fj * 1.7)) : mix(OCHRE, vec3(0.35, 0.28, 0.2), hash(f + fj));
            c = mix(c, ball(col, p - pc, r * 2.5), 1.0 - smoothstep(-px, px, length(p - pc) - r));
        }
    }

    // squares sitting in a soft dark halo
    for (int i = 0; i < 2; i++) {
        float f = float(i) * 17.3 + seed + 50.0;
        vec2 cc = vec2((0.15 + 0.7 * hash(f)) * asp, 0.15 + 0.7 * hash(f + 1.0));
        vec2 s2 = rot(hash(f + 2.0) * 0.6 + 0.1 * sin(t * 0.2 + f)) * (p - cc);
        float hs = 0.04 + 0.03 * hash(f + 3.0);
        d = max(abs(s2.x), abs(s2.y)) - hs;
        c = mix(c, vec3(0.05), 0.75 * exp(-max(d, 0.0) * 45.0) * step(0.0, d));
        c = mix(c, CREAM, 1.0 - smoothstep(-px, px, d));
        c = mix(c, i == 0 ? GREEN : SKY, 1.0 - smoothstep(-px, px, d + 0.004));
    }

    // hairline rings
    for (int i = 0; i < 3; i++) {
        float f = float(i) * 8.9 + seed + 70.0;
        vec2 cc = vec2((0.1 + 0.8 * hash(f)) * asp, 0.1 + 0.8 * hash(f + 1.0));
        float r = (0.05 + 0.1 * hash(f + 2.0)) * (1.0 + 0.05 * sin(t * 0.6 + f));
        c = mix(c, mix(ink, YELLOW, step(0.5, hash(f + 3.0))),
                0.85 * (1.0 - smoothstep(0.0012, 0.0012 + px, abs(length(p - cc) - r))));
    }

    // small drifting marks: spheres, squares, triangles, dashes, dot rows
    for (int i = 0; i < 12; i++) {
        float f = float(i) * 6.7 + seed + 90.0;
        float vis = step(float(i) + 0.5, count * 12.0);
        vec2 cc = vec2((0.06 + 0.88 * hash(f)) * asp, 0.06 + 0.88 * hash(f + 1.0));
        cc += 0.02 * vec2(sin(t * 0.3 + f), cos(t * 0.25 + f * 1.3));
        vec2 m = rot(hash(f + 2.0) * 6.2832 + 0.2 * sin(t * 0.4 + f)) * (p - cc);
        float r = 0.012 + 0.02 * hash(f + 3.0);
        float ty = hash(f + 4.0) * 5.0;
        vec3 col = pal(hash(f + 5.0));
        if (ty < 1.0) {
            c = mix(c, ball(col, p - cc, r), vis * (1.0 - smoothstep(-px, px, length(m) - r)));
        } else if (ty < 2.0) {
            c = mix(c, col, vis * (1.0 - smoothstep(-px, px, max(abs(m.x), abs(m.y)) - r)));
        } else if (ty < 3.0) {
            d = max(abs(m.x) * 0.866 + m.y * 0.5, -m.y) - r * 0.6;
            c = mix(c, col, vis * (1.0 - smoothstep(-px, px, d)));
        } else if (ty < 4.0) {
            d = seg(m, vec2(-0.05, 0.0), vec2(0.05, 0.0));
            c = mix(c, ink, vis * (1.0 - smoothstep(0.0015, 0.0015 + px, d)));
        } else {
            vec2 dq = m;
            dq.x -= clamp(floor(dq.x / 0.02 + 0.5), -1.0, 1.0) * 0.02;
            c = mix(c, col, vis * (1.0 - smoothstep(-px, px, length(dq) - 0.006)));
        }
    }

    c += (hash(gl_FragCoord.x + gl_FragCoord.y * 311.0) - 0.5) * grain;
    gl_FragColor = vec4(clamp(c, 0.0, 1.0), 1.0);
}
