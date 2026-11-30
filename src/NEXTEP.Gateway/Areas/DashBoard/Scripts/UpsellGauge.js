function PrintUpsellPanel(upsellPercent, upsellMaxPercent, upsellamount, salestotal, container) {
    var config = {
        parentElement: '#' + $( container ).attr("id"),
        width: 300,
        height: 150,
        margin: 0,
        yscale: 1.00,
        //chopAngle: 0,
        thickness: 30,
        value: {
            minValue: 0,
            maxValue: upsellMaxPercent,
            initialvalue: upsellPercent
        },
        label: {
            yoffset: 20,
            unit: '%',
            labelText: {
                text: '(' + upsellamount + ' / ' + salestotal + ')',
                yoffset: 25
            }
        },
        gaugeColor: '#dde9f7',
        indicatorColor: '#4281a4',
        backgroundColor: '#ffffff'
    };

    //document.getElementById("#container2").empty();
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
    //upsellPercent = .20;

    var yellowStart = 0;
    var greenStart = .10;
    var gauge = new Gauge(svg, _nex.mathHelper, upsellPercent, upsellMaxPercent, config.width, config.gaugeColor, config.indicatorColor, yellowStart, greenStart, config.parentElement);
    
    var labelPercent = upsellPercent * 100;
    labelPercent = labelPercent.toFixed(1);
    var label = new Label(svg, config, labelPercent);
    var valueText = label.create();
}
