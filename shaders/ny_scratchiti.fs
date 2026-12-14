/*{
  "DESCRIPTION": "Scratchiti: a subway window etched with years of scratches, arcs, spikes and hairlines, nothing readable. The tunnel streams past behind the glass and every passing tube light rakes the scratches, which catch fire in rings around it and go dark again. Bass swells the lights, highs sparkle the hairlines, and a finger on the glass is a light of its own.",
  "CREDIT": "shader-line, Shades of New York swipe build (card 018A). Cell-scattered arc and segment distance fields with per-stroke tangents, anisotropic scratch glint (a stroke lights when it runs across the direction to a light), parallax tube lights.",
  "CATEGORIES": ["Generator", "Shades of New York", "Pattern", "Subway"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "trainSpeed",  "LABEL": "Train Speed",      "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Scene" },
    { "NAME": "lightGap",    "LABEL": "Light Spacing",    "TYPE": "float", "MIN": 0.5, "MAX": 2.5, "DEFAULT": 1.0,  "GROUP": "Scene" },
    { "NAME": "tunnel",      "LABEL": "Tunnel Wall",      "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Scene" },
    { "NAME": "station",     "LABEL": "Stations",         "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.6,  "GROUP": "Scene" },
    { "NAME": "frame",       "LABEL": "Window Frame",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.6,  "GROUP": "Scene" },
    { "NAME": "arcs",        "LABEL": "Arcs",             "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.75, "GROUP": "Scratches" },
    { "NAME": "spikes",      "LABEL": "Spikes",           "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.55, "GROUP": "Scratches" },
    { "NAME": "hairlines",   "LABEL": "Hairlines",        "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.7,  "GROUP": "Scratches" },
    { "NAME": "scratchScale","LABEL": "Scratch Scale",    "TYPE": "float", "MIN": 0.5, "MAX": 2.5, "DEFAULT": 1.0,  "GROUP": "Scratches" },
    { "NAME": "scratchWidth","LABEL": "Stroke Width",     "TYPE": "float", "MIN": 0.5, "MAX": 4.0, "DEFAULT": 1.0,  "GROUP": "Scratches" },
    { "NAME": "etch",        "LABEL": "Etch Brightness",  "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.13, "GROUP": "Scratches" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "lightColor",  "LABEL": "Tube Light Colour","TYPE": "color", "DEFAULT": [1.0, 0.84, 0.60, 1.0],       "GROUP": "Light" },
    { "NAME": "scratchColor","LABEL": "Scratch Colour",   "TYPE": "color", "DEFAULT": [0.9, 0.93, 1.0, 1.0],         "GROUP": "Light" },
    { "NAME": "stationColor","LABEL": "Station Stripe Colour","TYPE": "color", "DEFAULT": [0.10, 1.0, 0.40, 1.0],    "GROUP": "Light" },
    { "NAME": "glint",       "LABEL": "Scratch Glint",    "TYPE": "float", "MIN": 0.0, "MAX": 3.0, "DEFAULT": 2.0,  "GROUP": "Light" },
    { "NAME": "exposure",    "LABEL": "Exposure",         "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "audioReact",  "LABEL": "Audio Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" }
  ],
  "PASSES": [ { } ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_trainSpeed (TIME * trainSpeed)


// One stateless 2D pass. The scratches never move: only the light does. Each stroke knows its own direction,
// and it lights up when that direction runs across the line to a light, the way real scratched glass shows
// rings around a lamp.

#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;

vec3 gL[4];      // lights: xy position, z strength (three tube rows and the finger)
float gPx, gW, gBack, gGlint, gEtch;

float hash21(vec2 p) { vec3 p3 = fract(vec3(p.xyx) * 0.1031); p3 += dot(p3, p3.yzx + 33.33); return fract((p3.x + p3.y) * p3.z); }
vec2 hash22(vec2 p) { vec3 p3 = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973)); p3 += dot(p3, p3.yzx + 33.33); return fract((p3.xx + p3.yz) * p3.zy); }
float vnoise(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x), mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
vec3 aces(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

// how brightly a stroke at p with tangent tg shows; d is its distance in screen units
float stroke(vec2 p, float d, vec2 tg, float op) {
    float m = smoothstep(gW + gPx, gW * 0.35, d) * op;
    if (m < 0.002) return 0.0;
    float g = 0.0;
    for (int i = ZERO; i < 4; i++) {
        vec2 dl = gL[i].xy - p; float r2 = dot(dl, dl);
        float c = dot(tg, dl) * inversesqrt(r2 + 1e-4);
        float across = 1.0 - c * c;
        across *= across; across *= across; across *= across;
        g += gL[i].z * across * exp(-r2 * 1.1);
    }
    return m * (gEtch + gBack * 1.3 + gGlint * g);
}

float arcLayer(vec2 p, float S, float seed, float amount) {
    vec2 g = p * S, ip = floor(g + 0.5) - 1.0, fp = g - ip; float acc = 0.0;   // strokes stay within half a cell of home: four cells can reach a pixel
    for (int j = ZERO; j <= 1; j++) for (int i = ZERO; i <= 1; i++) {
        vec2 c = vec2(float(i), float(j)), id = ip + c + seed;
        vec2 h = hash22(id), h2 = hash22(id + 19.7);
        float vis = smoothstep(0.0, 0.25, amount * 1.25 - h2.x);
        if (vis < 0.002) continue;
        vec2 q = fp - c - (0.25 + 0.5 * h);
        float R = 0.14 + 0.36 * h2.y;
        float lq = length(q), reach = (gW + gPx) * S;
        if (abs(lq - R * 1.05) > R * 0.06 + reach) continue;       // nowhere near this arc's circle
        float ang = (h.x - 0.5) * 1.6 + step(0.82, h.y) * PI;       // mostly domes, a few hanging loops
        float ap = 0.45 + 1.2 * fract(h.y * 7.0);
        float cs = cos(ang), sn = sin(ang);
        vec2 qr = vec2(cs * q.x - sn * q.y, sn * q.x + cs * q.y); qr.x = abs(qr.x);
        vec2 sc = vec2(sin(ap), cos(ap));
        float l = length(qr);
        float R2 = R * (1.045 + 0.05 * h2.x);                       // a key drags two or three lines at once
        float d = (sc.y * qr.x < sc.x * qr.y) ? min(abs(l - R), abs(l - R2)) : min(length(qr - sc * R), length(qr - sc * R2));
        vec2 tg = vec2(-q.y, q.x) * inversesqrt(dot(q, q) + 1e-5);
        acc += stroke(p, d / S, tg, vis * (0.45 + 0.55 * h2.x));
    }
    return acc;
}

float spikeLayer(vec2 p, float S, float seed, float amount) {
    vec2 g = p * S, ip = floor(g + 0.5) - 1.0, fp = g - ip; float acc = 0.0;   // strokes stay within half a cell of home: four cells can reach a pixel
    for (int j = ZERO; j <= 1; j++) for (int i = ZERO; i <= 1; i++) {
        vec2 c = vec2(float(i), float(j)), id = ip + c + seed;
        vec2 h = hash22(id), h2 = hash22(id + 41.3);
        float vis = smoothstep(0.0, 0.25, amount * 1.25 - h2.x);
        if (vis < 0.002) continue;
        vec2 q = fp - c - (0.4 + 0.2 * h);
        if (dot(q, q) > 0.42) continue;
        float lean = (h.x - 0.5) * 0.7; float cs = cos(lean), sn = sin(lean);
        q = vec2(cs * q.x - sn * q.y, sn * q.x + cs * q.y);
        float wx = 0.010 + 0.022 * h2.y, hy = 0.10 + 0.32 * h.y;
        vec2 a = vec2(-3.5 * wx, -hy * hash21(id + 0.5));
        for (int k = ZERO + 1; k < 8; k++) {
            float sgn = ((k & 1) == 1) ? 1.0 : -1.0;
            float hk = hash21(id + float(k) * 3.7);
            vec2 b = vec2((float(k) - 3.5 + 0.8 * (hk - 0.5)) * wx, (sgn * hk * hk - 0.25 + 0.5 * hash21(id + float(k) * 9.1)) * hy);   // uneven peaks: a seismograph, not letters
            vec2 pa = q - a, ba = b - a;
            float t = clamp(dot(pa, ba) / dot(ba, ba), 0.0, 1.0);
            float d = length(pa - ba * t);
            vec2 tg = normalize(vec2(cs * ba.x + sn * ba.y, -sn * ba.x + cs * ba.y));
            acc += stroke(p, d / S, tg, vis * (0.5 + 0.5 * h2.y));
            a = b;
        }
    }
    return acc;
}

float hairLayer(vec2 p, float S, float seed, float amount) {
    vec2 g = p * S, ip = floor(g + 0.5) - 1.0, fp = g - ip; float acc = 0.0;   // strokes stay within half a cell of home: four cells can reach a pixel
    for (int j = ZERO; j <= 1; j++) for (int i = ZERO; i <= 1; i++) {
        vec2 c = vec2(float(i), float(j)), id = ip + c + seed;
        vec2 h = hash22(id), h2 = hash22(id + 7.9);
        float vis = smoothstep(0.0, 0.25, amount * 1.25 - h2.x);
        if (vis < 0.002) continue;
        vec2 q = fp - c - (0.3 + 0.4 * h);
        float ang = 1.35 + (h2.y - 0.5) * 1.9;
        vec2 dir = vec2(cos(ang), sin(ang));
        float len = 0.18 + 0.30 * h.y;
        float t = clamp(dot(q, dir), -len, len);
        float d = length(q - dir * t);
        acc += stroke(p, d / S, dir, vis * (0.25 + 0.5 * h.x));
    }
    return acc;
}

void main() {
    vec2 uv = (2.0 * gl_FragCoord.xy - RENDERSIZE) / RENDERSIZE.y;
    float asp = RENDERSIZE.x / RENDERSIZE.y;
    float bass = audioReact * audioBass;
    float travel = ACC_trainSpeed + 0.35 * sin(ACC_trainSpeed * 0.31);   // the train surges and eases a little

    // what is behind the glass: a dark wall streaming past, now and then a station
    float st = station * smoothstep(0.55, 0.95, sin(travel * 0.11 - 1.2));
    float wall = vnoise(vec2(uv.x * 0.35 + travel * 2.6, uv.y * 26.0 + 0.1 * uv.x));
    float wall2 = vnoise(vec2(uv.x * 0.9 + travel * 1.7, uv.y * 7.0));
    float cols = smoothstep(0.35, 0.65, vnoise(vec2(uv.x * 0.8 + travel * 2.2, 3.0)));
    vec3 bg = vec3(0.010, 0.011, 0.013) * tunnel * (0.5 + 1.6 * wall * wall2) * (0.4 + 0.6 * cols);
    float band = exp(-pow((uv.y - 0.05 - 0.05 * uv.x) / 0.42, 2.0));
    bg += st * band * vec3(0.16, 0.17, 0.165) * (0.35 + 0.65 * cols) * (0.7 + 0.3 * wall);
    bg += st * exp(-pow((uv.y - 0.36 - 0.05 * uv.x) / 0.035, 2.0)) * stationColor.rgb * 0.10 * (0.5 + 0.5 * cols);

    // tube lights in three depths
    float back = 0.0; vec3 lights = vec3(0.0);
    float gain = 1.0 + 0.45 * bass;
    for (int i = ZERO; i < 3; i++) {
        float fi = float(i);
        float y0 = 0.52 - 0.50 * fi + 0.06 * fi * fi, slope = 0.10 - 0.035 * fi;
        float speed = 1.0 - 0.33 * fi, gap = (2.7 - 0.5 * fi) * lightGap;
        float len = 0.46 - 0.12 * fi, th = 0.030 - 0.008 * fi, br = (1.0 - 0.28 * fi) * (1.0 + 0.6 * st);
        float u = uv.x + travel * speed * 2.4 + fi * 0.83;
        float cell = floor(u / gap), loc = u - (cell + 0.5) * gap;
        float hI = 0.45 + 0.55 * hash21(vec2(cell, fi * 7.0 + 3.0));
        float dy = uv.y - (y0 + slope * uv.x);
        float along = smoothstep(len * 1.5, len * 0.55, abs(loc));
        float core = along * exp(-pow(dy / th, 2.0));
        float halo = smoothstep(len * 2.6, 0.0, abs(loc)) * (0.10 / (1.0 + pow(dy / 0.07, 2.0)) + 0.03 / (1.0 + pow(dy / 0.3, 2.0)));
        float b = br * hI * gain * (core * 2.4 + halo);
        back += b; lights += lightColor.rgb * b;
        gL[i] = vec3(uv.x - loc, y0 + slope * (uv.x - loc), br * hI * gain);
    }
    // touch: a finger on the glass is a small warm light; a moving finger throws it further
    float present = clamp(max(mouseDown, pinchHold), 0.0, 1.0) * touchReact;
    vec2 m = (2.0 * mousePos - 1.0) * vec2(asp, 1.0);
    gL[3] = vec3(m, present * (2.6 + 6.0 * length(mouseDelta)));
    float fd = length(uv - m);
    float finger = present * (0.10 / (1.0 + pow(fd / 0.10, 2.0)));

    gPx = 2.0 / RENDERSIZE.y;
    gW = scratchWidth * gPx * 0.55;
    gBack = back + finger * 3.0;
    gGlint = glint;
    gEtch = etch * (0.25 + 0.75 * vnoise(uv * 3.0 + 4.0));         // the etch is uneven, like wear

    float sS = scratchScale;
    float s = 0.0;
    s += 1.00 * arcLayer(uv + vec2(0.9, 0.4), 0.48 * sS, 113.0, arcs);
    s += 1.00 * arcLayer(uv + vec2(0.3, 0.1), 0.85 * sS, 0.0, arcs);
    s += 0.80 * arcLayer(uv, 1.9 * sS, 31.0, arcs);
    s += 0.50 * arcLayer(uv, 4.1 * sS, 57.0, arcs * 0.8);
    s += 0.90 * spikeLayer(uv, 1.5 * sS, 11.0, spikes);
    s += 0.60 * spikeLayer(uv + 0.37, 3.1 * sS, 73.0, spikes * 0.8);
    float hair = hairLayer(uv, 0.8 * sS, 5.0, hairlines) + hairLayer(uv + 0.6, 1.7 * sS, 23.0, hairlines) + 0.7 * hairLayer(uv + 0.21, 3.7 * sS, 91.0, hairlines);
    s += hair * (0.8 + 1.2 * audioReact * audioHigh);
    s *= 0.6 + 0.4 * vnoise(uv * 55.0);                             // chipped, not drawn with a ruler

    vec3 col = bg + lights + lightColor.rgb * finger;
    col += mix(scratchColor.rgb, lightColor.rgb, 0.35) * s;

    // window frame: rubber gasket, then brushed steel that takes a little of the passing light
    vec2 hs = vec2(asp + 0.30, 1.12), dq = abs(uv - vec2(0.52, -0.26)) - hs + 0.32;
    float sd = length(max(dq, 0.0)) + min(max(dq.x, dq.y), 0.0) - 0.32;
    float inGlass = 1.0 - frame * smoothstep(-gPx, gPx, sd);
    float gasket = smoothstep(0.0, 0.03, sd) * smoothstep(0.075, 0.045, sd);
    float brushed = vnoise(vec2(uv.x * 3.0, uv.y * 240.0)) * 0.5 + vnoise(vec2(uv.x * 9.0, uv.y * 90.0)) * 0.5;
    vec3 steel = vec3(0.05, 0.052, 0.056) * (0.5 + brushed) * (1.0 + 4.0 * back + 2.0 * st) * (1.0 - 0.92 * gasket);
    steel += vec3(0.5, 0.52, 0.55) * exp(-pow((sd - 0.085) / 0.012, 2.0)) * (0.10 + 0.8 * back);
    col = mix(steel, col, inGlass);
    col *= mix(1.0, smoothstep(-0.30, 0.0, -abs(sd)) * 0.5 + 0.5, frame * inGlass);   // glass darkens toward the gasket

    col *= exposure;
    col *= 1.0 - 0.18 * dot(uv * 0.5, uv * 0.5);
    col = pow(aces(col), vec3(1.0 / 2.2));
    col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
    gl_FragColor = vec4(col, 1.0);
}
