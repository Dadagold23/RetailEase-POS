<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
    xmlns:msxsl="urn:schemas-microsoft-com:xslt" exclude-result-prefixes="msxsl">
	<xsl:output method="html" indent="yes"/>

	<xsl:template match="NewDataSet" >
		<!--create the top of the XAML-->
		<UserControl xmlns="http://schemas.microsoft.com/winfx/2006/xaml/presentation"
             xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml"
             xmlns:mc="http://schemas.openxmlformats.org/markup-compatibility/2006"
             xmlns:d="http://schemas.microsoft.com/expression/blend/2008"
             mc:Ignorable="d" >
			<FlowDocumentScrollViewer Name="scroller"  Margin="0, 0, 0, 0" VerticalScrollBarVisibility="Hidden" IsEnabled="False" >
				<FlowDocument Focusable="False">
					<Table CellSpacing="0" FontSize="19px" FontFamily="Calibri" Foreground="White" Focusable="False" IsEnabled="False">
						<Table.Columns>
							<TableColumn />
							<TableColumn />
							<TableColumn />
						</Table.Columns>
						<TableRowGroup>

              <TableRow>
									<TableCell  FontSize="25px" TextAlignment="Center" ColumnSpan="3" Padding="0, 0, 0, 0">
										<Table Focusable="False" Margin="0, 0, 0, 0">
											<Table.Columns>
												<TableColumn />											
											</Table.Columns>
											<TableRowGroup>
												<!-- Report date/timestamp -->
												<xsl:apply-templates select="//Table6"/>
											</TableRowGroup>
										</Table>
									</TableCell>
							</TableRow>

              <TableRow>
                <TableCell ColumnSpan="3"/>
              </TableRow>

              <!-- summary numbers-->

							<!-- do the header row for each sub table and write out the sub tables-->
							<TableRow>
								<TableCell TextAlignment="Left" ColumnSpan="1" Padding="0, 0, 20, 0" >
									<Table Focusable="False" Margin="0, 0, 0, 0">
										<Table.Columns>
											<TableColumn />
											<TableColumn />
											<TableColumn />
										</Table.Columns>
										<TableRowGroup>
											<!-- order by hour-->
											<xsl:apply-templates select="//Table4"/>
										</TableRowGroup>
									</Table>
								</TableCell>


								<TableCell TextAlignment="Left" ColumnSpan="2" Padding="20, 0, 0, 0" >
									<Table Focusable="False" Margin="0, 0, 0, 0">
										<Table.Columns>
											<TableColumn />
											<TableColumn />
											<TableColumn />
										</Table.Columns>
										<TableRowGroup>

											<xsl:apply-templates select="//Table2"/>

											<TableRow>
												<TableCell ColumnSpan="3"/>
											</TableRow>

											<TableRow>
												<TableCell TextAlignment="Left" ColumnSpan="3">
													<Table Focusable="False" Margin="0, 0, 0, 0">
														<Table.Columns>
															<TableColumn />
															<TableColumn />
															<TableColumn />
															<TableColumn />
															<TableColumn />
															<TableColumn />
														</Table.Columns>
														<TableRowGroup>	
															<TableRow>
																<TableCell ColumnSpan="2">
																	<Paragraph FontWeight="Bold">Employee</Paragraph>
																</TableCell>
																<TableCell TextAlignment="Right">
																	<Paragraph FontWeight="Bold">Clock In</Paragraph>
																</TableCell>
																<TableCell TextAlignment="Right">
																	<Paragraph FontWeight="Bold">Clock Out</Paragraph>
																</TableCell>
																<TableCell TextAlignment="Right">
																	<Paragraph FontWeight="Bold">Hours</Paragraph>
																</TableCell>
																<TableCell TextAlignment="Right">
																	<Paragraph FontWeight="Bold">Overtime</Paragraph>
																</TableCell>
															</TableRow>
														</TableRowGroup>
														<TableRowGroup>
															<!-- orders by origin-->
															<xsl:apply-templates select="//Table5" />
														</TableRowGroup>
													</Table>
												</TableCell>
											</TableRow>

											<TableRow>
												<TableCell ColumnSpan="3"/>
											</TableRow>

											<TableRow>
												<TableCell TextAlignment="Left" ColumnSpan="3">
													<Table Focusable="False" Margin="0, 0, 0, 0">
														<Table.Columns>
															<TableColumn />
															<TableColumn />
														</Table.Columns>
														<TableRowGroup>	
															<TableRow>
																<TableCell TextAlignment="Left" Padding="0,0,30,0" >
																	<Paragraph FontWeight="Bold" >Transactions By Origin</Paragraph>
																	<Table Focusable="False" Margin="0,0,0,0">
																		<Table.Columns>
																			<TableColumn />
																			<TableColumn />
																			<TableColumn />
																			<TableColumn />
																		</Table.Columns>
																		<TableRowGroup>
																			<!-- orders by origin-->
																			<xsl:apply-templates select="//Table1"/>
																		</TableRowGroup>
																	</Table>
																</TableCell>

																<TableCell TextAlignment="Left" Padding="30,0,0,0" >
																	<Paragraph FontWeight="Bold" >Orders By Hour</Paragraph>
																	<Table Focusable="False" Margin="0,0,0,0">
																		<Table.Columns>
																			<TableColumn />
																			<TableColumn />
																			<TableColumn />
																		</Table.Columns>
																		<TableRowGroup>
																			<!-- order by hour-->
																			<xsl:apply-templates select="//Table"/>
																		</TableRowGroup>
																	</Table>
																</TableCell>
															</TableRow>
														</TableRowGroup>
													</Table>
												</TableCell>
											</TableRow>

										</TableRowGroup>
									</Table>
								</TableCell>
							</TableRow>
							<!-- finish off the top level XAML -->
						</TableRowGroup>
					</Table>
				</FlowDocument>
			</FlowDocumentScrollViewer>
		</UserControl>
	</xsl:template>



	<!-- summary numbers-->
	<xsl:template match='Table2' >
		<TableRow >
			<TableCell TextAlignment="Left" >
				<Paragraph FontWeight="Bold" >
          Total Transactions: <xsl:value-of select='./OrderCount'/>
				</Paragraph>
			</TableCell>
			<TableCell TextAlignment="Left" ColumnSpan="2" >
				<Paragraph FontWeight="Bold">
          Average Fulfillment Time:
					<xsl:if test="./AvgTransactionTime >= 3600">
						<xsl:value-of select="format-number(floor(./AvgTransactionTime div 3600), '0')"/>:<xsl:value-of select="format-number(floor((./AvgTransactionTime mod 3600) div 60), '00')"/>:<xsl:value-of select="format-number(./AvgTransactionTime mod 60, '00')"/>
					</xsl:if>
					<xsl:if test="3600 > ./AvgTransactionTime">
						<xsl:value-of select="format-number(floor(./AvgTransactionTime div 60), '0')"/>:<xsl:value-of select="format-number(./AvgTransactionTime mod 60, '00')"/>
					</xsl:if>
				</Paragraph>
			</TableCell>
		</TableRow>
	</xsl:template>

	<!-- padding is left, top, right, bottom-->


	<!-- orders by origin-->
	<xsl:template match='Table1' >
		<TableRow>
			<TableCell TextAlignment="Left" ColumnSpan="3" >
				<Paragraph >
					<xsl:value-of select='./Origin'/>
				</Paragraph>
			</TableCell>
			<TableCell TextAlignment="Right" Padding="0, 0, 10, 5"  >
				<Paragraph >
					<xsl:value-of select='./OrderCount'/>
				</Paragraph>
			</TableCell>
		</TableRow>
	</xsl:template>

	
	<!--Table is the orders by hour -->
	<xsl:template match='Table' >
		<TableRow>
			<TableCell TextAlignment="Left" ColumnSpan="2" >
				<Paragraph >
					<xsl:value-of select='./Time'/>:00 - <xsl:value-of select='./Time'/>:59
				</Paragraph>
			</TableCell>
			<TableCell TextAlignment="Right" Padding="0, 0, 10, 5" >
				<Paragraph >
					<xsl:value-of select='./OrderCount'/>
				</Paragraph>
			</TableCell>
		</TableRow>
	</xsl:template>

	<xsl:template match='Table5' >
		<TableRow>
			<TableCell TextAlignment="Left" ColumnSpan="2">
				<Paragraph >
					<xsl:value-of select='./EmployeeName'/>
				</Paragraph>
			</TableCell>
			<TableCell TextAlignment="Right">
				<Paragraph >
					<xsl:value-of select='./ClockInTime'/>
				</Paragraph>
			</TableCell>
			<TableCell TextAlignment="Right">
				<Paragraph>
					<xsl:choose>
						<xsl:when test="./ClockOutTime != ''">
							<xsl:value-of select='./ClockOutTime'/>
						</xsl:when>
						<xsl:otherwise>
						-
						</xsl:otherwise>
					</xsl:choose>
				</Paragraph>
			</TableCell>
			<TableCell TextAlignment="Right">
				<Paragraph >
					<xsl:value-of select='format-number(./HoursWorked, "#,##0.00")'/>
				</Paragraph>
			</TableCell>
			<TableCell TextAlignment="Right">
				<Paragraph >
					<xsl:value-of select='format-number(./OverTime, "#,##0.00")'/>
				</Paragraph>
			</TableCell>
		</TableRow>
	</xsl:template>

	<xsl:template match='Table4' >
		<TableRow>
			<TableCell TextAlignment="Left" ColumnSpan="2">
				<xsl:if test="./format = 3">
					<Paragraph FontWeight="Bold">
						<xsl:value-of select='./label'/>
					</Paragraph>
				</xsl:if>

				<xsl:if test="./format != 3">
					<Paragraph>
						<xsl:value-of select='./label'/>
					</Paragraph>
				</xsl:if>

			</TableCell>
			<TableCell TextAlignment="Right" >
				<Paragraph >
					<xsl:choose>
						<xsl:when test="./data != ''">

							<xsl:if test="./format = 0">$<xsl:value-of select='format-number(./data, "#,##0.00")'/>
							</xsl:if>
							<xsl:if test="./format = 1">
								<xsl:if test="./data mod 1.0 > 0">
									<xsl:value-of select='format-number(./data, "#,##0.00")'/>
								</xsl:if>
								<xsl:if test="./data mod 1.0 = 0">
									<xsl:value-of select='format-number(./data, "#,###")'/>
								</xsl:if>
							</xsl:if>
							<xsl:if test="./format = 2">
								<xsl:value-of select='format-number(./data * 100, "#,##0.00")'/>%</xsl:if>
							<xsl:if test="./format = 3">-</xsl:if>
							<xsl:if test="./format = 4">$<xsl:value-of select='format-number(./data, "#,##0.00")'/>
							</xsl:if>
							<xsl:if test="./format = 5">$<xsl:value-of select='format-number(./data, "#,##0.00")'/>
							</xsl:if>
						</xsl:when>
						<xsl:otherwise>
							-
						</xsl:otherwise>
					</xsl:choose>
				</Paragraph>
			</TableCell>
		</TableRow>
	</xsl:template>

	
	<!-- Report date/timestamp -->
	<xsl:template match='Table6' >
		<TableRow >
			<TableCell TextAlignment="Center" >
				<Paragraph FontWeight="Bold" >								
				As of <xsl:value-of select='./ReportDate'/>
				</Paragraph>
			</TableCell>			
		</TableRow>
	</xsl:template>
	
	
</xsl:stylesheet>