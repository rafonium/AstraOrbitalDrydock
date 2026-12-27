using ExtraplanetaryLaunchpads;
using KSP.Localization;
using UnityEngine;

[assembly: KSPAssembly("AstraOrbitalDrydock", 1, 0)]

namespace AstraOrbitalDrydock
{
    // Each shoulder carries one wrist. Opposed rotary drives keep the rails
    // parallel to the build axis, including on the first frame after a reload.
    public sealed class AstraSlipway : PartModule
    {
        [KSPField(isPersistant = true)] public float travel;
        [KSPField(isPersistant = true)] public bool commissioned;
        [KSPField(guiActive = true, guiActiveEditor = true, guiName = "#AOD_status")]
        public string status = "";

        private readonly Transform[] shoulders = new Transform[4];
        private readonly Transform[] wrists = new Transform[4];
        private ELLaunchpad pad;
        private ELWorkshop shop;
        private bool valid;
        private bool preview;
        private const float Seconds = 36f;
        private const double DriveEC = 4.0;
        private const float Productivity = 1.6f;
        private string lastKey;

        private void Report(string key)
        {
            if (lastKey == key) return;
            status = Localizer.Format("#AOD_" + key);
            lastKey = key;
        }

        public override void OnStart(StartState state)
        {
            base.OnStart(state);
            pad = part.FindModuleImplementing<ELLaunchpad>();
            shop = part.FindModuleImplementing<ELWorkshop>();
            valid = pad != null && shop != null && part.FindModelTransform("AstraDatum") != null;
            for (int i = 0; i < 4; i++)
            {
                shoulders[i] = part.FindModelTransform("AstraShoulder" + i);
                wrists[i] = part.FindModelTransform("AstraWrist" + i);
                valid &= shoulders[i] != null && wrists[i] != null;
            }
            if (!valid)
            {
                if (pad != null) pad.Operational = false;
                if (shop != null) shop.UnmannedProductivity = 0;
                Report("fault");
                Events[nameof(Deploy)].active = Events[nameof(Preview)].active = false;
                Debug.LogError("[AstraOrbitalDrydock] Incomplete rig or EL modules. Slipway inhibited.");
                return;
            }
            if (HighLogic.LoadedSceneIsEditor)
            {
                travel = 0;
                commissioned = false;
            }
            travel = Mathf.Clamp01(travel);
            Pose(travel);
            SetReady(HighLogic.LoadedSceneIsFlight && travel >= 1f);
        }

        private void Pose(float t)
        {
            float angle = Mathf.SmoothStep(15.5f, 82f, t);
            // Blender Y is Unity Z. mu's handedness conversion negates angles.
            Quaternion swing = Quaternion.AngleAxis(-angle, Vector3.forward);
            for (int i = 0; i < 4; i++)
            {
                shoulders[i].localRotation = swing;
                wrists[i].localRotation = Quaternion.Inverse(swing);
            }
        }

        private void SetReady(bool ready)
        {
            pad.Operational = ready;
            shop.UnmannedProductivity = ready ? Productivity : 0f;
            if (HighLogic.LoadedSceneIsFlight)
            {
                shop.UpdateProductivity();
                shop.workNet?.ForceProductivityUpdate();
            }
            Events[nameof(Deploy)].active = !commissioned && !ready;
            Report(ready ? "ready" : commissioned ? "moving" : "stowed");
        }

        [KSPEvent(guiActiveEditor = true, guiName = "#AOD_preview")]
        public void Preview()
        {
            if (!valid || !HighLogic.LoadedSceneIsEditor) return;
            preview = !preview;
            Pose(preview ? 1 : 0);
            Report(preview ? "open" : "stowed");
        }

        private bool CanMove()
        {
            if (vessel.situation != Vessel.Situations.ORBITING) { Report("orbit"); return false; }
            if (part.ShieldedFromAirstream) { Report("shield"); return false; }
            return true;
        }

        [KSPEvent(guiActive = true, guiName = "#AOD_deploy")]
        public void Deploy()
        {
            if (!valid || commissioned || !HighLogic.LoadedSceneIsFlight || !CanMove()) return;
            commissioned = true;
            SetReady(false);
        }

        public void FixedUpdate()
        {
            if (!valid || !commissioned || travel >= 1f || !HighLogic.LoadedSceneIsFlight ||
                vessel == null || vessel.packed || !CanMove()) return;

            double needed = DriveEC * Mathf.Min(TimeWarp.fixedDeltaTime, (1f - travel) * Seconds);
            double charge = part.RequestResource("ElectricCharge", needed);
            if (charge <= 0) { Report("power"); return; }
            travel = Mathf.Min(1f, travel + (float)(charge / (DriveEC * Seconds)));
            Pose(travel);
            if (travel >= 1f) SetReady(true);
            else Report("moving");
        }
    }
}
