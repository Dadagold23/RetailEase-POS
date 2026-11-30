<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
    xmlns:msxsl="urn:schemas-microsoft-com:xslt" exclude-result-prefixes="msxsl">
  <xsl:output method="html" indent="yes"/>

  <!--Note! Do not change the format of this file unless requested by Hunton Williams - they depend on this exact format!-->
  <xsl:template match="NewDataSet" >
      <!-- only select the "Table" children-->
      <xsl:apply-templates select="//Table"/>

      <!-- tet if erroring out, the is tag that the report engine will look for and if found won't show the report to the users-->
      <xsl:if test="count(//Table) = 0">
        No transactions found
      </xsl:if>
  </xsl:template>

  <!-- Table is the origin data -->
  <xsl:template match='Table' >
     <xsl:value-of select='./EmployeeNumber' />,<xsl:value-of select='./OrderDateTime'/>,<xsl:value-of select='./OrderNumber'/>,<xsl:value-of select='./Amount'/><xsl:text>&#10;</xsl:text>
  </xsl:template>
</xsl:stylesheet>
