/// <reference path="Libs/jquery-1.10.2.min.js" />


function sortString(p1,p2) {
	
		let fa = p1.disp.toLowerCase(),
			fb = p2.disp.toLowerCase();

		if (fa < fb) {
			return -1;
		}
		if (fa > fb) {
			return 1;
		}
		return 0;
}

var ViewModelOptionsServer = {
	paymentprocessors: [
		{ disp: "", val: "" },
		{ disp: "Auth Only", val: "NEXTEP.POP.Server.Payment.AuthOnly" },
		{ disp: "Authorize.NET", val: "NEXTEP.POP.Server.Payment.AuthorizeNet" },
		{ disp: "Demo", val: "NEXTEP.POP.Server.Payment.DemoPayment" },
		{ disp: "First Data (Swipe)", val: "NEXTEP.POP.Server.Payment.FirstDataSwipe" },
		{ disp: "Jet Pay", val: "NEXTEP.POP.Server.Payment.JetPay" },
		{ disp: "Mercury Pay", val: "NEXTEP.POP.Server.Payment.Mercury.MercuryPayProcessor" },
		{ disp: "viaKlix", val: "NEXTEP.POP.Server.Payment.NOVA" },
		{ disp: "FreedomPay Freeway", val: "NEXTEP.POP.Server.Payment.Freewayv311cc" },
		{ disp: "FreedomPay HPC", val: "NEXTEP.POP.Server.Payment.FreedomPayHPC" },
		{ disp: "CardConnect Swipe", val: "NEXTEP.POP.Server.Payment.CardConnectSwipe" },
		{ disp: "Merchantware46 (Genius) ", val: "NEXTEP.POP.Server.Payment.Merchantware46" }
	].sort((p1, p2) => sortString(p1,p2)),

	pctypes: [
		{ disp: "", val: "" },
		{ disp: "DMD (Flash)", val: "DDMD" },
		{ disp: "POS (WPF)", val: "EOS" },
		{ disp: "Kiosk (Flash)", val: "Local" },
		{ disp: "MenuBoard (Flash)", val: "MenuBoard" },
		{ disp: "OMS (ODS)", val: "ODS" },
		{ disp: "OMS (WPF)", val: "OMS" },
		{ disp: "OSM (Flash)", val: "Status" },
		{ disp: "TMS (Flash)", val: "TMS" },
		{ disp: "DTD (Flash)", val: "ETD" },
		{ disp: "Kiosk (UX)", val: "Kiosk" },
        { disp: "DMD (UX)", val: "DMD" }
	],

	hardwaretypes: [
		{ disp: "", val: "" },
		{ disp: "BX", val: "BX" },
		{ disp: "CX", val: "CX" },
		{ disp: "CXC", val: "CXC" },
		{ disp: "DT", val: "DT" },
        { disp: "ELO32", val: "ELO32" },
		{ disp: "KX", val: "KX" },
		{ disp: "MX", val: "MX" },
        { disp: "TABLET", val: "TABLET" },
        { disp: "TD14", val: "TD14" },
		{ disp: "TD15", val: "TD15" },
		{ disp: "TD18", val: "TD18" },
		{ disp: "ML", val: "ML" },
		{ disp: "BH", val: "BH" },
        { disp: "X22", val: "X22" }
	],

	logginglevel: [
		{ disp: "", val: "" },
		{ disp: 'Informational', val: '1' },
		{ disp: 'Debug', val: '2' }
	],

	FoundationImportSources: [
		{ disp: "", val: "" },
		{ disp: "Text", val: "text" },
		{ disp: "MICROS 3700", val: "micros3700" },
		{ disp: "MICROS 9700", val: "micros9700" },
		{ disp: "MICROS Simphony", val: "micros-simphony-v1" },
		{ disp: "InfoGenesis TPG", val: "revaltiontpg" },
		{ disp: "Mettler Toledo", val: "mettlertoledo" },
		{ disp: "PLUM", val: "plum" },
		{ disp: "Xoikos", val: "xoikos" },
		{ disp: "Xpient - Parallel Order Interface v2.0", val: "xpient" },
		{ disp: "Subway", val: "subway" },
        { disp: "Omnivore", val: "omnivore" },
        { disp: "Revel", val: "revel" }
	].sort((p1, p2) => sortString(p1, p2)),

	DeliImportSources: [
		{ disp: "", val: "" },
		{ disp: 'Text', val: 'text' },
		{ disp: 'PLUM', val: 'plum' },
		{ disp: 'Scale Vision', val: 'scalevision' },
		{ disp: 'Mettler Toledo', val: 'mettlertoledo' },
		{ disp: 'ADC InterScale', val: 'adcinterscale' },
		{ disp: 'ADC InterScale Text', val: 'adcinterscaletext' }
	],

	conflictresolutions: [
		{ disp: "", val: "" },
		{ disp: "Add and Update", val: "AddAndUpdate" },
		{ disp: "Add Only", val: "AddOnly" },
		{ disp: "Update Only", val: "UpdateOnly" },
		{ disp: "Remove (Warning!)", val: "Remove" }
	].sort((p1, p2) => sortString(p1, p2)),

	sourcefiletypes: [
		{ disp: "", val: "" },
		{ disp: "Object", val: "Object" },
		{ disp: "Tab", val: "Tab" },
		{ disp: "CSV", val: "CSV" },
		{ disp: "Pipe", val: "Pipe" },
		{ disp: "Plum", val: "" },
		{ disp: "ScaleVision", val: "ScaleVision" },
		{ disp: "FileParserDBF", val: "FileParserDBF" },
		{ disp: "MettlerToledo", val: "MettlerToledo" },
		{ disp: "ADCInterScale", val: "ADCInterScale" },
		{ disp: "ADCInterScaleText", val: "ADCInterScaleText" }
		
	].sort((p1, p2) => sortString(p1, p2)),

	loyaltyinterfacetypes: [
		{ disp: "None", val: "" },
		{ disp: "Demo", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.DemoLoyalty" },
		{ disp: "Givex", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.GiveX" },
		{ disp: "Micros 9700 SIM", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.Micros9700SIM" },
		{ disp: "GVCLoyalty", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.GVC.GVCLoyalty" },
		{ disp: "iCare (legacy)", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.iCare" },
		{ disp: "iCareCRM (new supports Gift)", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.iCareCRM.iCareLoyalty" },
		{ disp: "IGTLoyalty", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.IGT.IGTLoyalty" },
		{ disp: "MOHLoyalty", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.MOH.MOHLoyalty" },
		{ disp: "SNCLoyalty", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.SNC.SNCLoyalty" },
		{ disp: "ACSCLoyalty", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.ACSC.ASCSLoyalty" },
		{ disp: "Valutec", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.Valutec.ValutecLoyalty" },
		{ disp: "ValueLink", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.ValueLink.ValueLinkLoyalty" },
		{ disp: "FreedomPay v301 (Emp Deduct)", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.FreedomPay.FreeWayv301" },
		{ disp: "FreedomPay v311 (Wellness)", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.FreedomPay.FreeWayv311" },
		{ disp: "Blackboard Dec Bal", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.Blackboard.BlackboardLoyalty" },
		{ disp: "Blackboard Meal Count", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.Blackboard.BlackboardLoyaltyMeal" },
		{ disp: "Greektown Casino", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.GRK.GRKLoyalty" },
        { disp: "JACK Entertainment (Flash Kiosk)", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.JAC.JACLoyalty" },
		{ disp: "JACK Entertainment (UX Kiosk)", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.JAC.JACLoyaltyUX" },
		{ disp: "Paytronix Loyalty", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.PaytronixLoyalty" },
		{ disp: "Paytronix Gift Cards", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.Paytronix.PaytronixGift" },
		{ disp: "Mercury Gift Web", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.Mercury.MercuryLoyaltyWeb" },
		{ disp: "Mercury Gift Device (dsiPDCX)", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.Mercury.MercuryLoyaltyDevice" },
		{ disp: "Subway SPM", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.SubwaySPM.SPMLoyaltyDevice" },
		{ disp: "Cedar Fair", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.CDR.CDRLoyalty" },
		{ disp: "Cedar Fair Passholder", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.CDR.CDRPassholder" },
		{ disp: "Quickcharge", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.MEM.QuickchargeLoyalty" },
		{ disp: "Quickcharge 2.1.1", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.MMH.QuickchargeLoyalty" },
		{ disp: "LevelUp", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.LevelUp.LevelUpLoyalty" },
		{ disp: "TouchNet OneCard (Heartland)", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.Heartland.OneCardv6915" },
        { disp: "USConnect", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.USConnect.USConnectLoyalty" },
        { disp: "CDL Thrive Loyalty v1", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.CDL.CDLThriveLoyaltyV1" },
        { disp: "UGryd V2 (current CBORD API) ", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.CBORD.UGrydV2" },
		{ disp: "UGryd (legacy CBORD)", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.CBORD.UGryd" },
        { disp: "CBORD Odyssey Debit (legacy CBORD)", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.CBORD.OdysseyDebit" },
        { disp: "Chase Pay FCC", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.Chase.ChasePayFCC" },
        { disp: "Punchh", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.Punchh.PunchhV1" },
		{ disp: "Paypal Loyalty", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.PayPal.PayPalLoyalty" },
		{ disp: "SDX Cedar Valley Loyalty", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.SDX.SDXCedarValleyLoyalty" },
		{ disp: "DataCandy", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.DataCandy.DataCandyLoyalty" },
		{ disp: "ACE Beanstalk Loyalty (XOO)", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.ACE.BeanstalkLoyalty" },
		{ disp: "Atrium", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.Atrium.Atrium" },
        { disp: "QuickChargev371", val: "NEXTEP.POP.Server.POSInterface.LoyaltyInterface.QuickCharge.QuickChargeLoyaltyV371" },
		{ disp: "Xenial XPR", val: "NEXTEP.POP.Server.POSInterface.Xenial.XprLoyalty" },
		{ disp: "Xenial XGL Gift", val: "NEXTEP.POP.Server.POSInterface.Xenial.XglLoyaltyGift" },
		{ disp: "Xenial XGL Loyalty Rewards", val: "NEXTEP.POP.Server.POSInterface.Xenial.XglLoyaltyRewards" }
	],

	lockerinterfacetypes: [
        { disp: "Demo", val: "NEXTEP.POP.Server.Lockers.DemoLocker"},
		{ disp: "Apex", val: "NEXTEP.POP.Server.Lockers.ApexLockers" },
		{ disp: "Ondo", val: "NEXTEP.POP.Server.Lockers.OndoLockers" }
	],

	lockerondopingenerationtypes: [
		{ disp: "AUTO_GENERATED_PIN", val: "AUTO_GENERATED_PIN" },
		{ disp: "ORDER_NUMBER", val: "ORDER_NUMBER" }
	],

	loyaltyinterfacestates: [
        { disp: "", val: "" },
        { disp: "LOYALTY", val: "LOYALTY" },
		{ disp: "LOYALTY2", val: "LOYALTY2" }
	],

	paytronixuses:[
        { disp: "loyalty", val: "loyalty" },
        { disp: "gift", val: "gift"}
	],


    posinterfaces: [
        { disp: "None", val: "NEXTEP.POP.Server.POSInterface.NEXTEPPOS" },
        { disp: "MICROS 9700", val: "NEXTEP.POP.Server.POSInterface.MICROS.MICROS9700v306" },
        { disp: "MICROS 9700 Chesapeake", val: "NEXTEP.POP.Server.POSInterface.MICROS.MICROS9700v306Chk" },
        { disp: "MICROS 9700 Cherokee", val: "NEXTEP.POP.Server.POSInterface.MICROS.MICROS9700v306CNE" },
        { disp: "MICROS 9700 Rivers", val: "NEXTEP.POP.Server.POSInterface.MICROS.MICROS9700v306RIV" },
        { disp: "MICROS 9700 Boomtown", val: "NEXTEP.POP.Server.POSInterface.MICROS.MICROS9700v306BTB" },
        { disp: "MICROS 9700 Grand Victoria", val: "NEXTEP.POP.Server.POSInterface.MICROS.MICROS9700v306GVC" },
        { disp: "MICROS 9700 University Of Oklahoma", val: "NEXTEP.POP.Server.POSInterface.MICROS.MICROS9700v306UOK" },
        { disp: "MICROS 9700 3.0.7", val: "NEXTEP.POP.Server.POSInterface.MICROS.MICROS9700v307" },
        { disp: "MICROS 9700 3.0.7 Chesapeake", val: "NEXTEP.POP.Server.POSInterface.MICROS.MICROS9700v307CHK" },
        { disp: "MICROS 9700 3.0.7 Mohegan", val: "NEXTEP.POP.Server.POSInterface.MICROS.MICROS9700v307MOH" },
        { disp: "MICROS 9700 3.0.7 UOK", val: "NEXTEP.POP.Server.POSInterface.MICROS.MICROS9700v307UOK" },
        { disp: "MICROS 9700 3.0.8 UOK", val: "NEXTEP.POP.Server.POSInterface.MICROS.MICROS9700v308UOK" },
        { disp: "MICROS 9700 3.0.8", val: "NEXTEP.POP.Server.POSInterface.MICROS.MICROS9700v308" },
        { disp: "MICROS 9700 3.0.9", val: "NEXTEP.POP.Server.POSInterface.MICROS.MICROS9700v309" },
        { disp: "MICROS 9700 3.0.8 Chesapeake", val: "NEXTEP.POP.Server.POSInterface.MICROS.MICROS9700v308CHK" },
        { disp: "MICROS 9700 3.0.9 Chesapeake", val: "NEXTEP.POP.Server.POSInterface.MICROS.MICROS9700v309CHK" },
        { disp: "Micros 3700 Web Service", val: "NEXTEP.POP.Server.POSInterface.MICROS.MICROS3700" },
        { disp: "Micros 3700 COM", val: "NEXTEP.POP.Server.POSInterface.MICROS.MICROS3700COM" },
        { disp: "Micros Simphony V1.x", val: "NEXTEP.POP.Server.POSInterface.MICROS.MICROSSimphonyv1" },
        { disp: "Micros Simphony V1.x Cedar Fair", val: "NEXTEP.POP.Server.POSInterface.MICROS.MICROSSimphonyv1CDR" },
		{ disp: "Oracle Simphony (Micros)", val: "NEXTEP.POP.Server.POSInterface.MICROS.MICROSSimphonyv25" },
        { disp: "SpeedLine Tacotime", val: "NEXTEP.POP.Server.POSInterface.SpeedLine.SpeedLineV2" },
        { disp: "SpeedLine", val: "NEXTEP.POP.Server.POSInterface.SpeedLine.SpeedLineV27" },
        { disp: "InfoGenesis", val: "NEXTEP.POP.Server.POSInterface.InfoGenesis.RevelationTPG" },
        { disp: "InfoGenesis v44k", val: "NEXTEP.POP.Server.POSInterface.InfoGenesis.RevelationTPGv44x" },
        { disp: "Nus POS", val: "NEXTEP.POP.Server.POSInterface.NEXTEPPOSNUS" },
        { disp: "Whole Foods Market", val: "NEXTEP.POP.Server.POSInterface.WFM.WFMeStorev10" },
        { disp: "Whole Foods Market IBM 4690", val: "NEXTEP.POP.Server.POSInterface.WFM.WFMIBM4690" },
        { disp: "Whole Foods Market (auth.net)", val: "NEXTEP.POP.Server.POSInterface.WFM.WFMeStorev20" },
        { disp: "Whole Foods Market IBM 4690 (auth.net)", val: "NEXTEP.POP.Server.POSInterface.WFM.WFMIBM4690V2" },
		{ disp: "Wind Creek", val: "NEXTEP.POP.Server.POSInterface.NEXTEPPOSWND" },
		{ disp: "Subway Fresh", val: "NEXTEP.POP.Server.POSInterface.Subway.SubwayFreshV1" },
        { disp: "Subway SPM", val: "NEXTEP.POP.Server.POSInterface.Subway.SubwaySPM" },
		{ disp: "Subway SPMRO", val: "NEXTEP.POP.Server.POSInterface.Subway.SubwaySPMRO" },
        { disp: "Xoikos", val: "NEXTEP.POP.Server.POSInterface.Xoikos.Xoikos" },
        { disp: "Micros 3700 OSU", val: "NEXTEP.POP.Server.POSInterface.MICROS.MICROS3700OSU" },
        { disp: "Xpient - Parallel Order Interface v2.0", val: "NEXTEP.POP.Server.POSInterface.Xpient.ParallelOrder" },
        { disp: "IBM 4690", val: "NEXTEP.POP.Server.POSInterface.IBM.IBM4690" },
        { disp: "Omnivore", val: "NEXTEP.POP.Server.POSInterface.Omnivore.OmnivoreV1" },
		{ disp: "Revel", val: "NEXTEP.POP.Server.POSInterface.Revel.Revel" },
		{ disp: "Xenial", val: "NEXTEP.POP.Server.POSInterface.Xenial.XenialV1" }
	].sort((p1, p2) => sortString(p1, p2)),

	priceformulatypes: [
		{ disp: "", val: "" },
		{ disp: "Standard", val: "NEXTEP.PriceFormula.StandardPriceFormula" },
		{ disp: "Canada Sales Tax - General", val: "NEXTEP.PriceFormula.CanadaGeneralPriceFormula" },
		{ disp: "Canada Sales Tax - Ontario", val: "NEXTEP.PriceFormula.CanadaOntarioPriceFormula" },
		{ disp: "Pre Tax Discount", val: "NEXTEP.PriceFormula.PreTaxDiscountFormula" },
		{ disp: "Taco Time", val: "NEXTEP.PriceFormula.StandardPriceFormula" },
		{ disp: "Chicago Restaurant Partners", val: "NEXTEP.PriceFormula.CRPPriceFormula" },
		{ disp: "DNCItem Conslidation", val: "NEXTEP.PriceFormula.DNCItemConsPriceFormula" },
		{ disp: "Ohio Sales Tax", val: "NEXTEP.PriceFormula.OhioPriceFormula" },
		{ disp: "All Or Nothing Sales Tax", val: "NEXTEP.PriceFormula.AllOrNothingTaxFormula" },
		{ disp: "SNC Price Formula", val: "NEXTEP.PriceFormula.SNCPriceFormula" },
		{ disp: "Colorado Public Improvement Fee", val: "NEXTEP.PriceFormula.ColoradoPriceFormula" },
        { disp: "California Price Formula", val: "NEXTEP.PriceFormula.CaliforniaPriceFormula" },
        { disp: "California Price Formula - San Francisco", val: "NEXTEP.PriceFormula.CaliforniaSanFranPriceFormula" },
		{ disp: "Cook County Price Formula", val: "NEXTEP.PriceFormula.CookCountyPriceFormula" },
		{ disp: "Legacy Canada", val: "NEXTEP.PriceFormula.CanadaPriceFormula" }
	].sort((p1, p2) => sortString(p1, p2)),

	drivers: [
		{ disp: "", val: "" },
        { disp: "HP H300", val: "HP H300" },
        { disp: "Epson TM-T88", val: "Epson TM-T88" },
		{ disp: "Epson TM-L90", val: "Epson TM-L90" },
		{ disp: 'Zebra TTP WMI', val: 'Zebra TTP WMI' },
		{ disp: 'Epson TM-T88 ESC', val: 'Epson TM-T88 ESC' },
		{ disp: 'Epson TM-L90 ESC', val: 'Epson TM-L90 ESC' },
        { disp: 'File (.txt)', val: 'File' },
		{ disp: "Windows", val: "Windows" }
	],

	checkids: [
		{ disp: "", val: "NotSet" },
		{ disp: "PcId", val: "PcId" },
		{ disp: "Name", val: "Name" },
		{ disp: "EmployeeId", val: "EmployeeId" }
	],

	revenuecenters: [
		{ disp: "", val: "NotSet" },
		{ disp: "PcId", val: "PcId" },
		{ disp: "Name", val: "Name" },
		{ disp: "EmployeeId", val: "EmployeeId" }
	],

	microsordertypes: [
		{ disp: "Dine In", val: "DINEIN" },
		{ disp: "Take Out", val: "TAKEOUT" }
	],

	
	times: [
		'', '00:00', '00:15', '00:30', '00:45',
		'01:00', '01:15', '01:30', '01:45',
		'02:00', '02:15', '02:30', '02:45',
		'03:00', '03:15', '03:30', '03:45',
		'04:00', '04:15', '04:30', '04:45',
		'05:00', '05:15', '05:30', '05:45',
		'06:00', '06:15', '06:30', '06:45',
		'07:00', '07:15', '07:30', '07:45',
		'08:00', '08:15', '08:30', '08:45',
		'09:00', '09:15', '09:30', '09:45',
		'10:00', '10:15', '10:30', '10:45',
		'11:00', '11:15', '11:30', '11:45',
		'12:00', '12:15', '12:30', '12:45',
		'13:00', '13:15', '13:30', '13:45',
		'14:00', '14:15', '14:30', '14:45',
		'15:00', '15:15', '15:30', '15:45',
		'16:00', '16:15', '16:30', '16:45',
		'17:00', '17:15', '17:30', '17:45',
		'18:00', '18:15', '18:30', '18:45',
		'19:00', '19:15', '19:30', '19:45',
		'20:00', '20:15', '20:30', '20:45',
		'21:00', '21:15', '21:30', '21:45',
		'22:00', '22:15', '22:30', '22:45',
		'23:00', '23:15', '23:30', '23:45'
	],

	frequencytimes: [
		'15', '30', '45', '60', '75', '90',
        '105', '120', '135', '150', '165',
        '180', '195', '210', '225', '240',
        '255', '270', '285', '300', '315',
        '330', '345', '360', '375', '390',
        '405', '420', '435', '450', '465',
        '480', '495', '510', '525', '540',
        '555', '570', '585', '600', '615',
        '630', '645', '660', '675', '690',
        '705', '720', '735', '750', '765',
        '780', '795', '810', '825', '840',
        '855', '870', '885', '900', '915',
        '930', '945', '960', '975', '990',
        '1005', '1020', '1035', '1050', '1065',
        '1080', '1095', '1110', '1125', '1140',
        '1155', '1170', '1185', '1200', '1215',
        '1230', '1245', '1260', '1275', '1290',
        '1305', '1320', '1335', '1350', '1365',
        '1380', '1395', '1410', '1425', '1440'
	],

	paymentdevicetypes: [
		{ disp: 'None', val: '' },
		{ disp: 'VeriFone eTim', val: 'NEXTEP.POP.Server.Payment.Device.Verifone_Mx915_v1' },
		{ disp: 'VeriFone Point', val: 'NEXTEP.POP.Server.Payment.Device.VerifonePointDevice' },
		{ disp: 'Tender Retail MCM', val: 'NEXTEP.POP.Server.Payment.Device.TenderRetailMCM_v4216' },
		{ disp: 'Freedompay iPP320 P2PE', val: 'NEXTEP.POP.Server.Payment.Device.FreedomPay_ingenico_iPP320' },
		{ disp: 'Freedompay iPP320 EMV P2PE', val: 'NEXTEP.POP.Server.Payment.Device.FreedomPayEMV_ingenico_iPP320' },
        { disp: 'Freedompay FCC', val: 'NEXTEP.POP.Server.Payment.Device.FreedomPayFCC' },
		{ disp: 'Mercury Pay dsiPDCX', val: 'NEXTEP.POP.Server.Payment.Device.MercuryPay_dsiPDCX' },
		{ disp: 'Subway Adyen', val: 'NEXTEP.POP.Server.Payment.Device.AdyenDevice' },
		{ disp: 'Subway SPM', val: 'NEXTEP.POP.Server.Payment.Device.SubwaySPM' },
		{ disp: 'CardConnect iPP320 Ethernet', val: 'NEXTEP.POP.Server.Payment.Device.CardConnect.CardConnect_Ethernet_iPP' },
		{ disp: 'Genius Payment Device', val: 'NEXTEP.POP.Server.Payment.Device.GeniusDevice' },
        { disp: 'DEMO ONLY Payment Device', val: 'NEXTEP.POP.Server.Payment.Device.DemoClientPaymentDevice' }
	],

	paymentmodes: [
		{ disp: 'Standard', val: '' },
		{ disp: 'No Payment', val: 'nopayment' }
	],

	bumpbars: ['', 'Keyboard', 'TG3-BB20', 'TG3-BB20-OMS', 'TG3-BB20-DTOMS'],

	origins: [
		{ disp: 'Unknown', val: '' },
		{ disp: 'Kiosk', val: 0 },
		{ disp: 'Nextep Mobile', val: 3 },
		{ disp: 'POS', val: 5 },
		{ disp: 'Drive-Thru', val: 6 },
		{ disp: 'Self-Checkout', val: 7 }
	],

	loyaltylookuptypes: [
		{ disp: 'Scan', val: 'scan' },
		{ disp: 'Phone', val: 'phone' },
		{ disp: 'Both', val: 'both' }
	],

	loyaltyrewardstypes: [
		{ disp: 'None', val: '' },
		{ disp: 'Loyalty 1', val: '1' },
		{ disp: 'Loyalty 2', val: '2' }
	],

	nexteprewardstypes: [
        { disp: 'None', val: ''},
        { disp: 'External Tender 1', val: 'generictender1' },
        { disp: 'External Tender 2', val: 'generictender2' },
        { disp: 'External Tender 3', val: 'generictender3' },
        { disp: 'External Tender 4', val: 'generictender4' },
        { disp: 'External Tender 5', val: 'generictender5' },
        { disp: 'External Tender 6', val: 'generictender6' },
        { disp: 'External Tender 7', val: 'generictender7' },
        { disp: 'External Tender 8', val: 'generictender8' },
        { disp: 'External Tender 9', val: 'generictender9' },
        { disp: 'External Tender 10', val: 'generictender10' }
	],

	nexteprewardslookuptypes: [
        { disp: 'Phone', val: 'phone' },
        { disp: 'Card (Swipe/Scan)', val: 'card' }
	],


	posordertypes: [
	 { disp: 'Dine-In', val: 'DineIn' },
	 { disp: 'Take-Out', val: 'TakeOut' },
	 { disp: 'Delivery', val: 'Delivery' },
	 { disp: 'Drive-Thru', val: 'DriveThru' }
	],

	posordertypesalt: [
	 { disp: 'Dine-In', val: '0' },
	 { disp: 'Take-Out', val: '1' },
	 { disp: 'Delivery', val: '2' },
	 { disp: 'Drive-Thru', val: '3' }
	],

	mercurydevicetypes: [
		{ disp: 'Vantiv - Verifone VX 805', val: 'VX805XPI_MERCURY_E2E' },
	    { disp: 'Vantiv - Ingenico IUC285 (EMV)', val: 'EMV_IUC285_MERCURY' },
	    { disp: 'Vantiv - Ingenico IUC285 (Swipe)', val: 'INGENICOISC250_MERCURY_E2E' },
	    { disp: 'Vantiv - TD Tablet (EMV)', val: 'EMV_MINISMART_MERCURY' },
	    { disp: 'Vantiv - TD Tablet (Swipe)', val: 'IDTSECUREHEADHID' },
	    { disp: 'Vantiv - Verifone P400 (EMV)', val: 'EMV_P400_MERCURY' },
        { disp: 'Heartland - TD Tablet', val: 'EMV_MINISMART_HEARTLAND' },
        { disp: 'Heartland - Lane 3000', val: 'EMV_LANE3000_HEARTLAND' },
        { disp: 'Heartland - IUC285', val: 'EMV_IUC285_HEARTLAND' }
    ],

	mercurydevicepadtypes: [
		{ disp: 'Verifone VX 805', val: 'VX805' },
        { disp: 'Verifone P400', val: 'P400' },
        { disp: 'Ingenico - Lane 3000', val: 'LANE3000' },
		{ disp: 'No Pad', val: '' }
	],
	cameraangles: [
	 { disp: 'Default', val: 0 },
	 { disp: '90  Degrees', val: 1 },
	 { disp: '180 Degrees', val: 2 },
	 { disp: '270 Degrees', val: 3 }
	],

	cameramodes: [
		{ disp: 'Color Web Cam', val: '0' },
	    { disp: 'Intel Realsense Color w/ IR light', val: '1' },
	    { disp: 'Intel Realsense Color No IR light', val: '4' }
	],

	orderreviewpaginationtypes: [
		{ disp: '', val: '' },
	    { disp: 'No Paging', val: 'none' },
        { disp: 'Paging (Up Down)', val: 'scroll' }
	],

	orderreviewpagesizes: [
		{ disp: '', val: '' },
	    { disp: '3', val: '3' },
        { disp: '4', val: '4' },
	    { disp: '5', val: '5' },
        { disp: '6', val: '6' },
	    { disp: '7', val: '7' },
        { disp: '8', val: '8' },
	    { disp: '9', val: '9' },
        { disp: '10', val: '10' },
	    { disp: '11', val: '11' },
        { disp: '12', val: '12' },
	    { disp: '13', val: '13' },
        { disp: '14', val: '14' },
	    { disp: '15', val: '15' },
        { disp: '16', val: '16' },
	    { disp: '17', val: '17' },
        { disp: '18', val: '18' }, 
	    { disp: '19', val: '19' },
        { disp: '20', val: '20' }
	],

	guestnameformattingtypes: [
        { disp: 'First Name Last Name', val: 'firstLast' },
        { disp: 'First Name', val: 'first' },
        { disp: 'First Name Last Initial', val: 'firstLastI' },
        { disp: 'First Initial Last Name', val: 'firstILast' }
	],

	nexteprewardspromptingtypes: [
		{ disp: 'Prompt First', val: 'promptfirst' },
	    { disp: 'Authorize First', val: 'authfirst' }
	],

	autodiscountssupportedtenders: [
		{ disp: 'Credit', val: 'credit' },
		{ disp: 'Loyalty', val: 'loyalty' },
		{ disp: 'Loyalty 2', val: 'loyalty2' },
	],

	kioskfutureordersstartingpoint: [
		{ disp: '', val: '' },
		{ disp: 'From Splash', val: 'splash' },
		{ disp: 'From Start Menu', val: 'start' },
		{ disp: 'From Splash and Start Menu', val: 'splashandstart' }
	],

	ugrydV2offlinetenderaccounttypes: [
		{ disp: '', val: '' },
		{ disp: 'Meal Plan', val: '1' },
		{ disp: 'Inclining', val: '2' },
		{ disp: 'Declining', val: '3' },
	],

	ugrydV2offlinetenderpaymentsystemtypes: [
		{ disp: '', val: '' },
		{ disp: 'Odyssey', val: '1' },
		{ disp: 'CS Gold', val: '2' },
	],

	continuousboardmodeloyaltyinterface: [
        { disp: 'Loyalty', val: '1' },
		{ disp: 'Loyalty 2', val: '2' }
	],

	quickchargev371accounttypes: [
        { disp: "", val: "" },
		{ disp: 'Payroll Deduction', val: '1' },
		{ disp: 'Prepay', val: '2' },
		{ disp: 'Billing Account', val: '3' },
		{ disp: 'Gift Card', val: '4' },
        { disp: 'Guest', val: '5' }
	],

	xenialitemnameoptions: [
		{ disp: 'Formal Name', val: '1' },
		{ disp: 'Menu Caption', val: '2' },
		{ disp: 'Item Description', val: '3' },
		{ disp: 'Short Description', val: '4' }
	],

	xenialitemdescriptionoptions: [
		{ disp: 'Formal Name', val: '1' },
		{ disp: 'Menu Caption', val: '2' },
		{ disp: 'Item Description', val: '3' },
		{ disp: 'Short Description', val: '4' }
	]
};
