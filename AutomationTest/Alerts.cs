using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace Automation_Test.AutomationTest
{
    public class Alerts
    {
        [Test]
        public async Task check()
        {
            using var playwright = await Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });
            var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();
            await page.GotoAsync("https://www.hyrtutorials.com/p/alertsdemo.html");
            page.Dialog += async (x, test) =>
            {
                Console.WriteLine("message: {test.message}");
                // await test.AcceptAsync(); --- simple alert
               // await test.DismissAsync(); ----confirmation alert
               await test.AcceptAsync("Test Automation");
            };
            await page.Locator("//button[@id='promptBox']").ClickAsync();
            await page.WaitForTimeoutAsync(3000);
            var outputtext = await page.Locator("//div[@id='output']").TextContentAsync();
            Console.WriteLine("output message: {outputtext}");
        }
    }
}

