using KSP.Localization;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

using KSP;
using UnityEngine;

using KSPPluginFramework;

namespace KerbalAlarmClock.Windows
{
    class ConfirmAlarmDelete
    {

        internal Int32 windowID;
        internal Rect windowRect;
        internal Boolean Visible;

        internal KACAlarm AlarmToConfirm;

        internal void InitWindow()
        {
            windowID = UnityEngine.Random.Range(1000, 2000000) + KerbalAlarmClock._AssemblyName.GetHashCode();
            windowRect = new Rect(0, 0, 400, 200);
            Visible = false;
        }
        internal void FillWindow(Int32 windowID)
        {
            GUILayout.BeginVertical();
            GUILayout.Label(Localizer.Format("#LOC_KAC_586"), GUILayout.ExpandWidth(true));
            GUILayout.Label(AlarmToConfirm.Name, KACResources.styleLabelNoWrapClip, GUILayout.MinWidth(0), GUILayout.ExpandWidth(true));
            GUILayout.Label(AlarmToConfirm.Remaining.ToStringStandard(TimeSpanStringFormatsEnum.IntervalLongTrimYears), KACResources.styleLabelNoWrap);
            
            GUILayout.BeginHorizontal();
            GUILayout.FlexibleSpace();
            if (GUILayout.Button(Localizer.Format("#LOC_KAC_587"))) {
                Visible = false;
            }
            if (GUILayout.Button(new GUIContent(Localizer.Format("#LOC_KAC_528"), KACResources.btnRedCross))) {
                Visible = false;
                KerbalAlarmClock.alarms.Remove(AlarmToConfirm);
            }
            GUILayout.EndHorizontal();

            GUILayout.EndVertical();
        }

    }
}
