/*{
  "DESCRIPTION": "Passing Train: a lit train streaks past a dark platform. Warm window light, steel ribs and a red stripe smear into long bands that converge down the tunnel; between trains the tunnel wall shows through. Blur and View turn it from sharp windows to pure horizontal streaks. Bass lengthens the streaks; a finger holds a patch of the train still, the way an eye tracking it would.",
  "CREDIT": "shader-line / Shades of New York: analytic three-plane trace (train side, platform, ceiling), box-filtered motion blur along the direction of travel, mirrored platform reflection. After swipe card 024A.",
  "CATEGORIES": ["Generator", "Shades of New York", "Underground", "Motion"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "speed",      "LABEL": "Train Speed",       "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 0.7,  "GROUP": "Scene" },
    { "NAME": "blur",       "LABEL": "Motion Blur",       "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.5,  "GROUP": "Scene" },
    { "NAME": "trainGap",   "LABEL": "Gaps Between Trains","TYPE": "float","MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.5,  "GROUP": "Scene" },
    { "NAME": "windows",    "LABEL": "Window Light",      "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Train" },
    { "NAME": "tint",       "LABEL": "Interior Colour",   "TYPE": "color", "DEFAULT": [1.0, 0.70, 0.22, 1.0],       "GROUP": "Train" },
    { "NAME": "stripe",     "LABEL": "Stripe Colour",     "TYPE": "color", "DEFAULT": [1.0, 0.05, 0.04, 1.0],       "GROUP": "Train" },
    { "NAME": "stripeAmt",  "LABEL": "Stripe",            "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Train" },
    { "NAME": "steel",      "LABEL": "Steel Streaks",     "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Train" },
    { "NAME": "floorGloss", "LABEL": "Platform Gloss",    "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.6,  "GROUP": "Platform" },
    { "NAME": "edgeStrip",  "LABEL": "Yellow Edge Strip", "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 1.0,  "GROUP": "Platform" },
    { "NAME": "edgeColor",  "LABEL": "Edge Strip Colour", "TYPE": "color", "DEFAULT": [1.0, 0.62, 0.04, 1.0],       "GROUP": "Platform" },
    { "NAME": "touchReact", "LABEL": "Touch Reactivity",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "tubes",      "LABEL": "Tube Lights",       "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "exposure",   "LABEL": "Exposure",          "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "view",       "LABEL": "View (side-on to down the platform)", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.78, "GROUP": "Camera" },
    { "NAME": "camHeight",  "LABEL": "Camera Height",     "TYPE": "float", "MIN": 0.4, "MAX": 2.6, "DEFAULT": 1.5,  "GROUP": "Camera" },
    { "NAME": "audioReact", "LABEL": "Audio Reactivity",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" }
  ],
  "PASSES": [ { } ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_speed (TIME * speed)


// One pass, no march. The train side is the plane x = -WALL, the platform y = 0, the ceiling y = CEIL.
// The train is a 2D picture in (distance along the track, height) that is box-filtered along the track.

#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;
const float WALL = 1.7;
const float CEIL = 3.7;
const float CAR = 17.0;      // length of one car
const float TRAIN_H = 3.3;

float hash11(float p) { p = fract(p * 0.1031); p *= p + 33.33; p *= p + p; return fract(p); }
float hash21(vec2 p) { p = fract(p * vec2(0.1031, 0.1030)); p += dot(p, p.yx + 33.33); return fract((p.x + p.y) * p.x); }
float vn(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(hash21(i), hash21(i + vec2(1.0, 0.0)), f.x), mix(hash21(i + vec2(0.0, 1.0)), hash21(i + vec2(1.0, 1.0)), f.x), f.y);
}
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }
vec3 aces(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }

// the train as a picture: rgb and coverage (0 where there is no car)
vec4 trainSample(float z, float y) {
    float id = floor(z / CAR), u = z - id * CAR;
    float h = hash11(id * 3.7 + 0.5);
    // trains are runs of cars with empty tunnel between them
    float k = mod(id, 16.0);
    float present = smoothstep(16.0 * (1.0 - 0.45 * trainGap) + 0.01, 16.0 * (1.0 - 0.45 * trainGap) - 0.01, k + 0.5);
    float body = smoothstep(0.0, 0.10, u) * smoothstep(CAR, CAR - 0.10, u) * present;
    // steel side with pressed ribs
    float rib = 0.5 + 0.5 * cos(y * 2.0 * PI * 9.0);
    float lower = smoothstep(1.30, 1.22, y);
    vec3 col = vec3(0.045, 0.047, 0.052) * (0.45 + 0.8 * rib * lower + 0.35 * (1.0 - lower)) * (0.7 + 0.6 * hash21(vec2(floor(u / 2.8), id)));
    col *= 0.8 + 0.4 * h;
    // doors: darker seams
    float door = abs(fract(u / 5.6 + 0.5) - 0.5) * 5.6;
    col *= 1.0 - 0.6 * smoothstep(0.05, 0.02, abs(door - 0.62));
    // windows: lit interior, each car its own light, some cars dim, a few cool
    float wy = smoothstep(1.33, 1.39, y) * smoothstep(2.30, 2.24, y);
    float pitch = 1.9;
    float wid = floor(u / pitch);
    float wu = abs(u - (wid + 0.5) * pitch);
    float wx = smoothstep(0.74, 0.69, wu);
    float hw = hash21(vec2(wid, id));
    float carLight = mix(0.12, 1.0, smoothstep(0.08, 0.2, h));
    vec3 lightCol = mix(tint.rgb, vec3(0.75, 1.0, 0.86), smoothstep(0.78, 0.9, h));
    float inside = 0.75 + 0.25 * cos(u * 7.0 + h * 9.0);                 // poles and people as a soft rhythm, never a figure
    // inside, light sits in layers: hot ceiling tubes near the top of the glass, amber air, darker seats below
    float layer = 0.30 + 0.35 * smoothstep(1.45, 1.8, y) + 1.5 * exp(-pow((y - 2.12) * 9.0, 2.0)) + 0.5 * exp(-pow((y - 1.72) * 14.0, 2.0));
    float blocked = mix(0.25, 1.0, smoothstep(0.18, 0.32, hw));           // some windows are shaded by whoever stands there
    vec3 interior = lightCol * (0.7 + 0.9 * hw) * blocked * carLight * inside * layer * windows;
    interior += vec3(1.0, 0.95, 0.85) * 1.2 * exp(-pow((y - 2.12) * 16.0, 2.0)) * carLight * blocked * windows;
    col = mix(col, interior, wy * wx * (1.0 - 0.85 * smoothstep(1.05, 0.85, door)));
    // the stripe
    float st = smoothstep(2.44, 2.47, y) * smoothstep(2.68, 2.65, y);
    col = mix(col, stripe.rgb * 1.5 * stripeAmt, st * min(stripeAmt, 1.0));
    // roof curve and skirt fall into shadow
    col *= smoothstep(TRAIN_H, 2.85, y) * smoothstep(0.22, 0.42, y);
    return vec4(col, 1.0) * body;
}

// box filter of the train along the track; len is the blur length in metres
vec4 trainBlur(float z, float y, float len, float dither, int taps) {
    vec4 acc = vec4(0.0);
    float n = float(taps);
    for (int i = ZERO; i < taps; i++) {
        float o = (float(i) + dither) / n - 0.5;
        acc += trainSample(z + o * len, y);
    }
    return acc / n;
}

// static rib highlights: the tubes over the platform mirrored in the steel
float tubeMask(vec2 q) {      // q = (x, z) on the ceiling
    float along = smoothstep(0.52, 0.44, abs(fract(q.y / 2.7) - 0.5) * 2.0 * 0.62 + 0.14);
    return smoothstep(0.24, 0.12, abs(q.x - 1.1)) * along;
}

// the tunnel behind the train: dark wall, columns, a few dim lamps (does not move)
vec3 tunnelWall(float z, float y) {
    float colm = smoothstep(0.22, 0.16, abs(fract(z / 4.6) - 0.5) * 4.6);
    vec3 c = vec3(0.010, 0.011, 0.014) * (0.6 + 0.8 * vn(vec2(z * 0.7, y * 2.0)));
    c += vec3(0.020, 0.022, 0.026) * colm;
    float lamp = exp(-(pow(abs(fract(z / 13.8 + 0.3) - 0.5) * 13.8, 2.0) + pow(y - 2.5, 2.0)) * 6.0);
    c += vec3(0.25, 0.55, 1.0) * lamp * 0.8;
    return c;
}

void main() {
    vec2 uv = (2.0 * gl_FragCoord.xy - RENDERSIZE) / RENDERSIZE.y;
    float bass = audioReact * audioBass, lvl = audioReact * audioLevel, hi = audioReact * audioHigh;
    float dith = ign(gl_FragCoord.xy);

    // camera stands on the platform; View turns it from facing the train to looking down the track
    float a = mix(0.0, 1.22, view);
    vec3 fw = normalize(vec3(-cos(a), -0.04, sin(a)));
    vec3 rt = normalize(cross(vec3(0.0, 1.0, 0.0), fw)), up = cross(fw, rt);
    vec3 ro = vec3(0.35, camHeight, 0.0);
    vec3 rd = normalize(uv.x * rt + uv.y * up + 1.25 * fw);

    float travelZ = ACC_speed * 14.0;
    float len = blur * blur * (0.25 + speed) * 11.0 * (1.0 + 0.5 * bass);
    // touch: an eye following the train sees it sharp. The blur lifts around the finger.
    float press = touchReact * max(mouseDown, pinchHold);
    vec2 mp = (2.0 * mousePos - 1.0) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    float md = length(uv - mp);
    float hold = clamp(press, 0.0, 1.0) * exp(-md * md * 3.5);
    len *= 1.0 - 0.97 * hold;
    float glowLift = 1.0 + 0.35 * hold;

    float tWall = (rd.x < -1e-4) ? (-WALL - ro.x) / rd.x : 1e9;
    float tFloor = (rd.y < -1e-4) ? -ro.y / rd.y : 1e9;
    float tCeil = (rd.y > 1e-4) ? (CEIL - ro.y) / rd.y : 1e9;
    vec3 col = vec3(0.0);
    float light = (1.0 + 0.25 * lvl) * glowLift;

    vec3 pw = ro + rd * tWall;
    bool onWall = tWall < 1e8 && pw.y > 0.0 && pw.y < CEIL;
    if (onWall && tWall < tFloor) {
        float fog = exp(-tWall * 0.022);
        vec4 tr = trainBlur(pw.z + travelZ, pw.y, len, dith, 18);
        vec3 c = tr.rgb * light;
        // tubes mirrored in the ribs: bright static lines that the moving steel breaks up
        vec3 R = vec3(-rd.x, rd.y, rd.z);
        float spec = 0.0;
        if (R.y > 0.02) { vec3 pc = pw + R * ((CEIL - pw.y) / R.y); spec = tubeMask(pc.xz); }
        float ribs = pow(0.5 + 0.5 * cos(pw.y * 2.0 * PI * 9.0 + 1.0), 6.0) * smoothstep(1.3, 1.2, pw.y) + 0.6 * smoothstep(0.05, 0.0, abs(pw.y - 2.8)) + 0.5 * smoothstep(0.04, 0.0, abs(pw.y - 2.38));
        float sheen = 0.25 * ribs * exp(-tWall * 0.05) + spec * (0.3 + 0.7 * ribs);
        // grazing streaks of light dragged along the steel
        float drag = vn(vec2((pw.z + travelZ) * 0.05 / (0.2 + blur), pw.y * 26.0));
        c += vec3(0.9, 0.95, 1.0) * sheen * (0.4 + 1.2 * drag) * steel * tubes * tr.a * 1.6 * light;
        // electric glint under the skirt, lifted by the highs
        c += vec3(0.35, 0.6, 1.0) * exp(-pow((pw.y - 0.2) * 9.0, 2.0)) * (0.05 + 0.8 * hi) * tr.a * vn(vec2((pw.z + travelZ) * 0.3, 2.0));
        vec3 tun = tunnelWall(pw.z, pw.y) * (pw.y < TRAIN_H + 0.2 ? 1.0 : 0.6);
        c = mix(tun, c, tr.a);
        col = c * fog;
    } else if (tFloor < tCeil) {
        vec3 pf = ro + rd * tFloor;
        float fog = exp(-tFloor * 0.03);
        float edge = pf.x + WALL;                                 // distance from the platform edge
        float lod = exp(-tFloor * 0.06);
        if (edge < 0.08) {
            col = vec3(0.004);                                    // the pit
        } else {
            // tiles
            vec2 tp = pf.xz / 0.6;
            vec2 tf = abs(fract(tp) - 0.5);
            float joint = smoothstep(0.47, 0.495, max(tf.x, tf.y)) * lod;
            vec3 alb = vec3(0.055, 0.056, 0.06) * (0.75 + 0.5 * hash21(floor(tp)) * lod) * (0.85 + 0.3 * vn(pf.xz * 30.0) * lod);
            // yellow tactile strip with its dome rhythm
            float stripM = smoothstep(0.10, 0.14, edge) * smoothstep(0.78, 0.74, edge) * min(edgeStrip, 1.0);
            vec2 dp = fract(pf.xz / 0.085) - 0.5;
            float dome = smoothstep(0.34, 0.2, length(dp)) * lod;
            vec3 yel = edgeColor.rgb * (0.20 + 0.14 * dome) * edgeStrip;
            alb = mix(alb, yel, stripM);
            // light: tubes overhead plus the glow of the passing windows
            vec4 glow = trainBlur(pf.z + travelZ, 1.8, len + 6.0, dith, 5);
            vec3 lit = vec3(0.85, 0.93, 1.0) * 0.9 * tubes + glow.rgb * 0.5 / (1.0 + edge * edge * 0.6);
            col = alb * lit * (1.0 - 0.6 * joint);
            // mirror: the train and the tubes in the polished floor
            vec3 R = vec3(rd.x, -rd.y, rd.z);
            R = normalize(R + vec3(vn(pf.xz * 7.0) - 0.5, 0.0, vn(pf.xz * 7.0 + 3.0) - 0.5) * 0.03 * lod);
            float F = (0.03 + 0.25 * floorGloss) + 0.75 * pow(1.0 - clamp(-rd.y, 0.0, 1.0), 5.0);
            F *= 1.0 - 0.75 * stripM;
            vec3 rc = vec3(0.0);
            float t2 = (R.x < -1e-4) ? (-WALL - pf.x) / R.x : 1e9;
            float tc2 = (R.y > 1e-4) ? CEIL / R.y : 1e9;
            vec3 p2 = pf + R * t2;
            if (t2 < tc2 && p2.y < CEIL) {
                vec4 tr2 = trainBlur(p2.z + travelZ, p2.y, len + 1.5, dith, 8);
                rc = mix(tunnelWall(p2.z, p2.y), tr2.rgb * light, tr2.a) * exp(-(tFloor + t2) * 0.022);
            } else if (tc2 < 1e8) {
                vec3 pc = pf + R * tc2;
                rc = vec3(0.9, 0.96, 1.0) * tubeMask(pc.xz) * 7.0 * tubes * exp(-(tFloor + tc2) * 0.03);
            }
            col += rc * F * (1.0 - 0.4 * joint);
            col *= fog;
        }
    } else {
        // ceiling: dark slab, cross beams, a row of tube fixtures
        vec3 pc = ro + rd * tCeil;
        float fog = exp(-tCeil * 0.03);
        float beam = smoothstep(0.40, 0.46, abs(fract(pc.z / 2.7) - 0.5));
        col = vec3(0.012, 0.012, 0.014) * (1.0 - 0.6 * beam);
        vec4 glow = trainBlur(pc.z + travelZ, 1.9, len + 8.0, dith, 4);
        col += glow.rgb * 0.02 / (1.0 + pow(pc.x + WALL, 2.0) * 0.3);
        float tm = tubeMask(pc.xz);
        float idz = floor(pc.z / 2.7);
        col += vec3(0.92, 0.97, 1.0) * tm * 9.0 * tubes * (0.86 + 0.14 * sin(TIME * 0.6 + idz * 2.1)) * (1.0 + 0.2 * lvl);
        col += vec3(0.92, 0.97, 1.0) * 0.05 * tubes * exp(-abs(pc.x - 1.1) * 1.6);
        col *= fog;
    }

    col *= exposure;
    col *= 1.0 - 0.18 * dot(uv * 0.6, uv * 0.6);
    col = pow(aces(col), vec3(1.0 / 2.2));
    col += (dith - 0.5) / 255.0;
    gl_FragColor = vec4(col, 1.0);
}
