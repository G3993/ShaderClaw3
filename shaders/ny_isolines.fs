/*{
  "DESCRIPTION": "The city from above as a survey sheet: white contour lines of an unseen terrain on black, thickening and brightening toward the peaks, one red contour wandering through. The ground drifts and slowly reshapes, so rings are born on summits and close up in hollows; turn Rooftops up and the hills square off into blocks with water-tank rings. A band of light climbs the levels; bass thickens the lines, a touch raises a hill under the finger.",
  "CREDIT": "shader-line: analytic height field (quintic value noise + soft rounded-box rooftops), contours by distance = level error / gradient with density fade, stateless. After USGS quad sheets and Joy Division's cover.",
  "CATEGORIES": ["Generator", "Shades of New York", "2D", "Pattern"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "driftSpeed",  "LABEL": "Drift Speed",       "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.2,  "GROUP": "Scene" },
    { "NAME": "morphSpeed",  "LABEL": "Reshape Speed",     "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.25, "GROUP": "Scene" },
    { "NAME": "terrainScale","LABEL": "Terrain Scale",     "TYPE": "float", "MIN": 0.4, "MAX": 2.5, "DEFAULT": 1.0,  "GROUP": "Scene" },
    { "NAME": "tilt",        "LABEL": "Tilt",              "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.45, "GROUP": "Scene" },
    { "NAME": "blocks",      "LABEL": "Rooftops",          "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.22, "GROUP": "Scene" },
    { "NAME": "lineCount",   "LABEL": "Contour Count",     "TYPE": "float", "MIN": 6.0, "MAX": 60.0, "DEFAULT": 38.0, "GROUP": "Lines" },
    { "NAME": "lineWidth",   "LABEL": "Line Width",        "TYPE": "float", "MIN": 0.4, "MAX": 4.0, "DEFAULT": 1.1,  "GROUP": "Lines" },
    { "NAME": "peakWeight",  "LABEL": "Peak Weight",       "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.7,  "GROUP": "Lines" },
    { "NAME": "indexLines",  "LABEL": "Index Lines",       "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.4,  "GROUP": "Lines" },
    { "NAME": "climb",       "LABEL": "Climbing Light",    "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.45, "GROUP": "Lines" },
    { "NAME": "climbSpeed",  "LABEL": "Climb Speed",       "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Lines" },
    { "NAME": "redLevel",    "LABEL": "Red Contour Level", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.5,  "GROUP": "Red" },
    { "NAME": "redAmount",   "LABEL": "Red Contour",       "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Red" },
    { "NAME": "accent",      "LABEL": "Accent Colour",     "TYPE": "color", "DEFAULT": [1.0, 0.07, 0.05, 1.0],        "GROUP": "Red" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "relief",      "LABEL": "Relief Shading",    "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.25, "GROUP": "Light" },
    { "NAME": "tint",        "LABEL": "Line Colour",       "TYPE": "color", "DEFAULT": [1.0, 1.0, 1.0, 1.0],          "GROUP": "Light" },
    { "NAME": "audioReact",  "LABEL": "Audio Reactivity",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" }
  ],
  "PASSES": [ { } ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_driftSpeed (TIME * driftSpeed)
#define ACC_morphSpeed (TIME * morphSpeed)
#define ACC_climbSpeed (TIME * climbSpeed)


// Stateless 2D. Height field -> contour lines. A line's distance in pixels is (level error) / (screen gradient).

#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;

float hash21(vec2 p) { vec3 q = fract(vec3(p.xyx) * 0.1031); q += dot(q, q.yzx + 33.33); return fract((q.x + q.y) * q.z); }
float hash31(vec3 p) { p = fract(p * 0.1031); p += dot(p, p.zyx + 31.32); return fract((p.x + p.y) * p.z); }
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
// quintic value noise: smooth second derivative, so contours never kink at cell borders
float qnoise(vec3 p) {
    vec3 i = floor(p), f = fract(p); f = f * f * f * (f * (f * 6.0 - 15.0) + 10.0);
    return mix(mix(mix(hash31(i), hash31(i + vec3(1.0, 0.0, 0.0)), f.x), mix(hash31(i + vec3(0.0, 1.0, 0.0)), hash31(i + vec3(1.0, 1.0, 0.0)), f.x), f.y),
               mix(mix(hash31(i + vec3(0.0, 0.0, 1.0)), hash31(i + vec3(1.0, 0.0, 1.0)), f.x), mix(hash31(i + vec3(0.0, 1.0, 1.0)), hash31(i + vec3(1.0, 1.0, 1.0)), f.x), f.y), f.z);
}

// rooftops in plan: one soft-shouldered rounded block per cell, a water-tank bump on some
float roofs(vec2 p) {
    vec2 g = p * 1.9;
    vec2 c = floor(g), f = fract(g) - 0.5;
    float hh = hash21(c + 3.7);
    vec2 sz = vec2(0.26 + 0.14 * hash21(c + 11.1), 0.26 + 0.14 * hash21(c + 23.9));
    vec2 off = (vec2(hash21(c + 5.5), hash21(c + 8.8)) - 0.5) * 0.12;
    vec2 d = abs(f - off) - (sz - 0.07);
    float sd = length(max(d, 0.0)) + min(max(d.x, d.y), 0.0) - 0.07;
    float m = smoothstep(0.045, -0.075, sd);
    float tank = hash21(c + 41.0);
    vec2 tp = f - off - (vec2(hash21(c + 61.0), hash21(c + 67.0)) - 0.5) * sz;
    float tk = smoothstep(0.075, 0.0, length(tp)) * step(0.45, tank) * 0.16;
    return (0.25 + 0.6 * hh * hh + tk) * m * step(0.14, hh);
}

// a much calmer field for the red line, leaning a little on the terrain so it follows the valleys
float redField(vec2 p, float z, float h) {
    vec2 pr = mat2(0.6, 0.8, -0.8, 0.6) * p;
    return 0.85 * qnoise(vec3(pr * 0.42 + 13.0, z * 0.6 + 5.0)) + 0.15 * qnoise(vec3(pr * 1.1 + 4.0, z + 1.0)) + 0.07 * (h - 0.5);
}

float terrain(vec2 p, float z, vec3 bump) {
    // each octave on its own rotated lattice, so the noise grid never lines up into streaks
    vec2 pa = mat2(0.8, 0.6, -0.6, 0.8) * p, pb = mat2(0.28, 0.96, -0.96, 0.28) * p, pc = mat2(-0.6, 0.8, -0.8, -0.6) * p;
    float h = 0.56 * qnoise(vec3(pa * 0.85, z)) + 0.29 * qnoise(vec3(pb * 1.75 + 7.3, z * 1.37 + 3.0)) + 0.15 * qnoise(vec3(pc * 3.6 + 2.1, z * 1.9 + 9.0));
    h = smoothstep(0.12, 0.88, h);
    float r = roofs(p);
    h = mix(h, 0.50 * h + 0.62 * r * (0.45 + 0.7 * h), blocks);
    vec2 dq = p - bump.xy;
    h += bump.z * exp(-dot(dq, dq) / 0.10);            // the hill a finger raises
    return h;
}

vec2 ground(vec2 uv, float t) {
    // tilt: the top of the frame is further away
    vec2 p = uv * vec2(1.0, 1.0 + 0.55 * tilt) / (1.0 - 0.27 * tilt * uv.y);
    // drift on a slow arc, never a straight slide
    p += vec2(t * 0.30 + 0.25 * sin(t * 0.17), t * 0.11 + 0.3 * sin(t * 0.11 + 1.0));
    return p * terrainScale;
}

void main() {
    float asp = RENDERSIZE.x / RENDERSIZE.y;
    vec2 uv = (2.0 * gl_FragCoord.xy - RENDERSIZE) / RENDERSIZE.y;
    float px = 2.0 / RENDERSIZE.y;
    float bass = audioReact * audioBass, high = audioReact * audioHigh, mid = audioReact * audioMid;
    float t = ACC_driftSpeed, z = ACC_morphSpeed * 0.22;

    float touch = touchReact * max(mouseDown, pinchHold);
    vec2 muv = (2.0 * mousePos - 1.0) * vec2(asp, 1.0);
    vec3 bump = vec3(ground(muv, t), 0.34 * touch);
    vec2 drag = mouseDelta * vec2(asp, 1.0) * 2.5 * touch * exp(-dot(uv - muv, uv - muv) / 0.2);

    vec2 e = vec2(px, 0.0);
    vec2 g0 = ground(uv - drag, t), g1 = ground(uv - drag + e.xy, t), g2 = ground(uv - drag + e.yx, t);
    float h  = terrain(g0, z, bump);
    float hx = terrain(g1, z, bump);
    float hy = terrain(g2, z, bump);
    vec2 grad = vec2(hx - h, hy - h);                   // height change per pixel
    float gl = length(grad);

    float n = lineCount;
    float v = h * n;
    float lvl = floor(v + 0.5);
    float dpx = abs(v - lvl) / max(gl * n, 1e-6);       // pixels to the nearest contour
    float spacing = 1.0 / max(gl * n, 1e-6);            // pixels between contours here

    float peak = smoothstep(0.35, 0.95, h);
    // a band of light climbs the levels, each line lit a moment after the one below
    float cl = 0.5 + 0.5 * sin(lvl * 0.55 - ACC_climbSpeed * 2.2);
    cl = cl * cl * cl;
    float idx = 1.0 - smoothstep(0.0, 0.5, abs(mod(lvl + 2.5, 5.0) - 2.5));
    float w = lineWidth * (0.8 + 2.4 * peakWeight * peak * peak) * (1.0 + 0.9 * indexLines * idx) * (1.0 + 0.5 * climb * cl) * (1.0 + 0.22 * bass);
    w *= RENDERSIZE.y / 1080.0 * 1.6;                   // same weight at any output size
    float a = clamp(max(w, 1.0) * 0.5 + 0.5 - dpx, 0.0, 1.0) * min(w, 1.0);
    // where contours crowd closer than a pixel or two they would moire: melt them into an even tone
    float crowd = smoothstep(1.2, 3.0, spacing);
    a = mix(clamp(w / max(spacing, 0.5), 0.0, 0.8), a, crowd);
    // flats: no gradient means no line, only a soft ridge glow
    a *= smoothstep(0.0, 0.00012, gl * 540.0 / RENDERSIZE.y * 2.0);

    float bright = (0.55 + 0.55 * peak) * (0.75 + 0.6 * climb * cl + 0.35 * indexLines * idx) * (1.0 + 0.25 * high * peak);
    vec3 col = vec3(0.004, 0.004, 0.006);
    // relief: the faintest raking light so the sheet has a body under the lines
    vec3 nrm = normalize(vec3(-grad / px * 0.55, 1.0));
    float sh = max(dot(nrm, normalize(vec3(-0.55, 0.6, 0.55))), 0.0);
    col += vec3(0.055, 0.058, 0.066) * relief * (sh * sh * 1.6 + 0.25 * h) * (1.0 + 0.3 * mid);
    col = mix(col, tint.rgb * min(bright, 1.0), a);

    // the one red contour, wandering a little in level
    float rl = redLevel + 0.035 * sin(ACC_morphSpeed * 0.5);
    float r0 = redField(g0, z, h);
    vec2 rg = vec2(redField(g1, z, hx), redField(g2, z, hy)) - r0;
    float rgl = length(rg);
    float dr = abs(r0 - rl) / max(rgl, 1e-6);
    float wr = max(lineWidth * 1.5 * RENDERSIZE.y / 1080.0 * 1.6 * (1.0 + 0.3 * bass), 1.2);
    float ar = clamp(wr * 0.5 + 0.5 - dr, 0.0, 1.0);
    col = mix(col, accent.rgb, ar * redAmount);
    col += accent.rgb * exp(-dr / (wr * 2.2)) * 0.20 * redAmount;

    col *= 1.0 - 0.20 * dot(uv * vec2(0.5, 0.85), uv * vec2(0.5, 0.85));
    col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
