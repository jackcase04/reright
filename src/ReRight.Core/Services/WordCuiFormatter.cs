using System;
using System.Collections.Generic;
using System.Linq;
using ReRight.Core.Enums;
using ReRight.Core.Models;
using Word = Microsoft.Office.Interop.Word;

namespace ReRight.Core.Formatters
{
    public class WordCuiFormatter
    {
        private Word.Application wordApp;
        private Word.Document document;

        public void OpenDocument(string path)
        {
            if (string.IsNullOrWhiteSpace(path))
            {
                throw new ArgumentException("Document path is required.", nameof(path));
            }

            if (wordApp == null)
            {
                // Keep one visible Word instance so subsequent operations use the same document session.
                wordApp = new Word.Application();
                wordApp.Visible = true;
            }

            if (document != null)
            {
                // A document must be closed before opening another one; discard any unaccepted edits.
                document.Close(Word.WdSaveOptions.wdDoNotSaveChanges);
            }

            document = wordApp.Documents.Open(path);
        }

        public void ApplyFormatting(string json)
        {
            ApplyFormatting(FormattingInfo.FromJson(json));
        }

        public void ApplyFormatting(FormattingInfo formattingInfo)
        {
            ApplyFormatting(formattingInfo, saveDocument: true);
        }

        public void PreviewFormatting(FormattingInfo formattingInfo)
        {
            // Preview leaves the document open and unsaved so the caller can accept or deny the changes.
            ApplyFormatting(formattingInfo, saveDocument: false);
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
            string designationText = BuildDesignationText(formattingInfo);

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
                // Only the first page of the document gets the full designation; later first-page footers
                // repeat the shorter page marking while preserving the section's distinct footer setting.
                firstPageFooter.Range.Text = sectionNumber == 1 ? designationText : pageMarkingText;
                firstPageFooter.Range.Font.Size = 9;
                firstPageFooter.Range.ParagraphFormat.Alignment = Word.WdParagraphAlignment.wdAlignParagraphCenter;
            }

            if (saveDocument)
            {
                // Preview mode intentionally skips this branch; AcceptChanges performs the eventual save.
                document.Save();
            }
        }

        public void AddHeader()
        {
            ApplyFormatting(CreateSampleFormattingInfo());
        }

        public void PreviewSampleFormatting()
        {
            PreviewFormatting(CreateSampleFormattingInfo());
        }

        private static FormattingInfo CreateSampleFormattingInfo()
        {
            return new FormattingInfo
            {
                Acronym = "CUI",
                DodComponent = "OUSD(I&S)",
                OfficeSendingDoc = new List<string> { "DDI(CL&S)/IAP" },
                CuiCategories = new List<CuiCategory> { CuiCategory.ADJ, CuiCategory.AIV },
                LimitedDissemCategory = LimitedDissemCategory.FEDCON,
                DistributionStatementType = DistributionStatementType.C,
                PointOfContact = "cui-poc@reright.test"
            };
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
            // The designation is composed as separate lines so the Word footer preserves the CUI layout.
            string controlledBy = string.Join("/", new[]
            {
                formattingInfo.DodComponent,
                formattingInfo.OfficeSendingDoc == null
                    ? string.Empty
                    : string.Join(", ", formattingInfo.OfficeSendingDoc)
            }.Where(value => !string.IsNullOrWhiteSpace(value)));

            string categories = formattingInfo.CuiCategories == null
                ? string.Empty
                : string.Join(", ", formattingInfo.CuiCategories.Select(category => category.ToString()));

            List<string> disseminationControls = new List<string>();
            if (formattingInfo.LimitedDissemCategory.HasValue)
            {
                disseminationControls.Add("Limited Dissemination Control: " + formattingInfo.LimitedDissemCategory.Value);
            }

            if (formattingInfo.DistributionStatementType.HasValue)
            {
                disseminationControls.Add("Distribution Statement: " + formattingInfo.DistributionStatementType.Value);
            }

            return string.Join(Environment.NewLine, new[]
            {
                "Controlled by: " + controlledBy,
                "CUI Category: " + categories,
                string.Join("; ", disseminationControls),
                "POC: " + formattingInfo.PointOfContact
            });
        }

    }
}
