describe("app", function () {

    beforeEach(function() {

    });

    it("should have an app function", function() {
        expect(app).toBeDefined();
    });


    describe("method defined tests", function () {

        // DOM querying wrappers
        it("getElement", function () { expect(app.getElement).toBeDefined(); });
        it("getElementsByName", function () { expect(app.getElementsByName).toBeDefined(); });
        it("getElementsByTagName", function () { expect(app.getElementsByTagName).toBeDefined(); });
        it("getElementsByClassName", function () { expect(app.getElementsByClassName).toBeDefined(); });
        it("getElementParent", function () { expect(app.getElementParent).toBeDefined(); });
        it("getElementPrevious", function () { expect(app.getElementPrevious).toBeDefined(); });
        it("getElementNext", function () { expect(app.getElementNext).toBeDefined(); });
        it("getAttribute", function () { expect(app.getAttribute).toBeDefined(); });

        // HTML DOM manipulation wrappers
        it("swapElements", function () { expect(app.swapElements).toBeDefined(); });
        it("createElement", function () { expect(app.createElement).toBeDefined(); });
        it("setAttribute", function () { expect(app.setAttribute).toBeDefined(); });
        it("clearContent", function () { expect(app.clearContent).toBeDefined(); });
        it("setText", function () { expect(app.setText).toBeDefined(); });
        it("appendChild", function () { expect(app.appendChild).toBeDefined(); });

        // Event wrappers
        it("addClickEventListener", function () { expect(app.addClickEventListener).toBeDefined(); });

        // JSON and XML wrappers
        it("parseHTML", function () { expect(app.parseHTML).toBeDefined(); });
        it("parseJSON", function () { expect(app.parseJSON).toBeDefined(); });
        it("parseXML", function () { expect(app.parseXML).toBeDefined(); });

        it("serializeToHTML", function () { expect(app.serializeToHTML).toBeDefined(); });
        it("serializeToJSON", function () { expect(app.serializeToJSON).toBeDefined(); });
        it("serializeToXML", function () { expect(app.serializeToXML).toBeDefined(); });

        // Logging
        it("logTrace", function () { expect(app.logTrace).toBeDefined(); });
        it("logDebug", function () { expect(app.logDebug).toBeDefined(); });
        it("logInfo", function () { expect(app.logInfo).toBeDefined(); });
        it("logWarning", function () { expect(app.logWarning).toBeDefined(); });
        it("logError", function () { expect(app.logError).toBeDefined(); });

    });

    describe("type checking", function() {

        describe("null tests", function() {
            beforeEach(function() {

            });

            it("should be able to check null", function() {
                expect(app.isNull(null)).toBe(true);
            });

            it("should know 'undefined' is not 'null'", function() {
                expect(app.isNull(undefined)).toBe(false);
            });

            it("should know empty string is not 'null'", function() {
                expect(app.isNull("")).toBe(false);
            });

            it("should know 'zero' is not 'null'", function() {
                expect(app.isNull(0)).toBe(false);
            });

            it("should know an empty object is not 'null'", function() {
                expect(app.isNull({})).toBe(false);
            });

            it("should know an empty function is still a function", function () {
                expect(app.isFunction(function () { })).toBe(true);
            });
        });

        describe("undefined tests", function() {

            it("should know 'undefined' is 'undefined'", function() {
                expect(app.isUndefined(undefined)).toBe(true);
            });

            it("should know 'null' is 'defined'", function() {
                expect(app.isDefined(null)).toBe(true);
            });

        });

        describe("boolean tests", function() {

            it("should know 'false' is of type 'boolean'", function() {
                expect(app.isBoolean(false)).toBe(true);
            });

        });

        describe("number tests", function() {

            it("should know 42 is of type 'number'", function() {
                expect(app.isNumber(42)).toBe(true);
            });

        });

        describe("string tests", function() {
            it("should know empty string is a 'string'", function() {
                expect(app.isString("")).toBe(true);
            });
        });

        describe("object tests", function() {

            it("should know object is of type 'object'", function() {
                expect(app.isObject({})).toBe(true);
            });
        });

    });
    // Parse HTML, JSON, or XML
    describe("parseHTML tests - valid HTML", function() {
        it("should return a non-null object", function() {
            var result = app.parseHTML('<!doctype html><html><head><title>Test</title></head><body><h1>Test</h1></body></html>');
            expect(result).not.toBe(null);
        });
    });
    describe("parseJSON tests - valid JSON", function() {
        it("should return a non-null object", function() {
            var result = app.parseJSON('{"buttons":[{"id":1,"title":"A"},{"id":2,"title":"B"}]}');
            expect(result).not.toBe(null);
        });
    });
    describe("parseXML tests - valid XML", function() {
        it("should return a non-null object", function() {
            var result = app.parseXML('<?xml version="1.0" encoding="utf-8" ?><root><test>This is a test.</test></root>');
            expect(result).not.toBe(null);
        });
    });

    // Invalid HTML, JSON, and XML tests.
    describe("parseHTML tests - invalid HTML", function() {
        it("should return null", function() {
            var result = app.parseHTML(undefined);
            expect(result).toBe(null);
        });
    });
    describe("parseJSON tests - invalid JSON", function() {
        it("should throw an exception for invalid JSON", function() {
            var exceptionThrown = false;
            try {
               app.parseJSON('invalid {"buttons":[{"id":1,"title":"A"},{"id":2,"title":"B"}]}');
            } catch (ex) {
                exceptionThrown = true;
            }
            expect(exceptionThrown).toBe(true);
        });
    });
    describe("parseXML tests - invalid XML", function() {
        it("should throw an exception for invalid XML", function() {
            var exceptionThrown = false;
            try {
                app.parseXML('<?xml version="1.0" encoding="utf-8" ?><root><test>This is a test.</testINVALID></root>');
            } catch (ex) {
                exceptionThrown = true;
            }
            expect(exceptionThrown).toBe(true);
        });
    });
});