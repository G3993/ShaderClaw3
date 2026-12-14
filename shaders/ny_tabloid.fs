/*{
  "DESCRIPTION": "Tabloid covers as a sea of curling newsprint: rows of page stacks roll past each other in slow waves, printed with bold halftone pictures (targets, beams over a skyline, bursts, smoke), red and yellow banner blocks and abstract headline bars, nothing readable. The dots swell and shrink as the pictures move. Bass fattens the ink, mids lift the waves; a touch presses the paper down and floods the dots under the finger.",
  "CREDIT": "shader-line: layered wave occlusion (front-to-back crest search), dot-centre-sampled two-screen halftone with footprint fade, analytic anti-aliasing. After Lu's swipe cards 058A and 058B Tabloid.",
  "CATEGORIES": ["Generator", "Shades of New York", "Pattern", "Print"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "drift",      "LABEL": "Row Drift",        "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.25, "GROUP": "Scene" },
    { "NAME": "rise",       "LABEL": "Rise",             "TYPE": "float", "MIN": -1.5, "MAX": 1.5, "DEFAULT": 0.12, "GROUP": "Scene" },
    { "NAME": "rows",       "LABEL": "Rows",             "TYPE": "float", "MIN": 1.5, "MAX": 8.0, "DEFAULT": 3.0,  "GROUP": "Scene" },
    { "NAME": "tilt",       "LABEL": "Tilt",             "TYPE": "float", "MIN": -1.0, "MAX": 1.0, "DEFAULT": 0.18, "GROUP": "Scene" },
    { "NAME": "waveHeight", "LABEL": "Wave Height",      "TYPE": "float", "MIN": 0.0, "MAX": 1.3, "DEFAULT": 0.85, "GROUP": "Paper" },
    { "NAME": "waveSpeed",  "LABEL": "Wave Speed",       "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.25, "GROUP": "Paper" },
    { "NAME": "pageEdge",   "LABEL": "Page Stack Edge",  "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.5,  "GROUP": "Paper" },
    { "NAME": "dotScale",   "LABEL": "Halftone Screen",  "TYPE": "float", "MIN": 8.0, "MAX": 90.0, "DEFAULT": 46.0, "GROUP": "Print" },
    { "NAME": "inkGain",    "LABEL": "Ink Weight",       "TYPE": "float", "MIN": 0.2, "MAX": 1.6, "DEFAULT": 1.0,  "GROUP": "Print" },
    { "NAME": "pictureSpeed", "LABEL": "Picture Motion", "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Print" },
    { "NAME": "spotRed",    "LABEL": "Spot Red",         "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Print" },
    { "NAME": "spotYellow", "LABEL": "Spot Yellow",      "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.7,  "GROUP": "Print" },
    { "NAME": "banners",    "LABEL": "Banner Blocks",    "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Print" },
    { "NAME": "paperTone",  "LABEL": "Newsprint Colour",    "TYPE": "color", "DEFAULT": [0.86, 0.80, 0.67, 1.0],  "GROUP": "Print" },
    { "NAME": "inkTone",    "LABEL": "Black Ink Colour",    "TYPE": "color", "DEFAULT": [0.05, 0.045, 0.05, 1.0], "GROUP": "Print" },
    { "NAME": "redInk",     "LABEL": "Spot Ink A (Red)",    "TYPE": "color", "DEFAULT": [0.80, 0.09, 0.07, 1.0],  "GROUP": "Print" },
    { "NAME": "yellowInk",  "LABEL": "Spot Ink B (Yellow)", "TYPE": "color", "DEFAULT": [0.94, 0.72, 0.10, 1.0],  "GROUP": "Print" },
    { "NAME": "touchReact", "LABEL": "Touch Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "tint",       "LABEL": "Key Light Colour", "TYPE": "color", "DEFAULT": [1.0, 0.93, 0.80, 1.0],       "GROUP": "Light" },
    { "NAME": "shadowDepth","LABEL": "Shadow Depth",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.8,  "GROUP": "Light" },
    { "NAME": "exposure",   "LABEL": "Exposure",         "TYPE": "float", "MIN": 0.3, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "audioReact", "LABEL": "Audio Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" }
  ],
  "PASSES": [ { } ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_drift (TIME * drift)
#define ACC_rise (TIME * rise)
#define ACC_waveSpeed (TIME * waveSpeed)
#define ACC_pictureSpeed (TIME * pictureSpeed)


// Stateless, single pass, 2D. Each row is a curling stack of pages; a pixel belongs to the front-most row whose crest is above it.

#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;

float h11(float n) { return fract(sin(n * 127.1 + 3.7) * 43758.5453); }
float h21(vec2 p) { vec3 p3 = fract(vec3(p.xyx) * 0.1031); p3 += dot(p3, p3.yzx + 33.33); return fract((p3.x + p3.y) * p3.z); }
float vn(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(h21(i), h21(i + vec2(1.0, 0.0)), f.x), mix(h21(i + vec2(0.0, 1.0)), h21(i + vec2(1.0, 1.0)), f.x), f.y);
}
mat2 rot(float a) { float c = cos(a), s = sin(a); return mat2(c, -s, s, c); }
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }

// the crest line of row k at x
float crest(float k, float x, float dy, vec3 tch) {
    float ph = h11(k) * 2.2 + k * PI;                       // neighbours run roughly in antiphase, so the sheets interleave
    float tw = ACC_waveSpeed * (0.8 + 0.4 * h11(k + 7.0)) * (mod(k, 2.0) * 2.0 - 1.0);
    float amp = waveHeight * dy * (1.0 + 0.12 * audioReact * audioMid);
    float y = k * dy + amp * (0.62 * sin(x * 1.75 / dy + ph + tw) + 0.30 * sin(x * 0.83 / dy - ph * 1.7 - tw * 0.63));
    vec2 d = vec2(x, k * dy) - tch.xy;
    y -= tch.z * 0.55 * dy * exp(-dot(d, d) / (1.4 * dy * dy));   // touch presses the paper down
    return y;
}

// printed tone of the covers on one row: x = black ink 0..1, y = spot colour coverage, z = which spot (0 red, 1 yellow)
vec3 cover(vec2 u, float row, float dy) {
    float W = dy * 2.1;
    float pid = floor(u.x / W);
    vec2 c = vec2(fract(u.x / W) - 0.5, u.y / dy);
    vec3 h = vec3(h21(vec2(pid, row)), h21(vec2(pid + 31.0, row * 1.7)), h21(vec2(pid * 1.3 + 5.0, row + 11.0)));
    float t = ACC_pictureSpeed;
    float barH = 0.24 * banners * smoothstep(0.50, 0.56, h.y + 0.0 * dy) ;
    float dark = 0.0, spot = 0.0, hue = step(0.55, h.z);
    float gut = smoothstep(0.5, 0.47, abs(c.x));             // gutter between covers
    if (c.y < barH) {
        // banner block with abstract headline bars: runs of ink, no letters
        vec2 hc = vec2(floor((c.x + 0.5) * 22.0), floor(c.y / barH * 2.4));
        float word = step(0.42, vn(vec2(hc.x * 0.33 + h.x * 40.0, hc.y * 5.0 + row * 3.0)));
        float line = step(0.18, fract(c.y / barH * 2.4)) * step(abs(c.x), 0.40);
        dark = word * line * step(0.5, hc.y + 0.6 * h.y) * 0.96;
        spot = 1.0;
    } else {
        vec2 q = vec2(c.x * 2.1, c.y - barH - 0.8);          // picture area, q about (-1..1, -0.8..1)
        float ty = floor(h.x * 4.0);
        if (ty < 0.5) {                                      // target: rings around a wandering centre
            vec2 cc = 0.28 * vec2(sin(t * 0.7 + h.y * 6.0), 0.6 * cos(t * 0.5 + h.z * 6.0));
            float r = length((q - cc) * vec2(1.0, 1.25));
            dark = 0.08 + 0.62 * (0.5 + 0.5 * cos(r * 9.5 - 0.6 * sin(t * 0.4 + h.z * 9.0))) * smoothstep(1.5, 0.3, r);
            dark = mix(dark, 0.97, smoothstep(0.20, 0.15, r));
            dark = mix(dark, 0.0, smoothstep(0.07, 0.04, length(q - cc - vec2(-0.06, -0.05))));
            spot = smoothstep(1.0, 1.15, r);
        } else if (ty < 1.5) {                               // beam: a disc of light sweeping over block towers
            float sway = 0.35 * sin(t * 0.45 + h.y * 6.0);
            vec2 s = q - vec2(sway, -0.45);
            float disc = smoothstep(0.02, -0.02, length(s * vec2(1.0, 3.2)) - 0.42);
            float cone = smoothstep(0.05, -0.05, abs(s.x) - (0.16 + 0.38 * max(s.y, 0.0))) * step(0.0, s.y);
            float sky = 0.42 + 0.3 * vn(q * 2.5 + vec2(t * 0.1, h.z * 7.0)) - 0.25 * q.y;
            float bx = floor(q.x * 7.0 + h.z * 3.0);
            float tower = step(1.05 - 0.75 * h21(vec2(bx, pid + row)), q.y + 0.45);
            dark = mix(sky, 0.10 + 0.15 * s.y, cone * 0.9);
            dark = max(dark, tower * mix(0.95, 0.62, cone));
            dark = max(dark, disc * 0.93);
            spot = cone * 0.85 * (1.0 - tower); hue = 1.0;
        } else if (ty < 2.5) {                               // burst: turning rays
            vec2 s = q - vec2(0.2 * sin(h.y * 6.0), 0.05);
            float r = length(s), an = atan(s.y, s.x) + t * 0.12 * (h.z - 0.5);
            float ray = smoothstep(-0.25, 0.25, sin(an * 11.0));
            dark = mix(0.06, 0.70, ray) * smoothstep(0.18, 0.4, r) + 0.9 * smoothstep(0.30, 0.25, r) * smoothstep(0.16, 0.2, r);
            spot = max(smoothstep(0.20, 0.16, r), (1.0 - ray) * smoothstep(0.9, 1.2, r));
        } else {                                             // smoke: rolling soft tone with a hard diagonal block
            float n = vn(q * 1.7 + vec2(t * 0.15, h.y * 9.0)) * 0.65 + vn(q * 3.9 - vec2(t * 0.11, h.z * 4.0)) * 0.35;
            dark = smoothstep(0.25, 0.85, n) * 0.8;
            spot = smoothstep(0.02, -0.02, q.x * 0.7 + q.y + 0.75 + 0.3 * sin(t * 0.3 + h.y * 6.0));
        }
    }
    return vec3(dark * gut, spot * gut, hue);
}

// one halftone screen: tone is read at each dot's centre so dots stay round; fades to flat tone when dots get sub-pixel
float screenDots(vec2 u, float freq, float ang, float w, float row, float dy, int ch, float gain, out float hue) {
    mat2 r = rot(ang);
    vec2 g = r * u * freq;
    vec2 cell = floor(g) + 0.5;
    vec3 cv = cover((cell / freq) * r, row, dy);             // v * M = transpose(M) * v: back to paper space
    hue = cv.z;
    float tone = clamp((ch == 0 ? cv.x : cv.y) * gain, 0.0, 1.0);
    float rad = sqrt(tone) * 0.74;
    float fw = w * freq;
    float m = clamp(0.5 + 0.5 * (rad - length(g - cell)) / max(fw, 1e-4), 0.0, 1.0);
    return mix(m, min(PI * rad * rad, 1.0), smoothstep(0.22, 0.55, fw));
}

void main() {
    vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE) / RENDERSIZE.y;
    float px = 1.0 / RENDERSIZE.y;
    float asp = RENDERSIZE.x / RENDERSIZE.y;
    mat2 R = rot(tilt * 0.6);
    vec2 scroll = vec2(0.0, -ACC_rise * 0.08);
    vec2 pw = R * p + scroll;
    float dy = 1.0 / rows;

    float press = touchReact * max(mouseDown, pinchHold);
    vec2 mw = R * ((mousePos - 0.5) * vec2(asp, 1.0)) + scroll;
    vec3 tch = vec3(mw, press);

    // front-to-back: the lowest row whose crest is above this pixel owns it
    float k0 = floor(pw.y / dy);
    float k = k0 + 3.0, yc = 1e3, prev = -1e3;
    for (int i = ZERO; i < 6; i++) {
        float kk = k0 - 2.0 + float(i);
        float y = crest(kk, pw.x, dy, tch);
        if (y > pw.y) { k = kk; yc = y; break; }
        prev = max(prev, y);
    }
    float v = max(yc - pw.y, 0.0);
    float gap = pw.y - prev;                                 // height above the sheet in front
    float e = 0.004;
    float slope = (crest(k, pw.x + e, dy, tch) - yc) / e;

    // the page rolls over at the crest: surface distance runs faster than screen distance there
    float lipW = pageEdge * 0.085 * dy;
    float vs = max(v - lipW, 0.0);
    float s = vs + 0.55 * sqrt(vs * dy * 0.35);
    float stretch = 1.0 + 0.55 * 0.5 * sqrt(dy * 0.35 / max(vs, 1e-4));
    float dir = mod(k, 2.0) * 2.0 - 1.0;
    vec2 u = vec2(pw.x + ACC_drift * 0.12 * dir * (0.6 + 0.8 * h11(k + 3.0)) + h11(k) * 9.0, s);

    // print
    vec2 dm = pw - mw;
    float fall = press * exp(-dot(dm, dm) / 0.03);
    float gain = inkGain * (1.0 + 0.22 * audioReact * audioBass) * (1.0 + 0.9 * fall);
    float w = px * min(stretch, 6.0);
    float fib = vn(u * vec2(90.0, 260.0)) * 0.5 + vn(u * 420.0) * 0.5;
    // inks come from the colour inputs; the black is pulled darker than the paper whenever the two are close in value
    vec3 PAPER = paperTone.rgb, RED = redInk.rgb, YELLOW = yellowInk.rgb;
    vec3 lumW = vec3(0.3, 0.55, 0.15);
    vec3 INK = inkTone.rgb * min(1.0, 0.45 * dot(PAPER, lumW) / max(dot(inkTone.rgb, lumW), 1e-3));
    vec3 col = PAPER * (0.93 + 0.09 * fib);
    float hue, hk;
    float mS = screenDots(u, dotScale * 0.82, 1.31, w, k, dy, 1, 1.0, hue);
    float mK = screenDots(u, dotScale, 0.785, w, k, dy, 0, gain, hk);
    vec3 spotCol = mix(RED, YELLOW, hue);
    col = mix(col, spotCol * (0.92 + 0.1 * fib), mS * mix(spotRed, spotYellow, hue));
    col = mix(col, INK, mK * 0.96);

    // light: crest catches the key, the sheet falls into the shadow of the stack in front of it
    float lit = 0.70 + 0.34 * exp(-vs / (0.7 * dy));
    lit *= 1.0 + 0.30 * clamp(slope, -1.2, 1.2);
    float sh = smoothstep(0.0, 0.30 * dy, gap);
    lit *= mix(1.0 - 0.80 * shadowDepth, 1.0, sh);
    col *= lit;

    // the cut edge of the page stack along the crest
    float lip = smoothstep(lipW + px, lipW - px, v) * step(1e-4, lipW);
    float lv = v / max(lipW, 1e-4);
    float sheets = 0.5 + 0.5 * sin(lv * PI * 7.0);
    sheets = mix(sheets, 0.5, smoothstep(0.25, 0.6, px / max(lipW, 1e-4) * 7.0));
    vec3 edge = PAPER * vec3(0.860465, 0.775, 0.626866) * (0.62 + 0.38 * sheets) * (0.75 + 0.5 * clamp(0.5 + slope, 0.0, 1.0));
    edge += PAPER * vec3(0.290698, 0.275, 0.238806) * smoothstep(0.25, 0.0, lv);
    col = mix(col, edge * mix(1.0 - 0.5 * shadowDepth, 1.0, sh), lip);

    col *= tint.rgb * 1.08;
    col += fall * 0.04 * tint.rgb;
    col *= exposure;
    col *= 1.0 - 0.30 * dot(p, p);
    col = mix(col, 0.72 + 0.28 * tanh((col - 0.72) / 0.28), step(0.72, col));
    col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
    gl_FragColor = vec4(max(col, 0.0), 1.0);
}
