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

  <xsl:variable name="delimiter" select=  "'&#09;'" />  <!-- Set this to "','" for a CSV or "'&#09;'" for tab delimited -->

  <!-- This array determines which fields will get pulled from the input XML and output in the delimited file -->
  <xsl:variable name="fieldArray">
    <field>MERCHANT_NAME</field>
    <field>MERCHANT_ID</field>
    <field>VENUE_NAME</field>
    <field>VENUE_ID</field>
    <field>DATE</field>
    <field>TAG_ID</field>
    <field>TAG_NAME</field>
    <field>PRODUCT_ID</field>
    <field>PRODUCT_NAME</field>
    <field>CATEGORY_ID</field>
    <field>CATEGORY_NAME</field>
    <field>PRETAX_PRICE</field>
    <field>SELL_BY_UOM</field>
    <field>WEIGHTED</field>
    <field>TAXABLE</field>
    <field>PRODUCT_DESCRIPTION</field>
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
