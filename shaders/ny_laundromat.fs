/*{
  "DESCRIPTION": "A wall of laundromat washers as a pattern: brushed steel panels, chrome porthole doors and dark glass, each drum tumbling its own twist of coloured laundry back and forth, surging into a spin that smears the cloth into rings, water sloshing at the bottom and small green dot displays ticking over with unreadable marks. Bass swells the loads, highs glint the chrome; a touch lights the drum under the finger and stirs its laundry.",
  "CREDIT": "shader-line: tiled 2D porthole SDFs, analytic drum angle (tumble plus integrated spin surges), rotating-frame warped noise for cloth with speed-driven ring smear, faked chrome and glass reflections. After Lu's swipe card 067A Laundromat.",
  "CATEGORIES": ["Generator", "Shades of New York", "Pattern", "Interior"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "spinSpeed",  "LABEL": "Drum Speed",       "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.4,  "GROUP": "Scene" },
    { "NAME": "drift",      "LABEL": "Wall Drift",       "TYPE": "float", "MIN": -1.5, "MAX": 1.5, "DEFAULT": 0.1, "GROUP": "Scene" },
    { "NAME": "grid",       "LABEL": "Washers Across",   "TYPE": "float", "MIN": 1.2, "MAX": 9.0, "DEFAULT": 3.6,  "GROUP": "Scene" },
    { "NAME": "doorSize",   "LABEL": "Door Size",        "TYPE": "float", "MIN": 0.6, "MAX": 1.15, "DEFAULT": 1.0, "GROUP": "Scene" },
    { "NAME": "smear",      "LABEL": "Spin Smear",       "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0,  "GROUP": "Laundry" },
    { "NAME": "loadFill",   "LABEL": "Load Size",        "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.75, "GROUP": "Laundry" },
    { "NAME": "colorful",   "LABEL": "Colours (0 = Whites)", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0, "GROUP": "Laundry" },
    { "NAME": "water",      "LABEL": "Water Level",      "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.3,  "GROUP": "Laundry" },
    { "NAME": "drumLight",  "LABEL": "Drum Light",       "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Laundry" },
    { "NAME": "clothA",     "LABEL": "Laundry Colour 1", "TYPE": "color", "DEFAULT": [0.78, 0.06, 0.08, 1.0],      "GROUP": "Laundry" },
    { "NAME": "clothB",     "LABEL": "Laundry Colour 2", "TYPE": "color", "DEFAULT": [0.06, 0.14, 0.50, 1.0],      "GROUP": "Laundry" },
    { "NAME": "clothC",     "LABEL": "Laundry Colour 3", "TYPE": "color", "DEFAULT": [0.90, 0.68, 0.06, 1.0],      "GROUP": "Laundry" },
    { "NAME": "touchReact", "LABEL": "Touch Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "tint",       "LABEL": "Tube Light Colour", "TYPE": "color", "DEFAULT": [0.86, 0.95, 1.0, 1.0],      "GROUP": "Light" },
    { "NAME": "steelColor", "LABEL": "Steel Colour",     "TYPE": "color", "DEFAULT": [0.40, 0.43, 0.47, 1.0],      "GROUP": "Light" },
    { "NAME": "displayColor", "LABEL": "Display Colour", "TYPE": "color", "DEFAULT": [0.25, 1.0, 0.30, 1.0],       "GROUP": "Light" },
    { "NAME": "panelTone",  "LABEL": "Steel Brightness", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.5,  "GROUP": "Light" },
    { "NAME": "chrome",     "LABEL": "Chrome",           "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "display",    "LABEL": "Green Displays",   "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "exposure",   "LABEL": "Exposure",         "TYPE": "float", "MIN": 0.3, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "audioReact", "LABEL": "Audio Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" }
  ],
  "PASSES": [ { } ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_spinSpeed (TIME * spinSpeed)
#define ACC_drift (TIME * drift)


// Stateless, single pass, 2D. One washer per tile; everything inside the glass lives in the drum's rotating frame.

#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;

float h21(vec2 p) { vec3 p3 = fract(vec3(p.xyx) * 0.1031); p3 += dot(p3, p3.yzx + 33.33); return fract((p3.x + p3.y) * p3.z); }
float vn(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(h21(i), h21(i + vec2(1.0, 0.0)), f.x), mix(h21(i + vec2(0.0, 1.0)), h21(i + vec2(1.0, 1.0)), f.x), f.y);
}
mat2 rot(float a) { float c = cos(a), s = sin(a); return mat2(c, -s, s, c); }
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
float sdRoundBox(vec2 p, vec2 b, float r) { vec2 q = abs(p) - b + r; return length(max(q, 0.0)) + min(max(q.x, q.y), 0.0) - r; }

vec3 cloth(float h) {
    float i = floor(h * 10.0);
    // the three laundry colour inputs steer the whole basket: every garment keeps its own shade and moves by a
    // weighted share of how far each input has left its default (all zero at the defaults)
    vec3 dA = clothA.rgb - vec3(0.78, 0.06, 0.08), dB = clothB.rgb - vec3(0.06, 0.14, 0.50), dC = clothC.rgb - vec3(0.90, 0.68, 0.06);
    vec3 c = vec3(0.78, 0.06, 0.08) + dA;                                        // red
    c = mix(c, vec3(0.90, 0.89, 0.85) + 0.10 * (dA + dB + dC), step(1.0, i));    // white
    c = mix(c, vec3(0.06, 0.14, 0.50) + dB, step(2.0, i));                       // navy
    c = mix(c, vec3(0.90, 0.68, 0.06) + dC, step(3.0, i));                       // yellow
    c = mix(c, vec3(0.56, 0.42, 0.78) + 0.4 * dA + 0.6 * dB, step(4.0, i));      // lavender
    c = mix(c, vec3(0.88, 0.40, 0.62) + 0.8 * dA + 0.2 * dB, step(5.0, i));      // pink
    c = mix(c, vec3(0.30, 0.66, 0.60) + 0.5 * dB + 0.5 * dC, step(6.0, i));      // mint
    c = mix(c, vec3(0.05, 0.42, 0.18) + 0.3 * dB + 0.7 * dC, step(7.0, i));      // green
    c = mix(c, vec3(0.90, 0.36, 0.06) + 0.5 * dA + 0.5 * dC, step(8.0, i));      // orange
    c = mix(c, vec3(0.42, 0.62, 0.84) + 0.8 * dB + 0.2 * dC, step(9.0, i));      // sky
    return clamp(c, 0.02, 1.0);
}

// drum angle at phase tau: tumbling back and forth, plus the integral of a periodic spin surge. om = angular speed per tau
float drumAngle(float tau, out float om) {
    const float P = 9.0, PEAK = 9.0;
    float x = 2.0 * PI * tau / P;
    float b = 0.5 - 0.5 * cos(x); b *= b;
    om = 1.76 * cos(1.1 * tau) + PEAK * b;
    return 1.6 * sin(1.1 * tau) + PEAK * (P / (2.0 * PI)) * (0.375 * x - 0.5 * sin(x) + 0.0625 * sin(2.0 * x));
}

// what is behind the glass. d = position in glass radii (static frame), w = pixel footprint
vec3 drum(vec2 d, vec3 h, float w, vec2 stir, float lamp) {
    float rho = length(d);
    float tau = ACC_spinSpeed * (0.6 + 0.5 * h.x) + h.y * 40.0;
    float om;
    float ang = drumAngle(tau, om);
    om *= spinSpeed * (0.6 + 0.5 * h.x);
    float sm = max(smoothstep(1.5, 9.0, abs(om)), smear);
    vec2 q = rot(ang - 0.10 * clamp(om, -6.0, 6.0) * rho) * d + stir;

    // perforated drum back and three lifters, turning with the drum
    vec2 pc = vec2(length(q) * 9.0, atan(q.y, q.x) * 24.0 / PI);
    float holes = smoothstep(0.30, 0.22, length(fract(pc) - 0.5)) * smoothstep(0.6, 0.3, w * 9.0);
    float lifter = smoothstep(0.90, 1.0, cos(atan(q.y, q.x) * 3.0)) * smoothstep(0.35, 0.8, rho);
    vec3 back = vec3(0.035, 0.04, 0.05) * (1.0 + 1.4 * mix(lifter, 0.25, sm)) - 0.025 * mix(holes, 0.3, sm);
    back *= 0.6 + 0.6 * rho;

    // the load: garments as bands of a warped noise in the rotating frame, slumped toward the bottom by gravity
    float swell = 1.0 + 0.06 * audioReact * audioBass;
    vec2 qc = q / swell;
    vec2 wq = qc + 0.22 * vec2(vn(qc * 3.1 + h.xy * 20.0), vn(qc * 3.1 + h.yz * 20.0 + 9.0));
    float n1 = vn(wq * 1.9 + h.zx * 13.0);
    float nr = vn(vec2(rho * 3.6 + h.z * 7.0, h.x * 30.0));
    n1 = mix(n1, nr, sm);                                   // at speed the cloth smears into rings
    vec3 c1 = cloth(h.x), c2 = cloth(fract(h.y + 0.13)), c3 = cloth(fract(h.z + 0.61));
    vec3 col = mix(c1, c2, smoothstep(0.40, 0.44, n1));
    col = mix(col, c3, smoothstep(0.58, 0.62, n1));
    float lum = dot(col, vec3(0.3, 0.55, 0.15));
    col = mix(vec3(0.55 + 0.4 * lum), col, colorful);
    float fine = vn(mix(wq * 7.0, vec2(rho * 22.0, 3.0), sm));
    float folds = sin(n1 * 15.0 + fine * 7.0 + vn(wq * 13.0) * 4.0);
    float seam = min(abs(n1 - 0.42), abs(n1 - 0.60));
    col *= 0.62 + 0.26 * folds + 0.30 * fine;
    col *= 0.35 + 0.65 * smoothstep(0.0, 0.05, seam);      // garments shade each other where they meet
    float pile = vn(qc * 2.2 + h.yx * 5.0) * 0.55 - 0.42 * d.y * (1.0 - sm) + loadFill * 0.95 - 0.38 * rho * rho;
    float isCloth = smoothstep(0.42, 0.50, pile);
    col = mix(back, col * (0.70 + 0.7 * lamp) * drumLight, isCloth);
    col *= 1.0 - 0.75 * smoothstep(0.55, 1.0, rho);         // depth of the drum

    // water sloshing at the bottom, with a few suds
    float lvl = -1.0 + 1.1 * water + 0.04 * sin(d.x * 5.0 + tau * 2.3) + 0.03 * sin(d.x * 11.0 - tau * 3.1) + 0.05 * sin(tau * 1.1) * d.x;
    float under = smoothstep(w, -w, d.y - lvl) * step(1e-3, water);
    vec2 bc = d * 9.0 + vec2(0.3 * sin(tau * 0.9), -tau * 0.25);
    vec2 bi = floor(bc);
    float bub = smoothstep(0.30, 0.22, length(fract(bc) - 0.5 - 0.25 * (vec2(h21(bi), h21(bi + 7.0)) - 0.5))) * step(0.55, h21(bi + 3.0));
    col = mix(col, col * vec3(0.55, 0.72, 0.80) + vec3(0.02, 0.05, 0.07) * lamp, under * 0.8);
    col += under * bub * 0.10 * smoothstep(0.35, 0.0, lvl - d.y) * smoothstep(0.6, 0.3, w * 9.0);
    col += vec3(0.5, 0.6, 0.65) * 0.16 * smoothstep(0.03 + w, 0.0, abs(d.y - lvl)) * step(1e-3, water);
    return col;
}

void main() {
    vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE) / RENDERSIZE.y;
    float asp = RENDERSIZE.x / RENDERSIZE.y;
    float cw = asp / grid;
    const float CH = 1.14;
    float w = 1.0 / RENDERSIZE.y / cw;                       // pixel footprint in tile units
    vec2 scroll = vec2(ACC_drift * 0.12, 0.31);
    vec2 g = p / cw + scroll;
    vec2 id = floor(vec2(g.x, g.y / CH));
    vec2 l = vec2(g.x - id.x - 0.5, g.y - (id.y + 0.5) * CH);  // x -0.5..0.5, y -0.57..0.57
    vec3 h = vec3(h21(id), h21(id * 1.7 + 11.0), h21(id * 2.3 + 37.0));

    // touch, in the same tile units
    vec2 mg = (mousePos - 0.5) * vec2(asp, 1.0) / cw + scroll;
    float press = touchReact * max(mouseDown, pinchHold);
    vec2 dC = vec2(0.02, -0.07);                             // door centre in the tile
    vec2 doorW = vec2(id.x + 0.5, (id.y + 0.5) * CH) + dC;
    vec2 dmg = doorW - mg;
    float near = press * exp(-dot(dmg, dmg) / 0.55);

    // brushed steel panel under cool tube light
    float streak = vn(vec2(g.x * 3.0, g.y * 260.0)) * 0.6 + vn(vec2(g.x * 11.0, g.y * 90.0)) * 0.4;
    float sheen = 0.45 + 0.55 * smoothstep(-0.57, 0.5, l.y) + 0.35 * exp(-pow((l.y - 0.22) / 0.10, 2.0));
    sheen *= 0.75 + 0.5 * vn(vec2(g.x * 1.3 + 4.0, g.y * 0.4));
    vec3 steelRel = steelColor.rgb / vec3(0.40, 0.43, 0.47);   // 1 at the default: chrome follows the steel
    vec3 steel = steelColor.rgb * mix(0.25, 1.15, panelTone) * (0.72 + 0.4 * streak) * sheen;
    // control strip with a small dot display: marks that tick over, never digits
    float strip = smoothstep(-w, w, l.y - 0.415);
    vec3 col = mix(steel, vec3(0.018, 0.02, 0.024), strip);
    vec2 dp = (l - vec2(0.27, 0.485)) / vec2(0.135, 0.040);
    if (abs(dp.x) < 1.0 && abs(dp.y) < 1.0) {
        vec2 dg = (dp * 0.5 + 0.5) * vec2(10.0, 3.0);
        vec2 dc = floor(dg);
        float tk = ACC_spinSpeed * 0.35 + h.z * 9.0;
        float kk = floor(tk), kf = smoothstep(0.75, 1.0, tk - kk);
        float on = mix(step(0.5, h21(dc + id * 3.0 + kk * 7.0)), step(0.5, h21(dc + id * 3.0 + (kk + 1.0) * 7.0)), kf);
        float dw = w / 0.027;
        float dot_ = clamp(0.5 + (0.32 - length(fract(dg) - 0.5)) / max(dw, 1e-4) * 0.5, 0.0, 1.0);
        dot_ = mix(dot_, 0.3, smoothstep(0.4, 0.9, dw));
        col = vec3(0.01, 0.02, 0.012) + displayColor.rgb * dot_ * (0.06 + 0.94 * on) * display * (0.8 + 0.4 * audioReact * audioHigh);
    }
    // seams between machines
    float ex = 0.5 - abs(l.x), ey = 0.5 * CH - abs(l.y);
    float seamD = min(ex, ey);
    col *= 0.25 + 0.75 * smoothstep(0.004, 0.012 + w, seamD);
    col += steel * 0.5 * smoothstep(0.02 + w, 0.012, seamD) * smoothstep(0.004, 0.012, seamD) * (1.0 - strip);

    // the door
    vec2 dl = l - dC;
    float r = length(dl);
    float rG = 0.292 * doorSize, rGa = 0.318 * doorSize, rO = 0.405 * doorSize;
    col *= 1.0 - 0.55 * smoothstep(rO + 0.07, rO, length(dl - vec2(0.012, -0.022))) * (1.0 - strip);   // door shadow on the panel
    // handle
    float hd = sdRoundBox(dl - vec2(-rO - 0.012, 0.0), vec2(0.036, 0.075) * doorSize, 0.012);
    vec3 handle = vec3(0.025, 0.028, 0.032) + 0.10 * smoothstep(0.02, 0.0, abs(hd + 0.012)) * smoothstep(-0.07, 0.07, dl.y);
    col = mix(col, handle, clamp(0.5 - hd / w * 0.5, 0.0, 1.0));

    if (r < rO + w) {
        // chrome ring: a rounded profile mirroring a bright ceiling, a dark horizon and the floor
        float t = clamp((r - rGa) / (rO - rGa), 0.0, 1.0);
        vec2 dirn = dl / max(r, 1e-4);
        float e = dirn.y * (2.0 * t - 1.0) * 0.9 + 0.25 * (1.0 - abs(2.0 * t - 1.0));
        float env = 0.10 + 0.95 * smoothstep(-0.05, 0.45, e) - 0.55 * smoothstep(0.5, 0.75, e) + 0.9 * smoothstep(0.72, 0.9, e);
        env += 0.22 * smoothstep(-0.2, -0.7, e) + 0.12 * sin(e * 13.0 + dirn.x * 2.0);
        env *= 0.85 + 0.3 * vn(vec2(atan(dl.y, dl.x) * 40.0, t * 3.0));
        vec3 ring = vec3(0.78, 0.82, 0.88) * steelRel * max(env, 0.03) * chrome * (1.0 + 0.5 * audioReact * audioHigh * smoothstep(0.7, 0.9, e));
        ring *= 0.6 + 0.4 * smoothstep(0.0, 0.12, t) * smoothstep(1.0, 0.9, t);
        col = mix(col, ring, clamp(0.5 + (rO - r) / w * 0.5, 0.0, 1.0));
        // rubber gasket
        col = mix(col, vec3(0.012, 0.013, 0.015) * (1.0 + 2.0 * smoothstep(rG, rGa, r)), clamp(0.5 + (rGa - r) / w * 0.5, 0.0, 1.0));
        // glass and the drum behind it
        if (r < rG + w) {
            vec2 d = dl / rG;
            vec2 md = (mg - doorW) / rG;
            vec2 stir = near * 0.9 * vec2(-(d.y - md.y), d.x - md.x) * exp(-dot(d - md, d - md) * 1.5) + near * mouseDelta * 6.0;
            float lamp = 0.6 + 0.4 * audioReact * audioLevel + 1.6 * near;
            vec3 inside = drum(d, h, w / rG, stir, lamp);
            // glass: a curved tube-light reflection, a soft crescent, darker toward the rim
            float rho = r / rG;
            float bar = exp(-pow((d.y - 0.62 + 0.30 * d.x * d.x) / 0.045, 2.0)) * smoothstep(0.62, 0.35, abs(d.x));
            float cres = smoothstep(0.62, 0.80, rho) * smoothstep(0.97, 0.86, rho) * smoothstep(0.35, 0.95, dot(dl / max(r, 1e-4), normalize(vec2(-0.75, 0.66))));
            inside += tint.rgb * (0.42 * bar + 0.16 * cres) * chrome;
            inside += tint.rgb * 0.035 * smoothstep(0.75, 1.0, rho);
            col = mix(col, inside, clamp(0.5 + (rG - r) / w * 0.5, 0.0, 1.0));
        }
    }

    col *= tint.rgb * 1.12;
    col *= exposure;
    col *= 1.0 - 0.30 * dot(p, p);
    col = mix(col, 0.72 + 0.28 * tanh((col - 0.72) / 0.28), step(0.72, col));
    col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
    gl_FragColor = vec4(max(col, 0.0), 1.0);
}
