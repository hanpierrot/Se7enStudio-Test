using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Animations;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Tạo 5 clip (Idle, Run, Jump, Interact, Death) và Animator Controller cho Char9.
/// Chạy lại bằng menu Tools > Char9 > Build Animations.
/// </summary>
public static class Char9AnimationBuilder
{
    const string ModelPath = "Assets/GraphicAssets/Char9.fbx";
    const string OutDir = "Assets/Animations/Char9";
    const string PreviewDir = "Logs/AnimPreview";
    const float Fps = 30f;

    /// <summary>Tư thế tại một thời điểm, tính theo trục của nhân vật (độ).</summary>
    class Pose
    {
        public readonly Dictionary<string, Quaternion> Bones = new Dictionary<string, Quaternion>();
        public Vector3 BodyOffset;
        public float BodyPitch; // dương = ngả ra trước
    }

    class Rig
    {
        public Vector3 Up, Forward, Right;
        public float Height;
        public Transform Armature;
        public readonly Dictionary<string, Transform> Bones = new Dictionary<string, Transform>();

        // Đưa chi ra trước
        public Quaternion Swing(float deg) => Quaternion.AngleAxis(-deg, Right);
        // Dang chi ra ngoài thân
        public Quaternion Raise(string bone, float deg)
        {
            float side = Mathf.Sign(Vector3.Dot(Bones[bone].position - Armature.position, Right));
            return Quaternion.AngleAxis(side * deg, Forward);
        }
    }

    static readonly string[] Animated =
    {
        "spine", "spine.001", "spine.003", "spine.006",
        "upper_arm.L", "upper_arm.R", "forearm.L", "forearm.R",
        "thigh.L", "thigh.R", "shin.L", "shin.R", "foot.L", "foot.R"
    };

    [MenuItem("Tools/Char9/Build Animations")]
    public static void Build()
    {
        var model = AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath);
        if (model == null) { Debug.LogError("Không tìm thấy " + ModelPath); return; }

        Directory.CreateDirectory(OutDir);
        Directory.CreateDirectory(PreviewDir);
        AssetDatabase.Refresh();

        var temp = Object.Instantiate(model);
        temp.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        try
        {
            var rig = ReadRig(temp);
            var clips = new[]
            {
                Bake(rig, temp.transform, "Idle", 2f, true, Idle),
                Bake(rig, temp.transform, "Run", 0.6f, true, Run),
                Bake(rig, temp.transform, "Jump", 0.5f, false, Jump),
                Bake(rig, temp.transform, "Interact", 0.8f, false, Interact),
                Bake(rig, temp.transform, "Death", 1.2f, false, Death),
            };
            BuildController(clips);
            AssetDatabase.SaveAssets();
            RenderPreview(model, clips, rig);
            File.WriteAllText(PreviewDir + "/report.txt",
                $"height={rig.Height}\nup={rig.Up} forward={rig.Forward} right={rig.Right}\n");
            Debug.Log("Char9: đã tạo 5 clip trong " + OutDir);
        }
        finally
        {
            Object.DestroyImmediate(temp);
        }
    }

    static Rig ReadRig(GameObject root)
    {
        var rig = new Rig();
        foreach (var t in root.GetComponentsInChildren<Transform>())
        {
            rig.Bones[t.name] = t;
            if (t.name.StartsWith("metarig")) rig.Armature = t;
        }

        rig.Up = Vector3.up;
        var toFront = rig.Bones["toe.L"].position - rig.Bones["heel.02.L"].position
                    + rig.Bones["toe.R"].position - rig.Bones["heel.02.R"].position;
        rig.Forward = Vector3.ProjectOnPlane(toFront, rig.Up).normalized;
        rig.Right = Vector3.Cross(rig.Up, rig.Forward);
        rig.Height = root.GetComponentInChildren<SkinnedMeshRenderer>().bounds.size.y;
        return rig;
    }

    // ---------- Các chuyển động (p = tiến độ 0..1) ----------

    static void Idle(Rig r, float p, Pose pose)
    {
        float breathe = Mathf.Sin(p * Mathf.PI * 2f);
        pose.Bones["spine.003"] = r.Swing(-1.5f * breathe);
        pose.Bones["spine.006"] = r.Swing(1.5f * breathe);
        foreach (var s in new[] { "L", "R" })
            pose.Bones["upper_arm." + s] = r.Raise("upper_arm." + s, -12f + 3f * breathe);
    }

    static void Run(Rig r, float p, Pose pose)
    {
        float a = p * Mathf.PI * 2f;
        pose.BodyPitch = 8f;
        pose.BodyOffset = r.Up * (Mathf.Abs(Mathf.Sin(a)) * 0.035f * r.Height);
        for (int i = 0; i < 2; i++)
        {
            string s = i == 0 ? "L" : "R";
            float phase = a + i * Mathf.PI;
            float leg = Mathf.Sin(phase);
            pose.Bones["thigh." + s] = r.Swing(48f * leg);
            // Gập gối khi chân đang đưa ra trước
            pose.Bones["shin." + s] = r.Swing(-15f - 55f * Mathf.Max(0f, Mathf.Cos(phase)));
            pose.Bones["upper_arm." + s] = r.Swing(-50f * leg) * r.Raise("upper_arm." + s, -10f);
            pose.Bones["forearm." + s] = r.Swing(45f);
        }
        pose.Bones["spine.003"] = Quaternion.AngleAxis(7f * Mathf.Sin(a), r.Up);
    }

    static void Jump(Rig r, float p, Pose pose)
    {
        float k = Mathf.SmoothStep(0f, 1f, p * 2.5f);
        foreach (var s in new[] { "L", "R" })
        {
            bool left = s == "L";
            pose.Bones["thigh." + s] = r.Swing((left ? 45f : -10f) * k);
            pose.Bones["shin." + s] = r.Swing((left ? -60f : -35f) * k);
            pose.Bones["upper_arm." + s] = r.Swing(25f * k) * r.Raise("upper_arm." + s, 95f * k);
            pose.Bones["forearm." + s] = r.Swing(25f * k);
        }
    }

    static void Interact(Rig r, float p, Pose pose)
    {
        float reach = Mathf.SmoothStep(0f, 1f, p / 0.35f) * (1f - Mathf.SmoothStep(0f, 1f, (p - 0.65f) / 0.35f));
        float push = Mathf.Sin(Mathf.Clamp01((p - 0.35f) / 0.3f) * Mathf.PI);
        pose.BodyPitch = 7f * reach;
        pose.Bones["upper_arm.R"] = r.Swing(85f * reach + 8f * push) * r.Raise("upper_arm.R", -15f * reach);
        pose.Bones["forearm.R"] = r.Swing(15f * reach * (1f - push));
        pose.Bones["upper_arm.L"] = r.Raise("upper_arm.L", -12f);
    }

    static void Death(Rig r, float p, Pose pose)
    {
        float fall = Mathf.Clamp01(p / 0.6f);
        fall *= fall; // đổ nhanh dần
        float bounce = p > 0.6f ? Mathf.Sin(Mathf.Clamp01((p - 0.6f) / 0.25f) * Mathf.PI) : 0f;
        pose.BodyPitch = -90f * fall + 6f * bounce;
        pose.BodyOffset = r.Up * (0.1f * r.Height * fall);
        foreach (var s in new[] { "L", "R" })
        {
            pose.Bones["upper_arm." + s] = r.Raise("upper_arm." + s, 65f * fall);
            pose.Bones["thigh." + s] = r.Raise("thigh." + s, 14f * fall);
        }
        pose.Bones["spine.006"] = r.Swing(-12f * bounce);
    }

    // ---------- Ghi clip ----------

    static AnimationClip Bake(Rig rig, Transform root, string name, float length, bool loop,
        System.Action<Rig, float, Pose> motion)
    {
        int frames = Mathf.RoundToInt(length * Fps);
        var rot = new Dictionary<Transform, AnimationCurve[]>();
        var pos = NewCurves(3);
        var targets = new List<string>(Animated);
        var armature = rig.Armature;
        rot[armature] = NewCurves(4);
        foreach (var n in targets) rot[rig.Bones[n]] = NewCurves(4);

        for (int f = 0; f <= frames; f++)
        {
            float t = f / Fps;
            var pose = new Pose();
            motion(rig, (float)f / frames, pose);

            foreach (var n in targets)
            {
                var bone = rig.Bones[n];
                var delta = pose.Bones.TryGetValue(n, out var d) ? d : Quaternion.identity;
                var parent = bone.parent.rotation; // tư thế gốc, không bị sửa khi bake
                AddKey(rot[bone], t, Quaternion.Inverse(parent) * delta * parent * bone.localRotation);
            }

            var pitch = Quaternion.AngleAxis(pose.BodyPitch, rig.Right);
            AddKey(rot[armature], t, pitch * armature.localRotation);
            var p = pitch * armature.localPosition + pose.BodyOffset;
            for (int i = 0; i < 3; i++) pos[i].AddKey(t, p[i]);
        }

        var clip = new AnimationClip { frameRate = Fps };
        foreach (var pair in rot)
            SetCurves(clip, AnimationUtility.CalculateTransformPath(pair.Key, root), "m_LocalRotation", pair.Value);
        SetCurves(clip, AnimationUtility.CalculateTransformPath(armature, root), "m_LocalPosition", pos);
        clip.EnsureQuaternionContinuity();

        var settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);

        string path = $"{OutDir}/{name}.anim";
        var existing = AssetDatabase.LoadAssetAtPath<AnimationClip>(path);
        if (existing != null)
        {
            EditorUtility.CopySerialized(clip, existing); // giữ nguyên GUID
            existing.name = name;
            return existing;
        }
        clip.name = name;
        AssetDatabase.CreateAsset(clip, path);
        return clip;
    }

    static AnimationCurve[] NewCurves(int count)
    {
        var curves = new AnimationCurve[count];
        for (int i = 0; i < count; i++) curves[i] = new AnimationCurve();
        return curves;
    }

    static void AddKey(AnimationCurve[] c, float t, Quaternion q)
    {
        for (int i = 0; i < 4; i++) c[i].AddKey(t, q[i]);
    }

    static void SetCurves(AnimationClip clip, string path, string property, AnimationCurve[] curves)
    {
        const string axes = "xyzw";
        for (int i = 0; i < curves.Length; i++)
            clip.SetCurve(path, typeof(Transform), $"{property}.{axes[i]}", curves[i]);
    }

    // ---------- Animator ----------

    static void BuildController(AnimationClip[] clips)
    {
        string path = OutDir + "/Char9.controller";
        if (AssetDatabase.LoadAssetAtPath<AnimatorController>(path) != null) return;

        var c = AnimatorController.CreateAnimatorControllerAtPath(path);
        c.AddParameter("Speed", AnimatorControllerParameterType.Float);
        c.AddParameter(new AnimatorControllerParameter
            { name = "Grounded", type = AnimatorControllerParameterType.Bool, defaultBool = true });
        c.AddParameter("Interact", AnimatorControllerParameterType.Trigger);
        c.AddParameter("Die", AnimatorControllerParameterType.Trigger);

        var sm = c.layers[0].stateMachine;
        var states = new AnimatorState[clips.Length];
        for (int i = 0; i < clips.Length; i++)
        {
            states[i] = sm.AddState(clips[i].name);
            states[i].motion = clips[i];
        }
        AnimatorState idle = states[0], run = states[1], jump = states[2], interact = states[3], death = states[4];
        sm.defaultState = idle;

        Link(idle, run, 0.1f).AddCondition(AnimatorConditionMode.Greater, 0.1f, "Speed");
        Link(run, idle, 0.1f).AddCondition(AnimatorConditionMode.Less, 0.1f, "Speed");
        foreach (var from in new[] { idle, run, interact })
            Link(from, jump, 0.08f).AddCondition(AnimatorConditionMode.IfNot, 0f, "Grounded");
        Link(jump, idle, 0.1f).AddCondition(AnimatorConditionMode.If, 0f, "Grounded");
        foreach (var from in new[] { idle, run })
            Link(from, interact, 0.08f).AddCondition(AnimatorConditionMode.If, 0f, "Interact");
        var back = Link(interact, idle, 0.1f);
        back.hasExitTime = true;
        back.exitTime = 0.9f;

        var die = sm.AddAnyStateTransition(death);
        die.duration = 0.1f;
        die.canTransitionToSelf = false;
        die.AddCondition(AnimatorConditionMode.If, 0f, "Die");
    }

    static AnimatorStateTransition Link(AnimatorState from, AnimatorState to, float duration)
    {
        var t = from.AddTransition(to);
        t.hasExitTime = false;
        t.duration = duration;
        return t;
    }

    // ---------- Ảnh xem trước: mỗi hàng 1 clip, 4 thời điểm ----------

    static void RenderPreview(GameObject model, AnimationClip[] clips, Rig rig)
    {
        var scene = EditorSceneManager.NewPreviewScene();
        var rt = new RenderTexture(1200, 1500, 24);
        var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
        try
        {
            var camGo = new GameObject("cam");
            var lightGo = new GameObject("light");
            EditorSceneManager.MoveGameObjectToScene(camGo, scene);
            EditorSceneManager.MoveGameObjectToScene(lightGo, scene);
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Directional;
            var cam = camGo.AddComponent<Camera>();
            cam.scene = scene;
            cam.orthographic = true;
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.75f, 0.8f, 0.85f);
            cam.targetTexture = rt;

            float cell = rig.Height * 1.4f;
            float[] times = { 0f, 0.25f, 0.6f, 1f };

            // Hai góc nhìn: chéo trước và ngang hông
            var views = new (string file, Vector3 dir)[]
            {
                ("front", (rig.Forward + rig.Right * 0.5f).normalized),
                ("side", rig.Right),
            };
            foreach (var (file, dir) in views)
            {
                var screenRight = Vector3.Cross(Vector3.up, -dir).normalized;
                var spawned = new List<GameObject>();
                for (int row = 0; row < clips.Length; row++)
                for (int col = 0; col < times.Length; col++)
                {
                    var go = Object.Instantiate(model);
                    EditorSceneManager.MoveGameObjectToScene(go, scene);
                    go.transform.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
                    clips[row].SampleAnimation(go, clips[row].length * times[col]);
                    go.transform.position = screenRight * (col * cell) + Vector3.down * (row * cell);
                    spawned.Add(go);
                }

                var center = screenRight * (1.5f * cell) + Vector3.down * (2f * cell - rig.Height * 0.5f);
                camGo.transform.position = center + dir * cell * 10f;
                camGo.transform.rotation = Quaternion.LookRotation(-dir, Vector3.up);
                lightGo.transform.rotation = Quaternion.LookRotation(-dir + Vector3.down * 0.5f);
                cam.orthographicSize = cell * 2.5f;
                cam.farClipPlane = cell * 30f;
                cam.Render();

                RenderTexture.active = rt;
                tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
                RenderTexture.active = null;
                File.WriteAllBytes($"{PreviewDir}/{file}.png", tex.EncodeToPNG());
                spawned.ForEach(Object.DestroyImmediate);
            }
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(scene);
            Object.DestroyImmediate(rt);
            Object.DestroyImmediate(tex);
        }
    }
}
