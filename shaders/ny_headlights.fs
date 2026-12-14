/*{
  "DESCRIPTION": "Avenue traffic as a long exposure: rows of wet asphalt ribbons with chrome edges roll toward you like slow waves, and every ribbon carries lanes of light trails, white headlights on one, red and orange tail lights on the next, streaming in opposite directions past dashed lane marks. Flatten the waves and it becomes a straight night avenue. Bass lifts the swell and thickens the trails, highs put sparks in them.",
  "CREDIT": "shader-line, Shades of New York swipe build (cards 035A + 035B): painter's-order stack of sine ribbons in perspective, each shaded as a wet road with procedural long-exposure streaks",
  "CATEGORIES": ["Generator", "Shades of New York", "2D", "Pattern", "Street"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "driftSpeed",  "LABEL": "Approach Speed",     "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.12, "GROUP": "Scene" },
    { "NAME": "flowSpeed",   "LABEL": "Traffic Speed",      "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.4,  "GROUP": "Scene" },
    { "NAME": "swaySpeed",   "LABEL": "Wave Sway Speed",    "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.25, "GROUP": "Scene" },
    { "NAME": "waveAmt",     "LABEL": "Avenue to Waves",    "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 1.0,  "GROUP": "Road" },
    { "NAME": "waveLength",  "LABEL": "Wave Length",        "TYPE": "float", "MIN": 0.5, "MAX": 3.0, "DEFAULT": 1.3,  "GROUP": "Road" },
    { "NAME": "roadWidth",   "LABEL": "Ribbon Width",       "TYPE": "float", "MIN": 0.3, "MAX": 1.5, "DEFAULT": 1.0,  "GROUP": "Road" },
    { "NAME": "chromeAmt",   "LABEL": "Chrome Edges",       "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.9,  "GROUP": "Road" },
    { "NAME": "laneMarks",   "LABEL": "Lane Marks",         "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.6,  "GROUP": "Road" },
    { "NAME": "wet",         "LABEL": "Wet Shine",          "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.7,  "GROUP": "Road" },
    { "NAME": "trailAmt",    "LABEL": "Trail Brightness",   "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Trails" },
    { "NAME": "density",     "LABEL": "Traffic Density",    "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.55, "GROUP": "Trails" },
    { "NAME": "lanes",       "LABEL": "Lanes",              "TYPE": "float", "MIN": 2.0, "MAX": 9.0, "DEFAULT": 5.0,  "GROUP": "Trails" },
    { "NAME": "headColor",   "LABEL": "Headlight Colour",   "TYPE": "color", "DEFAULT": [1.0, 0.95, 0.86, 1.0],       "GROUP": "Trails" },
    { "NAME": "tailColor",   "LABEL": "Tail Light Colour",  "TYPE": "color", "DEFAULT": [1.0, 0.20, 0.03, 1.0],       "GROUP": "Trails" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity",   "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "exposure",    "LABEL": "Exposure",           "TYPE": "float", "MIN": 0.3, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "horizon",     "LABEL": "Horizon Height",     "TYPE": "float", "MIN": 0.2, "MAX": 1.3, "DEFAULT": 1.0,  "GROUP": "Camera" },
    { "NAME": "audioReact",  "LABEL": "Audio Reactivity",   "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" }
  ],
  "PASSES": [ { } ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_driftSpeed (TIME * driftSpeed)
#define ACC_flowSpeed (TIME * flowSpeed)
#define ACC_swaySpeed (TIME * swaySpeed)


// Cards 035A (the avenue: white trails one way, red the other, wet asphalt) and 035B (roads as rolling chrome
// ribbons). One idea: every ribbon is a road. Rows are drawn back to front; inside a row, "v" runs across the
// road (lanes) and "u" along it (the direction the long exposure smears).

#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;
const float TAU = 6.28318530718;
const int ROWS = 14;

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

void main() {
    vec2 uv = (2.0 * gl_FragCoord.xy - RENDERSIZE) / RENDERSIZE.y;
    float px = 2.0 / RENDERSIZE.y;
    vec2 mu = (2.0 * mousePos - 1.0) * vec2(RENDERSIZE.x / RENDERSIZE.y, 1.0);
    float press = touchReact * max(mouseDown, pinchHold);

    float travel = ACC_driftSpeed * 0.6;
    float fr = fract(travel), base = floor(travel);
    float swell = 1.0 + 0.03 * audioReact * audioBass;
    float amp = 0.50 * waveAmt * swell;

    // sky: black, with the glow of the avenue's far end on the horizon
    vec3 col = vec3(0.004, 0.005, 0.009);
    col += mix(tailColor.rgb, headColor.rgb, 0.3) * 0.05 * exp(-abs(uv.y - horizon) * 5.0) * exp(-uv.x * uv.x * 0.6);

    for (int i = ZERO; i < ROWS; i++) {
        float d = float(ROWS - 1 - i) - fr;                 // 0 = nearest, drawn last
        float rowId = float(ROWS - 1 - i) + base;           // stays with the row as it approaches
        float h1 = hash11(rowId + 1.7), h2 = hash11(rowId * 3.3 + 9.1);
        float s = 1.0 / (1.0 + 0.5 * max(d, -0.9));
        float yb = horizon - (horizon + 1.55) * s;
        float xw = uv.x / s;
        float arg = xw * (TAU / (2.6 * waveLength)) + h1 * TAU + 0.5 * sin(ACC_swaySpeed * (0.6 + 0.5 * h2) + h1 * 9.0);
        float sn = sin(arg), cn = cos(arg);
        // a touch raises the ribbons under the finger
        float tb = press * 0.16 * exp(-pow((uv.x - mu.x) * 2.6, 2.0)) * exp(-pow((yb + 0.25 * s - mu.y) * 2.8, 2.0));
        float crest = yb + amp * s * (0.5 + 0.5 * sn) + tb;
        float w = 0.40 * roadWidth * s;
        float e = px * 1.2;
        float cover = smoothstep(-e, e, crest - uv.y);
        if (cover <= 0.0) continue;
        float v = (crest - uv.y) / w;                       // 0 at the far edge of the road, 1 at the near edge
        float slope = amp * 0.5 * cn * (TAU / (2.6 * waveLength));
        vec3 n = normalize(vec3(-slope, 1.0, 0.55));
        float dirS = mod(rowId, 2.0) * 2.0 - 1.0;           // alternate rows drive the other way
        vec3 lightC = mix(headColor.rgb, tailColor.rgb, step(0.0, dirS));
        vec3 rowCol;
        float fog = exp(-max(d, 0.0) * 0.12);

        if (v < 1.0) {
            // --- road surface
            float u = xw + h2 * 40.0;
            float L = lanes;
            float lv = v * L, li = floor(lv), lf = fract(lv);
            float lh = hash11(li * 5.3 + rowId * 2.1);
            float lanePx = w / L / px;                       // lane width in pixels
            float tflow = ACC_flowSpeed * (1.4 + 0.8 * lh) * dirS;
            // long-exposure streaks: stretched noise sliding along the road
            float n1 = vnoise(vec2(u * 0.4 - tflow, li * 7.3 + rowId * 1.7));
            float n2 = vnoise(vec2(u * 1.7 - tflow * 1.6, li * 3.1 + rowId * 4.3 + 20.0));
            float thr = 1.0 - density;
            float streak = 0.04 + 0.96 * smoothstep(thr - 0.10, thr + 0.22, n1) * (0.35 + 0.65 * n2);
            float soft = clamp(1.5 / lanePx, 0.02, 0.5);
            float c1 = abs(lf - 0.36), c2 = abs(lf - 0.64);  // a pair of lamps per car
            float lineW = 0.04;
            float lines = (1.0 - smoothstep(lineW - soft, lineW + soft, c1)) + (1.0 - smoothstep(lineW - soft, lineW + soft, c2));
            lines *= min(1.0, lineW / soft);
            float hair = pow(0.5 + 0.5 * cos(lf * TAU * 5.0 + lh * 6.0), 6.0) * 0.25 * smoothstep(4.0, 14.0, lanePx);
            float halo = exp(-pow((lf - 0.5) * 2.6, 2.0));
            float spark = 1.0 + 0.7 * audioReact * audioHigh * smoothstep(0.6, 0.9, n2);
            float tAmt = trailAmt * (1.0 + 0.35 * audioReact * audioBass) * (1.0 + 1.5 * tb / 0.16);
            vec3 hot = lightC * (0.5 + 0.5 * lightC) + vec3(0.06) * streak;
            vec3 trails = (hot * lines * 5.5 + lightC * lightC * hair * 1.4) * streak * spark * tAmt
                        + lightC * lightC * halo * (0.05 + 0.22 * wet) * streak * tAmt;
            // --- asphalt: dark, wet, lit by a lamp up the avenue and by its own traffic
            float grit = vnoise(vec2(u * 60.0, v * 40.0)) * smoothstep(8.0, 30.0, lanePx * L * 0.3);
            vec3 asph = vec3(0.012, 0.013, 0.016) * (0.7 + 0.6 * grit);
            vec3 l = normalize(vec3(-0.45, 0.75, 0.5));
            float sp = pow(max(dot(n, normalize(l + vec3(0.0, 0.3, 1.0))), 0.0), mix(18.0, 60.0, wet));
            vec3 road = asph + vec3(1.0, 0.72, 0.42) * sp * (0.05 + 0.30 * wet);
            // dashed lane marks between lanes
            float dashSoft = clamp(1.0 / lanePx, 0.01, 0.3);
            float mark = (1.0 - smoothstep(0.035, 0.035 + dashSoft, min(lf, 1.0 - lf))) * bandf(fract(u * 1.6), 0.15, 0.55, 0.03)
                       * step(0.5, li + step(0.5, lf)) * step(li + step(0.5, lf), L - 0.5);
            road += vec3(0.28, 0.28, 0.26) * mark * laneMarks * (0.5 + 0.5 * max(dot(n, l), 0.0));
            // --- chrome edges: ribbed strips that mirror the softboxes and the traffic
            float ed = min(v, 1.0 - v);
            float cm = (1.0 - smoothstep(0.04, 0.055, ed)) * chromeAmt;
            float ribs = 0.55 + 0.45 * cos(ed * 330.0) * smoothstep(3.0, 9.0, w * 0.07 / px);
            float mir = smoothstep(-0.2, 0.9, sin(slope * 3.0 + 1.2 + u * 0.3)) ;
            vec3 chrome = (vec3(0.01) + vec3(0.85, 0.9, 1.0) * mir * mir * 1.3 + lightC * 0.35 * (1.0 - mir)) * ribs;
            rowCol = mix(road + trails, chrome, cm);
            // the row in front shades the near edge
            rowCol *= 0.7 + 0.3 * smoothstep(1.0, 0.85, v);
        } else {
            // --- under the ribbon: polished underside falling into shadow, warmed by the tail lights
            float k = v - 1.0;
            float under = exp(-k * 3.5);
            float mir = smoothstep(-0.3, 0.8, sin(slope * 4.0 - 0.7 + xw * 0.35 + k * 2.0));
            rowCol = (vec3(0.05, 0.055, 0.065) * mir * chromeAmt + lightC * 0.22 * (1.0 - mir) * exp(-k * 3.0)) * under;
            rowCol += vec3(0.5, 0.52, 0.55) * chromeAmt * exp(-k * 40.0) * 0.5;      // the edge lip catches light
        }
        rowCol *= fog;
        rowCol *= smoothstep(float(ROWS) - 1.0, float(ROWS) - 2.5, d);              // far rows are born out of the dark
        col = mix(col, rowCol, cover);
    }

    col *= exposure;
    vec2 q = isf_FragNormCoord - 0.5;
    col *= 1.0 - 0.6 * dot(q, q);
    col = pow(aces(col), vec3(1.0 / 2.2));
    col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
    gl_FragColor = vec4(col, 1.0);
}
