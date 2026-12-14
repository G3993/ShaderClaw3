/*{
  "DESCRIPTION": "A pigeon flock as a vector field: thousands of small arrow strokes ride a slow spiral into a dark eye, with smaller whirls turning against it. Each arrow is born, travels its arc and fades; waves of density ripple through the flock like a murmuration turning. Slate grey with the green and purple of a pigeon's neck along the arms, fine silk streamlines underneath. Bass swells the arrows, highs glint the green; a finger becomes a whirl the flock wheels around.",
  "CREDIT": "shader-line: analytic flow from point vortices and sinks with its exact stream function (silk lines), jittered-grid arrow SDFs in three scales, stateless. After Reynolds' boids and starling murmuration footage.",
  "CATEGORIES": ["Generator", "Shades of New York", "2D", "Pattern"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "flowSpeed",   "LABEL": "Flight Speed",      "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Scene" },
    { "NAME": "wanderSpeed", "LABEL": "Vortex Wander",     "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.25, "GROUP": "Scene" },
    { "NAME": "swirl",       "LABEL": "Swirl",             "TYPE": "float", "MIN": 0.0, "MAX": 2.5, "DEFAULT": 1.5,  "GROUP": "Scene" },
    { "NAME": "eye",         "LABEL": "Eye Size",          "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.4,  "GROUP": "Scene" },
    { "NAME": "density",     "LABEL": "Flock Density",     "TYPE": "float", "MIN": 0.5, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Flock" },
    { "NAME": "arrowSize",   "LABEL": "Arrow Size",        "TYPE": "float", "MIN": 0.3, "MAX": 1.6, "DEFAULT": 1.0,  "GROUP": "Flock" },
    { "NAME": "heads",       "LABEL": "Arrow Heads",       "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Flock" },
    { "NAME": "layers",      "LABEL": "Depth Layers",      "TYPE": "float", "MIN": 1.0, "MAX": 3.0, "DEFAULT": 3.0,  "GROUP": "Flock" },
    { "NAME": "murmur",      "LABEL": "Murmur Waves",      "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.6,  "GROUP": "Flock" },
    { "NAME": "silk",        "LABEL": "Silk Streamlines",  "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.5,  "GROUP": "Flock" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "iridescence", "LABEL": "Iridescence",       "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.9,  "GROUP": "Light" },
    { "NAME": "colGreen",    "LABEL": "Neck Green",        "TYPE": "color", "DEFAULT": [0.20, 1.0, 0.50, 1.0],        "GROUP": "Light" },
    { "NAME": "colPurple",   "LABEL": "Neck Purple",       "TYPE": "color", "DEFAULT": [0.62, 0.27, 0.95, 1.0],       "GROUP": "Light" },
    { "NAME": "exposure",    "LABEL": "Exposure",          "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "audioReact",  "LABEL": "Audio Reactivity",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" }
  ],
  "PASSES": [ { } ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_flowSpeed (TIME * flowSpeed)
#define ACC_wanderSpeed (TIME * wanderSpeed)


// Stateless. The flow is a sum of point vortices and sinks; its stream function is known in closed form, so the
// silk lines are exact streamlines and the arrows on the jittered grids point along them.

#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;
const float EPS = 0.02;
const float KSILK = 3.8197186;      // 24 / (2 pi): with sink strengths 1 and 0.5 the silk has no seam at the atan cut

float hash21(vec2 p) { vec3 q = fract(vec3(p.xyx) * 0.1031); q += dot(q, q.yzx + 33.33); return fract((q.x + q.y) * q.z); }
vec2 hash22(vec2 p) { vec3 q = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973)); q += dot(q, q.yzx + 33.33); return fract((q.xx + q.yz) * q.zy); }
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }

// velocity (xy) and stream function (z).  tv = (finger position, finger whirl strength)
vec3 flow(vec2 p, float w, vec3 tv) {
    vec2 V = vec2(0.10, 0.025);
    float psi = V.x * p.y - V.y * p.x;
    for (int i = ZERO; i < 4; i++) {
        vec2 c; float G, S;
        if (i == 0)      { c = vec2(0.12, 0.00) + vec2(0.30 * sin(w * 0.21), 0.16 * sin(w * 0.17 + 1.0)); G = 1.00; S = 1.0; }
        else if (i == 1) { c = vec2(-1.15, 0.50) + vec2(0.22 * sin(w * 0.13 + 2.0), 0.20 * sin(w * 0.19)); G = -0.55; S = 0.0; }
        else if (i == 2) { c = vec2(1.25, -0.55) + vec2(0.20 * sin(w * 0.16 + 4.0), 0.18 * sin(w * 0.23 + 3.0)); G = 0.50; S = 0.5; }
        else             { c = tv.xy; G = tv.z; S = 0.0; }
        G *= i < 3 ? swirl : 1.0;
        vec2 d = p - c;
        float r2 = dot(d, d) + EPS;
        V += (G * vec2(-d.y, d.x) - S * d) / r2;
        psi += -G * 0.5 * log(r2) - S * atan(d.y, d.x);
    }
    return vec3(V, psi);
}
// velocity only: the cheap one, for finding where a bird is
vec2 flowV(vec2 p, float w, vec3 tv) {
    vec2 V = vec2(0.10, 0.025);
    vec2 d = p - (vec2(0.12, 0.00) + vec2(0.30 * sin(w * 0.21), 0.16 * sin(w * 0.17 + 1.0)));
    V += (swirl * vec2(-d.y, d.x) - d) / (dot(d, d) + EPS);
    d = p - (vec2(-1.15, 0.50) + vec2(0.22 * sin(w * 0.13 + 2.0), 0.20 * sin(w * 0.19)));
    V += (-0.55 * swirl * vec2(-d.y, d.x)) / (dot(d, d) + EPS);
    d = p - (vec2(1.25, -0.55) + vec2(0.20 * sin(w * 0.16 + 4.0), 0.18 * sin(w * 0.23 + 3.0)));
    V += (0.50 * swirl * vec2(-d.y, d.x) - 0.5 * d) / (dot(d, d) + EPS);
    d = p - tv.xy;
    V += tv.z * vec2(-d.y, d.x) / (dot(d, d) + EPS);
    return V;
}

// one arrow in its own frame: x along the flight, tip forward. returns (head, tail streak)
vec2 arrow(vec2 q, float L, float px) {
    float d1 = (abs(q.y) - (0.45 * L - q.x) * 0.50) * 0.894;
    float d2 = -(q.x + 0.10 * L);
    float head = smoothstep(px, -px, max(d1, d2));
    float tx = clamp((q.x + 1.9 * L) / (1.9 * L), 0.0, 1.0);          // 0 at the tail end, 1 at the head
    float tw = max(0.055 * L * tx, px * 0.6);
    float tail = smoothstep(tw + px, tw - px, abs(q.y)) * tx * tx * step(-1.9 * L, q.x) * step(q.x, 0.0) * min(0.055 * L / (px * 0.6), 1.0);
    return vec2(head, tail);
}

void main() {
    float asp = RENDERSIZE.x / RENDERSIZE.y;
    vec2 uv = (2.0 * gl_FragCoord.xy - RENDERSIZE) / RENDERSIZE.y;
    float px = 2.0 / RENDERSIZE.y;
    float bass = audioReact * audioBass, high = audioReact * audioHigh, mid = audioReact * audioMid;
    float T = ACC_flowSpeed, w = ACC_wanderSpeed;

    // touch: the finger is a whirl the flock wheels around, with a little clear air right under it
    float touch = touchReact * max(mouseDown, pinchHold);
    vec2 mp = (2.0 * mousePos - 1.0) * vec2(asp, 1.0);
    vec3 tv = vec3(mp, -0.9 * touch);
    vec2 dm = uv - mp;
    vec2 p = uv - mouseDelta * vec2(asp, 1.0) * 2.5 * touch * exp(-dot(dm, dm) / 0.15);
    float clearAir = 1.0 - min(touch, 1.0) * exp(-dot(dm, dm) / 0.012);

    vec3 F = flow(p, w, tv);
    float sp = length(F.xy);
    vec2 c0 = vec2(0.12, 0.00) + vec2(0.30 * sin(w * 0.21), 0.16 * sin(w * 0.17 + 1.0));
    float r0 = length(p - c0);
    float eyeR = 0.04 + 0.30 * eye;
    float eyeMask = smoothstep(eyeR * 0.35, eyeR * 1.6, r0);

    vec3 slate = vec3(0.36, 0.41, 0.50);
    vec3 col = vec3(0.004, 0.004, 0.008);

    // iridescence runs along the arms of the spiral: bands of the stream function, slowly sliding
    float gband = sin(F.z * 2.0 - w * 0.25 + 0.7 * sin(r0 * 3.0 - w * 0.3));     // whole multiples of psi only: no seam
    float gw0 = smoothstep(0.15, 0.85, gband), pw0 = smoothstep(0.15, 0.85, -gband);
    vec3 armCol = mix(slate, colGreen.rgb * gw0 + colPurple.rgb * pw0 + slate * (1.0 - gw0 - pw0), iridescence);
    // murmur: waves of density passing through the flock
    float dens = 0.5 + 0.5 * sin(log(r0 + 0.12) * 5.0 + dot(p, vec2(1.1, 0.8)) * 1.6 + T * 1.3 - w * 0.4);
    dens = mix(1.0, 0.18 + 0.82 * dens * dens, murmur * (1.0 + 0.4 * min(bass, 1.0)) / 1.4 * 1.4 * 0.72);

    // a breath of haze so the arms have a body
    col += armCol * 0.075 * dens * eyeMask * (gw0 + pw0) * iridescence;

    // silk: exact streamlines, a hair wide
    float sv = F.z * KSILK;
    float sd = abs(fract(sv + 0.5) - 0.5) / max(sp * KSILK, 1e-4) / px;
    float sspace = 1.0 / max(sp * KSILK, 1e-4) / px;
    float sa = clamp(1.0 - sd, 0.0, 1.0) * smoothstep(2.5, 7.0, sspace);
    col += armCol * sa * silk * 0.42 * (0.4 + 0.6 * dens) * eyeMask * (1.0 + 0.5 * mid);

    // arrows: three jittered grids, near to far
    for (int l = ZERO; l < 3; l++) {
        float fl = float(l);
        float on = smoothstep(fl, fl + 1.0, layers);
        float g = (l == 0 ? 0.125 : (l == 1 ? 0.082 : 0.054)) / density;
        float br = l == 0 ? 1.0 : (l == 1 ? 0.62 : 0.36);
        vec2 gp = p / g + fl * 17.3;
        vec2 ci = floor(gp);
        for (int j = ZERO; j < 9; j++) {
            vec2 cell = ci + vec2(float(j - (j / 3) * 3) - 1.0, float(j / 3) - 1.0);
            vec2 h2 = hash22(cell + fl * 91.0);
            float h1 = hash21(cell * 1.7 + fl * 13.0 + 5.0);
            vec2 cc = (cell + 0.5 + (h2 - 0.5) * 0.6 - fl * 17.3) * g;
            vec2 Vc = flowV(cc, w, tv);
            float spc = length(Vc);
            vec2 dc = Vc / max(spc, 1e-4);
            // each bird is born, flies its stretch and leaves: no popping, and no two on the same clock
            float s = fract(T * (0.55 + 0.5 * h1) + h1 * 7.0);
            float life = sin(PI * s); life *= life;
            float travel = g * (0.2 + 0.45 * spc / (spc + 1.2));
            vec2 pos = cc + dc * (s - 0.5) * travel;
            vec3 Fp = flow(pos, w, tv);
            vec2 dp = normalize(Fp.xy + 1e-5);
            vec2 rel = p - pos;
            vec2 q = vec2(dot(rel, dp), dot(rel, vec2(-dp.y, dp.x)));
            float rc = length(pos - c0);
            float md = 0.5 + 0.5 * sin(log(rc + 0.12) * 5.0 + dot(pos, vec2(1.1, 0.8)) * 1.6 + T * 1.3 - w * 0.4);
            md = mix(1.0, 0.18 + 0.82 * md * md, murmur * 0.72 * (1.0 + 0.4 * min(bass, 1.0)));
            float L = g * 0.62 * arrowSize * (0.6 + 0.4 * h2.x) * (0.55 + 0.45 * md) * (0.45 + 0.55 * smoothstep(0.0, 0.9, rc)) * (1.0 + 0.16 * bass);
            vec2 ar = arrow(q, L, px);
            float gb = sin(Fp.z * 2.0 - w * 0.25 + 0.7 * sin(rc * 3.0 - w * 0.3) + (h1 - 0.5) * 1.2);
            float gw = smoothstep(0.15, 0.85, gb), pw = smoothstep(0.15, 0.85, -gb);
            vec3 ac = mix(slate, colGreen.rgb * gw * (1.0 + 0.5 * high) + colPurple.rgb * pw + slate * 0.8 * (1.0 - gw - pw), iridescence);
            float lum = (1.0 + 1.5 * (gw + pw) * iridescence + 1.2 * (1.0 - iridescence)) * (0.4 + 0.6 * md) * life * br * on;
            lum *= smoothstep(eyeR * 0.35, eyeR * 1.6, rc);
            col += ac * lum * (ar.x * heads + ar.y * (0.7 + 0.9 * (1.0 - heads)));
        }
    }

    col *= clearAir;
    col *= exposure;
    col = 1.0 - exp(-col * 1.9);                                  // highlights roll off, colours stay
    col *= 1.0 - 0.22 * dot(uv * vec2(0.5, 0.85), uv * vec2(0.5, 0.85));
    col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
