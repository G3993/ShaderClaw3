/*{
  "DESCRIPTION": "Figure Blobs - a raymarched figure assembled from matte 3D solids (boxes, cylinders, cones, spheres) that can melt into each other",
  "CREDIT": "Gelso / ShaderClaw",
  "ISFVSN": "2",
  "CATEGORIES": ["Generator"],
  "INPUTS": [
    { "NAME": "speed",  "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "spin",   "TYPE": "float", "DEFAULT": 1.0,  "MIN": -3.0, "MAX": 3.0 },
    { "NAME": "melt",   "TYPE": "float", "DEFAULT": 0.08, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "spread", "TYPE": "float", "DEFAULT": 0.0,  "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "energy", "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "grain",  "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.3 },
    { "NAME": "seed",   "TYPE": "float", "DEFAULT": 2.0,  "MIN": 0.0, "MAX": 50.0 }
  ]
}*/

const vec3 TEAL   = vec3(0.05, 0.55, 0.62);
const vec3 TAUPE  = vec3(0.62, 0.58, 0.50);
const vec3 GREEN  = vec3(0.10, 0.50, 0.35);
const vec3 MAROON = vec3(0.50, 0.10, 0.10);
const vec3 PINK   = vec3(0.98, 0.38, 0.58);
const vec3 BONE   = vec3(0.80, 0.78, 0.72);
const vec3 PEACH  = vec3(0.95, 0.62, 0.45);
const vec3 CYAN   = vec3(0.15, 0.75, 0.78);
const vec3 LIME   = vec3(0.55, 0.90, 0.20);
const vec3 YELLOW = vec3(0.98, 0.88, 0.30);
const vec3 BLUE   = vec3(0.30, 0.50, 0.90);
const vec3 BROWN  = vec3(0.45, 0.33, 0.30);

float gT;

float hash(float n) { return fract(sin(n * 127.1) * 43758.5453); }
mat2 rot(float a) { float c = cos(a), s = sin(a); return mat2(c, -s, s, c); }

float sdBox(vec3 p, vec3 b, float r) {
    vec3 q = abs(p) - b + r;
    return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0) - r;
}

float sdCyl(vec3 p, float h, float r) {
    vec2 d = abs(vec2(length(p.xz), p.y)) - vec2(r, h);
    return min(max(d.x, d.y), 0.0) + length(max(d, 0.0));
}

// capped cone along y: r1 at the bottom, r2 at the top
float sdCone(vec3 p, float h, float r1, float r2) {
    vec2 q = vec2(length(p.xz), p.y);
    vec2 k1 = vec2(r2, h);
    vec2 k2 = vec2(r2 - r1, 2.0 * h);
    vec2 ca = vec2(q.x - min(q.x, (q.y < 0.0) ? r1 : r2), abs(q.y) - h);
    vec2 cb = q - k1 + k2 * clamp(dot(k1 - q, k2) / dot(k2, k2), 0.0, 1.0);
    float s = (cb.x < 0.0 && ca.y < 0.0) ? -1.0 : 1.0;
    return s * sqrt(min(dot(ca, ca), dot(cb, cb)));
}

vec3 jit(float i) {
    return vec3(hash(i + seed), hash(i + seed + 3.3), hash(i + seed + 7.7)) - 0.5;
}

// move p into a part's local space: seeded offset and tilt, plus a slow bob and sway
vec3 P(vec3 p, float i, vec3 pos, vec3 a) {
    pos += jit(i) * (0.1 + spread);
    pos.y += 0.03 * energy * sin(gT + i * 1.7);
    a += jit(i + 20.0) * 0.5 + 0.1 * sin(gT * 0.6 + i);
    p -= pos;
    p.xy *= rot(a.z);
    p.yz *= rot(a.x);
    p.xz *= rot(a.y);
    return p;
}

// smooth union that also blends colour
void add(inout float d, inout vec3 col, float d2, vec3 c2, float k) {
    float h = clamp(0.5 + 0.5 * (d - d2) / k, 0.0, 1.0);
    d = mix(d, d2, h) - k * h * (1.0 - h);
    col = mix(col, c2, h);
}

float map(vec3 p, out vec3 col) {
    p.xz *= rot(gT * 0.3 * spin + 0.4);
    float k = max(melt, 0.002);
    float d = 1e5;
    col = vec3(0.0);
    vec3 q;

    q = P(p, 1.0, vec3(-0.35, -1.15, 0.0), vec3(0.0, 0.0, 0.12));
    add(d, col, sdCone(q, 0.6, 0.17, 0.27) - 0.02, TEAL, k);
    q = P(p, 2.0, vec3(0.30, -1.05, 0.05), vec3(0.0, 0.0, -0.10));
    add(d, col, sdBox(q, vec3(0.20, 0.70, 0.20), 0.03), TAUPE, k);
    q = P(p, 3.0, vec3(0.0, -0.35, 0.0), vec3(0.0));
    add(d, col, sdBox(q, vec3(0.50, 0.28, 0.30), 0.04), GREEN, k);
    q = P(p, 4.0, vec3(0.05, 0.35, 0.0), vec3(0.0, 0.4, 0.12));
    add(d, col, sdBox(q, vec3(0.38, 0.50, 0.26), 0.03), MAROON, k);
    q = P(p, 5.0, vec3(0.72, 0.10, 0.0), vec3(0.0, 0.0, -0.2));
    add(d, col, sdBox(q, vec3(0.14, 0.55, 0.20), 0.03), PINK, k);
    q = P(p, 6.0, vec3(-0.65, 0.30, 0.15), vec3(0.0, 0.0, 0.7));
    add(d, col, sdCyl(q, 0.45, 0.13) - 0.01, BONE, k);
    q = P(p, 7.0, vec3(-0.95, 0.75, 0.20), vec3(0.3, 0.0, 0.5));
    add(d, col, sdCone(q, 0.18, 0.10, 0.20) - 0.01, PEACH, k);
    q = P(p, 8.0, vec3(0.05, 1.0, 0.0), vec3(0.0));
    add(d, col, sdCone(q, 0.16, 0.16, 0.10) - 0.01, PEACH, k);

    // head: a small orbiting cluster of solids
    float s = 0.8 + 0.3 * energy;
    for (int i = 0; i < 5; i++) {
        float fi = float(i);
        float ang = fi * 1.2566 + gT * 0.4;
        vec3 pos = vec3(0.05, 1.5, 0.0) + 0.3 * vec3(cos(ang), 0.5 * sin(ang * 1.3 + fi), sin(ang));
        q = P(p, 10.0 + fi, pos, vec3(ang, fi, ang * 0.5));
        float dd = (i == 0 || i == 3) ? sdCyl(q, 0.20 * s, 0.12 * s) - 0.01
                 : (i == 1 || i == 4) ? sdBox(q, vec3(0.16, 0.10, 0.14) * s, 0.02)
                 : length(q) - 0.17 * s;
        vec3 cc = i == 0 ? CYAN : i == 1 ? LIME : i == 2 ? BLUE : i == 3 ? YELLOW : BROWN;
        add(d, col, dd, cc, k);
    }
    return d;
}

void main() {
    vec2 R = RENDERSIZE;
    vec2 uvc = (gl_FragCoord.xy - 0.5 * R) / R.y;
    gT = TIME * speed;

    vec3 ro = vec3(0.0, 0.0, 5.2);
    vec3 rd = normalize(vec3(uvc, -1.3));

    // dark studio backdrop with a soft pool of light
    vec3 bg = mix(vec3(0.30, 0.28, 0.25), vec3(0.04, 0.035, 0.04),
                  smoothstep(0.0, 0.9, length(uvc - vec2(-0.1, 0.15))));
    vec3 c = bg;

    float tt = 2.0;
    vec3 col;
    float d = 1.0;
    for (int i = 0; i < 72; i++) {
        d = map(ro + rd * tt, col);
        if (d < 0.002 || tt > 10.0) break;
        tt += d * 0.9;
    }

    if (d < 0.01) {
        vec3 pos = ro + rd * tt;
        vec3 tmp;
        vec2 e = vec2(0.002, -0.002);
        vec3 n = normalize(e.xyy * map(pos + e.xyy, tmp) + e.yyx * map(pos + e.yyx, tmp) +
                           e.yxy * map(pos + e.yxy, tmp) + e.xxx * map(pos + e.xxx, tmp));
        vec3 L = normalize(vec3(-0.5, 0.8, 0.6));
        float diff = max(dot(n, L), 0.0);
        float ao = clamp(0.5 + 0.5 * map(pos + n * 0.12, tmp) / 0.12, 0.0, 1.0);
        float rim = pow(1.0 - max(dot(n, -rd), 0.0), 3.0);
        vec3 sh = col * (0.16 + 0.95 * diff) * (0.45 + 0.55 * ao) + 0.08 * rim;
        sh *= 0.8 + 0.2 * smoothstep(-1.5, 1.5, pos.y);
        c = mix(sh, bg, smoothstep(-1.3, -2.1, pos.y));
    }

    c += (hash(gl_FragCoord.x + gl_FragCoord.y * 311.0) - 0.5) * grain;
    gl_FragColor = vec4(clamp(c, 0.0, 1.0), 1.0);
}
