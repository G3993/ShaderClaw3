/*{
  "DESCRIPTION": "Grid Cube \u2014 a flight through a lattice of light points with trails and rays meeting at the vanishing point",
  "CATEGORIES": [
    "Generator"
  ],
  "ISFVSN": "2",
  "INPUTS": [
    {
      "NAME": "spacing",
      "TYPE": "float",
      "DEFAULT": 0.11,
      "MIN": 0.05,
      "MAX": 0.2
    },
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 1,
      "MIN": -4,
      "MAX": 4
    },
    {
      "NAME": "trail",
      "TYPE": "float",
      "DEFAULT": 1,
      "MIN": 0,
      "MAX": 3
    },
    {
      "NAME": "dotSize",
      "TYPE": "float",
      "DEFAULT": 1,
      "MIN": 0.4,
      "MAX": 3
    },
    {
      "NAME": "bulge",
      "TYPE": "float",
      "DEFAULT": 0.5,
      "MIN": -1,
      "MAX": 2
    },
    {
      "NAME": "twist",
      "TYPE": "float",
      "DEFAULT": 0,
      "MIN": -2,
      "MAX": 2
    },
    {
      "NAME": "pulse",
      "TYPE": "float",
      "DEFAULT": 0.3,
      "MIN": 0,
      "MAX": 1
    },
    {
      "NAME": "centerX",
      "TYPE": "float",
      "DEFAULT": 0,
      "MIN": -1,
      "MAX": 1
    },
    {
      "NAME": "centerY",
      "TYPE": "float",
      "DEFAULT": 0,
      "MIN": -1,
      "MAX": 1
    },
    {
      "NAME": "rays",
      "TYPE": "float",
      "DEFAULT": 1,
      "MIN": 0,
      "MAX": 2
    },
    {
      "NAME": "bgColor",
      "TYPE": "color",
      "DEFAULT": [
        0.0,
        0.0,
        0.0,
        1.0
      ]
    },
    {
      "NAME": "dotColor",
      "TYPE": "color",
      "DEFAULT": [
        1.0,
        1.0,
        1.0,
        1.0
      ]
    }
  ],
  "CREDIT": "Gelso / ShaderClaw"
}*/
#ifdef GL_FRAGMENT_PRECISION_HIGH
precision highp float;
#endif


void main() {
    float unit = min(RENDERSIZE.x, RENDERSIZE.y);
    vec2 p = (isf_FragNormCoord - 0.5) * RENDERSIZE / unit - vec2(centerX, centerY) * 0.5;
    float px = 1.0 / unit;
    float t = TIME * speed * 0.22;
    float c = cos(TIME * twist * 0.15), s = sin(TIME * twist * 0.15);
    p = mat2(c, -s, s, c) * p;

    float light = 0.0, web = 0.0;
    const float L = 2.0;                                       // planes of the lattice in flight
    for (int k = 0; k < 2; k++) {
        float age = fract((float(k) + t) / L);                 // 0 = near, 1 = far
        float z = 0.82 * pow(1.5, age);                        // flying away toward the centre
        float fade = smoothstep(0.12, 0.88, 1.0 - abs(2.0 * age - 1.0));   // one plane leads at a time
        float cell = spacing / z;                              // projected grid spacing
        float R = length(p);
        // cube-face bulge
        float bend = 1.0 + bulge * 0.22 * R * R;
        vec2 q = p * bend;
        float tau = trail * 0.16;
        for (int j = 0; j < 7; j++) {
            float lam = float(j) / 6.0;
            vec2 h = (floor(q / (1.0 + lam * tau) / cell) + 0.5) * cell;
            vec2 ab = h * tau;                                 // tail points outward
            float u = clamp(dot(q - h, ab) / max(dot(ab, ab), 1e-7), 0.0, 1.0);
            float d = length(q - h - ab * u) / bend;
            float w = max(dotSize * 0.0046 / sqrt(z) * (1.0 - 0.55 * u), px * 0.7);
            float body = 1.0 - smoothstep(w - px, w + px, d);
            float tailFade = max(1.0 - smoothstep(0.04, 0.14, u), 0.62 * pow(1.0 - u, 1.5));   // bright head, soft tail
            float wave = 1.0 + pulse * 0.6 * sin(length(h) * 14.0 - TIME * speed * 4.0);
            light = max(light, body * tailFade * fade * wave * 1.15);
        }
        // rays: one thin line from the vanishing point to every point of this plane
        vec2 aq = abs(q);
        bool sideways = aq.x >= aq.y;
        vec2 m = sideways ? aq : aq.yx;                        // x = long axis of this ray
        float slope = m.y / max(m.x, 1e-5);
        // only reach points that are on screen
        vec2 ext = 0.5 * RENDERSIZE / unit;
        ext *= 1.0 + bulge * 0.22 * dot(ext, ext) * 0.7;
        ext = sideways ? ext : ext.yx;
        float first = max(floor(m.x / cell - 0.5), 0.0);
        for (int n = 0; n < 40; n++) {
            vec2 H = vec2((first + float(n) + 0.5) * cell, 0.0);
            if (H.x > ext.x) break;
            H.y = (floor(H.x * slope / cell) + 0.5) * cell;
            if (H.y > ext.y) continue;
            float u = clamp(dot(m, H) / dot(H, H), 0.0, 1.0);
            float d = length(m - H * u) / bend;
            float a = 1.0 - smoothstep(0.0, 1.25 * px, d);
            web += a * smoothstep(0.42, 0.58, fade) * rays * 0.38;
        }
    }
    web = min(web, 0.9) + rays * exp(-length(p) * 70.0);       // the bright core
    light = max(light, web);
    gl_FragColor = vec4(mix(bgColor.rgb, dotColor.rgb, clamp(light, 0.0, 1.0)), 1.0);
}
