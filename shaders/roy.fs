/*{
  "DESCRIPTION": "Roy v2 - pop-print collage with an optional cut-out relief look: layers lift off the page with parallax, drop shadows, slab edges, rim light and punched dots",
  "CREDIT": "Gelso / ShaderClaw",
  "ISFVSN": "2",
  "CATEGORIES": ["Generator"],
  "INPUTS": [
    { "NAME": "speed",  "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "energy", "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "depth",  "TYPE": "float", "DEFAULT": 0.7,  "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "flow",   "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "dots",   "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.4, "MAX": 3.0 },
    { "NAME": "bands",  "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "shapes", "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "grain",  "TYPE": "float", "DEFAULT": 0.03, "MIN": 0.0, "MAX": 0.3 },
    { "NAME": "seed",   "TYPE": "float", "DEFAULT": 5.0,  "MIN": 0.0, "MAX": 50.0 }
  ]
}*/

const vec3 CREAM  = vec3(0.96, 0.93, 0.85);
const vec3 INK    = vec3(0.08, 0.08, 0.10);
const vec3 GREEN  = vec3(0.05, 0.33, 0.24);
const vec3 COBALT = vec3(0.12, 0.20, 0.78);
const vec3 TEAL   = vec3(0.15, 0.62, 0.50);
const vec3 MINT   = vec3(0.62, 0.88, 0.78);
const vec3 PINK   = vec3(0.90, 0.62, 0.78);
const vec3 YELLOW = vec3(0.98, 0.88, 0.15);
const vec3 RED    = vec3(0.55, 0.10, 0.15);

float gT, gA;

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

float dotp(vec2 p, float n, float r) {
    vec2 g = p * n;
    g.x += 0.5 * mod(floor(g.y), 2.0);
    return 1.0 - smoothstep(r - 0.04, r + 0.04, length(fract(g) - 0.5));
}

float stripe(vec2 p, float n) {
    float f = fract((p.x + p.y) * n);
    return smoothstep(0.46, 0.5, f) - smoothstep(0.96, 1.0, f);
}

float weave(vec2 p, float n) {
    vec2 g = p * n;
    vec2 c = floor(g), f = fract(g);
    vec2 q = mod(c.x + c.y, 2.0) < 0.5 ? f : f.yx;
    return step(0.10, q.x) * step(q.x, 0.90) * step(0.32, q.y) * step(q.y, 0.68);
}

float bcx(float y) { return gA * 0.45 + 0.15 * sin(y * 3.0 + gT * 0.3 + seed) + 0.06 * sin(y * 7.0 - gT * 0.2); }
float rcx(float y) { return gA * 0.5 + 0.3 * sin(y * 6.0 + gT * 0.5) * cos(y * 2.3 + seed); }

// layer masks; s is the edge softness (small for crisp edges, large for shadows)
float brushM(vec2 p, float s, float shrink) {
    float off = p.x - bcx(p.y);
    float bw = 0.11 * (0.7 + 0.3 * sin(p.y * 4.0 + 1.0)) * (0.85 + 0.15 * energy) * shrink;
    float d = abs(off) - bw + 0.025 * (vn(vec2(p.y * 40.0, seed + sign(off))) - 0.5);
    float ends = smoothstep(0.12, 0.2, p.y + 0.05 * vn(vec2(p.x * 30.0, seed)))
               * (1.0 - smoothstep(0.86, 0.94, p.y + 0.05 * vn(vec2(p.x * 30.0, seed + 4.0))));
    return ends * (1.0 - smoothstep(-s, s, d));
}

float ribM(vec2 p, float s) {
    float ry = rcx(p.y);
    float rdx = (rcx(p.y + 0.002) - ry) / 0.002;
    return 1.0 - smoothstep(-s, s, abs(p.x - ry) / sqrt(1.0 + rdx * rdx) - 0.018);
}

float bandM(float f, vec2 p, float s) {
    float yb = 0.12 + 0.76 * hash(f) + 0.04 * sin(gT * 0.3 + f);
    float sl = (hash(f + 1.0) - 0.5) * 0.5;
    float hw = 0.035 + 0.045 * hash(f + 2.0);
    float d = abs(p.y - yb - sl * (p.x - gA * 0.5)) / sqrt(1.0 + sl * sl) - hw;
    return bands * (1.0 - smoothstep(-s, s, d));
}

// one random outlined shape: disc, half disc, trapezoid, half ring or bar.
// returns its signed distance and the shape-local coordinate q
float shapeD(float f, vec2 p, out vec2 q) {
    vec2 ctr = vec2((0.12 + 0.76 * hash(f)) * gA, 0.1 + 0.8 * hash(f + 1.0));
    ctr += 0.02 * energy * vec2(sin(gT * 0.5 + f), cos(gT * 0.4 + f * 1.3));
    float a = hash(f + 2.0) * 6.2832 + 0.3 * sin(gT * 0.3 + f);
    float cs = cos(a), sn = sin(a);
    q = p - ctr;
    q = vec2(cs * q.x - sn * q.y, sn * q.x + cs * q.y);
    float r = 0.06 + 0.07 * hash(f + 3.0);
    float ty = hash(f + 4.0) * 5.0;
    if (ty < 1.0) return length(q) - r;
    if (ty < 2.0) return max(length(q) - r * 1.2, q.y);
    if (ty < 3.0) return max(abs(q.y) - r, abs(q.x) - r * mix(0.4, 1.0, (q.y + r) / (2.0 * r)));
    if (ty < 4.0) return max(abs(length(q) - r * 1.1) - r * 0.3, -q.x);
    vec2 b = abs(q) - vec2(r * 0.6, r * 1.2);
    return max(b.x, b.y);
}

void main() {
    vec2 R = RENDERSIZE;
    vec2 uv = isf_FragNormCoord;
    gA = R.x / R.y;
    gT = TIME * speed;
    vec2 p = vec2(uv.x * gA, uv.y);
    float t = gT;
    float px = 1.5 / R.y;
    float dn = 46.0 * dots;

    // relief setup: a slowly orbiting viewpoint, and a fixed top-left light
    vec2 tilt = depth * 0.03 * vec2(sin(t * 0.4), 0.6 * cos(t * 0.3));
    vec2 sdir = depth * vec2(0.035, -0.045);
    vec2 ldir = vec2(-0.006, 0.006);
    float on3 = step(0.001, depth);

    // base: wavy columns with print fills
    float wx = p.x + flow * 0.12 * (vn(vec2(p.x * 2.0 + seed, p.y * 2.5 - t * 0.3)) - 0.5) * 2.0;
    float g = wx * 5.0;
    float cid = floor(g), cf = fract(g);
    float k = hash(cid + seed);
    float pulse = 0.8 + 0.2 * energy * (0.5 + 0.5 * sin(t * 2.0 + cid));
    float dr = 0.32 * pulse;
    float hole = dotp(p, dn, dr);
    float cres = hole * (1.0 - dotp(p - vec2(0.2, -0.2) / dn, dn, dr));
    vec3 c =
        k < 0.20 ? GREEN :
        k < 0.33 ? COBALT :
        k < 0.48 ? mix(CREAM, COBALT, stripe(p, 22.0 * dots)) :
        k < 0.63 ? mix(mix(CREAM, TEAL, hole), TEAL * 0.35, min(depth, 1.0) * cres) :
        k < 0.78 ? mix(CREAM, INK, weave(p, dn)) :
        k < 0.90 ? mix(CREAM, TEAL, stripe(p, 22.0 * dots)) :
                   vec3(0.35 + 0.4 * vn(vec2(p.x * 8.0, p.y * 1.5 + t * 0.2))
                        + depth * 0.2 * sin(p.x * 20.0 + p.y * 6.0 + tilt.x * 200.0));
    // columns read as raised or sunken panels
    float sgn = hash(cid + 9.0) > 0.5 ? 1.0 : -1.0;
    c *= 1.0 + depth * sgn * (0.25 * (1.0 - smoothstep(0.04, 0.2, cf)) - 0.3 * smoothstep(0.8, 0.96, cf));
    c = mix(INK, c, smoothstep(0.035, 0.035 + px * 5.0, min(cf, 1.0 - cf)));

    // layer 1: brush stroke (with its ink underlay)
    vec2 pp = p - tilt * 0.5;
    c = mix(c, INK, brushM(pp - vec2(0.07, -0.05), px, 0.8));
    pp = p - tilt;
    c *= 1.0 - 0.45 * min(depth, 1.0) * brushM(pp - sdir, 0.03, 1.0);
    float off = pp.x - bcx(pp.y);
    float streak = vn(vec2(off * 90.0, pp.y * 3.0 + seed));
    vec3 bc = mix(COBALT, vec3(0.75, 0.80, 1.0), 0.6 * smoothstep(0.55, 0.9, streak));
    c = mix(c, bc * 0.4, on3 * brushM(pp - sdir * 0.35, px, 1.0));
    float m = brushM(pp, px, 1.0);
    c = mix(c, bc, m);
    c += 0.3 * depth * m * (1.0 - brushM(pp + ldir, px, 1.0));

    // layer 2: thin ribbon
    pp = p - tilt * 1.6;
    c *= 1.0 - 0.4 * min(depth, 1.0) * ribM(pp - sdir * 1.6, 0.012);
    vec3 rc = mix(PINK, CREAM, 0.35 * step(0.6, vn(vec2((pp.x - rcx(pp.y)) * 200.0, pp.y * 4.0))));
    c = mix(c, rc * 0.45, on3 * ribM(pp - sdir * 0.3, px));
    m = ribM(pp, px);
    c = mix(c, rc, m);
    c += 0.3 * depth * m * (1.0 - ribM(pp + ldir, px));

    // random outlined shapes, floating between the ribbon and the bands
    for (int i = 0; i < 6; i++) {
        float f = float(i) * 9.7 + seed + 70.0;
        float vis = step(float(i) + 0.5, shapes * 6.0);
        vec2 q, q2;
        pp = p - tilt * 1.3;
        c *= 1.0 - 0.45 * min(depth, 1.0) * vis * (1.0 - smoothstep(-0.03, 0.03, shapeD(f, pp - sdir * 1.3, q2)));
        c = mix(c, vec3(0.2), on3 * vis * (1.0 - smoothstep(-px, px, shapeD(f, pp - sdir * 0.35, q2))));
        float d = shapeD(f, pp, q);
        m = vis * (1.0 - smoothstep(-px, px, d));
        float fk = hash(f + 5.0);
        vec3 fc = fk < 0.25 ? YELLOW
                : fk < 0.40 ? (q.x < 0.0 ? YELLOW : CREAM)
                : fk < 0.60 ? mix(CREAM, INK, stripe(q, 28.0 * dots))
                : fk < 0.75 ? MINT
                : fk < 0.88 ? vec3(0.85, 0.12, 0.15)
                : COBALT;
        fc = mix(fc, INK, smoothstep(-0.008 - px, -0.008, d));
        c = mix(c, fc, m);
        c += 0.25 * depth * m * smoothstep(-px, px, shapeD(f, pp + ldir, q2));
    }

    // layer 3+: diagonal bands, each a little higher than the last
    for (int i = 0; i < 4; i++) {
        float f = float(i) * 5.3 + seed + 30.0;
        float h = 2.0 + 0.4 * float(i);
        pp = p - tilt * h;
        c *= 1.0 - 0.45 * min(depth, 1.0) * bandM(f, pp - sdir * h, 0.03);
        float ty = hash(f + 3.0);
        float rr = (0.12 + 0.33 * (0.5 + 0.5 * sin(pp.x * 4.0 + f + t * 0.5))) * (0.8 + 0.2 * energy);
        vec3 fc = ty < 0.5 ? mix(CREAM, i == 1 ? COBALT : INK, dotp(pp, dn, rr)) : ty < 0.75 ? MINT : CREAM;
        float cx = (0.3 + 0.4 * hash(f + 4.0)) * gA;
        fc = mix(fc, YELLOW, step(cx, pp.x) * step(pp.x, cx + 0.11));
        fc = mix(fc, mix(CREAM, RED, stripe(pp, 30.0)), step(cx - 0.05, pp.x) * step(pp.x, cx));
        c = mix(c, vec3(0.45, 0.43, 0.40), on3 * bandM(f, pp - sdir * 0.3, px));
        m = bandM(f, pp, px);
        c = mix(c, fc, m);
        c += 0.25 * depth * m * (1.0 - bandM(f, pp + ldir, px));
    }

    c += (hash(gl_FragCoord.x + gl_FragCoord.y * 311.0) - 0.5) * grain;
    gl_FragColor = vec4(clamp(c, 0.0, 1.0), 1.0);
}
