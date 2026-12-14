/*{
  "DESCRIPTION": "Yellow cabs bumper to bumper, as a pattern: convoys of glossy yellow bodies with dark glass, checker bands, red tail lights and chrome bumpers snake over rolling black asphalt hills striped with safety orange. Each line creeps in stop-and-go waves, tail lights swelling where the line brakes, alternate lines heading opposite ways. Bass swells the brake lights, highs glint on the chrome.",
  "CREDIT": "shader-line, Shades of New York swipe build (card 037B): painter's-order stack of sine rows in perspective, each row tiled into cabs and shaded from a profile normal with a softbox environment",
  "CATEGORIES": ["Generator", "Shades of New York", "2D", "Pattern", "Street"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "driftSpeed",  "LABEL": "Approach Speed",     "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.10, "GROUP": "Scene" },
    { "NAME": "flowSpeed",   "LABEL": "Traffic Creep Speed","TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Scene" },
    { "NAME": "swaySpeed",   "LABEL": "Hill Sway Speed",    "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.2,  "GROUP": "Scene" },
    { "NAME": "waveAmt",     "LABEL": "Hill Height",        "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 1.0,  "GROUP": "Street" },
    { "NAME": "waveLength",  "LABEL": "Hill Length",        "TYPE": "float", "MIN": 0.5, "MAX": 3.0, "DEFAULT": 1.4,  "GROUP": "Street" },
    { "NAME": "stripeAmt",   "LABEL": "Orange Stripes",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Street" },
    { "NAME": "stripeColor", "LABEL": "Stripe Colour",      "TYPE": "color", "DEFAULT": [1.0, 0.33, 0.02, 1.0],       "GROUP": "Street" },
    { "NAME": "cabSize",     "LABEL": "Cab Size",           "TYPE": "float", "MIN": 0.5, "MAX": 1.8, "DEFAULT": 1.0,  "GROUP": "Cabs" },
    { "NAME": "cabColor",    "LABEL": "Cab Colour",         "TYPE": "color", "DEFAULT": [1.0, 0.70, 0.02, 1.0],       "GROUP": "Cabs" },
    { "NAME": "checker",     "LABEL": "Checker Band",       "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Cabs" },
    { "NAME": "tailAmt",     "LABEL": "Tail Lights",        "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Cabs" },
    { "NAME": "tailColor",   "LABEL": "Tail Light Colour",  "TYPE": "color", "DEFAULT": [1.0, 0.045, 0.02, 1.0],      "GROUP": "Cabs" },
    { "NAME": "chromeAmt",   "LABEL": "Chrome Bumpers",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Cabs" },
    { "NAME": "gloss",       "LABEL": "Paint Gloss",        "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.7,  "GROUP": "Cabs" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity",   "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "exposure",    "LABEL": "Exposure",           "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "horizon",     "LABEL": "Horizon Height",     "TYPE": "float", "MIN": 0.2, "MAX": 1.6, "DEFAULT": 1.3,  "GROUP": "Camera" },
    { "NAME": "audioReact",  "LABEL": "Audio Reactivity",   "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" }
  ],
  "PASSES": [ { } ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_driftSpeed (TIME * driftSpeed)
#define ACC_flowSpeed (TIME * flowSpeed)
#define ACC_swaySpeed (TIME * swaySpeed)


// Card 037B. Rows are drawn back to front. Inside a row "u" runs along the convoy and is cut into cabs,
// "v" runs down from the roof line: glass, body with checker band and tail lights, chrome bumper, then the
// asphalt hill the line is driving over with its orange stripe.

#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;
const float TAU = 6.28318530718;
const int ROWS = 9;

float hash11(float n) { return fract(sin(n * 127.1) * 43758.5453); }
float hash21(vec2 p) { vec3 q = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973)); q += dot(q, q.yzx + 33.33); return fract((q.x + q.y) * q.z); }
float vnoise(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x), mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
vec3 aces(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float sat(float x) { return clamp(x, 0.0, 1.0); }
float bandf(float x, float a, float b, float e) { return smoothstep(a - e, a + e, x) * (1.0 - smoothstep(b - e, b + e, x)); }

// studio softboxes over a black room, a little orange coming up off the stripes
vec3 envMap(vec3 n) {
    float sb = smoothstep(0.25, 0.6, n.y * 0.9 + 0.22 * sin(n.x * 4.0 + 0.8));
    return vec3(1.0, 0.98, 0.95) * sb * 1.6 + vec3(0.015) + stripeColor.rgb * 0.25 * stripeAmt * smoothstep(0.1, -0.7, n.y);
}

void main() {
    vec2 uv = (2.0 * gl_FragCoord.xy - RENDERSIZE) / RENDERSIZE.y;
    float px = 2.0 / RENDERSIZE.y;
    vec2 mu = (2.0 * mousePos - 1.0) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    float press = touchReact * max(mouseDown, pinchHold);

    float travel = ACC_driftSpeed * 0.6;
    float fr = fract(travel), base = floor(travel);
    float amp = 0.5 * waveAmt;
    vec3 col = vec3(0.004, 0.004, 0.006);
    vec3 l = normalize(vec3(-0.4, 0.7, 0.6));

    for (int i = ZERO; i < ROWS; i++) {
        float d = float(ROWS - 1 - i) - fr;
        float rowId = float(ROWS - 1 - i) + base;
        float h1 = hash11(rowId + 4.7), h2 = hash11(rowId * 3.3 + 2.1);
        float s = 1.0 / (1.0 + 0.5 * max(d, -0.9));
        float yb = horizon - (horizon + 1.95) * s;
        float xw = uv.x / s;
        float kx = TAU / (2.8 * waveLength);
        float arg = xw * kx + h1 * TAU + 0.45 * sin(ACC_swaySpeed * (0.6 + 0.5 * h2) + h1 * 9.0);
        float sn = sin(arg), cn = cos(arg);
        float slope = amp * 0.5 * cn * kx;
        float dirS = mod(rowId, 2.0) * 2.0 - 1.0;
        // stop-and-go: a compression wave runs back along the line while it creeps forward
        float jam = xw * 0.7 * dirS - ACC_flowSpeed * 1.1 + h1 * 6.0;
        float cabLen = 0.95 * cabSize;
        float uc = (xw + h2 * 30.0 - dirS * (ACC_flowSpeed * 0.55 + 0.10 * sin(jam))) / cabLen;
        float ci = floor(uc), cf = fract(uc);
        float ch = hash11(ci * 1.37 + rowId * 7.1);
        float brake = smoothstep(0.1, 0.9, cos(jam));
        float tb = press * exp(-pow((uv.x - mu.x) * 2.4, 2.0)) * exp(-pow((yb + 0.3 * s - mu.y) * 2.6, 2.0));
        brake = max(brake, sat(tb * 1.5));
        float arch = pow(sat(sin(PI * cf)), 0.45);
        float w = 0.46 * s * cabSize;
        float crest = yb + amp * s * (0.5 + 0.5 * sn) + 0.14 * w * arch + 0.10 * s * tb;
        float e = px * 1.2;
        float cover = smoothstep(-e, e, crest - uv.y);
        if (cover <= 0.0) continue;
        float v = (crest - uv.y) / w - 0.14 * (1.0 - arch) * 0.0;
        float ev = e / w, ec = e / (cabLen * s);
        float db = min(cf, 1.0 - cf);
        vec3 rowCol;

        if (v < 1.0) {
            // ---- one cab
            // profile normal: roof looks up, flank looks at us, bumper bulges
            float ny = mix(0.95, 0.18, smoothstep(0.02, 0.42, v));
            ny = mix(ny, -0.25, smoothstep(0.62, 0.78, v));
            float bv = (v - 0.89) / 0.11;                                   // bumper cross-section
            float isBump = smoothstep(0.78 - ev, 0.78 + ev, v) * chromeAmt;
            ny = mix(ny, -bv * 0.9, isBump);
            vec3 n = normalize(vec3((cf - 0.5) * 1.3 - slope * 0.7, ny, 0.75));
            float dif = max(dot(n, l), 0.0);
            vec3 hv = normalize(l + vec3(0.0, 0.0, 1.0));
            float spec = pow(max(dot(n, hv), 0.0), 50.0);
            vec3 env = envMap(n);
            float grain = 1.0 - smoothstep(6.0, 2.0, w / px * 0.1);
            vec3 body = cabColor.rgb * vec3(1.0, 0.92, 0.6) * (0.08 + 0.62 * dif) + env * cabColor.rgb * 0.10 * gloss + env * 0.03 * gloss + vec3(1.0) * spec * gloss * 0.4;
            // glass
            vec2 gq = abs(vec2(cf - 0.5, v - 0.235)) - vec2(0.33, 0.115);
            float gd = length(max(gq, 0.0)) + min(max(gq.x * 0.5, gq.y), 0.0) - 0.05;
            float glass = 1.0 - smoothstep(-ev, ev, gd);
            vec3 gcol = vec3(0.006, 0.007, 0.009) + env * 0.10 * smoothstep(0.1, 0.5, sin((cf + v * 1.5) * 5.0 + ch * 6.0)) * (0.4 + 0.6 * gloss)
                      + vec3(0.25, 0.26, 0.28) * bandf(gd, -0.022, -0.008, ev);   // bright trim round the glass
            body = mix(body, gcol, glass);
            // checker band
            float cb = bandf(v, 0.50, 0.60, ev) * bandf(cf, 0.14, 0.86, ec) * checker;
            float cells = 14.0;
            float chk = mod(floor(cf * cells) + floor((v - 0.50) / 0.05), 2.0);
            float chkLod = smoothstep(1.2, 3.0, cabLen * s / cells / px);          // far away the checks melt to grey
            body = mix(body, vec3(0.75) * mix(0.5, chk, chkLod) * (0.25 + 0.9 * dif) + vec3(0.01), cb);
            // tail lights at both ends, chrome-rimmed, swelling when the line brakes
            vec2 tq = abs(vec2(db - 0.075, v - 0.55)) - vec2(0.030, 0.12);
            float tdist = length(max(tq, 0.0)) + min(max(tq.x, tq.y), 0.0) - 0.012;
            float tl = 1.0 - smoothstep(-ev, ev, tdist);
            float rim = bandf(tdist, 0.0, 0.014, ev);
            float lampOn = (0.7 + 2.2 * brake + 0.9 * audioReact * audioBass * (0.4 + 0.6 * ch)) * tailAmt;
            vec3 lamp = tailColor.rgb * (0.10 + lampOn * (0.6 + 0.4 * sin(v * 60.0) * sin(v * 60.0)));
            body = mix(body, env * 0.9 + vec3(0.02), rim * chromeAmt);
            body = mix(body, lamp, tl);
            body += tailColor.rgb * vec3(1.0, 1.11, 1.0) * lampOn * 0.10 * exp(-max(tdist, 0.0) * 22.0) * (1.0 - tl);  // glow on the paint
            // chrome bumper with joints between cabs
            vec3 chrome = env * (0.75 + 0.5 * audioReact * audioHigh) * (0.25 + 0.75 * smoothstep(0.9, -0.2, bv)) + vec3(1.0) * spec * 1.5 + vec3(0.012);
            chrome *= 0.35 + 0.65 * smoothstep(0.0, 0.03, db);
            body = mix(body, chrome, isBump);
            // seam where two cabs meet
            body *= 0.25 + 0.75 * smoothstep(0.0, 0.012 + ec, db);
            rowCol = body * (0.8 + 0.2 * grain);
        } else {
            // ---- the hill under the line: shadow under the bumpers, sparkling asphalt, an orange stripe
            float k = v - 1.0;
            float lodA = smoothstep(2.0, 8.0, w / px * 0.08);
            float grit = vnoise(vec2(xw * 55.0, k * 30.0 + rowId * 9.0));
            float fleck = smoothstep(0.80, 0.95, vnoise(vec2(xw * 140.0, k * 80.0 + rowId))) * lodA;
            vec3 asph = vec3(0.010, 0.010, 0.012) * (0.6 + 0.8 * grit * lodA) + vec3(0.06) * fleck;
            asph *= 0.4 + 0.6 * max(dot(normalize(vec3(-slope, 1.0, 0.5)), l), 0.0) * 1.6;
            float sm = bandf(k, 0.45, 0.72, ev * 1.5) * stripeAmt;
            vec3 stripe = stripeColor.rgb * vec3(1.0, 0.8, 0.6) * (0.5 + 0.3 * grit * lodA) * (0.35 + 0.85 * max(dot(normalize(vec3(-slope, 1.0, 0.5)), l), 0.0));
            rowCol = mix(asph, stripe, sm);
            rowCol *= 1.0 - 0.85 * exp(-k * 9.0);                             // contact shadow under the bumper
            rowCol += tailColor.rgb * vec3(1.0, 1.11, 1.0) * 0.05 * tailAmt * (0.3 + brake) * exp(-k * 5.0);  // tail lights on the wet road
        }
        rowCol *= exp(-max(d, 0.0) * 0.10);
        rowCol *= smoothstep(float(ROWS) - 1.0, float(ROWS) - 2.5, d);
        col = mix(col, rowCol, cover);
    }

    col *= exposure;
    vec2 q = isf_FragNormCoord - 0.5;
    col *= 1.0 - 0.55 * dot(q, q);
    col = pow(aces(col), vec3(1.0 / 2.2));
    col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
    gl_FragColor = vec4(col, 1.0);
}
