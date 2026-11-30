console.debug("gauge.js");
if (!window._nex) {
    window._nex = {};
}

// Utility for doing basic math.
function MathHelper() {
    var self = this;

    // Convert degrees to radians.
    self.degreesToRadians = function (degrees) {
        return degrees * (Math.PI / 180);
    };

    // Convert a quantity to a percentage.
    self.convertToPercent = function (quantity, maxQuantity) {
        console.debug("Checking percent for " + quantity + " and max " + maxQuantity);
        var result = 0;
        if (maxQuantity === 0) {
            result = 0; // prevent a divide by zero
        } else {
            result = quantity / maxQuantity;
        }
        return result;
    };

    // Convert a percentage to degrees for a gauge, where 0  is the far
    // left of the gauage, and 180 is the far right.
    self.convertToDegrees = function (percentage) {
        return percentage * 180 - 90;
    };

    self.valueToPoint = function(value, factor, radius, range) {
        var len = radius * factor;
        var inRadians = self.valueToRadians(value, range);
        var point = {
            x: radius - len * Math.cos(inRadians),
            y: radius - len * Math.sin(inRadians)
        };

        return point;
    };

    self.valueToDegrees = function(value, range) {
        return value / range * 180;
    };

    self.valueToRadians = function(value, range) {
        return self.valueToDegrees(value, range) * Math.PI / 180;
    };
};
_nex.mathHelper = new MathHelper();

function indicator(config) {
    return function () {
        var radius = config.height-10;
        var tau = 2 * Math.PI;
        var endingAngle = config.endingAngle;
        var arc = d3.arc()
                .outerRadius(radius - 18)
                .innerRadius(radius - config.thickness-30)
                .startAngle(0);

        var svg = config.svg
            .append("g")
            .attr("transform", "translate(" + radius + "," + radius + ")")

        var indicator = svg.append("path")
                .datum({ endAngle: 0.003 * tau })
                .style("fill", config.color)
                .attr("d", arc)
                .call(move, 2500)

        function move(selection, duration) {
            selection.transition()
                .ease(d3.easeCircleOut)
                .duration(duration)
                .attrTween("transform", function () {
                    return d3.interpolateString("rotate(-90)", "rotate(" + endingAngle + ")");
                });
        }
    };
}

// Used to put a Gauge on an SVG.
function Gauge(svg, // the SVG that has been created, and Gauge depends on
    mathHelper, // utility helper the Gauge depends on
    indicatorValue, // e.g. 0.15
    maxValue,  // e.g. 0.30
    width, // e.g. 300 (optional, defaults to 300)
    gaugeColor, // hex color for the gauge
    indicatorColor, yellowStart, greenStart, parentElement) { // default hex color for the indicator
    
    var self = this;

    // the gauges use scalable vector graphics
    // we need the colors because they can't be set in the CSS
    self.HEX_COLOR_GREEN = "#00ff00";
    self.HEX_COLOR_YELLOW = "#ffff00";
    self.HEX_COLOR_RED = "#ff0000";
    self.HEX_COLOR_INDICATOR = "#000000";

    self.yellowStart = yellowStart || 0.00;
    self.greenStart = greenStart || 0.75;
    self.parentElement = parentElement;
    self.getColor = function (gaugeValue) {
        console.debug("getColor", gaugeValue);
        var result;
        if (gaugeValue >= self.greenStart) {
            result = self.HEX_COLOR_GREEN;
        } else if (gaugeValue >= self.yellowStart) {
            result = self.HEX_COLOR_YELLOW;
        } else {
            result = self.HEX_COLOR_RED;
        }
        console.debug("getColor", result);
        return result;
    };

    // svg element dependency
    self.svg = svg;
    if (!self.svg) {
        throw ("Missing dependency svg");
    }

    // math dependency
    self.mathHelper = mathHelper;
    if (!self.mathHelper) {
        throw ("Missing dependency mathHelper");
    }

    // default width
    self.width = width;
    if (!self.width) {
        self.width = 300;
    }

    // default to light blue
    self.gaugeColor = gaugeColor;
    if (!self.gaugeColor) {
        self.gaugeColor = "#dde9f7";
    }

    // defualt to dark blue
    self.indicatorColor = indicatorColor;
    if (!self.indicatorColor) {
        self.indicatorColor = "#4281a4";
    }

    // Set the radius to width over 2.
    self.radius = width / 2;
    self.thickness = 30;

    // Helper method for drawing an arc.
    self.createArc = function (startAngel, endAngel) {
        console.debug("Creating arc from " + startAngel + " to " + endAngel);
        return d3.arc()
            .outerRadius(self.radius)
            .innerRadius(self.radius - self.thickness)
            .startAngle(self.mathHelper.degreesToRadians(startAngel))
            .endAngle(self.mathHelper.degreesToRadians(endAngel));
    };

    self.addArc = function (arc, color, svg) {
        return svg.append('path')
            .attr('d', arc).attr('fill', color)
            .attr('transform', 'translate('
                    + self.radius + ',' + self.radius + '), scale(1, 1)');
    };

    // Create an arc from -90 degrees to positive 90 degrees
    self.addArc(self.createArc(-90, 90), self.gaugeColor, self.svg);

    //create yellow band
    self.addArc(self.createArc(-90, 0), self.HEX_COLOR_YELLOW, self.svg);
    //create green band
    self.addArc(self.createArc(0, 90), self.HEX_COLOR_GREEN, self.svg);

    // For our purposes, 15% upsell is 50% of the guage for example.
    var color = self.HEX_COLOR_INDICATOR;
    
    var percent = self.mathHelper.convertToPercent(indicatorValue, maxValue);
    var degrees = self.mathHelper.convertToDegrees(percent);

    if (degrees > 90) { degrees = 90;}

    //static indicator
    //self.addArc(self.createArc(degrees, degrees+1), self.HEX_COLOR_INDICATOR, self.svg);

    drawTicks(self.svg, "#000000", 3, 10, 0, .2, 150);

    var myIndicator = indicator({ width: 320, height: 160, container: "#upsell_container", id: "loader", endingAngle: degrees -.5, svg: self.svg, thickness: self.thickness, color: self.HEX_COLOR_INDICATOR });
    myIndicator();
    
}


// Draw the tick marks 
function drawTicks(svg, color, majorTicks, minorTicks, minValue, maxValue, radius) {
    var ticksContainer = svg.append("svg:g").attr("class", "ticksContainer");
    //var fontSize = Math.round(this.config.size / 16);
    var range = maxValue - minValue;
    
    var majorDelta = (maxValue - minValue) / (majorTicks - 1);

    for (var major = minValue; major <= maxValue; major += majorDelta) {
        var minorDelta = majorDelta / minorTicks;
        for (var minor = major + minorDelta; minor < Math.min(major + majorDelta, maxValue) ; minor += minorDelta) {
            var minorpoint1 = _nex.mathHelper.valueToPoint(minor, 0.9, radius, range);
            var minorpoint2 = _nex.mathHelper.valueToPoint(minor, 1, radius, range);

            ticksContainer.append("svg:line")
                        .attr("x1", minorpoint1.x)
                        .attr("y1", minorpoint1.y)
                        .attr("x2", minorpoint2.x)
                        .attr("y2", minorpoint2.y)
                        .style("stroke", color)
                        .style("stroke-width", "1px");
        }

        var majorpoint1 = _nex.mathHelper.valueToPoint(major, 0.85, radius, range);
        var majorpoint2 = _nex.mathHelper.valueToPoint(major, 1, radius, range);

        ticksContainer.append("svg:line")
                    .attr("x1", majorpoint1.x)
                    .attr("y1", majorpoint1.y)
                    .attr("x2", majorpoint2.x)
                    .attr("y2", majorpoint2.y)
                    .style("stroke", color)
                    .style("stroke-width", "2px");

        //if (major == minValue || major == maxValue) {
        //    var point = _nex.mathHelper.valueToPoint(major, 0.63, radius, range);

        //    ticksContainer.append("svg:text")
        //                .attr("x", point.x)
        //                .attr("y", point.y)
        //                .attr("dy", fontSize / 3)
        //                .attr("text-anchor", major == minValue ? "start" : "end")
        //                .text(major)
        //                .style("font-size", fontSize + "px")
        //                .style("fill", color)
        //                .style("stroke-width", "0px");
        //}
    }
};

// Used to put a label on the SVG.
function Label(svg, config, value) {
    var self = this;
    self.svg = svg;
    self.config = config;
    self.value = value;

    self.create = function () {
        var svg = self.svg;
        var config = self.config;
        var indicatorValue = self.value;

        var c = {
            x: config.width / 2,
            y: config.height / 2 + config.label.yoffset,
            unit: config.label.unit,
            label: {
                text: config.label.labelText.text,
                yoffset: config.label.labelText.yoffset
            },
            value: indicatorValue || config.value.initialvalue
        };

        var text = svg.append('text')
            .attr("x", c.x)
            .attr("y", c.y)
            .attr("text-anchor", "middle")
            .attr("alignment-baseline", "middle")
            //.attr("font-family", "sans-serif")
            .attr("class", "beastieHeading")
            //.attr("class", "h1");

        //add the value
        var label = text.append('tspan')
            //.attr("class", "h1")
            .text(c.value); 

        //add the % sign
        text.append('tspan')
            //.attr('class', 'h1')
            .text(c.unit);
            //.attr('fill', '#333333');

        //add additional text underneath
        text = svg.append('text')
            .attr("x", c.x)
            .attr("y", c.y + c.label.yoffset)
            .attr("text-anchor", "middle")
            .attr("alignment-baseline", "central")
            //.attr("font-family", "sans-serif")
            //.attr('fill', '#444444')
            .attr("class", "beastieSubHeading");

        text.text(c.label.text);

        return label;
    };

}