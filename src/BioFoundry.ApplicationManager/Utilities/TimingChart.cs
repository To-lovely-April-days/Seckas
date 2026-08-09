using BioFoundry.ApplicationManager.CommonModels;
using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Drawing.Charts;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle;
using DocumentFormat.OpenXml.Packaging;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Index = DocumentFormat.OpenXml.Drawing.Charts.Index;

namespace BioFoundry.ApplicationManager.Utilities
{
    public static class TimingChart
    {
        public static void CreateDrawingsPart(DrawingsPart part, string labelsFormula, string startFormula, string durationFormula, List<GraphSeriesData> graphData, uint colPosn, uint rowPosn)
        {
            double minStartTime = graphData.Select((GraphSeriesData d) => d.StartTime).Min();
            graphData.Select((GraphSeriesData d) => d.StartTime - minStartTime + d.Duration).Max();
            ChartPart chartPart = part.AddNewPart<ChartPart>("rId1");
            GenerateChartPart1Content(chartPart, labelsFormula, startFormula, durationFormula, graphData);
            GenerateChartColorStylePart1Content(chartPart.AddNewPart<ChartColorStylePart>("rId2"));
            GenerateChartStylePart1Content(chartPart.AddNewPart<ChartStylePart>("rId1"));
            GeneratePartContent(part, colPosn, rowPosn, (uint)graphData.Count);
        }

        private static void GenerateChartPart1Content(ChartPart chartPart1, string labelsFormula, string startFormula, string durationFormula, List<GraphSeriesData> graphData)
        {
            foreach (GraphSeriesData graphDatum in graphData)
            {
                Trace.WriteLine(graphDatum.Barcode + ", " + graphDatum.StartTime + ", " + graphDatum.Duration);
            }
            double num = graphData.Select((GraphSeriesData d) => d.StartTime).Min() - 0.0;
            double num2 = graphData.Select((GraphSeriesData d) => d.StartTime + d.Duration).Max() + 0.0;
            ChartSpace chartSpace = new ChartSpace();
            chartSpace.AddNamespaceDeclaration("c", "http://schemas.openxmlformats.org/drawingml/2006/chart");
            chartSpace.AddNamespaceDeclaration("a", "http://schemas.openxmlformats.org/drawingml/2006/main");
            chartSpace.AddNamespaceDeclaration("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
            chartSpace.AddNamespaceDeclaration("c16r2", "http://schemas.microsoft.com/office/drawing/2015/06/chart");
            Date1904 date = new Date1904
            {
                Val = false
            };
            EditingLanguage editingLanguage = new EditingLanguage
            {
                Val = "en-US"
            };
            RoundedCorners roundedCorners = new RoundedCorners
            {
                Val = false
            };
            AlternateContent alternateContent = new AlternateContent();
            alternateContent.AddNamespaceDeclaration("mc", "http://schemas.openxmlformats.org/markup-compatibility/2006");
            AlternateContentChoice alternateContentChoice = new AlternateContentChoice
            {
                Requires = "c14"
            };
            alternateContentChoice.AddNamespaceDeclaration("c14", "http://schemas.microsoft.com/office/drawing/2007/8/2/chart");
            DocumentFormat.OpenXml.Office2010.Drawing.Charts.Style style = new DocumentFormat.OpenXml.Office2010.Drawing.Charts.Style
            {
                Val = (byte)102
            };
            alternateContentChoice.Append(style);
            AlternateContentFallback alternateContentFallback = new AlternateContentFallback();
            DocumentFormat.OpenXml.Drawing.Charts.Style style2 = new DocumentFormat.OpenXml.Drawing.Charts.Style
            {
                Val = (byte)2
            };
            alternateContentFallback.Append(style2);
            alternateContent.Append(alternateContentChoice);
            alternateContent.Append(alternateContentFallback);
            DocumentFormat.OpenXml.Drawing.Charts.Chart chart = new DocumentFormat.OpenXml.Drawing.Charts.Chart();
            AutoTitleDeleted autoTitleDeleted = new AutoTitleDeleted
            {
                Val = false
            };
            DocumentFormat.OpenXml.Drawing.Charts.PlotArea plotArea = new DocumentFormat.OpenXml.Drawing.Charts.PlotArea();
            Layout layout = new Layout();
            BarChart barChart = new BarChart();
            BarDirection barDirection = new BarDirection
            {
                Val = BarDirectionValues.Bar
            };
            BarGrouping barGrouping = new BarGrouping
            {
                Val = BarGroupingValues.Stacked
            };
            VaryColors varyColors = new VaryColors
            {
                Val = false
            };
            BarChartSeries barChartSeries = new BarChartSeries();
            Index index = new Index
            {
                Val = 0u
            };
            Order order = new Order
            {
                Val = 0u
            };
            SeriesText seriesText = new SeriesText();
            NumericValue numericValue = new NumericValue();
            numericValue.Text = "Start Time";
            seriesText.Append(numericValue);
            ChartShapeProperties chartShapeProperties = new ChartShapeProperties();
            SolidFill solidFill = new SolidFill();
            SystemColor systemColor = new SystemColor
            {
                Val = SystemColorValues.Window,
                LastColor = "FFFFFF"
            };
            solidFill.Append(systemColor);
            Outline outline = new Outline();
            NoFill noFill = new NoFill();
            outline.Append(noFill);
            EffectList effectList = new EffectList();
            chartShapeProperties.Append(solidFill);
            chartShapeProperties.Append(outline);
            chartShapeProperties.Append(effectList);
            InvertIfNegative invertIfNegative = new InvertIfNegative
            {
                Val = false
            };
            CategoryAxisData categoryAxisData = new CategoryAxisData();
            StringReference stringReference = new StringReference();
            Formula formula = new Formula();
            formula.Text = labelsFormula;
            StringCache stringCache = new StringCache();
            PointCount pointCount = new PointCount
            {
                Val = new UInt32Value((uint)graphData.Count)
            };
            UInt32Value uInt32Value = 0u;
            List<StringPoint> list = new List<StringPoint>();
            foreach (GraphSeriesData graphDatum2 in graphData)
            {
                StringPoint stringPoint = new StringPoint();
                UInt32Value uInt32Value2 = uInt32Value;
                uInt32Value = (uint)uInt32Value2 + 1;
                stringPoint.Index = uInt32Value2;
                StringPoint stringPoint2 = stringPoint;
                NumericValue numericValue2 = new NumericValue();
                numericValue2.Text = graphDatum2.Barcode;
                stringPoint2.Append(numericValue2);
                list.Add(stringPoint2);
            }
            stringCache.Append(pointCount);
            foreach (StringPoint item in list)
            {
                stringCache.Append(item);
            }
            stringReference.Append(formula);
            stringReference.Append(stringCache);
            categoryAxisData.Append(stringReference);
            Values values = new Values();
            NumberReference numberReference = new NumberReference();
            Formula formula2 = new Formula();
            formula2.Text = startFormula;
            NumberingCache numberingCache = new NumberingCache();
            FormatCode formatCode = new FormatCode();
            formatCode.Text = "m/d/yyyy\\ h:mm";
            PointCount pointCount2 = new PointCount
            {
                Val = new UInt32Value((uint)graphData.Count)
            };
            uInt32Value = 0u;
            List<NumericPoint> list2 = new List<NumericPoint>();
            foreach (GraphSeriesData graphDatum3 in graphData)
            {
                NumericPoint numericPoint = new NumericPoint();
                UInt32Value uInt32Value3 = uInt32Value;
                uInt32Value = (uint)uInt32Value3 + 1;
                numericPoint.Index = uInt32Value3;
                NumericPoint numericPoint2 = numericPoint;
                NumericValue numericValue3 = new NumericValue();
                numericValue3.Text = graphDatum3.StartTime.ToString();
                numericPoint2.Append(numericValue3);
                list2.Add(numericPoint2);
            }
            numberingCache.Append(formatCode);
            numberingCache.Append(pointCount2);
            foreach (NumericPoint item2 in list2)
            {
                numberingCache.Append(item2);
            }
            numberReference.Append(formula2);
            numberReference.Append(numberingCache);
            values.Append(numberReference);
            BarSerExtensionList barSerExtensionList = new BarSerExtensionList();
            BarSerExtension barSerExtension = new BarSerExtension
            {
                Uri = "{C3380CC4-5D6E-409C-BE32-E72D297353CC}"
            };
            barSerExtension.AddNamespaceDeclaration("c16", "http://schemas.microsoft.com/office/drawing/2014/chart");
            OpenXmlUnknownElement openXmlUnknownElement = OpenXmlUnknownElement.CreateOpenXmlUnknownElement("<c16:uniqueId val=\"{00000000-70BA-4239-87A7-22C8AAEFDE41}\" xmlns:c16=\"http://schemas.microsoft.com/office/drawing/2014/chart\" />");
            barSerExtension.Append(openXmlUnknownElement);
            barSerExtensionList.Append(barSerExtension);
            barChartSeries.Append(index);
            barChartSeries.Append(order);
            barChartSeries.Append(seriesText);
            barChartSeries.Append(chartShapeProperties);
            barChartSeries.Append(invertIfNegative);
            barChartSeries.Append(categoryAxisData);
            barChartSeries.Append(values);
            barChartSeries.Append(barSerExtensionList);
            BarChartSeries barChartSeries2 = new BarChartSeries();
            Index index2 = new Index
            {
                Val = 1u
            };
            Order order2 = new Order
            {
                Val = 1u
            };
            SeriesText seriesText2 = new SeriesText();
            NumericValue numericValue4 = new NumericValue();
            numericValue4.Text = "Duration";
            seriesText2.Append(numericValue4);
            ChartShapeProperties chartShapeProperties2 = new ChartShapeProperties();
            SolidFill solidFill2 = new SolidFill();
            SchemeColor schemeColor = new SchemeColor
            {
                Val = SchemeColorValues.Accent2
            };
            solidFill2.Append(schemeColor);
            Outline outline2 = new Outline();
            NoFill noFill2 = new NoFill();
            outline2.Append(noFill2);
            EffectList effectList2 = new EffectList();
            chartShapeProperties2.Append(solidFill2);
            chartShapeProperties2.Append(outline2);
            chartShapeProperties2.Append(effectList2);
            InvertIfNegative invertIfNegative2 = new InvertIfNegative
            {
                Val = false
            };
            CategoryAxisData categoryAxisData2 = new CategoryAxisData();
            StringReference stringReference2 = new StringReference();
            Formula formula3 = new Formula();
            formula3.Text = labelsFormula;
            StringCache stringCache2 = new StringCache();
            PointCount pointCount3 = new PointCount
            {
                Val = new UInt32Value((uint)graphData.Count)
            };
            uInt32Value = 0u;
            list = new List<StringPoint>();
            foreach (GraphSeriesData graphDatum4 in graphData)
            {
                StringPoint stringPoint3 = new StringPoint();
                UInt32Value uInt32Value4 = uInt32Value;
                uInt32Value = (uint)uInt32Value4 + 1;
                stringPoint3.Index = uInt32Value4;
                StringPoint stringPoint4 = stringPoint3;
                NumericValue numericValue5 = new NumericValue();
                numericValue5.Text = graphDatum4.Barcode;
                stringPoint4.Append(numericValue5);
                list.Add(stringPoint4);
            }
            stringCache2.Append(pointCount3);
            foreach (StringPoint item3 in list)
            {
                stringCache2.Append(item3);
            }
            stringReference2.Append(formula3);
            stringReference2.Append(stringCache2);
            categoryAxisData2.Append(stringReference2);
            Values values2 = new Values();
            NumberReference numberReference2 = new NumberReference();
            Formula formula4 = new Formula();
            formula4.Text = durationFormula;
            NumberingCache numberingCache2 = new NumberingCache();
            FormatCode formatCode2 = new FormatCode();
            formatCode2.Text = "[h]:mm:ss";
            PointCount pointCount4 = new PointCount
            {
                Val = new UInt32Value((uint)graphData.Count)
            };
            uInt32Value = 0u;
            list2 = new List<NumericPoint>();
            foreach (GraphSeriesData graphDatum5 in graphData)
            {
                NumericPoint numericPoint3 = new NumericPoint();
                UInt32Value uInt32Value5 = uInt32Value;
                uInt32Value = (uint)uInt32Value5 + 1;
                numericPoint3.Index = uInt32Value5;
                NumericPoint numericPoint4 = numericPoint3;
                NumericValue numericValue6 = new NumericValue();
                numericValue6.Text = graphDatum5.Duration.ToString();
                numericPoint4.Append(numericValue6);
                list2.Add(numericPoint4);
            }
            numberingCache2.Append(formatCode2);
            numberingCache2.Append(pointCount4);
            foreach (NumericPoint item4 in list2)
            {
                numberingCache2.Append(item4);
            }
            numberReference2.Append(formula4);
            numberReference2.Append(numberingCache2);
            values2.Append(numberReference2);
            BarSerExtensionList barSerExtensionList2 = new BarSerExtensionList();
            BarSerExtension barSerExtension2 = new BarSerExtension
            {
                Uri = "{C3380CC4-5D6E-409C-BE32-E72D297353CC}"
            };
            barSerExtension2.AddNamespaceDeclaration("c16", "http://schemas.microsoft.com/office/drawing/2014/chart");
            OpenXmlUnknownElement openXmlUnknownElement2 = OpenXmlUnknownElement.CreateOpenXmlUnknownElement("<c16:uniqueId val=\"{00000001-70BA-4239-87A7-22C8AAEFDE41}\" xmlns:c16=\"http://schemas.microsoft.com/office/drawing/2014/chart\" />");
            barSerExtension2.Append(openXmlUnknownElement2);
            barSerExtensionList2.Append(barSerExtension2);
            barChartSeries2.Append(index2);
            barChartSeries2.Append(order2);
            barChartSeries2.Append(seriesText2);
            barChartSeries2.Append(chartShapeProperties2);
            barChartSeries2.Append(invertIfNegative2);
            barChartSeries2.Append(categoryAxisData2);
            barChartSeries2.Append(values2);
            barChartSeries2.Append(barSerExtensionList2);
            DocumentFormat.OpenXml.Drawing.Charts.DataLabels dataLabels = new DocumentFormat.OpenXml.Drawing.Charts.DataLabels();
            ShowLegendKey showLegendKey = new ShowLegendKey
            {
                Val = false
            };
            ShowValue showValue = new ShowValue
            {
                Val = false
            };
            ShowCategoryName showCategoryName = new ShowCategoryName
            {
                Val = false
            };
            ShowSeriesName showSeriesName = new ShowSeriesName
            {
                Val = false
            };
            ShowPercent showPercent = new ShowPercent
            {
                Val = false
            };
            ShowBubbleSize showBubbleSize = new ShowBubbleSize
            {
                Val = false
            };
            dataLabels.Append(showLegendKey);
            dataLabels.Append(showValue);
            dataLabels.Append(showCategoryName);
            dataLabels.Append(showSeriesName);
            dataLabels.Append(showPercent);
            dataLabels.Append(showBubbleSize);
            GapWidth gapWidth = new GapWidth
            {
                Val = (ushort)150
            };
            Overlap overlap = new Overlap
            {
                Val = (sbyte)100
            };
            AxisId axisId = new AxisId
            {
                Val = 1196671983u
            };
            AxisId axisId2 = new AxisId
            {
                Val = 1190227039u
            };
            barChart.Append(barDirection);
            barChart.Append(barGrouping);
            barChart.Append(varyColors);
            barChart.Append(barChartSeries);
            barChart.Append(barChartSeries2);
            barChart.Append(dataLabels);
            barChart.Append(gapWidth);
            barChart.Append(overlap);
            barChart.Append(axisId);
            barChart.Append(axisId2);
            DocumentFormat.OpenXml.Drawing.Charts.CategoryAxis categoryAxis = new DocumentFormat.OpenXml.Drawing.Charts.CategoryAxis();
            AxisId axisId3 = new AxisId
            {
                Val = 1196671983u
            };
            Scaling scaling = new Scaling();
            Orientation orientation = new Orientation
            {
                Val = OrientationValues.MaxMin
            };
            scaling.Append(orientation);
            Delete delete = new Delete
            {
                Val = false
            };
            AxisPosition axisPosition = new AxisPosition
            {
                Val = AxisPositionValues.Left
            };
            NumberingFormat numberingFormat = new NumberingFormat
            {
                FormatCode = "General",
                SourceLinked = true
            };
            MajorTickMark majorTickMark = new MajorTickMark
            {
                Val = TickMarkValues.None
            };
            MinorTickMark minorTickMark = new MinorTickMark
            {
                Val = TickMarkValues.None
            };
            TickLabelPosition tickLabelPosition = new TickLabelPosition
            {
                Val = TickLabelPositionValues.NextTo
            };
            ChartShapeProperties chartShapeProperties3 = new ChartShapeProperties();
            NoFill noFill3 = new NoFill();
            Outline outline3 = new Outline
            {
                Width = 9525,
                CapType = LineCapValues.Flat,
                CompoundLineType = CompoundLineValues.Single,
                Alignment = PenAlignmentValues.Center
            };
            SolidFill solidFill3 = new SolidFill();
            SchemeColor schemeColor2 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            LuminanceModulation luminanceModulation = new LuminanceModulation
            {
                Val = 15000
            };
            LuminanceOffset luminanceOffset = new LuminanceOffset
            {
                Val = 85000
            };
            schemeColor2.Append(luminanceModulation);
            schemeColor2.Append(luminanceOffset);
            solidFill3.Append(schemeColor2);
            Round round = new Round();
            outline3.Append(solidFill3);
            outline3.Append(round);
            EffectList effectList3 = new EffectList();
            chartShapeProperties3.Append(noFill3);
            chartShapeProperties3.Append(outline3);
            chartShapeProperties3.Append(effectList3);
            TextProperties textProperties = new TextProperties();
            BodyProperties bodyProperties = new BodyProperties
            {
                Rotation = -60000000,
                UseParagraphSpacing = true,
                VerticalOverflow = TextVerticalOverflowValues.Ellipsis,
                Vertical = TextVerticalValues.Horizontal,
                Wrap = TextWrappingValues.Square,
                Anchor = TextAnchoringTypeValues.Center,
                AnchorCenter = true
            };
            ListStyle listStyle = new ListStyle();
            Paragraph paragraph = new Paragraph();
            ParagraphProperties paragraphProperties = new ParagraphProperties();
            DefaultRunProperties defaultRunProperties = new DefaultRunProperties
            {
                FontSize = 900,
                Bold = false,
                Italic = false,
                Underline = TextUnderlineValues.None,
                Strike = TextStrikeValues.NoStrike,
                Kerning = 1200,
                Baseline = 0
            };
            SolidFill solidFill4 = new SolidFill();
            SchemeColor schemeColor3 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            LuminanceModulation luminanceModulation2 = new LuminanceModulation
            {
                Val = 65000
            };
            LuminanceOffset luminanceOffset2 = new LuminanceOffset
            {
                Val = 35000
            };
            schemeColor3.Append(luminanceModulation2);
            schemeColor3.Append(luminanceOffset2);
            solidFill4.Append(schemeColor3);
            LatinFont latinFont = new LatinFont
            {
                Typeface = "+mn-lt"
            };
            EastAsianFont eastAsianFont = new EastAsianFont
            {
                Typeface = "+mn-ea"
            };
            ComplexScriptFont complexScriptFont = new ComplexScriptFont
            {
                Typeface = "+mn-cs"
            };
            defaultRunProperties.Append(solidFill4);
            defaultRunProperties.Append(latinFont);
            defaultRunProperties.Append(eastAsianFont);
            defaultRunProperties.Append(complexScriptFont);
            paragraphProperties.Append(defaultRunProperties);
            EndParagraphRunProperties endParagraphRunProperties = new EndParagraphRunProperties
            {
                Language = "en-US"
            };
            paragraph.Append(paragraphProperties);
            paragraph.Append(endParagraphRunProperties);
            textProperties.Append(bodyProperties);
            textProperties.Append(listStyle);
            textProperties.Append(paragraph);
            CrossingAxis crossingAxis = new CrossingAxis
            {
                Val = 1190227039u
            };
            Crosses crosses = new Crosses
            {
                Val = CrossesValues.AutoZero
            };
            AutoLabeled autoLabeled = new AutoLabeled
            {
                Val = true
            };
            LabelAlignment labelAlignment = new LabelAlignment
            {
                Val = LabelAlignmentValues.Center
            };
            LabelOffset labelOffset = new LabelOffset
            {
                Val = (ushort)100
            };
            NoMultiLevelLabels noMultiLevelLabels = new NoMultiLevelLabels
            {
                Val = false
            };
            categoryAxis.Append(axisId3);
            categoryAxis.Append(scaling);
            categoryAxis.Append(delete);
            categoryAxis.Append(axisPosition);
            categoryAxis.Append(numberingFormat);
            categoryAxis.Append(majorTickMark);
            categoryAxis.Append(minorTickMark);
            categoryAxis.Append(tickLabelPosition);
            categoryAxis.Append(chartShapeProperties3);
            categoryAxis.Append(textProperties);
            categoryAxis.Append(crossingAxis);
            categoryAxis.Append(crosses);
            categoryAxis.Append(autoLabeled);
            categoryAxis.Append(labelAlignment);
            categoryAxis.Append(labelOffset);
            categoryAxis.Append(noMultiLevelLabels);
            DocumentFormat.OpenXml.Drawing.Charts.ValueAxis valueAxis = new DocumentFormat.OpenXml.Drawing.Charts.ValueAxis();
            AxisId axisId4 = new AxisId
            {
                Val = 1190227039u
            };
            Scaling scaling2 = new Scaling();
            Orientation orientation2 = new Orientation
            {
                Val = OrientationValues.MinMax
            };
            MaxAxisValue maxAxisValue = new MaxAxisValue
            {
                Val = num2
            };
            MinAxisValue minAxisValue = new MinAxisValue
            {
                Val = num
            };
            scaling2.Append(orientation2);
            scaling2.Append(maxAxisValue);
            scaling2.Append(minAxisValue);
            Delete delete2 = new Delete
            {
                Val = false
            };
            AxisPosition axisPosition2 = new AxisPosition
            {
                Val = AxisPositionValues.Top
            };
            MajorGridlines majorGridlines = new MajorGridlines();
            ChartShapeProperties chartShapeProperties4 = new ChartShapeProperties();
            Outline outline4 = new Outline
            {
                Width = 9525,
                CapType = LineCapValues.Flat,
                CompoundLineType = CompoundLineValues.Single,
                Alignment = PenAlignmentValues.Center
            };
            SolidFill solidFill5 = new SolidFill();
            SchemeColor schemeColor4 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            LuminanceModulation luminanceModulation3 = new LuminanceModulation
            {
                Val = 15000
            };
            LuminanceOffset luminanceOffset3 = new LuminanceOffset
            {
                Val = 85000
            };
            schemeColor4.Append(luminanceModulation3);
            schemeColor4.Append(luminanceOffset3);
            solidFill5.Append(schemeColor4);
            Round round2 = new Round();
            outline4.Append(solidFill5);
            outline4.Append(round2);
            EffectList effectList4 = new EffectList();
            chartShapeProperties4.Append(outline4);
            chartShapeProperties4.Append(effectList4);
            majorGridlines.Append(chartShapeProperties4);
            NumberingFormat numberingFormat2 = new NumberingFormat
            {
                FormatCode = "m/d/yyyy\\ h:mm",
                SourceLinked = true
            };
            MajorTickMark majorTickMark2 = new MajorTickMark
            {
                Val = TickMarkValues.None
            };
            MinorTickMark minorTickMark2 = new MinorTickMark
            {
                Val = TickMarkValues.None
            };
            TickLabelPosition tickLabelPosition2 = new TickLabelPosition
            {
                Val = TickLabelPositionValues.NextTo
            };
            ChartShapeProperties chartShapeProperties5 = new ChartShapeProperties();
            NoFill noFill4 = new NoFill();
            Outline outline5 = new Outline();
            NoFill noFill5 = new NoFill();
            outline5.Append(noFill5);
            EffectList effectList5 = new EffectList();
            chartShapeProperties5.Append(noFill4);
            chartShapeProperties5.Append(outline5);
            chartShapeProperties5.Append(effectList5);
            TextProperties textProperties2 = new TextProperties();
            BodyProperties bodyProperties2 = new BodyProperties
            {
                Rotation = -60000000,
                UseParagraphSpacing = true,
                VerticalOverflow = TextVerticalOverflowValues.Ellipsis,
                Vertical = TextVerticalValues.Horizontal,
                Wrap = TextWrappingValues.Square,
                Anchor = TextAnchoringTypeValues.Center,
                AnchorCenter = true
            };
            ListStyle listStyle2 = new ListStyle();
            Paragraph paragraph2 = new Paragraph();
            ParagraphProperties paragraphProperties2 = new ParagraphProperties();
            DefaultRunProperties defaultRunProperties2 = new DefaultRunProperties
            {
                FontSize = 900,
                Bold = false,
                Italic = false,
                Underline = TextUnderlineValues.None,
                Strike = TextStrikeValues.NoStrike,
                Kerning = 1200,
                Baseline = 0
            };
            SolidFill solidFill6 = new SolidFill();
            SchemeColor schemeColor5 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            LuminanceModulation luminanceModulation4 = new LuminanceModulation
            {
                Val = 65000
            };
            LuminanceOffset luminanceOffset4 = new LuminanceOffset
            {
                Val = 35000
            };
            schemeColor5.Append(luminanceModulation4);
            schemeColor5.Append(luminanceOffset4);
            solidFill6.Append(schemeColor5);
            LatinFont latinFont2 = new LatinFont
            {
                Typeface = "+mn-lt"
            };
            EastAsianFont eastAsianFont2 = new EastAsianFont
            {
                Typeface = "+mn-ea"
            };
            ComplexScriptFont complexScriptFont2 = new ComplexScriptFont
            {
                Typeface = "+mn-cs"
            };
            defaultRunProperties2.Append(solidFill6);
            defaultRunProperties2.Append(latinFont2);
            defaultRunProperties2.Append(eastAsianFont2);
            defaultRunProperties2.Append(complexScriptFont2);
            paragraphProperties2.Append(defaultRunProperties2);
            EndParagraphRunProperties endParagraphRunProperties2 = new EndParagraphRunProperties
            {
                Language = "en-US"
            };
            paragraph2.Append(paragraphProperties2);
            paragraph2.Append(endParagraphRunProperties2);
            textProperties2.Append(bodyProperties2);
            textProperties2.Append(listStyle2);
            textProperties2.Append(paragraph2);
            CrossingAxis crossingAxis2 = new CrossingAxis
            {
                Val = 1196671983u
            };
            Crosses crosses2 = new Crosses
            {
                Val = CrossesValues.AutoZero
            };
            CrossBetween crossBetween = new CrossBetween
            {
                Val = CrossBetweenValues.Between
            };
            valueAxis.Append(axisId4);
            valueAxis.Append(scaling2);
            valueAxis.Append(delete2);
            valueAxis.Append(axisPosition2);
            valueAxis.Append(majorGridlines);
            valueAxis.Append(numberingFormat2);
            valueAxis.Append(majorTickMark2);
            valueAxis.Append(minorTickMark2);
            valueAxis.Append(tickLabelPosition2);
            valueAxis.Append(chartShapeProperties5);
            valueAxis.Append(textProperties2);
            valueAxis.Append(crossingAxis2);
            valueAxis.Append(crosses2);
            valueAxis.Append(crossBetween);
            DocumentFormat.OpenXml.Drawing.Charts.ShapeProperties shapeProperties = new DocumentFormat.OpenXml.Drawing.Charts.ShapeProperties();
            NoFill noFill6 = new NoFill();
            Outline outline6 = new Outline();
            NoFill noFill7 = new NoFill();
            outline6.Append(noFill7);
            EffectList effectList6 = new EffectList();
            shapeProperties.Append(noFill6);
            shapeProperties.Append(outline6);
            shapeProperties.Append(effectList6);
            plotArea.Append(layout);
            plotArea.Append(barChart);
            plotArea.Append(categoryAxis);
            plotArea.Append(valueAxis);
            plotArea.Append(shapeProperties);
            PlotVisibleOnly plotVisibleOnly = new PlotVisibleOnly
            {
                Val = true
            };
            DisplayBlanksAs displayBlanksAs = new DisplayBlanksAs
            {
                Val = DisplayBlanksAsValues.Gap
            };
            DocumentFormat.OpenXml.Drawing.Charts.ExtensionList extensionList = new DocumentFormat.OpenXml.Drawing.Charts.ExtensionList();
            DocumentFormat.OpenXml.Drawing.Charts.Extension extension = new DocumentFormat.OpenXml.Drawing.Charts.Extension
            {
                Uri = "{56B9EC1D-385E-4148-901F-78D8002777C0}"
            };
            extension.AddNamespaceDeclaration("c16r3", "http://schemas.microsoft.com/office/drawing/2017/03/chart");
            OpenXmlUnknownElement openXmlUnknownElement3 = OpenXmlUnknownElement.CreateOpenXmlUnknownElement("<c16r3:dataDisplayOptions16 xmlns:c16r3=\"http://schemas.microsoft.com/office/drawing/2017/03/chart\"><c16r3:dispNaAsBlank val=\"1\" /></c16r3:dataDisplayOptions16>");
            extension.Append(openXmlUnknownElement3);
            extensionList.Append(extension);
            ShowDataLabelsOverMaximum showDataLabelsOverMaximum = new ShowDataLabelsOverMaximum
            {
                Val = false
            };
            chart.Append(autoTitleDeleted);
            chart.Append(plotArea);
            chart.Append(plotVisibleOnly);
            chart.Append(displayBlanksAs);
            chart.Append(extensionList);
            chart.Append(showDataLabelsOverMaximum);
            DocumentFormat.OpenXml.Drawing.Charts.ShapeProperties shapeProperties2 = new DocumentFormat.OpenXml.Drawing.Charts.ShapeProperties();
            SolidFill solidFill7 = new SolidFill();
            SchemeColor schemeColor6 = new SchemeColor
            {
                Val = SchemeColorValues.Background1
            };
            solidFill7.Append(schemeColor6);
            Outline outline7 = new Outline
            {
                Width = 9525,
                CapType = LineCapValues.Flat,
                CompoundLineType = CompoundLineValues.Single,
                Alignment = PenAlignmentValues.Center
            };
            SolidFill solidFill8 = new SolidFill();
            SchemeColor schemeColor7 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            LuminanceModulation luminanceModulation5 = new LuminanceModulation
            {
                Val = 15000
            };
            LuminanceOffset luminanceOffset5 = new LuminanceOffset
            {
                Val = 85000
            };
            schemeColor7.Append(luminanceModulation5);
            schemeColor7.Append(luminanceOffset5);
            solidFill8.Append(schemeColor7);
            Round round3 = new Round();
            outline7.Append(solidFill8);
            outline7.Append(round3);
            EffectList effectList7 = new EffectList();
            shapeProperties2.Append(solidFill7);
            shapeProperties2.Append(outline7);
            shapeProperties2.Append(effectList7);
            TextProperties textProperties3 = new TextProperties();
            BodyProperties bodyProperties3 = new BodyProperties();
            ListStyle listStyle3 = new ListStyle();
            Paragraph paragraph3 = new Paragraph();
            ParagraphProperties paragraphProperties3 = new ParagraphProperties();
            DefaultRunProperties defaultRunProperties3 = new DefaultRunProperties();
            paragraphProperties3.Append(defaultRunProperties3);
            EndParagraphRunProperties endParagraphRunProperties3 = new EndParagraphRunProperties
            {
                Language = "en-US"
            };
            paragraph3.Append(paragraphProperties3);
            paragraph3.Append(endParagraphRunProperties3);
            textProperties3.Append(bodyProperties3);
            textProperties3.Append(listStyle3);
            textProperties3.Append(paragraph3);
            PrintSettings printSettings = new PrintSettings();
            HeaderFooter headerFooter = new HeaderFooter();
            PageMargins pageMargins = new PageMargins
            {
                Left = 0.7,
                Right = 0.7,
                Top = 0.75,
                Bottom = 0.75,
                Header = 0.3,
                Footer = 0.3
            };
            PageSetup pageSetup = new PageSetup();
            printSettings.Append(headerFooter);
            printSettings.Append(pageMargins);
            printSettings.Append(pageSetup);
            chartSpace.Append(date);
            chartSpace.Append(editingLanguage);
            chartSpace.Append(roundedCorners);
            chartSpace.Append(alternateContent);
            chartSpace.Append(chart);
            chartSpace.Append(shapeProperties2);
            chartSpace.Append(textProperties3);
            chartSpace.Append(printSettings);
            chartPart1.ChartSpace = chartSpace;
        }

        private static void GenerateChartColorStylePart1Content(ChartColorStylePart chartColorStylePart1)
        {
            ColorStyle colorStyle = new ColorStyle
            {
                Method = "cycle",
                Id = 10u
            };
            colorStyle.AddNamespaceDeclaration("cs", "http://schemas.microsoft.com/office/drawing/2012/chartStyle");
            colorStyle.AddNamespaceDeclaration("a", "http://schemas.openxmlformats.org/drawingml/2006/main");
            SchemeColor schemeColor = new SchemeColor
            {
                Val = SchemeColorValues.Accent1
            };
            SchemeColor schemeColor2 = new SchemeColor
            {
                Val = SchemeColorValues.Accent2
            };
            SchemeColor schemeColor3 = new SchemeColor
            {
                Val = SchemeColorValues.Accent3
            };
            SchemeColor schemeColor4 = new SchemeColor
            {
                Val = SchemeColorValues.Accent4
            };
            SchemeColor schemeColor5 = new SchemeColor
            {
                Val = SchemeColorValues.Accent5
            };
            SchemeColor schemeColor6 = new SchemeColor
            {
                Val = SchemeColorValues.Accent6
            };
            ColorStyleVariation colorStyleVariation = new ColorStyleVariation();
            ColorStyleVariation colorStyleVariation2 = new ColorStyleVariation();
            LuminanceModulation luminanceModulation = new LuminanceModulation
            {
                Val = 60000
            };
            colorStyleVariation2.Append(luminanceModulation);
            ColorStyleVariation colorStyleVariation3 = new ColorStyleVariation();
            LuminanceModulation luminanceModulation2 = new LuminanceModulation
            {
                Val = 80000
            };
            LuminanceOffset luminanceOffset = new LuminanceOffset
            {
                Val = 20000
            };
            colorStyleVariation3.Append(luminanceModulation2);
            colorStyleVariation3.Append(luminanceOffset);
            ColorStyleVariation colorStyleVariation4 = new ColorStyleVariation();
            LuminanceModulation luminanceModulation3 = new LuminanceModulation
            {
                Val = 80000
            };
            colorStyleVariation4.Append(luminanceModulation3);
            ColorStyleVariation colorStyleVariation5 = new ColorStyleVariation();
            LuminanceModulation luminanceModulation4 = new LuminanceModulation
            {
                Val = 60000
            };
            LuminanceOffset luminanceOffset2 = new LuminanceOffset
            {
                Val = 40000
            };
            colorStyleVariation5.Append(luminanceModulation4);
            colorStyleVariation5.Append(luminanceOffset2);
            ColorStyleVariation colorStyleVariation6 = new ColorStyleVariation();
            LuminanceModulation luminanceModulation5 = new LuminanceModulation
            {
                Val = 50000
            };
            colorStyleVariation6.Append(luminanceModulation5);
            ColorStyleVariation colorStyleVariation7 = new ColorStyleVariation();
            LuminanceModulation luminanceModulation6 = new LuminanceModulation
            {
                Val = 70000
            };
            LuminanceOffset luminanceOffset3 = new LuminanceOffset
            {
                Val = 30000
            };
            colorStyleVariation7.Append(luminanceModulation6);
            colorStyleVariation7.Append(luminanceOffset3);
            ColorStyleVariation colorStyleVariation8 = new ColorStyleVariation();
            LuminanceModulation luminanceModulation7 = new LuminanceModulation
            {
                Val = 70000
            };
            colorStyleVariation8.Append(luminanceModulation7);
            ColorStyleVariation colorStyleVariation9 = new ColorStyleVariation();
            LuminanceModulation luminanceModulation8 = new LuminanceModulation
            {
                Val = 50000
            };
            LuminanceOffset luminanceOffset4 = new LuminanceOffset
            {
                Val = 50000
            };
            colorStyleVariation9.Append(luminanceModulation8);
            colorStyleVariation9.Append(luminanceOffset4);
            colorStyle.Append(schemeColor);
            colorStyle.Append(schemeColor2);
            colorStyle.Append(schemeColor3);
            colorStyle.Append(schemeColor4);
            colorStyle.Append(schemeColor5);
            colorStyle.Append(schemeColor6);
            colorStyle.Append(colorStyleVariation);
            colorStyle.Append(colorStyleVariation2);
            colorStyle.Append(colorStyleVariation3);
            colorStyle.Append(colorStyleVariation4);
            colorStyle.Append(colorStyleVariation5);
            colorStyle.Append(colorStyleVariation6);
            colorStyle.Append(colorStyleVariation7);
            colorStyle.Append(colorStyleVariation8);
            colorStyle.Append(colorStyleVariation9);
            chartColorStylePart1.ColorStyle = colorStyle;
        }

        private static void GenerateChartStylePart1Content(ChartStylePart chartStylePart1)
        {
            ChartStyle chartStyle = new ChartStyle
            {
                Id = 297u
            };
            chartStyle.AddNamespaceDeclaration("cs", "http://schemas.microsoft.com/office/drawing/2012/chartStyle");
            chartStyle.AddNamespaceDeclaration("a", "http://schemas.openxmlformats.org/drawingml/2006/main");
            AxisTitle axisTitle = new AxisTitle();
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference lineReference = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference fillReference = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference effectReference = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference fontReference = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference
            {
                Index = FontCollectionIndexValues.Minor
            };
            SchemeColor schemeColor = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            LuminanceModulation luminanceModulation = new LuminanceModulation
            {
                Val = 65000
            };
            LuminanceOffset luminanceOffset = new LuminanceOffset
            {
                Val = 35000
            };
            schemeColor.Append(luminanceModulation);
            schemeColor.Append(luminanceOffset);
            fontReference.Append(schemeColor);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.TextCharacterPropertiesType textCharacterPropertiesType = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.TextCharacterPropertiesType
            {
                FontSize = 1000,
                Kerning = 1200
            };
            axisTitle.Append(lineReference);
            axisTitle.Append(fillReference);
            axisTitle.Append(effectReference);
            axisTitle.Append(fontReference);
            axisTitle.Append(textCharacterPropertiesType);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.CategoryAxis categoryAxis = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.CategoryAxis();
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference lineReference2 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference fillReference2 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference effectReference2 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference fontReference2 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference
            {
                Index = FontCollectionIndexValues.Minor
            };
            SchemeColor schemeColor2 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            LuminanceModulation luminanceModulation2 = new LuminanceModulation
            {
                Val = 65000
            };
            LuminanceOffset luminanceOffset2 = new LuminanceOffset
            {
                Val = 35000
            };
            schemeColor2.Append(luminanceModulation2);
            schemeColor2.Append(luminanceOffset2);
            fontReference2.Append(schemeColor2);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties shapeProperties = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties();
            Outline outline = new Outline
            {
                Width = 9525,
                CapType = LineCapValues.Flat,
                CompoundLineType = CompoundLineValues.Single,
                Alignment = PenAlignmentValues.Center
            };
            SolidFill solidFill = new SolidFill();
            SchemeColor schemeColor3 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            LuminanceModulation luminanceModulation3 = new LuminanceModulation
            {
                Val = 15000
            };
            LuminanceOffset luminanceOffset3 = new LuminanceOffset
            {
                Val = 85000
            };
            schemeColor3.Append(luminanceModulation3);
            schemeColor3.Append(luminanceOffset3);
            solidFill.Append(schemeColor3);
            Round round = new Round();
            outline.Append(solidFill);
            outline.Append(round);
            shapeProperties.Append(outline);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.TextCharacterPropertiesType textCharacterPropertiesType2 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.TextCharacterPropertiesType
            {
                FontSize = 900,
                Kerning = 1200
            };
            categoryAxis.Append(lineReference2);
            categoryAxis.Append(fillReference2);
            categoryAxis.Append(effectReference2);
            categoryAxis.Append(fontReference2);
            categoryAxis.Append(shapeProperties);
            categoryAxis.Append(textCharacterPropertiesType2);
            ChartArea chartArea = new ChartArea
            {
                Modifiers = new ListValue<StringValue>
                {
                    InnerText = "allowNoFillOverride allowNoLineOverride"
                }
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference lineReference3 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference fillReference3 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference effectReference3 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference fontReference3 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference
            {
                Index = FontCollectionIndexValues.Minor
            };
            SchemeColor schemeColor4 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            fontReference3.Append(schemeColor4);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties shapeProperties2 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties();
            SolidFill solidFill2 = new SolidFill();
            SchemeColor schemeColor5 = new SchemeColor
            {
                Val = SchemeColorValues.Background1
            };
            solidFill2.Append(schemeColor5);
            Outline outline2 = new Outline
            {
                Width = 9525,
                CapType = LineCapValues.Flat,
                CompoundLineType = CompoundLineValues.Single,
                Alignment = PenAlignmentValues.Center
            };
            SolidFill solidFill3 = new SolidFill();
            SchemeColor schemeColor6 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            LuminanceModulation luminanceModulation4 = new LuminanceModulation
            {
                Val = 15000
            };
            LuminanceOffset luminanceOffset4 = new LuminanceOffset
            {
                Val = 85000
            };
            schemeColor6.Append(luminanceModulation4);
            schemeColor6.Append(luminanceOffset4);
            solidFill3.Append(schemeColor6);
            Round round2 = new Round();
            outline2.Append(solidFill3);
            outline2.Append(round2);
            shapeProperties2.Append(solidFill2);
            shapeProperties2.Append(outline2);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.TextCharacterPropertiesType textCharacterPropertiesType3 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.TextCharacterPropertiesType
            {
                FontSize = 1000,
                Kerning = 1200
            };
            chartArea.Append(lineReference3);
            chartArea.Append(fillReference3);
            chartArea.Append(effectReference3);
            chartArea.Append(fontReference3);
            chartArea.Append(shapeProperties2);
            chartArea.Append(textCharacterPropertiesType3);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.DataLabel dataLabel = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.DataLabel();
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference lineReference4 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference fillReference4 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference effectReference4 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference fontReference4 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference
            {
                Index = FontCollectionIndexValues.Minor
            };
            SchemeColor schemeColor7 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            LuminanceModulation luminanceModulation5 = new LuminanceModulation
            {
                Val = 75000
            };
            LuminanceOffset luminanceOffset5 = new LuminanceOffset
            {
                Val = 25000
            };
            schemeColor7.Append(luminanceModulation5);
            schemeColor7.Append(luminanceOffset5);
            fontReference4.Append(schemeColor7);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.TextCharacterPropertiesType textCharacterPropertiesType4 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.TextCharacterPropertiesType
            {
                FontSize = 900,
                Kerning = 1200
            };
            dataLabel.Append(lineReference4);
            dataLabel.Append(fillReference4);
            dataLabel.Append(effectReference4);
            dataLabel.Append(fontReference4);
            dataLabel.Append(textCharacterPropertiesType4);
            DataLabelCallout dataLabelCallout = new DataLabelCallout();
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference lineReference5 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference fillReference5 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference effectReference5 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference fontReference5 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference
            {
                Index = FontCollectionIndexValues.Minor
            };
            SchemeColor schemeColor8 = new SchemeColor
            {
                Val = SchemeColorValues.Dark1
            };
            LuminanceModulation luminanceModulation6 = new LuminanceModulation
            {
                Val = 65000
            };
            LuminanceOffset luminanceOffset6 = new LuminanceOffset
            {
                Val = 35000
            };
            schemeColor8.Append(luminanceModulation6);
            schemeColor8.Append(luminanceOffset6);
            fontReference5.Append(schemeColor8);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties shapeProperties3 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties();
            SolidFill solidFill4 = new SolidFill();
            SchemeColor schemeColor9 = new SchemeColor
            {
                Val = SchemeColorValues.Light1
            };
            solidFill4.Append(schemeColor9);
            Outline outline3 = new Outline();
            SolidFill solidFill5 = new SolidFill();
            SchemeColor schemeColor10 = new SchemeColor
            {
                Val = SchemeColorValues.Dark1
            };
            LuminanceModulation luminanceModulation7 = new LuminanceModulation
            {
                Val = 25000
            };
            LuminanceOffset luminanceOffset7 = new LuminanceOffset
            {
                Val = 75000
            };
            schemeColor10.Append(luminanceModulation7);
            schemeColor10.Append(luminanceOffset7);
            solidFill5.Append(schemeColor10);
            outline3.Append(solidFill5);
            shapeProperties3.Append(solidFill4);
            shapeProperties3.Append(outline3);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.TextCharacterPropertiesType textCharacterPropertiesType5 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.TextCharacterPropertiesType
            {
                FontSize = 900,
                Kerning = 1200
            };
            TextBodyProperties textBodyProperties = new TextBodyProperties
            {
                Rotation = 0,
                UseParagraphSpacing = true,
                VerticalOverflow = TextVerticalOverflowValues.Clip,
                HorizontalOverflow = TextHorizontalOverflowValues.Clip,
                Vertical = TextVerticalValues.Horizontal,
                Wrap = TextWrappingValues.Square,
                LeftInset = 36576,
                TopInset = 18288,
                RightInset = 36576,
                BottomInset = 18288,
                Anchor = TextAnchoringTypeValues.Center,
                AnchorCenter = true
            };
            ShapeAutoFit shapeAutoFit = new ShapeAutoFit();
            textBodyProperties.Append(shapeAutoFit);
            dataLabelCallout.Append(lineReference5);
            dataLabelCallout.Append(fillReference5);
            dataLabelCallout.Append(effectReference5);
            dataLabelCallout.Append(fontReference5);
            dataLabelCallout.Append(shapeProperties3);
            dataLabelCallout.Append(textCharacterPropertiesType5);
            dataLabelCallout.Append(textBodyProperties);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.DataPoint dataPoint = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.DataPoint();
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference lineReference6 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference fillReference6 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference
            {
                Index = 1u
            };
            StyleColor styleColor = new StyleColor
            {
                Val = "auto"
            };
            fillReference6.Append(styleColor);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference effectReference6 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference fontReference6 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference
            {
                Index = FontCollectionIndexValues.Minor
            };
            SchemeColor schemeColor11 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            fontReference6.Append(schemeColor11);
            dataPoint.Append(lineReference6);
            dataPoint.Append(fillReference6);
            dataPoint.Append(effectReference6);
            dataPoint.Append(fontReference6);
            DataPoint3D dataPoint3D = new DataPoint3D();
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference lineReference7 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference fillReference7 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference
            {
                Index = 1u
            };
            StyleColor styleColor2 = new StyleColor
            {
                Val = "auto"
            };
            fillReference7.Append(styleColor2);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference effectReference7 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference fontReference7 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference
            {
                Index = FontCollectionIndexValues.Minor
            };
            SchemeColor schemeColor12 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            fontReference7.Append(schemeColor12);
            dataPoint3D.Append(lineReference7);
            dataPoint3D.Append(fillReference7);
            dataPoint3D.Append(effectReference7);
            dataPoint3D.Append(fontReference7);
            DataPointLine dataPointLine = new DataPointLine();
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference lineReference8 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference
            {
                Index = 0u
            };
            StyleColor styleColor3 = new StyleColor
            {
                Val = "auto"
            };
            lineReference8.Append(styleColor3);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference fillReference8 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference
            {
                Index = 1u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference effectReference8 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference fontReference8 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference
            {
                Index = FontCollectionIndexValues.Minor
            };
            SchemeColor schemeColor13 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            fontReference8.Append(schemeColor13);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties shapeProperties4 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties();
            Outline outline4 = new Outline
            {
                Width = 28575,
                CapType = LineCapValues.Round
            };
            SolidFill solidFill6 = new SolidFill();
            SchemeColor schemeColor14 = new SchemeColor
            {
                Val = SchemeColorValues.PhColor
            };
            solidFill6.Append(schemeColor14);
            Round round3 = new Round();
            outline4.Append(solidFill6);
            outline4.Append(round3);
            shapeProperties4.Append(outline4);
            dataPointLine.Append(lineReference8);
            dataPointLine.Append(fillReference8);
            dataPointLine.Append(effectReference8);
            dataPointLine.Append(fontReference8);
            dataPointLine.Append(shapeProperties4);
            DataPointMarker dataPointMarker = new DataPointMarker();
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference lineReference9 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference
            {
                Index = 0u
            };
            StyleColor styleColor4 = new StyleColor
            {
                Val = "auto"
            };
            lineReference9.Append(styleColor4);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference fillReference9 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference
            {
                Index = 1u
            };
            StyleColor styleColor5 = new StyleColor
            {
                Val = "auto"
            };
            fillReference9.Append(styleColor5);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference effectReference9 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference fontReference9 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference
            {
                Index = FontCollectionIndexValues.Minor
            };
            SchemeColor schemeColor15 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            fontReference9.Append(schemeColor15);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties shapeProperties5 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties();
            Outline outline5 = new Outline
            {
                Width = 9525
            };
            SolidFill solidFill7 = new SolidFill();
            SchemeColor schemeColor16 = new SchemeColor
            {
                Val = SchemeColorValues.PhColor
            };
            solidFill7.Append(schemeColor16);
            outline5.Append(solidFill7);
            shapeProperties5.Append(outline5);
            dataPointMarker.Append(lineReference9);
            dataPointMarker.Append(fillReference9);
            dataPointMarker.Append(effectReference9);
            dataPointMarker.Append(fontReference9);
            dataPointMarker.Append(shapeProperties5);
            MarkerLayoutProperties markerLayoutProperties = new MarkerLayoutProperties
            {
                Symbol = MarkerStyle.Circle,
                Size = (byte)5
            };
            DataPointWireframe dataPointWireframe = new DataPointWireframe();
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference lineReference10 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference
            {
                Index = 0u
            };
            StyleColor styleColor6 = new StyleColor
            {
                Val = "auto"
            };
            lineReference10.Append(styleColor6);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference fillReference10 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference
            {
                Index = 1u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference effectReference10 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference fontReference10 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference
            {
                Index = FontCollectionIndexValues.Minor
            };
            SchemeColor schemeColor17 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            fontReference10.Append(schemeColor17);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties shapeProperties6 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties();
            Outline outline6 = new Outline
            {
                Width = 9525,
                CapType = LineCapValues.Round
            };
            SolidFill solidFill8 = new SolidFill();
            SchemeColor schemeColor18 = new SchemeColor
            {
                Val = SchemeColorValues.PhColor
            };
            solidFill8.Append(schemeColor18);
            Round round4 = new Round();
            outline6.Append(solidFill8);
            outline6.Append(round4);
            shapeProperties6.Append(outline6);
            dataPointWireframe.Append(lineReference10);
            dataPointWireframe.Append(fillReference10);
            dataPointWireframe.Append(effectReference10);
            dataPointWireframe.Append(fontReference10);
            dataPointWireframe.Append(shapeProperties6);
            DataTableStyle dataTableStyle = new DataTableStyle();
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference lineReference11 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference fillReference11 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference effectReference11 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference fontReference11 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference
            {
                Index = FontCollectionIndexValues.Minor
            };
            SchemeColor schemeColor19 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            LuminanceModulation luminanceModulation8 = new LuminanceModulation
            {
                Val = 65000
            };
            LuminanceOffset luminanceOffset8 = new LuminanceOffset
            {
                Val = 35000
            };
            schemeColor19.Append(luminanceModulation8);
            schemeColor19.Append(luminanceOffset8);
            fontReference11.Append(schemeColor19);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties shapeProperties7 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties();
            NoFill noFill = new NoFill();
            Outline outline7 = new Outline
            {
                Width = 9525,
                CapType = LineCapValues.Flat,
                CompoundLineType = CompoundLineValues.Single,
                Alignment = PenAlignmentValues.Center
            };
            SolidFill solidFill9 = new SolidFill();
            SchemeColor schemeColor20 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            LuminanceModulation luminanceModulation9 = new LuminanceModulation
            {
                Val = 15000
            };
            LuminanceOffset luminanceOffset9 = new LuminanceOffset
            {
                Val = 85000
            };
            schemeColor20.Append(luminanceModulation9);
            schemeColor20.Append(luminanceOffset9);
            solidFill9.Append(schemeColor20);
            Round round5 = new Round();
            outline7.Append(solidFill9);
            outline7.Append(round5);
            shapeProperties7.Append(noFill);
            shapeProperties7.Append(outline7);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.TextCharacterPropertiesType textCharacterPropertiesType6 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.TextCharacterPropertiesType
            {
                FontSize = 900,
                Kerning = 1200
            };
            dataTableStyle.Append(lineReference11);
            dataTableStyle.Append(fillReference11);
            dataTableStyle.Append(effectReference11);
            dataTableStyle.Append(fontReference11);
            dataTableStyle.Append(shapeProperties7);
            dataTableStyle.Append(textCharacterPropertiesType6);
            DownBar downBar = new DownBar();
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference lineReference12 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference fillReference12 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference effectReference12 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference fontReference12 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference
            {
                Index = FontCollectionIndexValues.Minor
            };
            SchemeColor schemeColor21 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            fontReference12.Append(schemeColor21);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties shapeProperties8 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties();
            SolidFill solidFill10 = new SolidFill();
            SchemeColor schemeColor22 = new SchemeColor
            {
                Val = SchemeColorValues.Dark1
            };
            LuminanceModulation luminanceModulation10 = new LuminanceModulation
            {
                Val = 75000
            };
            LuminanceOffset luminanceOffset10 = new LuminanceOffset
            {
                Val = 25000
            };
            schemeColor22.Append(luminanceModulation10);
            schemeColor22.Append(luminanceOffset10);
            solidFill10.Append(schemeColor22);
            Outline outline8 = new Outline
            {
                Width = 9525,
                CapType = LineCapValues.Flat,
                CompoundLineType = CompoundLineValues.Single,
                Alignment = PenAlignmentValues.Center
            };
            SolidFill solidFill11 = new SolidFill();
            SchemeColor schemeColor23 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            LuminanceModulation luminanceModulation11 = new LuminanceModulation
            {
                Val = 65000
            };
            LuminanceOffset luminanceOffset11 = new LuminanceOffset
            {
                Val = 35000
            };
            schemeColor23.Append(luminanceModulation11);
            schemeColor23.Append(luminanceOffset11);
            solidFill11.Append(schemeColor23);
            Round round6 = new Round();
            outline8.Append(solidFill11);
            outline8.Append(round6);
            shapeProperties8.Append(solidFill10);
            shapeProperties8.Append(outline8);
            downBar.Append(lineReference12);
            downBar.Append(fillReference12);
            downBar.Append(effectReference12);
            downBar.Append(fontReference12);
            downBar.Append(shapeProperties8);
            DropLine dropLine = new DropLine();
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference lineReference13 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference fillReference13 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference effectReference13 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference fontReference13 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference
            {
                Index = FontCollectionIndexValues.Minor
            };
            SchemeColor schemeColor24 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            fontReference13.Append(schemeColor24);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties shapeProperties9 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties();
            Outline outline9 = new Outline
            {
                Width = 9525,
                CapType = LineCapValues.Flat,
                CompoundLineType = CompoundLineValues.Single,
                Alignment = PenAlignmentValues.Center
            };
            SolidFill solidFill12 = new SolidFill();
            SchemeColor schemeColor25 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            LuminanceModulation luminanceModulation12 = new LuminanceModulation
            {
                Val = 35000
            };
            LuminanceOffset luminanceOffset12 = new LuminanceOffset
            {
                Val = 65000
            };
            schemeColor25.Append(luminanceModulation12);
            schemeColor25.Append(luminanceOffset12);
            solidFill12.Append(schemeColor25);
            Round round7 = new Round();
            outline9.Append(solidFill12);
            outline9.Append(round7);
            shapeProperties9.Append(outline9);
            dropLine.Append(lineReference13);
            dropLine.Append(fillReference13);
            dropLine.Append(effectReference13);
            dropLine.Append(fontReference13);
            dropLine.Append(shapeProperties9);
            ErrorBar errorBar = new ErrorBar();
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference lineReference14 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference fillReference14 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference effectReference14 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference fontReference14 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference
            {
                Index = FontCollectionIndexValues.Minor
            };
            SchemeColor schemeColor26 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            fontReference14.Append(schemeColor26);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties shapeProperties10 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties();
            Outline outline10 = new Outline
            {
                Width = 9525,
                CapType = LineCapValues.Flat,
                CompoundLineType = CompoundLineValues.Single,
                Alignment = PenAlignmentValues.Center
            };
            SolidFill solidFill13 = new SolidFill();
            SchemeColor schemeColor27 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            LuminanceModulation luminanceModulation13 = new LuminanceModulation
            {
                Val = 65000
            };
            LuminanceOffset luminanceOffset13 = new LuminanceOffset
            {
                Val = 35000
            };
            schemeColor27.Append(luminanceModulation13);
            schemeColor27.Append(luminanceOffset13);
            solidFill13.Append(schemeColor27);
            Round round8 = new Round();
            outline10.Append(solidFill13);
            outline10.Append(round8);
            shapeProperties10.Append(outline10);
            errorBar.Append(lineReference14);
            errorBar.Append(fillReference14);
            errorBar.Append(effectReference14);
            errorBar.Append(fontReference14);
            errorBar.Append(shapeProperties10);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.Floor floor = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.Floor();
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference lineReference15 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference fillReference15 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference effectReference15 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference fontReference15 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference
            {
                Index = FontCollectionIndexValues.Minor
            };
            SchemeColor schemeColor28 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            fontReference15.Append(schemeColor28);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties shapeProperties11 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties();
            NoFill noFill2 = new NoFill();
            Outline outline11 = new Outline();
            NoFill noFill3 = new NoFill();
            outline11.Append(noFill3);
            shapeProperties11.Append(noFill2);
            shapeProperties11.Append(outline11);
            floor.Append(lineReference15);
            floor.Append(fillReference15);
            floor.Append(effectReference15);
            floor.Append(fontReference15);
            floor.Append(shapeProperties11);
            GridlineMajor gridlineMajor = new GridlineMajor();
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference lineReference16 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference fillReference16 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference effectReference16 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference fontReference16 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference
            {
                Index = FontCollectionIndexValues.Minor
            };
            SchemeColor schemeColor29 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            fontReference16.Append(schemeColor29);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties shapeProperties12 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties();
            Outline outline12 = new Outline
            {
                Width = 9525,
                CapType = LineCapValues.Flat,
                CompoundLineType = CompoundLineValues.Single,
                Alignment = PenAlignmentValues.Center
            };
            SolidFill solidFill14 = new SolidFill();
            SchemeColor schemeColor30 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            LuminanceModulation luminanceModulation14 = new LuminanceModulation
            {
                Val = 15000
            };
            LuminanceOffset luminanceOffset14 = new LuminanceOffset
            {
                Val = 85000
            };
            schemeColor30.Append(luminanceModulation14);
            schemeColor30.Append(luminanceOffset14);
            solidFill14.Append(schemeColor30);
            Round round9 = new Round();
            outline12.Append(solidFill14);
            outline12.Append(round9);
            shapeProperties12.Append(outline12);
            gridlineMajor.Append(lineReference16);
            gridlineMajor.Append(fillReference16);
            gridlineMajor.Append(effectReference16);
            gridlineMajor.Append(fontReference16);
            gridlineMajor.Append(shapeProperties12);
            GridlineMinor gridlineMinor = new GridlineMinor();
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference lineReference17 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference fillReference17 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference effectReference17 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference fontReference17 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference
            {
                Index = FontCollectionIndexValues.Minor
            };
            SchemeColor schemeColor31 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            fontReference17.Append(schemeColor31);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties shapeProperties13 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties();
            Outline outline13 = new Outline
            {
                Width = 9525,
                CapType = LineCapValues.Flat,
                CompoundLineType = CompoundLineValues.Single,
                Alignment = PenAlignmentValues.Center
            };
            SolidFill solidFill15 = new SolidFill();
            SchemeColor schemeColor32 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            LuminanceModulation luminanceModulation15 = new LuminanceModulation
            {
                Val = 5000
            };
            LuminanceOffset luminanceOffset15 = new LuminanceOffset
            {
                Val = 95000
            };
            schemeColor32.Append(luminanceModulation15);
            schemeColor32.Append(luminanceOffset15);
            solidFill15.Append(schemeColor32);
            Round round10 = new Round();
            outline13.Append(solidFill15);
            outline13.Append(round10);
            shapeProperties13.Append(outline13);
            gridlineMinor.Append(lineReference17);
            gridlineMinor.Append(fillReference17);
            gridlineMinor.Append(effectReference17);
            gridlineMinor.Append(fontReference17);
            gridlineMinor.Append(shapeProperties13);
            HiLoLine hiLoLine = new HiLoLine();
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference lineReference18 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference fillReference18 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference effectReference18 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference fontReference18 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference
            {
                Index = FontCollectionIndexValues.Minor
            };
            SchemeColor schemeColor33 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            fontReference18.Append(schemeColor33);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties shapeProperties14 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties();
            Outline outline14 = new Outline
            {
                Width = 9525,
                CapType = LineCapValues.Flat,
                CompoundLineType = CompoundLineValues.Single,
                Alignment = PenAlignmentValues.Center
            };
            SolidFill solidFill16 = new SolidFill();
            SchemeColor schemeColor34 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            LuminanceModulation luminanceModulation16 = new LuminanceModulation
            {
                Val = 50000
            };
            LuminanceOffset luminanceOffset16 = new LuminanceOffset
            {
                Val = 50000
            };
            schemeColor34.Append(luminanceModulation16);
            schemeColor34.Append(luminanceOffset16);
            solidFill16.Append(schemeColor34);
            Round round11 = new Round();
            outline14.Append(solidFill16);
            outline14.Append(round11);
            shapeProperties14.Append(outline14);
            hiLoLine.Append(lineReference18);
            hiLoLine.Append(fillReference18);
            hiLoLine.Append(effectReference18);
            hiLoLine.Append(fontReference18);
            hiLoLine.Append(shapeProperties14);
            LeaderLine leaderLine = new LeaderLine();
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference lineReference19 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference fillReference19 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference effectReference19 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference fontReference19 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference
            {
                Index = FontCollectionIndexValues.Minor
            };
            SchemeColor schemeColor35 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            fontReference19.Append(schemeColor35);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties shapeProperties15 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties();
            Outline outline15 = new Outline
            {
                Width = 9525,
                CapType = LineCapValues.Flat,
                CompoundLineType = CompoundLineValues.Single,
                Alignment = PenAlignmentValues.Center
            };
            SolidFill solidFill17 = new SolidFill();
            SchemeColor schemeColor36 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            LuminanceModulation luminanceModulation17 = new LuminanceModulation
            {
                Val = 35000
            };
            LuminanceOffset luminanceOffset17 = new LuminanceOffset
            {
                Val = 65000
            };
            schemeColor36.Append(luminanceModulation17);
            schemeColor36.Append(luminanceOffset17);
            solidFill17.Append(schemeColor36);
            Round round12 = new Round();
            outline15.Append(solidFill17);
            outline15.Append(round12);
            shapeProperties15.Append(outline15);
            leaderLine.Append(lineReference19);
            leaderLine.Append(fillReference19);
            leaderLine.Append(effectReference19);
            leaderLine.Append(fontReference19);
            leaderLine.Append(shapeProperties15);
            LegendStyle legendStyle = new LegendStyle();
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference lineReference20 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference fillReference20 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference effectReference20 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference fontReference20 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference
            {
                Index = FontCollectionIndexValues.Minor
            };
            SchemeColor schemeColor37 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            LuminanceModulation luminanceModulation18 = new LuminanceModulation
            {
                Val = 65000
            };
            LuminanceOffset luminanceOffset18 = new LuminanceOffset
            {
                Val = 35000
            };
            schemeColor37.Append(luminanceModulation18);
            schemeColor37.Append(luminanceOffset18);
            fontReference20.Append(schemeColor37);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.TextCharacterPropertiesType textCharacterPropertiesType7 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.TextCharacterPropertiesType
            {
                FontSize = 900,
                Kerning = 1200
            };
            legendStyle.Append(lineReference20);
            legendStyle.Append(fillReference20);
            legendStyle.Append(effectReference20);
            legendStyle.Append(fontReference20);
            legendStyle.Append(textCharacterPropertiesType7);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.PlotArea plotArea = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.PlotArea
            {
                Modifiers = new ListValue<StringValue>
                {
                    InnerText = "allowNoFillOverride allowNoLineOverride"
                }
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference lineReference21 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference fillReference21 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference effectReference21 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference fontReference21 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference
            {
                Index = FontCollectionIndexValues.Minor
            };
            SchemeColor schemeColor38 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            fontReference21.Append(schemeColor38);
            plotArea.Append(lineReference21);
            plotArea.Append(fillReference21);
            plotArea.Append(effectReference21);
            plotArea.Append(fontReference21);
            PlotArea3D plotArea3D = new PlotArea3D
            {
                Modifiers = new ListValue<StringValue>
                {
                    InnerText = "allowNoFillOverride allowNoLineOverride"
                }
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference lineReference22 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference fillReference22 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference effectReference22 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference fontReference22 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference
            {
                Index = FontCollectionIndexValues.Minor
            };
            SchemeColor schemeColor39 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            fontReference22.Append(schemeColor39);
            plotArea3D.Append(lineReference22);
            plotArea3D.Append(fillReference22);
            plotArea3D.Append(effectReference22);
            plotArea3D.Append(fontReference22);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.SeriesAxis seriesAxis = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.SeriesAxis();
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference lineReference23 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference fillReference23 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference effectReference23 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference fontReference23 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference
            {
                Index = FontCollectionIndexValues.Minor
            };
            SchemeColor schemeColor40 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            LuminanceModulation luminanceModulation19 = new LuminanceModulation
            {
                Val = 65000
            };
            LuminanceOffset luminanceOffset19 = new LuminanceOffset
            {
                Val = 35000
            };
            schemeColor40.Append(luminanceModulation19);
            schemeColor40.Append(luminanceOffset19);
            fontReference23.Append(schemeColor40);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.TextCharacterPropertiesType textCharacterPropertiesType8 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.TextCharacterPropertiesType
            {
                FontSize = 900,
                Kerning = 1200
            };
            seriesAxis.Append(lineReference23);
            seriesAxis.Append(fillReference23);
            seriesAxis.Append(effectReference23);
            seriesAxis.Append(fontReference23);
            seriesAxis.Append(textCharacterPropertiesType8);
            SeriesLine seriesLine = new SeriesLine();
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference lineReference24 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference fillReference24 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference effectReference24 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference fontReference24 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference
            {
                Index = FontCollectionIndexValues.Minor
            };
            SchemeColor schemeColor41 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            fontReference24.Append(schemeColor41);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties shapeProperties16 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties();
            Outline outline16 = new Outline
            {
                Width = 9525,
                CapType = LineCapValues.Flat,
                CompoundLineType = CompoundLineValues.Single,
                Alignment = PenAlignmentValues.Center
            };
            SolidFill solidFill18 = new SolidFill();
            SchemeColor schemeColor42 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            LuminanceModulation luminanceModulation20 = new LuminanceModulation
            {
                Val = 35000
            };
            LuminanceOffset luminanceOffset20 = new LuminanceOffset
            {
                Val = 65000
            };
            schemeColor42.Append(luminanceModulation20);
            schemeColor42.Append(luminanceOffset20);
            solidFill18.Append(schemeColor42);
            Round round13 = new Round();
            outline16.Append(solidFill18);
            outline16.Append(round13);
            shapeProperties16.Append(outline16);
            seriesLine.Append(lineReference24);
            seriesLine.Append(fillReference24);
            seriesLine.Append(effectReference24);
            seriesLine.Append(fontReference24);
            seriesLine.Append(shapeProperties16);
            TitleStyle titleStyle = new TitleStyle();
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference lineReference25 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference fillReference25 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference effectReference25 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference fontReference25 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference
            {
                Index = FontCollectionIndexValues.Minor
            };
            SchemeColor schemeColor43 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            LuminanceModulation luminanceModulation21 = new LuminanceModulation
            {
                Val = 65000
            };
            LuminanceOffset luminanceOffset21 = new LuminanceOffset
            {
                Val = 35000
            };
            schemeColor43.Append(luminanceModulation21);
            schemeColor43.Append(luminanceOffset21);
            fontReference25.Append(schemeColor43);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.TextCharacterPropertiesType textCharacterPropertiesType9 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.TextCharacterPropertiesType
            {
                FontSize = 1400,
                Bold = false,
                Kerning = 1200,
                Spacing = 0,
                Baseline = 0
            };
            titleStyle.Append(lineReference25);
            titleStyle.Append(fillReference25);
            titleStyle.Append(effectReference25);
            titleStyle.Append(fontReference25);
            titleStyle.Append(textCharacterPropertiesType9);
            TrendlineStyle trendlineStyle = new TrendlineStyle();
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference lineReference26 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference
            {
                Index = 0u
            };
            StyleColor styleColor7 = new StyleColor
            {
                Val = "auto"
            };
            lineReference26.Append(styleColor7);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference fillReference26 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference effectReference26 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference fontReference26 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference
            {
                Index = FontCollectionIndexValues.Minor
            };
            SchemeColor schemeColor44 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            fontReference26.Append(schemeColor44);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties shapeProperties17 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties();
            Outline outline17 = new Outline
            {
                Width = 19050,
                CapType = LineCapValues.Round
            };
            SolidFill solidFill19 = new SolidFill();
            SchemeColor schemeColor45 = new SchemeColor
            {
                Val = SchemeColorValues.PhColor
            };
            solidFill19.Append(schemeColor45);
            PresetDash presetDash = new PresetDash
            {
                Val = PresetLineDashValues.SystemDot
            };
            outline17.Append(solidFill19);
            outline17.Append(presetDash);
            shapeProperties17.Append(outline17);
            trendlineStyle.Append(lineReference26);
            trendlineStyle.Append(fillReference26);
            trendlineStyle.Append(effectReference26);
            trendlineStyle.Append(fontReference26);
            trendlineStyle.Append(shapeProperties17);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.TrendlineLabel trendlineLabel = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.TrendlineLabel();
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference lineReference27 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference fillReference27 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference effectReference27 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference fontReference27 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference
            {
                Index = FontCollectionIndexValues.Minor
            };
            SchemeColor schemeColor46 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            LuminanceModulation luminanceModulation22 = new LuminanceModulation
            {
                Val = 65000
            };
            LuminanceOffset luminanceOffset22 = new LuminanceOffset
            {
                Val = 35000
            };
            schemeColor46.Append(luminanceModulation22);
            schemeColor46.Append(luminanceOffset22);
            fontReference27.Append(schemeColor46);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.TextCharacterPropertiesType textCharacterPropertiesType10 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.TextCharacterPropertiesType
            {
                FontSize = 900,
                Kerning = 1200
            };
            trendlineLabel.Append(lineReference27);
            trendlineLabel.Append(fillReference27);
            trendlineLabel.Append(effectReference27);
            trendlineLabel.Append(fontReference27);
            trendlineLabel.Append(textCharacterPropertiesType10);
            UpBar upBar = new UpBar();
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference lineReference28 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference fillReference28 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference effectReference28 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference fontReference28 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference
            {
                Index = FontCollectionIndexValues.Minor
            };
            SchemeColor schemeColor47 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            fontReference28.Append(schemeColor47);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties shapeProperties18 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties();
            SolidFill solidFill20 = new SolidFill();
            SchemeColor schemeColor48 = new SchemeColor
            {
                Val = SchemeColorValues.Light1
            };
            solidFill20.Append(schemeColor48);
            Outline outline18 = new Outline
            {
                Width = 9525,
                CapType = LineCapValues.Flat,
                CompoundLineType = CompoundLineValues.Single,
                Alignment = PenAlignmentValues.Center
            };
            SolidFill solidFill21 = new SolidFill();
            SchemeColor schemeColor49 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            LuminanceModulation luminanceModulation23 = new LuminanceModulation
            {
                Val = 65000
            };
            LuminanceOffset luminanceOffset23 = new LuminanceOffset
            {
                Val = 35000
            };
            schemeColor49.Append(luminanceModulation23);
            schemeColor49.Append(luminanceOffset23);
            solidFill21.Append(schemeColor49);
            Round round14 = new Round();
            outline18.Append(solidFill21);
            outline18.Append(round14);
            shapeProperties18.Append(solidFill20);
            shapeProperties18.Append(outline18);
            upBar.Append(lineReference28);
            upBar.Append(fillReference28);
            upBar.Append(effectReference28);
            upBar.Append(fontReference28);
            upBar.Append(shapeProperties18);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ValueAxis valueAxis = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ValueAxis();
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference lineReference29 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference fillReference29 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference effectReference29 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference fontReference29 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference
            {
                Index = FontCollectionIndexValues.Minor
            };
            SchemeColor schemeColor50 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            LuminanceModulation luminanceModulation24 = new LuminanceModulation
            {
                Val = 65000
            };
            LuminanceOffset luminanceOffset24 = new LuminanceOffset
            {
                Val = 35000
            };
            schemeColor50.Append(luminanceModulation24);
            schemeColor50.Append(luminanceOffset24);
            fontReference29.Append(schemeColor50);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.TextCharacterPropertiesType textCharacterPropertiesType11 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.TextCharacterPropertiesType
            {
                FontSize = 900,
                Kerning = 1200
            };
            valueAxis.Append(lineReference29);
            valueAxis.Append(fillReference29);
            valueAxis.Append(effectReference29);
            valueAxis.Append(fontReference29);
            valueAxis.Append(textCharacterPropertiesType11);
            Wall wall = new Wall();
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference lineReference30 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.LineReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference fillReference30 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FillReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference effectReference30 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.EffectReference
            {
                Index = 0u
            };
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference fontReference30 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.FontReference
            {
                Index = FontCollectionIndexValues.Minor
            };
            SchemeColor schemeColor51 = new SchemeColor
            {
                Val = SchemeColorValues.Text1
            };
            fontReference30.Append(schemeColor51);
            DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties shapeProperties19 = new DocumentFormat.OpenXml.Office2013.Drawing.ChartStyle.ShapeProperties();
            NoFill noFill4 = new NoFill();
            Outline outline19 = new Outline();
            NoFill noFill5 = new NoFill();
            outline19.Append(noFill5);
            shapeProperties19.Append(noFill4);
            shapeProperties19.Append(outline19);
            wall.Append(lineReference30);
            wall.Append(fillReference30);
            wall.Append(effectReference30);
            wall.Append(fontReference30);
            wall.Append(shapeProperties19);
            chartStyle.Append(axisTitle);
            chartStyle.Append(categoryAxis);
            chartStyle.Append(chartArea);
            chartStyle.Append(dataLabel);
            chartStyle.Append(dataLabelCallout);
            chartStyle.Append(dataPoint);
            chartStyle.Append(dataPoint3D);
            chartStyle.Append(dataPointLine);
            chartStyle.Append(dataPointMarker);
            chartStyle.Append(markerLayoutProperties);
            chartStyle.Append(dataPointWireframe);
            chartStyle.Append(dataTableStyle);
            chartStyle.Append(downBar);
            chartStyle.Append(dropLine);
            chartStyle.Append(errorBar);
            chartStyle.Append(floor);
            chartStyle.Append(gridlineMajor);
            chartStyle.Append(gridlineMinor);
            chartStyle.Append(hiLoLine);
            chartStyle.Append(leaderLine);
            chartStyle.Append(legendStyle);
            chartStyle.Append(plotArea);
            chartStyle.Append(plotArea3D);
            chartStyle.Append(seriesAxis);
            chartStyle.Append(seriesLine);
            chartStyle.Append(titleStyle);
            chartStyle.Append(trendlineStyle);
            chartStyle.Append(trendlineLabel);
            chartStyle.Append(upBar);
            chartStyle.Append(valueAxis);
            chartStyle.Append(wall);
            chartStylePart1.ChartStyle = chartStyle;
        }

        private static void GeneratePartContent(DrawingsPart part, uint colPosn, uint rowPosn, uint numDataRows)
        {
            WorksheetDrawing worksheetDrawing = new WorksheetDrawing();
            worksheetDrawing.AddNamespaceDeclaration("xdr", "http://schemas.openxmlformats.org/drawingml/2006/spreadsheetDrawing");
            worksheetDrawing.AddNamespaceDeclaration("a", "http://schemas.openxmlformats.org/drawingml/2006/main");
            TwoCellAnchor twoCellAnchor = new TwoCellAnchor();
            FromMarker fromMarker = new FromMarker();
            ColumnId columnId = new ColumnId();
            columnId.Text = colPosn.ToString();
            ColumnOffset columnOffset = new ColumnOffset();
            columnOffset.Text = "0";
            RowId rowId = new RowId();
            rowId.Text = rowPosn.ToString();
            RowOffset rowOffset = new RowOffset();
            rowOffset.Text = "0";
            fromMarker.Append(columnId);
            fromMarker.Append(columnOffset);
            fromMarker.Append(rowId);
            fromMarker.Append(rowOffset);
            double num = (double)numDataRows * 1.3 + 2.0;
            ToMarker toMarker = new ToMarker();
            ColumnId columnId2 = new ColumnId();
            columnId2.Text = "11";
            ColumnOffset columnOffset2 = new ColumnOffset();
            columnOffset2.Text = "0";
            RowId rowId2 = new RowId();
            rowId2.Text = ((uint)num + rowPosn).ToString();
            RowOffset rowOffset2 = new RowOffset();
            rowOffset2.Text = "0";
            toMarker.Append(columnId2);
            toMarker.Append(columnOffset2);
            toMarker.Append(rowId2);
            toMarker.Append(rowOffset2);
            DocumentFormat.OpenXml.Drawing.Spreadsheet.GraphicFrame graphicFrame = new DocumentFormat.OpenXml.Drawing.Spreadsheet.GraphicFrame
            {
                Macro = ""
            };
            DocumentFormat.OpenXml.Drawing.Spreadsheet.NonVisualGraphicFrameProperties nonVisualGraphicFrameProperties = new DocumentFormat.OpenXml.Drawing.Spreadsheet.NonVisualGraphicFrameProperties();
            DocumentFormat.OpenXml.Drawing.Spreadsheet.NonVisualDrawingProperties nonVisualDrawingProperties = new DocumentFormat.OpenXml.Drawing.Spreadsheet.NonVisualDrawingProperties
            {
                Id = 2u,
                Name = "Chart 1"
            };
            NonVisualDrawingPropertiesExtensionList nonVisualDrawingPropertiesExtensionList = new NonVisualDrawingPropertiesExtensionList();
            NonVisualDrawingPropertiesExtension nonVisualDrawingPropertiesExtension = new NonVisualDrawingPropertiesExtension
            {
                Uri = "{FF2B5EF4-FFF2-40B4-BE49-F238E27FC236}"
            };
            OpenXmlUnknownElement openXmlUnknownElement = OpenXmlUnknownElement.CreateOpenXmlUnknownElement("<a16:creationId xmlns:a16=\"http://schemas.microsoft.com/office/drawing/2014/main\" id=\"{028B9F6A-D061-4E53-9252-D854B31F60DB}\" />");
            nonVisualDrawingPropertiesExtension.Append(openXmlUnknownElement);
            nonVisualDrawingPropertiesExtensionList.Append(nonVisualDrawingPropertiesExtension);
            nonVisualDrawingProperties.Append(nonVisualDrawingPropertiesExtensionList);
            DocumentFormat.OpenXml.Drawing.Spreadsheet.NonVisualGraphicFrameDrawingProperties nonVisualGraphicFrameDrawingProperties = new DocumentFormat.OpenXml.Drawing.Spreadsheet.NonVisualGraphicFrameDrawingProperties();
            nonVisualGraphicFrameProperties.Append(nonVisualDrawingProperties);
            nonVisualGraphicFrameProperties.Append(nonVisualGraphicFrameDrawingProperties);
            Transform transform = new Transform();
            Offset offset = new Offset
            {
                X = 0L,
                Y = 0L
            };
            Extents extents = new Extents
            {
                Cx = 0L,
                Cy = 0L
            };
            transform.Append(offset);
            transform.Append(extents);
            Graphic graphic = new Graphic();
            GraphicData graphicData = new GraphicData
            {
                Uri = "http://schemas.openxmlformats.org/drawingml/2006/chart"
            };
            ChartReference chartReference = new ChartReference
            {
                Id = "rId1"
            };
            chartReference.AddNamespaceDeclaration("c", "http://schemas.openxmlformats.org/drawingml/2006/chart");
            chartReference.AddNamespaceDeclaration("r", "http://schemas.openxmlformats.org/officeDocument/2006/relationships");
            graphicData.Append(chartReference);
            graphic.Append(graphicData);
            graphicFrame.Append(nonVisualGraphicFrameProperties);
            graphicFrame.Append(transform);
            graphicFrame.Append(graphic);
            ClientData clientData = new ClientData();
            twoCellAnchor.Append(fromMarker);
            twoCellAnchor.Append(toMarker);
            twoCellAnchor.Append(graphicFrame);
            twoCellAnchor.Append(clientData);
            worksheetDrawing.Append(twoCellAnchor);
            part.WorksheetDrawing = worksheetDrawing;
        }
    }
}
