using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace Automation_Test.AutomationTest
{
    public class Class1
    {
        [Test]
        public async Task LaunchBrowser()
        {
            using var playwright = await Playwright.CreateAsync();

            var browser = await playwright.Chromium.LaunchAsync(
                new BrowserTypeLaunchOptions
                {
                    Headless = false
                });

            var page = await browser.NewPageAsync();

            await page.GotoAsync("https://demowebshop.tricentis.com/");

            await page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            string title = await page.TitleAsync();

            Console.WriteLine("Page Title: " + title);
            Console.WriteLine("Hello Browser Launch Successful");

            Assert.That(title, Does.Contain("Demo Web Shop"));

            await browser.CloseAsync();
        }
    }
}
