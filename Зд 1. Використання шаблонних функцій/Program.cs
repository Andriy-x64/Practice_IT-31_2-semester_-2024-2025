using System;

namespace task1
{
	abstract class ReportGenerator
	{
		// Шаблонний метод
		public void CreateReport()
		{
			Open();
			GenerateContent();
			Save();
		}

		//  метод Open
		protected void Open()
		{
			Console.WriteLine("Відкрити звіт");
		}

		// Метод GenerateContent Має бути реалізований в підкласах (PdfReportGenerator та HtmlReportGenerator)
		protected abstract void GenerateContent();

		// Метод Save
		protected void Save()
		{
			Console.WriteLine("Завантажити");
		}
	}
		// похідний клас PDF
		class PdfReportGenerator : ReportGenerator
		{
			protected override void GenerateContent()
			{
				Console.WriteLine("Генерація вмісту звіту для PDF");
			}
		}

		// похідний клас HTML
		class HtmlReportGenerator : ReportGenerator
		{
			protected override void GenerateContent()
			{
				Console.WriteLine("Генерація вмісту звіту для HTML");
			}
		}
	
// Тестування
class Program
{
    static void Main()
    {
        ReportGenerator pdfReport = new PdfReportGenerator();
        pdfReport.CreateReport();

        Console.WriteLine();

        ReportGenerator htmlReport = new HtmlReportGenerator();
        htmlReport.CreateReport();
    }
}
}
