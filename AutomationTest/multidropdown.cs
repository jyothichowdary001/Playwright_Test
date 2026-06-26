using Microsoft.Playwright;
using System;
using System.Collections.Generic;
using System.Text;

namespace Automation_Test.AutomationTest
{
    public class multidropdown
    {
        [Test]
        public async Task dpdownmulti()
        {
            using var playwright = await Playwright.CreateAsync();
            var browser = await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = false
            });
            var context = await browser.NewContextAsync();
            var page = await context.NewPageAsync();
            await page.GotoAsync("https://www.hyrtutorials.com/p/html-dropdown-elements-practice.html");
            await page.Locator("#ide").SelectOptionAsync(new[] { "Eclipse", "Visual Studio" });
            await page.WaitForTimeoutAsync(4000);
        }
    }
}
