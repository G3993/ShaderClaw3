/*{
  "DESCRIPTION": "Patterny \u2014 red and blue flower-pattern hybrids that morph, pulse in size and trace their paths, with a full matrix view. Shapes after Pierre Baudin's 162 Shape Hybrid Matrix",
  "CATEGORIES": [
    "Generator"
  ],
  "ISFVSN": "2",
  "INPUTS": [
    {
      "NAME": "matrixView",
      "TYPE": "bool",
      "DEFAULT": false
    },
    {
      "NAME": "autoPlay",
      "TYPE": "bool",
      "DEFAULT": true
    },
    {
      "NAME": "redShape",
      "TYPE": "float",
      "DEFAULT": 4,
      "MIN": 0,
      "MAX": 17
    },
    {
      "NAME": "blueShape",
      "TYPE": "float",
      "DEFAULT": 9,
      "MIN": 0,
      "MAX": 17
    },
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 1,
      "MIN": 0,
      "MAX": 4
    },
    {
      "NAME": "spin",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": -2,
      "MAX": 2
    },
    {
      "NAME": "wobble",
      "TYPE": "float",
      "DEFAULT": 0.4,
      "MIN": 0,
      "MAX": 2
    },
    {
      "NAME": "lineWidth",
      "TYPE": "float",
      "DEFAULT": 1,
      "MIN": 0.4,
      "MAX": 3
    },
    {
      "NAME": "trail",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0,
      "MAX": 1
    },
    {
      "NAME": "scaling",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": 0,
      "MAX": 0.85
    },
    {
      "NAME": "bgColor",
      "TYPE": "color",
      "DEFAULT": [
        0.62,
        0.62,
        0.62,
        1.0
      ]
    },
    {
      "NAME": "redColor",
      "TYPE": "color",
      "DEFAULT": [
        0.72,
        0.04,
        0.05,
        1.0
      ]
    },
    {
      "NAME": "blueColor",
      "TYPE": "color",
      "DEFAULT": [
        0.05,
        0.08,
        0.68,
        1.0
      ]
    },
    {
      "NAME": "inkColor",
      "TYPE": "color",
      "DEFAULT": [
        0.06,
        0.06,
        0.06,
        1.0
      ]
    }
  ],
  "CREDIT": "Gelso / ShaderClaw"
}*/
#ifdef GL_FRAGMENT_PRECISION_HIGH
precision highp float;
#endif


void shapeParams(float i, out vec4 A, out vec3 F) {
    if (i < 0.5) { A = vec4(0.675, -0.325, 0.000, 0.0000); F = vec3(1.0, -1.0, 1.0); return; }
    if (i < 1.5) { A = vec4(0.675, 0.325, 0.000, 0.0000); F = vec3(1.0, -1.0, 1.0); return; }
    if (i < 2.5) { A = vec4(0.320, 0.000, 0.000, 0.0000); F = vec3(1.0, -1.0, 1.0); return; }
    if (i < 3.5) { A = vec4(1.000, 0.000, 0.000, 0.0000); F = vec3(1.0, -1.0, 1.0); return; }
    if (i < 4.5) { A = vec4(0.480, 0.520, 0.000, 0.5236); F = vec3(1.0, -2.0, 1.0); return; }
    if (i < 5.5) { A = vec4(0.480, 0.520, 0.000, 1.5708); F = vec3(1.0, -2.0, 1.0); return; }
    if (i < 6.5) { A = vec4(0.660, 0.400, 0.000, -1.5708); F = vec3(1.0, 2.0, 1.0); return; }
    if (i < 7.5) { A = vec4(0.660, 0.400, 0.000, 1.5708); F = vec3(1.0, 2.0, 1.0); return; }
    if (i < 8.5) { A = vec4(0.480, 0.520, 0.000, 0.7854); F = vec3(1.0, -3.0, 1.0); return; }
    if (i < 9.5) { A = vec4(0.480, 0.520, 0.000, 0.0000); F = vec3(1.0, -3.0, 1.0); return; }
    if (i < 10.5) { A = vec4(0.660, 0.360, 0.000, 0.0000); F = vec3(1.0, 3.0, 1.0); return; }
    if (i < 11.5) { A = vec4(0.660, 0.360, 0.000, 1.5708); F = vec3(1.0, 3.0, 1.0); return; }
    if (i < 12.5) { A = vec4(0.480, 0.520, 0.000, 1.5708); F = vec3(2.0, -3.0, 1.0); return; }
    if (i < 13.5) { A = vec4(0.480, 0.520, 0.000, -1.5708); F = vec3(2.0, -3.0, 1.0); return; }
    if (i < 14.5) { A = vec4(0.520, 0.200, 0.320, 1.5708); F = vec3(1.0, -2.0, 4.0); return; }
    if (i < 15.5) { A = vec4(0.520, 0.200, 0.320, -1.5708); F = vec3(1.0, -2.0, 4.0); return; }
    if (i < 16.5) { A = vec4(0.620, 0.140, 0.260, 0.0000); F = vec3(1.0, -3.0, 5.0); return; }
    if (i < 17.5) { A = vec4(0.620, 0.140, 0.260, 0.7854); F = vec3(1.0, -3.0, 5.0); return; }
    A = vec4(1.0, 0.0, 0.0, 0.0); F = vec3(1.0, -1.0, 1.0);
}

vec2 curve(vec4 A, vec3 F, float u) {
    vec3 ph = F * u;
    vec2 z = A.x * vec2(cos(ph.x), sin(ph.x)) + A.y * vec2(cos(ph.y), sin(ph.y)) + A.z * vec2(cos(ph.z), sin(ph.z));
    float c = cos(A.w), s = sin(A.w);
    return vec2(c * z.x - s * z.y, s * z.x + c * z.y);
}

// a shape morphing from index i toward index i+1 (or a fixed one when m = 0)
vec2 morph(vec4 A, vec3 F, vec4 B, vec3 G, float m, float u, float wob, float t) {
    vec2 p = curve(A, F, u);
    if (m > 0.0) p = mix(p, curve(B, G, u), m);
    return p * (1.0 + wob * 0.05 * sin(u * 9.0 - t * 6.0));
}

#define SEG 110
// returns x = distance to the line, y = how far behind the moving head (0..1)
vec2 trace(vec2 p, float i, float j, float m, float wob, float t, float head, out vec2 tip) {
    vec4 A, B; vec3 F, G;
    shapeParams(i, A, F); shapeParams(j, B, G);
    float d = 1e3, glow = 0.0;
    vec2 prev = morph(A, F, B, G, m, 0.0, wob, t);
    for (int k = 1; k <= SEG; k++) {
        float u = float(k) / float(SEG) * 6.2831853;
        vec2 cur = morph(A, F, B, G, m, u, wob, t);
        vec2 pa = p - prev, ba = cur - prev;
        float h = clamp(dot(pa, ba) / max(dot(ba, ba), 1e-6), 0.0, 1.0);
        float dk = length(pa - ba * h);
        d = min(d, dk);
        float behind = fract((head - u) / 6.2831853);
        glow = max(glow, (1.0 - behind * 3.0) * (1.0 - smoothstep(0.02, 0.09, dk)));
        prev = cur;
    }
    tip = morph(A, F, B, G, m, head, wob, t);
    return vec2(d, glow);
}

vec3 draw(vec3 col, vec2 p, vec3 ink, float i, float j, float m, float wob, float t, float head, float w, float px, bool big) {
    vec2 tip;
    vec2 r = trace(p, i, j, m, wob, t, head, tip);
    float line = 1.0 - smoothstep(w - px, w + px, r.x);
    col = mix(col, ink, line * (big ? 0.85 : 1.0));
    if (big) {
        col = mix(col, ink, clamp(r.y, 0.0, 1.0) * trail);                 // comet tail
        float dot_ = length(p - tip);
        col = mix(col, vec3(1.0), (1.0 - smoothstep(0.035, 0.06, dot_)) * trail);
        col = mix(col, ink, (1.0 - smoothstep(0.022, 0.032, dot_)) * trail);
        // arm from the hand to the poi head
        float h = clamp(dot(p, tip) / max(dot(tip, tip), 1e-6), 0.0, 1.0);
        col = mix(col, ink, (1.0 - smoothstep(px, 2.5 * px, length(p - tip * h))) * 0.35 * trail);
    }
    return col;
}

// size breathing between (1 - scaling) and 1
float grow(float phase) { return 1.0 - scaling * (0.5 - 0.5 * sin(phase)); }

void main() {
    vec2 f = (isf_FragNormCoord - 0.5) * RENDERSIZE;
    float unit = min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed;
    vec3 col = bgColor.rgb;
    float i, j, m = 0.0, mj = 0.0, ni, nj;

    if (matrixView) {                                                // all pairs
        float side = unit * 0.98;
        vec2 g = (f / side + 0.5) * 18.0;
        if (g.x >= 0.0 && g.x < 18.0 && g.y >= 0.0 && g.y < 18.0) {
            j = floor(g.x); i = 17.0 - floor(g.y);                          // row, column
            vec2 p = (fract(g) - 0.5) * 2.45;
            float px = 2.45 * 18.0 / side;
            float head = mod(t * 1.6 + (i + j) * 0.35, 6.2831853);
            float breathe = 1.0 + 0.07 * sin(t * 2.0 - (i + j) * 0.45);
            p /= breathe;
            float a = t * 0.25 * spin * (mod(i + j, 2.0) < 0.5 ? 1.0 : -1.0);
            p = mat2(cos(a), -sin(a), sin(a), cos(a)) * p;
            float w = max(0.035 * lineWidth, px * 0.55);
            if (abs(i - j) < 0.5) {
                float k = grow(t * 2.6 - (i + j) * 0.55);
                col = draw(col, p / k, inkColor.rgb, i, i, 0.0, wobble, t, head, w / k, px / k, false);
            } else {
                float kr = grow(t * 2.6 - (i + j) * 0.55), kb = grow(t * 2.6 - (i + j) * 0.55 + 3.14159);
                col = draw(col, p / kr, redColor.rgb, max(i, j), max(i, j), 0.0, wobble, t, head, w / kr, px / kr, false);
                col = draw(col, p / kb, blueColor.rgb, min(i, j), min(i, j), 0.0, wobble, t, head, w / kb, px / kb, false);
            }
            vec2 e = 0.5 - abs(fract(g) - 0.5);
            col = mix(col, inkColor.rgb, (1.0 - smoothstep(0.0, 18.0 / side, min(e.x, e.y))) * 0.3);
        }
    } else {                                                               // one big hybrid
        vec2 p = f / (unit * 0.42);
        float px = 1.0 / (unit * 0.42);
        float ri = floor(redShape + 0.5), bi = floor(blueShape + 0.5), rn = ri, bn = bi, mr = 0.0, mb = 0.0;
        if (autoPlay) {
            float c1 = t / 3.0, c2 = t / 4.7 + 5.0;
            ri = mod(floor(c1), 18.0); rn = mod(ri + 1.0, 18.0); mr = smoothstep(0.65, 1.0, fract(c1));
            bi = mod(floor(c2), 18.0); bn = mod(bi + 1.0, 18.0); mb = smoothstep(0.65, 1.0, fract(c2));
        }
        float a = t * 0.2 * spin;
        float head = mod(t * 1.8, 6.2831853);
        vec2 pr = mat2(cos(a), -sin(a), sin(a), cos(a)) * p;
        vec2 pb = mat2(cos(a), sin(a), -sin(a), cos(a)) * p;
        float w = 0.011 * lineWidth;
        float kr = grow(t * 2.0), kb = grow(t * 2.0 + 3.14159);          // red and blue trade sizes
        col = draw(col, pr / kr, redColor.rgb, ri, rn, mr, wobble, t, head, w / kr, px / kr, true);
        col = draw(col, pb / kb, blueColor.rgb, bi, bn, mb, wobble, t + 1.7, 6.2831853 - head, w / kb, px / kb, true);
    }
    gl_FragColor = vec4(col, 1.0);
}
