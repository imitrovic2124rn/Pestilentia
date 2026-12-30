# VF-4 field spectrometer | Beta 1

## What changed

The original survey depended on keeping a narrow ray aligned with a moving animal. Small changes of direction could erase work. The instrument appeared immediately and competed with the firearm for screen space. The new scanner uses two angular limits, remembers one subject and shares equipment timing with the weapon controller. It never rotates the camera or redirects a shot.

## Runtime hierarchy

```text
PlayerController
  CameraRoot
    ViewEffectsRoot
      Main Camera (PlayerController.View, near clip 0.04 m)
        WeaponMount
          WeaponViewmodel.Root for each firearm
        Scanner mount
          VF-4 field spectrometer
            Integration
            Signal
        Telemetry gauntlet
```

The camera is the common equipment root. There is no separate EquipmentRoot object. PlayerController reparents the camera and existing WeaponMount at startup. PlayerWeaponController.Initialize constructs a WeaponInstance and a viewmodel per loadout entry. PlayerEvolution.Init receives the pilot, survival component, Input System map and development panel. It clones Resources/Evolution/FieldKit, creates FieldResearch and EvolutionRig, subscribes damage and panel callbacks and calls Rebind. Apply builds the visuals.

EvolutionRig.Build creates a housing, grip, antennae, bezel, gauge ticks and vent strips from StoneMesh boxes and tapered segments. The glove is the same procedural mesh used for mutations and active abilities. Its camera-relative pose follows the scanner by explicit multiplication. The scanner and hand use layer 2 with no colliders. Keep the layer visible to the gameplay camera. The instrument uses the ordinary depth path. The arm can intersect nearby world geometry.

## From input to the first observation

1. PlayerController calls PlayerEvolution.InputStep. The Scanner action defaults to V. Campaign play requires the field case. ToggleScanner rejects a new draw during an attack, dash, pending weapon swap, queued reload or non-ready firearm.
2. The request flips a boolean. Scanning covers the request and any residual travel. The weapon controller gates input, clears the ability to fire until release, and hides the weapon HUD. Each simulated step advances one normalized coordinate. Reversing direction reuses the current coordinate.
3. In PlayerWeaponController.LateUpdate, WeaponViewmodel.Pose supplies the base pose. Lowering is SmoothStep from 0 to 1 over the first 35% of travel. The local offset reaches (0.068, −0.56, −0.05) m and the additional rotation reaches (34, 16, −18) degrees through a quaternion slerp from identity. The current model root deactivates at full lowering.
4. EvolutionRig.Show enables the scanner above 0.35 when the view is available and the player is alive. The remaining 65% drives the visible arc. At full travel with the request still set, ScannerReady permits PlayerEvolution.LateUpdate to pass the eye ray and simulation delta to FieldResearch.Advance during gameplay.
5. V again drops the request and clears research focus immediately. The same curve plays backwards. The mount disappears at 0.35, the gun reactivates and the offset returns to zero. Normal Pose supplies subsequent frames. A weapon slot or wheel command during scanning requests stow and the controller remembers the desired slot in _afterSurvey. With no selection, the same gun instance remains current. No ammunition is copied or reconstructed.

These are the transition calculations in PlayerEvolution.EquipmentStep and EvolutionRig.Show.

```csharp
float duration=_requested?Profile.DrawSeconds:Profile.StowSeconds;
Travel=Mathf.MoveTowards(Travel,_requested?1:0,dt/Mathf.Max(.12f,duration));
```

```csharp
float u=Mathf.InverseLerp(.35f,1,_e.Travel);
float ease=Mathf.Clamp01(kit.ProbeCurve.Evaluate(u));
float arc=Mathf.Sin(Mathf.PI*ease);
float sway=p.Settings.ReducedMotion?0:1;
float step=Mathf.Sin(Time.time*9)*p.Motor.Intensity*sway;
float settle=Mathf.Sin(u*6.283f)*arc*sway;
```

The concealed local position is (−0.24, −0.63, 0.21) m with Euler tilt (23, −32, 44). Rest begins at (−0.184, −0.216, 0.39) m. Horizontal distance scales down on narrow views. Vertical correction is 0.19 minus 0.61 times the half-height at 0.37 m, calculated from the camera FOV. The rest rotation is (−5, −19, −4). The interpolated path bows left by up to 45 mm and rises by up to 35 mm. The settling term changes depth and pitch, approaching zero at both ends. Reduced motion removes settle, breathing and gait offsets while retaining the equipment arc.

```csharp
var at=Vector3.Lerp(kit.ProbeHidden,rest,ease)+new Vector3(-.045f*arc,.035f*arc+lift+.006f*step,-.04f*settle);
var turn=Quaternion.Slerp(Quaternion.Euler(kit.ProbeTilt),Quaternion.Euler(-5,-19,-4),ease);
turn*=Quaternion.Euler(6*settle,0,step*1.3f);
_mount.SetLocalPositionAndRotation(at,turn);
_hand.SetLocalPositionAndRotation(at+turn*new Vector3(-.012f,-.042f,.027f),turn*Quaternion.Euler(-9*arc,0,-14-12*arc));
```

The gauge width tracks progress. The signal bars grow and oscillate less as alignment improves. AnalysisDisplay shows instrument state, climate, lock, research details and regional pressure when details are absent. The camera captures below exclude IMGUI.

![Drawing](Phase16/Draw.png)
![Ready with fully developed gauntlet](Phase16/Scanner.png)
![Stowing](Phase16/Stow.png)

## Target and research rules

FieldResearch checks a direct physics hit and the current ecosystem population. It resolves child hit zones to the parent Creature. Living active candidates must be within 12 m. The ordinary half-angle is 10°, the current subject gets 23°. A direct hit uses its surface point. Otherwise the ray to Eye must clear solids and other creatures. Centering, distance, a direct-hit bonus of 0.25, retention bonus of 0.38 and unexamined tissue bonus of 0.045 determine the winner. There is no full-scene search. Centered resources can compete with living candidates.

On a miss, Signal lost freezes progress for 0.8 s. Decaying removes one full bar over the next 1.25 s. Reacquisition resumes the remaining value. Changing identity starts from zero. An invalidated living subject loses its lock. A wall never advances the hidden subject. A different visible target can win during loss. Eye-only fallback can miss partially exposed bodies. The cone is for creatures. Food, fragments, trigger hazards and crown or spire sites use narrower ray or site tests.

Species durations are indexed by Species with LivingSeconds as fallback. Completion marks examined tissue and logs unique species and behavior pairs. A new behavior can start another observation. Details read the current activity, role, wound or hunger state and applicable hound allies. Matching analysis allows a direct anatomical reading. Food availability uses remaining stock. A high colony is readable before the Signature feeding adaptation. Hazard readings use the trigger's damage and exposure values and do not grant tissue. Regional pressure comes from the local population and supply survey. Open B for the research record and Xenobiology. Scanning alone neither spends a sample nor installs a mutation.

## Lifecycle and tuning

Scaled time stops travel during pause. Analysis cancels the tool. Death and free flight cancel transient actions. Rebind clears scanner state and closes previews on restoration. OnDestroy removes subscriptions, releases preview and rig objects and destroys the runtime profile. Progress within one scan is transient.

In Unity select Assets/_Pestilentia/Resources/Evolution/FieldKit.asset outside Play mode. Keep its Palette, Samples and Traits references. Set Draw Seconds (0.52) and Stow Seconds (0.44) for the whole exchange. Probe Hidden and Probe Rest are local metres. Probe Tilt is the starting Euler angle. Probe Curve defaults to ease-in/out from (0,0) to (1,1). Keep these endpoints and a monotone curve for clean reversals. Adjust the ready angle, hand offset and arc constants in EvolutionRig.Show. Adjust both sides of the 0.35 handoff together if changing it. In a development fixture use F1 and VF-4 to preview, reset and vary timing, range, cones, grace, decay and switch margin. Runtime sliders affect the clone only.

Procedural transforms fit the generated firearm and mutation system and allow immediate reversal without clip events. No Animator, clips, mocap, hand skeleton or IK are required. The glove moves as a rigid unit. Large mutations can overlap the lower bezel. For articulated contact a future rig could retain the same travel driver, add a wrist socket and animate finger joints against grip targets. Check extreme FOV and aspect ratios before committing new poses.
