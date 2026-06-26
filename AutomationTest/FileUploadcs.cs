using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text;
using static Microsoft.Playwright.Assertions;

namespace Automation_Test.AutomationTest
{
    public class FileUploadcs
    {
        [Test]
        public async Task Check()
        {
            using var playwright = await Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });
            var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();
            await page.GotoAsync("https://testautomationpractice.blogspot.com/");
            var fileupload = page.Locator("//input[@id='singleFileInput']");
            await fileupload.ScrollIntoViewIfNeededAsync();
            await fileupload.SetInputFilesAsync("C:\\Users\\jyoth\\OneDrive\\Desktop\\jyothi_resume");
            await page.WaitForTimeoutAsync(3000);
            await page.Locator("//button[contains(text(),'Upload Single File')]").ClickAsync();
            await page.WaitForTimeoutAsync(10000);
            var data = await page.Locator("//div/p[@id='singleFileStatus']").TextContentAsync();
            Console.WriteLine(data);
            await Expect(page.Locator("//div/p[@id='singleFileStatus']")).ToHaveTextAsync("Single file selected: Book1.xlsx, Size: 9540 bytes, Type: application/vnd.openxmlformats-officedocument.spreadsheetml.sheet");

            await page.WaitForTimeoutAsync(3000);
        }
    }
}
