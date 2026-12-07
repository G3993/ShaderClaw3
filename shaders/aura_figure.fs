/*{
  "DESCRIPTION": "Aura Figure - a soft raymarched humanoid with a flowing iridescent gradient skin, blurred edges and a glow halo, on a white or dark ground",
  "CREDIT": "Gelso / ShaderClaw",
  "ISFVSN": "2",
  "CATEGORIES": ["Generator"],
  "INPUTS": [
    { "NAME": "speed",  "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "color",  "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "dark",   "TYPE": "float", "DEFAULT": 0.0,  "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "soft",   "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "bands",  "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.3, "MAX": 3.0 },
    { "NAME": "pose",   "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "melt",   "TYPE": "float", "DEFAULT": 0.14, "MIN": 0.02, "MAX": 0.4 },
    { "NAME": "energy", "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "grain",  "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.3 },
    { "NAME": "seed",   "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 50.0 }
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

float cap(vec3 p, vec3 a, vec3 b, float r) {
    vec3 pa = p - a, ba = b - a;
    float h = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
    return length(pa - ba * h) - r;
}

float smin(float a, float b, float k) {
    float h = clamp(0.5 + 0.5 * (b - a) / k, 0.0, 1.0);
    return mix(b, a, h) - k * h * (1.0 - h);
}

// a standing figure built from smoothly merged capsules
float map(vec3 p) {
    p.xz *= rot(0.5 * sin(gT * 0.3) * pose);
    p.x += 0.05 * pose * sin(gT * 0.6 + p.y * 1.5);
    float br = 1.0 + 0.04 * energy * sin(gT * 1.2);
    float af = 0.08 * pose * sin(gT * 0.7);
    float k = melt;

    float d = length(p - vec3(0.0, 1.52, 0.0)) - 0.19;
    d = smin(d, cap(p, vec3(0.0, 1.28, 0.0), vec3(0.0, 1.42, 0.0), 0.07), k * 0.6);
    d = smin(d, cap(p, vec3(-0.17, 1.08, 0.0), vec3(0.17, 1.08, 0.0), 0.20 * br), k);
    d = smin(d, cap(p, vec3(0.0, 0.75, 0.0), vec3(0.0, 0.95, 0.0), 0.15), k);
    d = smin(d, cap(p, vec3(-0.12, 0.5, 0.0), vec3(0.12, 0.5, 0.0), 0.19), k);
    // legs
    d = smin(d, cap(p, vec3(-0.13, 0.45, 0.0), vec3(-0.17, -0.4, 0.0), 0.13), k);
    d = smin(d, cap(p, vec3(-0.17, -0.4, 0.0), vec3(-0.17, -1.5, 0.0), 0.09), k);
    d = smin(d, cap(p, vec3(0.13, 0.45, 0.0), vec3(0.17, -0.4, 0.0), 0.13), k);
    d = smin(d, cap(p, vec3(0.17, -0.4, 0.0), vec3(0.17, -1.5, 0.0), 0.09), k);
    // arms, floating slightly away from the body
    d = smin(d, cap(p, vec3(-0.36, 1.12, 0.0), vec3(-0.55 - af, 0.6, 0.05), 0.075), k);
    d = smin(d, cap(p, vec3(-0.55 - af, 0.6, 0.05), vec3(-0.68 - 2.0 * af, 0.12, 0.1), 0.06), k);
    d = smin(d, cap(p, vec3(0.36, 1.12, 0.0), vec3(0.55 + af, 0.6, 0.05), 0.075), k);
    d = smin(d, cap(p, vec3(0.55 + af, 0.6, 0.05), vec3(0.68 + 2.0 * af, 0.12, 0.1), 0.06), k);
    return d;
}

// flowing scalar field that drives the gradient
float phase(vec3 p) {
    vec2 q = p.xy * 1.4 + vec2(p.z * 0.7, 0.0);
    q += 0.6 * vec2(vn(q * 1.3 + gT * 0.2), vn(q * 1.3 + 5.0 - gT * 0.17));
    return vn(q + seed) * 2.2 + p.y * 0.25 - gT * 0.08;
}

// saturated spectral ramp with dark seams
vec3 pal(float x) {
    vec3 c = 0.5 + 0.5 * cos(6.2832 * (x + vec3(0.0, 0.33, 0.67)));
    c = smoothstep(0.05, 0.95, c);
    return c * (0.25 + 0.75 * smoothstep(-0.95, -0.4, sin(x * 9.42)));
}

void main() {
    vec2 R = RENDERSIZE;
    vec2 uvc = (gl_FragCoord.xy - 0.5 * R) / R.y;
    gT = TIME * speed;

    vec3 ro = vec3(0.0, 0.1, 5.2);
    vec3 rd = normalize(vec3(uvc, -1.3));

    vec3 bgD = vec3(0.07, 0.07, 0.08) + 0.08 * (1.0 - smoothstep(0.0, 0.8, length(uvc - vec2(0.0, 0.1))));
    vec3 bg = mix(vec3(0.98), bgD, dark);

    float tt = 2.0, d = 1.0, minD = 10.0;
    vec3 near = ro;
    for (int i = 0; i < 64; i++) {
        vec3 pos = ro + rd * tt;
        d = map(pos);
        if (d < minD) { minD = d; near = pos; }
        if (d < 0.002 || tt > 10.0) break;
        tt += d * 0.9;
    }

    // halo around the body
    float halo = exp(-max(minD, 0.0) * 9.0 / max(soft, 0.05));
    vec3 hc = mix(vec3(1.0), pal(bands * phase(near)), color);
    vec3 c = mix(bg, hc, halo * mix(0.55, 0.8, dark) * min(soft, 1.0));

    if (d < 0.01) {
        vec3 pos = ro + rd * tt;
        vec2 e = vec2(0.003, -0.003);
        vec3 n = normalize(e.xyy * map(pos + e.xyy) + e.yyx * map(pos + e.yyx) +
                           e.yxy * map(pos + e.yxy) + e.xxx * map(pos + e.xxx));
        float fres = pow(1.0 - max(dot(n, -rd), 0.0), 1.5);
        float diff = 0.5 + 0.5 * dot(n, normalize(vec3(-0.4, 0.7, 0.6)));
        vec3 irid = pal(bands * (phase(pos) + fres * 0.6)) * (0.6 + 0.5 * diff);
        vec3 mono = mix(vec3(0.55), vec3(1.0), dark) * (0.35 + 0.75 * diff) + dark * 0.4 * fres;
        vec3 fig = mix(mono, irid, color);
        // blurred silhouette: the surface dissolves into the halo toward grazing angles
        float edge = smoothstep(1.0 - 0.5 * min(soft, 1.8), 1.0, fres);
        c = mix(fig, c, edge);
        c = mix(c, bg, smoothstep(-1.1, -1.75, pos.y));
    }

    c += (hash(gl_FragCoord.x + gl_FragCoord.y * 311.0) - 0.5) * grain;
    gl_FragColor = vec4(clamp(c, 0.0, 1.0), 1.0);
}
