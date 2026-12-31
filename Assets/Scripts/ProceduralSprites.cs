using UnityEngine;

namespace LatTheGhep3
{
    public static class ProceduralSprites
    {
        private static Sprite _whiteSprite;
        private static Sprite _ringSprite;
        private static Sprite _roundedRectSprite;
        private static Sprite _softGlowSprite;

        public static Sprite White
        {
            get
            {
                if (_whiteSprite == null)
                {
                    var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
                    var cols = new Color[16];
                    for (int i = 0; i < 16; i++) cols[i] = Color.white;
                    tex.SetPixels(cols);
                    tex.Apply();
                    _whiteSprite = Sprite.Create(tex, new Rect(0, 0, 4, 4), new Vector2(0.5f, 0.5f), 100f);
                }
                return _whiteSprite;
            }
        }

        public static Sprite Ring
        {
            get
            {
                if (_ringSprite == null)
                {
                    int size = 128;
                    var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                    tex.wrapMode = TextureWrapMode.Clamp;
                    float c = (size - 1) * 0.5f;
                    float outer = size * 0.48f;
                    float inner = size * 0.34f;
                    for (int y = 0; y < size; y++)
                    {
                        for (int x = 0; x < size; x++)
                        {
                            float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c));
                            float aOuter = Mathf.Clamp01((outer - d) * 0.8f + 0.5f);
                            float aInner = Mathf.Clamp01((d - inner) * 0.8f + 0.5f);
                            float a = aOuter * aInner;
                            tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                        }
                    }
                    tex.Apply();
                    _ringSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
                }
                return _ringSprite;
            }
        }

        public static Sprite RoundedRect
        {
            get
            {
                if (_roundedRectSprite == null)
                {
                    int size = 64;
                    float radius = 12f;
                    var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                    tex.wrapMode = TextureWrapMode.Clamp;
                    for (int y = 0; y < size; y++)
                    {
                        for (int x = 0; x < size; x++)
                        {
                            float dx = Mathf.Max(0f, Mathf.Max(radius - x, x - (size - 1 - radius)));
                            float dy = Mathf.Max(0f, Mathf.Max(radius - y, y - (size - 1 - radius)));
                            float d = Mathf.Sqrt(dx * dx + dy * dy);
                            float a = Mathf.Clamp01((radius - d) * 1.2f + 0.5f);
                            tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                        }
                    }
                    tex.Apply();
                    _roundedRectSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(14, 14, 14, 14));
                }
                return _roundedRectSprite;
            }
        }

        public static Sprite SoftGlow
        {
            get
            {
                if (_softGlowSprite == null)
                {
                    int size = 64;
                    var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                    tex.wrapMode = TextureWrapMode.Clamp;
                    float c = (size - 1) * 0.5f;
                    for (int y = 0; y < size; y++)
                    {
                        for (int x = 0; x < size; x++)
                        {
                            float d = Vector2.Distance(new Vector2(x, y), new Vector2(c, c)) / (size * 0.5f);
                            float a = Mathf.Clamp01(1f - d);
                            a = a * a;
                            tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                        }
                    }
                    tex.Apply();
                    _softGlowSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f);
                }
                return _softGlowSprite;
            }
        }
    }
}
