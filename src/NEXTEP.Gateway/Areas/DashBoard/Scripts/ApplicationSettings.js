var _dashboardSettings = {
    autoArrange: false, // for future use
    commonPanelSettings: {
        column: 0,
        position: 1
    },
    panelSettings: [
        {
            type: "UpsellPerformanceViewModel",
            revenuecenter: "SELECTED",
            threshold1: "10",
            threshold2: "20",
            color1: "red",
            color2: "yellow",
            color3: "green",
            showGauge: true
        },
        {
            type: "DeliPerformanceViewModel",
            revenuecenter: "SELECTED",
            threshold1: "50",
            threshold2: "75",
            color1: "red",
            color2: "yellow",
            color3: "green",
            showGauge: true
        }
    ]
};