/*{
  "DESCRIPTION": "Receipt tape as a pattern: diagonal thermal-paper tapes arch over one another in travelling humps, sprocket dots along their edges, while a dot-matrix head keeps printing rows of glyph-like marks, halftone gradients and dashed rules that feed along the paper. Nothing is readable. Bass lifts the humps, highs fatten the dots; a touch heats the thermal paper black under the finger and pulls the tape up.",
  "CREDIT": "shader-line: parallax-lifted strip occlusion with cast shadows, one shared print-head dot grid sampled at dot centres (glyph bits, halftone tone, rules), analytic anti-aliasing with footprint fade. After Lu's swipe card 059B Receipt.",
  "CATEGORIES": ["Generator", "Shades of New York", "Pattern", "Print"],
  "AUTO_REACTIVE": false,
  "INPUTS": [
    { "NAME": "feed",        "LABEL": "Paper Feed",       "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.3,  "GROUP": "Scene" },
    { "NAME": "waveSpeed",   "LABEL": "Hump Travel",      "TYPE": "float", "MIN": 0.0, "MAX": 1.5, "DEFAULT": 0.25, "GROUP": "Scene" },
    { "NAME": "tapeAngle",   "LABEL": "Tape Angle",       "TYPE": "float", "MIN": -1.6, "MAX": 1.6, "DEFAULT": 0.42, "GROUP": "Scene" },
    { "NAME": "tapes",       "LABEL": "Tapes",            "TYPE": "float", "MIN": 1.5, "MAX": 9.0, "DEFAULT": 3.4,  "GROUP": "Scene" },
    { "NAME": "tapeWidth",   "LABEL": "Tape Width",       "TYPE": "float", "MIN": 0.3, "MAX": 1.6, "DEFAULT": 1.15, "GROUP": "Tape" },
    { "NAME": "humpHeight",  "LABEL": "Hump Height",      "TYPE": "float", "MIN": 0.0, "MAX": 1.2, "DEFAULT": 0.62,  "GROUP": "Tape" },
    { "NAME": "humpLength",  "LABEL": "Hump Length",      "TYPE": "float", "MIN": 0.4, "MAX": 3.0, "DEFAULT": 1.0,  "GROUP": "Tape" },
    { "NAME": "sprockets",   "LABEL": "Sprocket Dots",    "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 1.0,  "GROUP": "Tape" },
    { "NAME": "paperColor",  "LABEL": "Paper Colour",     "TYPE": "color", "DEFAULT": [0.90, 0.87, 0.80, 1.0],      "GROUP": "Tape" },
    { "NAME": "dotRes",      "LABEL": "Print Head Dots",  "TYPE": "float", "MIN": 12.0, "MAX": 60.0, "DEFAULT": 30.0, "GROUP": "Print" },
    { "NAME": "glyphMix",    "LABEL": "Glyphs vs Halftone", "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.55, "GROUP": "Print" },
    { "NAME": "inkGain",     "LABEL": "Ink Weight",       "TYPE": "float", "MIN": 0.2, "MAX": 1.5, "DEFAULT": 1.0,  "GROUP": "Print" },
    { "NAME": "thermalFade", "LABEL": "Thermal Fade",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.3,  "GROUP": "Print" },
    { "NAME": "inkColor",    "LABEL": "Ink Colour",       "TYPE": "color", "DEFAULT": [0.05, 0.05, 0.065, 1.0],     "GROUP": "Print" },
    { "NAME": "fadedColor",  "LABEL": "Faded Print Colour", "TYPE": "color", "DEFAULT": [0.30, 0.31, 0.40, 1.0],    "GROUP": "Print" },
    { "NAME": "touchReact",  "LABEL": "Touch Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Interact" },
    { "NAME": "tint",        "LABEL": "Key Light Colour", "TYPE": "color", "DEFAULT": [1.0, 0.95, 0.86, 1.0],       "GROUP": "Light" },
    { "NAME": "backColor",   "LABEL": "Table Colour",     "TYPE": "color", "DEFAULT": [0.012, 0.012, 0.015, 1.0],   "GROUP": "Light" },
    { "NAME": "shadowDepth", "LABEL": "Shadow Depth",     "TYPE": "float", "MIN": 0.0, "MAX": 1.0, "DEFAULT": 0.85, "GROUP": "Light" },
    { "NAME": "exposure",    "LABEL": "Exposure",         "TYPE": "float", "MIN": 0.3, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Light" },
    { "NAME": "audioReact",  "LABEL": "Audio Reactivity", "TYPE": "float", "MIN": 0.0, "MAX": 2.0, "DEFAULT": 1.0,  "GROUP": "Audio" }
  ],
  "PASSES": [ { } ]
}*/
// ACC_ uniforms come from the newer Easel engine; here they are the equivalent TIME * param
#define ACC_feed (TIME * feed)
#define ACC_waveSpeed (TIME * waveSpeed)


// Stateless, single pass, 2D. Tapes are strips in a rotated frame; a hump lifts a strip toward the viewer (parallax in the
// across direction), front strips hide and shade the ones behind.

#define ZERO min(FRAMEINDEX, 0)
const float PI = 3.14159265359;
const vec3 LUMA = vec3(0.3, 0.55, 0.15);

float h11(float n) { return fract(sin(n * 127.1 + 3.7) * 43758.5453); }
float h21(vec2 p) { vec3 p3 = fract(vec3(p.xyx) * 0.1031); p3 += dot(p3, p3.yzx + 33.33); return fract((p3.x + p3.y) * p3.z); }
float vn(vec2 p) {
    vec2 i = floor(p), f = fract(p); f = f * f * (3.0 - 2.0 * f);
    return mix(mix(h21(i), h21(i + vec2(1.0, 0.0)), f.x), mix(h21(i + vec2(0.0, 1.0)), h21(i + vec2(1.0, 1.0)), f.x), f.y);
}
mat2 rot(float a) { float c = cos(a), s = sin(a); return mat2(c, -s, s, c); }
float ign(vec2 px) { return fract(52.9829189 * fract(dot(px, vec2(0.06711056, 0.00583715)))); }

// hump height 0..1 of tape j at x along the tape (tch: touch point in tape frame, strength)
float hump(float j, float x, float pitch, vec3 tch) {
    float len = humpLength * pitch * 3.1;
    float ph = j * 2.6 + h11(j) * 1.2;
    float t = ACC_waveSpeed * (0.8 + 0.4 * h11(j + 5.0));
    float a = x * 2.0 * PI / len + ph - t;
    float z = 0.5 + 0.5 * sin(a + 0.35 * sin(a * 0.5 + j));
    z = z * z * (3.0 - 2.0 * z);                             // flatter troughs and crests, steeper flanks
    vec2 d = vec2(x, j * pitch) - tch.xy;
    z += tch.z * 0.6 * exp(-dot(d, d) / (1.2 * pitch * pitch));
    return z;
}

// what the print head burns into dot cell c of tape j: 0..1
float burn(vec2 c, float j, float nAcross) {
    float line = floor(c.x / 10.0), ry = c.x - line * 10.0;   // lines advance along the tape, 7 dots tall + leading
    float gx = floor(c.y / 6.0), rx = c.y - gx * 6.0;         // glyphs run across the tape, 5 dots wide + gap
    float block = floor(line / 5.0);
    vec2 hb = vec2(h21(vec2(block, j * 3.1)), h21(vec2(block * 1.7 + 9.0, j)));
    float nG = floor(nAcross / 6.0);
    float tone = 0.0;
    if (hb.x < glyphMix) {
        // glyph-like marks: random bits plus one stem and one bar per glyph, in words of uneven length
        vec2 gid = vec2(gx + j * 13.0, line);
        float hg = h21(gid), hg2 = h21(gid + 71.0);
        float bit = step(0.56, h21(gid * 7.3 + vec2(rx, ry) * 1.37));
        bit = max(bit, step(abs(rx - floor(hg * 5.0)), 0.5) * step(0.25, hg2));
        bit = max(bit, step(abs(ry - floor(hg2 * 7.0)), 0.5) * step(0.35, hg));
        float inGlyph = step(rx, 4.5) * step(ry, 6.5);
        float word = step(0.24, vn(vec2(gx * 0.55 + line * 3.7, line * 0.9 + j * 5.0)));
        float lineLen = step(gx, floor(nG * (0.62 + 0.45 * h21(vec2(line, j + 3.0)))) - 0.5) * step(0.5, gx);
        tone = bit * inGlyph * word * lineLen * step(0.06, h21(vec2(line * 1.3, j + 17.0)));
    } else if (hb.y < 0.78) {
        // halftone block: a soft gradient the dot grid turns into swelling dots
        float bx = (c.x - block * 50.0) / 50.0, by = c.y / nAcross;
        float g = 0.5 + 0.5 * sin((bx * (1.0 + hb.y) + by * (hb.x - 0.5) * 3.0) * PI * 2.0 + hb.y * 20.0);
        tone = (0.03 + 1.75 * g * sqrt(g)) * smoothstep(0.0, 0.06, bx) * smoothstep(1.0, 0.94, bx);
    } else {
        // dashed rules
        tone = step(abs(ry - 3.0), 0.5) * step(0.5, mod(line, 2.0)) * step(mod(c.y, 4.0), 2.5) * step(1.5, c.y) * step(c.y, nAcross - 2.5);
    }
    return tone;
}

// colour of tape j at this pixel; a = coverage. q: tape frame coords, yc: tape centre line across
vec3 tapeColor(vec2 q, float j, float yc, float z, float dz, float tw, float px, float heat, out float a) {
    float vv = (q.y - yc) / tw;                               // -0.5..0.5 across the tape
    a = clamp(0.5 + (0.5 - abs(vv)) * tw / px, 0.0, 1.0);
    if (a <= 0.0) return vec3(0.0);
    float u = q.x + ACC_feed * 0.07 * (0.7 + 0.6 * h11(j + 2.0)) + h11(j) * 7.0;
    float fib = vn(vec2(u, vv * tw) * 300.0);
    vec3 col = paperColor.rgb * (0.95 + 0.06 * fib);

    // print-head dot grid over the body of the tape
    float body = 0.74, nA = dotRes;
    float pd = body * tw / nA;
    vec2 g = vec2(u / pd, (vv / body + 0.5) * nA);
    vec2 cell = floor(g);
    float inBody = step(0.0, cell.y) * step(cell.y, nA - 1.0);
    float tone = burn(cell, j, nA) * inBody;
    float blotch = vn(cell * vec2(0.021, 0.06) + j * 9.0);
    float faded = thermalFade * smoothstep(0.35, 0.8, blotch);
    tone *= inkGain * (1.0 + 0.14 * audioReact * audioHigh) * (1.0 - 0.6 * faded);
    tone = clamp(max(tone, heat * (0.7 + 1.2 * h21(cell))), 0.0, 1.9);   // thermal paper blackens under a warm finger
    float rad = 0.50 * sqrt(tone);
    float fw = px / pd;
    float m = clamp(0.5 + 0.5 * (rad - length(g - cell - 0.5)) / max(fw, 1e-4), 0.0, 1.0);
    m = mix(m, min(PI * rad * rad, 1.0), smoothstep(0.25, 0.6, fw));
    // print stays darker than the paper whatever hues are chosen: an ink brighter than that is pulled down, keeping its hue
    float lp = dot(paperColor.rgb, LUMA);
    vec3 inkD = inkColor.rgb * min(1.0, 0.35 * lp / max(dot(inkColor.rgb, LUMA), 1e-3));
    vec3 inkF = fadedColor.rgb * min(1.0, 0.60 * lp / max(dot(fadedColor.rgb, LUMA), 1e-3));
    vec3 ink = mix(inkD, inkF, faded * 0.8);
    col = mix(col, ink, m);

    // sprocket dots in both margins
    float sp = tw * 0.105;
    vec2 sg = vec2(fract(u / sp) - 0.5, (abs(vv) - 0.435) * tw / sp);
    float hole = clamp(0.5 + (0.20 - length(sg)) * sp / px * 0.5, 0.0, 1.0);
    col = mix(col, vec3(0.03, 0.03, 0.035) * (backColor.rgb / vec3(0.012, 0.012, 0.015)), hole * sprockets);   // the table seen through the holes

    // light: key rakes along the tape, flanks facing it glow, far flanks and troughs fall off
    float nl = 0.16 + 1.14 * smoothstep(-0.75, 1.0, 0.25 - 0.8 * dz);
    float ao = mix(0.50, 1.0, smoothstep(0.0, 0.8, z));
    col *= nl * ao * (0.92 + 0.16 * vv);
    col += vec3(0.10) * (paperColor.rgb / vec3(0.90, 0.87, 0.80)) * smoothstep(0.5 - 2.5 * px / tw, 0.5, vv) * nl;      // lit cut edge
    return col;
}

void main() {
    vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE) / RENDERSIZE.y;
    float px = 1.0 / RENDERSIZE.y;
    float asp = RENDERSIZE.x / RENDERSIZE.y;
    mat2 R = rot(tapeAngle);
    vec2 q = R * p;
    float pitch = 1.0 / tapes;
    float tw = pitch * tapeWidth;
    float lift = humpHeight * pitch * 0.95 * (1.0 + 0.05 * audioReact * audioBass);

    float press = touchReact * max(mouseDown, pinchHold);
    vec2 mq = R * ((mousePos - 0.5) * vec2(asp, 1.0));
    vec3 tch = vec3(mq, press);
    vec2 dm = q - mq;
    float heat = press * exp(-dot(dm, dm) / 0.035);

    float j0 = floor(q.y / pitch);
    vec3 acc = vec3(0.0);
    float tr = 1.0, shade = 1.0;
    for (int i = ZERO; i < 6; i++) {
        float j = j0 - 3.0 + float(i);                        // lower tapes are in front
        float z = hump(j, q.x, pitch, tch);
        float yc = j * pitch + lift * z;
        float top = yc + 0.5 * tw;
        if (q.y < top + px && q.y > yc - 0.5 * tw - px) {
            float e = 0.004;
            float dz = (hump(j, q.x + e, pitch, tch) - z) / e * lift;
            float a;
            vec3 c = tapeColor(q, j, yc, z, dz, tw, px, heat, a);
            acc += tr * a * c * shade;
            tr *= 1.0 - a;
            if (tr < 0.01) break;
        }
        // shadow this tape throws on whatever is behind it: longer where it stands higher
        float gapd = q.y - top;
        float len = 0.06 * pitch + 0.42 * lift * z;
        shade *= 1.0 - shadowDepth * (1.0 - smoothstep(0.0, len, gapd)) * step(0.0, gapd + px);
    }
    vec3 col = acc + tr * backColor.rgb * shade;

    col *= tint.rgb * 1.1;
    col += heat * 0.03 * tint.rgb;
    col *= exposure;
    col *= 1.0 - 0.30 * dot(p, p);
    col = mix(col, 0.72 + 0.28 * tanh((col - 0.72) / 0.28), step(0.72, col));
    col += (ign(gl_FragCoord.xy) - 0.5) / 255.0;
    gl_FragColor = vec4(max(col, 0.0), 1.0);
}
