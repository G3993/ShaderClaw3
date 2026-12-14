/*{
  "DESCRIPTION": "Blackout: a wall of round towers wound with molten-gold ramps, their windows burning amber. On a slow cycle the power fails district by district, each window easing out on its own delay, leaving moonlit stone and a few candles; then the grid returns, deep orange first, and warms back to gold. The towers rise endlessly past the camera. Bass breathes the window glow, highs lift the candles, a touch brings the power back around the finger.",
  "CREDIT": "shader-line / Shades of New York (card 078B Blackout): analytic cylinder facades (asin wrap), continuous helix ramps, per-window eased power field, candle layer, ACES",
  "CATEGORIES": ["Generator", "Shades of New York", "2D", "Pattern", "Light"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "riseSpeed",   "LABEL": "Rise Speed",        "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.25, "GROUP": "Scene" },
    { "NAME": "cycleSpeed",  "LABEL": "Blackout Cycle Speed", "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3, "GROUP": "Scene" },
    { "NAME": "power",       "LABEL": "Grid Power",        "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Scene" },
    { "NAME": "towerWidth",  "LABEL": "Tower Width",       "TYPE": "float", "MIN": 0.4, "MAX": 1.6, "DEFAULT": 0.86, "GROUP": "Towers" },
    { "NAME": "windowDensity","LABEL": "Lit Windows",      "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.42, "GROUP": "Towers" },
    { "NAME": "ribbon",      "LABEL": "Gold Ramps",        "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 1.0,  "GROUP": "Towers" },
    { "NAME": "ribbonPitch", "LABEL": "Ramp Pitch",        "TYPE": "float", "MIN": 0.8, "MAX": 3.0, "DEFAULT": 1.7,  "GROUP": "Towers" },
    { "NAME": "candles",     "LABEL": "Candles",           "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 1.0,  "GROUP": "Towers" },
    { "NAME": "moonlight",   "LABEL": "Moonlight",         "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "tint",        "LABEL": "Window Colour",     "TYPE": "color", "DEFAULT": [1.0, 0.52, 0.07, 1.0],       "GROUP": "Light" },
    { "NAME": "rampColor",   "LABEL": "Ramp Gold",         "TYPE": "color", "DEFAULT": [1.0, 0.50, 0.06, 1.0],       "GROUP": "Light" },
    { "NAME": "emberColor",  "LABEL": "Power Return Colour","TYPE": "color", "DEFAULT": [1.0, 0.22, 0.02, 1.0],      "GROUP": "Light" },
    { "NAME": "moonColor",   "LABEL": "Moon Colour",       "TYPE": "color", "DEFAULT": [0.22, 0.34, 0.60, 1.0],      "GROUP": "Light" },
    { "NAME": "candleColor", "LABEL": "Candle Colour",     "TYPE": "color", "DEFAULT": [1.0, 0.50, 0.12, 1.0],       "GROUP": "Light" },
    { "NAME": "exposure",    "LABEL": "Exposure",          "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "audioReact",  "LABEL": "Audio Reactivity",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" }
  ],
  "PASSES": [ { } ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_riseSpeed (TIME * riseSpeed)
#define ACC_cycleSpeed (TIME * cycleSpeed)


#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;

float hash11(float p) { p = fract(p * 0.1031); p *= p + 33.33; p *= p + p; return fract(p); }
float hash21(vec2 p) { vec3 q = fract(vec3(p.xyx) * 0.1031); q += dot(q, q.yzx + 33.33); return fract((q.x + q.y) * q.z); }
float hash31(vec3 p) { p = fract(p * 0.1031); p += dot(p, p.zyx + 31.32); return fract((p.x + p.y) * p.z); }
float vnoise(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x), mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
vec3 aces(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

// power of the grid at a place: 1 lit, 0 dark. sweepOff / sweepOn in 0..1 say how early this place fails and returns.
float gridPower(float cyc, float sweepOff, float sweepOn, float h) {
    float tOff = 0.26 + 0.15 * sweepOff + 0.025 * h;
    float tOn = 0.66 + 0.20 * sweepOn + 0.05 * h;
    float pw = 1.0 - smoothstep(tOff, tOff + 0.04, cyc) + smoothstep(tOn, tOn + 0.06, cyc);
    // the Grid Power knob dims the city window by window, never all at once
    pw *= smoothstep(h * 0.75, h * 0.75 + 0.25, power * 1.0);
    return clamp(pw, 0.0, 1.0);
}

void main() {
    vec2 res = RENDERSIZE;
    float asp = res.x / res.y;
    vec2 p = (2.0 * gl_FragCoord.xy - res) / res.y;
    float bass = audioReact * audioBass, high = audioReact * audioHigh, midA = audioReact * audioMid;

    float rise = ACC_riseSpeed * 0.16;
    vec2 w = vec2(p.x + 0.06 * sin(rise * 0.35) + 0.31, p.y + rise);
    float W = towerWidth;
    float ti = floor(w.x / W);
    float lx = fract(w.x / W) * 2.0 - 1.0;
    float nz = sqrt(max(1.0 - lx * lx, 0.0));
    float th = asin(clamp(lx, -1.0, 1.0));
    float hT = hash11(ti + 17.0);

    // ---- when does this place lose and regain power ----
    float cyc = fract(ACC_cycleSpeed * 0.06 + 0.05);
    float cellH = 0.17;
    float cv = w.y / cellH + hT * 7.0;
    float nU = 5.0;
    float cu = (th / PI + 0.5) * nU;
    vec3 wid = vec3(ti, floor(cu), floor(cv));
    float hw = hash31(wid);
    float hw2 = hash31(wid + 7.7);
    float district = vnoise(vec2(ti * 0.45 + 3.0, w.y * 0.35));
    float sweepOff = clamp(0.5 + 0.38 * p.x / asp - 0.22 * p.y + 0.55 * (district - 0.5), 0.0, 1.0);
    float sweepOn = clamp(0.5 - 0.30 * p.x / asp + 0.30 * p.y + 0.75 * (vnoise(vec2(ti * 0.6 + 9.0, w.y * 0.25 + 4.0)) - 0.5), 0.0, 1.0);
    float pwWin = gridPower(cyc, sweepOff, sweepOn, hw2);
    float pwArea = gridPower(cyc, sweepOff, sweepOn, 0.5);

    // touch: the finger carries power; it spreads softly from where it is
    float press = clamp(max(mouseDown, pinchHold), 0.0, 1.0) * touchReact;
    vec2 mp = (2.0 * mousePos - 1.0) * vec2(asp, 1.0);
    vec2 md = p - mp - mouseDelta * 2.5;
    float reach = clamp(press, 0.0, 2.0) * exp(-dot(md, md) * (2.2 + 2.0 * hw2));
    pwWin = max(pwWin, clamp(reach * 1.3, 0.0, 1.0));
    pwArea = max(pwArea, clamp(reach, 0.0, 1.0));

    // ---- stone ----
    float seamU = smoothstep(0.04, 0.0, abs(fract(cu) - 0.5) - 0.47);
    float seamV = smoothstep(0.05, 0.0, abs(fract(cv) - 0.5) - 0.46);
    float stone = 0.6 + 0.4 * vnoise(vec2(cu * 3.0 + ti * 5.0, cv * 3.0)) ;
    stone *= 0.8 + 0.2 * hash31(wid + 3.0);
    vec3 alb = vec3(0.060, 0.052, 0.045) * stone * (1.0 - 0.45 * max(seamU, seamV));
    float body = smoothstep(0.0, 0.10, nz) * (0.45 + 0.55 * nz);                             // silhouette of the cylinder

    // ---- helix ramp: one continuous gold ledge winding across every tower ----
    float pitch = ribbonPitch;
    float sRaw = w.y / pitch - th / (2.0 * PI) - ti * 0.5 + 0.25;
    float s = fract(sRaw);
    float bw = 0.15 * clamp(ribbon, 0.0, 1.5) + 0.0001;
    float onRamp = smoothstep(0.0, 0.012, s) * smoothstep(bw, bw - 0.012, s) * step(0.01, ribbon);
    float above = s - bw;                                               // wall just above the ledge catches its glow
    float spill = exp(-max(above, 0.0) * 5.5) * step(0.0, above);
    float under = exp(-(1.0 - s) * 14.0);                               // shadow tucked under the ledge
    float rampTex = 0.7 + 0.3 * vnoise(vec2(th * 14.0 + ti * 3.0, sRaw * 90.0));

    // ---- light ----
    vec3 gold = rampColor.rgb, deepOrange = emberColor.rgb;
    vec3 moonC = moonColor.rgb * moonlight;
    float dark = 1.0 - pwArea;
    // moon: a cold rim from the left, so the dark city is stone and not a black frame
    float rim = pow(clamp(0.5 - 0.5 * lx, 0.0, 1.0), 3.0) * nz * 3.2 + 0.05 * nz;
    vec3 col = alb * moonC * rim * (0.25 + 1.25 * dark);
    // gold ledge and its glow on the stone
    vec3 rampGlow = mix(deepOrange, gold, smoothstep(0.15, 0.9, pwArea)) * pwArea * (1.0 + 0.35 * midA);
    float lip = smoothstep(bw * 0.55, 0.0, s);                          // brightest at the lower lip
    col += alb * rampGlow * spill * 7.0 * clamp(ribbon, 0.0, 1.5) * (0.4 + 0.6 * nz);
    col *= 1.0 - 0.55 * under * step(0.01, ribbon);
    vec3 rampCol = rampGlow * (0.10 + 1.1 * lip * lip + 0.5 * smoothstep(bw * 0.8, bw, s)) * rampTex * (0.25 + 0.75 * nz)
                 + alb * moonC * (1.2 + 2.0 * lip) * dark * 0.6;
    col = mix(col, rampCol, onRamp);

    // ---- windows ----
    float fu = fract(cu), fv = fract(cv);
    float wide = step(0.72, hash31(vec3(ti, floor(cv), 5.0)));          // some floors are ribbon windows
    float boxU = mix(smoothstep(0.20, 0.27, fu) * smoothstep(0.80, 0.73, fu), smoothstep(0.04, 0.09, fu) * smoothstep(0.96, 0.91, fu), wide);
    float boxV = smoothstep(0.20, 0.27, fv) * smoothstep(0.86, 0.79, fv);
    float win = boxU * boxV * smoothstep(0.22, 0.5, nz) * (1.0 - onRamp) * (1.0 - smoothstep(0.92, 1.0, s) * step(0.01, ribbon));
    float dens = windowDensity * (0.55 + 0.9 * district);
    float lit = smoothstep(1.0 - dens, 1.0 - dens + 0.08, hw);
    // ordinary evening life: some rooms slowly go dark and come back on their own clocks
    float life = smoothstep(-0.25, 0.25, sin(ACC_cycleSpeed * (0.25 + 0.5 * hw2) + hw * 40.0) + 0.55);
    float glow = lit * life * pwWin;
    vec3 winC = mix(deepOrange, tint.rgb, smoothstep(0.1, 0.95, pwWin));
    float inner = 0.55 + 0.75 * smoothstep(0.9, 0.2, fv) * (0.7 + 0.3 * sin(fu * 9.0 + hw * 20.0));
    col = mix(col, vec3(0.012, 0.012, 0.016) + alb * moonC * 0.5 * dark, win * 0.9);     // glass, unlit
    col += winC * win * glow * inner * 1.25 * (1.0 + 0.30 * bass);
    // light leaking onto the stone around a lit window
    float halo = (1.0 - win) * exp(-8.0 * max(max(abs(fu - 0.5) - 0.3, abs(fv - 0.53) - 0.3), 0.0));
    col += alb * winC * halo * glow * 3.0;

    // candles: a few rooms answer the dark with one small flame
    float isCandle = smoothstep(0.80, 0.86, hash31(wid + 21.0)) * candles;
    float candleOn = isCandle * smoothstep(0.35, 0.9, 1.0 - pwWin);
    vec2 cd = vec2((fu - 0.5 - 0.2 * (hw - 0.5)) * 0.9, fv - 0.36);
    float breath = 0.82 + 0.10 * sin(TIME * (1.3 + hw) + hw2 * 30.0) + 0.08 * sin(TIME * 0.7 + hw * 11.0);
    float flame = exp(-(cd.x * cd.x * 260.0 + cd.y * cd.y * 70.0)) * 1.8 + exp(-dot(cd, cd) * 10.0) * 0.14;
    col += candleColor.rgb * flame * win * candleOn * breath * (1.0 + 1.2 * high);

    col *= body;
    // a breath of warm air where the finger is
    col += candleColor.rgb * vec3(1.0, 1.1, 1.0) * 0.035 * clamp(press, 0.0, 2.0) * exp(-dot(md, md) * 3.0);

    vec2 vc = gl_FragCoord.xy / res - 0.5;
    col *= 1.0 - 0.6 * dot(vc, vc);
    col *= exposure;
    col = pow(aces(col), vec3(1.0 / 2.2));
    col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
    gl_FragColor = vec4(col, 1.0);
}
