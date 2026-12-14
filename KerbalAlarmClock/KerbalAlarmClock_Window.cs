using ClickThroughFix;
using KSP.Localization;
using KSPPluginFramework;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

namespace KerbalAlarmClock
{
    public partial class KerbalAlarmClock
    {
        #region OnGUI Stuff
        System.Random rnd = new System.Random();
        //public void SetupDrawStuff()
        //{
        //    GUI.skin = HighLogic.Skin;
        //    if (KACResources.styleWindow == null)
        //    {
        //        KACResources.SetStyles();
        //        //styleWindow = new GUIStyle(GUI.skin.window);
        //    }
        //}

        #region Tooltip Work
        //Tooltip variables
        //Store the tooltip text from throughout the code
        String strToolTipText = "";
        String strLastTooltipText = "";
        //is it displayed and where
        Boolean blnToolTipDisplayed = false;
        Rect rectToolTipPosition;
        Int32 intTooltipVertOffset = 12;
        Int32 intTooltipMaxWidth = 250;
        //timer so it only displays for a preriod of time
        float fltTooltipTime = 0f;

        private void DrawToolTip()
        {
            //reset display time if text changed
            if (strToolTipText != strLastTooltipText)
                fltTooltipTime = Time.unscaledTime + settings.MaxToolTipTimeFloat;
            if (strToolTipText != "" && (Time.unscaledTime <= fltTooltipTime))
            {
                GUIContent contTooltip = new GUIContent(strToolTipText);
                if (!blnToolTipDisplayed || (strToolTipText != strLastTooltipText))
                {
                    //Calc the size of the Tooltip
                    rectToolTipPosition = new Rect(MousePosScaled.x, MousePosScaled.y + intTooltipVertOffset, 0, 0);
                    float minwidth, maxwidth;
                    KACResources.styleTooltipStyle.CalcMinMaxWidth(contTooltip, out minwidth, out maxwidth); // figure out how wide one line would be
                    Single fltPadding = KACResources.styleTooltipStyle.padding.horizontal;
                    Single fltMaxTextWidth = (intTooltipMaxWidth - fltPadding - 2) / 1.05f;
                    Single fltTextWidth = Math.Min(maxwidth - fltPadding, fltMaxTextWidth);
                    rectToolTipPosition.width = fltPadding + fltTextWidth * 1.05f + 2; //then work out the height with a max width
                    if (maxwidth - fltPadding <= fltMaxTextWidth && strToolTipText.IndexOf('\n') < 0 && strToolTipText.IndexOf('\r') < 0)
                        rectToolTipPosition.height = KACResources.styleTooltipStyle.CalcSize(contTooltip).y;
                    else
                        rectToolTipPosition.height = KACResources.styleTooltipStyle.CalcHeight(contTooltip, fltPadding + fltTextWidth); // here's the result
                    //Make sure its not off the right of the screen
                    Single screenWidth = KACUIScale.ScreenSize.x;
                    if (rectToolTipPosition.x + rectToolTipPosition.width > screenWidth) rectToolTipPosition.x = screenWidth - rectToolTipPosition.width;
                }
                //Draw the Tooltip
                GUI.Label(rectToolTipPosition, contTooltip, KACResources.styleTooltipStyle);
                //On top of everything
                GUI.depth = 0;

                //reset the flags
                blnToolTipDisplayed = true;
            }
            else
            {
                //clear the flags
                blnToolTipDisplayed = false;
            }
            strLastTooltipText = strToolTipText;
        }

        internal void SetTooltipText()
        {
            if (Event.current.type == EventType.Repaint)
                strToolTipText = GUI.tooltip;
        }
        #endregion

        #region Stuff to get icon and windows by scene
        public Boolean IconShowByActiveScene
        {
            get
            {
                switch (HighLogic.LoadedScene)
                {
                    case GameScenes.SPACECENTER: return settings.IconShow_SpaceCenter;
                    case GameScenes.TRACKSTATION: return settings.IconShow_TrackingStation;
                    case GameScenes.EDITOR:
                        if (isEditorVAB)
                            return settings.IconShow_EditorVAB;
                        else
                            return settings.IconShow_EditorSPH;
                    default: return true;
                }
            }
            set
            {
                switch (HighLogic.LoadedScene)
                {
                    case GameScenes.SPACECENTER: settings.IconShow_SpaceCenter = value; break;
                    case GameScenes.TRACKSTATION: settings.IconShow_TrackingStation = value; break;
                    case GameScenes.EDITOR:
                        if (isEditorVAB)
                            settings.IconShow_EditorVAB = value;
                        else
                            settings.IconShow_EditorSPH = value;
                        break;
                    default:
                        //Settings.WindowVisible = value; 
                        break;
                }
            }
        }

        public Rect IconPosByActiveScene
        {
            get
            {
                switch (HighLogic.LoadedScene)
                {
                    case GameScenes.SPACECENTER: return settings.IconPos_SpaceCenter;
                    case GameScenes.TRACKSTATION: return settings.IconPos_TrackingStation;
                    case GameScenes.EDITOR:
                        if (isEditorVAB)
                            return settings.IconPos_EditorVAB;
                        else
                            return settings.IconPos_EditorSPH;
                    default: return settings.IconPos;
                }
            }
            set
            {
                switch (HighLogic.LoadedScene)
                {
                    case GameScenes.SPACECENTER: settings.IconPos_SpaceCenter = value; break;
                    case GameScenes.TRACKSTATION: settings.IconPos_TrackingStation = value; break;
                    case GameScenes.EDITOR:
                        if (isEditorVAB)
                            settings.IconPos_EditorVAB = value;
                        else
                            settings.IconPos_EditorSPH = value;
                        break;
                    default: settings.IconPos = value; break;
                }
            }
        }

        internal static Boolean isEditorVAB
        {
            get
            {
                try
                {
                    return ((EditorLogic.VesselRotation * Vector3d.up) == Vector3.up);
                }
                catch (Exception)
                {
                    return true;
                }
            }
        }


        public Boolean WindowVisibleByActiveScene
        {
            get
            {
                //switch (KACWorkerGameState.CurrentGUIScene)
                switch (HighLogic.LoadedScene)
                {
                    case GameScenes.SPACECENTER: return settings.WindowVisible_SpaceCenter;
                    case GameScenes.TRACKSTATION: return settings.WindowVisible_TrackingStation;
                    case GameScenes.EDITOR:
                        if (isEditorVAB)
                            return settings.WindowVisible_EditorVAB;
                        else
                            return settings.WindowVisible_EditorSPH;
                    default: return settings.WindowVisible;
                }
            }
            set
            {
                switch (HighLogic.LoadedScene)
                {
                    case GameScenes.SPACECENTER: settings.WindowVisible_SpaceCenter = value; break;
                    case GameScenes.TRACKSTATION: settings.WindowVisible_TrackingStation = value; break;
                    case GameScenes.EDITOR:
                        if (isEditorVAB)
                            settings.WindowVisible_EditorVAB = value;
                        else
                            settings.WindowVisible_EditorSPH = value;
                        break;
                    default: settings.WindowVisible = value; break;
                }
            }
        }

        public Boolean WindowMinimizedByActiveScene
        {
            get
            {
                switch (HighLogic.LoadedScene)
                {
                    case GameScenes.SPACECENTER: return settings.WindowMinimized_SpaceCenter;
                    case GameScenes.TRACKSTATION: return settings.WindowMinimized_TrackingStation;
                    case GameScenes.EDITOR:
                        if (isEditorVAB)
                            return settings.WindowMinimized_EditorVAB;
                        else
                            return settings.WindowMinimized_EditorSPH;
                    default: return settings.WindowMinimized;
                }
            }
            set
            {
                switch (HighLogic.LoadedScene)
                {
                    case GameScenes.SPACECENTER: settings.WindowMinimized_SpaceCenter = value; break;
                    case GameScenes.TRACKSTATION: settings.WindowMinimized_TrackingStation = value; break;
                    case GameScenes.EDITOR:
                        if (isEditorVAB)
                            settings.WindowMinimized_EditorVAB = value;
                        else
                            settings.WindowMinimized_EditorSPH = value;
                        break;
                    default: settings.WindowMinimized = value; break;
                }
            }
        }

        public Rect WindowPosByActiveScene
        {
            get
            {
                switch (HighLogic.LoadedScene)
                {
                    case GameScenes.SPACECENTER: return settings.WindowPos_SpaceCenter;
                    case GameScenes.TRACKSTATION: return settings.WindowPos_TrackingStation;
                    case GameScenes.EDITOR:
                        if (isEditorVAB)
                            return settings.WindowPos_EditorVAB;
                        else
                            return settings.WindowPos_EditorSPH;
                    default: return settings.WindowPos;
                }
            }
            set
            {
                switch (HighLogic.LoadedScene)
                {
                    case GameScenes.SPACECENTER: settings.WindowPos_SpaceCenter = value; break;
                    case GameScenes.TRACKSTATION: settings.WindowPos_TrackingStation = value; break;
                    case GameScenes.EDITOR:
                        if (isEditorVAB)
                            settings.WindowPos_EditorVAB = value;
                        else
                            settings.WindowPos_EditorSPH = value;
                        break;
                    default: settings.WindowPos = value; break;
                }
            }
        }
        #endregion

        #region NO_NAME
        private Boolean blnIconFittedToScreen = false;

        /// <summary>
        /// Draw the icon on the screen
        /// </summary>
        internal void DrawIcons()
        {
            if (!blnIconFittedToScreen)
            {
                blnIconFittedToScreen = true;
                Vector2 screenSize = KACUIScale.ScreenSize;
                Rect iconPos = IconPosByActiveScene;
                Single iconX = Mathf.Clamp(iconPos.x, 0, Mathf.Floor(screenSize.x - 32));
                Single iconY = Mathf.Clamp(iconPos.y, 0, Mathf.Floor(screenSize.y - 32));
                if (iconX != iconPos.x || iconY != iconPos.y)
                {
                    IconPosByActiveScene = new Rect(iconX, iconY, iconPos.width, iconPos.height);
                    settings.Save();
                }
            }
            if (!KACToolbarAPI.buttonVisibility)
                return;
            //if (!settings.UseBlizzyToolbarIfAvailable || btnToolbarKAC == null)
            if (settings.ButtonStyleToDisplay == Settings.ButtonStyleEnum.Basic)
            {
                Texture2D iconToShow;
                //Replace this with workerstate object that can test for pause and catch errors - is it doing this in flight mode??
                if (!(KACWorkerGameState.CurrentGUIScene == GameScenes.FLIGHT) || (!KACWorkerGameState.PauseMenuOpen && !KACWorkerGameState.FlightResultsDialogOpen))
                {
                    if (FlightDriver.Pause)
                    {
                        iconToShow = KACResources.GetPauseIcon();
                    }
                    else if (KACWorkerGameState.CurrentlyUnderWarpInfluence)
                    {
                        iconToShow = KACResources.GetWarpIcon();
                    }
                    else
                    {
                        if (alarms.ActiveEnabledFutureAlarms(HighLogic.CurrentGame.Title))
                        {
                            if (WindowVisibleByActiveScene)
                                iconToShow = KACResources.iconAlarmShow;
                            else
                                iconToShow = KACResources.iconAlarm;
                        }
                        else
                        {
                            if (WindowVisibleByActiveScene)
                                iconToShow = KACResources.iconNormShow;
                            else
                                iconToShow = KACResources.iconNorm;
                        }
                    }

                    //draw the icon button
                    if (IconShowByActiveScene)
                    {
                        if (GUI.Button(IconPosByActiveScene, new GUIContent(iconToShow, "KAC"), KACResources.styleIconStyle))
                        {
                            //switch (KACWorkerGameState.CurrentGUIScene)
                            //{
                            //    case GameScenes.SPACECENTER: Settings.WindowVisible_SpaceCenter = !Settings.WindowVisible_SpaceCenter; break;
                            //    case GameScenes.TRACKSTATION: Settings.WindowVisible_TrackingStation = !Settings.WindowVisible_TrackingStation;break;
                            //    default: Settings.WindowVisible = !Settings.WindowVisible;break;
                            //}
                            WindowVisibleByActiveScene = !WindowVisibleByActiveScene;
                            settings.Save();
                        }
                        //GUI.Label(new Rect(152,32,200,20), GUI.tooltip,KACResources.styleTooltipStyle);
                    }
                }
            }
            else
            {
                if (btnToolbarControl == null)
                {
                    //MonoBehaviourExtended.LogFormatted("DrawIcons,  btlToolbarControl is null");
                    return;
                }
                //Do for Blizzy's Toolbar
                String TexturePath = "";
                String BigTexturePath = "";
                if (!(KACWorkerGameState.CurrentGUIScene == GameScenes.FLIGHT) || (!KACWorkerGameState.PauseMenuOpen && !KACWorkerGameState.FlightResultsDialogOpen))
                {
                    if (FlightDriver.Pause)
                    {
                        TexturePath = KACResources.GetPauseIconTexturePath();
                        BigTexturePath = KACResources.GetPauseIconTexturePath(true);
                    }
                    else if (KACWorkerGameState.CurrentlyUnderWarpInfluence)
                    {
                        TexturePath = KACResources.GetWarpIconTexturePath();
                        BigTexturePath = KACResources.GetWarpIconTexturePath(true);
                    }
                    else
                    {
                        if (alarms.ActiveEnabledFutureAlarms(HighLogic.CurrentGame.Title))
                        {
                            if (WindowVisibleByActiveScene)
                            {
                                TexturePath = KACUtils.PathToolbarTexturePath + "/KACIcon-AlarmShow";
                                BigTexturePath = KACUtils.PathToolbarTexturePath + "/KACIconBig-AlarmShow";
                            }
                            else
                            {
                                TexturePath = KACUtils.PathToolbarTexturePath + "/KACIcon-Alarm";
                                BigTexturePath = KACUtils.PathToolbarTexturePath + "/KACIconBig-Alarm";
                            }
                        }
                        else
                        {
                            if (WindowVisibleByActiveScene)
                            {
                                TexturePath = KACUtils.PathToolbarTexturePath + "/KACIcon-NormShow";
                                BigTexturePath = KACUtils.PathToolbarTexturePath + "/KACIconBig-NormShow";
                            }
                            else
                            {
                                TexturePath = KACUtils.PathToolbarTexturePath + "/KACIcon-Norm";
                                BigTexturePath = KACUtils.PathToolbarTexturePath + "/KACIconBig-Norm";
                            }
                        }
                    }
                    if (btnToolbarControl == null)
                        LogFormatted("btnToolbarControl is null");
                    else
                        btnToolbarControl.SetTexture(BigTexturePath, TexturePath);
                }
            }
        }
        #endregion

        //Basic setup of draw stuff
        internal static Int32 _WindowMainID = 0;

        //is the add pane visible
        private Boolean _ShowAddPane = false;
        private Boolean _ShowAddPaneOnLeft = false;
        private static Int32 _WindowAddID = 0;
        private static Rect _WindowAddRect;

        //is the add pane messages pane visible
        private Boolean _ShowAddMessages = false;
        private static Int32 _WindowAddMessagesID = 0;
        private static Rect _WindowAddMessagesRect;

        //Settings Window
        private Boolean _ShowSettings = false;
        private Boolean _ShowShowSettingsOnLeft = false;
        private static Int32 _WindowSettingsID = 0;
        private static Rect _WindowSettingsRect;

        //Edit Window
        private Boolean _ShowEditPane = false;
        private Boolean _ShowEditPaneOnLeft = false;
        private static Int32 _WindowEditID = 0;
        private static Rect _WindowEditRect;

        //Earth Alarm Window
        private Boolean _ShowEarthAlarm = false;
        private Boolean _ShowEarthAlarmOnLeft = false;
        private static Int32 _WindowEarthAlarmID = 0;
        private static Rect _WindowEarthAlarmRect;

        //Earth Alarm Window
        private Boolean _ShowBackupFailedMessage = false;
        private DateTime _ShowBackupFailedMessageAt = DateTime.Now;
        private Int32 _ShowBackupFailedMessageForSecs = 10;
        private static Int32 _WindowBackupFailedID = 0;
        private static Rect _WindowBackupFailedRect;

        private Boolean _ShowQuickAdd = false;
        private Boolean _ShowQuickAddOnLeft = false;
        private static Int32 _WindowQuickAddID = 0;
        private static Rect _WindowQuickAddRect;
        private static Windows.ConfirmAlarmDelete winConfirmAlarmDelete = new Windows.ConfirmAlarmDelete();
        private Boolean _ShowConfirmAlarmDeleteOnLeft = false;

        //Window Size Constants
        private Int32 intMainWindowMinHeight = 110;
        private Int32 intMainWindowBaseHeight = 111;
        private Int32 intMainWindowAlarmListItemHeight = 26;
        private Int32 intMainWindowAlarmListScrollPad = 3;
        private Int32 intMainWindowEarthTimeHeight = 25;
        private Int32 intPaneWindowWidth = 380;
        private Int32 intSettingsPaneWindowWidth = 420;
        private const Int32 intAddWindowMinimumHeight = 215;
        private Int32 intAddWindowHeightLatch = 0;
        private Int32 intAddMessagesWindowHeightLatch = 0;
        private Int32 AddWindowHeight;
        private Int32 QuickWindowHeight = 28;
        private Int32 intMainWindowHeightLatch = 0;
        private Int32 intAlarmListHeightLatch = 0;
        private Int32 intAlarmListCapHeightLatch = 0;
        private Int32 intAlarmListHeightPad = 6;
        private static readonly KACWindowHeights mainHeights = new KACWindowHeights();
        private static readonly KACWindowHeights settingsHeights = new KACWindowHeights();
        private static readonly KACWindowHeights addHeights = new KACWindowHeights();

        private Int32 SumAlarmLineHeightExtra(List<KACAlarm> listToSum, Int32 maxItems = Int32.MaxValue)
        {
            Int32 intReturn = 0;
            Int32 intCount = 0;
            foreach (KACAlarm tmpAlarm in listToSum)
            {
                if (intCount >= maxItems)
                    break;
                intReturn += tmpAlarm.AlarmLineHeightExtra;
                intCount++;
            }
            return intReturn;
        }

        internal void DrawWindows()
        {
            KACWindowHeights.CheckScaleAndSkin(KACUIScale.Value, (int)settings.SelectedSkin);
            if (blnIconPosUnsaved && !_ShowSettings)
            {
                settings.Save();
                blnIconPosUnsaved = false;
            }
            var size = GUI.skin.label.CalcSize(new GUIContent("X"));
            intMainWindowAlarmListItemHeight = Mathf.RoundToInt(size.y) + Mathf.RoundToInt((GUI.skin.label.padding.top + GUI.skin.label.padding.bottom));
            //Debug.Log("[KerbalAlarmClock] a: " + size.ToString() + ", intMainWindowAlarmListItemHeight: " + intMainWindowAlarmListItemHeight);
#if DEBUG
            if (_ShowDebugPane)
                _WindowDebugRect = ClickThruBlocker.GUILayoutWindow(_WindowDebugID, _WindowDebugRect, FillDebugWindow, Localizer.Format("#LOC_KAC_27"));
#endif
            //set initial values for rect from old ones - ignore old width
            Rect MainWindowPos = new Rect(WindowPosByActiveScene.x, WindowPosByActiveScene.y, WindowPosByActiveScene.width, WindowPosByActiveScene.height);

            mainHeights.Enter(MainHeightKey(), ref intMainWindowHeightLatch);
            if (intMainWindowHeightLatch == 0)
            {
                //Min or normal window
                if (WindowMinimizedByActiveScene)
                {
                    MainWindowPos.height = intMainWindowMinHeight + 1;
                }
                else
                {
                    MainWindowPos.height = intMainWindowBaseHeight;
                    //Work out the number of alarms and therefore the height of the window
                    if (alarmsDisplayed.Count > 1)
                    {
                        //if (alarms.Count<2)
                        //    MainWindowPos.height = intMainWindowBaseHeight;
                        //else 
                        if (alarmsDisplayed.Count < settings.AlarmListMaxAlarmsInt)
                        {
                            MainWindowPos.height = intMainWindowBaseHeight + ((alarmsDisplayed.Count - 1) * intMainWindowAlarmListItemHeight) + SumAlarmLineHeightExtra(alarmsDisplayed);
                            //Debug.Log("[KerbalAlarmClock] a: " + size.ToString() + ", intMainWindowAlarmListItemHeight: " + intMainWindowAlarmListItemHeight +
                            //    ", MainWindowPos.height: " + MainWindowPos.height);
                        }
                        else
                        {
                            //this is scrolling
                            MainWindowPos.height = (intMainWindowBaseHeight - 0) + ((settings.AlarmListMaxAlarmsInt - 1) * intMainWindowAlarmListItemHeight) +
                                SumAlarmLineHeightExtra(alarmsDisplayed, settings.AlarmListMaxAlarmsInt) + intMainWindowAlarmListScrollPad;
                        }
                    }
                    else MainWindowPos.height = intMainWindowBaseHeight;
                }
                if (KerbalAlarmClock.settings.SelectedSkin != Settings.DisplaySkin.Default)
                    MainWindowPos.height -= 8;
                if (settings.ShowEarthTime)
                    MainWindowPos.height += intMainWindowEarthTimeHeight;
            }
            //Dynamic height: latch wins (measured content, scale-proof); model = first-frame default
            MainWindowPos.height = intMainWindowHeightLatch > 0 ? intMainWindowHeightLatch : MainWindowPos.height;
            MainWindowPos = MainWindowPos.ClampToScreen(new RectOffset(0, 0, -25, 0), KACUIScale.Value);

            //Now show the window
            WindowPosByActiveScene = ClickThruBlocker.GUILayoutWindow(_WindowMainID, MainWindowPos, FillWindow, Localizer.Format("#LOC_KAC_28") + " " + settings.Version, KACResources.styleWindow);

            if (winConfirmAlarmDelete.Visible)
            {
                //winConfirmAlarmDelete.windowRect = new Rect(MainWindowPos.x + MainWindowPos.width,MainWindowPos.y,300,140);
                //if(settings.WindowChildPosBelow)
                //    winConfirmAlarmDelete.windowRect = new Rect(MainWindowPos.x,MainWindowPos.y + MainWindowPos.height,MainWindowPos.width,140);

                winConfirmAlarmDelete.windowRect = GetChildWindowRect(WindowPosByActiveScene, 300, settings.SelectedSkin == Settings.DisplaySkin.Default ? 135 : 121, ref _ShowConfirmAlarmDeleteOnLeft, settings.WindowChildPosBelow);
                ClickThruBlocker.GUILayoutWindow(winConfirmAlarmDelete.windowID, winConfirmAlarmDelete.windowRect, winConfirmAlarmDelete.FillWindow, Localizer.Format("#LOC_KAC_29"), KACResources.styleWindow);
            }
            //Do we have anything to show in the right pane
            if (!_ShowAddPane && !_ShowEarthAlarm)
                intAddWindowHeightLatch = 0;
            if (!_ShowAddMessages)
                intAddMessagesWindowHeightLatch = 0;
            if (!_ShowEditPane)
                intAlarmEditHeight = 0;
            if (_ShowSettings)
            {
                settingsHeights.Enter(SettingsHeightKey(), ref intSettingsHeightLatch);
                if (intSettingsHeightLatch == 0)
                    intSettingsHeight = SettingsHeightModel();
                _WindowSettingsRect = ClickThruBlocker.GUILayoutWindow(_WindowSettingsID, GetChildWindowRect(WindowPosByActiveScene, intSettingsPaneWindowWidth,
                    intSettingsHeightLatch > 0 ? intSettingsHeightLatch : intSettingsHeight, ref _ShowShowSettingsOnLeft, settings.WindowChildPosBelow), FillSettingsWindow, Localizer.Format("#LOC_KAC_30"), KACResources.styleWindow);
            }
            else if (_ShowAddPane)
            {
                if (AddType == KACAlarm.AlarmTypeEnum.Maneuver)
                    intAddFutureManeuverNodeIndex = FindFutureManeuverNodeIndex();
                if (AddType == KACAlarm.AlarmTypeEnum.AscendingNode || AddType == KACAlarm.AlarmTypeEnum.DescendingNode || AddType == KACAlarm.AlarmTypeEnum.LaunchRendevous)
                    blnAddNodesTargetCompatible = CheckAddNodesTargetCompatibility();
                addHeights.Enter(AddHeightKey(), ref intAddWindowHeightLatch);
                AddWindowHeight = Math.Max(intAddWindowMinimumHeight, intAddWindowHeightLatch);

                _WindowAddRect = ClickThruBlocker.GUILayoutWindow(_WindowAddID, GetChildWindowRect(WindowPosByActiveScene, Settings.MinimumWindowWidth,
                    AddWindowHeight, ref _ShowAddPaneOnLeft, settings.WindowChildPosBelow), FillAddWindow, Localizer.Format("#LOC_KAC_31"), KACResources.styleWindow);

                if (_ShowAddMessages)
                    _WindowAddMessagesRect = ClickThruBlocker.GUILayoutWindow(_WindowAddMessagesID, GetAddMessagesWindowRect(_WindowAddRect), FillAddMessagesWindow, "", KACResources.styleWindow);
            }
            else if (_ShowEarthAlarm)
            {
                addHeights.Enter(EarthHeightKey(), ref intAddWindowHeightLatch);
                Int32 earthWindowHeight = Math.Max(intAddWindowMinimumHeight, intAddWindowHeightLatch);
                _WindowEarthAlarmRect = ClickThruBlocker.GUILayoutWindow(_WindowEarthAlarmID, GetChildWindowRect(WindowPosByActiveScene, Settings.MinimumWindowWidth,
                    earthWindowHeight, ref _ShowEarthAlarmOnLeft, settings.WindowChildPosBelow, true), FillEarthAlarmWindow, Localizer.Format("#LOC_KAC_32"), KACResources.styleWindow);
                if (_ShowAddMessages)
                    _WindowAddMessagesRect = ClickThruBlocker.GUILayoutWindow(_WindowAddMessagesID, GetAddMessagesWindowRect(_WindowEarthAlarmRect), FillAddMessagesWindow, "", KACResources.styleWindow);
            }
            else if (_ShowEditPane)
            {
                if (intAlarmEditHeight == 0)
                    intAlarmEditHeight = settings.SelectedSkin == Settings.DisplaySkin.Default ? (alarmEdit.Remaining.UT > 0 ? 227 : 164) : (alarmEdit.Remaining.UT > 0 ? 217 : 142);
                _WindowEditRect = ClickThruBlocker.GUILayoutWindow(_WindowEditID, GetChildWindowRect(WindowPosByActiveScene, intPaneWindowWidth,
                    intAlarmEditHeight, ref _ShowEditPaneOnLeft, settings.WindowChildPosBelow), FillEditWindow, Localizer.Format("#LOC_KAC_33"), KACResources.styleWindow);
            }
            else if (_ShowQuickAdd)
            {
                _WindowQuickAddRect = ClickThruBlocker.GUILayoutWindow(_WindowQuickAddID, GetChildWindowRect(WindowPosByActiveScene, 300,
                    QuickWindowHeight, ref _ShowQuickAddOnLeft, settings.WindowChildPosBelow), FillQuickWindow, Localizer.Format("#LOC_KAC_34"), KACResources.styleWindow);
            }

            if (_ShowBackupFailedMessage)
            {
                _WindowBackupFailedRect = ClickThruBlocker.GUILayoutWindow(_WindowBackupFailedID, _WindowBackupFailedRect, FillBackupFailedWindow, Localizer.Format("#LOC_KAC_35"), KACResources.styleWindow);
                _WindowBackupFailedRect = _WindowBackupFailedRect.ClampToScreen(new RectOffset(0, 0, 0, 0), KACUIScale.Value);
                if (DateTime.Now.Subtract(_ShowBackupFailedMessageAt).TotalSeconds > _ShowBackupFailedMessageForSecs)
                    ResetBackupFailedWindow();
            }

            //Set DDL Window Positions
            SetDDLWindowPositions();

            if (settings.ShowTooltips)
                DrawToolTip();
        }

        /// <summary>
        /// Places the window on the left or right of the parent depending on the parents screen position
        /// </summary>
        /// <param name="rectParent">parent rect returned this frame</param>
        /// <param name="width">width of child</param>
        /// <param name="height">height of child</param>
        /// <param name="ShowingOnLeft">Is it currently on the left?</param>
        /// <param name="alignBottom">beside the parent: bottom edges level, unless the child is taller than the parent</param>
        /// <returns></returns>
        internal static Rect GetChildWindowRect(Rect rectParent, Single width, Single height, ref Boolean ShowingOnLeft, Boolean ShowBelow, bool alignBottom = false)
        {
            float top = rectParent.y;
            if (alignBottom && height <= rectParent.height)
                top = rectParent.y + rectParent.height - height;

            //Default Rect
            Rect rectReturn = new Rect(rectParent.x + rectParent.width, top, width, height);

            if (!ShowBelow)
            {

                //Is it on the right and going out of screen
                //Go left only when it fits there; with no room on either side the window stays on the right
                //instead of switching sides on every GUI event
                if (!ShowingOnLeft && ((rectParent.x + rectParent.width + width) > KACUIScale.ScreenSize.x) && ((rectParent.x - width) >= 0))
                {
                    //toggle side
                    ShowingOnLeft = true;
                }
                else if (ShowingOnLeft && ((rectParent.x - width) < 0))
                {
                    //or on the left going going out then toggle side
                    ShowingOnLeft = false;
                }
                //if its on the left then change the left value
                if (ShowingOnLeft)
                    rectReturn.x = rectParent.x - width;
                //    LeftEdge = WindowPosByActiveScene.x - intPaneWindowWidth;)
            }
            else
            {
                rectReturn = new Rect(rectParent.x, rectParent.y + rectParent.height, Math.Max(rectParent.width, width), height);
            }
            return rectReturn;
        }

        private Rect GetAddMessagesWindowRect(Rect owner)
        {
            int messagesWindowHeight = Math.Max(Mathf.CeilToInt(owner.height), intAddMessagesWindowHeightLatch);
            return new Rect(owner.x + owner.width, owner.y, 200, messagesWindowHeight);
        }

        Boolean blnFilterToVessel = false;
        Boolean blnShowFilterToVessel = false;


        private Single audioIndicatorPulseTime = 0.5f;
        private Single audioIndicatorStartTime = 0;

        private Single audioIndicatorValue = 0f;
        private Boolean audioIndicatorFadeIn = true;
        private Single audioIndicatorStart, audioIndicatorEnd;
        //Now the layout
        internal void FillWindow(Int32 intWindowID)
        {
            try { GUILayout.BeginVertical(); }
            catch (Exception) { LogFormatted("FillWindow: GUILayout not ready yet"); return; }

            //Audio Indicator
            if (audioController.isPlaying)
            {
                //Are we starting the pulsing?
                if (audioIndicatorStartTime == 0)
                    audioIndicatorStartTime = Time.time;

                //Have we gotten close to the limit and need to reverse direction and reset the start time
                if (Math.Abs(audioIndicatorEnd - audioIndicatorValue) < 0.001)
                {
                    audioIndicatorFadeIn = !audioIndicatorFadeIn;
                    audioIndicatorStartTime = Time.time;
                }

                //Set the Start and end valued
                audioIndicatorEnd = 1f; audioIndicatorStart = 0f;
                if (!audioIndicatorFadeIn)
                {
                    audioIndicatorEnd = 0f;
                    audioIndicatorStart = 1f;
                }

                //Work out the new value - Lerping over time between 0 and 1
                audioIndicatorValue = Mathf.Lerp(audioIndicatorStart, audioIndicatorEnd, Mathf.Clamp01((Time.time - audioIndicatorStartTime) / audioIndicatorPulseTime));
                //Change the GUI draw color
                GUI.color = new Color(1, 1, 1, audioIndicatorValue);
                if (GUI.Button(new Rect(-1, 3, 28, 16), new GUIContent(KACResources.btnActionSound, "Click to stop sound."), GUIStyle.none))
                    audioController.Stop();
                //Change it back to normal
                GUI.color = new Color(1, 1, 1, 1);
            }
            else if (audioIndicatorStartTime != 0)
            {
                //if the sound is not playing and the start time is set - then reset it for next time
                audioIndicatorStartTime = 0;
            }

            //Heading Part
            GUILayout.BeginHorizontal();
            GUILayout.Label(Localizer.Format("#LOC_KAC_36"), KACResources.styleHeadingNoWrap, GUILayout.Width(65));
            GUILayout.FlexibleSpace();

            if (TimeWarp.fetch != null)
            {
                KACAlarm aNext = null;
                Double dblUT = Planetarium.GetUniversalTime();
                foreach (KACAlarm a in alarms)
                {
                    if (!a.Actioned && a.AlarmTimeUT > dblUT && (aNext == null || a.AlarmTimeUT < aNext.AlarmTimeUT))
                        aNext = a;
                }
                GUI.enabled = (TimeWarp.fetch.current_rate_index == 0 && aNext != null);
                if (GUILayout.Button(new GUIContent(KACResources.btnWarpNext, Localizer.Format("#LOC_KAC_592")), KACResources.styleHeader22Button))
                    TimeWarp.SetRate(5, false);
                GUI.enabled = true;
            }

            if (blnShowFilterToVessel)
            {
                if (DrawToggle(ref blnFilterToVessel, new GUIContent(KACResources.btnRocket, Localizer.Format("#LOC_KAC_37")), KACResources.styleHeader22Button))
                {

                }
            }

            if (settings.AlarmAddContractAutoOffered != Settings.AutoContractBehaviorEnum.None ||
                settings.AlarmAddContractAutoActive != Settings.AutoContractBehaviorEnum.None)
            {
                String ContractTip = Localizer.Format("#LOC_KAC_38") + "\n";
                if (settings.AlarmAddContractAutoOffered == Settings.AutoContractBehaviorEnum.Next)
                    ContractTip += Localizer.Format("#LOC_KAC_39");
                else if (settings.AlarmAddContractAutoOffered == Settings.AutoContractBehaviorEnum.All)
                    ContractTip += Localizer.Format("#LOC_KAC_40");

                if (settings.AlarmAddContractAutoActive == Settings.AutoContractBehaviorEnum.Next)
                    ContractTip += (ContractTip.Contains("\r\n") ? " and " : "") + Localizer.Format("#LOC_KAC_41");
                else if (settings.AlarmAddContractAutoActive == Settings.AutoContractBehaviorEnum.All)
                    ContractTip += (ContractTip.Contains("\r\n") ? " and " : "") + Localizer.Format("#LOC_KAC_42");

                GUIContent XferIcon = new GUIContent(KACResources.iconContract, ContractTip);
                GUILayout.Label(XferIcon, KACResources.styleFlagIcon);
            }

            if (settings.AlarmNodeRecalc)
            {
                GUIContent XferIcon = new GUIContent(KACResources.iconAp, Localizer.Format("#LOC_KAC_43"));
                GUILayout.Label(XferIcon, KACResources.styleFlagIcon);
            }
            if (settings.AlarmXferRecalc)
            {
                GUIContent XferIcon = new GUIContent(KACResources.iconXFer, Localizer.Format("#LOC_KAC_44"));
                GUILayout.Label(XferIcon, KACResources.styleFlagIcon);
            }

            //SOI AutoAlarm stuff
            if (settings.AlarmAddSOIAuto || settings.AlarmSOIRecalc)
            {
                String SOITooltip = "";
                if (settings.AlarmSOIRecalc)
                    SOITooltip = Localizer.Format("#LOC_KAC_45");
                if (settings.AlarmAddSOIAuto)
                {
                    if (SOITooltip != "") SOITooltip += "\n";
                    SOITooltip += Localizer.Format("#LOC_KAC_46");
                    //if (settings.AlarmCatchSOIChange)
                    //    SOITooltip += "-plus catchall";
                    if (settings.AlarmAddSOIAuto_ExcludeEVA)
                        SOITooltip += Localizer.Format("#LOC_KAC_47");
                    if (settings.AlarmAddSOIAuto_ExcludeDebris)
                    {
                        if (!SOITooltip.Contains(Localizer.Format("#LOC_KAC_48")))
                            SOITooltip += Localizer.Format("#LOC_KAC_49");
                        else
                            SOITooltip += Localizer.Format("#LOC_KAC_50");
                    }
                    if (settings.AlarmOnSOIChange_Action.Warp == AlarmActions.WarpEnum.PauseGame)
                        SOITooltip += " (Pause Action)";
                    else if (settings.AlarmOnSOIChange_Action.Warp == AlarmActions.WarpEnum.KillWarp)
                        SOITooltip += " (Warp Kill Action)";
                }
                GUIContent SOIIcon = new GUIContent(KACResources.iconSOI, SOITooltip);
                GUILayout.Label(SOIIcon, KACResources.styleFlagIcon);
            }

            if (settings.AlarmAddManAuto)
            {
                String strTooltip = Localizer.Format("#LOC_KAC_51");
                if (settings.AlarmAddManAuto_andRemove)
                    strTooltip += " " + Localizer.Format("#LOC_KAC_52");
                GUIContent ManIcon = new GUIContent(KACResources.iconMNode, strTooltip);
                GUILayout.Label(ManIcon, KACResources.styleFlagIcon);
            }

            //Set a default for the MinMax button
            GUIContent contMaxMin = new GUIContent(KACResources.btnChevronUp, Localizer.Format("#LOC_KAC_53"));
            if (WindowMinimizedByActiveScene)
            {
                contMaxMin.image = KACResources.btnChevronDown;
                contMaxMin.tooltip = Localizer.Format("#LOC_KAC_54");
            }
            //Draw the button
            if (GUILayout.Button(contMaxMin, KACResources.styleSmallButton))
            {
                WindowMinimizedByActiveScene = !WindowMinimizedByActiveScene;
                settings.Save();
            }

            GUIContent contSettings = new GUIContent(KACResources.GetSettingsButtonIcon(settings.VersionAttentionFlag), Localizer.Format("#LOC_KAC_55"));
            if (settings.VersionAvailable) contSettings.tooltip = Localizer.Format("#LOC_KAC_56");
            if (DrawToggle(ref _ShowSettings, contSettings, KACResources.styleSmallButton) && _ShowSettings)
            {
                NewSettingsWindow();
                ResetPanes();
                _ShowSettings = true;
            }

            if (DrawToggle(ref _ShowAddPane, new GUIContent(KACResources.btnAdd, Localizer.Format("#LOC_KAC_57")), KACResources.styleSmallButton) && _ShowAddPane)
            {
                //reset the add stuff
                NewAddAlarm();

                ResetPanes();
                _ShowAddPane = true;
            }

            //get this button right up against the add one
            GUILayout.Space(-5);
            if (DrawToggle(ref _ShowQuickAdd, new GUIContent("+", Localizer.Format("#LOC_KAC_58")), KACResources.styleQAButton) && _ShowQuickAdd)
            {
                ResetPanes();
                _ShowQuickAdd = true;
                SetupQuickList();
            }

            GUILayout.EndHorizontal();

            //Text Area for content portion
            GUILayout.BeginVertical(KACResources.styleAlarmListArea);
            WindowLayout_AlarmList(WindowMinimizedByActiveScene);

            GUILayout.EndVertical();

            //Current Game time at the botttom of the control 
            GUILayout.BeginHorizontal(GUILayout.Height(20));

            if (GUILayout.Button(new GUIContent(Localizer.Format("#LOC_KAC_59"), Localizer.Format("#LOC_KAC_60")), KACResources.styleAddSectionHeadingNoWrap))
                settings.ShowEarthTime = !settings.ShowEarthTime;

            //Calendar toggle
            if (settings.ShowCalendarToggle)
            {
                GUILayout.Space(10);
                if (GUILayout.Button(new GUIContent(KACResources.btnCalendar, Localizer.Format("#LOC_KAC_61")), KACResources.styleSmallButton))
                {
                    if (settings.SelectedCalendar == CalendarTypeEnum.Earth)
                    {
                        settings.SelectedCalendar = CalendarTypeEnum.KSPStock;
                        KSPDateStructure.SetKSPStockCalendar();
                    }
                    else
                    {
                        settings.SelectedCalendar = CalendarTypeEnum.Earth;
                        KSPDateStructure.SetEarthCalendar(settings.EarthEpoch);
                    }
                    settings.Save();
                }
            }

            //Work out the right text and tooltip and display the button as a label
            DateStringFormatsEnum MainClockFormat = DateStringFormatsEnum.DateTimeFormat;
            if (settings.DateTimeFormat == DateStringFormatsEnum.TimeAsUT)
                MainClockFormat = DateStringFormatsEnum.TimeAsUT;
            GUIContent contCurrentTime = new GUIContent(KACWorkerGameState.CurrentTime.ToStringStandard(MainClockFormat), Localizer.Format("#LOC_KAC_62"));
            GUILayout.FlexibleSpace();
            if (GUILayout.Button(contCurrentTime, KACResources.styleContentNoWrap))
            {
                switch (settings.DateTimeFormat)
                {
                    case DateStringFormatsEnum.TimeAsUT: settings.DateTimeFormat = DateStringFormatsEnum.KSPFormatWithSecs; break;
                    case DateStringFormatsEnum.KSPFormatWithSecs: settings.DateTimeFormat = DateStringFormatsEnum.DateTimeFormat; break;
                    case DateStringFormatsEnum.DateTimeFormat: settings.DateTimeFormat = DateStringFormatsEnum.TimeAsUT; break;
                    default: settings.DateTimeFormat = DateStringFormatsEnum.KSPFormatWithSecs; break;
                }
                settings.Save();
            }
            GUILayout.EndHorizontal();

            if (settings.ShowEarthTime)
            {
                GUILayout.BeginHorizontal();
                if (GUILayout.Button(new GUIContent(Localizer.Format("#LOC_KAC_63"), Localizer.Format("#LOC_KAC_64")), KACResources.styleHeadingEarth))
                    settings.ShowEarthTime = !settings.ShowEarthTime;
                GUILayout.FlexibleSpace();
                GUILayout.Label(DateTime.Now.ToLongTimeString(), KACResources.styleContentEarthNoWrap);
                if (DrawToggle(ref _ShowEarthAlarm, new GUIContent(KACResources.btnAdd, Localizer.Format("#LOC_KAC_57")), KACResources.styleSmallButton) && _ShowEarthAlarm)
                {
                    //reset the add stuff
                    NewEarthAlarm();
                    ResetPanes();
                    _ShowEarthAlarm = true;
                }
                GUILayout.EndHorizontal();
            }

            //Dynamic height: latch measured content bottom (y = content bottom)
            Rect rectMainWindowContentEnd = GUILayoutUtility.GetRect(0, 1);
            if (Event.current.type == EventType.Repaint)
            {
                intMainWindowHeightLatch = KACWindowHeights.Measure(rectMainWindowContentEnd);
                mainHeights.Store(intMainWindowHeightLatch);
            }
            GUILayout.EndVertical();
            SetTooltipText();
            windowMainMouseEvents();

            if (!(resizingWidth || resizingHeight || resizingBoth))
                GUI.DragWindow();
        }

        Boolean resizingWidth = false, resizingHeight = false, resizingBoth = false;
        Boolean cursorWidth = false;
        //Boolean cursorHeight = false, cursorBoth = false; //Commented because usage removed
        internal Rect dragHandleWidth;
        //internal Rect dragHandleBoth, dragHandleHeight;
        internal Vector2 mousePosition;

        private void windowMainMouseEvents()
        {
            //set the drag areas
            dragHandleWidth = new Rect(WindowPosByActiveScene.x + WindowPosByActiveScene.width - 6, WindowPosByActiveScene.y, 8, WindowPosByActiveScene.height);
            //dragHandleHeight = new Rect(WindowPosByActiveScene.x, WindowPosByActiveScene.y - 6, WindowPosByActiveScene.width, 8);
            //dragHandleBoth = new Rect(WindowPosByActiveScene.x + WindowPosByActiveScene.width - 6, WindowPosByActiveScene.y - 6, 8, 8);

            mousePosition = MousePosScaled;

            if (resizingBoth)
            {
                //if we are dragging then set the width and height
                //WindowPosByActiveScene = new Rect(WindowPosByActiveScene)
                //{
                //    width = (mousePosition.x - WindowPosByActiveScene.x).Clamp(Settings.MinimumWindowWidth, Settings.MaximumWindowWidth),
                //    height = (mousePosition.y - WindowPosByActiveScene.y).Clamp(100, 1000)
                //};
            }
            else if (resizingWidth)
            {
                //if we are dragging then set the width
                WindowPosByActiveScene = new Rect(WindowPosByActiveScene) { width = (mousePosition.x - WindowPosByActiveScene.x).Clamp(Settings.MinimumWindowWidth, Settings.MaximumWindowWidth) };
            }
            else if (resizingHeight)
            {
                //if we are dragging then set the height
                //WindowPosByActiveScene = new Rect(WindowPosByActiveScene) { height = (mousePosition.y - WindowPosByActiveScene.y).Clamp(100, 1000) };
            }
            else
            {
                //if in width dragrect
                if (dragHandleWidth.Contains(mousePosition))
                {
                    //Bypass for 1.4.1 as this kills the game cursor on linux
                    if (Application.platform != RuntimePlatform.LinuxPlayer)
                        SetCustomCursor(ref cursorWidth, KACResources.curResizeWidth);

                    //watch for mousedown
                    if (Event.current.type == EventType.MouseDown && Event.current.button == 0)
                    {
                        LogFormatted_DebugOnly("Resize Width Start");
                        resizingWidth = true;
                    }
                }
                else
                {
                    //Bypass for 1.4.1 as this kills the game cursor on linux
                    if (Application.platform != RuntimePlatform.LinuxPlayer)
                        ClearCustomCursor(ref cursorWidth);
                }
            }

            //if (!resizingWidth)
            //{
            //    //if in dragrect
            //    if (dragHandleWidth.Contains(mousePosition))
            //    {
            //        SetCustomCursor(ref cursorWidth, KACResources.curResizeWidth);
            //        //watch for mousedown
            //        if (Event.current.type == EventType.mouseDown && Event.current.button == 0)
            //        {
            //            LogFormatted_DebugOnly("Resize Width Start");
            //            resizingWidth = true;
            //        }
            //    }
            //    else
            //    {
            //        ClearCustomCursor(ref cursorWidth);
            //    }
            //}
            //else
            //{
            //    //if we are dragging then set the width
            //    WindowPosByActiveScene = new Rect(WindowPosByActiveScene) { width = (mousePosition.x - WindowPosByActiveScene.x).Clamp(Settings.MinimumWindowWidth, Settings.MaximumWindowWidth) };
            //}
        }

        private void SetCustomCursor(ref Boolean Flag, Texture2D curText)
        {
            if (!Flag)
            {
                Cursor.SetCursor(curText, new Vector2(10, 10), CursorMode.ForceSoftware);
                Flag = true;
            }
        }
        private void ClearCustomCursor(ref Boolean Flag)
        {
            if (Flag)
            {
                Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
                Flag = false;
            }
        }

        private void OnGUIMouseEvents()
        {
            //kill the resize bools if mouse up
            if ((resizingWidth || resizingHeight || resizingBoth) && Event.current.type == EventType.MouseUp && Event.current.button == 0)
            {
                LogFormatted_DebugOnly("Resize Stop");
                resizingWidth = resizingHeight = resizingBoth = false;

                //reset the cursor
                Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
                cursorWidth = false;
                //cursorHeight = cursorBoth = false;    //Commented because usage removed
            }
        }

        String strAlarmEarthHour = "";
        String strAlarmEarthMin = "";

        private KACAlarm FindMinimizedAlarm()
        {
            KACAlarm nextAlarm = null;
            //Find the Alarm to display
            if (alarms != null)
            {
                if (settings.WindowMinimizedType == MiminalDisplayType.NextAlarm)
                {
                    foreach (KACAlarm tmpAlarm in alarms)
                    {
                        Boolean blnSwitch = false;
                        if (tmpAlarm.AlarmTime.UT > KACWorkerGameState.CurrentTime.UT && tmpAlarm.Enabled && !tmpAlarm.Actioned)
                        {
                            if (nextAlarm == null)
                                blnSwitch = true;
                            else
                                if (tmpAlarm.AlarmTime.UT < nextAlarm.AlarmTime.UT)
                                    blnSwitch = true;
                        }
                        if (blnSwitch)
                            nextAlarm = tmpAlarm;
                    }
                }
                else
                {
                    foreach (KACAlarm tmpAlarm in alarms)
                    {
                        if (nextAlarm == null || tmpAlarm.AlarmTime.UT < nextAlarm.AlarmTime.UT)
                            nextAlarm = tmpAlarm;
                    }
                }
            }
            return nextAlarm;
        }

        private void DrawAlarmListEmptyRow(String strText)
        {
            GUILayout.Space(4);
            GUILayout.Label(strText, KACResources.styleLabelStretch, GUILayout.Height(23));
        }

        private KACAlarm alarmList_tmpAlarm;
        private List<KACAlarm> alarmList_AlarmsToRemove;
        //Display Full alarm list 
        //internal static Rect rectScrollview;
        internal Vector2 scrollPosition = Vector2.zero;

        private int AlarmListViewHeight(Boolean blnMinimizedList, out Boolean blnScrollCapped)
        {
            //Dynamic list height: exact for all alarms, capped at AlarmListMaxAlarms rows then scrollbar
            blnScrollCapped = !blnMinimizedList && alarmsDisplayed != null && alarmsDisplayed.Count > settings.AlarmListMaxAlarmsInt && intAlarmListCapHeightLatch > 0;
            int intListHeight = intAlarmListHeightLatch;
            if (blnScrollCapped)
                intListHeight = intAlarmListCapHeightLatch;
            if (intListHeight > 0)
                intListHeight += intAlarmListHeightPad;
            if (intListHeight < intMainWindowAlarmListItemHeight)
                intListHeight = intMainWindowAlarmListItemHeight;
            return intListHeight;
        }

        // Everything the main window height depends on: the list area, the header items and the Earth time row
        private int MainHeightKey()
        {
            bool scrollCapped;
            int header = (TimeWarp.fetch != null ? 1 : 0) | (blnShowFilterToVessel ? 2 : 0)
                | (settings.AlarmAddContractAutoOffered != Settings.AutoContractBehaviorEnum.None || settings.AlarmAddContractAutoActive != Settings.AutoContractBehaviorEnum.None ? 4 : 0)
                | (settings.AlarmNodeRecalc ? 8 : 0) | (settings.AlarmXferRecalc ? 16 : 0)
                | (settings.AlarmAddSOIAuto || settings.AlarmSOIRecalc ? 32 : 0) | (settings.AlarmAddManAuto ? 64 : 0);
            return (settings.ShowEarthTime ? 1 : 0) | (header << 1) | (AlarmListViewHeight(WindowMinimizedByActiveScene, out scrollCapped) << 8);
        }

        private void WindowLayout_AlarmList(Boolean blnMinimizedList)
        {
            if (blnMinimizedList)
                scrollPosition = Vector2.zero;

            Boolean blnScrollCapped;
            int intListHeight = AlarmListViewHeight(blnMinimizedList, out blnScrollCapped);
            scrollPosition = GUILayout.BeginScrollView(scrollPosition, false, blnScrollCapped, KACResources.styleScrollH,
                blnScrollCapped ? KACResources.styleScrollV : KACResources.styleScrollVThin, KACResources.styleScrollViewBox, GUILayout.Height(intListHeight));

            float fltListContentTop = GUILayoutUtility.GetRect(0, 1).y;

            //What alarms are we gonna show

            //alarmsDisplayed = alarms.OrderBy(a => a.AlarmTime.UT).ThenBy(a => a.ID.ToString()).ToList();
            //if (blnFilterToVessel)
            //{
            //    if (KACWorkerGameState.CurrentVessel != null)
            //        alarmsDisplayed = alarmsDisplayed.Where(a => a.VesselID == KACWorkerGameState.CurrentVessel.id.ToString()).ToList();
            //    else
            //        alarmsDisplayed = new List<KACAlarm>();
            //}

            // 0 GC Usage version below
            if (alarmsDisplayed == null)
                alarmsDisplayed = new List<KACAlarm>();
            alarmsDisplayed.Clear();
            String strCurrentVesselID = null;
            if (blnFilterToVessel && KACWorkerGameState.CurrentVessel != null)
                strCurrentVesselID = KACWorkerGameState.CurrentVessel.id.ToString();

            for (int i = 0, iAlarmCount = alarms.Count; i < iAlarmCount; i++)
            {
                if (!blnFilterToVessel)
                    alarmsDisplayed.Add(alarms[i]);
                else
                    if (strCurrentVesselID != null && alarms[i].VesselID == strCurrentVesselID)
                        alarmsDisplayed.Add(alarms[i]);
            }
            alarmsDisplayed.Sort(delegate (KACAlarm a, KACAlarm b) { return a.AlarmTimeUT.CompareTo(b.AlarmTimeUT); });

            if (blnMinimizedList)
            {
                KACAlarm nextAlarm = FindMinimizedAlarm();
                if (nextAlarm == null)
                {
                    DrawAlarmListEmptyRow(Localizer.Format("#LOC_KAC_65"));
                }
                else
                {
                    GUILayout.Space(4);
                    if (DrawAlarmLine(nextAlarm))
                    {
                        if (!settings.ConfirmAlarmDeletes)
                        {
                            alarms.Remove(nextAlarm);
                        }
                        else
                        {
                            ResetPanes();
                            winConfirmAlarmDelete.AlarmToConfirm = nextAlarm;
                            winConfirmAlarmDelete.Visible = true;
                        }
                    }
                }
            }
            else if (alarms.Count == 0)
            {
                DrawAlarmListEmptyRow(Localizer.Format("#LOC_KAC_66"));
            }
            else if (blnFilterToVessel && alarmsDisplayed.Count < 1)
            {
                if (KACWorkerGameState.CurrentVessel != null)
                    DrawAlarmListEmptyRow(Localizer.Format("#LOC_KAC_67"));
                else
                    DrawAlarmListEmptyRow(Localizer.Format("#LOC_KAC_68"));
            }
            else
            {
                GUILayout.Space(4);
                if (alarmList_AlarmsToRemove == null)
                    alarmList_AlarmsToRemove = new List<KACAlarm>();
                alarmList_AlarmsToRemove.Clear();

                for (int i = 0, iAlarmsCount = alarmsDisplayed.Count; i < iAlarmsCount; i++)
                {
                    alarmList_tmpAlarm = alarmsDisplayed[i];

                    //Draw a line for each alarm, returns true is person clicked delete
                    if (DrawAlarmLine(alarmList_tmpAlarm))
                    {
                        if (!settings.ConfirmAlarmDeletes)
                        {
                            alarmList_AlarmsToRemove.Add(alarmList_tmpAlarm);
                        }
                        else
                        {
                            ResetPanes();
                            winConfirmAlarmDelete.AlarmToConfirm = alarmList_tmpAlarm;
                            winConfirmAlarmDelete.Visible = true;
                        }
                    }

                    if (i == settings.AlarmListMaxAlarmsInt - 1)
                    {
                        Rect rectListCapEnd = GUILayoutUtility.GetRect(0, 1);
                        if (Event.current.type == EventType.Repaint)
                            intAlarmListCapHeightLatch = (Int32)Mathf.Ceil(rectListCapEnd.y - fltListContentTop);
                    }
                }

                if (alarmList_AlarmsToRemove.Count > 0)
                {
                    for (int i = alarmList_AlarmsToRemove.Count; i-- > 0;)
                    {
                        alarms.Remove(alarmList_AlarmsToRemove[i]);
                        //settings.SaveAlarms();
                    }

                    //[infradmin] The commented code below causes a bug: manual deletion of any alarm unpauses the game unconditionally
                    //is the game paused, yet we deleted any active pause alarms??
                    //Boolean blnPauseAlarmOpen = false;
                    //foreach (KACAlarm tmpAlarm in alarms)
                    //{
                    //    if (tmpAlarm.AlarmWindowID != 0 && tmpAlarm.PauseGame == true)
                    //    {
                    //        blnPauseAlarmOpen = true;
                    //        break;
                    //    }
                    //}
                    //if (!blnPauseAlarmOpen)
                    //{
                    //    if (FlightDriver.Pause)
                    //        FlightDriver.SetPause(false);
                    //}
                }
            }
            Rect rectListContentEnd = GUILayoutUtility.GetRect(0, 1);
            if (Event.current.type == EventType.Repaint)
                intAlarmListHeightLatch = (Int32)Mathf.Ceil(rectListContentEnd.y - fltListContentTop);
            GUILayout.EndScrollView();

            //Get the visible portion of the Scrollview and record it for hittesting later - needs to just be a box from the 0,0 point for the hit test
            // not sure why as the cursor test point is from the screen 0,0
            //if (Event.current.type == EventType.repaint)
            //    rectScrollview = new Rect(0, scrollPosition.y, GUILayoutUtility.GetLastRect().width, GUILayoutUtility.GetLastRect().height);
        }

        private Boolean DrawAlarmLine(KACAlarm tmpAlarm)
        {
            Boolean blnReturn = false;

            using (new GUILayout.HorizontalScope(GUILayout.Height(23)))
            {
                switch (tmpAlarm.TypeOfAlarm)
                {
                    case KACAlarm.AlarmTypeEnum.Raw:
                        GUILayout.Label(KACResources.iconRaw, KACResources.styleAlarmIcon);
                        break;
                    case KACAlarm.AlarmTypeEnum.Maneuver:
                    case KACAlarm.AlarmTypeEnum.ManeuverAuto:
                        GUILayout.Label(KACResources.iconMNode, KACResources.styleAlarmIcon);
                        break;
                    case KACAlarm.AlarmTypeEnum.SOIChange:
                    case KACAlarm.AlarmTypeEnum.SOIChangeAuto:
                        GUILayout.Label(KACResources.iconSOI, KACResources.styleAlarmIcon);
                        break;
                    case KACAlarm.AlarmTypeEnum.Transfer:
                    case KACAlarm.AlarmTypeEnum.TransferModelled:
                        GUILayout.Label(KACResources.iconXFer, KACResources.styleAlarmIcon);
                        break;
                    case KACAlarm.AlarmTypeEnum.Apoapsis:
                        GUILayout.Label(KACResources.iconAp, KACResources.styleAlarmIcon);
                        break;
                    case KACAlarm.AlarmTypeEnum.Periapsis:
                        GUILayout.Label(KACResources.iconPe, KACResources.styleAlarmIcon);
                        break;
                    case KACAlarm.AlarmTypeEnum.AscendingNode:
                        GUILayout.Label(KACResources.iconAN, KACResources.styleAlarmIcon);
                        break;
                    case KACAlarm.AlarmTypeEnum.DescendingNode:
                        GUILayout.Label(KACResources.iconDN, KACResources.styleAlarmIcon);
                        break;
                    case KACAlarm.AlarmTypeEnum.LaunchRendevous:
                        GUILayout.Label(KACResources.iconLaunchRendezvous, KACResources.styleAlarmIcon);
                        break;
                    case KACAlarm.AlarmTypeEnum.Closest:
                        GUILayout.Label(KACResources.iconClosest, KACResources.styleAlarmIcon);
                        break;
                    case KACAlarm.AlarmTypeEnum.Distance:
                        //TODO - SOMETHING HERE MAYBE
                        GUILayout.Label(KACResources.iconClosest, KACResources.styleAlarmIcon);
                        break;
                    case KACAlarm.AlarmTypeEnum.Crew:
                        GUILayout.Label(KACResources.iconCrew, KACResources.styleAlarmIcon);
                        break;
                    case KACAlarm.AlarmTypeEnum.EarthTime:
                        GUILayout.Label(KACResources.iconEarth, KACResources.styleAlarmIcon);
                        break;
                    case KACAlarm.AlarmTypeEnum.Contract:
                    case KACAlarm.AlarmTypeEnum.ContractAuto:
                        GUILayout.Label(KACResources.iconContract, KACResources.styleAlarmIcon);
                        break;
                    case KACAlarm.AlarmTypeEnum.ScienceLab:
                        GUILayout.Label(KACResources.iconScienceLab, KACResources.styleAlarmIcon);
                        break;
                    default:
                        GUILayout.Label(KACResources.iconNone, KACResources.styleAlarmIcon);
                        break;
                }

                //Set the Content up
                //Int32 intMaxWidth = intTestheight;
                //String strTimeToAlarm = String.Format(" ({0})",KerbalTime.PrintInterval(tmpAlarm.Remaining, Settings.TimeFormat));
                //float fTimeToAlarmWidth;
                //KACResources.styleAlarmText.CalcMinMaxWidth(new GUIContent(strTimeToAlarm),out fOutMin1,out fOutMax1);
                //fTimeToAlarmWidth = fOutMax1;

                //String strTextToDisplay = tmpAlarm.Name;
                //KACResources.styleAlarmText.CalcMinMaxWidth(new GUIContent(strTextToDisplay), out fOutMin, out fOutMax);
                //while (strTextToDisplay.Length>10 &&(  fOutMax+fTimeToAlarmWidth>intMaxWidth) )
                //{
                //    strTextToDisplay = strTextToDisplay.Remove(strTextToDisplay.Length - 2);
                //    KACResources.styleAlarmText.CalcMinMaxWidth(new GUIContent(strTextToDisplay), out fOutMin, out fOutMax);
                //}

                ////String strLabelText = strTextToDisplay + strTimeToAlarm;
                //String strTimeText = String.Format("({0})", KerbalTime.PrintInterval(tmpAlarm.Remaining, Settings.TimeFormat));
                //String strLabelText = tmpAlarm.Name;

                //GUIStyle styleLabel = new GUIStyle(KACResources.styleAlarmText);
                //if ((!tmpAlarm.Enabled || tmpAlarm.Actioned))
                //    styleLabel.normal.textColor=Color.gray;

                //GUIStyle styleTime = new GUIStyle(styleLabel);
                //styleTime.stretchWidth = true;

                //GUIContent contAlarmLabel = new GUIContent(strLabelText, tmpAlarm.Notes);
                //GUIContent contAlarmTime = new GUIContent(strTimeText, tmpAlarm.Notes);

                ////calc correct width for first part
                //KACResources.styleAlarmText.CalcMinMaxWidth(contAlarmTime, out fOutMin, out fOutMax);
                //styleLabel.CalcMinMaxWidth(contAlarmLabel, out fOutMin1, out fOutMax1);

                //Int32 intMaxWidth = intTestheight;
                //if (fOutMax1 + fOutMax > intMaxWidth)
                //    fOutMax1 = intMaxWidth - fOutMax;

                //if ((alarmEdit == tmpAlarm) && _ShowEditPane)
                //{
                //    intMaxWidth -= 20;
                //}

                //float width1 = fOutMin1;

                //String strLabelText = "";
                //strLabelText = String.Format("{0} ({1})", tmpAlarm.Name,tmpAlarm.Remaining.ToStringStandard(settings.TimeSpanFormat,3));

                String strLabelText = tmpAlarm.Name + " (" + tmpAlarm.RemainingTimeSpanString3 + ")";
                //String strLabelText = tmpAlarm.Name + " (" + tmpAlarm.Remaining.ToStringStandard(settings.TimeSpanFormat, 3) + ")";
                //strLabelText = String.Format("{0} ({1})", tmpAlarm.Name, tmpAlarm.Remaining.ToStringStandard(settings.TimeSpanFormat, 3));

                GUIStyle styleLabel = (!tmpAlarm.Enabled || tmpAlarm.Actioned) ? KACResources.styleAlarmTextGrayed : KACResources.styleAlarmText;
                GUIContent contAlarmLabel = new GUIContent(strLabelText, tmpAlarm.Notes);

                //Calc the line height
                Single sOutMin1, sOutMax1;
                styleLabel.CalcMinMaxWidth(contAlarmLabel, out sOutMin1, out sOutMax1);
                tmpAlarm.AlarmLineWidth = Convert.ToInt32(sOutMax1);
                Int32 intMaxwidth = (Int32)WindowPosByActiveScene.width - 84;
                if (_ShowEditPane && (alarmEdit == tmpAlarm)) intMaxwidth = (Int32)WindowPosByActiveScene.width - 105;
                tmpAlarm.AlarmLineHeight = Convert.ToInt32(styleLabel.CalcHeight(contAlarmLabel, intMaxwidth));

                if (GUILayout.Button(contAlarmLabel, styleLabel, GUILayout.MaxWidth((Int32)WindowPosByActiveScene.width - 84), GUILayout.ExpandWidth(true)))
                {
                    if (!_ShowSettings)
                    {
                        if (alarmEdit == tmpAlarm)
                        {
                            //If there was an alarm open, then save em again
                            if (_ShowEditPane) settings.Save();
                            _ShowEditPane = !_ShowEditPane;
                        }
                        else
                        {
                            //If there was an alarm open, then save em again
                            if (_ShowEditPane) settings.Save();
                            alarmEdit = tmpAlarm;
                            _ShowEditPane = true;
                            _ShowSettings = false;
                            _ShowAddPane = false;
                            winConfirmAlarmDelete.Visible = false;
                        }
                    }
                }
                if ((alarmEdit == tmpAlarm) && _ShowEditPane)
                    GUILayout.Label(new GUIContent(KACResources.iconEdit, Localizer.Format("#LOC_KAC_69")), KACResources.styleLabelWarp);
                if (tmpAlarm.PauseGame)
                {
                    GUILayout.Label(new GUIContent(KACResources.GetPauseListIcon(tmpAlarm.WarpInfluence), Localizer.Format("#LOC_KAC_70")), KACResources.styleLabelWarp);
                }
                else if (tmpAlarm.HaltWarp)
                {
                    //if (tmpAlarm.AlarmActionConvert == KACAlarm.AlarmActionEnum.KillWarp)
                    if (tmpAlarm.Actions.Message != AlarmActions.MessageEnum.No)
                        GUILayout.Label(new GUIContent(KACResources.GetWarpListIcon(tmpAlarm.WarpInfluence), Localizer.Format("#LOC_KAC_71")), KACResources.styleLabelWarp);
                    else
                        GUILayout.Label(new GUIContent(KACResources.GetWarpListIcon(tmpAlarm.WarpInfluence), Localizer.Format("#LOC_KAC_72")), KACResources.styleLabelWarp);
                }
                else
                {
                    GUILayout.Label(new GUIContent(KACResources.iconNone), KACResources.styleLabelWarp);
                }
                if (GUILayout.Button(new GUIContent(KACResources.btnRedCross, Localizer.Format("#LOC_KAC_73")), KACResources.styleRedCrossButton, GUILayout.MaxWidth(20), GUILayout.MaxHeight(20)))
                    blnReturn = true;
                GUILayout.Space(3);
            }
            return blnReturn;
        }

        internal void ResetPanes()
        {
            _ShowAddPane = false;
            _ShowEarthAlarm = false;
            _ShowEditPane = false;
            _ShowSettings = false;
            _ShowQuickAdd = false;
            winConfirmAlarmDelete.Visible = false;
        }
        #endregion

        private void WindowLayout_CommonFields(ref String strName, ref String strMessage, ref AlarmActions Actions, ref Double Margin, KACAlarm.AlarmTypeEnum TypeOfAlarm)
        {
            KACTimeStringArray tmpTime = new KACTimeStringArray(Margin, KACTimeStringArray.TimeEntryPrecisionEnum.Hours);
            WindowLayout_CommonFields(ref strName, ref strMessage, ref Actions, ref tmpTime, TypeOfAlarm);
            Margin = tmpTime.UT;
        }

        /// <summary>
        /// Layout of Common Parts of every alarm
        /// </summary>
        private void WindowLayout_CommonFields(ref String strName, ref String strMessage, ref AlarmActions Actions, ref KACTimeStringArray Margin, KACAlarm.AlarmTypeEnum TypeOfAlarm)
        {
            //Two Columns
            GUILayout.Label(Localizer.Format("#LOC_KAC_74"), KACResources.styleAddSectionHeadingNoWrap);
            GUILayout.BeginVertical(KACResources.styleAddFieldAreas);
            GUILayout.BeginHorizontal();
            GUILayout.BeginVertical(GUILayout.Width(90));
            GUILayout.Label(Localizer.Format("#LOC_KAC_75"), KACResources.styleAddHeadingNoWrap);
            GUILayout.Label(Localizer.Format("#LOC_KAC_76"), KACResources.styleAddHeadingNoWrap);
            GUILayout.EndVertical();
            GUILayout.BeginVertical(GUILayout.Width(260), GUILayout.MaxWidth(260));
            strName = LimitOnEdit(strName, SanitizeOnEdit(strName, GUILayout.TextField(strName, KACResources.styleAddField, GUILayout.MinWidth(0))), 120);
            GUIStyle styleAddWrap = KACResources.styleAddFieldWrap;
            strMessage = SanitizeOnEdit(strMessage, GUILayout.TextArea(strMessage, styleAddWrap));
            GUILayout.EndVertical();
            GUILayout.EndHorizontal();

            //Full width one under the two columns for the kill time warp
            DrawAlarmActionChoice4(ref Actions, "Action:", 50);

            if (TypeOfAlarm != KACAlarm.AlarmTypeEnum.Raw && TypeOfAlarm != KACAlarm.AlarmTypeEnum.EarthTime && TypeOfAlarm != KACAlarm.AlarmTypeEnum.Crew && TypeOfAlarm != KACAlarm.AlarmTypeEnum.ScienceLab)
                DrawTimeEntry(ref Margin, KACTimeStringArray.TimeEntryPrecisionEnum.Hours, Localizer.Format("#LOC_KAC_77"), 90);
            GUILayout.EndVertical();
        }

        /// <summary>
        /// Layout of Common Parts of every alarm
        /// </summary>
        private void WindowLayout_CommonFields3(ref String strName, ref Boolean blnAttachVessel, ref AlarmActions Actions, ref KACTimeStringArray Margin, KACAlarm.AlarmTypeEnum TypeOfAlarm)
        {
            //Two Columns
            String strTitle = "";
            switch (TypeOfAlarm)
            {
                case KACAlarm.AlarmTypeEnum.Raw: strTitle = "Raw Time"; break;
                case KACAlarm.AlarmTypeEnum.Maneuver: strTitle = "Maneuver Node"; break;
                case KACAlarm.AlarmTypeEnum.SOIChange: strTitle = "SOI Change"; break;
                case KACAlarm.AlarmTypeEnum.Transfer: strTitle = "Transfer Window"; break;
                case KACAlarm.AlarmTypeEnum.TransferModelled: strTitle = "Transfer Window"; break;
                case KACAlarm.AlarmTypeEnum.Apoapsis: strTitle = "Apoapsis"; break;
                case KACAlarm.AlarmTypeEnum.Periapsis: strTitle = "Periapsis"; break;
                case KACAlarm.AlarmTypeEnum.AscendingNode: strTitle = "Ascending Node"; break;
                case KACAlarm.AlarmTypeEnum.DescendingNode: strTitle = "Descending Node"; break;
                case KACAlarm.AlarmTypeEnum.LaunchRendevous: strTitle = "Launch Ascent"; break;
                case KACAlarm.AlarmTypeEnum.Closest: strTitle = "Closest Approach"; break;
                case KACAlarm.AlarmTypeEnum.Distance: strTitle = "Target Distance"; break;
                case KACAlarm.AlarmTypeEnum.Crew: strTitle = "Crew"; break;
                case KACAlarm.AlarmTypeEnum.EarthTime: strTitle = "Earth Time"; break;
                case KACAlarm.AlarmTypeEnum.Contract: strTitle = "Contract"; break;
                case KACAlarm.AlarmTypeEnum.ScienceLab: strTitle = "Science Lab"; break;
                default: strTitle = Localizer.Format("#LOC_KAC_78"); break;
            }

            strTitle += " " + Localizer.Format("#LOC_KAC_79");
            GUILayout.Label(strTitle, KACResources.styleAddSectionHeadingNoWrap);
            GUILayout.BeginVertical(KACResources.styleAddFieldAreas);
            GUILayout.Space(4);

            if (KACWorkerGameState.CurrentGUIScene == GameScenes.TRACKSTATION)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label(Localizer.Format("#LOC_KAC_80"), KACResources.styleAddHeadingNoWrap);
                String strVesselName = Localizer.Format("#LOC_KAC_81");
                if (KACWorkerGameState.CurrentVessel != null)
                    strVesselName = KACWorkerGameState.CurrentVessel.vesselName;
                GUILayout.Label(strVesselName, KACResources.styleLabelWarning);
                GUILayout.EndHorizontal();
            }

            GUILayout.BeginHorizontal();
            GUILayout.Label(Localizer.Format("#LOC_KAC_82"), KACResources.styleAddHeadingNoWrap, GUILayout.Width(41));
            strName = LimitOnEdit(strName, SanitizeOnEdit(strName, GUILayout.TextField(strName, KACResources.styleAddField, GUILayout.MinWidth(0))), 120);

            GUIContent guiBtnMessages = new GUIContent(KACResources.btnChevRight, Localizer.Format("#LOC_KAC_83"));
            if (_ShowAddMessages)
                guiBtnMessages = new GUIContent(KACResources.btnChevLeft, Localizer.Format("#LOC_KAC_84"));
            if (GUILayout.Button(guiBtnMessages, KACResources.styleSmallButton))
                _ShowAddMessages = !_ShowAddMessages;
            GUILayout.EndHorizontal();

            if (ScenesForAttachOption.Contains(KACWorkerGameState.CurrentGUIScene) && TypesForAttachOption.Contains(TypeOfAlarm) && KACWorkerGameState.CurrentVessel != null)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Space(15);
                DrawCheckbox(ref blnAttachVessel, Localizer.Format("#LOC_KAC_85"));
                GUILayout.EndHorizontal();
            }

            //Full width one under the two columns for the kill time warp
            GUILayout.Space(3);
            DrawAlarmActionChoice4(ref Actions, "Action:", 50);

            if (TypeOfAlarm != KACAlarm.AlarmTypeEnum.Raw && TypeOfAlarm != KACAlarm.AlarmTypeEnum.EarthTime && TypeOfAlarm != KACAlarm.AlarmTypeEnum.Crew && TypeOfAlarm != KACAlarm.AlarmTypeEnum.ScienceLab)
                DrawTimeEntry(ref Margin, KACTimeStringArray.TimeEntryPrecisionEnum.Hours, Localizer.Format("#LOC_KAC_86"), 60, 40, 20, KACResources.styleAddHeadingNoWrap);

            GUILayout.EndVertical();
        }

        internal DropDownList LoadSoundsListForDDL(String[] Names, String Selected)
        {
            String[] strDisplay = Names.Select(n => KACResources.GetSoundDisplayName(n)).ToArray();
            DropDownList retDDl = new DropDownList(strDisplay, _WindowAddRect);
            if (Names.Contains(Selected))
                retDDl.SelectedIndex = Array.FindIndex(Names, x => x == Selected);
            return retDDl;
        }

        internal void DrawTestSoundButton(AudioClip clip, Int32 Repeats)
        {
            Boolean blnStop = false;
            GUIContent btn = new GUIContent(KACResources.btnPlay, Localizer.Format("#LOC_KAC_87"));
            if (KerbalAlarmClock.audioController.isClipPlaying(clip))
            {
                btn = new GUIContent(KACResources.btnStop, Localizer.Format("#LOC_KAC_88"));
                blnStop = true;
            }
            if (GUILayout.Button(btn, GUILayout.Width(20)))
            {
                if (blnStop)
                    KerbalAlarmClock.audioController.Stop();
                else
                    KerbalAlarmClock.audioController.Play(clip, Repeats);
            }
        }

        #region Control Drawing
        /// <summary>
        /// Draws a Toggle Button and sets the boolean variable to the state of the button
        /// </summary>
        /// <param name="blnVar">Boolean variable to set and store result</param>
        /// <param name="ButtonText"></param>
        /// <param name="style"></param>
        /// <param name="options"></param>
        /// <returns>True when the button state has changed</returns>
        internal Boolean DrawToggle(ref Boolean blnVar, String ButtonText, GUIStyle style, params GUILayoutOption[] options)
        {
            Boolean blnReturn = GUILayout.Toggle(blnVar, ButtonText, style, options);
            return ToggleResult(ref blnVar, ref blnReturn);
        }

        internal Boolean DrawToggle(ref Boolean blnVar, Texture image, GUIStyle style, params GUILayoutOption[] options)
        {
            Boolean blnReturn = GUILayout.Toggle(blnVar, image, style, options);
            return ToggleResult(ref blnVar, ref blnReturn);
        }

        internal Boolean DrawToggle(ref Boolean blnVar, GUIContent content, GUIStyle style, params GUILayoutOption[] options)
        {
            Boolean blnReturn = GUILayout.Toggle(blnVar, content, style, options);
            return ToggleResult(ref blnVar, ref blnReturn);
        }

        private Boolean ToggleResult(ref Boolean Old, ref Boolean New)
        {
            if (Old != New)
            {
                Old = New;
                LogFormatted_DebugOnly("Toggle Changed:" + New.ToString());
                return true;
            }
            return false;
        }

        internal static Boolean DrawTextBox(ref String strVar, GUIStyle style, params GUILayoutOption[] options)
        {
            String strReturn = GUILayout.TextField(strVar, style, options);
            if (strReturn != strVar)
            {
                strVar = strReturn;
                LogFormatted("String Changed:" + strVar.ToString());
                return true;
            }
            return false;
        }

        internal static String FilterNumericInput(String strInput, Int32 intMaxLength, Boolean blnAllowNegative = true)
        {
            String strFiltered = System.Text.RegularExpressions.Regex.Replace(strInput, blnAllowNegative ? "[^0-9-]" : "[^0-9]", "");
            Boolean blnNegative = strFiltered.StartsWith("-");
            strFiltered = System.Text.RegularExpressions.Regex.Replace(strFiltered, "[^0-9]", "");
            strFiltered = System.Text.RegularExpressions.Regex.Replace(strFiltered, "^0+(?=.)", "");
            if (blnNegative)
                strFiltered = "-" + strFiltered;
            if (strFiltered.Length > intMaxLength)
                strFiltered = strFiltered.Substring(0, intMaxLength);
            return strFiltered;
        }

        internal static string LimitOnEdit(string oldText, string newText, int maxLength)
        {
            if (newText == null)
                return oldText;
            int oldLength = oldText == null ? 0 : oldText.Length;
            if (newText.Length > maxLength && newText.Length > oldLength)
                return oldText ?? "";
            return newText;
        }

        internal static string SanitizeOnEdit(string oldText, string newText)
        {
            if (newText == null || newText == oldText)
                return newText;
            return newText.Replace("|", "").Replace('{', '[').Replace('}', ']');
        }

        internal static Boolean DrawTextField(ref String Value, String RegexValidator, Boolean RegexFailOnMatch, String LabelText = "", Int32 FieldWidth = 0, Int32 LabelWidth = 0, Boolean Locked = false, GUIStyle CaptionStyle = null)
        {
            GUIStyle styleTextBox = KACResources.styleAddField;
            if (Locked)
                styleTextBox = KACResources.styleAddFieldLocked;
            else if ((RegexFailOnMatch && System.Text.RegularExpressions.Regex.IsMatch(Value, RegexValidator, System.Text.RegularExpressions.RegexOptions.IgnoreCase)) ||
                (!RegexFailOnMatch && !System.Text.RegularExpressions.Regex.IsMatch(Value, RegexValidator, System.Text.RegularExpressions.RegexOptions.IgnoreCase)))
                styleTextBox = KACResources.styleAddFieldError;


            if (LabelText != "")
            {
                if (LabelWidth == 0)
                    GUILayout.Label(LabelText, CaptionStyle ?? KACResources.styleFieldCaptionNoWrap);
                else
                    GUILayout.Label(LabelText, CaptionStyle ?? KACResources.styleFieldCaptionNoWrap, GUILayout.Width(LabelWidth));
            }

            String textValue = Value;
            Boolean blnReturn = false;
            if (FieldWidth == 0)
                blnReturn = DrawTextBox(ref textValue, styleTextBox);
            else
                blnReturn = DrawTextBox(ref textValue, styleTextBox, GUILayout.Width(FieldWidth));
            if (!Locked) Value = textValue;
            return blnReturn;
        }

        //internal static Boolean DrawYearDay(ref KSPDateTime dateToDraw)
        //{
        //    String strYear = dateToDraw.Year.ToString();
        //    String strMonth = dateToDraw.Month.ToString();
        //    String strDay = dateToDraw.Day.ToString();
        //    //If the value changed
        //    Boolean blnReturn = false;

        //    if (KSPDateStructure.CalendarType == CalendarTypeEnum.Earth)
        //    {
        //        blnReturn = DrawYearMonthDay(ref strYear, ref strMonth, ref strDay);
        //        if (blnReturn)
        //            dateToDraw = KSPDateTime.FromEarthValues(strYear, strMonth, strDay);
        //    }
        //    else
        //    {
        //        blnReturn = DrawYearDay(ref strYear, ref strDay);
        //        if (blnReturn)
        //            dateToDraw = new KSPDateTime(strYear, strDay);
        //    }
        //    return blnReturn;
        //}

        //internal static Boolean DrawYearDay(ref String strYear, ref String strDay)
        //{
        //    Boolean blnReturn = false;
        //    GUILayout.BeginHorizontal();
        //    blnReturn = blnReturn || DrawTextField(ref strYear, "[^\\d\\.]+", true, "Year:", 50, 40);
        //    blnReturn = blnReturn || DrawTextField(ref strDay, "[^\\d\\.]+", true, "Day:", 50, 40);
        //    GUILayout.EndHorizontal();
        //    return blnReturn;
        //}

        internal static Boolean DrawYearMonthDay(ref String strYear, ref String strMonth, ref String strDay)
        {
            Boolean blnReturn = false;
            GUILayout.BeginHorizontal();
            blnReturn = blnReturn || DrawTextField(ref strYear, "[^\\d\\.]+", true, Localizer.Format("#LOC_KAC_93"), 40, 20);
            blnReturn = blnReturn || DrawTextField(ref strMonth, "[^\\d\\.]+", true, Localizer.Format("#LOC_KAC_94"), 30, 20);
            blnReturn = blnReturn || DrawTextField(ref strDay, "[^\\d\\.]+", true, Localizer.Format("#LOC_KAC_95"), 30, 20);
            GUILayout.EndHorizontal();
            return blnReturn;
        }

        /// <summary>
        /// Draws a toggle button like a checkbox
        /// </summary>
        /// <param name="blnVar"></param>
        /// <returns>True when check state has changed</returns>
        internal Boolean DrawCheckbox(ref Boolean blnVar, String strText, params GUILayoutOption[] options)
        {
            return DrawCheckbox(ref blnVar, new GUIContent(strText), 15, options);
        }

        internal Boolean DrawCheckbox(ref Boolean blnVar, GUIContent content, params GUILayoutOption[] options)
        {
            return DrawCheckbox(ref blnVar, content, 15, options);
        }

        internal Boolean DrawCheckbox(ref Boolean blnVar, String strText, Int32 CheckboxSpace, params GUILayoutOption[] options)
        {
            return DrawCheckbox(ref blnVar, new GUIContent(strText), CheckboxSpace, options);
        }

        //CHANGED
        /// <summary>
        /// Draws a toggle button like a checkbox
        /// </summary>
        /// <param name="blnVar"></param>
        /// <returns>True when check state has changed</returns>
        internal Boolean DrawCheckbox(ref Boolean blnVar, GUIContent content, Int32 CheckboxSpace, params GUILayoutOption[] options)
        {
            // return DrawToggle(ref blnVar, strText, KACResources.styleCheckbox, options);
            Boolean blnReturn = false;
            Boolean blnToggleInitial = blnVar;

            if (settings.SelectedSkin == Settings.DisplaySkin.Default)
                GUILayout.Space(-3);

            GUILayout.BeginHorizontal();
            //Draw the radio
            DrawToggle(ref blnVar, "", KACResources.styleCheckbox, options);
            //Spacing
            GUILayout.Space(CheckboxSpace);

            //And the button like a label
            if (GUILayout.Button(content, KACResources.styleCheckboxLabel, options))
            {
                //if its clicked then toggle the boolean
                blnVar = !blnVar;
                LogFormatted_DebugOnly("Toggle Changed:" + blnVar);
            }

            GUILayout.EndHorizontal();
            if (settings.SelectedSkin == Settings.DisplaySkin.Default)
                GUILayout.Space(-3);

            //If output value doesnt = input value
            if (blnToggleInitial != blnVar)
            {
                //KACWorker.DebugLogFormatted("Toggle recorded:" + blnVar);
                blnReturn = true;
            }
            return blnReturn;
        }

        internal Boolean DrawRadioListVertical(ref Int32 Selected, params String[] Choices)
        {
            return DrawRadioList(false, ref Selected, Choices);
        }

        internal Boolean DrawRadioList(ref Int32 Selected, params String[] Choices)
        {
            return DrawRadioList(true, ref Selected, Choices);
        }

        internal Boolean DrawRadioList(Boolean Horizontal, ref Int32 Selected, params String[] Choices)
        {
            return DrawRadioList(Horizontal, ref Selected, KACResources.styleCheckboxLabel, Choices);
        }

        internal Boolean DrawRadioList(Boolean Horizontal, ref Int32 Selected, GUIStyle LabelStyle, params String[] Choices)
        {
            Int32 InitialChoice = Selected;

            if (Horizontal)
                GUILayout.BeginHorizontal();
            else
                GUILayout.BeginVertical();

            for (Int32 intChoice = 0; intChoice < Choices.Length; intChoice++)
            {
                //checkbox
                GUILayout.BeginHorizontal();
                if (GUILayout.Toggle((intChoice == Selected), "", KACResources.styleCheckbox))
                    Selected = intChoice;
                //button that looks like a label
                if (GUILayout.Button(Choices[intChoice], LabelStyle))
                    Selected = intChoice;
                GUILayout.EndHorizontal();
            }
            if (Horizontal)
                GUILayout.EndHorizontal();
            else
                GUILayout.EndVertical();

            if (InitialChoice != Selected)
                LogFormatted(String.Format("Radio List Changed:{0} to {1}", InitialChoice, Selected));

            return !(InitialChoice == Selected);
        }

        internal static Boolean DrawHorizontalSlider(ref Int32 intVar, Int32 leftValue, Int32 rightValue, params GUILayoutOption[] options)
        {
            Int32 intOld = intVar;
            intVar = (Int32)GUILayout.HorizontalSlider((Single)intVar, (Single)leftValue, (Single)rightValue, options);
            return DrawResultChanged(intOld, intVar, "Integer HorizSlider");
        }

        internal static Boolean DrawHorizontalSlider(ref Single dblVar, Single leftValue, Single rightValue, params GUILayoutOption[] options)
        {
            Single intOld = dblVar;
            dblVar = GUILayout.HorizontalSlider(dblVar, leftValue, rightValue, options);
            return DrawResultChanged(intOld, dblVar, "Integer HorizSlider");
        }

        private static Boolean DrawResultChanged<T>(T Original, T New, String Message)
        {
            if (Original.Equals(New))
            {
                return false;
            }
            else
            {
                LogFormatted_DebugOnly("{0} Changed. {1}->{2}", Message, Original.ToString(), New.ToString());
                return true;
            }
        }

        //public Boolean DrawAlarmActionChoice(ref Int32 intChoice, String LabelText, Int32 LabelWidth)
        //{
        //    Boolean blnReturn = false;
        //    GUILayout.BeginHorizontal();
        //    GUILayout.Label(LabelText, KACResources.styleAddHeading, GUILayout.Width(LabelWidth));
        //    blnReturn = DrawRadioList(ref intChoice, "Message Only", "Kill Time Warp", "Pause Game");
        //    GUILayout.EndHorizontal();
        //    return blnReturn;
        //}

        //public Boolean DrawAlarmActionChoice2(ref KACAlarm.AlarmActionEnum Choice, String LabelText, Int32 LabelWidth)
        //{
        //    Boolean blnReturn = false;
        //    GUILayout.BeginHorizontal();
        //    GUILayout.Label(LabelText, KACResources.styleAddHeading, GUILayout.Width(LabelWidth-10));
        //    Int32 intChoice = (Int32)Choice;
        //    blnReturn = DrawRadioList(ref intChoice, "Message", "Kill Warp", "Pause");
        //    Choice = (KACAlarm.AlarmActionEnum)intChoice;
        //    GUILayout.EndHorizontal();
        //    return blnReturn;
        //}

        internal Boolean DrawAlarmActionChoice3(ref KACAlarm.AlarmActionEnum Choice, String LabelText, Int32 LabelWidth, Int32 ButtonWidth)
        {
            Boolean blnReturn = false;
            GUILayout.BeginHorizontal();
            GUILayout.Label(LabelText, KACResources.styleAddHeading, GUILayout.Width(LabelWidth - 10));
            Int32 intChoice = (Int32)Choice;
            if (KACResources.styleButtonListAlarmActionsAPI == null)
                KACResources.styleButtonListAlarmActionsAPI = new GUIStyle(KACResources.styleButtonListAlarmActions);
            KACResources.styleButtonListAlarmActionsAPI.fixedWidth = ButtonWidth;
            blnReturn = DrawButtonList(ref intChoice, KACResources.styleButtonListAlarmActionsAPI, KACResources.arrAlarmChoices);
            //blnReturn = DrawRadioList(ref intChoice, "Message", "Kill Warp", "Pause");
            Choice = (KACAlarm.AlarmActionEnum)intChoice;
            GUILayout.EndHorizontal();
            return blnReturn;
        }

        //internal Boolean DrawAlarmActionChoice4(ref AlarmActions Actions, String LabelText, Int32 LabelWidth, Int32 ButtonWidth)
        internal Boolean DrawAlarmActionChoice4(ref AlarmActions Actions, String LabelText, Int32 LabelWidth)
        {
            Boolean blnReturn = false;
            GUILayout.BeginHorizontal(KACResources.styleGroupTopAligned);
            //GUILayout.Label(LabelText, KACResources.styleAddHeading, GUILayout.Width(LabelWidth - 10));
            GUILayout.Label(LabelText, KACResources.styleAddHeadingNoWrap, GUILayout.Width(LabelWidth - 10));
            //Int32 intWarpChoice = (Int32)ActionWarp;
            //GUIStyle styleButton = new GUIStyle(KACResources.styleButtonListAlarmActions) { fixedWidth = ButtonWidth };
            //blnReturn = DrawButtonList(ref intChoice, styleButton, KACResources.lstAlarmChoices.ToArray());
            ////blnReturn = DrawRadioList(ref intChoice, "Message", "Kill Warp", "Pause");
            //Choice = (KACAlarm.AlarmActionEnum)intChoice;
            GUIStyle styleButton = KACResources.styleButtonListAlarmActions34;

            GUILayout.BeginVertical();
            Int32 intWarpChoice = (Int32)Actions.Warp;
            blnReturn = blnReturn | DrawButtonList(ref intWarpChoice, styleButton, -8, KACResources.arrAlarmWarpChoices);
            Actions.Warp = (AlarmActions.WarpEnum)intWarpChoice;
            GUILayout.Space(-7);
            GUILayout.Label(Localizer.Format("#LOC_KAC_97"), KACResources.styleAddHeadingCentered, GUILayout.Width(100));
            GUILayout.EndVertical();
            GUILayout.BeginVertical();
            Int32 intMessageChoice = (Int32)Actions.Message;
            Rect rectMsgCap = Rect.zero;

            //If the warp setting is pause then force a message
            if (Actions.Warp != AlarmActions.WarpEnum.PauseGame)
            {
                blnReturn = blnReturn | DrawButtonList(ref intMessageChoice, styleButton, -8, KACResources.arrAlarmMessageChoices);
                Actions.Message = (AlarmActions.MessageEnum)intMessageChoice;
                GUILayout.Space(-7);
                GUILayout.Label(Localizer.Format("#LOC_KAC_98"), KACResources.styleAddHeadingCentered, GUILayout.Width(100));
            }
            else
            {
                GUI.enabled = false;
                GUILayout.Toggle(false, "", KACResources.styleButtonListBlank);
                GUI.enabled = true;
                GUILayout.Space(-7);
                GUILayout.Label("", KACResources.styleAddHeadingCentered, GUILayout.Width(100));
                rectMsgCap = GUILayoutUtility.GetLastRect();
                if (Actions.Message != AlarmActions.MessageEnum.Yes)
                {
                    Actions.Message = AlarmActions.MessageEnum.Yes;
                    blnReturn = true;
                }
            }

            GUILayout.EndVertical();

            //GUILayout.BeginVertical();
            blnReturn = blnReturn | DrawToggle(ref Actions.PlaySound, new GUIContent(KACResources.btnActionSound, "Play Alarm Sound"), styleButton);
            //GUILayout.Space(-7);
            //GUILayout.Label("Sound", KACResources.styleAddHeading);
            //GUILayout.EndVertical();
            //GUILayout.BeginVertical();
            blnReturn = blnReturn | DrawToggle(ref Actions.DeleteWhenDone, new GUIContent(KACResources.btnActionDelete, "Delete Alarm when Done"), styleButton);
            //GUILayout.Space(-7);
            //GUILayout.Label("Delete", KACResources.styleAddHeading);
            //GUILayout.EndVertical();

            GUILayout.EndHorizontal();
            Rect rectRow = GUILayoutUtility.GetLastRect();
            if (Actions.Warp == AlarmActions.WarpEnum.PauseGame && rectRow.height > 0 && rectMsgCap.width > 0)
            {
                String strNote = Localizer.Format("#LOC_KAC_99");
                GUI.Label(new Rect(rectMsgCap.x, rectRow.y - 4, 100, KACResources.styleAddXferNameUpper.CalcHeight(new GUIContent(strNote), 100)), strNote, KACResources.styleAddXferNameUpper);
            }
            return blnReturn;
        }

        internal Boolean DrawTimeEntry(ref KACTimeStringArray time, KACTimeStringArray.TimeEntryPrecisionEnum Prec, params GUILayoutOption[] options)
        {
            return DrawTimeEntry(ref time, Prec, "", 0, 40, 20);
        }

        internal Boolean DrawTimeEntry(ref KACTimeStringArray time, KACTimeStringArray.TimeEntryPrecisionEnum Prec, String LabelText, Int32 LabelWidth, params GUILayoutOption[] options)
        {
            return DrawTimeEntry(ref time, Prec, LabelText, LabelWidth, 40, 20);
        }

        internal Boolean DrawTimeEntry(ref KACTimeStringArray time, KACTimeStringArray.TimeEntryPrecisionEnum Prec, String LabelText, Int32 LabelWidth, Int32 FieldWidth, Int32 SuffixWidth, GUIStyle HeadingStyle = null, params GUILayoutOption[] options)
        {
            Boolean blnReturn = false;

            GUILayout.BeginHorizontal();
            if (LabelText != "")
                GUILayout.Label(LabelText, HeadingStyle ?? KACResources.styleAddHeadingNoWrap, GUILayout.Width(LabelWidth));

            String strTemp;
            if (Prec >= KACTimeStringArray.TimeEntryPrecisionEnum.Years)
            {
                strTemp = time.Years;
                if (DrawTimeField(ref strTemp, Localizer.Format("#LOC_KAC_100"), FieldWidth, SuffixWidth))
                {
                    blnReturn = true;
                    time.Years = strTemp;
                }
            }
            if (Prec >= KACTimeStringArray.TimeEntryPrecisionEnum.Days)
            {
                strTemp = time.Days;
                if (DrawTimeField(ref strTemp, Localizer.Format("#LOC_KAC_598"), FieldWidth, SuffixWidth))
                {
                    blnReturn = true;
                    time.Days = strTemp;
                }
            }
            if (Prec >= KACTimeStringArray.TimeEntryPrecisionEnum.Hours)
            {
                strTemp = time.Hours;
                if (DrawTimeField(ref strTemp, Localizer.Format("#LOC_KAC_101"), FieldWidth, SuffixWidth))
                {
                    blnReturn = true;
                    time.Hours = strTemp;
                }
            }
            if (Prec >= KACTimeStringArray.TimeEntryPrecisionEnum.Minutes)
            {
                strTemp = time.Minutes;
                if (DrawTimeField(ref strTemp, Localizer.Format("#LOC_KAC_102"), FieldWidth, SuffixWidth))
                {
                    blnReturn = true;
                    time.Minutes = strTemp;
                }
            }
            if (Prec >= KACTimeStringArray.TimeEntryPrecisionEnum.Seconds)
            {
                strTemp = time.Seconds;
                if (DrawTimeField(ref strTemp, Localizer.Format("#LOC_KAC_103"), FieldWidth, SuffixWidth))
                {
                    blnReturn = true;
                    time.Seconds = strTemp;
                }
            }
            //blnReturn = DrawTimeField(ref time.Seconds, "s", FieldWidth, SuffixWidth) && blnReturn;
            if (!time.Valid)
                GUILayout.Label(new GUIContent("*", Localizer.Format("#LOC_KAC_104")), KACResources.styleLabelError, GUILayout.Width(SuffixWidth));
            GUILayout.EndHorizontal();
            return blnReturn;
        }

        internal Boolean DrawTimeField(ref String Value, String LabelText, Int32 FieldWidth, Int32 SuffixWidth)
        {
            Boolean blnReturn = false;
            Int32 intParse;
            GUIStyle styleTextBox = KACResources.styleAddField;

            // Check for use of contText
            GUIContent contText = new GUIContent(Value);
            Boolean BlnIsNum = Int32.TryParse(Value, out intParse);

            if (!BlnIsNum)
                GUI.backgroundColor = Color.red;

            //styleTextBox.alignment = TextAnchor.MiddleRight;
            blnReturn = DrawTextBox(ref Value, styleTextBox, GUILayout.MaxWidth(FieldWidth));
            GUI.backgroundColor = Color.white;
            if (blnReturn)
            {
                String strFiltered = FilterNumericInput(Value, 3);
                if (strFiltered != Value)
                    Value = strFiltered;
            }
            GUILayout.Label(LabelText, KACResources.styleAddHeadingNoWrap, GUILayout.Width(SuffixWidth));
            return blnReturn;
        }

        internal Boolean DrawButtonList(ref KACAlarm.AlarmTypeEnum selType, params GUIContent[] Choices)
        {
            //int Selection = (KACWorkerGameState.CurrentGUIScene != GameScenes.TRACKSTATION) ? KACAlarm.AlarmTypeToButton[selType] : KACAlarm.AlarmTypeToButtonTS[selType];
            int Selection = KACAlarm.AlarmTypeToButton[selType];
            if (MonoName == "KACTrackingStation")
                Selection = KACAlarm.AlarmTypeToButtonTS[selType];
            else if (MonoName == "KACSpaceCenter" || MonoName == "KACEditor")
                Selection = KACAlarm.AlarmTypeToButtonSC[selType];
            Boolean blnReturn = DrawButtonList(ref Selection, Choices);
            if (blnReturn)
            {
                if (MonoName == "KACTrackingStation")
                    selType = KACAlarm.AlarmTypeFromButtonTS[Selection];
                else if (MonoName == "KACSpaceCenter" || MonoName == "KACEditor")
                    selType = KACAlarm.AlarmTypeFromButtonSC[Selection];
                else
                    selType = KACAlarm.AlarmTypeFromButton[Selection];
            }
            return blnReturn;
        }

        internal Boolean DrawButtonList(ref Int32 Selected, params GUIContent[] Choices)
        {
            return DrawButtonList(ref Selected, KACResources.styleButtonList, Choices);
        }

        internal Boolean DrawButtonList(ref Int32 Selected, GUIStyle ButtonStyle, params GUIContent[] Choices)
        {
            return DrawButtonList(ref Selected, KACResources.styleButtonList, 0, Choices);
        }

        internal Boolean DrawButtonList(ref Int32 Selected, GUIStyle ButtonStyle, Int32 Spacing, params GUIContent[] Choices)
        {
            Int32 InitialChoice = Selected;
            GUILayout.BeginHorizontal();
            for (Int32 intChoice = 0; intChoice < Choices.Length; intChoice++)
            {
                if (intChoice > 0 && Spacing != 0)
                    GUILayout.Space(Spacing);
                //button
                Boolean blnResult = (Selected == intChoice);
                if (DrawToggle(ref blnResult, Choices[intChoice], ButtonStyle))
                    if (blnResult)
                        Selected = intChoice;
            }
            GUILayout.EndHorizontal();
            if (InitialChoice != Selected)
                LogFormatted_DebugOnly(String.Format("Button List Changed:{0} to {1}", InitialChoice, Selected));
            return !(InitialChoice == Selected);
        }
        #endregion
    }

    /// <summary>
    /// The one source of the KAC UI scale. The GUI matrix, window placement against the screen edges and the mouse
    /// position all read it, so they always agree within a frame.
    /// </summary>
    internal static class KACUIScale
    {
        // Guards against 0 or junk in settings.cfg (invisible UI, division by zero); the stored setting is not changed
        internal const float MinScale = 0.5f;
        internal const float MaxScale = 3f;

        /// <summary>UI scale: the override from settings or the game's UI_SCALE, limited to MinScale..MaxScale</summary>
        internal static float Value
        {
            get
            {
                float scale = KerbalAlarmClock.settings != null && KerbalAlarmClock.settings.UIScaleOverride
                    ? KerbalAlarmClock.settings.UIScaleValue : GameSettings.UI_SCALE;
                if (float.IsNaN(scale))
                    return 1f;
                return Mathf.Clamp(scale, MinScale, MaxScale);
            }
        }

        /// <summary>Screen size in the logical units the windows are laid out in</summary>
        internal static Vector2 ScreenSize
        {
            get
            {
                float scale = Value;
                return new Vector2(Screen.width / scale, Screen.height / scale);
            }
        }

        /// <summary>Mouse position in logical units, from the top left like GUI coordinates</summary>
        internal static Vector2 MousePosition
        {
            get
            {
                float scale = Value;
                Vector2 mousePos = Input.mousePosition;
                return new Vector2(mousePos.x / scale, (Screen.height - mousePos.y) / scale);
            }
        }
    }

    /// <summary>
    /// Window heights measured per content state. Static, so a state seen once opens at its height in any scene;
    /// dropped when the UI scale or the skin changes, as text heights depend on both
    /// </summary>
    internal class KACWindowHeights
    {
        // A state that is not cached: only the latch is used
        internal const int NoKey = -1;

        private static readonly List<KACWindowHeights> all = new List<KACWindowHeights>();
        private static float measuredScale = -1f;
        private static int measuredSkin = -1;
        private readonly Dictionary<int, int> heights = new Dictionary<int, int>();
        private int currentKey = NoKey;

        internal KACWindowHeights()
        {
            all.Add(this);
        }

        /// <summary>Window height from a GUILayoutUtility.GetRect(0, 1) marker placed last in the window's unstyled outer group</summary>
        internal static int Measure(Rect marker)
        {
            return Mathf.CeilToInt(marker.y + 1 + KACResources.styleWindow.padding.bottom);
        }

        internal static int MeasureLast(Rect lastRect, GUIStyle lastStyle)
        {
            return Mathf.CeilToInt(lastRect.yMax + Math.Max(KACResources.styleWindow.padding.bottom, lastStyle.margin.bottom));
        }

        /// <summary>Before the window is drawn: a state seen before starts at its measured height, an unseen one keeps the latch</summary>
        internal void Enter(int key, ref int latch)
        {
            int height;
            if (key != NoKey && (key != currentKey || latch == 0) && heights.TryGetValue(key, out height))
                latch = height;
            currentKey = key;
        }

        /// <summary>After the window measured itself on Repaint</summary>
        internal void Store(int height)
        {
            if (currentKey != NoKey)
                heights[currentKey] = height;
        }

        /// <summary>Once per GUI pass: heights measured at another UI scale or skin are dropped</summary>
        internal static void CheckScaleAndSkin(float scale, int skin)
        {
            if (scale == measuredScale && skin == measuredSkin)
                return;
            for (int i = 0; i < all.Count; i++)
                all[i].heights.Clear();
            measuredScale = scale;
            measuredSkin = skin;
        }
    }
}
