

var ViewModelValidators = {};
var ViewModelDirtyFlags = {};

var ViewModelOptionsLocation = {
    odsrealtimemodes: [{ val: '0', disp: 'Order Complete' }, { val: '1', disp: 'Item/Mods Updated (Any Order Change)' }, { val: '2', disp: 'Item Complete' }],
    guestnameformats: [
		{ val: '0', disp: 'First Inital Last Name' },
		{ val: '1', disp: 'First Name Last Initial' }
    ],
    barcodes: ['Code39', 'Code128', 'EAN8', 'EAN13', 'UPCA'],
    barcodePriceAmounts: ['subtotal', 'total','groupbyitem'],
    barcodeitemvalues: ['POSID', 'price'],
    previousordersSources: [{ val: '0', disp: 'Local DB' }, { val: '1', disp: 'mynextep' }],
    assests: ['', 'numberpad', 'pinpad', 'keyboard'],
    notavailablebehaviors: ['hide', 'gray'],
    backbuttontexts: ['', 'title'],

    positionalignments: [
		{ val: '0', disp: 'Top Left' },
		{ val: '1', disp: 'Top Center' },
		{ val: '2', disp: 'Top Right' },
		{ val: '3', disp: 'Middle Left' },
		{ val: '4', disp: 'Middle Center' },
		{ val: '5', disp: 'Middle Right' },
		{ val: '6', disp: 'Bottom Left' },
		{ val: '7', disp: 'Bottom Center' },
		{ val: '8', disp: 'Bottom Right' },
		{ val: '9', disp: 'Touch' },
    ],

    positionresolutions: [
		{ val: '0', disp: '1024 x 768' },
		{ val: '1', disp: '1280 x 768' },
		{ val: '2', disp: '1366 x 768' },
		{ val: '3', disp: '1680 x 1050' },
		{ val: '4', disp: '1920 x 1080' },
		{ val: '5', disp: '768 x 1280' },
		{ val: '6', disp: '1024 x 1820' },
		{ val: '7', disp: '1080 x 1920' },
		{ val: '8', disp: '1280 x 720' },
        { val: '9', disp: '1280 x 800' }
    ],

    reachmodepositionresolutions: [
        { val: '', disp: '' },
        { val: '5', disp: '768 x 1280'},
        { val: '10', disp: '768 x 1366' },
        { val: '7', disp: '1080 x 1920'},
    ],

    reachmodepositionalignments: [
        { val: '6', disp: 'Bottom' },
        { val: '3', disp: 'Middle' },
        { val: '0', disp: 'Top' },
    ],

    cursors: ['On', 'Off', 'Hand', 'OnMouse'],

    animations: [
		{ val: '0', disp: 'Looping' },
		{ val: '1', disp: 'Static' },
		{ val: '2', disp: 'None/Custom' }
    ],

    buttons: [
		'button0',
		'button1',
		'button2',
		'button3',
		'button4',
		'button5',
		'button6',
		'button7',
		'button8',
		'button9',
		'button10'
    ],

    externaltenders: [
         { disp: 'None', val: '' },
         { disp: 'External Tender 1', val: '1' },
         { disp: 'External Tender 2', val: '2' },
         { disp: 'External Tender 3', val: '3' },
         { disp: 'External Tender 4', val: '4' },
         { disp: 'External Tender 5', val: '5' },
         { disp: 'External Tender 6', val: '6' },
         { disp: 'External Tender 7', val: '7' },
         { disp: 'External Tender 8', val: '8' },
         { disp: 'External Tender 9', val: '9' },
         { disp: 'External Tender 10', val: '10' }
    ],

    loyaltytenders: [
        { disp: 'Loyalty Tender 1', val: '1' },
        { disp: 'Loyalty Tender 2', val: '2' }
    ],

    previousordersusage: [
		{ val: 'fullscreen', disp: 'Fullscreen' },
		{ val: 'popout', disp: 'Pop Out' },
		{ val: 'both', disp: 'Both' }
    ],

    previousordersroute: [
		{ val: 'orderreview', disp: 'Order Review' },
		{ val: 'menu', disp: 'Menu' }
    ],

    previousordersmenupopout: [
		{ val: 'startmenu', disp: 'Start Menu' },
		{ val: 'orderreview', disp: 'Order Review' },
		{ val: 'both', disp: 'Both' }
    ],

    passwordstrengths: ['Weak', 'Medium', 'Strong', 'VeryStrong'],
    languages: ['English', 'Spanish', 'Mandarin'],
    nowservingmode: [{ val: '', disp: '' }, { val: '0', disp: 'On Current ETD Order' }, { val: '1', disp: 'On Kiosk Order Complete' }],
    roundingmethods: ['Bankers', 'Regular', 'Legacy', 'Midpoint', 'MidPointCeiling'],
    licensingpollingfrequencies: ['5', '10', '20', '30', '60'],
    nickelroundingmethods: [{ val: 'none', disp: 'None' }, { val: 'nearest', disp: 'Nearest Nickel' }, { val: 'lowest', disp: 'Lowest Nickel' }],
    locationcurrencies: [{ val: 'currency-us', disp: 'US' }, { val: 'currency-can', disp: 'Canadian' }, { val: 'currency-euro', disp: 'Euro' }],
    Fooposinterfacetypes: [{ val: 'NEXTEP.iOrderFast.POSInterface.LicensingAPI', disp: 'Licensing API' }, { val: 'NEXTEP.iOrderFast.POSInterface.LicensingAPIZOU', disp: 'Licensing API ZOU' }, { val: 'NEXTEP.iOrderFast.POSInterface.LicensingAPINUS', disp: 'Licensing API NUS' }, { val: 'NEXTEP.iOrderFast.POSInterface.WFM.WFMeStorev10', disp: 'WFM POS Interface' }, { val: 'NEXTEP.iOrderFast.POSInterface.LicensingAPIRLL', disp: 'Licensing API Rollplay' }, { val: 'NEXTEP.iOrderFast.POSInterface.LicensingAPISam', disp: 'Licensing API Samsung' }, { val: 'NEXTEP.iOrderFast.POSInterface.Xenial.XenialV1', disp: 'Xenial POS Interface' }],
    Dooposinterfacetypes: [{ val: 'NEXTEP.iOrderFast.POSInterface.LicensingAPI', disp: 'Licensing API' }],
    ccprocessingtypes: [{ val: 'Process', disp: 'Web Server' }, { val: 'LocalProcessing', disp: 'TM(3rd Party POS Only)' }, { val: 'PreAuth', disp: 'Web Server - Pre-Auth Only' }],
    processingtypes: [{ val: 'Process', disp: 'Web Server' }, { val: 'LocalProcessing', disp: 'TM(3rd Party POS Only)' }],
    showasapoptions: [{ disp: 'Show', val: 'true' }, { disp: 'Hide Text', val: 'false' }, { disp: 'Off', val: 'hide' }],
    alternateuis: [{ disp: 'Off', val: 'Off' }, { disp: 'Kiosk', val: 'Local' }, { disp: 'UX', val: 'Kiosk' }],
    identityproviders: [{ disp: 'NEXTEP.iOrderFast.Common.SSO.SAMLProvider,NEXTEP.iOrderFast.Common', val: 'NEXTEP.iOrderFast.Common.SSO.SAMLProvider,NEXTEP.iOrderFast.Common' }, { disp: 'NEXTEP.iOrderFast.Common.GRK.GRKProvider,NEXTEP.iOrderFast.Common', val: 'NEXTEP.iOrderFast.Common.GRK.GRKProvider,NEXTEP.iOrderFast.Common' }],
    osmposiduses: [{ val: '1', disp: 'Truncate' }, { val: '2', disp: 'Do Not Truncate' }],
    RobotOrderTypes: [
        { val: '', disp: '-None-' },
        { val: 'customtype1', disp: docCookies.getItem('customtype1name') },
        { val: 'customtype2', disp: docCookies.getItem('customtype2name') },
        { val: 'customtype3', disp: docCookies.getItem('customtype3name') },
        { val: 'customtype4', disp: docCookies.getItem('customtype4name') },
        { val: 'customtype5', disp: docCookies.getItem('customtype5name') },
        { val: 'customtype6', disp: docCookies.getItem('customtype6name') },
        { val: 'customtype7', disp: docCookies.getItem('customtype7name') },
        { val: 'customtype8', disp: docCookies.getItem('customtype8name') },
        { val: 'customtype9', disp: docCookies.getItem('customtype9name') },
        { val: 'customtype10', disp: docCookies.getItem('customtype10name') }
    ],
    //ko.binding to a static array. 
    loyaltytenderidtypes: [
        {val:'', disp:'-Select Type-'},
        { val: '1', disp: 'Meal Plan' },
        { val: '2', disp: 'Inclining' },
        { val: '3', disp: 'Declining ' },
        { val: '4', disp: 'Meal Equivalency' }
    ],
    thirdpartysynctypes: [
        { val: '', disp: '' },
        { val: '7', disp: 'Compass Cafe 360' },
        { val: '0', disp: 'Nextep Test Sync' },
        //{ val: '1', disp: 'NextepSync' },
        { val: '2', disp: 'Xenial XME (Price Format)' },
        { val: '6', disp: 'Xenial XME (Full Menu)' },
        { val: '5', disp: 'Flat File Sync' },
        { val: '8', disp: 'Vendsys Sync' }
    ]
};

