/*{
  "DESCRIPTION": "Two Figures \u2014 two silhouettes in a flowing field of arrowed lines, with aura rings leaving each body in turn",
  "CATEGORIES": [
    "Generator"
  ],
  "ISFVSN": "2",
  "INPUTS": [
    {
      "NAME": "motion",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 2.0
    },
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.0,
      "MAX": 4.0
    },
    {
      "NAME": "aura",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 1.5
    },
    {
      "NAME": "weight",
      "LABEL": "Line weight",
      "TYPE": "float",
      "DEFAULT": 1.0,
      "MIN": 0.4,
      "MAX": 2.5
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
      "NAME": "inkColor",
      "TYPE": "color",
      "DEFAULT": [
        0.06,
        0.06,
        0.06,
        1.0
      ]
    },
    {
      "NAME": "glowColor",
      "TYPE": "color",
      "DEFAULT": [
        0.95,
        0.95,
        0.95,
        1.0
      ]
    }
  ],
  "CREDIT": "Gelso / ShaderClaw",
  "IMPORTED": {
    "figure": {
      "PATH": "two_figures.png"
    }
  }
}*/
#ifdef GL_FRAGMENT_PRECISION_HIGH
precision highp float;
#endif


#define IW 736.0
#define IH 414.0
vec4 tex(vec2 p) {   // p in pixels of the original scan, y down
    vec2 uv = vec2(p.x / IW, p.y / IH);
    if (uv.x < 0.0 || uv.x > 1.0 || uv.y < 0.0 || uv.y > 1.0) return vec4(0.0, 0.0, 1.0, 1.0);
    return IMG_NORM_PIXEL(figure, uv);
}

// one field line: d = distance to it, s = length along it, dir = flow direction
float flow(float d, float s, float dir, float t, float aa) {
    if (abs(d) > 6.0) return 0.0;
    float run = s * dir - t * 26.0;
    float w = 0.75 * weight;
    float dash = smoothstep(0.0, 0.8, 2.6 - abs(mod(run, 7.0) - 3.5));
    float line = (1.0 - smoothstep(w - aa, w + aa, abs(d))) * mix(0.3, 1.0, dash);
    float u = mod(run, 74.0) - 37.0;                       // arrow head
    float head = 0.0;
    if (abs(u) < 5.0) {
        float half_ = (5.0 - u) * 0.42 * weight;
        head = 1.0 - smoothstep(half_ - aa, half_ + aa, abs(d));
    }
    return max(line, head);
}

float fieldLines(vec2 q, float t, float side, float aa) {
    float f = 0.0;
    float r = length(q), an = atan(q.y, q.x);
    float breathe = 1.0 + 0.025 * sin(t * 2.0 + side);
    f = max(f, flow(r - 92.0 * breathe, an * 92.0, side, t, aa));
    f = max(f, flow(r - 152.0 / breathe, an * 152.0, -side, t, aa));
    for (int i = 0; i < 2; i++) {                          // arcs from both sides
        float sx = (i == 0) ? -1.0 : 1.0;
        vec2 c = q - vec2(sx * 250.0, 0.0);
        float rr = length(c), aa2 = atan(c.y, -sx * c.x);
        for (int k = 0; k < 4; k++) {
            float R = 92.0 + float(k) * 34.0 + 4.0 * sin(t * 1.7 - float(k) * 0.9);
            f = max(f, flow(rr - R, aa2 * R + float(k) * 23.0, -sx, t, aa));
        }
    }
    float nx = q.x / 172.0;
    for (int i = 0; i < 2; i++) {                          // fans along top and bottom
        float sy = (i == 0) ? -1.0 : 1.0;
        for (int k = 1; k < 7; k++) {
            float fk = float(k);
            float a = fk * fk * 3.4 + 5.0 * fk + 3.0 * sin(t * 1.4 + fk);
            float y = sy * (178.0 - fk * 3.0 - a * nx * nx);
            float slope = 2.0 * a * nx / 172.0;
            f = max(f, flow((q.y - y) / sqrt(1.0 + slope * slope), q.x + fk * 17.0, q.x > 0.0 ? -sy : sy, t, aa));
        }
    }
    float ax = abs(q.x);
    for (int k = 0; k < 2; k++) {                          // diagonals through the heart
        float m = (k == 0) ? 0.34 : 0.74;
        for (int j = 0; j < 2; j++) {
            float sy = (j == 0) ? -1.0 : 1.0;
            float y = sy * m * ax * (1.0 + 0.04 * sin(t * 1.3 + ax * 0.03));
            f = max(f, flow((q.y - y) / sqrt(1.0 + m * m), r, -1.0, t, aa));
        }
    }
    return f;
}

void main() {
    bool tall = RENDERSIZE.x < RENDERSIZE.y * 1.1;         // stack A over B on a phone
    vec2 view = tall ? vec2(376.0, 812.0) : vec2(752.0, 420.0);
    float sc = max(view.x / RENDERSIZE.x, view.y / RENDERSIZE.y);
    vec2 f = (isf_FragNormCoord - 0.5) * RENDERSIZE;
    vec2 v = vec2(f.x, -f.y) * sc;                         // origin at middle, y down
    float second = tall ? step(0.0, v.y) : step(0.0, v.x);
    float side = second * 2.0 - 1.0;                       // -1 = A, +1 = B
    vec2 q = v - (tall ? vec2(0.0, side * 200.0) : vec2(side * 179.0, 0.0));
    float t = TIME * speed;
    float aa = 0.8 * sc;
    vec2 home = vec2(second > 0.5 ? 545.0 : 188.0, 206.0);

    // the body: feet planted, hips and chest sway, A and B mirror each other
    float up = clamp((170.0 - q.y) / 340.0, 0.0, 1.0);
    vec2 b = q;
    b.x -= motion * side * 9.0 * up * sin(t * 1.5 - up * 2.6);
    b.y -= motion * 3.0 * up * sin(t * 3.0);
    b.x /= 1.0 + motion * 0.06 * sin(t * 2.2 + side) * exp(-pow((b.y + 70.0) / 45.0, 2.0));
    b.x -= sign(b.x) * motion * 4.0 * smoothstep(20.0, 45.0, abs(b.x)) * smoothstep(-90.0, 30.0, b.y) * sin(t * 1.5 + side);
    vec4 s = (abs(q.x) < 176.0) ? tex(home + b) : vec4(0.0, 0.0, 1.0, 1.0);
    float body = smoothstep(0.35, 0.65, s.r);
    float away = s.b * 80.0;                               // distance from skin

    // field bends and ripples around the body
    vec2 w = q;
    float near = exp(-away / 45.0);
    w += motion * 4.0 * (0.35 + near) * vec2(sin(q.y * 0.045 - t * 2.3), sin(q.x * 0.05 + t * 1.9));
    float box = step(abs(q.x), 174.0) * step(abs(q.y), 177.0);
    float field = fieldLines(w, t, side, aa) * box;

    // aura shells leaving the skin, A and B taking turns
    float turn = 0.6 + 0.4 * sin(t * 1.2 + second * 3.14159);
    float shell = pow(0.5 + 0.5 * sin(away * 0.33 - t * 5.0), 8.0) * exp(-away / 26.0) * turn * aura * box;

    vec3 col = bgColor.rgb;
    col = mix(col, glowColor.rgb, clamp(shell + 0.35 * exp(-away / 7.0) * aura * turn, 0.0, 1.0) * box);
    col = mix(col, inkColor.rgb, field * (1.0 - body));
    col = mix(col, inkColor.rgb, body);

    // numbers stay still, the A / B badge rides with the body
    float nums = tex(home + q).g * step(172.0, abs(q.y));
    col = mix(col, inkColor.rgb, nums);
    float badge = tex(home + b).g * step(abs(b.x), 20.0) * step(abs(b.y + 53.0), 20.0);
    col = mix(col, glowColor.rgb, badge);
    gl_FragColor = vec4(col, 1.0);
}
