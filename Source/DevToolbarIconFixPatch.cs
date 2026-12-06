using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Verse;

namespace HSK.KebabTweaks
{
    /// <summary>
    /// Problem: DevToolStarterOnGUI sizes its window to widgetRowFinalX. DrawButtons stores
    /// WidgetRow.FinalX there at the end. A button drawn on that same row after the store starts
    /// at the stored x, and the window clips it. Rimefeller and MissileGirl draw their dev toolbar
    /// icon that way.
    ///
    /// Fix: A postfix on WidgetRow.ButtonIcon writes widgetRowFinalX from FinalX after the icon,
    /// only when dev mode is on and the row is UIRoot.debugWindowOpener's widgetRow. The hook is
    /// installed only when that ButtonIcon still returns bool for a texture, a string, three
    /// nullable colors, a bool, and a float, the three fields still exist, DrawButtons still calls
    /// that ButtonIcon and get_FinalX and still stores widgetRowFinalX after the last of those
    /// calls, and SK.DebugWindowsOpenerPatches is not already loaded. Any miss skips the hook.
    /// DrawButtons assigns the field again at its end, so an icon drawn inside it keeps that width.
    /// Any other row is left alone. Off or a throw leaves the stored width.
    ///
    /// Проблема: DevToolStarterOnGUI задаёт окно по widgetRowFinalX. DrawButtons записывает туда
    /// WidgetRow.FinalX в конце. Кнопка на той же строке после записи начинается с записанного x,
    /// и окно её обрезает. Rimefeller и MissileGirl так рисуют свой значок панели разработчика.
    ///
    /// Исправление: postfix на WidgetRow.ButtonIcon пишет widgetRowFinalX из FinalX после значка,
    /// только когда режим разработчика включён и строка - это widgetRow у UIRoot.debugWindowOpener.
    /// Хук ставится, только когда этот ButtonIcon всё ещё возвращает bool для текстуры, строки, трёх
    /// nullable-цветов, bool и float, три поля всё ещё есть, DrawButtons всё ещё зовёт этот ButtonIcon
    /// и get_FinalX и всё ещё пишет widgetRowFinalX после последнего из этих вызовов, а
    /// SK.DebugWindowsOpenerPatches ещё не загружен. Любой промах пропускает хук. DrawButtons снова
    /// пишет поле в конце, поэтому значок внутри него сохраняет эту ширину. Любая другая строка не
    /// трогается. Выключенный фикс или исключение оставляют записанную ширину.
    /// </summary>
    public static class DevToolbarIconFixFeatures
    {
        const string AlreadyTypeName = "SK.DebugWindowsOpenerPatches";
        const string FeatureName = "Dev Toolbar Icon Fix";

        static FieldInfo openerField;
        static FieldInfo rowField;
        static FieldInfo widthField;
        static bool postfixFailed;

        /// <summary>
        /// Veils the row when a call this hook depends on is missing or Core SK already updates the width.
        ///
        /// Вешает вуаль, если пропал вызов, от которого зависит хук, или Core SK уже обновляет ширину.
        /// </summary>
        public static void NoteIfMissing()
        {
            string missing = MissingRequirement();
            if (missing != null)
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.DevToolbar,
                    FeatureName,
                    missing);
            }
        }

        /// <summary>
        /// Installs the toolbar postfix when every dependent call is present.
        ///
        /// Ставит postfix панели, когда все зависимые вызовы на месте.
        /// </summary>
        public static void Apply(Harmony harmony)
        {
            try
            {
                MethodInfo method = FindButtonIcon();
                if (method == null || MissingRequirement() != null)
                {
                    NoteIfMissing();
                    return;
                }

                openerField = AccessTools.Field(typeof(UIRoot), "debugWindowOpener");
                rowField = AccessTools.Field(typeof(DebugWindowsOpener), "widgetRow");
                widthField = AccessTools.Field(typeof(DebugWindowsOpener), "widgetRowFinalX");
                harmony.Patch(
                    method,
                    postfix: new HarmonyMethod(
                        typeof(DevToolbarIconFixFeatures),
                        nameof(ButtonIcon_Postfix))
                    {
                        priority = Priority.Last
                    });
                Log.Message("[HSK kebab tweaks] Dev Toolbar Icon Fix loaded.");
            }
            catch (Exception e)
            {
                FeatureAvailability.SkipHandled(
                    FeatureAvailability.DevToolbar,
                    FeatureName,
                    "the dev toolbar icon hook failed to apply (" + e.GetType().Name + ").");
                Log.Error("[HSK kebab tweaks] Dev Toolbar Icon Fix failed to apply: " + e);
            }
        }

        /// <summary>
        /// Extends the dev toolbar width to include this icon when it was drawn on the toolbar row.
        /// Returns the stored width while the fix is off.
        ///
        /// Расширяет ширину панели разработчика на этот значок, если он нарисован на её строке.
        /// Пока фикс выключен, оставляет записанную ширину.
        /// </summary>
        [HarmonyPriority(Priority.Last)]
        public static void ButtonIcon_Postfix(WidgetRow __instance)
        {
            if (!KebabTweaksSettings.IsDevToolbarIconFixEnabled() || __instance == null || !Prefs.DevMode)
            {
                return;
            }

            try
            {
                UIRoot root = Find.UIRoot;
                if (root == null || openerField == null || rowField == null || widthField == null)
                {
                    return;
                }

                object opener = openerField.GetValue(root);
                if (opener == null || !ReferenceEquals(rowField.GetValue(opener), __instance))
                {
                    return;
                }

                widthField.SetValue(opener, __instance.FinalX);
            }
            catch (Exception e)
            {
                if (!postfixFailed)
                {
                    postfixFailed = true;
                    Log.Error("[HSK kebab tweaks] Dev Toolbar Icon Fix failed, leaving the stored toolbar width: " + e);
                }
            }
        }

        static string MissingRequirement()
        {
            if (AccessTools.TypeByName(AlreadyTypeName) != null)
            {
                return "SK.DebugWindowsOpenerPatches is already loaded.";
            }

            MethodInfo button = FindButtonIcon();
            if (button == null)
            {
                return "WidgetRow.ButtonIcon was not found, or it no longer returns bool for a texture, a string, three nullable colors, a bool, and a float.";
            }

            FieldInfo opener = AccessTools.Field(typeof(UIRoot), "debugWindowOpener");
            FieldInfo row = AccessTools.Field(typeof(DebugWindowsOpener), "widgetRow");
            FieldInfo width = AccessTools.Field(typeof(DebugWindowsOpener), "widgetRowFinalX");
            if (opener == null || opener.FieldType != typeof(DebugWindowsOpener) ||
                row == null || row.FieldType != typeof(WidgetRow) ||
                width == null || width.FieldType != typeof(float) ||
                AccessTools.Property(typeof(WidgetRow), "FinalX") == null)
            {
                return "UIRoot.debugWindowOpener, DebugWindowsOpener.widgetRow, widgetRowFinalX, or WidgetRow.FinalX was not found.";
            }

            MethodInfo draw = AccessTools.Method(typeof(DebugWindowsOpener), "DrawButtons");
            if (draw == null || draw.IsStatic || draw.ReturnType != typeof(void) || draw.GetParameters().Length != 0)
            {
                return "DebugWindowsOpener.DrawButtons was not found, or it is no longer an instance method with no parameters.";
            }

            int icon = LastCall(draw, button);
            int finalX = LastCall(draw, typeof(WidgetRow).FullName, "get_FinalX");
            int store = LastStore(draw, typeof(DebugWindowsOpener).FullName, "widgetRowFinalX");
            if (icon < 0 || finalX < 0 || store < 0 || icon >= finalX || finalX >= store)
            {
                return "DebugWindowsOpener.DrawButtons no longer calls ButtonIcon and get_FinalX before it stores widgetRowFinalX.";
            }

            return null;
        }

        static MethodInfo FindButtonIcon()
        {
            Type color = typeof(Color?);
            return AccessTools.Method(
                typeof(WidgetRow),
                nameof(WidgetRow.ButtonIcon),
                new[] { typeof(Texture2D), typeof(string), color, color, color, typeof(bool), typeof(float) });
        }

        static int LastCall(MethodInfo method, MethodInfo expected)
        {
            return LastReference(method, expected, null, null, store: false);
        }

        static int LastCall(MethodInfo method, string typeFullName, string memberName)
        {
            return LastReference(method, null, typeFullName, memberName, store: false);
        }

        static int LastStore(MethodInfo method, string typeFullName, string memberName)
        {
            return LastReference(method, null, typeFullName, memberName, store: true);
        }

        static int LastReference(MethodInfo method, MethodInfo expected, string typeFullName, string memberName, bool store)
        {
            byte[] il = method?.GetMethodBody()?.GetILAsByteArray();
            if (il == null)
            {
                return -1;
            }

            Module module = method.Module;
            int last = -1;
            for (int i = 0; i < il.Length - 4; i++)
            {
                byte op = il[i];
                if (store)
                {
                    if (op != 0x7D)
                    {
                        continue;
                    }
                }
                else if (op != 0x28 && op != 0x6F)
                {
                    continue;
                }

                int token = BitConverter.ToInt32(il, i + 1);
                try
                {
                    if (store)
                    {
                        FieldInfo resolved = module.ResolveField(token);
                        if (resolved != null && resolved.Name == memberName &&
                            resolved.DeclaringType != null && resolved.DeclaringType.FullName == typeFullName)
                        {
                            last = i;
                        }
                    }
                    else
                    {
                        MethodBase resolved = module.ResolveMethod(token);
                        if (resolved == null)
                        {
                            continue;
                        }

                        if (expected != null)
                        {
                            if (resolved.MetadataToken == expected.MetadataToken && resolved.Module == expected.Module)
                            {
                                last = i;
                            }
                        }
                        else if (resolved.Name == memberName &&
                            resolved.DeclaringType != null && resolved.DeclaringType.FullName == typeFullName)
                        {
                            last = i;
                        }
                    }
                }
                catch
                {
                }
            }

            return last;
        }
    }
}
