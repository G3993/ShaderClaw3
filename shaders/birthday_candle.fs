/*{
  "DESCRIPTION": "Birthday Candle — thirty striped birthday candles on a frosted cake, each with its own flickering teardrop flame (blue root, white core, orange tongue) and warm glow that lights the wax, frosting and room. Wind leans every flame, Blow puts them out one by one with smoke curls. Bass makes the flames jump, highs brighten the cores.",
  "CREDIT": "ShaderClaw3",
  "CATEGORIES": [
    "Generator",
    "Audio Reactive"
  ],
  "INPUTS": [
    { "NAME": "speed",       "LABEL": "Speed",         "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0,  "MAX": 3.0 },
    { "NAME": "candleCount", "LABEL": "Candles",       "TYPE": "float", "DEFAULT": 30.0, "MIN": 1.0,  "MAX": 30.0 },
    { "NAME": "flameHeight", "LABEL": "Flame Height",  "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.3,  "MAX": 2.0 },
    { "NAME": "flicker",     "LABEL": "Flicker",       "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0,  "MAX": 2.5 },
    { "NAME": "wind",        "LABEL": "Wind",          "TYPE": "float", "DEFAULT": 0.0,  "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "blow",        "LABEL": "Blow Out",      "TYPE": "float", "DEFAULT": 0.0,  "MIN": 0.0,  "MAX": 1.0 },
    { "NAME": "glowAmount",  "LABEL": "Glow",          "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0,  "MAX": 2.5 },
    { "NAME": "roomLight",   "LABEL": "Room Light",    "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0,  "MAX": 1.0 },
    { "NAME": "candleHue",   "LABEL": "Candle Colors", "TYPE": "float", "DEFAULT": 0.0,  "MIN": 0.0,  "MAX": 1.0 },
    { "NAME": "cakeHue",     "LABEL": "Cake Color",    "TYPE": "float", "DEFAULT": 0.93, "MIN": 0.0,  "MAX": 1.0 },
    { "NAME": "audioReact",  "LABEL": "Audio Reactivity", "TYPE": "float", "GROUP": "Audio Reactivity", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/

#define N 30

float hash11(float n) { return fract(sin(n * 127.1) * 43758.5453); }
float hash21(vec2 p) { return fract(sin(dot(p, vec2(41.3, 289.1))) * 43758.5453); }
float noise1(float x) { float i = floor(x), f = fract(x); f = f * f * (3.0 - 2.0 * f); return mix(hash11(i), hash11(i + 1.0), f); }
float vnoise(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1, 0)), f.x), mix(hash21(i + vec2(0, 1)), hash21(i + vec2(1, 1)), f.x), f.y);
}
vec3 hsv(float h, float s, float v) {
    vec3 k = clamp(abs(fract(h + vec3(0.0, 2.0 / 3.0, 1.0 / 3.0)) * 6.0 - 3.0) - 1.0, 0.0, 1.0);
    return v * mix(vec3(1.0), k, s);
}

// cake top ellipse
const vec2 kTopC = vec2(0.0, -0.12);
const vec2 kTopR = vec2(0.60, 0.13);

// candle i: base point on the cake top (3 rings: 14 + 10 + 6)
vec2 candleBase(int i, out float depth) {
    float fi = float(i);
    float ring, idx, cnt, ph;
    if (i < 14)      { ring = 0.86; idx = fi;        cnt = 14.0; ph = 0.11; }
    else if (i < 24) { ring = 0.56; idx = fi - 14.0; cnt = 10.0; ph = 0.31; }
    else             { ring = 0.24; idx = fi - 24.0; cnt = 6.0;  ph = 0.05; }
    float a = 6.28318 * (idx + ph) / cnt;
    vec2 b = kTopC + vec2(cos(a) * kTopR.x, sin(a) * kTopR.y) * ring;
    depth = (b.y - (kTopC.y - kTopR.y)) / (2.0 * kTopR.y);   // 0 = front, 1 = back
    return b;
}

void main() {
    vec2 res = RENDERSIZE.xy;
    vec2 p = (gl_FragCoord.xy - 0.5 * res) / res.y * 1.12 + vec2(0.0, -0.3);   // frame cake + plate
    float t = TIME * speed;
    float ar = audioReact;
    // gentle: compressed + capped so a loud mic never blows the flames out of scale
    float bass = 0.6 * sqrt(clamp(audioBass, 0.0, 1.0)) * ar, high = 0.5 * clamp(audioHigh, 0.0, 1.0) * ar, lvl = 0.5 * clamp(audioLevel, 0.0, 1.0) * ar;
    int count = int(clamp(floor(candleCount + 0.5), 1.0, 30.0));

    // ── room ────────────────────────────────────────────────────────────
    vec3 col = mix(vec3(0.012, 0.008, 0.02), vec3(0.06, 0.035, 0.03), smoothstep(-0.6, 0.5, p.y)) * (0.4 + roomLight);
    // soft bokeh lights behind
    for (int k = 0; k < 9; k++) {
        float fk = float(k);
        vec2 c = vec2((hash11(fk * 3.1) - 0.5) * 1.9, 0.12 + hash11(fk * 7.7) * 0.36);
        c.x += sin(t * 0.07 + fk) * 0.02;
        float r = 0.05 + hash11(fk * 1.3) * 0.07;
        float d = length(p - c);
        vec3 bc = hsv(0.06 + hash11(fk * 5.3) * 0.12, 0.6, 1.0);
        col += bc * smoothstep(r, r * 0.8, d) * 0.05 * roomLight * (0.7 + 0.3 * sin(t * 0.5 + fk));
    }

    // total live flame light (for cake/room illumination)
    float lit = 0.0;
    for (int i = 0; i < N; i++) {
        if (i >= count) break;
        float out_ = smoothstep(0.0, 0.04, blow * 1.08 - hash11(float(i) * 9.3));
        lit += 1.0 - out_;
    }
    float litF = lit / 30.0;
    vec3 warm = vec3(1.0, 0.62, 0.28);

    // ── cake ────────────────────────────────────────────────────────────
    float cakeBot = -0.52;
    vec2 q = (p - kTopC) / kTopR;
    float topE = length(q);
    float inSide = step(abs(p.x), kTopR.x) * step(cakeBot, p.y) * step(p.y, kTopC.y);
    float sideBottom = cakeBot + kTopR.y * sqrt(max(0.0, 1.0 - (p.x / kTopR.x) * (p.x / kTopR.x)));
    inSide *= step(p.y, kTopC.y) * step(sideBottom - kTopR.y, p.y);
    // side wall (curved bottom edge)
    float sideMask = step(abs(p.x), kTopR.x) * step(p.y, kTopC.y) *
                     step(cakeBot - kTopR.y * sqrt(max(0.0, 1.0 - pow(p.x / kTopR.x, 2.0))), p.y);
    // plate
    vec2 pq = (p - vec2(0.0, cakeBot - 0.03)) / vec2(0.78, 0.17);
    float plate = smoothstep(1.0, 0.97, length(pq));
    col = mix(col, vec3(0.75, 0.74, 0.78) * (0.15 + 0.5 * litF * glowAmount + 0.1 * roomLight) * (0.6 + 0.4 * smoothstep(-0.6, 0.6, pq.y)), plate);
    if (sideMask > 0.5) {
        float sx = p.x / kTopR.x;
        float shade = sqrt(max(0.0, 1.0 - sx * sx));
        vec3 cake = hsv(cakeHue, 0.42, 0.95);
        // frosting drips from the top edge
        float edgeY = kTopC.y - kTopR.y * shade;
        float drip = 0.035 + 0.05 * pow(noise1(p.x * 22.0), 2.0) + 0.02 * vnoise(vec2(p.x * 60.0, 1.0));
        float frost = step(edgeY - drip, p.y);
        vec3 c = mix(cake, vec3(0.98, 0.95, 0.92), frost);
        // piped band near bottom
        float band = smoothstep(0.012, 0.0, abs(p.y - (cakeBot + 0.035 - kTopR.y * shade)));
        c = mix(c, vec3(0.98, 0.95, 0.92), band * 0.8);
        float light = 0.18 + roomLight * 0.25 + litF * glowAmount * (0.55 + 0.25 * shade);
        col = c * light * (0.45 + 0.55 * shade);
    }
    if (topE < 1.0) {
        vec3 c = vec3(0.98, 0.95, 0.92);
        // sprinkles
        vec2 sg = p * 55.0;
        vec2 cell = floor(sg);
        float h = hash21(cell);
        vec2 off = vec2(hash21(cell + 3.7), hash21(cell + 9.1)) - 0.5;
        vec2 sp = fract(sg) - 0.5 - off * 0.4;
        float ang = h * 6.28;
        sp = mat2(cos(ang), -sin(ang), sin(ang), cos(ang)) * sp;
        float spr = step(h, 0.35) * smoothstep(0.1, 0.05, length(sp * vec2(1.0, 3.2)));
        c = mix(c, hsv(fract(h * 7.0), 0.75, 1.0), spr);
        float light = 0.22 + roomLight * 0.25 + litF * glowAmount * 0.85;
        col = c * light * (0.8 + 0.2 * (1.0 - topE));
    }

    // ── candles: painter's order by depth (back first) ─────────────────
    vec3 glowSum = vec3(0.0);
    float bestDepth = 9.0;
    vec3 candleCol = vec3(0.0);
    float candleA = 0.0;
    for (int i = 0; i < N; i++) {
        if (i >= count) break;
        float fi = float(i);
        float depth;
        vec2 b = candleBase(i, depth);
        float sc = mix(1.0, 0.72, depth);
        float w = 0.0135 * sc, h = 0.15 * sc;
        vec2 d = p - b;
        float out_ = smoothstep(0.0, 0.04, blow * 1.08 - hash11(fi * 9.3));
        float on = 1.0 - out_;

        // body
        if (abs(d.x) < w && d.y > 0.0 && d.y < h && depth < bestDepth) {
            float u = d.x / w;
            float hue = fract(candleHue + hash11(fi * 2.7) * 0.85);
            vec3 base = hsv(hue, 0.55, 1.0);
            float stripe = step(0.5, fract((d.y + d.x * 1.6) / (0.03 * sc)));
            vec3 c = mix(base, vec3(1.0, 0.98, 0.95), stripe);
            float cyl = sqrt(max(0.0, 1.0 - u * u));
            float topLight = smoothstep(h * 0.4, h, d.y);
            float light = 0.25 + roomLight * 0.3 + litF * glowAmount * 0.5 + on * topLight * 0.7 * glowAmount;
            c *= light * (0.45 + 0.55 * cyl);
            c += vec3(1.0) * pow(max(0.0, 1.0 - abs(u + 0.35) * 3.0), 6.0) * 0.25 * light;   // spec
            candleCol = c; candleA = 1.0; bestDepth = depth;
        }
        // wick
        vec2 wb = b + vec2(0.0, h);
        if (abs(d.x) < 0.0018 * sc + 0.0006 && d.y >= h && d.y < h + 0.014 * sc && depth < bestDepth + 0.001) {
            candleCol = mix(vec3(0.05), vec3(1.0, 0.4, 0.1), on * 0.6 * smoothstep(h + 0.014 * sc, h + 0.004 * sc, d.y));
            candleA = 1.0; bestDepth = depth;
        }

        // flame
        float tf = t * (1.0 + hash11(fi * 4.1) * 0.4) + fi * 17.0;
        float fl = flicker * (1.0 + bass * 0.8);
        float jump = 1.0 + 0.18 * fl * (noise1(tf * 3.0) - 0.5) + bass * 0.45 + lvl * 0.2;
        float fh = 0.055 * sc * flameHeight * jump * on;
        vec2 fb = wb + vec2(0.0, 0.006 * sc);
        if (fh > 0.0005) {
            vec2 fq = (p - fb) / vec2(fh * 0.42, fh);
            float lean = (wind + 0.12 * fl * (noise1(tf * 2.1 + 5.0) - 0.5) - blow * 0.8 * on) * 0.9;
            fq.x -= lean * fq.y * fq.y;
            fq.x += 0.12 * fl * sin(tf * 9.0 + fq.y * 4.0) * fq.y;
            vec2 r = vec2(fq.x * (1.0 + max(fq.y, 0.0) * 1.4), fq.y - 0.38);
            r.y *= (r.y > 0.0) ? 0.62 : 1.35;
            float fd = length(r);
            float body = smoothstep(0.62, 0.42, fd);
            float core = smoothstep(0.38, 0.12, length(vec2(r.x * 1.3, r.y + 0.08)));
            float blue = smoothstep(0.35, 0.05, length(vec2(r.x * 1.1, (fq.y - 0.02) * 2.2))) * smoothstep(0.35, 0.0, fq.y);
            vec3 fc = vec3(1.0, 0.45, 0.08) * body;
            fc = mix(fc, vec3(1.0, 0.85, 0.5), smoothstep(0.55, 0.25, fd) * body);
            fc = mix(fc, vec3(1.0, 0.98, 0.92) * (1.0 + high), core);
            fc = mix(fc, vec3(0.25, 0.45, 1.0), blue * 0.6);
            glowSum += fc * 1.4;
            // halo
            float gd = length((p - fb - vec2(0.0, fh * 0.4)) / vec2(1.0, 1.25));
            glowSum += warm * (0.0035 * sc * glowAmount * (1.0 + bass)) / (gd * gd + 0.0012) * 0.03 * jump;
        }
        // smoke after blow-out
        if (out_ > 0.01) {
            float age = out_;
            vec2 sq = p - wb;
            if (sq.y > 0.0 && sq.y < 0.3) {
                float sx = sq.x - 0.03 * sin(sq.y * 25.0 - t * 2.0 + fi) * sq.y * 6.0 - wind * sq.y * 0.5;
                float sm = smoothstep(0.004 + sq.y * 0.04, 0.0, abs(sx)) * smoothstep(0.3, 0.02, sq.y);
                sm *= vnoise(vec2(sx * 80.0, sq.y * 20.0 - t * 1.5)) * age * (1.0 - smoothstep(0.85, 1.0, blow));
                glowSum += vec3(0.55, 0.55, 0.6) * sm * 0.35;
            }
        }
    }
    col = mix(col, candleCol, candleA);
    col += glowSum;
    // overall warm bloom over the cake
    float bloomD = length((p - vec2(0.0, kTopC.y + 0.14)) / vec2(1.4, 1.0));
    col += warm * exp(-bloomD * 3.2) * 0.22 * litF * glowAmount * (1.0 + bass * 0.6);

    // tone map + vignette
    col = 1.0 - exp(-col * 1.15);
    vec2 vp = (gl_FragCoord.xy - 0.5 * res) / res.y;
    col *= 1.0 - 0.45 * dot(vp * vec2(0.6, 0.9), vp * vec2(0.6, 0.9));
    col = pow(col, vec3(0.92));
    gl_FragColor = vec4(col, 1.0);
}
