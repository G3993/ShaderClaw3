/*{
  "DESCRIPTION": "Alphabet Grid - a stitched-looking quilt of coloured squares, each holding a block letter (or a set of colour bars) that keeps flipping to new letters and colours",
  "CREDIT": "Gelso / ShaderClaw",
  "ISFVSN": "2",
  "CATEGORIES": ["Generator"],
  "INPUTS": [
    { "NAME": "cells",  "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 48.0 },
    { "NAME": "speed",  "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 6.0 },
    { "NAME": "energy", "TYPE": "float", "DEFAULT": 1.0,  "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "bars",   "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "stitch", "TYPE": "float", "DEFAULT": 0.6,  "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "seed",   "TYPE": "float", "DEFAULT": 2.0,  "MIN": 0.0, "MAX": 50.0 }
  ]
}*/

float hash(float n) { return fract(sin(n * 127.1) * 43758.5453); }

float vn(vec2 p) {
    vec2 i = floor(p), f = fract(p);
    f = f * f * (3.0 - 2.0 * f);
    float a = hash(i.x + i.y * 57.0);
    float b = hash(i.x + 1.0 + i.y * 57.0);
    float c = hash(i.x + (i.y + 1.0) * 57.0);
    float d = hash(i.x + 1.0 + (i.y + 1.0) * 57.0);
    return mix(mix(a, b, f.x), mix(c, d, f.x), f.y);
}

vec3 pal(float i) {
    i = mod(i, 12.0);
    return i < 1.0 ? vec3(0.86, 0.16, 0.16) : i < 2.0 ? vec3(0.95, 0.52, 0.12)
         : i < 3.0 ? vec3(0.97, 0.83, 0.20) : i < 4.0 ? vec3(0.20, 0.55, 0.30)
         : i < 5.0 ? vec3(0.15, 0.62, 0.60) : i < 6.0 ? vec3(0.45, 0.72, 0.90)
         : i < 7.0 ? vec3(0.15, 0.28, 0.70) : i < 8.0 ? vec3(0.50, 0.28, 0.62)
         : i < 9.0 ? vec3(0.95, 0.62, 0.72) : i < 10.0 ? vec3(0.95, 0.92, 0.82)
         : i < 11.0 ? vec3(0.08, 0.08, 0.10) : vec3(0.62, 0.80, 0.25);
}

// 3x5 block letters A-Z, 15 bits each, top row first
float glyph(float i) {
    return i < 1.0 ? 11245.0 : i < 2.0 ? 27566.0 : i < 3.0 ? 14627.0 : i < 4.0 ? 27502.0
         : i < 5.0 ? 31143.0 : i < 6.0 ? 31140.0 : i < 7.0 ? 14699.0 : i < 8.0 ? 23533.0
         : i < 9.0 ? 29847.0 : i < 10.0 ? 4714.0 : i < 11.0 ? 23469.0 : i < 12.0 ? 18727.0
         : i < 13.0 ? 24557.0 : i < 14.0 ? 27501.0 : i < 15.0 ? 11114.0 : i < 16.0 ? 27556.0
         : i < 17.0 ? 11131.0 : i < 18.0 ? 27565.0 : i < 19.0 ? 14478.0 : i < 20.0 ? 29842.0
         : i < 21.0 ? 23407.0 : i < 22.0 ? 23402.0 : i < 23.0 ? 23549.0 : i < 24.0 ? 23213.0
         : i < 25.0 ? 23186.0 : 29351.0;
}

void main() {
    vec2 R = RENDERSIZE;
    vec2 uv = isf_FragNormCoord;
    float asp = R.x / R.y;
    float t = TIME * speed;

    vec2 g = vec2(uv.x * asp, uv.y) * cells;
    vec2 id = floor(g);
    vec2 f = fract(g);
    float cid = id.x * 13.7 + id.y * 71.3 + seed * 5.1;

    // each cell re-rolls on its own clock
    float k = floor(t * (0.1 + 0.6 * energy * hash(cid + 3.0)) + hash(cid + 4.0) * 10.0);
    float bi = floor(hash(cid + k * 1.3) * 12.0);
    float fi = bi + 1.0 + floor(hash(cid + k * 2.7 + 1.0) * 10.0);
    vec3 bg = pal(bi);
    vec3 fg = pal(fi);
    vec3 c = bg;

    if (hash(cid + k * 0.7 + 2.0) < bars) {
        // a cell of vertical colour bars
        c = pal(bi + floor(f.x * 4.0) * (1.0 + floor(hash(cid + 6.0) * 4.0)));
    } else {
        // a block letter on a 3x5 grid inside the cell
        vec2 q = vec2((f.x - 0.2) / 0.6 * 3.0, (f.y - 0.12) / 0.76 * 5.0);
        if (q.x >= 0.0 && q.x < 3.0 && q.y >= 0.0 && q.y < 5.0) {
            float letter = floor(hash(cid + k * 3.9 + 5.0) * 26.0);
            float idx = floor(q.y) * 3.0 + (2.0 - floor(q.x));
            float bit = mod(floor(glyph(letter) / exp2(idx) + 0.001), 2.0);
            c = mix(bg, fg, bit);
        }
    }

    // thread texture: fine horizontal stitches plus soft pile variation
    vec2 fc = gl_FragCoord.xy;
    c *= 1.0 - stitch * 0.10 * (0.5 + 0.5 * sin(fc.y * 2.2 + sin(fc.x * 0.9) * 1.5));
    c *= 1.0 - stitch * 0.16 * (vn(fc * 0.9) - 0.5);
    c += stitch * 0.05 * (hash(fc.x + fc.y * 311.0) - 0.5);

    gl_FragColor = vec4(clamp(c, 0.0, 1.0), 1.0);
}
