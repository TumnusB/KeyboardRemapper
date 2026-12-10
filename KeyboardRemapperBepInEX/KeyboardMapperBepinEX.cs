using BepInEx;
using BepInEx.Configuration;
using BepInEx.Logging;
using BepInEx.NET.Common;
using BepInExResoniteShim;
using BepisResoniteWrapper;
using Elements.Core;
using FrooxEngine;
using FrooxEngine.CommonAvatar;
using FrooxEngine.Undo;
using HarmonyLib;
using Renderite.Shared;

namespace KeyboardRemapperBepInEX;

[ResonitePlugin(PluginMetadata.GUID, PluginMetadata.NAME, PluginMetadata.VERSION, PluginMetadata.AUTHORS,
    PluginMetadata.REPOSITORY_URL)]
[BepInDependency(BepInExResoniteShim.PluginMetadata.GUID, BepInDependency.DependencyFlags.HardDependency)]
public class KeyboardMapperBepinEX : BasePlugin
{
    internal static new ManualLogSource Log = null!;

    // Misc Input
    internal static ConfigEntry<Key> devtip_Focus;
    internal static ConfigEntry<Key> devtip_Inspector;

    // Directional Keys
    internal static ConfigEntry<Key> W;
    internal static ConfigEntry<Key> A;
    internal static ConfigEntry<Key> S;
    internal static ConfigEntry<Key> D;
    internal static ConfigEntry<Key> UpArrow;
    internal static ConfigEntry<Key> DownArrow;
    internal static ConfigEntry<Key> LeftArrow;
    internal static ConfigEntry<Key> RightArrow;

    // Alpha Keys
    internal static ConfigEntry<Key> C;
    internal static ConfigEntry<Key> E;
    internal static ConfigEntry<Key> F;
    internal static ConfigEntry<Key> M;
    internal static ConfigEntry<Key> P;
    internal static ConfigEntry<Key> R;
    internal static ConfigEntry<Key> T;
    internal static ConfigEntry<Key> V;
    internal static ConfigEntry<Key> X;
    internal static ConfigEntry<Key> Y;
    internal static ConfigEntry<Key> Z;

    // Modifier Keys
    internal static ConfigEntry<Key> Alt;
    internal static ConfigEntry<Key> Control;
    internal static ConfigEntry<Key> RightControl;
    internal static ConfigEntry<Key> Shift;

    // Special Keys
    internal static ConfigEntry<Key> Delete;
    internal static ConfigEntry<Key> Escape;
    internal static ConfigEntry<Key> PageDown;
    internal static ConfigEntry<Key> PageUp;
    internal static ConfigEntry<Key> Print;
    internal static ConfigEntry<Key> Space;

    // Function Keys
    internal static ConfigEntry<Key> F2;
    internal static ConfigEntry<Key> F5;
    internal static ConfigEntry<Key> F6;

    // Mouse Buttons
    internal static ConfigEntry<MouseButton> MouseButton4;
    internal static ConfigEntry<MouseButton> MouseButton5;
    internal static ConfigEntry<MouseButton> MouseButtonLeft;
    internal static ConfigEntry<MouseButton> MouseButtonMiddle;
    internal static ConfigEntry<MouseButton> MouseButtonRight;

    public override void Load()
    {
        // Misc Input
        devtip_Focus = Config.Bind("Misc Input", "Devtip Focus", Key.F, new ConfigDescription("Devtip Focus Key."));
        devtip_Inspector = Config.Bind("Misc Input", "Devtip Inspector", Key.I,
            new ConfigDescription("Devtip Inspector Key."));

        // Directional Keys
        W = Config.Bind("Directional Keys", "W Key", Key.W, new ConfigDescription("Rebind W Key."));
        A = Config.Bind("Directional Keys", "A Key", Key.A, new ConfigDescription("Rebind A Key."));
        S = Config.Bind("Directional Keys", "S Key", Key.S, new ConfigDescription("Rebind S Key."));
        D = Config.Bind("Directional Keys", "D Key", Key.D, new ConfigDescription("Rebind D Key."));
        UpArrow = Config.Bind("Directional Keys", "UpArrow Key", Key.UpArrow, new ConfigDescription("Rebind UpArrow."));
        DownArrow = Config.Bind("Directional Keys", "DownArrow Key", Key.DownArrow,
            new ConfigDescription("Rebind DownArrow."));
        LeftArrow = Config.Bind("Directional Keys", "LeftArrow Key", Key.LeftArrow,
            new ConfigDescription("Rebind LeftArrow."));
        RightArrow = Config.Bind("Directional Keys", "RightArrow Key", Key.RightArrow,
            new ConfigDescription("Rebind RightArrow."));

        // Alpha Keys
        C = Config.Bind("Alpha Keys", "C Key", Key.C, new ConfigDescription("Rebind C Key."));
        E = Config.Bind("Alpha Keys", "E Key", Key.E, new ConfigDescription("Rebind E Key."));
        F = Config.Bind("Alpha Keys", "F Key", Key.F, new ConfigDescription("Rebind F Key."));
        M = Config.Bind("Alpha Keys", "M Key", Key.M, new ConfigDescription("Rebind M Key."));
        P = Config.Bind("Alpha Keys", "P Key", Key.P, new ConfigDescription("Rebind P Key."));
        R = Config.Bind("Alpha Keys", "R Key", Key.R, new ConfigDescription("Rebind R Key."));
        T = Config.Bind("Alpha Keys", "T Key", Key.T, new ConfigDescription("Rebind T Key."));
        V = Config.Bind("Alpha Keys", "V Key", Key.V, new ConfigDescription("Rebind V Key."));
        X = Config.Bind("Alpha Keys", "X Key", Key.X, new ConfigDescription("Rebind X Key."));
        Y = Config.Bind("Alpha Keys", "Y Key", Key.Y, new ConfigDescription("Rebind Y Key."));
        Z = Config.Bind("Alpha Keys", "Z Key", Key.Z, new ConfigDescription("Rebind Z Key."));

        // Modifier Keys
        Alt = Config.Bind("Modifier Keys", "Alt Key", Key.Alt, new ConfigDescription("Rebind Alt Key."));
        Control = Config.Bind("Modifier Keys", "Control Key", Key.Control,
            new ConfigDescription("Rebind Control Key."));
        RightControl = Config.Bind("Modifier Keys", "RightControl Key", Key.RightControl,
            new ConfigDescription("Rebind RightControl Key."));
        Shift = Config.Bind("Modifier Keys", "Shift Key", Key.Shift, new ConfigDescription("Rebind Shift Key."));

        // Special Keys
        Delete = Config.Bind("Special Keys", "Delete Key", Key.Delete, new ConfigDescription("Rebind Delete Key."));
        Escape = Config.Bind("Special Keys", "Escape Key", Key.Escape, new ConfigDescription("Rebind Escape Key."));
        PageDown = Config.Bind("Special Keys", "PageDown Key", Key.PageDown,
            new ConfigDescription("Rebind PageDown Key."));
        PageUp = Config.Bind("Special Keys", "PageUp Key", Key.PageUp, new ConfigDescription("Rebind PageUp Key."));
        Print = Config.Bind("Special Keys", "Print Key", Key.Print, new ConfigDescription("Rebind Print Key."));
        Space = Config.Bind("Special Keys", "Space Key", Key.Space, new ConfigDescription("Rebind Space Key."));

        // Function Keys
        F2 = Config.Bind("Function Keys", "F2 Key", Key.F2, new ConfigDescription("Rebind F2 Key."));
        F5 = Config.Bind("Function Keys", "F5 Key", Key.F5, new ConfigDescription("Rebind F5 Key."));
        F6 = Config.Bind("Function Keys", "F6 Key", Key.F6, new ConfigDescription("Rebind F6 Key."));

        // Mouse Buttons
        MouseButton4 = Config.Bind("Mouse Buttons", "Mouse Button 4", MouseButton.Button4,
            new ConfigDescription("Rebind Mouse Button 4."));
        MouseButton5 = Config.Bind("Mouse Buttons", "Mouse Button 5", MouseButton.Button5,
            new ConfigDescription("Rebind Mouse Button 5."));
        MouseButtonLeft = Config.Bind("Mouse Buttons", "Mouse Button Left", MouseButton.Left,
            new ConfigDescription("Rebind Mouse Button Left."));
        MouseButtonMiddle = Config.Bind("Mouse Buttons", "Mouse Button Middle", MouseButton.Middle,
            new ConfigDescription("Rebind Mouse Button Middle."));
        MouseButtonRight = Config.Bind("Mouse Buttons", "Mouse Button Right", MouseButton.Right,
            new ConfigDescription("Rebind Mouse Button Right."));

        Log = base.Log;
        HarmonyInstance.PatchAll();
        ResoniteHooks.OnEngineReady += OnEngineReady;
        Log.LogInfo($"Plugin {PluginMetadata.GUID} is loaded!");

    }
    
        [HarmonyPatch(typeof(KeyboardAndMouseBindingGenerator))]
    class KeyboardAndMouseBindingGeneratorPatch
    {
        [HarmonyPatch("Bind")]
        [HarmonyPrefix]
        static bool Prefix(InputGroup group, KeyboardAndMouseBindingGenerator __instance)
        {
            IInputNode<float2> GenerateKeyboardLook()
            {
                return InputNode.Axis(
                        InputNode.Key(UpArrow.Value).Invert(),
                        InputNode.Key(LeftArrow.Value),
                        InputNode.Key(DownArrow.Value).Invert(),
                        InputNode.Key(RightArrow.Value)
                    )
                    .Gate(true, false, InputNode.Setting((KeyboardLookSettings s) => s.LookEnabled, false))
                    .Multiply(InputNode.Setting((KeyboardLookSettings s) => s.Speed));
            }

            IInputNode<float3> GenerateKeyboardLook3D()
            {
                return GenerateKeyboardLook().YX().XY_();
            }

            void BindKeyboardLook3D(Analog3DAction action)
            {
                action.AddBinding(GenerateKeyboardLook3D()
                    .Gate(true, false, InputNode.Key(Control.Value).Invert()));
            }

            void BindKeyboardLook2D(Analog2DAction action)
            {
                action.AddBinding(GenerateKeyboardLook()
                    .Gate(true, false, InputNode.Key(Control.Value).Invert()));
            }

            ScreenLocomotionDirection GenerateScreenDirection(float? overrideFast = null, float? overrideSlow = null,
                LocomotionReference? overrideReference = null)
            {
                var dir = new ScreenLocomotionDirection();
                dir.Forward = InputNode.Key(W.Value);
                dir.Backward = InputNode.Key(S.Value);
                dir.Left = InputNode.Key(A.Value);
                dir.Right = InputNode.Key(D.Value);
                dir.Up = InputNode.Key(Space.Value);
                dir.Down = InputNode.Key(C.Value);
                dir.Fast = InputNode.Any(InputNode.MultiTap(new KeyboardInputSource[4]
                {
                    InputNode.Key(W.Value),
                    InputNode.Key(A.Value),
                    InputNode.Key(S.Value),
                    InputNode.Key(D.Value)
                }), InputNode.Key(Shift.Value));
                dir.Slow = InputNode.Key(Z.Value).Toggle();
                if (overrideFast.HasValue) dir.FastMultiplier = overrideFast.Value;
                if (overrideSlow.HasValue) dir.SlowMultiplier = overrideSlow.Value;
                if (overrideReference.HasValue) dir.OverrideReference = overrideReference.Value;
                return dir;
            }

            if (!(group is InteractionHandlerInputs commonTool))
            {
                if (!(group is CommonActionsInputs commonActions))
                {
                    if (group is ContextMenuInputs)
                    {
                        return false;
                    }

                    if (!(group is ClipboardInputs clipboard))
                    {
                        if (!(group is PhotoInputs photoInputs))
                        {
                            if (!(group is LaserHoldInputs laserHold))
                            {
                                if (!(group is GlobalActions globalActions))
                                {
                                    if (!(group is UndoInputs worldActions))
                                    {
                                        if (!(group is ScreenInputs screen))
                                        {
                                            if (!(group is ScreenCameraInputs { Look: var look } screenCamera))
                                            {
                                                if (!(group is UICameraInputs { LockCursor: var lockCursor } uiCamera))
                                                {
                                                    if (!(group is FreeformCameraInputs
                                                        {
                                                            LockCursor: var lockCursor2
                                                        } freeformCamera))
                                                    {
                                                        if (!(group is HeadInputs { Crouch: var crouch }))
                                                        {
                                                            if (!(group is GeneralLocomotionInputs generalLocomotion))
                                                            {
                                                                if (!(group is SmoothLocomotionInputs
                                                                    {
                                                                        Move: var move
                                                                    } smoothLocomotion))
                                                                {
                                                                    if (!(group is SmoothThreeAxisLocomotionInputs
                                                                        {
                                                                            Move: var move2
                                                                        } threeAxis))
                                                                    {
                                                                        if (!(group is AnchorReleaseInputs anchorRelease))
                                                                        {
                                                                            if (!(group is AnchorLocomotionInputs anchorInputs))
                                                                            {
                                                                                if (group is DevToolInputs devtip)
                                                                                {
                                                                                    devtip.Focus.AddBinding(
                                                                                        InputNode.PrimarySecondary(
                                                                                            InputNode.Key(devtip_Focus.Value),
                                                                                            null));
                                                                                    devtip.Inspector.AddBinding(
                                                                                        InputNode.PrimarySecondary(
                                                                                            InputNode.Key(devtip_Inspector.Value),
                                                                                            null));
                                                                                    return false;
                                                                                }

                                                                                UniLog.Warning(
                                                                                    $"Cannot bind {group} to Keyboard & Mouse");
                                                                            }
                                                                            else
                                                                            {
                                                                                anchorInputs.PrimaryAction.AddBinding(
                                                                                    InputNode.Key(Space.Value));
                                                                                anchorInputs.PrimaryAxis.AddBinding(
                                                                                    InputNode.Axis(
                                                                                        InputNode.Key(W.Value),
                                                                                        InputNode.Key(A.Value),
                                                                                        InputNode.Key(S.Value),
                                                                                        InputNode.Key(D.Value)));
                                                                                anchorInputs.SecondaryAction.AddBinding(
                                                                                    InputNode.Key(RightControl.Value));
                                                                                anchorInputs.SecondaryAxis.AddBinding(
                                                                                    InputNode.Axis(
                                                                                        InputNode.Key(UpArrow.Value),
                                                                                        InputNode.Key(LeftArrow.Value),
                                                                                        InputNode.Key(DownArrow.Value),
                                                                                        InputNode.Key(RightArrow.Value)));
                                                                            }
                                                                        }
                                                                        else
                                                                        {
                                                                            anchorRelease.Release.AddBinding(
                                                                                InputNode.Key(Space.Value));
                                                                            anchorRelease.ReleaseStrength.AddBinding(
                                                                                InputNode.Key(Space.Value).ToAnalog());
                                                                        }
                                                                    }
                                                                    else
                                                                    {
                                                                        move2.AddBinding(GenerateScreenDirection());
                                                                        threeAxis.Jump.AddBinding(
                                                                            InputNode.Key(Space.Value));
                                                                        threeAxis.Align.AddBinding(
                                                                            InputNode.Key(X.Value));
                                                                    }
                                                                }
                                                                else
                                                                {
                                                                    move.AddBinding(GenerateScreenDirection());
                                                                    smoothLocomotion.Jump.AddBinding(
                                                                        InputNode.Key(Space.Value));
                                                                }
                                                            }
                                                            else
                                                            {
                                                                generalLocomotion.SelfScaleDelta.AddBinding(InputNode
                                                                    .MouseScroll(true).Y()
                                                                    .Gate(InputNode.Key(Control.Value), true));
                                                                generalLocomotion.NextModule.AddBinding(
                                                                    InputNode.Key(PageUp.Value));
                                                                generalLocomotion.PreviousModule.AddBinding(
                                                                    InputNode.Key(PageDown.Value));
                                                            }
                                                        }
                                                        else
                                                        {
                                                            crouch.AddBinding(InputNode
                                                                .Any(InputNode.Key(C.Value),
                                                                    InputNode.Key(C.Value).TapToggle(0.15f))
                                                                .ToAnalog());
                                                        }
                                                    }
                                                    else
                                                    {
                                                        lockCursor2.AddBinding(InputNode.Constant(true).Gate(true, true,
                                                            InputNode.Any(InputNode.Key(Control.Value),
                                                                InputNode.Key(Alt.Value)),
                                                            InputNode.MouseButton(MouseButtonRight.Value)));
                                                        freeformCamera.CameraLook.AddBinding(InputNode
                                                            .MouseMovement(true).YX().XY_()
                                                            .Multiply(InputNode.Setting(
                                                                (MouseSettings s) => s.ActualLookSpeed, 0f))
                                                            .dT_inv()
                                                            .Gate(InputNode.Key(Alt.Value).Invert())
                                                            .Gate(InputNode.GroupAction<bool>("LockCursor"), true));
                                                        BindKeyboardLook3D(freeformCamera.CameraLook);
                                                        freeformCamera.CameraOrbit.AddBinding(InputNode
                                                            .MouseMovement(true)
                                                            .Multiply(InputNode.Setting(
                                                                (MouseSettings s) => s.ActualLookSpeed, 0f)).dT_inv()
                                                            .Gate(InputNode.Key(Alt.Value))
                                                            .Gate(InputNode.GroupAction<bool>("LockCursor"), true));
                                                        freeformCamera.CameraMove.AddBinding(
                                                            GenerateScreenDirection(4f, null, LocomotionReference.View)
                                                                .Gate(InputNode.GroupAction<bool>("LockCursor"), true));
                                                        freeformCamera.CameraZoom.AddBinding(InputNode.MouseScroll(true)
                                                            .Y().Negate()
                                                            .dT_inv()
                                                            .Gate(InputNode.GroupAction<bool>("LockCursor"), true));
                                                    }
                                                }
                                                else
                                                {
                                                    lockCursor.AddBinding(InputNode.Constant(true).Gate(true, true,
                                                        InputNode.Key(Control.Value),
                                                        InputNode.MouseButton(MouseButtonRight.Value)));
                                                    uiCamera.Zoom.AddBinding(InputNode.MouseScroll(true).Y().Negate()
                                                        .dT_inv()
                                                        .Gate(InputNode.Key(Control.Value), true));
                                                    uiCamera.Pan.AddBinding(InputNode.MouseMovement(true)
                                                        .Multiply(InputNode.Setting(
                                                            (MouseSettings s) => s.ActualPanSpeed, 0f)).dT_inv()
                                                        .Gate(InputNode.GroupAction<bool>("LockCursor"), true));
                                                }
                                            }
                                            else
                                            {
                                                look.AddBinding(InputNode.MouseMovement(true)
                                                    .Multiply(InputNode.Setting((MouseSettings s) => s.ActualLookSpeed,
                                                        0f)).dT_inv());
                                                BindKeyboardLook2D(screenCamera.Look);
                                                screenCamera.Pan.AddBinding(
                                                    InputNode.MouseMovement(true).Gate(true, false,
                                                        InputNode.Key(Control.Value),
                                                        InputNode.MouseButton(MouseButtonRight.Value)), null,
                                                    null, 10);
                                                screenCamera.ResetPan.AddBinding(
                                                    InputNode.Constant(true).Gate(false, false,
                                                            InputNode.Key(Control.Value),
                                                            InputNode.MouseButton(MouseButtonRight.Value))
                                                        .MultiTap(2, 0.25f, true), null, null, 10);
                                                screenCamera.ForceHeadLook.AddBinding(InputNode
                                                    .MouseButton(MouseButtonRight.Value).NoBlocks());
                                                screenCamera.AlignHeadLook.AddBinding(InputNode
                                                    .MouseButton(MouseButtonRight.Value).MultiTap()
                                                    .NoBlocks());
                                            }
                                        }
                                        else
                                        {
                                            screen.ToggleFirstAndThirdPerson.AddBinding(
                                                InputNode.Key(F5.Value));
                                            screen.ToggleFreeformCamera.AddBinding(InputNode.Key(F6.Value));
                                            screen.Focus.AddBinding(InputNode.Key(F.Value)
                                                .Gate(InputNode.Key(Control.Value), true));
                                            screen.Unfocus.AddBinding(InputNode.Key(F.Value)
                                                .Gate(InputNode.Key(Alt.Value), true));
                                        }
                                    }
                                    else
                                    {
                                        worldActions.Undo.AddBinding(InputNode.Key(Z.Value)
                                            .Gate(InputNode.Key(Control.Value), true));
                                        worldActions.Redo.AddBinding(InputNode.Key(Y.Value)
                                            .Gate(InputNode.Key(Control.Value), true));
                                    }
                                }
                                else
                                {
                                    globalActions.ToggleDash.AddBinding(InputNode.Key(Escape.Value));
                                    globalActions.ActivateTalk.AddBinding(InputNode.Key(V.Value)
                                        .Gate(InputNode.Key(Control.Value).Invert(), true));
                                    globalActions.ActivateTalk.AddBinding(
                                        InputNode.MouseButton(MouseButton5.Value));
                                    globalActions.ToggleMute.AddBinding(InputNode.Key(M.Value));
                                }
                            }
                            else
                            {
                                laserHold.Align.AddBinding(
                                    InputNode.PrimarySecondary(InputNode.MouseButton(MouseButtonLeft.Value),
                                        null));
                                laserHold.Slide.AddBinding(InputNode.PrimarySecondary(InputNode.MouseScroll(true).Y()
                                        .dT_inv()
                                        .Multiply(
                                            InputNode.Setting((MouseSettings s) => s.ScrollWheelGrabMoveSpeed, 0f)),
                                    null));
                                laserHold.Rotate.AddBinding(InputNode.PrimarySecondary(InputNode.MouseScroll(true).X()
                                        .dT_inv()
                                        .Multiply(
                                            InputNode.Setting((MouseSettings s) => s.ScrollWheelGrabMoveSpeed, 0f)),
                                    null));
                                laserHold.Rotate.AddBinding(InputNode.PrimarySecondary(InputNode.MouseMovement(true)
                                    .Multiply(InputNode.Setting((MouseSettings s) => s.ActualRotateSpeed, 0f)).X()
                                    .Gate(
                                        InputNode.All(InputNode.Key(Shift.Value),
                                            InputNode.Key(E.Value)), true), null));
                                laserHold.FreeformRotateDelta.AddBinding(InputNode.PrimarySecondary(InputNode.XYZ(
                                    InputNode.MouseMovement(true).YX().Multiply(new float2(1f, -1f))
                                        .Multiply(InputNode.Setting((MouseSettings s) => s.ActualFreeformRotateSpeed,
                                            0f))
                                        .Gate(
                                            InputNode.All(InputNode.Key(Shift.Value).Invert(),
                                                InputNode.Key(E.Value)),
                                            true), null), null));
                                laserHold.FreezeCursor.AddBinding(
                                    InputNode.PrimarySecondary(InputNode.Key(E.Value), null));
                                laserHold.ScaleDelta.AddBinding(
                                    InputNode.PrimarySecondary(
                                        InputNode.MouseScroll(true).Y()
                                            .Gate(InputNode.Key(Shift.Value), true), null),
                                    null, null, 10);
                            }
                        }
                        else
                        {
                            photoInputs.TakePhoto.AddBinding(InputNode.Key(Print.Value)
                                .Gate(InputNode.Key(Shift.Value), true));
                            photoInputs.StartTimerPhoto.AddBinding(InputNode.Key(Print.Value)
                                .Gate(InputNode.Key(Control.Value), true));
                            photoInputs.TakePhoto.AddBinding(InputNode.Key(P.Value)
                                .Gate(InputNode.Key(Shift.Value), true));
                            photoInputs.StartTimerPhoto.AddBinding(InputNode.Key(P.Value)
                                .Gate(InputNode.Key(Control.Value), true));
                        }
                    }
                    else
                    {
                        clipboard.Paste.AddBinding(InputNode.KeyRepeat(V.Value)
                            .Gate(InputNode.Key(Control.Value), true));
                    }
                }
                else
                {
                    commonActions.Save.AddBinding(
                        InputNode.PrimarySecondary(
                            InputNode.Key(S.Value).Gate(InputNode.Key(Control.Value), true),
                            null));
                    commonActions.Duplicate.AddBinding(
                        InputNode.PrimarySecondary(
                            InputNode.Key(D.Value).Gate(InputNode.Key(Control.Value), true),
                            null));
                    commonActions.Destroy.AddBinding(
                        InputNode.PrimarySecondary(
                            InputNode.Key(D.Value)
                                .Gate(
                                    InputNode.All(InputNode.Key(Shift.Value),
                                        InputNode.Key(Control.Value)), true), null),
                        null, null, 10);
                    commonActions.Destroy.AddBinding(InputNode.PrimarySecondary(InputNode.Key(Delete.Value),
                        null));
                }
            }
            else
            {
                commonTool.Interact.AddBinding(
                    InputNode.PrimarySecondary(InputNode.MouseButton(MouseButtonLeft.Value), null));
                commonTool.Strength.AddBinding(
                    InputNode.PrimarySecondary(InputNode.MouseButton(MouseButtonLeft.Value).ToAnalog(8f),
                        null));
                commonTool.Grab.AddBinding(
                    InputNode.PrimarySecondary(InputNode.MouseButton(MouseButtonRight.Value), null));
                commonTool.Menu.AddBinding(
                    InputNode.PrimarySecondary(InputNode.MouseButton(MouseButtonMiddle.Value), null));
                commonTool.Secondary.AddBinding(InputNode.PrimarySecondary(InputNode.Key(R.Value), null));
                commonTool.Secondary.AddBinding(InputNode.PrimarySecondary(
                    InputNode.MouseButton(MouseButton4.Value),
                    null));
                commonTool.TouchAxis.AddBinding(InputNode.PrimarySecondary(InputNode.MouseScroll(false), null));
                commonTool.Interact.AddBinding(InputNode.PrimarySecondary(InputNode.Key(Y.Value), null));
                commonTool.Menu.AddBinding(InputNode.PrimarySecondary(InputNode.Key(T.Value), null));
                commonTool.FocusUI.AddBinding(
                    InputNode.PrimarySecondary(
                        InputNode.MouseButton(MouseButtonLeft.Value)
                            .Gate(InputNode.Key(Control.Value), true), null), null,
                    null, 10);
                commonTool.ToggleEditMode.AddBinding(InputNode.PrimarySecondary(InputNode.Key(F2.Value),
                    null));
            }

            return false;
        }
    }

    private void OnEngineReady()
    {
        // The Resonite engine is now fully initialized
        // Safe to access FrooxEngine classes and functionality
        Log.LogInfo("Engine is ready!");
    }
    
    
}