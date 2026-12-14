/*{
  "DESCRIPTION": "Rush hour as halftone: thousands of white dots stream in lanes through a narrowing channel, slow and fat where it is wide, squeezed into bright streaks at the throat, then fanning out through rings of pressure. Stop-and-go waves bunch the lanes; three woven sheets give depth. Bass deepens the pressure waves, highs glint single dots; a touch parts the crowd around the finger.",
  "CREDIT": "shader-line: analytic venturi flow (hyperbolic channel, travel-time coordinate, lane lattice), stateless halftone with coverage fade. After Bridget Riley and crowd-flow density waves.",
  "CATEGORIES": ["Generator", "Shades of New York", "2D", "Pattern"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "flowSpeed",   "LABEL": "Flow Speed",        "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Scene" },
    { "NAME": "throat",      "LABEL": "Throat Width",      "TYPE": "float", "MIN": 0.03, "MAX": 0.6, "DEFAULT": 0.07, "GROUP": "Scene" },
    { "NAME": "spread",      "LABEL": "Channel Spread",    "TYPE": "float", "MIN": 0.25, "MAX": 1.4, "DEFAULT": 0.62, "GROUP": "Scene" },
    { "NAME": "throatX",     "LABEL": "Throat Position",   "TYPE": "float", "MIN": -1.0, "MAX": 1.0, "DEFAULT": 0.22, "GROUP": "Scene" },
    { "NAME": "lanes",       "LABEL": "Lane Count",        "TYPE": "float", "MIN": 0.4, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Crowd" },
    { "NAME": "dotSize",     "LABEL": "Dot Size",          "TYPE": "float", "MIN": 0.2, "MAX": 1.2, "DEFAULT": 0.8,  "GROUP": "Crowd" },
    { "NAME": "sheets",      "LABEL": "Sheets",            "TYPE": "float", "MIN": 1.0, "MAX": 3.0, "DEFAULT": 3.0,  "GROUP": "Crowd" },
    { "NAME": "weave",       "LABEL": "Sheet Weave",       "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.5,  "GROUP": "Crowd" },
    { "NAME": "pressure",    "LABEL": "Pressure Waves",    "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.7,  "GROUP": "Waves" },
    { "NAME": "bunch",       "LABEL": "Stop And Go",       "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.5,  "GROUP": "Waves" },
    { "NAME": "waveSpeed",   "LABEL": "Wave Speed",        "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.35, "GROUP": "Waves" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "throatGlow",  "LABEL": "Throat Glow",       "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.5,  "GROUP": "Light" },
    { "NAME": "invertInk",   "LABEL": "Ink On Paper",      "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.0,  "GROUP": "Light" },
    { "NAME": "dotColor",    "LABEL": "Dot Colour",        "TYPE": "color", "DEFAULT": [0.98, 0.975, 0.965, 1.0],     "GROUP": "Light" },
    { "NAME": "glowColor",   "LABEL": "Throat Glow Colour","TYPE": "color", "DEFAULT": [0.98, 0.975, 0.965, 1.0],     "GROUP": "Light" },
    { "NAME": "audioReact",  "LABEL": "Audio Reactivity",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" }
  ],
  "PASSES": [ { } ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_flowSpeed (TIME * flowSpeed)
#define ACC_waveSpeed (TIME * waveSpeed)


// Stateless. The channel is a hyperbola of half-width W(x). Flow keeps its flux, so speed goes as 1/W and the
// along-coordinate is the conformal one, tau(x) = integral of dx / W (closed form), so lattice cells stay round and
// shrink with the channel. Dots live on a lattice in (tau - t, lane) space: fat slow crowd, squeezed throat, fan-out,
// with no simulation.

#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;

float hash11(float x) { x = fract(x * 0.1031); x *= x + 33.33; x *= x + x; return fract(x); }
float hash21(vec2 p) { vec3 q = fract(vec3(p.xyx) * 0.1031); q += dot(q, q.yzx + 33.33); return fract((q.x + q.y) * q.z); }
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }

// one sheet of the crowd. returns brightness 0..1
float sheet(vec2 q, float w0, float s, float N, float seed, float T, float Tw, float px, float bassAmt, float highAmt) {
    float W = sqrt(w0 * w0 + s * s * q.x * q.x);
    float z = s * q.x / w0;
    float tau = log(z + sqrt(z * z + 1.0)) / s;      // conformal along-coordinate: cells stay round as they shrink
    // the sheet undulates like cloth caught in the draught
    float v = q.y / W + weave * 0.16 * sin(tau * 2.3 - Tw * 0.7 + seed * 2.1) * sin(tau * 0.9 + Tw * 0.31 + seed);
    float edge = smoothstep(1.05, 0.7, abs(v));
    if (edge <= 0.0) return 0.0;
    float b = v * N * 0.5;
    float lane = floor(b), fb = fract(b) - 0.5;
    float hl = hash11(lane * 1.7 + seed * 13.0);
    // stop-and-go: a compression wave runs back up the lanes, dots bunch and release
    float kw = 5.0;
    float tb = tau + bunch * (0.55 / kw) * sin(kw * tau + Tw * 2.0 + lane * 0.21 + seed) * smoothstep(0.3, -0.5, q.x);
    float D = N * 0.5;
    float a = (tb - T * (0.75 + 0.5 * hl)) * D + hl * 31.0;
    float ai = floor(a), fa = fract(a) - 0.5;
    float hd = hash21(vec2(ai, lane + seed * 7.0));
    // pressure: travel-time fronts upstream turning into rings after the throat
    float ph = mix(tau * 4.2, length(q) * 15.0, smoothstep(-0.05, 0.45, q.x)) - Tw * 2.6;
    float wave = 0.5 + 0.5 * sin(ph + 0.6 * sin(v * 3.0 + seed));
    float pr = pressure * (1.0 + 0.5 * bassAmt);
    float size = dotSize * mix(1.0, 0.22 + 0.9 * wave * wave, min(pr, 1.0)) * (0.7 + 0.3 * hd) * (1.0 + 0.25 * highAmt * step(0.9, hd));
    // local cell in screen units: along the flow it stretches as the lane narrows
    float cy = 2.0 * W / N;
    float rr = 0.47 * cy * size;
    // squash and stretch: dots lengthen along the flow as they pick up speed near the throat
    float st = 1.0 + 0.8 * smoothstep(0.5, 0.05, W);
    float dn = length(vec2(fa / st, fb)) * cy / max(rr, 1e-5);
    float aa = px / max(rr, 1e-5);
    float dots = smoothstep(1.0 + aa, 1.0 - aa, dn) * (0.72 + 0.28 * hd);
    // where a lane is thinner than a pixel the dots become their own average: no shimmer, a streak of light
    float fill = clamp(0.55 * size * size, 0.0, 1.0);
    float k = smoothstep(0.5, 1.6, rr / px);
    return mix(fill, dots, k) * edge;
}

void main() {
    float asp = RENDERSIZE.x / RENDERSIZE.y;
    vec2 uv = (2.0 * gl_FragCoord.xy - RENDERSIZE) / RENDERSIZE.y;
    float px = 2.0 / RENDERSIZE.y;
    float bass = audioReact * audioBass, high = audioReact * audioHigh;
    float T = ACC_flowSpeed * 0.45, Tw = ACC_waveSpeed;

    vec2 q = uv - vec2(throatX * asp * 0.8, 0.0);

    // touch: someone standing in the stream. Lanes part around the finger and close behind it.
    float touch = touchReact * max(mouseDown, pinchHold);
    vec2 mp = (2.0 * mousePos - 1.0) * vec2(asp, 1.0);
    vec2 dm = uv - mp;
    float g = exp(-dot(dm, dm) / 0.10);
    q.y -= dm.y * 0.55 * min(touch, 1.6) * g;
    q.x -= mouseDelta.x * asp * 3.0 * touch * g;
    float hole = 1.0 - min(touch, 1.0) * exp(-dot(dm, dm) / 0.006);

    float w0 = throat * (1.0 + 0.10 * bass);
    float lum = 0.0;
    for (int i = ZERO; i < 3; i++) {
        float fi = float(i);
        float on = smoothstep(fi, fi + 1.0, sheets);
        float N = (i == 0 ? 46.0 : (i == 1 ? 30.0 : 70.0)) * lanes;
        float br = i == 0 ? 1.0 : (i == 1 ? 0.6 : 0.42);
        vec2 qq = q + vec2(0.0, (fi - 1.0) * 0.05 * weave);
        lum += sheet(qq, w0 * (1.0 + 0.5 * fi), spread * (1.0 - 0.12 * fi), N, fi * 3.7 + 1.0, T * (1.0 - 0.18 * fi), Tw, px, bass, high) * br * on;
    }
    lum *= hole;
    // the throat burns: everything passes through the same few pixels
    vec2 tq = q * vec2(1.0, 2.4);
    float core = 1.3 * exp(-dot(tq, tq) / (0.012 + throat * throat)) + 0.45 * exp(-length(tq) * 4.5);
    float coreLum = core * throatGlow * (0.9 + 0.3 * bass);
    lum += coreLum;
    float glowShare = coreLum / max(lum, 1e-4);         // how much of this pixel's light is the throat
    lum = 1.0 - exp(-lum * 1.25);                       // highlights roll off

    // the crowd takes the dot colour, the burning throat its own; paper and ink of the inverted look come from the same colour
    vec3 lit = mix(dotColor.rgb, glowColor.rgb, glowShare);
    vec3 col = mix(vec3(0.004, 0.004, 0.006), lit, lum);
    vec3 inv = mix(lit * vec3(0.9745, 0.9692, 0.9534), lit * vec3(0.0306, 0.0308, 0.0363), lum);
    col = mix(col, inv, invertInk);
    col *= 1.0 - 0.16 * dot(uv * vec2(0.5, 0.85), uv * vec2(0.5, 0.85));
    col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
