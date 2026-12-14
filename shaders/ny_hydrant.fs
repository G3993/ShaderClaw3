/*{
  "DESCRIPTION": "An open fire hydrant on a summer evening: a wide fan of water leaves the chrome nozzle as a hard white jet, breaks into streaks, droplets and drifting mist, droops under gravity and sways in gusts, with a rainbow standing in the spray and the wet street mirroring it. Bass raises the pressure and widens the fan, highs make the droplets sparkle. A hand in the stream throws a splash crown and leaves a dry shadow behind it.",
  "CREDIT": "shader-line, Shades of New York swipe build (card 031A): droplets as layered cells in a bent polar spray space (log radius, gravity droop), 2D profile hydrant with cylindrical shading, analytic rainbow",
  "CATEGORIES": ["Generator", "Shades of New York", "2D", "Water", "Street"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "flowSpeed",   "LABEL": "Water Speed",        "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.45, "GROUP": "Scene" },
    { "NAME": "gustSpeed",   "LABEL": "Gust Speed",         "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Scene" },
    { "NAME": "daylight",    "LABEL": "Night to Day",       "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.25, "GROUP": "Scene" },
    { "NAME": "zoom",        "LABEL": "Zoom",               "TYPE": "float", "MIN": 0.6, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Scene" },
    { "NAME": "spread",      "LABEL": "Fan Spread",         "TYPE": "float", "MIN": 0.1, "MAX": 1.0, "DEFAULT": 0.5,  "GROUP": "Spray" },
    { "NAME": "pressure",    "LABEL": "Pressure",           "TYPE": "float", "MIN": 0.2, "MAX": 1.5, "DEFAULT": 1.0,  "GROUP": "Spray" },
    { "NAME": "gravity",     "LABEL": "Droop",              "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.45, "GROUP": "Spray" },
    { "NAME": "dropAmt",     "LABEL": "Droplets",           "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 1.0,  "GROUP": "Spray" },
    { "NAME": "mistAmt",     "LABEL": "Mist",               "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.8,  "GROUP": "Spray" },
    { "NAME": "rainbowAmt",  "LABEL": "Rainbow",            "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.8,  "GROUP": "Spray" },
    { "NAME": "hydrantAmt",  "LABEL": "Hydrant",            "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Hydrant" },
    { "NAME": "paint",       "LABEL": "Paint Colour",       "TYPE": "color", "DEFAULT": [0.78, 0.035, 0.02, 1.0],     "GROUP": "Hydrant" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity",   "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "tint",        "LABEL": "Sun / Lamp Colour",  "TYPE": "color", "DEFAULT": [1.0, 0.9, 0.74, 1.0],        "GROUP": "Light" },
    { "NAME": "lampColor",   "LABEL": "Far Lamps Colour",   "TYPE": "color", "DEFAULT": [1.0, 0.55, 0.15, 1.0],       "GROUP": "Light" },
    { "NAME": "streetWet",   "LABEL": "Street Reflection",  "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.7,  "GROUP": "Light" },
    { "NAME": "exposure",    "LABEL": "Exposure",           "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "audioReact",  "LABEL": "Audio Reactivity",   "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" }
  ],
  "PASSES": [ { } ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_flowSpeed (TIME * flowSpeed)
#define ACC_gustSpeed (TIME * gustSpeed)


// Card 031A. The spray is not particles: the plane is bent into "spray space" (angle from the nozzle, log
// distance along a drooping path) and droplets are jittered cells that slide outward in it, so every drop
// travels a ballistic-looking arc, grows and thins with distance, and the whole fan can sway from the root.

#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;
const float TAU = 6.28318530718;
const vec2 NOZ = vec2(-1.02, 0.03);
const float GY = -0.80;

float hash21(vec2 p) { vec3 q = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973)); q += dot(q, q.yzx + 33.33); return fract((q.x + q.y) * q.z); }
float vnoise(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x), mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
vec3 aces(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float sat(float x) { return clamp(x, 0.0, 1.0); }
float bandf(float x, float a, float b, float e) { return smoothstep(a - e, a + e, x) * (1.0 - smoothstep(b - e, b + e, x)); }

vec2 gTouch; float gPress; float gPx;

// x = droplets and streaks, y = mist, z = hard jet core
vec3 sprayField(vec2 p) {
    vec2 d = p - NOZ;
    if (d.x < -0.02) return vec3(0.0);
    float t = ACC_flowSpeed * 2.2;
    float press = pressure * (1.0 + 0.06 * audioReact * audioBass);
    float dy = d.y + gravity * 0.42 * d.x * d.x / press - 0.20 * d.x;
    float r = length(vec2(d.x, dy));
    float a = atan(dy, max(d.x, 1e-4));
    // gusts: the far end of the fan lags the root
    a -= 0.10 * r * sin(ACC_gustSpeed * 0.9 - r * 1.3) + 0.05 * r * sin(ACC_gustSpeed * 0.37 + 2.0);
    float sig = spread * 0.62 * (1.0 + 0.18 * audioReact * audioBass);
    float fan = exp(-a * a / (2.0 * sig * sig));
    float reach = exp(-r / (1.7 * press));
    float start = smoothstep(0.0, 0.06, d.x);

    // a hand in the stream: a dry shadow behind it, a splash crown around it
    vec2 td = p - gTouch;
    vec2 hd = gTouch - NOZ;
    float hdy = hd.y + gravity * 0.42 * hd.x * hd.x / press - 0.20 * hd.x;
    float hr = length(vec2(hd.x, hdy)), ha = atan(hdy, max(hd.x, 1e-4));
    float tp = touchReact * gPress;
    float behind = smoothstep(hr - 0.02, hr + 0.25, r) * exp(-pow((a - ha) / 0.13, 2.0));
    float hole = exp(-dot(td, td) * 60.0);
    float block = 1.0 - sat(tp) * 0.85 * max(behind, hole);
    float crown = tp * exp(-pow((length(td) - 0.11) * 16.0, 2.0)) * fan * (0.5 + 0.5 * vnoise(vec2(atan(td.y, td.x) * 6.0, t * 2.0)));

    float lr = log(r + 0.04);
    float drops = 0.0;
    for (int i = ZERO; i < 5; i++) {
        float fi = float(i);
        float sc = 11.0 * pow(1.65, fi);
        vec2 u = vec2(a * sc, lr * sc * 0.55 - t * (1.0 + 0.22 * fi)) + fi * 17.3;
        vec2 c = floor(u), f = fract(u);
        float h = hash21(c + fi * 3.1);
        vec2 jit = 0.25 + 0.5 * vec2(hash21(c + 5.7), hash21(c + 9.2));
        vec2 q = (f - jit) * vec2(1.0, 0.16 + 0.5 * sat(r * 0.55));   // streaks near the nozzle, rounder far out
        float rad = 0.03 + 0.12 * h * h * h;
        float soft = max(gPx * sc / max(r, 0.08), 0.02);              // never thinner than a pixel
        float dot1 = (1.0 - smoothstep(rad - soft, rad + soft, length(q))) * min(1.0, rad / soft);
        float keep = step(1.0 - (0.35 + 0.45 * fan), hash21(c + 1.3));
        float spark = 1.0 + 0.8 * audioReact * audioHigh * smoothstep(0.5, 0.9, h);
        drops += dot1 * keep * (0.12 + 1.5 * h * h) * (0.6 + 0.4 * sat(1.0 - length(q) / rad)) * spark / (1.0 + 0.25 * fi);
    }
    float wide = exp(-a * a / (2.0 * sig * sig * 2.6));               // strays outside the fan
    drops *= (fan + 0.25 * wide) * reach * start * block;

    float m1 = vnoise(vec2(a * 5.0, lr * 3.0 - t * 0.45));
    float m2 = vnoise(vec2(a * 13.0 + 3.0, lr * 7.0 - t * 0.8));
    float mist = (1.0 + 0.5 * audioReact * audioBass) * (0.08 + 0.9 * m1 * m1 * (0.4 + m2)) * (fan * 0.8 + 0.35 * wide) * exp(-r / (2.4 * press)) * smoothstep(0.02, 0.5, r) * block;
    mist += crown * 1.5;

    float cs = sig * 0.33;
    float streak = 0.6 + 0.4 * vnoise(vec2(a * 70.0, lr * 5.0 - t * 2.2));
    float core = exp(-a * a / (2.0 * cs * cs)) * exp(-r * 1.5 / press) * streak * start * block;
    return vec3(drops, mist, core);
}

// hydrant in profile, shaded as turned iron. Returns colour and coverage
vec4 hydrant(vec2 p, vec3 sky) {
    float e = gPx * 1.2;
    float cx = -1.40;
    float x = p.x - cx, y = p.y;
    float w = 0.0;
    w = max(w, 0.165 * bandf(y, -0.74, 0.27, e));
    w = max(w, 0.235 * bandf(y, -0.745, -0.685, e));
    w = max(w, 0.205 * bandf(y, GY - 0.02, -0.745, e));
    w = max(w, 0.225 * bandf(y, 0.255, 0.325, e));
    w = max(w, 0.185 * bandf(y, -0.16, -0.125, e));
    float dy = sat((y - 0.325) / 0.27);
    w = max(w, 0.20 * sqrt(max(1.0 - dy * dy, 0.0)) * bandf(y, 0.325, 0.60, e));
    w = max(w, 0.055 * bandf(y, 0.59, 0.685, e));
    float body = (1.0 - smoothstep(w - e, w + e, abs(x))) * step(0.002, w);
    vec3 n = vec3(0.0, 0.0, 1.0);
    if (w > 0.001) { float nx = clamp(x / w, -1.0, 1.0); n = normalize(vec3(nx, 0.9 * dy * step(0.325, y) * step(y, 0.6), sqrt(max(1.0 - nx * nx, 0.0)) + 0.05)); }
    // side nozzle with a chrome threaded collar, and the cap boss facing us
    float ny = (y - NOZ.y);
    float nozR = 0.105, colR = 0.135;
    float noz = bandf(p.x, cx, NOZ.x - 0.06, e) * (1.0 - smoothstep(nozR - e, nozR + e, abs(ny)));
    float col2 = bandf(p.x, NOZ.x - 0.085, NOZ.x, e) * (1.0 - smoothstep(colR - e, colR + e, abs(ny)));
    float boss = 1.0 - smoothstep(0.085 - e, 0.085 + e, length(vec2(x, y - NOZ.y)));
    float chrome = col2;
    float cov = max(body, max(noz, col2));
    if (noz > body * 0.5 || col2 > 0.01) { float rr = mix(nozR, colR, col2); float k = clamp(ny / rr, -1.0, 1.0); n = normalize(vec3(0.15, k, sqrt(max(1.0 - k * k, 0.0)) + 0.05)); }
    if (boss > 0.5 && noz < 0.5) { vec2 b = vec2(x, y - NOZ.y) / 0.085; n = normalize(vec3(b * 0.7, 1.0)); }

    vec3 l = normalize(vec3(0.55, 0.55, 0.62));
    float dif = max(dot(n, l), 0.0);
    vec3 v = vec3(0.0, 0.0, 1.0), hv = normalize(l + v);
    float spec = pow(max(dot(n, hv), 0.0), 70.0);
    float fre = pow(clamp(1.0 - n.z, 0.0, 1.0), 3.0);
    float pebble = vnoise(p * 90.0) * 0.5 + vnoise(p * 37.0) * 0.5;
    float beads = smoothstep(0.86, 0.95, vnoise(p * 160.0 + 3.0));       // water beading on the paint
    vec3 lightC = tint.rgb * mix(0.75, 2.3, daylight);
    vec3 amb = sky * 0.5 + vec3(0.02, 0.022, 0.03);
    dif *= 0.35 + 0.65 * smoothstep(-0.3, 0.8, n.x + n.y);
    vec3 red = paint.rgb * (0.8 + 0.3 * pebble);
    vec3 c = red * (amb + dif * lightC) + lightC * (spec * 0.9 + beads * 0.35 * dif) + fre * sky * 0.8;
    // chrome collar: threads and a strip of sky
    float thr = 0.7 + 0.3 * sin(p.x * 420.0);
    vec3 chr = (sky * 1.5 + vec3(0.03)) * (0.3 + 0.7 * smoothstep(-0.2, 0.6, n.y)) + lightC * pow(max(dot(n, hv), 0.0), 30.0) * 1.6;
    c = mix(c, chr * thr, chrome);
    // shade the flanges' undersides and the nozzle's seat a little
    c *= 0.55 + 0.45 * smoothstep(-0.9, 0.3, n.y + 0.4 * n.x);
    return vec4(c, cov * hydrantAmt);
}

vec3 backdrop(vec2 p) {
    float g = sat(p.y * 0.5 + 0.5);
    vec3 night = mix(vec3(0.004, 0.005, 0.010), vec3(0.010, 0.014, 0.035), g);
    vec3 day = mix(vec3(0.20, 0.36, 0.30), vec3(0.10, 0.32, 0.75), smoothstep(0.1, 0.9, g));
    vec3 c = mix(night, day, daylight * daylight * daylight);
    // out-of-focus lamps / leaves far behind
    for (int i = ZERO; i < 6; i++) {
        float fi = float(i);
        vec2 bp = vec2(-1.5 + 3.2 * hash21(vec2(fi, 2.0)), 0.05 + 0.85 * hash21(vec2(fi, 7.0)));
        float br = 0.10 + 0.14 * hash21(vec2(fi, 11.0));
        float disc = 1.0 - smoothstep(br * 0.75, br, length(p - bp));
        vec3 lamp = mix(lampColor.rgb, vec3(0.3, 0.75, 0.25), daylight);
        if (i == 4) lamp = mix(vec3(1.0, 0.08, 0.04), lamp, daylight);
        c += lamp * disc * mix(0.05, 0.10, daylight) * (0.6 + 0.4 * hash21(vec2(fi, 3.0)));
    }
    return c;
}

vec3 spectrum(float t) {
    return sat(1.0 - abs(t - 0.5) * 2.2) * 0.0 + clamp(vec3(1.5 - abs(t - 0.18) * 4.5, 1.4 - abs(t - 0.5) * 4.2, 1.5 - abs(t - 0.82) * 4.5), 0.0, 1.0);
}

void main() {
    vec2 uv = (2.0 * gl_FragCoord.xy - RENDERSIZE) / RENDERSIZE.y;
    vec2 p = (uv - vec2(-1.0, -0.2)) / zoom + vec2(-1.0, -0.2);         // zoom about the nozzle side
    gPx = 2.0 / (RENDERSIZE.y * zoom);
    vec2 mu = (2.0 * mousePos - 1.0) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    gTouch = (mu - vec2(-1.0, -0.2)) / zoom + vec2(-1.0, -0.2);
    gPress = max(mouseDown, pinchHold);

    // the street mirrors what stands above it
    float below = smoothstep(GY + 0.004, GY - 0.004, p.y);
    vec2 ps = p;
    float rip = 0.0;
    if (p.y < GY) {
        float depth = (GY - p.y);
        float wob = (vnoise(vec2(p.x * 9.0, depth * 60.0 - ACC_flowSpeed * 1.5)) - 0.5);
        rip = wob;
        ps = vec2(p.x + wob * 0.03, 2.0 * GY - p.y + wob * 0.05 * (0.3 + depth * 4.0));
    }
    vec3 sky = backdrop(ps);
    vec3 col = sky;
    vec3 lightC = tint.rgb * mix(1.3, 2.6, daylight);

    vec3 sp = sprayField(ps);
    // rainbow: lives only where there is water to hold it
    vec2 rcn = vec2(0.75, -2.15);
    float rr = (length(ps - rcn) - 2.02) / 0.17;
    vec3 bow = spectrum(1.0 - rr) * bandf(rr, 0.0, 1.0, 0.12);
    col += bow * rainbowAmt * (0.05 + 1.1 * sp.y * mistAmt + 0.25 * sp.x) * mix(0.55, 1.0, daylight) * smoothstep(-0.9, 0.2, ps.x);

    vec4 hy = hydrant(ps, sky + lightC * 0.05);
    col = mix(col, hy.rgb, hy.a);

    vec3 water = lightC * (sp.x * dropAmt * 1.5 + sp.z * 2.6) + mix(vec3(0.55, 0.65, 0.8), lightC, 0.5) * sp.y * mistAmt * 0.42;
    col += water;

    if (below > 0.0) {
        float depth = GY - p.y;
        vec3 asphalt = vec3(0.010, 0.011, 0.013) * (0.7 + 0.6 * vnoise(p * vec2(60.0, 160.0))) * mix(1.0, 6.0, daylight);
        float fres = mix(0.15, 0.6, streetWet) * (0.55 + 0.45 * smoothstep(0.0, 0.2, depth));
        vec3 mirror = col * fres * (0.75 + 0.5 * rip);
        vec3 ground = asphalt + mirror * streetWet + asphalt * 2.0 * sat(rip * 2.0) * streetWet;
        // where the fan lands, the street glitters
        float land = exp(-pow((p.x - 0.3) / 1.1, 2.0)) * smoothstep(0.0, 0.05, depth);
        ground += lightC * 0.12 * land * smoothstep(0.62, 0.9, vnoise(vec2(p.x * 40.0, depth * 220.0 - ACC_flowSpeed * 3.0))) * dropAmt;
        ground += lightC * 0.03 * exp(-depth * 60.0);                   // kerb line catching the light
        col = mix(col, ground, below);
    }

    col *= exposure;
    vec2 q = isf_FragNormCoord - 0.5;
    col *= 1.0 - 0.55 * dot(q, q);
    col = pow(aces(col), vec3(1.0 / 2.2));
    col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
    gl_FragColor = vec4(col, 1.0);
}
