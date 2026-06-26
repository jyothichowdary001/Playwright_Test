using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace Automation_Test.AutomationTest
{
    public class ScreenshotAsync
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
            /* await page.GotoAsync("https://www.google.com/");
             await page.ScreenshotAsync(new PageScreenshotOptions
             {
                 Path = "C:\\screen\\Screenshot.PNG",
                 FullPage = true
             });*/
            await page.GotoAsync("https://www.globalsqa.com/demo-site/frames-and-windows/#Open%20New%20Window");
            await page.ScreenshotAsync(new PageScreenshotOptions
            {
                Path = "C:\\Automation_Test\\Automation_Test\\Automation_Test\\TestResult\\visibility.png"

            });
            var element = page.Locator("//li[@id='Open New Window']");

            await element.ScreenshotAsync(new LocatorScreenshotOptions
            {
                Path = "C:\\Automation_Test\\Automation_Test\\Automation_Test\\TestResult\\element_screenshot.png"
            });
        }
    }
}
