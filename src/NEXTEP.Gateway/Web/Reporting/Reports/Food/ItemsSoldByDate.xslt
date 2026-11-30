<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
                xmlns:msxsl="urn:schemas-microsoft-com:xslt" exclude-result-prefixes="msxsl">
  <!--&#124; = comma and &#13; = carridge return (&#10; = new line)-->
  <xsl:output method="html" indent="yes"/>

  <xsl:template match="NewDataSet">
    DATE&#124;UPC&#124;QUANTITY&#13;
    <xsl:apply-templates select="//Table"/>
    <!--<xsl:apply-templates select="//Table[0]"/>-->
    <!--<xsl:apply-templates select="//Table1"/>-->
  </xsl:template>

  <xsl:template match="NewDataSet">
    <xsl:apply-templates select="//Table"/>
  </xsl:template>


  <xsl:template match="Table">
    <xsl:call-template name='Row1'/>
  </xsl:template>

  <xsl:template name='Row1'>
    <xsl:value-of select='./fromDate'/>
    <xsl:text>&#124;</xsl:text>
    <xsl:value-of select='./posid'/>
    <xsl:text>&#124;</xsl:text>
    <xsl:text>S</xsl:text>
    <xsl:text>&#124;</xsl:text>
    <xsl:text>42</xsl:text>
    <xsl:text>&#124;</xsl:text>
    <xsl:value-of select='./totalquantity'/>
    <xsl:text>&#124;</xsl:text>
    <xsl:value-of select='format-number(./retail, "0.00")'/>
    <xsl:text>&#124;</xsl:text>
    <xsl:text>0</xsl:text>
    <xsl:text>&#124;</xsl:text>
    <xsl:text>0</xsl:text>
    <xsl:text>&#124;</xsl:text>
    <xsl:text>0</xsl:text>
    <xsl:text>&#124;</xsl:text>
    <xsl:text>0</xsl:text>
    <xsl:text>&#124;</xsl:text>
    <xsl:text>0</xsl:text>
    <xsl:text>&#124;</xsl:text>
    <xsl:text>0</xsl:text>
    <xsl:text>&#124;</xsl:text>
    <xsl:text>0</xsl:text>
    <xsl:text>&#124;</xsl:text>
    <xsl:text>0</xsl:text>
    <xsl:text>&#124;</xsl:text>
    <xsl:text>0</xsl:text>
    <xsl:text>&#124;</xsl:text>
    <xsl:value-of select='format-number(./retail, "0.00")'/>
    <xsl:text>&#124;</xsl:text>
    <xsl:choose>
      <xsl:when test="IsTaxable = 1">
    <xsl:value-of select='format-number(./tax_amt, "0.00")'/>
    </xsl:when>
    <xsl:otherwise>
      <xsl:text>0</xsl:text>
    </xsl:otherwise>
    </xsl:choose>
    <xsl:text>&#124;</xsl:text>
    <xsl:choose>
      <xsl:when test="IsTaxable = 0">
        <xsl:value-of select='format-number(./tax_amt, "0.00")'/>
      </xsl:when>
      <xsl:otherwise>
        <xsl:text>0</xsl:text>
      </xsl:otherwise>
    </xsl:choose>
    <xsl:text>&#124;</xsl:text>
    <xsl:text>&#13;</xsl:text>
  </xsl:template>

</xsl:stylesheet>
