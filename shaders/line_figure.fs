/*{
  "DESCRIPTION": "Line Figure \u2014 a nested-contour line drawing of a figure that sways, breathes and ripples with pulses running through the lines",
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
      "NAME": "ripple",
      "TYPE": "float",
      "DEFAULT": 0.6,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "pulse",
      "TYPE": "float",
      "DEFAULT": 0.7,
      "MIN": 0.0,
      "MAX": 1.0
    },
    {
      "NAME": "thickness",
      "TYPE": "float",
      "DEFAULT": 0.3,
      "MIN": 0.0,
      "MAX": 3.0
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
        1.0,
        1.0,
        1.0,
        1.0
      ]
    }
  ],
  "CREDIT": "Gelso / ShaderClaw",
  "IMPORTED": {
    "figure": {
      "PATH": "line_figure.png"
    }
  }
}*/
#ifdef GL_FRAGMENT_PRECISION_HIGH
precision highp float;
#endif


#define IW 1000.0
#define IH 1589.0
float bump(float y, float a, float b, float s) { return smoothstep(a - s, a, y) * (1.0 - smoothstep(b, b + s, y)); }

// move a screen point back into drawing space (drawing pixels, y down)
vec2 warp(vec2 p, float t) {
    float x = p.x - 503.0, y = p.y;
    float up = clamp((1490.0 - y) / 1390.0, 0.0, 1.0);      // feet stay planted
    float a = motion;

    // whole-body sway, an S curve that travels up
    x -= a * 34.0 * up * sin(t * 1.6 - up * 3.2);
    // dip on each side of the sway
    y -= a * 16.0 * up * (0.5 - 0.5 * cos(t * 3.2));
    // head tilt
    float head = 1.0 - smoothstep(300.0, 470.0, y);
    float tilt = a * 0.09 * head * sin(t * 1.6 - 2.2);
    vec2 q = vec2(x, y - 420.0);
    q = vec2(cos(tilt) * q.x + sin(tilt) * q.y, -sin(tilt) * q.x + cos(tilt) * q.y);
    x = q.x; y = q.y + 420.0;

    // chest breathing
    x /= 1.0 + a * 0.075 * bump(y, 480.0, 760.0, 160.0) * sin(t * 2.4);
    // ribs slide one after another
    x += ripple * 9.0 * bump(y, 480.0, 780.0, 30.0) * sin(y * 0.0806 - t * 7.0);
    // knees bend in and out, legs in opposite phase
    float legs = bump(y, 900.0, 1360.0, 130.0);
    x += a * 24.0 * legs * sin(t * 3.2 + (x > 0.0 ? 0.0 : 3.14159) + y * 0.006);
    // arms and outer shell flare
    float side = smoothstep(130.0, 250.0, abs(x)) * bump(y, 500.0, 1000.0, 140.0);
    x -= sign(x) * a * 18.0 * side * sin(t * 3.2 - y * 0.008);
    // fine tremor running along every line
    x += ripple * 2.6 * sin(y * 0.055 - t * 9.0);
    y += ripple * 2.0 * sin(x * 0.07 + t * 8.0);
    return vec2(x + 503.0, y);
}

void main() {
    float sc = max(1540.0 / RENDERSIZE.y, 680.0 / RENDERSIZE.x);
    vec2 f = (isf_FragNormCoord - 0.5) * RENDERSIZE;
    vec2 p = vec2(f.x, -f.y) * sc + vec2(503.0, 795.0);
    float t = TIME * speed;
    vec2 w = warp(p, t);
    vec2 uv = vec2(w.x / IW, w.y / IH);
    float inb = step(0.0, uv.x) * step(uv.x, 1.0) * step(0.0, uv.y) * step(uv.y, 1.0);
    vec4 s = IMG_NORM_PIXEL(figure, uv) * inb;

    // waves moving from the core outwards through the nested lines
    float wave = pow(0.5 + 0.5 * sin(s.g * 34.0 + t * 4.0), 6.0) * pulse;

    // line weight swells with the wave
    float r = 0.6 * sc + thickness + 2.2 * wave;
    float ink = s.r;
    for (int i = 0; i < 8; i++) {
        float an = float(i) * 0.7853982;
        vec2 o = vec2(cos(an), sin(an)) * r;
        ink = max(ink, IMG_NORM_PIXEL(figure, uv + vec2(o.x / IW, o.y / IH)).r * inb * 0.85);
    }
    ink = smoothstep(0.18, 0.7, ink);
    vec3 line = mix(inkColor.rgb, glowColor.rgb, clamp(wave * 1.4, 0.0, 1.0));
    gl_FragColor = vec4(mix(bgColor.rgb, line, ink), 1.0);
}
