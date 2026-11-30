<?xml version="1.0" encoding="utf-8"?>
<!-- This XSLT will output the data from our default export format, the column list just needs to be set up in the array below. Sample input XML:
<?xml version="1.0" encoding="utf-16"?>
<NewDataSet>
  <Table>
    <OrderId>6d12b11e-00c8-45d2-ad46-208aaa376de2</OrderId>
    <OrderNumber>37305</OrderNumber>
    <OrderDate>2014-04-17</OrderDate>
    ...
  </Table>
  <Table>
    ...
  </Table>
  ...
</NewDataSet>
-->
  <xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
  <xsl:output method="text" />

  <xsl:variable name="delimiter" select="'&#09;'" />  <!-- Set this to "','" for a CSV or "'&#09;'" for tab delimited -->

  <!-- This array determines which fields will get pulled from the input XML and output in the delimited file -->
  <xsl:variable name="fieldArray">
    <field>CompanyIdentifier</field>
    <field>CompanyName</field>
    <field>LocationCount</field>
    <field>CompanyPosCount</field>
    <field>CompanyKioskCount</field>
    <field>CompanyOmsCount</field>
    <field>IsApproved</field>
    <field>IsSupportHold</field>
    <field>IsNextep</field>
    <field>WebsiteTheme</field>
    <field>DatabaseType</field>
    <field>CompanyFirstOrderDate</field>
    <field>CompanyLastOrderDate</field>
    <field>CompanyNumberOfOrders</field>
    <field>LocationNumber</field>
    <field>LocationName</field>
    <field>LocationPosCount</field>
    <field>LocationKioskCount</field>
    <field>LocationOmsCount</field>
    <field>AddressLine1</field>
    <field>AddressLine2</field>
    <field>City</field>
    <field>State</field>
    <field>PostalCode</field>
    <field>Country</field>
    <field>Phone</field>
    <field>GMTOffset</field>
    <field>Latitude</field>
    <field>Longitude</field>
    <field>IsFranchise</field>
    <field>LocationEmail</field>
    <field>SupportStatusText</field>
    <field>SupportLevelText</field>
    <field>SoftwareLicenseText</field>
    <field>LocationLastChangedDate</field>
    <field>LastChangedUser</field>
    <field>LastChangedUserEmail</field>
    <field>ThemeName</field>
    <field>InstallDate</field>
    <field>LocationFirstOrderDate</field>
    <field>LocationLastOrderDate</field>
    <field>LocationNumberOfOrders</field>
    <field>LastTMcontact</field>
    <field>LocationStatus</field>
    <field>DeliveryDate</field>
    <field>SoftwareExpirationDate</field>
    <field>HardwareExpirationDate</field>
    <field>LocationNotes</field>
    <field>HasPreviousOrders</field>
    <field>HasNextepMobile</field>
    <field>HasGenericTenders</field>
    <field>HasGreenReceiptKiosk</field>
    <field>HasGreenReceiptPOS</field>
    <field>HasTemperatureMonitor</field>
    <field>DeliveryStoreFee</field>
    <field>DeliveryDriverFee</field>
    <field>SoftwareVersion</field>
    <field>POSinterface</field>
    <field>PaymentInterface</field>
    <field>PaymentProcessor</field>
    <field>LoyaltyInterface</field>
    <field>RealTimeMode</field>
    <field>TMredundancy</field>
    <field>DeviceId</field>
    <field>DeviceType</field>
    <field>DeviceStatus</field>
    <field>InternalIpAddress</field>
    <field>NetworkAdapterName</field>
    <field>MACaddress</field>
    <field>ComputerName</field>
    <field>ComputerManufacturer</field>
    <field>ComputerModel</field>
    <field>ComputerMemory</field>
    <field>ComputerDomain</field>
    <field>ComputerUserName</field>
    <field>ProcessorName</field>
    <field>ProcessorCores</field>
    <field>ProcessorSpeed</field>
    <field>OperatingSystem</field>
    <field>OSversion</field>
    <field>OSserial</field>
    <field>LicenseKey</field>
    <field>SoftwareVersion</field>
    <field>LastBootTime</field>
    <field>PaymentProfile</field>
    <field>ScaleInterface</field>
    <field>MagReaderInterface</field>
    <field>BarCodeInterface</field>
    <field>BumpBar</field>
    <field>PrinterDriver</field>
    <field>HasCashMachine</field>
    <field>HasMultiCashDrawer</field>
    <field>HasPager</field>
    <field>HasCustomerDisplay</field>
    <field>HasVideoFeed</field>
    <field>HasVideoDisplay</field>
    <field>PaymentDeviceVersion</field>
  </xsl:variable>

  <xsl:param name="fields" select="document('')/*/xsl:variable[@name='fieldArray']/*" />

    
  <xsl:template match="/NewDataSet">

    <!-- output the header row -->
    <xsl:for-each select="$fields">
      <xsl:if test="position() != 1">
        <xsl:value-of select="$delimiter"/>
      </xsl:if>
      <xsl:value-of select="." />
    </xsl:for-each>

    <!-- newline after header row -->
    <xsl:text>&#10;</xsl:text>

    <xsl:apply-templates />

  </xsl:template>

 
  <!-- output the data rows -->
  <xsl:template match="/NewDataSet/Table">
    <xsl:variable name="currNode" select="." />

    <xsl:for-each select="$fields">
      <xsl:if test="position() != 1">
        <xsl:value-of select="$delimiter"/>
      </xsl:if>
      <xsl:value-of select="$currNode/*[name() = current()]" />
    </xsl:for-each>

    <!-- newline after each data row -->
    <xsl:text>&#10;</xsl:text>

  </xsl:template>

</xsl:stylesheet>
