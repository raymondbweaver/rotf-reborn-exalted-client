using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Threading.Tasks;
using RotfReborn.Protocol;
using RotfReborn.WorldView;
using UnityEngine;
using UnityEngine.Rendering;

namespace RotfReborn.World3D
{
    /// <summary>
    /// Development, with "-replay -first": "-hands folder plan" films our own hands 30 pictures a second whatever the speed of this PC, because it sets their time itself. The plan is a list with
    /// ";" between: name,weapon,ability item,armour,shot period in ms,what to do: rest, fire (shots for 1.3 s, then rest), use (the ability), both, hit (as fire, and shots land), hurt (as use, and a blow is taken), walk (and stop), look (a turn to the side and back), swap (to the item in the ability's place). Logs for every motion how far a wrist had to be
    /// helped, how far the forearm turned, and how near the arms came to each other.
    /// </summary>
    [GameSystem(61)] // after ReplayGhost
    public sealed class HandsLab : GameSystem
    {
        private struct Scene { public string Name, Do; public int Weapon, Tool, Coat; public float Period; } private readonly List<Scene> plan = new List<Scene>(); private string folder; private int at = -1, frame, wait; private double clock = 100000; private float worstRight, worstLeft, twistLow, twistHigh, nearest, jump; private Vector3 lastR; private Quaternion turnR; private Eye eye; internal static string Save; private const float Step = 1000f / 30;

        public override void Start()
        {
            var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, "-hands"); if (i < 0 || i + 2 >= a.Length || Array.IndexOf(a, "-replay") < 0) return; folder = a[i + 1]; Directory.CreateDirectory(folder); int Hex(string s) => s == "" ? 0 : s == "0" ? -1 : Convert.ToInt32(s, 16);
            foreach (string s in a[i + 2].Split(';')) { var p = s.Split(','); plan.Add(new Scene { Name = p[0], Weapon = Hex(p[1]), Tool = Hex(p[2]), Coat = Hex(p[3]), Period = float.Parse(p[4], CultureInfo.InvariantCulture), Do = p[5] }); } var go = new GameObject("Hands lab"); UnityEngine.Object.DontDestroyOnLoad(go); eye = go.AddComponent<Eye>();
        }

        public override void Tick(int now, int dt)
        {
            var me = Ctx.World?.Player; if (plan.Count == 0 || me == null || Ctx.Screen != Screen.Game) return; if (at < 0) { at = 0; Begin(); } if (at >= plan.Count) { if (eye.Open == 0) Application.Quit(); return; }
            var s = plan[at]; void Wear(int slot, int item) { if (item != 0) me.Set(new StatValue { Type = (byte)(StatType.Inventory0 + slot), Int = item }); } bool swaps = s.Do == "swap"; double t0 = clock - startAt; Wear(0, swaps && wait == 0 && t0 > 250 ? s.Tool : s.Weapon); Wear(1, swaps ? -1 : s.Tool); WorldObjects.LabWalk = s.Do == "walk" && wait == 0 && t0 > 150 && t0 < 1150 ? 5.5f : 0; WorldObjects.LabLook = s.Do == "look" && wait == 0 ? new Vector2(1.1f * Mathf.SmoothStep(0, 1, (float)(t0 - 150) / 250) - 1.1f * Mathf.SmoothStep(0, 1, (float)(t0 - 700) / 250), 0.35f * Mathf.SmoothStep(0, 1, (float)(t0 - 400) / 250)) : Vector2.zero; Wear(2, s.Coat); Save = null; if (wait > 0) { int dressed = HandInk.Waiting ? 0 : 1; if (wait > 1 || dressed == 1) wait--; clock += Step; WorldObjects.LabTime = clock; if (frame == 0 && wait == 0) { startAt = clock; } me.AttackStart = me.AbilityStart = -1000000; return; }
            double t = clock - startAt; bool fires = s.Do == "fire" || s.Do == "both" || s.Do == "hit", uses = s.Do == "use" || s.Do == "both" || s.Do == "hurt"; if (s.Do == "hit" && (frame == 7 || frame == 19 || frame == 31)) { var c = Ctx.Get<IWorldView>().CameraAngle; HandMoves.Struck(Scene3D.At(me.X + Mathf.Sin(c) * 2.2, me.Y - Mathf.Cos(c) * 2.2, 0.75)); } if (s.Do == "hurt" && frame == 13) WorldObjects.LabHurt = true; me.AttackPeriod = (int)s.Period; me.AttackStart = fires && t >= 100 ? (int)(startAt + 100 + Math.Floor((Math.Min(t, 100 + 1300 - 1) - 100) / s.Period) * s.Period) : -1000000; me.AbilityStart = uses && t >= 200 ? (int)(startAt + 200) : -1000000; WorldObjects.LabTime = clock;
            var m = HandMoves.Latest; if (m != null && frame > 0) { worstRight = Mathf.Max(worstRight, m.Right.Arm.Forced); if (m.Right.Arm.Forced > 12) sore += " r" + frame + ":" + m.Right.Arm.Forced.ToString("F0"); if (m.Left.Shown && m.Left.Arm.Forced > 12) sore += " l" + frame + ":" + m.Left.Arm.Forced.ToString("F0"); float bow = Mathf.DeltaAngle(90, m.Right.Arm.Twist * Mathf.Rad2Deg); if (Mathf.Abs(bow) > 100) sore += " t" + frame + ":" + bow.ToString("F0"); if (m.Left.Shown) { worstLeft = Mathf.Max(worstLeft, m.Left.Arm.Forced); nearest = Mathf.Min(nearest, Apart(m.Right.Arm, m.Left.Arm)); } float w = Mathf.DeltaAngle(90, m.Right.Arm.Twist * Mathf.Rad2Deg); twistLow = Mathf.Min(twistLow, w); twistHigh = Mathf.Max(twistHigh, w); jump = Mathf.Max(jump, Quaternion.Angle(turnR, m.Right.Arm.Fore.R)); turnR = m.Right.Arm.Fore.R; }
            Save = Path.Combine(folder, s.Name + "_" + frame.ToString("000") + ".jpg"); frame++; clock += Step; if (t < (fires ? 2000 : uses ? 1400 : s.Do == "walk" ? 1700 : swaps ? 950 : s.Do == "look" ? 1200 : 700)) return;
            Debug.Log($"hands {s.Name}: wrist helped right {worstRight:F0} left {worstLeft:F0} degrees, forearm turned {twistLow:F0} to {twistHigh:F0}, most in a frame {jump:F0}, arms {nearest * 100:F1} apart;{sore}"); sore = ""; at++; Begin();
        }
        private double startAt; private string sore = ""; private void Begin() { frame = 0; wait = at == 0 ? 420 : 90; worstRight = worstLeft = jump = 0; twistLow = 999; twistHigh = -999; nearest = 9; }
        private static float Apart(HandRig.Arm r, HandRig.Arm l) { float best = 9; for (int i = 0; i <= 8; i++) for (int j = 0; j <= 8; j++) { var a = Vector3.Lerp(r.Elbow, r.Wrist, i / 8f); var b = Vector3.Lerp(l.Elbow, l.Wrist, j / 8f); b.x = -b.x; best = Mathf.Min(best, (a - b).magnitude); } return best; }

        private sealed class Eye : MonoBehaviour
        {
            public int Open; private IEnumerator Start()
            {
                var end = new WaitForEndOfFrame(); while (true)
                {
                    yield return end; if (Save == null) continue; string file = Save; Save = null; int w = UnityEngine.Screen.width, h = UnityEngine.Screen.height; var full = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32); var up = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32); ScreenCapture.CaptureScreenshotIntoRenderTexture(full); Graphics.Blit(full, up, new Vector2(1, -1), new Vector2(0, 1)); RenderTexture.ReleaseTemporary(full); Open++;
                    AsyncGPUReadback.Request(up, 0, TextureFormat.RGBA32, q => { if (q.hasError) { Open--; return; } var px = q.GetData<byte>().ToArray(); Task.Run(() => { try { File.WriteAllBytes(file, ImageConversion.EncodeArrayToJPG(px, UnityEngine.Experimental.Rendering.GraphicsFormat.R8G8B8A8_UNorm, (uint)w, (uint)h, 0, 92)); } catch (Exception e) { Debug.LogException(e); } finally { System.Threading.Interlocked.Decrement(ref Open); } }); }); RenderTexture.ReleaseTemporary(up);
                }
            }
        }
    }
}
