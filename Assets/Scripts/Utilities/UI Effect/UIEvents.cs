using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

public class UIEvents : MonoBehaviour
{
    public static Action<UIPanelType> OnShowPanel;
    public static Action<PanelBase> OnHidePanel;
}
