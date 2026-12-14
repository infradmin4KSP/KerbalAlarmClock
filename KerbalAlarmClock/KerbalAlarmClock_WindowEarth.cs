using KSP.Localization;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Linq;
using UnityEngine;
using KSP;
using KSPPluginFramework;

namespace KerbalAlarmClock
{
	public partial class KerbalAlarmClock
	{
		private Int32 intEarthAlarmButtonHeight = 0;
		private Boolean blnEarthTimeValid = true;

		// Height state: its own entry, not the Add window's; an invalid time shows one line instead of the add area
		private int EarthHeightKey()
		{
			return (int)KACAlarm.AlarmTypeEnum.EarthTime | ((int)KACWorkerGameState.CurrentGUIScene << 5) |
				((KACWorkerGameState.CurrentVessel != null ? 1 : 0) << 10) | ((blnEarthTimeValid ? 1 : 0) << 11) |
				(Math.Min(intEarthAlarmButtonHeight, 255) << 12);
		}

		private void NewEarthAlarm()
		{
			AddType = KACAlarm.AlarmTypeEnum.EarthTime;
			strAlarmName=Localizer.Format("#LOC_KAC_332");
			strAlarmNotes="";
			strAlarmEarthHour = DateTime.Now.AddHours(2).Hour.ToString();
			strAlarmEarthMin = DateTime.Now.Minute.ToString();
			//AddAction = KACAlarm.AlarmActionEnum.PauseGame;
            AddActions = new AlarmActions(AlarmActions.WarpEnum.PauseGame, AlarmActions.MessageEnum.Yes, false, false);
            ///AddActionPlaySound = ??
		}

		internal void FillEarthAlarmWindow(int WindowID)
		{
			GUILayout.BeginVertical();
            WindowLayout_CommonFields3(ref strAlarmName, ref blnAlarmAttachToVessel, ref AddActions, ref timeMargin, AddType);
			GUILayout.Label(Localizer.Format("#LOC_KAC_333"), KACResources.styleAddSectionHeadingNoWrap);
			GUILayout.BeginVertical(KACResources.styleAddFieldAreas);
			GUILayout.BeginHorizontal();
			GUILayout.Label(Localizer.Format("#LOC_KAC_334"),KACResources.styleAddHeadingNoWrap);
			GUILayout.FlexibleSpace();
			if (DrawTimeField(ref strAlarmEarthHour, "", 40, 0))
				if (strAlarmEarthHour.Length > 2)
					strAlarmEarthHour = strAlarmEarthHour.Substring(strAlarmEarthHour.Length - 2, 2);

			GUILayout.Label(":", KACResources.styleAlarmMessageTimeNoWrap, GUILayout.Width(3));
			//strAlarmEarthMin = GUILayout.TextField(strAlarmEarthMin, KACResources.styleAddField, GUILayout.Width(40));

			if (DrawTimeField(ref strAlarmEarthMin, "", 40, 0))
				if (strAlarmEarthMin.Length > 2)
					strAlarmEarthMin = strAlarmEarthMin.Substring(strAlarmEarthMin.Length-2, 2);

			GUILayout.EndHorizontal();
			GUILayout.EndVertical();

			try 
			{	        
				DateTime dteWorking;
				dteWorking=DateTime.ParseExact(strAlarmEarthHour + ":" + strAlarmEarthMin, "H:m", null);
				blnEarthTimeValid = true;
				TimeSpan tmAlarm = (dteWorking.TimeOfDay - DateTime.Now.TimeOfDay);
				if (tmAlarm.TotalSeconds < 0)
					tmAlarm = tmAlarm.Add(new TimeSpan(24, 0, 0));
                KSPTimeSpan TimeToAlarm = new KSPTimeSpan(tmAlarm.TotalSeconds);

				//Bit at the bottom to add an alarm
				int intLineHeight = 18;
				GUILayout.BeginHorizontal(KACResources.styleAddAlarmArea, GUILayout.ExpandHeight(false));
				GUILayout.BeginVertical(GUILayout.ExpandHeight(false));
				GUILayout.BeginHorizontal();
				GUILayout.Label(Localizer.Format("#LOC_KAC_200"), KACResources.styleAddHeadingNoWrap, GUILayout.Height(intLineHeight), GUILayout.Width(40), GUILayout.MaxWidth(40));
				GUILayout.Label(dteWorking.ToLongTimeString(), KACResources.styleContentEarthNoWrap, GUILayout.Height(intLineHeight));
				GUILayout.EndHorizontal();
				GUILayout.BeginHorizontal();
				GUILayout.Label(Localizer.Format("#LOC_KAC_202"), KACResources.styleAddHeadingNoWrap, GUILayout.Height(intLineHeight), GUILayout.Width(100), GUILayout.MaxWidth(100));
                GUILayout.Label(TimeToAlarm.ToStringStandard(TimeSpanStringFormatsEnum.DateTimeFormatLong), KACResources.styleContentEarthNoWrap, GUILayout.Height(intLineHeight));
				GUILayout.EndHorizontal();
				GUILayout.EndVertical();
				if (Event.current.type == EventType.Repaint)
					intEarthAlarmButtonHeight = Mathf.CeilToInt(GUILayoutUtility.GetLastRect().height);
				GUILayout.Space(10);
				if (GUILayout.Button(Localizer.Format("#LOC_KAC_203"), KACResources.styleButton, GUILayout.Width(90),
					intEarthAlarmButtonHeight > 0 ? GUILayout.Height(intEarthAlarmButtonHeight) : GUILayout.ExpandHeight(false)))
				{
					alarms.Add(new KACAlarm(null,strAlarmName,strAlarmNotes, EarthTimeEncode(DateTime.Now + tmAlarm), 0, KACAlarm.AlarmTypeEnum.EarthTime, AddActions));
					//settings.SaveAlarms();
					_ShowEarthAlarm = false;
				}
				GUILayout.EndHorizontal();
			}
			catch (Exception)
			{
				blnEarthTimeValid = false;
				GUILayout.Label(Localizer.Format("#LOC_KAC_336"), GUILayout.ExpandWidth(true));
			}
			Rect rectEarthContentEnd = GUILayoutUtility.GetRect(0, 1);
			if (Event.current.type == EventType.Repaint)
			{
				intAddWindowHeightLatch = Math.Max(intAddWindowMinimumHeight, KACWindowHeights.Measure(rectEarthContentEnd));
				addHeights.Store(intAddWindowHeightLatch);
			}
			GUILayout.EndVertical();
			SetTooltipText();
		}


		private DateTime EarthTimeRoot = new DateTime(2013, 1, 1);

		internal Double EarthTimeEncode(DateTime Input)
		{
			Double dblReturn;
			dblReturn = (Input - EarthTimeRoot).TotalSeconds;
			return dblReturn;
		}

		internal DateTime EarthTimeDecode(Double Input)
		{
			DateTime dteReturn;
			dteReturn = EarthTimeRoot.AddSeconds(Input);
			return dteReturn;
		}
	}
}
