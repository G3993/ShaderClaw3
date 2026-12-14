/*{
  "DESCRIPTION": "East River: the river seen from straight above as a woven pattern of working water. Ferries and gravel barges hold their lanes along slow S-curves, each dragging a V of foam and a fan of ripple arcs that cross the next lane's; the channels snake and the traffic never ends. A Boats knob fades the hulls away to leave pure wake pattern. Bass swells the wakes and foam, highs glint the chop, a finger stirs its own rings and foam into the water.",
  "CREDIT": "shader-line / Shades of New York (card 083B East River): lane-space Kelvin-style wake field (arms, wash, transverse arcs) summed over neighbouring lanes, lit as a height field with Fresnel sky and foam, simple hull SDFs, ACES",
  "CATEGORIES": ["Generator", "Shades of New York", "2D", "Pattern", "Water"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "boatSpeed",   "LABEL": "Traffic Speed",    "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Scene" },
    { "NAME": "snakeSpeed",  "LABEL": "Channel Snake Speed", "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.2, "GROUP": "Scene" },
    { "NAME": "curve",       "LABEL": "S-Curve",          "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 1.0,  "GROUP": "Scene" },
    { "NAME": "laneWidth",   "LABEL": "Lane Width",       "TYPE": "float", "MIN": 0.4, "MAX": 1.6, "DEFAULT": 0.8,  "GROUP": "Scene" },
    { "NAME": "boatGap",     "LABEL": "Boat Spacing",     "TYPE": "float", "MIN": 1.0, "MAX": 3.0, "DEFAULT": 1.5,  "GROUP": "Scene" },
    { "NAME": "boats",       "LABEL": "Boats",            "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Traffic" },
    { "NAME": "wakeAmount",  "LABEL": "Wake",             "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Traffic" },
    { "NAME": "foamAmount",  "LABEL": "Foam",             "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Traffic" },
    { "NAME": "ripples",     "LABEL": "Ripple Arcs",      "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Traffic" },
    { "NAME": "chop",        "LABEL": "Open-Water Chop",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 0.8,  "GROUP": "Traffic" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "tint",        "LABEL": "Water Colour",     "TYPE": "color", "DEFAULT": [0.01, 0.20, 0.23, 1.0],      "GROUP": "Light" },
    { "NAME": "skyColor",    "LABEL": "Sky Reflection",   "TYPE": "color", "DEFAULT": [0.20, 0.36, 0.50, 1.0],      "GROUP": "Light" },
    { "NAME": "foamColor",   "LABEL": "Foam Colour",      "TYPE": "color", "DEFAULT": [0.92, 0.96, 1.0, 1.0],       "GROUP": "Light" },
    { "NAME": "ferryColor",  "LABEL": "Ferry Roof",       "TYPE": "color", "DEFAULT": [0.10, 0.28, 0.55, 1.0],      "GROUP": "Traffic" },
    { "NAME": "bargeColor",  "LABEL": "Barge Rust",       "TYPE": "color", "DEFAULT": [0.22, 0.12, 0.08, 1.0],      "GROUP": "Traffic" },
    { "NAME": "lightAngle",  "LABEL": "Sun Angle",        "TYPE": "float", "MIN": -1.0, "MAX": 1.0, "DEFAULT": -0.4, "GROUP": "Light" },
    { "NAME": "exposure",    "LABEL": "Exposure",         "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "audioReact",  "LABEL": "Audio Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" }
  ],
  "PASSES": [ { } ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_boatSpeed (TIME * boatSpeed)
#define ACC_snakeSpeed (TIME * snakeSpeed)


#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;

float hash11(float p) { p = fract(p * 0.1031); p *= p + 33.33; p *= p + p; return fract(p); }
float hash21(vec2 p) { vec3 q = fract(vec3(p.xyx) * 0.1031); q += dot(q, q.yzx + 33.33); return fract((q.x + q.y) * q.z); }
float vnoise(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x), mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
vec3 aces(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

float gT, gSnake, gSwell, gTouch;
vec2 gTouchP, gTouchV;

float laneShift(float y) { return curve * (0.26 * sin(y * 1.55 + gSnake) + 0.07 * sin(y * 3.7 - gSnake * 1.3 + 1.0)); }
float laneSlope(float y) { return curve * (0.26 * 1.55 * cos(y * 1.55 + gSnake) + 0.07 * 3.7 * cos(y * 3.7 - gSnake * 1.3 + 1.0)); }

// where is boat k of lane ln relative to this point: a = sideways, b = ahead(+) / astern(-)
vec2 boatFrame(vec2 p, float sx, float cosT, float ln, float dk, out float kind, out float bid) {
    float hl = hash11(ln + 31.0);
    float speed = 0.55 + 0.5 * hl;
    float vv = (p.y - gT * speed) / boatGap + hl * 7.0 + 0.5 * mod(ln, 2.0);
    float k = floor(vv) + dk;
    kind = mod(ln, 2.0);
    bid = hash21(vec2(ln, k));
    float a = (sx - (ln + 0.5) * laneWidth) * cosT;
    float b = (vv - (k + 0.5)) * boatGap;
    return vec2(a, b);
}

// the disturbed water: returns height, writes foam
float waterH(vec2 p, out float foam) {
    float sx = p.x + laneShift(p.y);
    float cosT = 1.0 / sqrt(1.0 + pow(laneSlope(p.y), 2.0));
    float l0 = floor(sx / laneWidth);
    float h = 0.0; foam = 0.0;
    for (int dl = ZERO - 1; dl <= 1; dl++) for (int dk = ZERO; dk <= 1; dk++) {
        float kind, bid;
        vec2 ab = boatFrame(p, sx, cosT, l0 + float(dl), float(dk), kind, bid);
        float s = -ab.y - 0.10;                     // distance astern of the stern
        if (s < -0.25) continue;
        float a = ab.x;
        float big = mix(1.0, 1.25, kind) * (0.85 + 0.3 * bid);
        float live = smoothstep(1.5 * boatGap, 1.1 * boatGap, s) * smoothstep(-0.05, 0.12, s);
        float fade = exp(-s * 1.25) * live;
        float arm = 0.30 * s + 0.055 * big;
        float wA = 0.022 + 0.055 * s;
        float armF = exp(-pow((abs(a) - arm) / wA, 2.0)) * fade;
        float wash = exp(-pow(a / (0.035 * big + 0.09 * s), 2.0)) * exp(-s * 2.0) * live;
        float inside = smoothstep(arm + wA, arm - wA, abs(a));
        float arcs = sin((s + a * a / (s + 0.18) * 1.6) * 34.0);
        float amp = wakeAmount * gSwell * big;
        h += amp * (armF * 0.9 + wash * 0.35 + arcs * 0.30 * inside * fade * ripples);
        foam += amp * (armF * 0.95 + wash * 1.1 + inside * fade * smoothstep(0.35, 0.95, arcs) * 0.40 * ripples);
        // bow wave: a short bright curl thrown off the bow
        float bs = ab.y - 0.22 * big;
        float bow = exp(-pow((bs + a * a * 9.0) / 0.03, 2.0)) * smoothstep(0.16, 0.05, abs(a)) * boats;
        h += bow * 0.5; foam += bow * 0.8;
    }
    // touch: rings spreading from the finger, and a small wake if it is moving
    vec2 td = p - gTouchP;
    float tr = length(td);
    float ring = sin(tr * 36.0 - gT * 6.0 - TIME * 2.0) * exp(-tr * 2.6) * gTouch;
    h += ring * 0.7;
    foam += gTouch * (exp(-tr * tr * 30.0) * 0.9 + smoothstep(0.6, 1.0, ring) * 0.5);
    // open-water chop
    float c1 = vnoise(p * 7.0 + vec2(gT * 0.25, -gT * 0.4)), c2 = vnoise(p * 17.0 - vec2(gT * 0.5, gT * 0.3));
    h += chop * (0.10 * (c1 - 0.5) + 0.05 * (c2 - 0.5));
    return h;
}

float sdBox(vec2 p, vec2 b, float r) { vec2 d = abs(p) - b + r; return length(max(d, 0.0)) + min(max(d.x, d.y), 0.0) - r; }

void main() {
    vec2 res = RENDERSIZE;
    float asp = res.x / res.y, px = 2.0 / res.y;
    vec2 p = (2.0 * gl_FragCoord.xy - res) / res.y;
    gT = ACC_boatSpeed;
    gSnake = ACC_snakeSpeed * 0.5;
    gSwell = 1.0 + 0.30 * audioReact * audioBass;
    float press = clamp(max(mouseDown, pinchHold), 0.0, 1.0) * touchReact;
    gTouchP = (2.0 * mousePos - 1.0) * vec2(asp, 1.0) + mouseDelta * 1.5;
    gTouch = clamp(press, 0.0, 2.0);

    // ---- water as a lit height field ----
    float foam, fx, fy;
    float e = 0.006;
    float h0 = waterH(p, foam);
    float hx = waterH(p + vec2(e, 0.0), fx);
    float hy = waterH(p + vec2(0.0, e), fy);
    vec3 n = normalize(vec3((h0 - hx) / e * 0.06, (h0 - hy) / e * 0.06, 1.0));
    vec3 l = normalize(vec3(sin(lightAngle * 1.5), cos(lightAngle * 1.5) * 0.8, 0.75));
    vec3 v = vec3(0.0, 0.0, 1.0);
    float dif = clamp(dot(n, l), 0.0, 1.0);
    vec3 teal = tint.rgb, deep = tint.rgb * vec3(0.10, 0.20, 0.28);
    float shade = dot(n.xy, normalize(l.xy));
    float body = 0.5 + 0.5 * vnoise(p * 1.3 + vec2(0.0, gSnake));
    vec3 water = mix(deep, teal, clamp(0.22 + 1.6 * shade + 0.20 * h0 + 0.30 * (body - 0.5), 0.0, 1.0));
    water += teal * vec3(0.5, 1.0, 1.0) * clamp(shade * 2.2, 0.0, 1.0) * 0.32;       // sunlit faces of the ripples
    // the sky in the water: steel blue on every slope turned away
    float fre = pow(clamp(1.0 - n.z, 0.0, 1.0), 0.8);
    water = mix(water, skyColor.rgb, clamp(fre * 1.6 * clamp(0.5 - shade * 2.0, 0.0, 1.0), 0.0, 0.5));
    vec3 hv = normalize(l + v);
    float spec = pow(clamp(dot(n, hv), 0.0, 1.0), 70.0);
    water += vec3(1.0, 0.97, 0.9) * spec * 0.35 * (1.0 + 1.5 * audioReact * audioHigh);

    // foam: lumpy, brighter on the lit side, thinning to lace at its edges
    float lace = 0.55 * vnoise(p * 26.0 + vec2(0.0, -gT * 0.6)) + 0.45 * vnoise(p * 61.0 + 3.0);
    float fm = clamp(foam * foamAmount, 0.0, 1.6);
    float foamM = smoothstep(0.36, 0.74, fm * (0.32 + 1.15 * lace));
    vec3 foamC = mix(foamColor.rgb * vec3(0.4565, 0.625, 0.68), foamColor.rgb, clamp(0.55 + 2.0 * shade + 0.8 * (lace - 0.5), 0.0, 1.0));
    vec3 col = mix(water, foamC, foamM);
    col += foamColor.rgb * vec3(0.326, 0.781, 0.70) * smoothstep(0.10, 0.6, fm) * (1.0 - foamM) * 0.10;     // aerated green-white under thin foam

    // ---- hulls ----
    float sx = p.x + laneShift(p.y);
    float slope = laneSlope(p.y);
    float cosT = 1.0 / sqrt(1.0 + slope * slope);
    float l0 = floor(sx / laneWidth);
    float kind, bid;
    vec2 ab = boatFrame(p, sx, cosT, l0, 0.0, kind, bid);
    float big = mix(1.0, 1.25, kind) * (0.85 + 0.3 * bid);
    vec2 q = ab / big;
    // shadow on the water, away from the sun
    vec2 qs = q + vec2(l.x, l.y) * 0.028;
    float taperS = 1.0 - 0.75 * smoothstep(0.08, 0.24, qs.y) * (1.0 - kind);
    float dSh = sdBox(vec2(qs.x / taperS, qs.y), vec2(0.075, 0.22), 0.03);
    col *= 1.0 - 0.6 * smoothstep(0.03, -0.01, dSh) * boats;
    float taper = 1.0 - 0.75 * smoothstep(0.08, 0.24, q.y) * (1.0 - kind);      // ferries have a pointed bow
    float dH = sdBox(vec2(q.x / taper, q.y), vec2(0.075, 0.22), mix(0.035, 0.012, kind));
    float hull = smoothstep(px, -px, dH * big);
    vec3 hullC;
    float lit = 0.75 + 0.25 * dot(normalize(vec2(q.x, 0.15)), l.xy);
    if (kind < 0.5) {
        // ferry: white decks stepping in, a blue roof, a dark band of cabin glass
        float d2 = sdBox(vec2(q.x / taper, q.y + 0.01), vec2(0.058, 0.17), 0.03);
        float d3 = sdBox(q + vec2(0.0, 0.035), vec2(0.040, 0.085), 0.015);
        hullC = vec3(0.80, 0.84, 0.88) * lit;
        hullC = mix(hullC, vec3(0.10, 0.14, 0.20), smoothstep(0.006, 0.0, abs(d2)) * 0.9);
        hullC = mix(hullC, vec3(0.95, 0.97, 1.0) * lit, smoothstep(0.0, -0.008, d2));
        hullC = mix(hullC, ferryColor.rgb * (0.8 + 0.4 * lit), smoothstep(0.004, -0.004, d3));
    } else {
        // barge: a rusted steel tray carrying a row of gravel heaps
        float d2 = sdBox(q, vec2(0.060, 0.200), 0.008);
        hullC = bargeColor.rgb * lit;
        float along = (q.y + 0.20) / 0.40 * 5.0;
        vec2 hp = vec2(q.x / 0.058, fract(along) * 2.0 - 1.0);
        float heap = clamp(1.0 - dot(hp, hp), 0.0, 1.0);
        vec3 hn = normalize(vec3(hp * 1.2, 0.6 + heap));
        float hl = clamp(dot(hn, l), 0.0, 1.0);
        vec3 gravel = vec3(0.34, 0.35, 0.36) * (0.35 + 0.95 * hl) * (0.85 + 0.3 * vnoise(q * 300.0));
        vec3 tray = vec3(0.07, 0.06, 0.06);
        hullC = mix(hullC, mix(tray, gravel, smoothstep(0.0, 0.25, heap)), smoothstep(0.0, -0.006, d2));
    }
    col = mix(col, hullC, hull * boats);

    // warm glow of the finger in the water
    vec2 td = p - gTouchP;
    col += vec3(0.25, 0.45, 0.45) * 0.10 * gTouch * exp(-dot(td, td) * 6.0);

    vec2 vc = gl_FragCoord.xy / res - 0.5;
    col *= 1.0 - 0.55 * dot(vc, vc);
    col *= exposure;
    col = pow(aces(col), vec3(1.0 / 2.2));
    col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
    gl_FragColor = vec4(col, 1.0);
}
