function PrintDeliPanel(onTimePercent, container) {
    var config = {
        parentElement: '#' + $( container ).attr( "id" ),
        width: 300,
        height: 150,
        margin: 0,
        yscale: 1.00,
        //chopAngle: 0,
        thickness: 30,
        value: {
            minValue: 0,
            maxValue: 1.00,
            initialvalue: onTimePercent
        },
        label: {
            yoffset: 10,
            unit: '%',
            labelText: {
                text: '',
                yoffset: 12
            }
        },
        gaugeColor: '#dde9f7',
        indicatorColor: '#4281a4',
        backgroundColor: '#ffffff'
    };

    console.debug("Page loaded.");

    var maxValue = config.value.maxValue;
    //document.getElementById("#container3").empty();
    console.debug("Appending svg to parent " + config.parentElement);
    // append a new svg
    var svg = d3.select(config.parentElement).append('svg')
        .attr('width', config.width).attr('height', config.height);

    if (!svg) {
        console.error("Unable to get svg");
        return;
    }

    // add a background from 0,0 to the width and height
    svg.append('rect').attr('x', 0).attr('y', 0)
        .attr('width', config.width).attr('height', config.height).attr('fill', config.backgroundColor);

    // for testing onTimePercent = .75;

    // Deli on time percentage is always 0 to 100
    var yellowStart = .50;
    var greenStart = .75;

    console.debug(onTimePercent, maxValue, yellowStart, greenStart);
    var gauge = new Gauge(svg, _nex.mathHelper, onTimePercent, maxValue, config.width, config.gaugeColor, config.indicatorColor, yellowStart, greenStart, config.parentElement);

    var labelPercent = onTimePercent * 100;
    labelPercent = labelPercent.toFixed(0);
    var label = new Label(svg, config, labelPercent);
    var valueText = label.create();

}

 
