window.lookupTarget = "";
window.dotNetLocationRef = null;

window.registerLookupCallbacks = (dotNetRef) => {
    window.dotNetLocationRef = dotNetRef;
};

window.setLookupTarget = (target) => {
    window.lookupTarget = target;
};

// Functions called by lookup windows
window.selectBuilding = (id, name) => {
    if (window.dotNetLocationRef) {
        window.dotNetLocationRef.invokeMethodAsync('ProcessLookupSelection', window.lookupTarget, id, name);
    }
};

window.selectFloor = (id, name) => {
    if (window.dotNetLocationRef) {
        window.dotNetLocationRef.invokeMethodAsync('ProcessLookupSelection', window.lookupTarget, id, name);
    }
};

window.selectArea = (id, name) => {
    if (window.dotNetLocationRef) {
        window.dotNetLocationRef.invokeMethodAsync('ProcessLookupSelection', window.lookupTarget, id, name);
    }
};

window.selectCalendar = (id, name) => {
    if (window.dotNetLocationRef) {
        window.dotNetLocationRef.invokeMethodAsync('ProcessLookupSelection', window.lookupTarget, id, name);
    }
};

window.selectLocationalStatus = (id, name) => {
    if (window.dotNetLocationRef) {
        window.dotNetLocationRef.invokeMethodAsync('ProcessLookupSelection', window.lookupTarget, id, name);
    }
};

window.selectLocationType = (id, name) => {
    if (window.dotNetLocationRef) {
        window.dotNetLocationRef.invokeMethodAsync('ProcessLookupSelection', window.lookupTarget, id, name);
    }
};

window.selectSpaceFunction = (id, name) => {
    if (window.dotNetLocationRef) {
        window.dotNetLocationRef.invokeMethodAsync('ProcessLookupSelection', window.lookupTarget, id, name);
    }
};

window.selectCondition = (id, name) => {
    if (window.dotNetLocationRef) {
        window.dotNetLocationRef.invokeMethodAsync('ProcessLookupSelection', window.lookupTarget, id, name);
    }
};

window.selectChargePeriodType = (id, name) => {
    if (window.dotNetLocationRef) {
        window.dotNetLocationRef.invokeMethodAsync('ProcessLookupSelection', window.lookupTarget, id, name);
    }
};

window.selectCostCentre = (id, name) => {
    if (window.dotNetLocationRef) {
        window.dotNetLocationRef.invokeMethodAsync('ProcessLookupSelection', window.lookupTarget, id, name);
    }
};
