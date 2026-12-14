/*{
  "DESCRIPTION": "Thunder: a rolling storm ceiling over a dark skyline and its river. Lightning draws itself down out of the cloud as a branching violet-white channel, lights the cloud around it from inside and fades over seconds, its glow lingering in the vapour and on the water; it swells and decays, it never flashes the frame. Bass breathes sheet-light inside the clouds, highs lift the window lights, a touch calls a small arc down to the finger.",
  "CREDIT": "shader-line / Shades of New York (card 080A Thunder): domain-warped fbm cloud deck, noise-displaced bolt channels with branches and eased leader growth, slot-timed strikes with smooth attack/decay envelopes, hashed skyline, mirrored rippled water, ACES",
  "CATEGORIES": ["Generator", "Shades of New York", "2D", "Weather", "Skyline"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "stormRate",   "LABEL": "Strike Rate",      "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.35, "GROUP": "Scene" },
    { "NAME": "cloudSpeed",  "LABEL": "Cloud Drift",      "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.25, "GROUP": "Scene" },
    { "NAME": "boltPower",   "LABEL": "Lightning",        "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Storm" },
    { "NAME": "branching",   "LABEL": "Branches",         "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.8,  "GROUP": "Storm" },
    { "NAME": "afterglow",   "LABEL": "Cloud Afterglow",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Storm" },
    { "NAME": "cloudCover",  "LABEL": "Cloud Cover",      "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.7,  "GROUP": "Storm" },
    { "NAME": "rain",        "LABEL": "Rain",             "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.35, "GROUP": "Storm" },
    { "NAME": "stormColor",  "LABEL": "Storm Sky Colour", "TYPE": "color", "DEFAULT": [0.40, 0.44, 0.60, 1.0],     "GROUP": "Storm" },
    { "NAME": "skylineAmt",  "LABEL": "Skyline",          "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "City" },
    { "NAME": "cityLights",  "LABEL": "Window Lights",    "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.8,  "GROUP": "City" },
    { "NAME": "horizon",     "LABEL": "Waterline",        "TYPE": "float", "MIN": -0.95, "MAX": -0.2, "DEFAULT": -0.62, "GROUP": "City" },
    { "NAME": "windowWarm",  "LABEL": "Window Colour (Warm)", "TYPE": "color", "DEFAULT": [1.0, 0.66, 0.30, 1.0],  "GROUP": "City" },
    { "NAME": "windowCool",  "LABEL": "Window Colour (Cool)", "TYPE": "color", "DEFAULT": [0.65, 0.80, 1.0, 1.0],  "GROUP": "City" },
    { "NAME": "tint",        "LABEL": "Lightning Colour", "TYPE": "color", "DEFAULT": [0.66, 0.62, 1.0, 1.0],       "GROUP": "Light" },
    { "NAME": "exposure",    "LABEL": "Exposure",         "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "audioReact",  "LABEL": "Audio Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" }
  ],
  "PASSES": [ { } ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_stormRate (TIME * stormRate)
#define ACC_cloudSpeed (TIME * cloudSpeed)


#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;

float hash11(float p) { p = fract(p * 0.1031); p *= p + 33.33; p *= p + p; return fract(p); }
float hash21(vec2 p) { vec3 q = fract(vec3(p.xyx) * 0.1031); q += dot(q, q.yzx + 33.33); return fract((q.x + q.y) * q.z); }
float vnoise(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x), mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}
float n1(float x) { float i = floor(x), f = fract(x); f = f * f * (3.0 - 2.0 * f); return mix(hash11(i), hash11(i + 1.0), f); }
float fbm(vec2 p) {
    float a = 0.5, s = 0.0;
    for (int i = ZERO; i < 5; i++) { s += a * vnoise(p); p = p * 2.03 + vec2(11.3, 7.1); a *= 0.5; }
    return s;
}
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
vec3 aces(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

float gAsp, gPx;

float wander(float tt, float seed) {
    float a = (n1(tt * 3.0 + seed) - 0.5) * 0.26 + (n1(tt * 9.0 + seed * 1.7) - 0.5) * 0.13
            + (n1(tt * 27.0 + seed * 2.3) - 0.5) * 0.04 + (n1(tt * 75.0 + seed * 3.1) - 0.5) * 0.010;
    return a * smoothstep(0.0, 0.12, tt);
}
// one strike. returns x = hot core, y = soft halo. grow 0..1: how far the leader has reached. origin/foot are written out.
vec2 strike(vec2 p, float seed, float grow, out vec2 origin, out vec2 foot) {
    float h1 = hash11(seed), h2 = hash11(seed + 1.3), h3 = hash11(seed + 2.7);
    float y0 = 0.78 + 0.18 * h2, y1 = horizon + 0.22 + 0.55 * h3 * h3;
    float x0 = (h1 - 0.5) * 1.6 * gAsp, x1 = x0 + (h3 - 0.5) * 1.1;
    origin = vec2(x0, y0); foot = vec2(x1, y1);
    float tt = (y0 - p.y) / (y0 - y1);
    float core = 0.0, halo = 0.0;
    float w = 0.0040 + gPx;
    if (tt > -0.05 && tt < 1.05) {
        float reach = smoothstep(0.0, 0.03, tt) * smoothstep(grow * 1.08, grow * 1.08 - 0.07, tt);
        float bx = mix(x0, x1, tt) + wander(tt, seed * 13.0);
        // true distance to a leaning channel: divide by its slope so sideways runs do not fatten
        float dxdt = (mix(x0, x1, tt + 0.05) + wander(tt + 0.05, seed * 13.0) - bx) / (0.05 * (y0 - y1));
        float d = abs(p.x - bx) / min(sqrt(1.0 + dxdt * dxdt), 1.5);
        float taper = 1.0 - 0.45 * tt;
        core += reach * taper * w / (d + w) * smoothstep(w * 14.0, 0.0, d);
        halo += reach * taper * 0.020 / (d + 0.020);
        // branches: thinner, shorter, leaning away, fading to their tips
        for (int j = ZERO; j < 4; j++) {
            float fj = float(j);
            float hb = hash11(seed * 3.1 + fj * 7.7), hc = hash11(seed * 5.3 + fj * 2.9);
            float tb = 0.12 + 0.62 * hb, len = 0.16 + 0.26 * hc;
            float s = (tt - tb) / len;
            if (s > 0.0 && s < 1.0) {
                float dir = hc > 0.5 ? 1.0 : -1.0;
                float rootX = mix(x0, x1, tb) + wander(tb, seed * 13.0);
                float bxj = rootX + dir * s * len * (0.45 + 0.5 * hb) + (n1(s * 5.0 + seed + fj * 9.0) - 0.5) * 0.06 * s
                          + (n1(s * 16.0 + seed * 2.0 + fj) - 0.5) * 0.014 * s;
                float dj = abs(p.x - bxj) * 0.78;
                float fade = pow(1.0 - s, 1.3) * 0.55 * branching * smoothstep(grow * 1.08, grow * 1.08 - 0.07, tt);
                float wj = w * 0.75;
                core += fade * wj / (dj + wj) * smoothstep(wj * 14.0, 0.0, dj);
                halo += fade * 0.010 / (dj + 0.010);
            }
        }
    }
    return vec2(core, halo);
}

// height of the roofline above the water at x, for one layer
float roofline(float x, float cw, float seed, float lo, float hi, out float id, out float fx) {
    float c = x / cw + seed * 17.0;
    id = floor(c); fx = fract(c);
    float h = lo + (hi - lo) * pow(hash11(id + seed), 2.2);
    float inner = smoothstep(0.18, 0.20, fx) * smoothstep(0.82, 0.80, fx);
    h += inner * 0.05 * hash11(id + 3.0) * step(0.4, hash11(id + 5.0));
    float mast = max(0.0, 1.0 - abs(fx - 0.5) / 0.05) * 0.16 * step(0.84, hash11(id + 9.0));
    float gap = step(0.90, hash11(id + 21.0));                           // a street between blocks
    return (h + mast) * (1.0 - gap * 0.85) * smoothstep(0.0, 0.05, fx) * smoothstep(1.0, 0.95, fx) + 0.012;
}

// everything above the water. ev*: x = seed, y = channel envelope, z = slower cloud-glow envelope, w = leader growth
vec3 world(vec2 p, vec4 evA, vec4 evB, vec4 evC, float tCloud, float bassSw, float highSw) {
    // ---- cloud deck ----
    vec2 cp = p * vec2(0.85, 1.25) + vec2(tCloud * 0.06, 0.0);
    vec2 wq = vec2(fbm(cp * 0.9 + vec2(0.0, tCloud * 0.03)), fbm(cp * 0.9 + vec2(5.2, 1.3) - tCloud * 0.02));
    float dens = fbm(cp * 1.25 + wq * 1.7 + vec2(tCloud * 0.03, 0.0));
    float dens2 = fbm(cp * 1.25 + wq * 1.7 + vec2(tCloud * 0.03, 0.0) + vec2(0.0, 0.10));     // a step upward: relief
    float cover = smoothstep(0.62 - 0.45 * cloudCover, 0.80 - 0.30 * cloudCover, dens + 0.20 * smoothstep(-0.3, 0.9, p.y));
    float relief = clamp((dens - dens2) * 4.0 + 0.5, 0.0, 1.0);
    // sky, cloud and haze are all shades of the storm colour input; the city glow follows the warm window colour
    vec3 sc = stormColor.rgb;
    vec3 skyC = mix(sc * vec3(0.04, 0.043182, 0.05), sc * vec3(0.01, 0.011364, 0.016667), smoothstep(-0.4, 0.9, p.y));
    vec3 cloudC = mix(sc * vec3(0.015, 0.015909, 0.02), sc * 0.1, relief * relief) * (0.4 + 1.0 * dens);
    // the city's own glow on the cloud bellies near the horizon
    cloudC += windowWarm.rgb * vec3(0.09, 0.075758, 0.1) * exp(-(p.y - horizon) * 3.2) * 0.35 * cityLights;
    vec3 col = mix(skyC, cloudC, cover);

    // ---- lightning: each strike lights the vapour around its channel from inside, and lingers ----
    vec3 lc = tint.rgb;
    vec3 lit = vec3(0.0);
    vec2 o, f;
    vec4 ev = evA;
    for (int k = ZERO; k < 3; k++) {
        if (k == 1) ev = evB; else if (k == 2) ev = evC;
        // ev: x = seed, y = channel envelope, z = glow envelope (slower), w = leader growth
        if (ev.y + ev.z < 0.0015) continue;
        vec2 cg = strike(p, ev.x, ev.w, o, f);
        vec2 mid = mix(o, f, 0.35);
        float dTop = length((p - o) * vec2(0.7, 1.0)), dMid = length((p - mid) * vec2(0.8, 0.9));
        float inner = exp(-dTop * dTop * 5.5) * 0.9 + exp(-dMid * dMid * 4.0) * 0.45 + exp(-dTop * dTop * 1.2) * 0.10;
        // vapour scatters: thick cloud glows, edges glow more
        float scat = cover * (0.10 + 2.2 * dens * relief * relief + 0.25 * dens) + (1.0 - cover) * 0.05;
        lit += lc * inner * scat * ev.z * 0.75 * afterglow;
        lit += (lc * 0.9 + 0.35) * cg.x * ev.y * 5.0 * boltPower;
        lit += lc * cg.y * ev.y * 0.55 * boltPower * (0.6 + 0.4 * cover);
    }
    // sheet light breathing deep in the deck with the bass: wide, soft, low
    float sheet = fbm(cp * 0.6 + vec2(3.0, tCloud * 0.05));
    lit += lc * cover * dens * smoothstep(0.35, 0.75, sheet) * 0.30 * bassSw;
    col += lit;

    // ---- rain: long soft streaks, only where there is light to catch ----
    vec2 rp = vec2(p.x * 60.0 + p.y * 9.0, p.y * 3.2 + tCloud * 0.0 + ACC_cloudSpeed * 2.2);
    float streak = smoothstep(0.72, 0.95, vnoise(rp)) * rain;
    col += (col * 1.2 + vec3(0.002, 0.003, 0.005)) * streak * 0.22;

    // ---- skyline: two ranks, far one hazed ----
    float y = p.y - horizon;
    float id, fx;
    float back = roofline(p.x + 3.0, 0.13, 2.0, 0.14, 0.86, id, fx) * skylineAmt;
    float aa = gPx * 1.5;
    float mBack = smoothstep(back + aa, back - aa, y);
    vec3 hazeC = sc * vec3(0.0275, 0.029545, 0.035) + lit * 0.12;
    vec2 wc = vec2(fx * 6.0, y / 0.021);
    float wl = step(0.80, hash21(vec2(id * 7.0 + floor(wc.x), floor(wc.y)))) * smoothstep(0.12, 0.3, fract(wc.x)) * smoothstep(0.88, 0.7, fract(wc.x))
             * smoothstep(0.15, 0.35, fract(wc.y)) * smoothstep(0.85, 0.65, fract(wc.y));
    vec3 backC = hazeC + windowCool.rgb * vec3(0.846154, 0.75, 0.8) * wl * 0.10 * cityLights * (1.0 + 0.8 * highSw);
    col = mix(col, backC, mBack);
    float id2, fx2;
    float front = roofline(p.x, 0.20, 5.0, 0.07, 0.50, id2, fx2) * skylineAmt;
    float mFront = smoothstep(front + aa, front - aa, y);
    vec2 wc2 = vec2(fx2 * 9.0, y / 0.019);
    float h2 = hash21(vec2(id2 * 3.0 + floor(wc2.x), floor(wc2.y)));
    float wl2 = step(0.74, h2) * smoothstep(0.15, 0.32, fract(wc2.x)) * smoothstep(0.85, 0.68, fract(wc2.x))
              * smoothstep(0.2, 0.4, fract(wc2.y)) * smoothstep(0.8, 0.6, fract(wc2.y));
    vec3 winC = mix(windowWarm.rgb, windowCool.rgb, step(0.93, h2));
    vec3 frontC = vec3(0.006, 0.007, 0.010) + lit * 0.025 + winC * wl2 * 0.42 * cityLights * (1.0 + 0.8 * highSw);
    col = mix(col, frontC, mFront);
    // quay lights along the waterline
    float qx = fract(p.x * 30.0) - 0.5;
    float quay = exp(-y * y * 5000.0 - qx * qx * 30.0) * step(0.35, hash11(floor(p.x * 30.0))) * skylineAmt;
    col += windowWarm.rgb * vec3(1.0, 0.939394, 0.833333) * quay * 0.6 * cityLights;
    return col;
}

void main() {
    vec2 res = RENDERSIZE;
    gAsp = res.x / res.y; gPx = 2.0 / res.y;
    vec2 p = (2.0 * gl_FragCoord.xy - res) / res.y;
    float bassSw = audioReact * audioBass, highSw = audioReact * audioHigh;
    float tCloud = ACC_cloudSpeed * 4.0;

    // ---- three strike slots on unrelated clocks ----
    vec4 ev[3];
    float rateDiv = max(stormRate, 0.04);
    for (int k = ZERO; k < 3; k++) {
        float fk = float(k);
        float period = 2.3 + 1.25 * fk + 0.35 * fk * fk;                 // in knob-seconds
        float T = ACC_stormRate / period + 0.37 * fk + 0.15;
        float n = floor(T), u = fract(T);
        float seed = n * 7.13 + fk * 31.7 + 3.0;
        float fire = step(0.22, hash11(seed + 0.5));
        float tau = u * period / rateDiv;                                // seconds since this strike began
        float wrap = smoothstep(1.0, 0.82, u);
        float grow = smoothstep(0.0, 0.45, tau);                         // the leader walks down
        float attack = smoothstep(0.05, 0.50, tau);
        float again = 0.35 * smoothstep(0.9, 1.25, tau) * exp(-max(tau - 1.25, 0.0) * 2.4);   // a soft return stroke
        float chan = (attack * exp(-max(tau - 0.5, 0.0) * 1.9) + again) * fire * wrap;
        float glowE = (smoothstep(0.0, 0.7, tau) * exp(-max(tau - 0.7, 0.0) * 0.65) + 0.6 * again) * fire * wrap;
        ev[k] = vec4(seed, chan, glowE, grow);
    }
    // ---- touch: a small arc from the cloud above the finger down to it ----
    float press = clamp(max(mouseDown, pinchHold), 0.0, 1.0) * touchReact;
    vec2 mp = (2.0 * mousePos - 1.0) * vec2(gAsp, 1.0);

    vec2 q = p;
    float water = smoothstep(horizon + gPx, horizon - gPx, p.y);
    float depth = max(horizon - p.y, 0.0);
    if (p.y < horizon) {
        float rip = (vnoise(vec2(p.x * 5.0, depth * 70.0 - tCloud * 0.5)) - 0.5) + 0.5 * (vnoise(vec2(p.x * 13.0, depth * 160.0 + tCloud * 0.7)) - 0.5);
        q = vec2(p.x + rip * (0.02 + 0.10 * depth), horizon + depth * 1.9 + rip * 0.02);
    }
    vec3 col = world(q, ev[0], ev[1], ev[2], tCloud, bassSw, highSw);

    // touch arc and its glow (drawn after, in screen space, so it meets the finger exactly)
    if (press > 0.001) {
        vec2 top = vec2(mp.x + 0.25 * sin(mp.x * 3.0 + 1.0), 0.95);
        float tt = clamp((top.y - p.y) / max(top.y - mp.y, 0.05), 0.0, 1.0);
        float within = step(mp.y, p.y);
        float seedT = floor(mp.x * 3.0) + 91.0;
        float bx = mix(top.x, mp.x, tt) + wander(tt, seedT + ACC_stormRate * 0.6) * sin(tt * PI) * 1.2;
        float d = abs(p.x - bx);
        float w = 0.0026 + gPx;
        float arc = (w / (d + w) * smoothstep(w * 14.0, 0.0, d) * 1.6 + 0.012 / (d + 0.012) * 0.25) * within * (0.35 + 0.65 * tt);
        vec2 dm = p - mp - mouseDelta * 1.5;
        float ball = exp(-dot(dm, dm) * 60.0) * 0.8 + exp(-dot(dm, dm) * 5.0) * 0.12;
        col += (tint.rgb * 0.9 + 0.25) * (arc * 0.8 + ball) * clamp(press, 0.0, 2.0) * 0.75;
    }

    // water: darker, slightly green-black, with slow horizontal bands
    float bands = 0.75 + 0.25 * vnoise(vec2(p.x * 2.0 + tCloud * 0.1, depth * 40.0));
    col = mix(col, col * vec3(0.50, 0.56, 0.62) * bands + vec3(0.003, 0.005, 0.008), water);

    vec2 vc = gl_FragCoord.xy / res - 0.5;
    col *= 1.0 - 0.6 * dot(vc, vc);
    col *= exposure;
    col = pow(aces(col), vec3(1.0 / 2.2));
    col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
    gl_FragColor = vec4(col, 1.0);
}
