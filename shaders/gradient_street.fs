/*{
  "DESCRIPTION": "Gradient Street - a raymarched street canyon of block buildings and toy cars and trucks driving toward a low sun, with every surface coloured by soft gradients",
  "CREDIT": "Gelso / ShaderClaw",
  "ISFVSN": "2",
  "CATEGORIES": ["Generator"],
  "INPUTS": [
    { "NAME": "speed",   "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "traffic", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "sun",     "TYPE": "float", "DEFAULT": 0.4,  "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hue",     "TYPE": "float", "DEFAULT": 0.0,  "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "sway",    "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "grain",   "TYPE": "float", "DEFAULT": 0.05, "MIN": 0.0, "MAX": 0.3 },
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

float sdBox(vec3 p, vec3 b, float r) {
    vec3 q = abs(p) - b + r;
    return length(max(q, 0.0)) + min(max(q.x, max(q.y, q.z)), 0.0) - r;
}

// one lane of vehicles, repeated every 5 units and driving along z.
// returns (distance, material): 2.x body, 3 wheels
vec2 veh(vec3 p, float lane, float dir) {
    vec3 q = p;
    q.x -= lane;
    q.z += dir * gT * 1.5;
    float id = floor(q.z / 5.0);
    q.z = mod(q.z, 5.0) - 2.5;
    float h = hash(id * 7.3 + lane * 3.0 + seed);
    float edge = 2.5 - abs(q.z) + 0.8;
    if (h > traffic) return vec2(edge, 2.0);
    float d, wz;
    if (h < traffic * 0.6) {
        d = sdBox(q - vec3(0.0, 0.34, 0.0), vec3(0.45, 0.17, 0.95), 0.06);
        d = min(d, sdBox(q - vec3(0.0, 0.64, -0.1), vec3(0.38, 0.15, 0.45), 0.08));
        wz = abs(q.z) - 0.62;
    } else {
        d = sdBox(q - vec3(0.0, 0.95, -0.25), vec3(0.5, 0.6, 0.85), 0.04);
        d = min(d, sdBox(q - vec3(0.0, 0.65, 1.0), vec3(0.45, 0.42, 0.3), 0.1));
        wz = abs(q.z - 0.1) - 0.75;
    }
    float dw = max(length(vec2(q.y - 0.18, wz)) - 0.18, abs(abs(q.x) - 0.44) - 0.08);
    float m = 2.0 + h * 0.99;
    if (dw < d) { d = dw; m = 3.0; }
    return vec2(min(d, edge), m);
}

// one row of block buildings, repeated every 4 units. material 1.x
vec2 bld(vec3 p, float side) {
    vec3 q = p;
    float id = floor(q.z / 4.0);
    q.z = mod(q.z, 4.0) - 2.0;
    float h = hash(id * 5.1 + side * 11.0 + seed * 1.3);
    float w = 1.0 + 1.2 * hash(id + side * 3.0 + 1.0);
    float ht = 2.5 + 6.0 * h;
    q.x = q.x * side - (2.6 + w);
    float d = sdBox(q - vec3(0.0, ht, 0.0), vec3(w, ht, 1.7), 0.0);
    return vec2(min(d, 2.0 - abs(q.z) + 0.4), 1.0 + h * 0.99);
}

vec2 map(vec3 p) {
    vec2 r = vec2(p.y, 0.0);
    vec2 a = veh(p, 0.9, 1.0);   if (a.x < r.x) r = a;
    a = veh(p, -0.9, -0.7);      if (a.x < r.x) r = a;
    a = bld(p, 1.0);             if (a.x < r.x) r = a;
    a = bld(p, -1.0);            if (a.x < r.x) r = a;
    return r;
}

// soft pastel spectrum
vec3 pas(float x) { return 0.62 + 0.38 * cos(6.2832 * (x + hue + vec3(0.0, 0.33, 0.67))); }

// warm ramp: yellow, orange, pink, violet
vec3 ramp(float x) {
    x = clamp(x, 0.0, 1.0) * 3.0;
    vec3 a = vec3(1.0, 0.90, 0.45), b = vec3(0.98, 0.58, 0.25), c = vec3(0.92, 0.48, 0.62), d = vec3(0.52, 0.42, 0.82);
    return x < 1.0 ? mix(a, b, x) : x < 2.0 ? mix(b, c, x - 1.0) : mix(c, d, x - 2.0);
}

void main() {
    vec2 R = RENDERSIZE;
    vec2 uvc = (gl_FragCoord.xy - 0.5 * R) / R.y;
    gT = TIME * speed;

    vec3 ro = vec3(0.4 * sway * sin(gT * 0.2), 1.3 + 0.1 * sway * sin(gT * 0.13), 6.0);
    vec3 rd = normalize(vec3(uvc.x, uvc.y - 0.05, -1.4));
    vec3 sunDir = normalize(vec3(0.0, 0.12 + 0.25 * sun, -1.0));

    // sky: pale blue into a yellow glow and a soft sun disc
    float a = max(dot(rd, sunDir), 0.0);
    vec3 sky = mix(vec3(0.65, 0.85, 0.95), vec3(1.0, 0.90, 0.50), pow(a, 6.0));
    sky = mix(sky, vec3(1.0, 0.97, 0.85), pow(a, 60.0));
    sky = mix(sky, vec3(1.0, 0.98, 0.70), smoothstep(0.9990, 0.9995, a));
    vec3 c = sky;

    float tt = 0.2;
    vec2 h = vec2(1.0, 0.0);
    for (int i = 0; i < 72; i++) {
        h = map(ro + rd * tt);
        if (h.x < 0.003 || tt > 60.0) break;
        tt += h.x * 0.85;
    }

    if (h.x < 0.02 && tt < 60.0) {
        vec3 pos = ro + rd * tt;
        vec2 e = vec2(0.003, -0.003);
        vec3 n = normalize(e.xyy * map(pos + e.xyy).x + e.yyx * map(pos + e.yyx).x +
                           e.yxy * map(pos + e.yxy).x + e.xxx * map(pos + e.xxx).x);
        float m = h.y;
        float hf = fract(m);
        float lit = clamp(dot(n, sunDir) * 0.5 + 0.5, 0.0, 1.0);
        vec3 col;
        if (m < 0.5) {
            // road: orange in the distance, violet up close, with long blue shadows
            col = mix(vec3(0.98, 0.62, 0.30), vec3(0.38, 0.32, 0.68), smoothstep(-25.0, 5.0, pos.z));
            float sh = 1.0, st = 0.05;
            for (int i = 0; i < 20; i++) {
                float sd = map(pos + vec3(0.0, 0.02, 0.0) + sunDir * st).x;
                sh = min(sh, 6.0 * sd / st);
                st += clamp(sd, 0.05, 0.6);
                if (sh < 0.02 || st > 8.0) break;
            }
            col = mix(vec3(0.25, 0.30, 0.65), col, clamp(sh, 0.0, 1.0) * 0.75 + 0.25);
        } else if (m < 2.0) {
            // buildings: warm ramp up the wall, tinted per block
            float g = pos.y * 0.1 + hf * 0.5 + 0.15 * vn(pos.xy * 0.4 + pos.z * 0.2);
            col = mix(ramp(g), pas(hf), 0.35);
            col *= mix(vec3(0.72, 0.62, 0.85), vec3(1.05, 1.0, 0.9), lit);
        } else if (m < 3.0) {
            // vehicles: a spectrum sliding across the body
            col = pas(hf + pos.y * 0.5 + pos.z * 0.15 + n.x * 0.1);
            col *= mix(vec3(0.7, 0.65, 0.9), vec3(1.05), lit);
        } else {
            col = mix(vec3(0.25, 0.25, 0.42), pas(0.6 + pos.y), 0.35);
        }
        // sunlit haze swallows the far end of the street
        c = mix(col, vec3(1.0, 0.86, 0.5), 1.0 - exp(-tt * 0.03));
    }

    // painterly mottling and grain
    c *= 0.93 + 0.14 * vn(gl_FragCoord.xy * 0.03 + 3.0 * vec2(vn(gl_FragCoord.xy * 0.01), 0.0));
    c += (hash(gl_FragCoord.x + gl_FragCoord.y * 311.0) - 0.5) * grain;
    gl_FragColor = vec4(clamp(c, 0.0, 1.0), 1.0);
}
