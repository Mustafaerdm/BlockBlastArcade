using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.IO;
using System.Media;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        // --- GLOBAL ÜYE DEĞİŞKENLERİ ---
        private GameState currentState = GameState.Menu;
        private Random rng = new Random(); 
        private const int CellSize = 46;
        private int[,] grid = new int[8, 8];
        private List<BlockShape> inventory = new List<BlockShape>();
        private List<AnimatingCell> activeAnimations = new List<AnimatingCell>();
        private List<FloatingText> floatingTexts = new List<FloatingText>();
        private Rectangle[] inventorySlots = new Rectangle[3];
        private int score = 0;
        private int bestScore = 0; 
        private int shakeTimer = 0;
        private float displayedScore = 0;
        private float scorePulse = 1.0f;
        private BlockShape draggingBlock = null;
        private Point dragOffset;
        private Point lastMousePos;
        private bool isButtonPressed = false;
        private System.Windows.Forms.Timer animationTimer;

        // Tasarım Renkleri
        private readonly Color MidnightBlue = Color.FromArgb(10, 25, 47); 
        private readonly Color ArcadeYellow = Color.Yellow; 
        private readonly Color StartBlue = Color.FromArgb(0, 162, 255); 
        private readonly Color RestartRed = Color.FromArgb(255, 61, 61); 
        private readonly Color GridDeepBlue = Color.FromArgb(27, 38, 59);

        // Kombo / Ses Sistemi
        private DateTime lastClearTime = DateTime.MinValue;
        private int streakCount = 0;
        private SoundPlayer sndPlace, sndClear1, sndClear2, sndClear3;

        // --- YARDIMCI SINIFLAR ---
        public class BlockShape { public int[][] Points; public int ColorIndex; public int SlotIndex; }
        public class AnimatingCell { public int x, y, FlashAlpha = 255; }
        public class FloatingText { public string Text; public float X; public float Y; public int Alpha = 255; }
        public enum GameState { Menu, Playing, GameOver }

        public Form1()
        {
            this.Text = "Block Blast - Premium Arcade";
            this.ClientSize = new Size(550, 850);
            this.DoubleBuffered = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = MidnightBlue;

            this.Resize += (s, e) => Invalidate();
            this.MouseMove += (s, e) => { lastMousePos = e.Location; Invalidate(); };

            LoadGameSounds();
            animationTimer = new System.Windows.Forms.Timer { Interval = 16 };
            animationTimer.Tick += AnimationTimer_Tick;
            animationTimer.Start();
        }

        private void LoadGameSounds() {
            string root = Application.StartupPath; string fPath = "";
            for (int i = 0; i < 5; i++) {
                string test = Path.Combine(root, "Sounds"); if (Directory.Exists(test)) { fPath = test; break; }
                var parent = Directory.GetParent(root); if (parent == null) break; root = parent.FullName;
            }
            if (!string.IsNullOrEmpty(fPath)) {
                try {
                sndPlace = InitSnd(fPath, "place.wav"); sndClear1 = InitSnd(fPath, "clear1.wav");
                sndClear2 = InitSnd(fPath, "clear2.wav"); sndClear3 = InitSnd(fPath, "clear3.wav");
                } catch {}
            }
        }
        private SoundPlayer InitSnd(string dir, string file) { string f = Path.Combine(dir, file); if (File.Exists(f)) { var p = new SoundPlayer(f); p.Load(); return p; } return null; }
        private void PlaySnd(SoundPlayer p) { try { if (p != null) p.Play(); } catch { } }

        private void StartGame() { 
            score = 0; 
            displayedScore = 0; 
            grid = new int[8, 8]; 
            activeAnimations.Clear(); 
            floatingTexts.Clear(); 
            streakCount = 0; 
            GenerateInventory(); 
            currentState = GameState.Playing; 
            Invalidate(); 
        }
        
        private void GenerateInventory() {
            inventory.Clear();
            for (int i = 0; i < 3; i++) {
                int[][][] blocks = { 
                    new int[][] { new int[] {0,0} }, 
                    new int[][] { new int[] {0,0}, new int[] {1,0}, new int[] {0,1}, new int[] {1,1} }, 
                    new int[][] { new int[] {0,0}, new int[] {1,0}, new int[] {2,0} }, 
                    new int[][] { new int[] {0,0}, new int[] {0,1}, new int[] {0,2} }, 
                    new int[][] { new int[] {0,0}, new int[] {0,1}, new int[] {1,1} }, 
                    new int[][] { new int[] {0,0}, new int[] {1,0}, new int[] {2,0}, new int[] {0,1}, new int[] {0,2} } 
                };
                inventory.Add(new BlockShape { Points = blocks[rng.Next(blocks.Length)], ColorIndex = rng.Next(4), SlotIndex = i });
            }
            if (!CanAnyFit()) currentState = GameState.GameOver;
        }

        private void CheckLines(int gX, int gY) {
            List<int> rL = new List<int>(), cL = new List<int>();
            for (int i = 0; i < 8; i++) { bool r = true, c = true; for (int j = 0; j < 8; j++) { if (grid[j, i] == 0) r = false; if (grid[i, j] == 0) c = false; } if (r) rL.Add(i); if (c) cL.Add(i); }
            int t = rL.Count + cL.Count;
            if (t > 0) {
                shakeTimer = 2; score += (t * 100) * t; scorePulse = 1.35f;
                if (score > bestScore) bestScore = score;
                floatingTexts.Add(new FloatingText { Text = $"+{(t * 100) * t}", X = this.Width / 2 - 20, Y = this.Height / 2 });
                if (t >= 2) { PlaySnd(sndClear3); streakCount = 0; }
                else {
                    double d = (DateTime.Now - lastClearTime).TotalSeconds;
                    if (d <= 4.0) { streakCount++; if (streakCount % 2 == 0) PlaySnd(sndClear2); else PlaySnd(sndClear1); }
                    else { streakCount = 1; PlaySnd(sndClear1); }
                }
                lastClearTime = DateTime.Now;
                foreach (int r in rL) for (int x = 0; x < 8; x++) { if (grid[x, r] != 0) activeAnimations.Add(new AnimatingCell { x = x, y = r }); grid[x, r] = 0; }
                foreach (int c in cL) for (int y = 0; y < 8; y++) { if (grid[c, y] != 0) activeAnimations.Add(new AnimatingCell { x = c, y = y }); grid[c, y] = 0; }
            }
        }

        private void AnimationTimer_Tick(object sender, EventArgs e) {
            bool rd = false;
            if (displayedScore < score) { displayedScore += Math.Max(1f, (score - displayedScore) * 0.15f); rd = true; }
            if (displayedScore > score) displayedScore = score;
            if (scorePulse > 1.0f) { scorePulse -= 0.035f; if (scorePulse < 1.0f) scorePulse = 1.0f; rd = true; }
            for (int i = activeAnimations.Count - 1; i >= 0; i--) { activeAnimations[i].FlashAlpha -= 90; if (activeAnimations[i].FlashAlpha <= 0) activeAnimations.RemoveAt(i); rd = true; }
            for (int i = floatingTexts.Count - 1; i >= 0; i--) { floatingTexts[i].Alpha -= 20; if (floatingTexts[i].Alpha <= 0) floatingTexts.RemoveAt(i); rd = true; }
            if (shakeTimer > 0) { shakeTimer--; rd = true; }
            if (rd) Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e) {
            Graphics g = e.Graphics; g.SmoothingMode = SmoothingMode.AntiAlias;
            using (LinearGradientBrush lgb = new LinearGradientBrush(this.ClientRectangle, MidnightBlue, Color.FromArgb(13, 27, 42), 90f)) g.FillRectangle(lgb, this.ClientRectangle);

            if (currentState == GameState.Playing) {
                using (Font f = new Font("Impact", 38 * scorePulse)) {
                    string s = ((int)displayedScore).ToString(); SizeF sz = g.MeasureString(s, f);
                    g.DrawString(s, f, Brushes.White, (this.Width - sz.Width) / 2, 45);
                    using (Font fBest = new Font("Impact", 16)) {
                        string bStr = $"BEST: {bestScore}";
                        g.DrawString(bStr, fBest, Brushes.Yellow, (this.Width - g.MeasureString(bStr, fBest).Width) / 2, 50 + sz.Height);
                    }
                }
            }

            if (currentState == GameState.Menu) DrawMenu(g);
            else if (currentState == GameState.Playing) DrawGame(g);
            else if (currentState == GameState.GameOver) DrawGameOver(g);
        }

        private void DrawMenu(Graphics g) {
            using (Font f1 = new Font("Impact", 64)) {
                string title = "BLOCK BLAST"; SizeF szTitle = g.MeasureString(title, f1);
                g.DrawString(title, f1, Brushes.White, (this.Width - szTitle.Width) / 2, this.Height / 3);
                using (Font f2 = new Font("Impact", 22)) {
                    string sub = "ARCADE EDITION";
                    g.DrawString(sub, f2, new SolidBrush(ArcadeYellow), (this.Width - g.MeasureString(sub, f2).Width) / 2, this.Height / 3 + szTitle.Height);
                }
            }
            DrawOrantiliButton(g, GetCenterRect(240, 75, this.Height / 2 + 100), "START GAME", StartBlue);
        }

        private void DrawGameOver(Graphics g) {
            g.FillRectangle(new SolidBrush(Color.FromArgb(200, 10, 25, 47)), this.ClientRectangle);
            StringFormat sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center };
            
            // Dinamik Mesafe Hesaplama
            int titleY = (this.Height / 2) - 120;
            int scoreY = (this.Height / 2) - 40;
            int dist = scoreY - titleY; // Otomatik gap (80)

            // GAME OVER - Beyaz
            Rectangle rectTitle = new Rectangle(0, titleY, this.Width, 100);
            using (Font fTitle = new Font("Arial", 40, FontStyle.Bold))
                g.DrawString("GAME OVER", fTitle, Brushes.White, rectTitle, sf);

            // SCORE - Sarı & Akıcı Sayaç
            Rectangle rectScore = new Rectangle(0, scoreY, this.Width, 60);
            using (Font fScore = new Font("Arial", 24, FontStyle.Bold))
                g.DrawString($"SCORE: {(int)displayedScore}", fScore, Brushes.Yellow, rectScore, sf);

            // BEST SCORE - Sarı & Otomatik Gap
            Rectangle rectBest = new Rectangle(0, scoreY + dist, this.Width, 40);
            using (Font fBest = new Font("Arial", 16, FontStyle.Bold))
                g.DrawString($"BEST: {bestScore}", fBest, Brushes.Yellow, rectBest, sf);

            DrawOrantiliButton(g, GetCenterRect(240, 75, this.Height / 2 + 150), "RESTART", RestartRed);
        }

        private void DrawOrantiliButton(Graphics g, Rectangle r, string t, Color baseColor) {
            bool hv = r.Contains(lastMousePos);
            Color drawColor = hv ? Color.FromArgb(Math.Min(baseColor.R + 30, 255), Math.Min(baseColor.G + 30, 255), Math.Min(baseColor.B + 30, 255)) : baseColor;
            if (isButtonPressed && hv) drawColor = Color.FromArgb(Math.Max(baseColor.R - 30, 0), Math.Max(baseColor.G - 30, 0), Math.Max(baseColor.B - 30, 0));
            using (var path = GetRoundedRect(r, 20)) g.FillPath(new SolidBrush(drawColor), path);
            using (Font f = new Font("Segoe UI Black", 14, FontStyle.Bold)) {
                SizeF sz = g.MeasureString(t, f);
                g.DrawString(t, f, Brushes.White, r.X + (r.Width - sz.Width) / 2, r.Y + (r.Height - sz.Height) / 2);
            }
        }

        private void DrawGame(Graphics g) {
            int tg = 8 * CellSize, gX = (this.ClientSize.Width - tg) / 2, gY = (this.ClientSize.Height - tg) / 2 - 20;
            if (shakeTimer > 0) { gX += rng.Next(-2, 3); gY += rng.Next(-2, 3); }
            int slotY = gY + tg + 80, sX = (this.ClientSize.Width - (3 * 130 + 40)) / 2;
            for (int i = 0; i < 3; i++) inventorySlots[i] = new Rectangle(sX + (i * 150), slotY, 130, 130);
            for (int y = 0; y < 8; y++) for (int x = 0; x < 8; x++) {
                Rectangle r = new Rectangle(gX + x * CellSize, gY + y * CellSize, CellSize, CellSize);
                using (var path = GetRoundedRect(r, 8)) { g.FillPath(new SolidBrush(GridDeepBlue), path); g.DrawPath(new Pen(Color.FromArgb(40, Color.White), 1), path); }
                if (grid[x, y] != 0) DrawPremiumBlock(g, gX + x * CellSize, gY + y * CellSize, grid[x, y] - 1, CellSize);
            }
            if (draggingBlock != null) {
                int gx = (int)Math.Round((float)(lastMousePos.X - dragOffset.X - gX) / CellSize), gy = (int)Math.Round((float)(lastMousePos.Y - dragOffset.Y - gY) / CellSize);
                if (CanPlace(draggingBlock, gx, gy)) foreach (var p in draggingBlock.Points) {
                    Rectangle r = new Rectangle(gX + (gx + p[0]) * CellSize + 4, gY + (gy + p[1]) * CellSize + 4, CellSize - 8, CellSize - 8);
                    using (var path = GetRoundedRect(r, 8)) g.FillPath(new SolidBrush(Color.FromArgb(80, Color.Cyan)), path);
                }
            }
            foreach (var anim in activeAnimations) { Rectangle r = new Rectangle(gX + anim.x * CellSize + 4, gY + anim.y * CellSize + 4, CellSize - 8, CellSize - 8); using (var path = GetRoundedRect(r, 8)) g.FillPath(new SolidBrush(Color.FromArgb(anim.FlashAlpha, Color.White)), path); }
            foreach (var slot in inventorySlots) using (var p = GetRoundedRect(slot, 15)) g.DrawPath(new Pen(Color.FromArgb(20, Color.White), 1), p);
            foreach (var b in inventory) if (b != draggingBlock) { Rectangle sl = inventorySlots[b.SlotIndex]; DrawBlockGroupCentered(g, b, new Point(sl.X + sl.Width / 2, sl.Y + sl.Height / 2), 28); }
            if (draggingBlock != null) DrawBlockGroup(g, draggingBlock, new Point(lastMousePos.X - dragOffset.X, lastMousePos.Y - dragOffset.Y), CellSize);
            foreach (var ft in floatingTexts) { using (Font f = new Font("Impact", 22)) using (SolidBrush b = new SolidBrush(Color.FromArgb(ft.Alpha, Color.White))) g.DrawString(ft.Text, f, b, ft.X, ft.Y); }
        }

        private Rectangle GetCenterRect(int w, int h, int y) => new Rectangle((this.Width - w) / 2, y, w, h);
        private void DrawPremiumBlock(Graphics g, int x, int y, int ci, int s, float sc = 1.0f, int al = 255) { Color[] bC = { Color.FromArgb(255, 210, 0), Color.FromArgb(0, 160, 255), Color.FromArgb(255, 60, 60), Color.FromArgb(60, 220, 60) }; int cs = (int)((s - 8) * sc); Rectangle r = new Rectangle(x + (s - cs) / 2, y + (s - cs) / 2, cs, cs); using (var path = GetRoundedRect(r, 8)) { g.FillPath(new SolidBrush(Color.FromArgb(al, bC[ci])), path); Rectangle h = new Rectangle(r.X + 3, r.Y + 3, r.Width / 2, r.Height / 4); if (h.Width > 2) using (var hp = GetRoundedRect(h, 4)) g.FillPath(new SolidBrush(Color.FromArgb((int)(al * 0.4), Color.White)), hp); } }
        private GraphicsPath GetRoundedRect(Rectangle r, int rad) { GraphicsPath p = new GraphicsPath(); int d = rad * 2; if (d > r.Width) d = r.Width; p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right - d, r.Y, d, d, 270, 90); p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); p.AddArc(r.X, r.Bottom - d, d, d, 90, 90); p.CloseFigure(); return p; }
        private void DrawBlockGroupCentered(Graphics g, BlockShape b, Point center, int size) { int minX = 9, minY = 9, maxX = -1, maxY = -1; foreach (var p in b.Points) { if (p[0] < minX) minX = p[0]; if (p[0] > maxX) maxX = p[0]; if (p[1] < minY) minY = p[1]; if (p[1] > maxY) maxY = p[1]; } int w = (maxX - minX + 1) * size, h = (maxY - minY + 1) * size; Point st = new Point(center.X - w / 2, center.Y - h / 2); foreach (var p in b.Points) DrawPremiumBlock(g, st.X + (p[0] - minX) * size, st.Y + (p[1] - minY) * size, b.ColorIndex, size); }
        private void DrawBlockGroup(Graphics g, BlockShape b, Point loc, int size) { foreach (var p in b.Points) DrawPremiumBlock(g, loc.X + p[0] * size, loc.Y + p[1] * size, b.ColorIndex, size, 1.1f, 180); }
        private bool CanPlace(BlockShape s, int gx, int gy) { foreach (var p in s.Points) { int tx = gx + p[0], ty = gy + p[1]; if (tx < 0 || tx >= 8 || ty < 0 || ty >= 8 || grid[tx, ty] != 0) return false; } return true; }
        private bool CanAnyFit() { foreach (var b in inventory) for (int x = 0; x < 8; x++) for (int y = 0; y < 8; y++) if (CanPlace(b, x, y)) return true; return false; }
        protected override void OnMouseDown(MouseEventArgs e) { lastMousePos = e.Location; if (currentState == GameState.Playing) { foreach (var b in inventory) if (inventorySlots[b.SlotIndex].Contains(e.Location)) { draggingBlock = b; dragOffset = new Point(CellSize / 2, CellSize / 2); Invalidate(); break; } } else if (GetCenterRect(240, 75, (currentState == GameState.Menu ? this.Height / 2 + 100 : this.Height / 2 + 150)).Contains(e.Location)) { isButtonPressed = true; Invalidate(); } }
        protected override void OnMouseUp(MouseEventArgs e) { if (isButtonPressed) { isButtonPressed = false; if (GetCenterRect(240, 75, (currentState == GameState.Menu ? this.Height / 2 + 100 : this.Height / 2 + 150)).Contains(e.Location)) StartGame(); else Invalidate(); } if (draggingBlock != null) { int tg = 8 * CellSize, gX = (this.ClientSize.Width - tg) / 2, gY = (this.ClientSize.Height - tg) / 2 - 20; int gx = (int)Math.Round((float)(lastMousePos.X - dragOffset.X - gX) / CellSize), gy = (int)Math.Round((float)(lastMousePos.Y - dragOffset.Y - gY) / CellSize); if (CanPlace(draggingBlock, gx, gy)) { foreach (var p in draggingBlock.Points) grid[gx + p[0], gy + p[1]] = draggingBlock.ColorIndex + 1; inventory.Remove(draggingBlock); PlaySnd(sndPlace); CheckLines(gX, gY); if (inventory.Count == 0) GenerateInventory(); else if (!CanAnyFit()) currentState = GameState.GameOver; } draggingBlock = null; Invalidate(); } }
    }
}
