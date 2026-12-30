using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace RebornBoss
{
    internal sealed partial class GameView
    {
        private const uint White = 0xFFFFFFFF;
        private const uint Ink = 0xFFF5F7FA;
        private const uint Muted = 0xFFAAB3C5;
        private const uint Accent = 0xFFA99CFF;
        private const uint Border = 0xFF39425A;
        private const uint Danger = 0xFFFFADAD;
        private const uint Background = 0xFF0E111A;
        private const int Title = 40, Heading = 28, Body = 22, Caption = 18;
        private static readonly Rect FullUV = new(0, 0, 1, 1);
        private static readonly Vector2 TopLeft = new(0, 1);

        private readonly RectTransform viewport;
        private readonly GameMedia media;
        private readonly List<ArtLayer> layers = new();
        private readonly List<Text> labels = new();
        private ArtLayer layer;
        private int layerCount, labelCount, order;

        public GameView(RectTransform viewport, GameMedia media)
        {
            this.viewport = viewport;
            this.media = media;
        }

        public void Draw(Game game)
        {
            layerCount = labelCount = order = 0;
            layer = null;
            if (game.Settings)
            {
                DrawSettings(game);
            }
            else if (game.Paused)
            {
                DrawPause(game);
            }
            else
            {
                DrawPage(game);
            }
            if (game.Console.Open)
            {
                DrawConsole(game.Console);
            }
            HideUnused(layers, layerCount);
            HideUnused(labels, labelCount);
        }

        private void DrawPage(Game game)
        {
            switch (game.Current)
            {
                case Page.Title:
                case Page.Controls:
                    DrawTitle(game);
                    break;
                case Page.Lobby:
                    DrawLobby(game);
                    break;
                case Page.Play:
                    DrawBattle(game.Fight, game.Alternate);
                    break;
                case Page.Result:
                    DrawResult(game);
                    break;
            }
        }

        private static void HideUnused<T>(List<T> pool, int used) where T : Graphic
        {
            for (int i = used; i < pool.Count && pool[i].gameObject.activeSelf; i++)
            {
                pool[i].gameObject.SetActive(false);
            }
        }

        private T Next<T>(List<T> pool, int index) where T : Graphic
        {
            if (index == pool.Count)
            {
                var node = new GameObject(typeof(T).Name, typeof(RectTransform));
                node.layer = viewport.gameObject.layer;
                var rect = (RectTransform)node.transform;
                rect.SetParent(viewport, false);
                rect.anchorMin = rect.anchorMax = rect.pivot = TopLeft;
                rect.anchoredPosition = Vector2.zero;
                rect.sizeDelta = new Vector2(960, 600);
                var graphic = node.AddComponent<T>();
                graphic.raycastTarget = false;
                pool.Add(graphic);
            }
            var item = pool[index];
            if (!item.gameObject.activeSelf)
            {
                item.gameObject.SetActive(true);
            }
            if (item.transform.GetSiblingIndex() != order)
            {
                item.transform.SetSiblingIndex(order);
            }
            order++;
            return item;
        }

        private ArtLayer Batch(Art art)
        {
            Texture2D image = media[art];
            if (layer == null || layer.mainTexture != image)
            {
                layer = Next(layers, layerCount++);
                layer.Begin(image);
            }
            return layer;
        }

        private static Color32 Tint(uint argb) => new((byte)(argb >> 16), (byte)(argb >> 8), (byte)argb, (byte)(argb >> 24));

        private void Image(Art art, float x, float y, float w, float h, uint color = White)
        {
            Quad(art, x, y, w, h, FullUV, color);
        }

        private void Quad(Art art, float x, float y, float w, float h, Rect uv, uint color)
        {
            var tint = Tint(color);
            Batch(art).Add(new Vector2(x + w / 2, -y - h / 2), new Vector2(w / 2, 0),
                new Vector2(0, h / 2), uv, tint, tint);
        }

        private void Box(float x, float y, float w, float h, uint color)
        {
            if (w > 0 && h > 0)
            {
                Image(Art.White, x, y, w, h, color);
            }
        }

        private void Frame(Art art, float x, float y, float w, float h, int column, int row, int columns, int rows)
        {
            var uv = new Rect((float)column / columns, 1f - (row + 1f) / rows, 1f / columns, 1f / rows);
            Quad(art, x - w / 2, y - h / 2, w, h, uv, White);
        }

        private void Label(float x, float y, string text, uint color = Ink, int size = Body)
        {
            layer = null;
            Text label = Next(labels, labelCount++);
            label.font = size >= Heading ? media.heading : media.body;
            label.fontSize = size;
            label.horizontalOverflow = HorizontalWrapMode.Overflow;
            label.verticalOverflow = VerticalWrapMode.Overflow;
            label.supportRichText = false;
            label.alignment = TextAnchor.MiddleLeft;
            label.color = Tint(color);
            label.text = text;
            var rect = label.rectTransform;
            rect.sizeDelta = new Vector2(960 - x, size + 4);
            rect.anchoredPosition = new Vector2(x, -y);
        }
    }
}
