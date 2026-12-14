/*{
  "DESCRIPTION": "Rumble: sand on a black plate, gathered into cymatic figures. Every few seconds a train passes underneath: a low wave crosses the plate, the sand shakes loose into dust, and behind the wave it settles into a new figure. Bass keeps the sand unsettled; a finger pins the plate and the sand rings around it.",
  "CREDIT": "shader-line, Shades of New York swipe build (card N12). Chladni-style nodal lines of summed plane and radial waves with analytic gradient, static stipple grains, travelling excitation front.",
  "CATEGORIES": ["Generator", "Shades of New York", "Pattern", "Subway"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "symmetry",   "LABEL": "Symmetry",         "TYPE": "long",  "VALUES": [2, 3, 4, 5, 6], "LABELS": ["4 fold", "6 fold", "8 fold", "10 fold", "12 fold"], "DEFAULT": 3, "GROUP": "Scene" },
    { "NAME": "pitch",      "LABEL": "Pitch (figure density)", "TYPE": "float", "MIN": 3.0, "MAX": 22.0, "DEFAULT": 10.0, "GROUP": "Scene" },
    { "NAME": "overtone",   "LABEL": "Overtone",         "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.7, "GROUP": "Scene" },
    { "NAME": "radial",     "LABEL": "Ring Mode",        "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 0.8,  "GROUP": "Scene" },
    { "NAME": "morphSpeed", "LABEL": "Slow Morph",       "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.12, "GROUP": "Scene" },
    { "NAME": "spinSpeed",  "LABEL": "Plate Spin",       "TYPE": "float", "MIN": -1.0, "MAX": 1.0, "DEFAULT": 0.0, "GROUP": "Scene" },
    { "NAME": "trainRate",  "LABEL": "Train Frequency",  "TYPE": "float", "MIN": 0.0, "MAX": 0.5, "DEFAULT": 0.07, "GROUP": "Train" },
    { "NAME": "rumble",     "LABEL": "Rumble Strength",  "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Train" },
    { "NAME": "trainAngle", "LABEL": "Train Direction",  "TYPE": "float", "MIN": -3.14, "MAX": 3.14, "DEFAULT": 0.25, "GROUP": "Train" },
    { "NAME": "trainLight", "LABEL": "Passing Light",    "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.3,  "GROUP": "Train" },
    { "NAME": "trainColor", "LABEL": "Passing Light Colour", "TYPE": "color", "DEFAULT": [1.0, 0.82, 0.55, 1.0],   "GROUP": "Train" },
    { "NAME": "lineWidth",  "LABEL": "Ridge Width",      "TYPE": "float", "MIN": 0.002, "MAX": 0.04, "DEFAULT": 0.007, "GROUP": "Sand" },
    { "NAME": "dust",       "LABEL": "Loose Dust",       "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Sand" },
    { "NAME": "sandSize",  "LABEL": "Sand Coarseness",       "TYPE": "float", "MIN": 1.0, "MAX": 5.0, "DEFAULT": 1.6,  "GROUP": "Sand" },
    { "NAME": "sand",       "LABEL": "Sand Colour",      "TYPE": "color", "DEFAULT": [0.95, 0.90, 0.82, 1.0],      "GROUP": "Sand" },
    { "NAME": "dustColor",  "LABEL": "Coarse Grain Colour", "TYPE": "color", "DEFAULT": [0.95, 0.90, 0.82, 1.0],   "GROUP": "Sand" },
    { "NAME": "touchReact", "LABEL": "Touch Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "plateColor", "LABEL": "Plate Colour",     "TYPE": "color", "DEFAULT": [0.0022, 0.0022, 0.0028, 1.0], "GROUP": "Light" },
    { "NAME": "exposure",   "LABEL": "Exposure",         "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "audioReact", "LABEL": "Audio Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" }
  ],
  "PASSES": [ { } ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_morphSpeed (TIME * morphSpeed)
#define ACC_spinSpeed (TIME * spinSpeed)
#define ACC_trainRate (TIME * trainRate)


// One stateless 2D pass. The plate's vibration is a sum of standing waves; sand sits where the sum is zero.
// Distance to that zero line is |f| / |grad f| with the gradient worked out by hand, so ridges keep one width.
// Grains are a static stipple on the screen: they appear and vanish in place as the figure moves, never crawl.

#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;

float hash21(vec2 p) { vec3 p3 = fract(vec3(p.xyx) * 0.1031); p3 += dot(p3, p3.yzx + 33.33); return fract((p3.x + p3.y) * p3.z); }
vec2 hash22(vec2 p) { vec3 p3 = fract(vec3(p.xyx) * vec3(0.1031, 0.1030, 0.0973)); p3 += dot(p3, p3.yzx + 33.33); return fract((p3.xx + p3.yz) * p3.zy); }
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }

// round static grains: x = how much sand must be here before this grain shows (0..1), y = its shape
vec2 grains(vec2 px, float size) {
    vec2 g = px / size, ip = floor(g), fp = fract(g);
    vec2 o = 0.3 + 0.4 * hash22(ip);
    float shape = smoothstep(0.52, 0.18, length(fp - o));
    return vec2(hash21(ip + 17.3), shape);
}

void main() {
    vec2 uv = (2.0 * gl_FragCoord.xy - RENDERSIZE) / RENDERSIZE.y;
    float asp = RENDERSIZE.x / RENDERSIZE.y;
    float bass = audioReact * audioBass;

    // the train: a front that crosses the plate, rests off-screen, and comes again
    vec2 tdir = vec2(cos(trainAngle), sin(trainAngle));
    float ph = fract(ACC_trainRate);
    float passN = floor(ACC_trainRate);
    float xc = mix(-4.2, 4.2, ph);
    float along = dot(uv, tdir);
    float env = exp(-pow((along - xc) / 0.85, 2.0));                 // where the rumble is right now
    float behind = smoothstep(-0.9, 0.9, xc - along);                // 0 ahead of the front, 1 after it has passed
    float shakeAmt = rumble * env + 0.35 * bass;

    // the plate wobbles as the wave goes through (a slow 2 Hz roll, not a buzz)
    vec2 p = uv;
    float roll = sin(along * 7.0 - TIME * 12.0);
    p += vec2(-tdir.y, tdir.x) * 0.010 * shakeAmt * roll + tdir * 0.006 * shakeAmt * sin(along * 5.0 - TIME * 9.0 + 1.3);
    float sa = ACC_spinSpeed; float cs = cos(sa), sn = sin(sa);
    p = vec2(cs * p.x - sn * p.y, sn * p.x + cs * p.y);

    // each pass leaves a new figure behind it; between passes it keeps drifting slowly
    float M = passN + behind + ACC_morphSpeed;
    float ph1 = 1.7 * M, ph2 = 2.9 * M + 1.0, ph3 = 2.3 * M;
    float mixB = overtone * (0.55 + 0.45 * sin(1.3 * M + 0.7));
    float ringA = radial * (0.6 + 0.4 * sin(0.9 * M + 2.0));

    int K = int(symmetry);
    float fK = float(K);
    float n1 = pitch, n2 = pitch * 1.618;
    float f = 0.0; vec2 gr = vec2(0.0);
    float fb = 0.0; vec2 grb = vec2(0.0);                             // the overtone's own figure, drawn across the first
    for (int i = ZERO; i < 6; i++) {
        if (i >= K) break;
        float a = PI * float(i) / fK;
        vec2 d1 = vec2(cos(a), sin(a));
        vec2 d2 = vec2(cos(a + 0.5 * PI / fK), sin(a + 0.5 * PI / fK));
        float t1 = n1 * dot(p, d1) + ph1, t2 = n2 * dot(p, d2) + ph2;
        f += cos(t1); gr -= sin(t1) * n1 * d1;
        fb += cos(t2); grb -= sin(t2) * n2 * d2;
    }
    f /= fK; gr /= fK; fb /= fK; grb /= fK;
    float r = max(length(p), 1e-3);
    float t3 = pitch * 0.9 * r - ph3;
    f += ringA * cos(t3);
    gr -= ringA * sin(t3) * pitch * 0.9 * p / r;
    float t4 = pitch * 0.55 * r + ph1 * 0.6;
    fb += 0.5 * ringA * cos(t4);
    grb -= 0.5 * ringA * sin(t4) * pitch * 0.55 * p / r;

    // touch: a finger damps the plate, so a node forms there and the sand rings around it
    float present = clamp(max(mouseDown, pinchHold), 0.0, 1.0) * touchReact;
    vec2 m = (2.0 * mousePos - 1.0) * vec2(asp, 1.0);
    vec2 dm = uv - m; float rm = max(length(dm), 1e-3);
    float tenv = present * exp(-rm * rm * 3.5);
    float qf = pitch * 2.2, tt = qf * rm - 1.57 + 3.0 * length(mouseDelta);
    f = mix(f, 1.4 * cos(tt), tenv * 0.85);
    gr = mix(gr, -1.4 * sin(tt) * qf * dm / rm, tenv * 0.85);

    fb = mix(fb, 1.0, tenv);
    float distB = abs(fb) / max(length(grb), 0.6);
    float dist = abs(f) / max(length(gr), 0.6);                       // distance to the nearest nodal line

    // sand: a packed ridge on the line, loose grains thinning away from it, dust thrown up by the rumble
    float pxl = 2.0 / RENDERSIZE.y;
    float w = max(lineWidth, 1.2 * pxl) * (1.0 + 1.8 * shakeAmt);
    float ridge = exp(-pow(dist / w, 2.0)) / (1.0 + 1.2 * shakeAmt);
    float halo = dust * (0.55 * exp(-dist / (w * 5.0)) + 0.16 * exp(-dist / (w * 22.0)));
    float air = dust * 0.10 * shakeAmt;
    float plate = smoothstep(1.08, 0.45, length(uv * vec2(0.56, 0.92)));
    float wB = w * 0.8;
    float ridgeB = mixB * exp(-pow(distB / wB, 2.0)) / (1.0 + 1.2 * shakeAmt);
    halo += mixB * dust * (0.40 * exp(-distB / (wB * 5.0)) + 0.10 * exp(-distB / (wB * 22.0)));
    ridge = max(ridge, ridgeB * 0.8);
    float density = clamp(ridge * 0.9 + halo + air, 0.0, 1.0) * plate;

    float gs = sandSize * RENDERSIZE.y / 540.0;
    vec2 g1 = grains(gl_FragCoord.xy, gs);
    vec2 g2 = grains(gl_FragCoord.xy + 31.7, gs * 2.3);
    float lit = 0.0;
    lit += g1.y * smoothstep(0.0, 0.10, density - g1.x) * 0.85;
    float litB = g2.y * smoothstep(0.0, 0.10, density * 0.8 - g2.x) * 0.55;   // the coarse grains carry the second colour
    lit += ridge * plate * 0.55;                                       // the packed core reads as solid
    float hiGain = 1.0 + 0.5 * audioReact * audioHigh * g1.x;

    vec3 col = (sand.rgb * lit + dustColor.rgb * litB) * hiGain;
    // matte plate (kept darker than the sand whatever colour it is given), and the train's light passing somewhere below it
    vec3 LUMA = vec3(0.3, 0.55, 0.15);
    col += plateColor.rgb * min(1.0, 0.12 * dot(sand.rgb, LUMA) / max(dot(plateColor.rgb, LUMA), 1e-4)) * plate;
    col += trainColor.rgb * trainLight * rumble * env * plate * (0.035 + 0.10 * density);
    col += sand.rgb * tenv * 0.03;

    col *= exposure;
    col = pow(clamp(col / (1.0 + 0.25 * col), 0.0, 1.0), vec3(1.0 / 2.2));
    col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
    gl_FragColor = vec4(col, 1.0);
}
