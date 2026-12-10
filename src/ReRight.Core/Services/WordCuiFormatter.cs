using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using ReRight.Core.Enums;
using ReRight.Core.Models;
using ReRight.Core.Services;
using Word = Microsoft.Office.Interop.Word;

namespace ReRight.Core.Formatters
{
    public class WordCuiFormatter
    {
        private const float DesignationBlockPaddingPoints = 12f;

        private readonly Word.Application wordApp;
        private readonly JSONHandler jsonHandler;
        private Word.Document document;

        public WordCuiFormatter(Word.Application wordApp)
            : this(wordApp, new JSONHandler())
        {
        }

        public WordCuiFormatter(Word.Application wordApp, JSONHandler jsonHandler)
        {
            this.wordApp = wordApp ?? throw new ArgumentNullException(nameof(wordApp));
            this.jsonHandler = jsonHandler ?? throw new ArgumentNullException(nameof(jsonHandler));
        }

        public void OpenDocument(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException("A document path is required.", nameof(path));
            }

            string fullPath = Path.GetFullPath(path);
            if (document != null)
            {
                if (string.Equals(Path.GetFullPath(document.FullName), fullPath, StringComparison.OrdinalIgnoreCase))
                {
                    return;
                }

                throw new InvalidOperationException("Close the current Word document before opening another one.");
            }

            document = wordApp.Documents.Open(fullPath);
        }

        public void ApplyFormattingFromFile(string templatePath)
        {
            if (string.IsNullOrWhiteSpace(templatePath))
            {
                throw new ArgumentException("A template file path is required.", nameof(templatePath));
            }

            FormattingInfo loadedInfo = jsonHandler.LoadFromPath(templatePath);
            ApplyFormatting(loadedInfo);
        }

        public void ApplyFormatting(string json)
        {
            if (string.IsNullOrWhiteSpace(json))
            {
                ApplyFormatting(new FormattingInfo());
                return;
            }

            string tempFilePath = Path.GetTempFileName();
            try
            {
                File.WriteAllText(tempFilePath, json);
                ApplyFormatting(jsonHandler.LoadFromPath(tempFilePath));
            }
            finally
            {
                if (File.Exists(tempFilePath))
                {
                    File.Delete(tempFilePath);
                }
            }
        }

        public void ApplyFormatting(FormattingInfo formattingInfo)
        {
            jsonHandler.Set(formattingInfo ?? new FormattingInfo());
            ApplyFormatting(formattingInfo, saveDocument: true);
        }

        public void PreviewFormatting(FormattingInfo formattingInfo)
        {
            jsonHandler.Set(formattingInfo ?? new FormattingInfo());
            // Preview leaves the document open and unsaved so the caller can accept or deny the changes.
            ApplyFormatting(formattingInfo, saveDocument: false);
        }

        public void ActivateDocument()
        {
            wordApp.Activate();
            document.Activate();
        }

        public void AcceptChanges()
        {
            if (document == null)
            {
                return;
            }

            document.Close(Word.WdSaveOptions.wdSaveChanges);
            document = null;
        }

        public void DenyChanges()
        {
            if (document == null)
            {
                return;
            }

            document.Close(Word.WdSaveOptions.wdDoNotSaveChanges);
            document = null;
        }

        public void AddHeader()
        {
            ApplyFormatting(new FormattingInfo());
        }

        private void ApplyFormatting(FormattingInfo formattingInfo, bool saveDocument)
        {
            if (document == null)
            {
                throw new InvalidOperationException("A Word document must be opened before applying CUI formatting.");
            }

            if (formattingInfo == null)
            {
                throw new ArgumentNullException(nameof(formattingInfo));
            }

            string pageMarkingText = BuildPageMarkingText(formattingInfo);
            List<string> designationLines = BuildDesignationLines(formattingInfo);

            int sectionNumber = 0;
            foreach (Word.Section section in document.Sections)
            {
                sectionNumber++;
                // CUI markings must be written independently for each section because headers and footers
                // can otherwise inherit content from the preceding section.
                section.PageSetup.DifferentFirstPageHeaderFooter = -1;

                Word.HeaderFooter header = section.Headers[Word.WdHeaderFooterIndex.wdHeaderFooterPrimary];
                header.LinkToPrevious = false;
                header.Range.Text = pageMarkingText;
                header.Range.Font.Bold = 1;
                header.Range.Font.Size = 12;
                header.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;

                Word.HeaderFooter footer = section.Footers[Word.WdHeaderFooterIndex.wdHeaderFooterPrimary];
                footer.LinkToPrevious = false;
                footer.Range.Text = pageMarkingText;
                footer.Range.Font.Size = 9;
                footer.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;

                Word.HeaderFooter firstPageHeader = section.Headers[Word.WdHeaderFooterIndex.wdHeaderFooterFirstPage];
                firstPageHeader.LinkToPrevious = false;
                firstPageHeader.Range.Text = pageMarkingText;
                firstPageHeader.Range.Font.Bold = 1;
                firstPageHeader.Range.Font.Size = 12;
                firstPageHeader.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;

                Word.HeaderFooter firstPageFooter = section.Footers[Word.WdHeaderFooterIndex.wdHeaderFooterFirstPage];
                firstPageFooter.LinkToPrevious = false;
                if (sectionNumber == 1)
                {
                    SetFirstPageFooter(firstPageFooter, designationLines, pageMarkingText, section.PageSetup);
                }
                else
                {
                    SetPageMarkingFooter(firstPageFooter, pageMarkingText);
                }
            }

            if (saveDocument)
            {
                // Preview mode intentionally skips this branch; AcceptChanges performs the eventual save.
                document.Save();
            }
        }

        private static void SetPageMarkingFooter(Word.HeaderFooter footer, string pageMarkingText)
        {
            footer.Range.Text = pageMarkingText;
            footer.Range.Font.Size = 9;
            footer.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
        }

        private void SetFirstPageFooter(
            Word.HeaderFooter footer,
            IList<string> designationLines,
            string pageMarkingText,
            Word.PageSetup pageSetup)
        {
            Word.Range range = footer.Range;
            for (int tableIndex = range.Tables.Count; tableIndex >= 1; tableIndex--)
            {
                range.Tables[tableIndex].Delete();
            }

            range.Text = string.Join("\r", designationLines.Concat(new[] { pageMarkingText }));
            range.Font.Size = 9;
            range.ParagraphFormat.SpaceBefore = 0;
            range.ParagraphFormat.SpaceAfter = 0;
            range.ParagraphFormat.LineSpacingRule = Word.WdLineSpacing.wdLineSpaceSingle;

            Word.Paragraphs paragraphs = range.Paragraphs;
            float availableWidth = Math.Max(0f, pageSetup.PageWidth - pageSetup.LeftMargin - pageSetup.RightMargin);
            string fontName = range.Font.Name.ToString();
            float designationWidth = MeasureDesignationWidth(designationLines, fontName, 9f, availableWidth);
            float leftIndent = Math.Max(0f, availableWidth - designationWidth);

            for (int paragraphNumber = 1; paragraphNumber < paragraphs.Count; paragraphNumber++)
            {
                Word.Paragraph designationParagraph = paragraphs[paragraphNumber];
                designationParagraph.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphLeft;
                designationParagraph.Range.ParagraphFormat.LeftIndent = leftIndent;
                designationParagraph.Range.ParagraphFormat.RightIndent = 0f;
            }

            Word.Paragraph markingParagraph = paragraphs[paragraphs.Count];
            markingParagraph.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
            markingParagraph.Range.ParagraphFormat.LeftIndent = 0f;
            markingParagraph.Range.ParagraphFormat.RightIndent = 0f;
        }

        private static float MeasureDesignationWidth(
            IEnumerable<string> lines,
            string fontName,
            float fontSize,
            float availableWidth)
        {
            using (Bitmap bitmap = new Bitmap(1, 1))
            using (Graphics graphics = Graphics.FromImage(bitmap))
            using (Font font = new Font(
                string.IsNullOrWhiteSpace(fontName) ? "Arial" : fontName,
                fontSize,
                GraphicsUnit.Point))
            {
                graphics.PageUnit = GraphicsUnit.Pixel;
                float widestLine = lines
                    .Select(line => graphics.MeasureString(line, font).Width * 72f / graphics.DpiX)
                    .DefaultIfEmpty(0f)
                    .Max();

                return Math.Min(availableWidth, widestLine + DesignationBlockPaddingPoints);
            }
        }

        public static string BuildHeaderText(FormattingInfo formattingInfo)
        {
            return BuildPageMarkingText(formattingInfo);
        }

        public static string BuildPageMarkingText(FormattingInfo formattingInfo)
        {
            string acronym = string.IsNullOrWhiteSpace(formattingInfo.Acronym)
                ? "CUI"
                : formattingInfo.Acronym.Trim();

            return acronym.ToUpperInvariant();
        }

        public static string BuildDesignationText(FormattingInfo formattingInfo)
        {
            return string.Join(Environment.NewLine, BuildDesignationLines(formattingInfo));
        }

        private static List<string> BuildDesignationLines(FormattingInfo formattingInfo)
        {
            List<string> lines = new List<string>();
            string controlledBy = string.Join("/", new[]
            {
                formattingInfo.DodComponent,
                JoinValues(formattingInfo.OfficeSendingDoc)
            }.Where(value => !string.IsNullOrWhiteSpace(value)));
            AddLabeledLine(lines, "Controlled by", controlledBy);

            string categories = formattingInfo.CuiCategories == null
                ? string.Empty
                : string.Join(", ", formattingInfo.CuiCategories);
            AddLabeledLine(lines, "CUI Category", categories);

            if (formattingInfo.LimitedDissemCategory.HasValue)
            {
                AddLabeledLine(lines, "Limited Dissemination Control", formattingInfo.LimitedDissemCategory.Value.ToString());
                if (formattingInfo.LimitedDissemCategory == LimitedDissemCategory.DL_ONLY)
                {
                    AddLabeledLine(lines, "Authorized", JoinValues(formattingInfo.OrganizationsAuthorized));
                }
                else if (formattingInfo.LimitedDissemCategory == LimitedDissemCategory.REL_TO &&
                         formattingInfo.CountryCodes != null)
                {
                    AddLabeledLine(lines, "Country", string.Join(", ", formattingInfo.CountryCodes));
                }
            }

            if (formattingInfo.DistributionStatementType.HasValue)
            {
                AddLabeledLine(lines, "Distribution Statement", formattingInfo.DistributionStatementType.Value.ToString());
            }

            AddLabeledLine(lines, "Reason", formattingInfo.DistributionReason);
            if (formattingInfo.DateOfDetermination.HasValue)
            {
                AddLabeledLine(lines, "Date of Determination", formattingInfo.DateOfDetermination.Value.ToString("yyyy-MM-dd"));
            }

            AddLabeledLine(lines, "Controlling DoD Office", formattingInfo.ControllingDoDOffice);
            AddLabeledLine(lines, "POC", formattingInfo.POC);
            return lines;
        }

        private static string JoinValues(IEnumerable<string> values)
        {
            return values == null
                ? string.Empty
                : string.Join(", ", values.Where(value => !string.IsNullOrWhiteSpace(value)).Select(value => value.Trim()));
        }

        private static void AddLabeledLine(ICollection<string> lines, string label, string value)
        {
            if (!string.IsNullOrWhiteSpace(value))
            {
                lines.Add(label + ": " + value.Trim());
            }
        }
    }
}