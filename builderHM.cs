//using System;
//using System.Collections.Generic;

//namespace ConsoleApp1
//{
//    public interface IReportBuilder
//    {
//        void SetHeader(string header);
//        void SetContent(string content);
//        void SetFooter(string footer);
//        void AddSection(string sectionName, string sectionContent);
//        Report GetReport();
//    }

//    public class Report
//    {
//        public string Header { get; set; }
//        public string Content { get; set; }
//        public string Footer { get; set; }

//        public List<string> Sections { get; } = new List<string>();

//        public void Export()
//        {
//            Console.WriteLine(ToString());
//        }

//        public override string ToString()
//        {
//            return $"{Header}\n{Content}\n{string.Join("\n", Sections)}\n{Footer}";
//        }
//    }

//    public class TextReportBuilder : IReportBuilder
//    {
//        private Report report = new Report();

//        public void SetHeader(string header)
//        {
//            report.Header = $"*** {header} ***";
//        }

//        public void SetContent(string content)
//        {
//            report.Content = content;
//        }

//        public void SetFooter(string footer)
//        {
//            report.Footer = $"--- {footer} ---";
//        }

//        public void AddSection(string sectionName, string sectionContent)
//        {
//            report.Sections.Add(
//                $"[{sectionName}]\n{sectionContent}"
//            );
//        }

//        public Report GetReport()
//        {
//            return report;
//        }
//    }

//    public class HtmlReportBuilder : IReportBuilder
//    {
//        private Report report = new Report();

//        public void SetHeader(string header)
//        {
//            report.Header = $"<h1>{header}</h1>";
//        }

//        public void SetContent(string content)
//        {
//            report.Content = $"<p>{content}</p>";
//        }

//        public void SetFooter(string footer)
//        {
//            report.Footer = $"<footer>{footer}</footer>";
//        }

//        public void AddSection(string sectionName, string sectionContent)
//        {
//            report.Sections.Add(
//                $"<section><h2>{sectionName}</h2><p>{sectionContent}</p></section>"
//            );
//        }

//        public Report GetReport()
//        {
//            return report;
//        }
//    }

//    public class ReportDirector
//    {
//        public void ConstructReport(IReportBuilder builder)
//        {
//            builder.SetHeader("Report Header");
//            builder.SetContent("This is the main report content");
//            builder.AddSection("Introduction", "Introduction text");
//            builder.AddSection("Results", "Results section");
//            builder.SetFooter("Report Footer");
//        }
//    }

//    class Program
//    {
//        static void Main()
//        {
//            ReportDirector director = new ReportDirector();

//            IReportBuilder textBuilder = new TextReportBuilder();
//            director.ConstructReport(textBuilder);

//            Report textReport = textBuilder.GetReport();

//            Console.WriteLine("TEXT REPORT:");
//            textReport.Export();

//            Console.WriteLine("\n------------------\n");

//            IReportBuilder htmlBuilder = new HtmlReportBuilder();
//            director.ConstructReport(htmlBuilder);

//            Report htmlReport = htmlBuilder.GetReport();

//            Console.WriteLine("HTML REPORT:");
//            htmlReport.Export();
//        }
//    }
//}