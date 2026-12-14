/*{
  "DESCRIPTION": "The skyline as a barcode: white vertical bars of varying height and width gliding past on black, setback towers and a suspension-bridge span picked out purely by bar height, all mirrored in rippling water below a hairline horizon. A slow wave breathes through the bars; bass lifts them, highs trouble the water. Morphs toward a pure waveform.",
  "CREDIT": "shader-line: analytic per-bar height field (hashed building cells, stepped setbacks, parabolic cable), stateless. After Saul Bass title cards and Joy Division's pulsar plot.",
  "CATEGORIES": ["Generator", "Shades of New York", "2D", "Minimal"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "scrollSpeed", "LABEL": "Glide Speed",       "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.15, "GROUP": "Scene" },
    { "NAME": "pulseSpeed",  "LABEL": "Breath Speed",      "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Scene" },
    { "NAME": "skyHeight",   "LABEL": "Skyline Height",    "TYPE": "float", "MIN": 0.2, "MAX": 1.5, "DEFAULT": 1.0,  "GROUP": "Scene" },
    { "NAME": "horizon",     "LABEL": "Horizon",           "TYPE": "float", "MIN": -0.7, "MAX": 0.5, "DEFAULT": -0.14, "GROUP": "Scene" },
    { "NAME": "density",     "LABEL": "Bar Density",       "TYPE": "float", "MIN": 0.4, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Bars" },
    { "NAME": "barcode",     "LABEL": "Barcode Widths",    "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.7,  "GROUP": "Bars" },
    { "NAME": "towers",      "LABEL": "Towers",            "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.7,  "GROUP": "Bars" },
    { "NAME": "bridge",      "LABEL": "Bridges",           "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.5,  "GROUP": "Bars" },
    { "NAME": "waveform",    "LABEL": "Waveform Morph",    "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0,  "GROUP": "Bars" },
    { "NAME": "breath",      "LABEL": "Breath Amount",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.5,  "GROUP": "Bars" },
    { "NAME": "reflect",     "LABEL": "Reflection",        "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.85, "GROUP": "Water" },
    { "NAME": "ripple",      "LABEL": "Ripple",            "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.25, "GROUP": "Water" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "tint",        "LABEL": "Bar Colour",        "TYPE": "color", "DEFAULT": [1.0, 0.985, 0.955, 1.0],      "GROUP": "Light" },
    { "NAME": "waterColor",  "LABEL": "Reflection Colour", "TYPE": "color", "DEFAULT": [1.0, 0.985, 0.955, 1.0],      "GROUP": "Light" },
    { "NAME": "beaconColor", "LABEL": "Beacon Colour",     "TYPE": "color", "DEFAULT": [1.0, 0.10, 0.06, 1.0],        "GROUP": "Light" },
    { "NAME": "beacons",     "LABEL": "Red Beacons",       "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.7,  "GROUP": "Light" },
    { "NAME": "glow",        "LABEL": "Glow",              "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.15, "GROUP": "Light" },
    { "NAME": "audioReact",  "LABEL": "Audio Reactivity",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" }
  ],
  "PASSES": [ { } ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_scrollSpeed (TIME * scrollSpeed)
#define ACC_pulseSpeed (TIME * pulseSpeed)


// Stateless 2D. One height per bar, sampled at the bar's centre from hashed "building cells".

#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;

float hash11(float x) { x = fract(x * 0.1031); x *= x + 33.33; x *= x + x; return fract(x); }
float vnoise1(float x) { float i = floor(x), f = fract(x); f = f * f * (3.0 - 2.0 * f); return mix(hash11(i), hash11(i + 1.0), f); }
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }

// height of the city at world x (0..~1). bc = (beacon x, beacon height, beacon strength)
float cityHeight(float x, float tw, out vec3 bc) {
    bc = vec3(0.0);
    float env = 0.45 + 0.75 * vnoise1(x * 0.55 + 3.0);            // districts: low-rise, then a cluster
    // fabric: one small building per cell, a gap beside it, sometimes a setback
    float cw = 0.105, ci = floor(x / cw);
    float c = (ci + 0.5) * cw;
    float t = abs(x - c) / (cw * 0.5 * (0.55 + 0.45 * hash11(ci * 3.1 + 7.0)));
    float hA = (0.13 + 0.50 * pow(hash11(ci * 1.7 + 0.3), 1.5)) * env * (t < 0.55 ? 1.0 : (t < 1.0 ? 0.80 : 0.0));
    // towers: stepped setbacks and a spire, or a slab with a mast
    float cw2 = 0.62, cj = floor(x / cw2);
    float hk = hash11(cj * 5.3 + 1.1);
    float exists = smoothstep(hk, hk + 0.25, tw * 1.25);
    float H = (0.66 + 0.34 * hash11(cj * 2.9 + 4.2)) * (0.75 + 0.25 * min(env, 1.0));
    float hw = 0.060 + 0.055 * hash11(cj * 7.7 + 2.5);
    float c2 = (cj + 0.3 + 0.4 * hash11(cj * 9.1 + 6.6)) * cw2;
    float t2 = abs(x - c2) / hw;
    float slab = step(hash11(cj * 4.4 + 8.8), 0.38);
    float prof = t2 < 0.06 ? 1.0 : (t2 < 0.30 ? 0.80 : (t2 < 0.55 ? 0.71 : (t2 < 0.80 ? 0.60 : (t2 < 1.0 ? 0.47 : 0.0))));
    float profS = t2 < 0.05 ? 1.0 : (t2 < 0.72 ? 0.76 : 0.0);
    float hB = H * mix(prof, profS, slab) * exists;
    bc = vec3(c2, H * exists, smoothstep(0.62, 0.8, H) * exists);
    // bridge: two piers, the cable a parabola between them, bars as suspenders
    float bk = hash11(cj * 6.1 + 12.4);
    float bex = step(mod(cj + 1.0, 5.0), 0.5) * smoothstep(bk * 0.5, bk * 0.5 + 0.3, bridge);
    float u = (x - (cj + 0.5) * cw2) / (cw2 * 0.5);
    float au = abs(u);
    float cable = au < 0.46 ? 0.10 + 0.26 * (au / 0.46) * (au / 0.46) : 0.10 + 0.26 * pow(max(1.0 - au, 0.0) / 0.54, 2.0);
    float pier = abs(au - 0.46) < 0.06 ? 0.46 : 0.0;
    float hBr = max(cable, pier);
    bc.z *= 1.0 - bex;
    return mix(max(hA, hB), hBr, bex);
}

void main() {
    float asp = RENDERSIZE.x / RENDERSIZE.y;
    vec2 uv = (2.0 * gl_FragCoord.xy - RENDERSIZE) / RENDERSIZE.y;
    float px = 2.0 / RENDERSIZE.y;
    float bass = audioReact * audioBass, high = audioReact * audioHigh, mid = audioReact * audioMid;
    float tp = ACC_pulseSpeed;

    float below = step(uv.y, horizon);
    float dd = abs(uv.y - horizon);                 // distance from the waterline
    float x = uv.x;
    // water: rows slide sideways more the deeper they are
    float rip = ripple * (1.0 + 0.6 * high);
    x += below * rip * 0.010 * smoothstep(0.0, 0.35, dd) * (sin(dd * 46.0 - tp * 2.3 + uv.x * 2.0) + 0.5 * sin(dd * 113.0 + tp * 3.1));

    // touch: the bars under the finger reach for it; a sideways gesture drags the city a little
    float touch = touchReact * max(mouseDown, pinchHold);
    vec2 mp = (2.0 * mousePos - 1.0) * vec2(asp, 1.0);
    float tg = exp(-(uv.x - mp.x) * (uv.x - mp.x) / 0.07) * touch;
    x -= mouseDelta.x * asp * 2.0 * tg;

    float X = x + ACC_scrollSpeed * 0.35;
    float pitch = 0.0125 / density;
    float bi = floor(X / pitch);
    float hb = hash11(bi * 1.37 + 0.5), hb2 = hash11(bi * 2.91 + 5.5);
    float xc = (bi + 0.5) * pitch;
    float halfW = pitch * 0.5 * mix(0.50, 0.24 + 0.72 * hb, barcode);
    halfW = max(halfW, px * 0.55);

    vec3 bc;
    float h = cityHeight(xc, towers, bc);
    // waveform look: an envelope of travelling noise, each bar its own sample
    float hW = (0.10 + 0.90 * pow(vnoise1(xc * 1.4 + tp * 0.25), 1.6)) * (0.35 + 0.65 * hb2) * (0.5 + 0.5 * vnoise1(xc * 9.0 - tp * 0.6));
    h = mix(h, hW, waveform);
    // breath: a slow swell travelling through, and each bar a touch out of step with its neighbours
    h *= 1.0 + breath * (0.07 * sin(xc * 2.1 - tp * 1.3) + 0.04 * sin(xc * 6.3 + tp * 0.9) + 0.06 * sin(tp * 2.0 + hb2 * 6.2832) * hb);
    h *= 1.0 + bass * (0.07 + 0.07 * hb2);
    h = max(h, 0.012 + 0.012 * hb);                     // stubs along the waterline
    h *= skyHeight * 1.1;
    float target = max(abs(mp.y - horizon), 0.02);
    h += (target - h) * 0.8 * min(tg, 1.0);

    float inBar = smoothstep(halfW + px * 0.6, halfW - px * 0.6, abs(X - xc));
    float top = mix(h, h * (0.5 + 0.4 * reflect), below);
    float inH = smoothstep(top + px * 0.6, top - px * 0.6, dd);
    float a = inBar * inH;
    // reflection: dimmer with depth, broken into drifting dashes
    float dash = smoothstep(0.35, 0.75, 0.5 + 0.5 * sin(dd * 70.0 * (1.0 + dd) - tp * 1.7 + hb * 6.2832));
    float refl = reflect * mix(0.95, 0.45, clamp(dd / max(top, 0.05), 0.0, 1.0)) * (1.0 - dash * min(rip * 2.2 * dd / max(top, 0.05), 1.0));
    a *= mix(1.0, refl, below);

    vec3 col = vec3(0.004, 0.004, 0.006);
    vec3 skyCol = tint.rgb * 0.96;
    vec3 barCol = mix(skyCol, waterColor.rgb * 0.96, below);       // the reflection has its own colour
    col = mix(col, barCol, a);
    // glow: a soft lift above each bar top, and a faint one over the water
    float halo = inBar * exp(-max(dd - top, 0.0) * 16.0) * (1.0 - inH) * glow * 0.35 * mix(1.0, 0.4 * reflect, below);
    col += barCol * halo;
    // horizon hairline
    float hl = smoothstep(px * 1.6, px * 0.4, dd);
    col = mix(col, skyCol, hl * 0.9);
    // red beacons on the tallest spires, each on its own slow clock
    float bph = 0.5 + 0.5 * sin(tp * 1.6 + bc.x * 17.0);
    float bl = bph * bph * bph * (0.6 + 0.4 * min(mid, 1.0)) + 0.12;
    vec2 bp = vec2(bc.x - ACC_scrollSpeed * 0.35, horizon + bc.y * skyHeight * 1.1 + 0.02);
    float bd = length(vec2(x, uv.y) - bp);
    float bdot = smoothstep(0.008 + px, 0.008 - px, bd) + 0.5 * exp(-bd * 55.0);
    col += beaconColor.rgb * bdot * bl * bc.z * beacons * (1.0 - waveform) * (1.0 - below);

    col *= 1.0 - 0.18 * dot(uv * vec2(0.5, 0.9), uv * vec2(0.5, 0.9));
    col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
