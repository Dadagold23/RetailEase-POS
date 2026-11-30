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
    <field>LocationNumber</field>
    <field>OrderNumber</field>
    <field>RecordType</field>
    <field>OriginalOrderNumber</field>
    <field>OrderItemNumber</field>
    <field>OrderDate</field>
    <field>OrderTime</field>
    <field>FulfillmentDate</field>
    <field>Status</field>
    <field>Origin</field>
    <field>OriginDevice</field>
    <field>Cashier</field>
    <field>OrderType</field>
    <field>ItemId</field>
    <field>ItemText</field>
    <field>ItemQuantity</field>
    <field>UnitOfMeasure</field>
    <field>ItemUnitPrice</field>
    <field>TotalSalePrice</field>
    <field>DeliveryFee</field>
    <field>DeliveryFeeVoidRefund</field>
    <field>CustomerName</field>
    <field>CustomerEmail</field>
    <field>PaidCard</field>
    <field>PaymentMethod</field>
    <field>Discount</field>
    <field>Void</field>
    <field>Refund</field>
    <field>GiftCardSold</field>
    <field>GiftCardVoidRefund</field>
    <field>CreationDate</field>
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
